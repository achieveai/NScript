// Shared-property listener benchmark (#284).
//
// N rows each add one listener to the same observable property (mount), then remove
// them oldest first (retire). Mode "duplicate" also holds one listener added twice, so
// the list has duplicates while rows retire. Opens Sunlight.Framework.TestPage.htm
// filtered to ObservableListenerScaleTests, which reads window.listenerBenchSizes and
// reports timings in window.listenerBenchResults. Prints every sample and the min of RUNS.
// Exits 1, without minima, when any run fails or reports a malformed sample.
//
//   node bench-listeners.mjs              # sizes 1000 and 10000
//   node bench-listeners.mjs 1000 20000   # custom sizes
//   node bench-listeners.mjs --self-test  # checks the file server and the run checks; no browser
//
import http from 'http';
import fs from 'fs';
import os from 'os';
import path from 'path';
import { fileURLToPath } from 'url';

const ROOT = fs.realpathSync(path.dirname(fileURLToPath(import.meta.url)));
const MIME = { '.htm': 'text/html', '.html': 'text/html', '.js': 'application/javascript', '.css': 'text/css' };
const MODES = ['plain', 'duplicate'];
const RUNS = 5;

// The real file under ROOT for a request URL, or null (served as 404): malformed encoding,
// NUL, a missing file, or a path or link that leaves ROOT.
function resolveRequest(rawUrl, root = ROOT) {
  let relative;
  try {
    relative = decodeURIComponent(rawUrl.split('?')[0]);
  } catch {
    return null;
  }
  if (relative.includes('\0')) return null;
  const candidate = path.resolve(root, '.' + path.posix.normalize('/' + relative));
  let real;
  try {
    real = fs.realpathSync(candidate);
  } catch {
    return null;
  }
  return real === root || real.startsWith(root + path.sep) ? real : null;
}

function startServer() {
  return new Promise((resolve, reject) => {
    const server = http.createServer((req, res) => {
      const filePath = resolveRequest(req.url);
      if (!filePath) { res.writeHead(404); res.end(); return; }
      fs.readFile(filePath, (err, data) => {
        if (err) { res.writeHead(404); res.end(); return; }
        res.writeHead(200, { 'Content-Type': MIME[path.extname(filePath)] || 'application/octet-stream' });
        res.end(data);
      });
    });
    // Loopback only: the benchmark never needs off-host clients.
    server.listen(0, '127.0.0.1', () => resolve({ server, url: `http://127.0.0.1:${server.address().port}` }));
    server.on('error', reject);
  });
}

function validSample(r, sizes) {
  return r !== null && typeof r === 'object' && sizes.includes(r.n) && MODES.includes(r.mode)
    && [r.mountMs, r.retireMs].every(v => typeof v === 'number' && Number.isFinite(v) && v >= 0);
}

// runs: [{ passed, pageErrors, raw }] as read from each page. Returns the samples and every
// reason the set is not trustworthy.
function checkRuns(runs, sizes) {
  const samples = [];
  const problems = [];
  runs.forEach((run, index) => {
    const label = `run ${index + 1}`;
    if (!run.passed) problems.push(`${label}: QUnit reported a failure`);
    for (const e of run.pageErrors) problems.push(`${label}: page error: ${e}`);
    const seen = new Set();
    for (const text of run.raw) {
      let r;
      try { r = JSON.parse(text); } catch { r = null; }
      const key = r && `${r.n}|${r.mode}`;
      if (!validSample(r, sizes) || seen.has(key)) {
        problems.push(`${label}: malformed or repeated sample ${text}`);
        continue;
      }
      seen.add(key);
      samples.push({ run: index + 1, ...r });
    }
    if (seen.size !== sizes.length * MODES.length) {
      problems.push(`${label}: expected ${sizes.length * MODES.length} samples, got ${seen.size}`);
    }
  });
  return { samples, problems };
}

// Prints the samples, then either the problems or the minima. Returns the exit code.
function report({ samples, problems }, sizes, log) {
  log('Samples (ms):');
  for (const s of samples) {
    log(`  run ${s.run}  n=${s.n}  ${s.mode.padEnd(9)}  mount ${s.mountMs.toFixed(2)}  retire ${s.retireMs.toFixed(2)}`);
  }

  if (problems.length) {
    log('\nNo minima: the runs are not trustworthy.');
    for (const p of problems) log('  ' + p);
    return 1;
  }

  log(`\n=== Shared-property listeners: mount then retire oldest first (min of ${RUNS}) ===\n`);
  log('rows'.padStart(8) + 'mode'.padStart(11) + 'mount ms'.padStart(12) + 'retire ms'.padStart(12));
  for (const n of sizes) {
    for (const mode of MODES) {
      const mine = samples.filter(s => s.n === n && s.mode === mode);
      const mount = Math.min(...mine.map(s => s.mountMs));
      const retire = Math.min(...mine.map(s => s.retireMs));
      log(String(n).padStart(8) + mode.padStart(11) + mount.toFixed(1).padStart(12) + retire.toFixed(1).padStart(12));
    }
  }
  return 0;
}

function selfTest() {
  let failures = 0;
  const expect = (ok, what) => {
    console.log(`${ok ? 'ok  ' : 'FAIL'}  ${what}`);
    if (!ok) failures++;
  };

  // A sandbox root with a file inside, a secret outside, and links pointing out and in.
  const base = fs.realpathSync(fs.mkdtempSync(path.join(os.tmpdir(), 'bench-listeners-')));
  try {
    const root = path.join(base, 'root');
    fs.mkdirSync(path.join(root, 'sub'), { recursive: true });
    fs.writeFileSync(path.join(root, 'page.htm'), 'page');
    fs.writeFileSync(path.join(root, 'sub', 'inner.js'), 'inner');
    fs.mkdirSync(path.join(base, 'outside'));
    fs.writeFileSync(path.join(base, 'outside', 'secret.txt'), 'secret');
    fs.writeFileSync(path.join(base, 'secret.txt'), 'secret');
    // Junctions need no elevation on Windows; elsewhere this is a plain directory symlink.
    fs.symlinkSync(path.join(base, 'outside'), path.join(root, 'out-link'), 'junction');
    fs.symlinkSync(path.join(root, 'sub'), path.join(root, 'in-link'), 'junction');

    const served = [
      ['/page.htm', 'a file under the root'],
      ['/sub/inner.js?x=1', 'a nested file, query ignored'],
      ['/sub/../page.htm', 'dot segments that stay inside'],
      ['/in-link/inner.js', 'a link that stays inside'],
    ];
    for (const [u, what] of served) expect(resolveRequest(u, root) !== null, `serves ${what}: ${u}`);

    const refused = [
      ['/../secret.txt', 'parent traversal'],
      ['/../../../../secret.txt', 'deep traversal'],
      ['/%2e%2e/secret.txt', 'encoded traversal'],
      ['/..%5csecret.txt', 'encoded backslash traversal'],
      ['/..%2fsecret.txt', 'encoded slash traversal'],
      ['/out-link/secret.txt', 'a link that leaves the root'],
      ['/%E0%A4%A', 'malformed encoding'],
      ['/page.htm%00.js', 'a NUL byte'],
      ['/missing.htm', 'a missing file'],
    ];
    for (const [u, what] of refused) expect(resolveRequest(u, root) === null, `refuses ${what}: ${u}`);
  } finally {
    fs.rmSync(base, { recursive: true, force: true });
  }

  const sizes = [1000];
  const good = [
    JSON.stringify({ n: 1000, mode: 'plain', mountMs: 1, retireMs: 2 }),
    JSON.stringify({ n: 1000, mode: 'duplicate', mountMs: 1, retireMs: 2 }),
  ];
  const cases = [
    ['a clean run set', [{ passed: true, pageErrors: [], raw: good }], 0],
    ['a QUnit failure', [{ passed: false, pageErrors: [], raw: good }], 1],
    ['a page error', [{ passed: true, pageErrors: ['boom'], raw: good }], 1],
    ['a missing sample', [{ passed: true, pageErrors: [], raw: good.slice(1) }], 1],
    ['a repeated sample', [{ passed: true, pageErrors: [], raw: [...good, good[0]] }], 1],
    ['an unrequested size', [{ passed: true, pageErrors: [], raw: [...good, JSON.stringify({ n: 7, mode: 'plain', mountMs: 1, retireMs: 1 })] }], 1],
    ['a NaN timing', [{ passed: true, pageErrors: [], raw: [good[0], '{"n":1000,"mode":"duplicate","mountMs":"NaN","retireMs":1}'] }], 1],
    ['a negative timing', [{ passed: true, pageErrors: [], raw: [good[0], JSON.stringify({ n: 1000, mode: 'duplicate', mountMs: -1, retireMs: 1 })] }], 1],
    ['unparsable JSON', [{ passed: true, pageErrors: [], raw: [good[0], '{oops'] }], 1],
    ['one bad run among good ones', [{ passed: true, pageErrors: [], raw: good }, { passed: false, pageErrors: [], raw: good }], 1],
  ];
  for (const [what, runs, expectedCode] of cases) {
    const lines = [];
    const code = report(checkRuns(runs, sizes), sizes, line => lines.push(line));
    const printedMinima = lines.some(l => l.includes('=== Shared-property listeners'));
    expect(code === expectedCode && printedMinima === (expectedCode === 0),
      `${what}: exit ${code}, ${printedMinima ? 'minima' : 'no minima'}`);
  }

  console.log(failures ? `\n${failures} self-test check(s) failed.` : '\nAll self-test checks passed.');
  return failures ? 1 : 0;
}

async function main(args) {
  const sizes = args.length ? args.map(Number) : [1000, 10000];
  if (!sizes.every(n => Number.isInteger(n) && n > 0) || new Set(sizes).size !== sizes.length) {
    console.error('Sizes must be distinct positive integers.');
    return 1;
  }

  const { chromium } = await import('playwright');
  const { server, url } = await startServer();
  const browser = await chromium.launch({ headless: true });
  const chromiumVersion = browser.version();
  const runs = [];
  try {
    for (let run = 0; run < RUNS; run++) {
      const page = await browser.newPage();
      const pageErrors = [];
      page.on('pageerror', e => pageErrors.push(e.message));
      await page.addInitScript(s => { window.listenerBenchSizes = s; }, sizes);
      await page.goto(url + '/Sunlight.Framework.TestPage.htm?filter=RowsMountAndRetireOnASharedProperty',
        { waitUntil: 'domcontentloaded' });
      await page.waitForFunction(() => {
        const b = document.getElementById('qunit-banner');
        return b && (b.classList.contains('qunit-pass') || b.classList.contains('qunit-fail'));
      }, undefined, { timeout: 600000, polling: 200 });
      const passed = await page.evaluate(() => document.getElementById('qunit-banner').classList.contains('qunit-pass'));
      const raw = await page.evaluate(() => window.listenerBenchResults || []);
      await page.close();
      runs.push({ passed, pageErrors, raw });
    }
  } finally {
    await browser.close();
    server.close();
  }

  console.log(`Chromium ${chromiumVersion}, ${os.type()} ${os.release()}, ${os.cpus()[0]?.model ?? 'unknown CPU'}\n`);
  return report(checkRuns(runs, sizes), sizes, line => console.log(line));
}

const args = process.argv.slice(2);
process.exitCode = args[0] === '--self-test' ? selfTest() : await main(args);
