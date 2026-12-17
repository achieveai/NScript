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
//
import http from 'http';
import fs from 'fs';
import os from 'os';
import path from 'path';
import { fileURLToPath } from 'url';
import { chromium } from 'playwright';

const ROOT = fs.realpathSync(path.dirname(fileURLToPath(import.meta.url)));
const MIME = { '.htm': 'text/html', '.html': 'text/html', '.js': 'application/javascript', '.css': 'text/css' };
const MODES = ['plain', 'duplicate'];
const RUNS = 5;

const args = process.argv.slice(2);
const sizes = args.length ? args.map(Number) : [1000, 10000];
if (!sizes.every(n => Number.isInteger(n) && n > 0) || new Set(sizes).size !== sizes.length) {
  console.error('Sizes must be distinct positive integers.');
  process.exit(1);
}

// Serves files under ROOT only; anything else, or a malformed path, is a 404.
function resolveRequest(rawUrl) {
  let relative;
  try {
    relative = decodeURIComponent(rawUrl.split('?')[0]);
  } catch {
    return null;
  }
  if (relative.includes('\0')) return null;
  const candidate = path.resolve(ROOT, '.' + path.posix.normalize('/' + relative));
  let real;
  try {
    real = fs.realpathSync(candidate);
  } catch {
    return null;
  }
  return real === ROOT || real.startsWith(ROOT + path.sep) ? real : null;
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

function validSample(r) {
  return r && sizes.includes(r.n) && MODES.includes(r.mode)
    && [r.mountMs, r.retireMs].every(v => typeof v === 'number' && Number.isFinite(v) && v >= 0);
}

const { server, url } = await startServer();
const browser = await chromium.launch({ headless: true });
const chromiumVersion = browser.version();
const samples = [];
const problems = [];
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

    if (!passed) problems.push(`run ${run + 1}: QUnit reported a failure`);
    for (const e of pageErrors) problems.push(`run ${run + 1}: page error: ${e}`);
    const seen = new Set();
    for (const text of raw) {
      let r;
      try { r = JSON.parse(text); } catch { r = null; }
      const key = r && `${r.n}|${r.mode}`;
      if (!validSample(r) || seen.has(key)) {
        problems.push(`run ${run + 1}: malformed or repeated sample ${text}`);
        continue;
      }
      seen.add(key);
      samples.push({ run: run + 1, ...r });
    }
    if (seen.size !== sizes.length * MODES.length) {
      problems.push(`run ${run + 1}: expected ${sizes.length * MODES.length} samples, got ${seen.size}`);
    }
  }
} finally {
  await browser.close();
  server.close();
}

console.log(`Chromium ${chromiumVersion}, ${os.type()} ${os.release()}, ${os.cpus()[0]?.model ?? 'unknown CPU'}`);
console.log('\nSamples (ms):');
for (const s of samples) {
  console.log(`  run ${s.run}  n=${s.n}  ${s.mode.padEnd(9)}  mount ${s.mountMs.toFixed(2)}  retire ${s.retireMs.toFixed(2)}`);
}

if (problems.length) {
  console.log('\nNo minima: the runs are not trustworthy.');
  for (const p of problems) console.log('  ' + p);
  process.exit(1);
}

console.log(`\n=== Shared-property listeners: mount then retire oldest first (min of ${RUNS}) ===\n`);
console.log('rows'.padStart(8) + 'mode'.padStart(11) + 'mount ms'.padStart(12) + 'retire ms'.padStart(12));
for (const n of sizes) {
  for (const mode of MODES) {
    const mine = samples.filter(s => s.n === n && s.mode === mode);
    const mount = Math.min(...mine.map(s => s.mountMs));
    const retire = Math.min(...mine.map(s => s.retireMs));
    console.log(String(n).padStart(8) + mode.padStart(11) + mount.toFixed(1).padStart(12) + retire.toFixed(1).padStart(12));
  }
}
