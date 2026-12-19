// Self-test for run-qunit.mjs: QUnit calls a suite that ran no tests a pass, so a suite whose
// bundle did not load once passed with exit 0 (B19). Runs the real harness on stand-in suites.

import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const __dirname = path.dirname(fileURLToPath(import.meta.url));

function runQUnit(suites) {
  const run = spawnSync(process.execPath, [path.join(__dirname, 'run-qunit.mjs')], {
    cwd: __dirname,
    env: { ...process.env, QUNIT_SUITES: JSON.stringify(suites) },
    encoding: 'utf8',
    timeout: 60_000,
  });
  return { status: run.status, output: run.stdout + run.stderr };
}

test('a suite with a missing script fails even when its tests pass', () => {
  const run = runQUnit([{ name: 'Missing', scripts: ['/test-fixtures/one-qunit-test.js', '/GeneratedScripts/__missing__.js'] }]);
  assert.equal(run.status, 1, run.output);
  assert.match(run.output, /Tests: 1 passed, 0 failed/);
  assert.match(run.output, /Not loaded: 404 \/GeneratedScripts\/__missing__\.js/);
});

test('an empty suite list fails', () => {
  const run = runQUnit([]);
  assert.equal(run.status, 1, run.output);
  assert.match(run.output, /QUNIT_SUITES/);
});

test('a suite that runs no tests fails', () => {
  const run = runQUnit([{ name: 'Empty', scripts: [] }]);
  assert.equal(run.status, 1, run.output);
  assert.match(run.output, /No tests ran/);
});

test('a suite whose tests pass passes', () => {
  const run = runQUnit([{ name: 'Fixture', scripts: ['/test-fixtures/one-qunit-test.js'] }]);
  assert.equal(run.status, 0, run.output);
  assert.match(run.output, /Tests: 1 passed, 0 failed/);
});

// #277: AsyncTestFinisherTests pairs a QUnit.todo with a continuation that checks it. These run
// the real Framework bundle, so build Debug first.
const FRAMEWORK = { name: 'Framework', scripts: ['/GeneratedScripts/Sunlight.Framework.Test.js'] };
const TODO = 'A Guard throw fails only its own test';
const CONTINUATION = 'After a Guard throw the fixture is gone and nothing fails later';
const ranLines = output => output.split(/\r?\n/).filter(line => line.startsWith('Ran: '));

test('a filter that selects both Guard tests runs every continuation check', () => {
  const run = runQUnit([{ ...FRAMEWORK, query: 'filter=Guard' }]);
  assert.equal(run.status, 0, run.output);
  const ran = ranLines(run.output);
  assert.ok(ran.some(line => line.includes(`> ${TODO} |`)), run.output);
  const continuation = ran.find(line => line.includes(`> ${CONTINUATION} |`));
  assert.match(continuation ?? '', /^Ran: pass \|/, run.output);
  assert.match(continuation, /the todo test recorded exactly one failure/);
  assert.doesNotMatch(continuation, /skipped/);
});

test('the Rerun link of the continuation runs it alone, and it passes', () => {
  const run = runQUnit([{ ...FRAMEWORK, clickFixture: '#pointer-capture-fixture', rerun: CONTINUATION }]);
  assert.equal(run.status, 0, run.output);
  assert.match(run.output, /Rerun: \?name=Framework&testId=\w+/);
  assert.match(run.output, /Tests: 1 passed, 0 failed/);
  const ran = ranLines(run.output);
  assert.equal(ran.length, 1, run.output);
  assert.match(ran[0], new RegExp(`^Ran: pass \\| .* > ${CONTINUATION} \\|`));
});
