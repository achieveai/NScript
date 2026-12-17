// Shared-property listener benchmark (#284).
//
// N rows each add one listener to the same observable property (mount), then remove
// them oldest first (retire). Opens Sunlight.Framework.TestPage.htm filtered to
// ObservableListenerScaleTests, which reads window.listenerBenchSizes and reports
// timings in window.listenerBenchResults. Prints min of RUNS per size.
//
//   node bench-listeners.mjs              # sizes 1000 and 10000
//   node bench-listeners.mjs 1000 20000   # custom sizes
//
import http from 'http';
import fs from 'fs';
import path from 'path';
import { fileURLToPath } from 'url';
import { chromium } from 'playwright';

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const MIME = { '.htm': 'text/html', '.html': 'text/html', '.js': 'application/javascript', '.css': 'text/css' };
const SIZES = process.argv.slice(2).map(Number).filter(n => n > 0);
const sizes = SIZES.length ? SIZES : [1000, 10000];
const RUNS = 5;

function startServer() {
  return new Promise((resolve, reject) => {
    const server = http.createServer((req, res) => {
      const filePath = path.join(__dirname, decodeURIComponent(req.url.split('?')[0]));
      fs.readFile(filePath, (err, data) => {
        if (err) { res.writeHead(404); res.end(); return; }
        res.writeHead(200, { 'Content-Type': MIME[path.extname(filePath)] || 'application/octet-stream' });
        res.end(data);
      });
    });
    server.listen(0, () => resolve({ server, url: `http://localhost:${server.address().port}` }));
    server.on('error', reject);
  });
}

const { server, url } = await startServer();
const browser = await chromium.launch({ headless: true });
const best = new Map();
let failed = false;
try {
  for (let run = 0; run < RUNS; run++) {
    const page = await browser.newPage();
    page.on('pageerror', e => console.log('[pageerror]', e.message));
    await page.addInitScript(s => { window.listenerBenchSizes = s; }, sizes);
    await page.goto(url + '/Sunlight.Framework.TestPage.htm?filter=RowsMountAndRetireOnASharedProperty',
      { waitUntil: 'domcontentloaded' });
    await page.waitForFunction(() => {
      const b = document.getElementById('qunit-banner');
      return b && (b.classList.contains('qunit-pass') || b.classList.contains('qunit-fail'));
    }, undefined, { timeout: 600000, polling: 200 });
    if (await page.evaluate(() => document.getElementById('qunit-banner').classList.contains('qunit-fail'))) {
      console.log('QUnit reported a failure; timings are not trustworthy.');
      failed = true;
    }
    const results = await page.evaluate(() => (window.listenerBenchResults || []).map(r => JSON.parse(r)));
    if (results.length !== sizes.length) {
      console.log(`Expected ${sizes.length} results, got ${results.length}.`);
      failed = true;
    }
    for (const r of results) {
      const b = best.get(r.n) ?? { mountMs: Infinity, retireMs: Infinity };
      best.set(r.n, { mountMs: Math.min(b.mountMs, r.mountMs), retireMs: Math.min(b.retireMs, r.retireMs) });
    }
    await page.close();
  }
} finally {
  await browser.close();
  server.close();
}

console.log(`\n=== Shared-property listeners: mount then retire oldest first (min of ${RUNS}) ===\n`);
console.log('rows'.padStart(8) + 'mount ms'.padStart(12) + 'retire ms'.padStart(12));
for (const n of sizes) {
  const b = best.get(n);
  if (!b) continue;
  console.log(String(n).padStart(8) + b.mountMs.toFixed(1).padStart(12) + b.retireMs.toFixed(1).padStart(12));
}

process.exit(failed ? 1 : 0);
