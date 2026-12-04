# Round 1 — general
**Date:** 2026-12-04
**Scope reviewed:** branch `task/052-twa0023-skips-implicit-interface-implementations` (HEAD a52de1f) vs merge base c51504c; TWA0023 implicit-interface and EventCallback skips, tests, docs, and version

## Summary

TWA0023 now skips a public property, and the parameters of a public method, when that member is the implicit implementation of a same-name member on `ContainingType.AllInterfaces` (`FindImplementationForInterfaceMember`). `Microsoft.AspNetCore.Components.EventCallback` and `EventCallback`1` join the existing metadata-name skip set beside `Action` and `Func`. The interface's own declaration stays checked. Version is 1.0.0-beta.21.

The goal restatement matches the task. "Public" and "of its containing type" follow the prescribed algorithm: an implicit implementation is public, and the task says to use `ContainingType.AllInterfaces`. The base-class member that implements an interface only a derived type declares is still checked; Design records that limit, and it is what that algorithm does. No misread.

The new tests cover both skips and the three required neighbours (non-interface method parameter, typed-id property, interface declaration with a bad name). `Flag` asserts an exact diagnostic count, so a skipped class property or parameter cannot hide in the neighbour case. The recorded negative check (5 diagnostics on the clean snippet, 7 on the neighbours when the interface skip is removed) matches those snippets, including the static abstract parameter. Recorded build, analyzer-test, and audit results cover the change. No product defect found.

## Issues

None.
