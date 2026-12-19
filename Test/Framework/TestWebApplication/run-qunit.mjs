import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import { chromium } from 'playwright';
import { fileURLToPath } from 'node:url';
import { createSourceMapRouteHandler } from './source-map-route.mjs';

const __dirname = path.dirname(fileURLToPath(import.meta.url));
// QUNIT_SUITES (a non-empty JSON [{ name, scripts }]) replaces the list; run-qunit.test.mjs uses it.
// A suite may also set `query` (QUnit URL parameters, e.g. "filter=Guard") and `rerun` (a test
// name: after the run, follow that test's Rerun link and report the rerun). Either one lists
// every test that ran.
const QUNIT_SUITES = process.env.QUNIT_SUITES ? suitesFromEnv(process.env.QUNIT_SUITES) : [
  {
    name: 'Sunlight.Framework.Test',
    scripts: ['/GeneratedScripts/Sunlight.Framework.Test.js'],
    // Pointer capture needs a real press; DomBindingsTests waits for this click.
    clickFixture: '#pointer-capture-fixture',
  },
  {
    name: 'Sunlight.Framework.UI.Test',
    scripts: ['/GeneratedScripts/Sunlight.Framework.UI.Test.js'],
  },
  {
    name: 'TodoApp.Test',
    scripts: ['/GeneratedScripts/TodoApp.Test.js'],
  },
  {
    name: 'Sunlight.Framework.Data.Test',
    scripts: ['/GeneratedScripts/Sunlight.Framework.Data.Test.js'],
  },
  {
    name: 'SpreadsheetApp.Test',
    scripts: ['/GeneratedScripts/SpreadsheetApp.Test.js'],
  },
];

// An empty list would run nothing and pass.
function suitesFromEnv(json) {
  const suites = JSON.parse(json);
  if (!Array.isArray(suites) || suites.length === 0) {
    console.error('QUNIT_SUITES must be a non-empty JSON array of { name, scripts }.');
    process.exit(1);
  }
  return suites;
}

const MIME_TYPES = {
  '.html': 'text/html', '.htm': 'text/html',
  '.js': 'application/javascript', '.css': 'text/css',
  '.map': 'application/json', '.json': 'application/json',
  '.png': 'image/png', '.jpg': 'image/jpeg',
};

// Directory that NScript-generated .map files sit in — required for the
// /sourcemap/{mapName}/{shortSource} devtools route below.
const GENERATED_SCRIPTS_DIR = path.join(__dirname, 'GeneratedScripts');

// Delegate /sourcemap/* handling to the extracted helper so both this harness
// and its own smoke test exercise the same routing code.
const serveSourceMapFile = createSourceMapRouteHandler(GENERATED_SCRIPTS_DIR);

function renderQUnitPage(suite) {
  const scriptTags = suite.scripts
    .map(script => `  <script src="${script}" type="text/javascript"></script>`)
    .join('\n');

  return `<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
  <title>${suite.name}</title>
  <link href="/Styles/QUnit.2.2.0.css" rel="stylesheet" type="text/css" />
  <script src="/Scripts/QUnit.2.2.0.js" type="text/javascript"></script>
${scriptTags}
</head>
<body>
  <h1 id="qunit-header">${suite.name}</h1>
  <h2 id="qunit-banner"></h2>
  <h2 id="qunit-userAgent"></h2>
  <ol id="qunit-tests"></ol>
  <br />
  <textarea id="qunit-log" rows="10" cols="100"></textarea>
</body>
</html>`;
}

async function runSuite(page, port, suite) {
  const query = suite.query ? `&${suite.query}` : '';
  await page.goto(`http://localhost:${port}/__qunit?name=${encodeURIComponent(suite.name)}${query}`, { waitUntil: 'domcontentloaded' });

  if (suite.clickFixture) {
    await page.locator(suite.clickFixture).click({ timeout: 120000 });
  }

  await waitForQUnit(page);

  if (suite.rerun) {
    // The link QUnit renders next to the test (its testId), as a person would click it.
    const href = await page.evaluate(name => {
      for (const li of document.querySelectorAll('#qunit-tests > li')) {
        if (li.querySelector('.test-name')?.textContent === name) return li.querySelector('a')?.href ?? null;
      }
      return null;
    }, suite.rerun);
    if (!href) throw new Error(`No Rerun link for test: ${suite.rerun}`);
    console.log(`Rerun: ${new URL(href).search}`);
    await page.goto(href, { waitUntil: 'domcontentloaded' });
    await waitForQUnit(page);
  }

  return await page.evaluate(() => {
    const banner = document.getElementById('qunit-banner');
    const passed = banner.className.includes('qunit-pass');
    const testResult = document.getElementById('qunit-testresult');
    const summary = testResult ? testResult.textContent.trim() : 'No summary';

    const failed = [];
    const testItems = document.querySelectorAll('#qunit-tests > li.fail');
    for (const li of testItems) {
      const nameEl = li.querySelector('.test-name');
      const moduleEl = li.querySelector('.module-name');
      const assertList = li.querySelectorAll('.qunit-assert-list > li.fail');
      const assertions = [];
      for (const a of assertList) {
        assertions.push(a.textContent.trim().substring(0, 200));
      }
      failed.push({
        module: moduleEl ? moduleEl.textContent : '',
        name: nameEl ? nameEl.textContent : '',
        assertions
      });
    }

    const allTests = document.querySelectorAll('#qunit-tests > li');
    let passCount = 0, failCount = 0;
    for (const li of allTests) {
      if (li.className.includes('pass')) passCount++;
      if (li.className.includes('fail')) failCount++;
    }

    const tests = [...allTests].filter(li => li.className.trim() !== '').map(li =>
      `${li.className} | ${li.querySelector('.module-name')?.textContent ?? ''} > ${li.querySelector('.test-name')?.textContent ?? ''}`
      + ` | ${[...li.querySelectorAll('.qunit-assert-list .test-message')].map(m => m.textContent.split(':')[0]).join(' / ')}`);

    return { passed, summary, passCount, failCount, failed, tests };
  });
}

async function waitForQUnit(page) {
  await page.waitForFunction(() => {
    const b = document.getElementById('qunit-banner');
    return b && (b.className.includes('qunit-pass') || b.className.includes('qunit-fail'));
  }, { timeout: 120000 });
}

// Simple static file server
const server = http.createServer((req, res) => {
  const requestUrl = new URL(req.url, 'http://localhost');

  if (requestUrl.pathname.startsWith('/sourcemap/')) {
    serveSourceMapFile(req, res);
    return;
  }

  if (requestUrl.pathname === '/__qunit') {
    const suiteName = requestUrl.searchParams.get('name');
    const suite = QUNIT_SUITES.find(candidate => candidate.name === suiteName);

    if (!suite) {
      res.writeHead(404);
      res.end(`Unknown suite: ${suiteName}`);
      return;
    }

    res.writeHead(200, { 'Content-Type': 'text/html' });
    res.end(renderQUnitPage(suite));
    return;
  }

  let filePath = path.join(__dirname, decodeURIComponent(req.url === '/' ? '/TestPage.htm' : req.url));
  const ext = path.extname(filePath).toLowerCase();
  const contentType = MIME_TYPES[ext] || 'application/octet-stream';

  fs.readFile(filePath, (err, data) => {
    if (err) {
      res.writeHead(404);
      res.end('Not Found: ' + req.url);
      return;
    }
    res.writeHead(200, { 'Content-Type': contentType });
    res.end(data);
  });
});

server.listen(0, async () => {
  const port = server.address().port;
  console.log(`Static server on http://localhost:${port}`);

  let browser;
  try {
    browser = await chromium.launch({ headless: true });
    const allResults = [];

    for (const suite of QUNIT_SUITES) {
      // ClipboardFileBindingsTests reads the clipboard back; without the grant the read is refused.
      const context = await browser.newContext({ permissions: ['clipboard-read', 'clipboard-write'] });
      const page = await context.newPage();
      page.on('console', msg => {
        if (msg.type() === 'error') console.error('[browser]', msg.text());
      });

      // A suite whose bundle did not load runs 0 tests, and QUnit calls that a pass.
      // Only the page and what it loads count (not, say, the browser's favicon probe).
      // A 404 script is also reported as aborted; keep the first reason per path.
      const notLoadedByPath = new Map();
      const notLoad = (reason, url) => {
        const resourcePath = new URL(url).pathname;
        if (!notLoadedByPath.has(resourcePath)) notLoadedByPath.set(resourcePath, `${reason} ${resourcePath}`);
      };
      const isPagePart = request => ['document', 'script', 'stylesheet'].includes(request.resourceType());
      page.on('response', response => {
        if (response.status() >= 400 && isPagePart(response.request())) notLoad(response.status(), response.url());
      });
      page.on('requestfailed', request => {
        if (isPagePart(request)) notLoad(request.failure()?.errorText ?? 'failed', request.url());
      });

      const results = await runSuite(page, port, suite);
      const notLoaded = [...notLoadedByPath.values()];
      const testCount = results.passCount + results.failCount;
      if (notLoaded.length > 0 || testCount === 0) {
        results.passed = false;
      }

      allResults.push({ suite, results });

      console.log(`\n=== QUnit Results: ${suite.name} ===`);
      console.log(results.summary);
      console.log(`Tests: ${results.passCount} passed, ${results.failCount} failed`);
      if (suite.query || suite.rerun) {
        for (const line of results.tests) console.log(`Ran: ${line}`);
      }
      for (const resource of notLoaded) {
        console.log(`❌ Not loaded: ${resource}`);
      }

      if (testCount === 0) {
        console.log('❌ No tests ran');
      }

      if (results.failed.length > 0) {
        console.log('\n=== Failed Tests ===');
        for (const f of results.failed) {
          console.log(`\n❌ ${f.module} > ${f.name}`);
          for (const a of f.assertions) {
            console.log(`   ${a.substring(0, 150)}`);
          }
        }
      }

      await context.close();
    }

    if (allResults.every(x => x.results.passed)) {
      console.log('\n✅ All QUnit tests passed!');
      process.exitCode = 0;
    } else {
      console.log('\n❌ Some QUnit tests failed!');
      process.exitCode = 1;
    }
  } catch (err) {
    console.error('Error running QUnit tests:', err.message);
    process.exitCode = 1;
  } finally {
    if (browser) await browser.close();
    server.close();
  }
});
