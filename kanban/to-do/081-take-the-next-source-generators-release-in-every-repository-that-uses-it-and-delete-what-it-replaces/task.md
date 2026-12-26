# Take the next source generators release in every repository that uses it and delete what it replaces

## Description

The next release of TimeWarp.SourceGenerators changes what the repositories that use it need. Take it in the usual update wave and make the edits listed below in the same change.

## Depends on

- 065
- 070
- 073
- 074
- 075
- 076

It also waits for a TimeWarp.SourceGenerators release that contains those tasks. The release needs Steven's yes.

## Decisions

Steven decided on 2026-12-26:

- All five rules stop reporting on files that come from a NuGet package: TWA0004, TWA0023, TWA0055, TW0001 and TW0007.
- TWA0055 may carry a short built-in list of framework methods whose base must not be called. Only methods that two repositories already exempt go on it.
- A Design region that is wrapped around code does not allow the comments inside that code. timewarp-terminal turns the rule off for `source/` in its configuration, where it is visible.
- The `excluded_files` option of TW0001 and TW0007 is deleted. The 26 sections that use it change in the same package update.

## Checklist

- [ ] **RR-x-01:** Five of eight rules report on NuGet package source files; this blocked the Flexbox and Mediator refreshes.
- [ ] **RR-typestem-02:** Ten repositories declare the opt-out attribute themselves, 16 copies, though the package emits the TWA0055 one.
- [ ] **RR-basecall-02:** Framework bases that must not be called are re-listed per consumer, and the fix inserts the call.
- [ ] **RR-filerules-01:** `excluded_files` repeats what a `severity = none` section does, and escapes the suppression audit.
- [ ] **RR-regions-01:** One Design region around a whole file turns TWA0053 off; terminal does it in 104 files.

## Notes from the review

This is the usual update after a release, with these edits in the same change:

| From | Repositories | Edit |
|------|--------------|------|
| task 076 | ganda (17 sections), architecture (6), jaribu (3) | `excluded_files` becomes `severity = none`. **Required:** without it the build reports TW0007 again. The suppression baselines rise once |
| task 074 | terminal (104 files), jenzi (2 files) | Remove the comments, or turn TWA0053 off for those files |
| task 065 | flexbox, state, nuru | Delete the workarounds for package files, after a build shows which lines are still needed |
| task 070 | amuru, contracts, dev-tools, flexbox, jaribu, mediator, nuru, state, taratibu, terminal | Delete the copies of the attribute. Terminal's copy is public, so there it is a breaking change |
| task 073 | architecture, ganda, nuru, state | Delete the exemptions that are now built in |

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T21 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
