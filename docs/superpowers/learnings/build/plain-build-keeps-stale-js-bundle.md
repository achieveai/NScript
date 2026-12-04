---
title: A plain build keeps the old JS bundle after a compiler change
date: 2026-12-03
type: process
component: framework test bundles
tags: [bundle, stale, no-incremental, mutation, qunit]
applies_when:
  - A QUnit, e2e or benchmark result is used to judge a compiler or framework change
  - A fix is taken out, or put back, to see whether its test fails
status: applied
revalidate_when: The bundle projects list the compiler as a build input
---

## Problem

After a change to the compiler only, `dotnet build` of a test project finishes with 0 errors and leaves
`GeneratedScripts/*.js` as it was. The suites then pass or fail on the old code. It also works in
reverse: after a deliberate break is restored, the bundle on disk is still the broken one.

## What didn't work

- Building the project again: the bundle is not an output of the compiler project, so nothing runs.
- Trusting a green suite or a new file time without looking for the changed code in the bundle.
- `--no-incremental` on a project that a watch daemon has: the build asks the daemon first, and on its yes
  it skips the referenced projects and keeps the daemon's JS (`_NScriptWatchSync` in Sdk.targets).

## Solution

Check `nscript service --status` first. With a watch running, stop it (`nscript service --stop`) or add
`-p:NScriptWatchSync=false` to every build below. Solution builds and minified, uglified or optimized
builds never ask the daemon.

Build `Sources/Compiler/NScript` and `Sources/Compiler/JsCsc` in Debug, then every bundle project with
`--no-incremental`. Search the bundle for the changed code before running the suites. Do the same after
restoring a break.

## Why it works

`--no-incremental` runs Stage 1 and Stage 2 again, so the bundle comes from the compiler now on disk.
