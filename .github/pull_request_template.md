## What and why

<!-- What does this PR change, and why? Link the issue if there is one. -->

## Checklist

- [ ] `npm run check` passes locally
- [ ] Changeset added (`npm run changeset`, or `npx changeset add --empty` if nothing ships)
- [ ] Python or C# change: entry under `## Unreleased` in that package's `CHANGELOG.md`
- [ ] Or nothing users would notice ships: `no-changelog` label (CI requires one of these when a package's published files change)
- [ ] New rule: entry in `catalog/rules.json` (next free code) and `docs/rules/<name>.md`
- [ ] New or changed rule: same behaviour in all three plugins, or the difference is in the "What counts" table of `docs/rules/<name>.md`
- [ ] New or changed rule: tests (valid and invalid), doc pages, README rules tables, violation fixture in every `examples/*/billing-service-violations/`
- [ ] New or changed rule: benchmarks re-run and compared with each package's `bench/BASELINE.md`
- [ ] Rule, option or install change: agent plugin skills updated (`plugins/solid-linters/`) and its version bumped in `plugin.json` and both marketplaces
- [ ] Defaults stay overridable through `solid.config.json` and each plugin's native config
