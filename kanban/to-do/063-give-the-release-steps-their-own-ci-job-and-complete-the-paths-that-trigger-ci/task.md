# Give the release steps their own CI job and complete the paths that trigger CI

## Description

The only CI job holds the permission to ask for a NuGet publishing token, for every event, and it runs code from the branch. The list of paths that trigger CI also misses files that change the build, so some merges get no CI run and a release of them is refused.

## Checklist

- [ ] **RR-delivery-01:** Security: every pull request build runs in a job that may request the NuGet publishing token.
  - Where: `.github/workflows/workflow.yml:38-43`, with the login step at `:58-64`.
  - Fix: 1. Move login, probe and release into a `release` job that has `id-token: write` and runs only for `release` events and the probe. Leave `ci` with `contents: read`. 2. Someone who can push a branch can still edit the workflow file. To close that too, name a GitHub environment in the job and in the nuget.org policy, and limit the environment to release tags.
  - Note: `id-token: write` covers the only job, for every event, and that job runs code from the branch. Whether nuget.org would accept such a token was not checked
- [ ] **RR-delivery-02:** CI path lists omit files that change the build; such a merge gets no run and blocks the next release.
  - Where: `.github/workflows/workflow.yml:12-21`; `.tools/timewarp/dev-cli/dev.jsonc:13-18`.
  - Fix: add the omitted paths to the push filter and drop `:20`. Terminal's filter already lists the readme, the logo and the tool manifest. In `dev.jsonc`, add `.github/scripts/**` and replace `assets/**` with `assets/logo.png`, because the avatars are not packed.
  - Note: The filter omits `.editorconfig`, `BannedSymbols.txt`, the `.slnx`, the packed readme and logo, and others. The one missing run cited was not queried again

## Notes from the review

- The new `release` job holds login, probe and release, with `id-token: write`. The `ci` job keeps `contents: read` only. Keep the
  job in `workflow.yml`, because the nuget.org policy names that file.
- Give the job an `if` that compares `github.event_name` directly. The audit check reads that form.
- Push paths to add: `.editorconfig`, `BannedSymbols.txt`, `timewarp-source-generators.slnx`, `readme.md`, `assets/logo.png`,
  `.config/dotnet-tools.json`, `.github/scripts/**`. Delete `:20`. In `dev.jsonc`, add `.github/scripts/**` and narrow `assets/**` to
  the logo.
- **Optional, needs the owner's nuget.org account:** name a GitHub environment in the job and in the policy. Without it, someone who
  can push a branch can still edit the workflow file and ask for the token.
- **Done when** a DT case fails for a build file that is missing from the push filter, the `pull-request-id-token` audit warning is
  gone, and a probe run on master logs in.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 55e110f47.
- Change only what this card names. Stop before a release.
- Leave out the optional GitHub environment. It needs a change in Steven's nuget.org account.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T1 of the repository review in task 062. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

Short names from the review: DT is `tests/timewarp-source-generators-dev-cli-tests/`.
