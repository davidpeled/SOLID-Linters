# solid-linters (agent plugin for Claude Code and GitHub Copilot)

Skills that add the SOLID linters to a project and set each rule's level, for
[`eslint-plugin-solid-principles`](../../packages/eslint-plugin), [`flake8-solid-principles`](../../packages/python-plugin)
and [`SolidPrinciples.Analyzers`](../../packages/csharp-analyzers). All levels live in one `solid.config.json`
that the three linters share; **error is the recommended level for every rule**.

## Install

The skills are plain [Agent Skills](https://agentskills.io) (`skills/<name>/SKILL.md`), and the same plugin folder
is listed in two marketplace files: `.claude-plugin/marketplace.json` for Claude Code and
`.github/plugin/marketplace.json` for GitHub Copilot.

**Claude Code**

```text
/plugin install solid-linters --marketplace davidpeled/solid-principles-linters
```

(Before Claude Code 2.1.275: `/plugin marketplace add davidpeled/solid-principles-linters`, then
`/plugin install solid-linters@solid-principles-linters`.)

**GitHub Copilot CLI**

```sh
copilot plugin marketplace add davidpeled/solid-principles-linters
copilot plugin install solid-linters@solid-principles-linters
```

**VS Code (Copilot Chat)**: turn on agent plugins and add the marketplace in your settings, then install
`solid-linters` from the plugin marketplace view:

```json
{
  "chat.plugins.enabled": true,
  "chat.plugins.marketplaces": ["davidpeled/solid-principles-linters"]
}
```

**Without plugin support** (Copilot cloud agent, other agents): copy the folders under `skills/` into your
repository's `.github/skills/` (Copilot), `.claude/skills/` (Claude Code) or `.agents/skills/`.

## Skills

| Skill                    | Use it to                                                                                       |
| ------------------------ | ----------------------------------------------------------------------------------------------- |
| `setup-solid-linters`    | Detect the languages in a repository, install the right linters, write `solid.config.json`      |
| `set-solid-rule-levels`  | Set rules to `error`, `warn` or `off` (presets: strict, defaults, advisory) and tune thresholds |
| `configure-eslint-solid` | Add the ESLint plugin to a flat config                                                          |
| `configure-python-solid` | Add the flake8 plugin or the `solid-lint` CLI                                                   |
| `configure-csharp-solid` | Add the NuGet analyzers through `Directory.Build.props`                                         |

Ask in your own words, for example "set up the SOLID linters in this repo" or "make every SOLID rule an
error"; Claude picks the skill.

## Levels

| Preset                   | Levels                                                             |
| ------------------------ | ------------------------------------------------------------------ |
| **strict (recommended)** | Every rule `error`                                                 |
| defaults                 | The packages' defaults: `SOL008` and `SOL009` error, the rest warn |
| advisory                 | Every rule `warn`                                                  |

The rule codes and options are in [`catalog/rules.json`](../../catalog/rules.json) and explained in
[docs/rules](../../docs/rules).
