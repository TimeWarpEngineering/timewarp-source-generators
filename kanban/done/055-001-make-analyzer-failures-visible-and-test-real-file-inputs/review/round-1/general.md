# Round 1 — general
**Date:** 2026-12-15
**Scope reviewed:** branch `task/055-001-make-analyzer-failures-visible-and-test-real-file` vs `master`, read against `## Goal (implementer restatement)`, the original checklist, and parent dispositions RR-x-02, RR-harness-03, and RR-files-04. Rubric: `tw-review-standards` Evidence policy and Review rubric.

## Summary

The driver now fails before either id filter when Roslyn reports AD0001, and `RunGenerators` fails when a generator throws. Global and per-tree option maps are distinct, keys use `AnalyzerConfigOptions.KeyComparer`, and the old single dictionary still applies to every tree. TW0001 is asserted on real paths for a bad basename, kebab and multi-dot kebab names, and `excluded_files`, including a tree-scoped exclusion. The console prints `exception.ToString()` and still returns 1 when any case fails. The restatement matches the original checklist. No findings.

## Issues

<!-- None. -->
