// Catalog gate. Run with `npm run check:catalog`; `npm run check` and CI run it too.
//
// catalog/rules.json is the single source of truth for every rule. Each package's own tests check that the
// package implements it (codes, names, options, defaults). This script checks the catalog itself and what is
// derived from it outside the packages:
//
//   - codes are `<prefix>NNN`, consecutive from 001, in order, never reused; names are unique kebab-case;
//   - every rule has a principle (SRP, OCP, LSP, ISP, DIP), a severity (warn or error) and a description;
//   - option names are snake_case; a default is a whole number, a boolean, a list of strings, or the same given per
//     language as { typescript, python, csharp };
//   - catalog/config.schema.json lists exactly the catalog's rule names;
//   - docs/rules/<name>.md exists for every rule, headed `# <code> <name>`, and names its principle and severity;
//   - the Claude Code plugin's `set-solid-rule-levels` skill lists every rule with its code, principle and default
//     severity, and its strict preset sets every rule; the Claude Code and Copilot marketplaces list the same
//     plugins, and agree with each plugin.json on name and version.
import { readdirSync, readFileSync } from "node:fs";
import path from "node:path";

const root = path.resolve(import.meta.dirname, "..");
const read = (file) => readFileSync(path.join(root, file), "utf8");

const PRINCIPLES = {
  SRP: "Single Responsibility",
  OCP: "Open-Closed",
  LSP: "Liskov Substitution",
  ISP: "Interface Segregation",
  DIP: "Dependency Inversion",
};
const SEVERITIES = new Set(["warn", "error"]);
const LANGUAGES = ["typescript", "python", "csharp"];

const problems = [];
const catalog = JSON.parse(read("catalog/rules.json"));
const prefix = catalog.prefix;
if (!/^[A-Z]{2,5}$/.test(prefix ?? ""))
  problems.push(`prefix must be 2-5 capital letters, not ${prefix}`);

/** Whether `value` is a valid plain default: a whole number, a boolean or a list of strings. */
const isPlainDefault = (value) =>
  Number.isInteger(value) ||
  typeof value === "boolean" ||
  (Array.isArray(value) && value.every((item) => typeof item === "string"));

const names = new Set();
catalog.rules.forEach((rule, index) => {
  const where = `catalog/rules.json: rules[${index}] (${rule.name ?? "?"})`;
  const report = (message) => problems.push(`${where}: ${message}`);

  const code = `${prefix}${String(index + 1).padStart(3, "0")}`;
  if (rule.code !== code) report(`code is ${rule.code}, expected ${code} (consecutive, in order)`);
  if (!/^[a-z]+(-[a-z]+)*$/.test(rule.name ?? "")) report("name must be kebab-case");
  if (names.has(rule.name)) report("name is used twice");
  names.add(rule.name);
  if (!(rule.principle in PRINCIPLES))
    report(`principle must be one of ${Object.keys(PRINCIPLES).join(", ")}`);
  if (!SEVERITIES.has(rule.severity)) report("severity must be warn or error");
  if (typeof rule.description !== "string" || rule.description.length < 10)
    report("needs a description");

  for (const [option, value] of Object.entries(rule.options ?? {})) {
    if (!/^[a-z]+(_[a-z]+)*$/.test(option)) report(`option ${option} must be snake_case`);
    const perLanguage =
      value !== null && typeof value === "object" && !Array.isArray(value) ? value : null;
    if (perLanguage) {
      const keys = Object.keys(perLanguage).sort();
      if (keys.join() !== [...LANGUAGES].sort().join())
        report(
          `option ${option} is given per language, so it needs exactly ${LANGUAGES.join(", ")}`,
        );
      for (const [language, given] of Object.entries(perLanguage)) {
        if (!isPlainDefault(given)) report(`option ${option}.${language} has an invalid default`);
      }
    } else if (!isPlainDefault(value)) {
      report(`option ${option} must default to a whole number, a boolean or a list of strings`);
    }
  }

  const doc = `docs/rules/${rule.name}.md`;
  let text;
  try {
    text = read(doc);
  } catch {
    report(`${doc} is missing`);
    return;
  }
  const lines = text.split("\n");
  if (lines[0] !== `# ${rule.code} ${rule.name}`)
    report(`${doc} must start with "# ${rule.code} ${rule.name}"`);
  if (!text.includes(PRINCIPLES[rule.principle] ?? "?")) report(`${doc} must name its principle`);
  if (!text.includes(`**Default severity:** ${rule.severity}.`))
    report(`${doc} must say "**Default severity:** ${rule.severity}."`);
});

const docs = readdirSync(path.join(root, "docs/rules")).filter(
  (file) => file.endsWith(".md") && file !== "README.md",
);
for (const file of docs) {
  if (!names.has(file.slice(0, -3))) problems.push(`docs/rules/${file} documents no catalog rule`);
}

const SKILL = "plugins/solid-linters/skills/set-solid-rule-levels/SKILL.md";
const skill = read(SKILL);
for (const rule of catalog.rules) {
  const row = `| ${rule.code} | \`${rule.name}\` | ${rule.principle} | ${rule.severity} |`;
  if (!skill.replace(/ {2,}/g, " ").includes(row))
    problems.push(`${SKILL}: the rules table needs the row "${row} ..."`);
  if (!skill.includes(`"${rule.name}": "error"`))
    problems.push(`${SKILL}: the strict preset must set "${rule.name}": "error"`);
}

// The same plugins are listed for Claude Code (.claude-plugin/) and GitHub Copilot (.github/plugin/); both point
// at the one plugin folder, whose plugin.json and skills both tools read.
const marketplace = JSON.parse(read(".claude-plugin/marketplace.json"));
const copilot = JSON.parse(read(".github/plugin/marketplace.json"));
const listing = (entries) =>
  JSON.stringify(
    entries.map(({ name, source, version, description }) => ({
      name,
      source,
      version,
      description,
    })),
  );
if (
  copilot.name !== marketplace.name ||
  listing(copilot.plugins) !== listing(marketplace.plugins)
) {
  problems.push(
    ".github/plugin/marketplace.json must list the same marketplace name and plugins (name, source, version, description) as .claude-plugin/marketplace.json",
  );
}
for (const entry of marketplace.plugins) {
  const manifest = JSON.parse(read(path.join(entry.source, ".claude-plugin/plugin.json")));
  if (manifest.name !== entry.name || manifest.version !== entry.version) {
    problems.push(
      `.claude-plugin/marketplace.json: ${entry.name}@${entry.version} does not match ${entry.source}/.claude-plugin/plugin.json (${manifest.name}@${manifest.version})`,
    );
  }
}

const schema = JSON.parse(read("catalog/config.schema.json"));
const listed = schema.properties?.rules?.propertyNames?.enum ?? [];
if ([...listed].sort().join() !== [...names].sort().join()) {
  problems.push(
    `catalog/config.schema.json: properties.rules.propertyNames.enum must list exactly the catalog's rules (${[...names].join(", ")})`,
  );
}

if (problems.length > 0) {
  console.error(`Catalog check failed:\n${problems.map((p) => `  - ${p}`).join("\n")}`);
  process.exit(1);
}
console.log(
  `Catalog OK: ${names.size} rules, ${prefix}001-${prefix}${String(names.size).padStart(3, "0")}`,
);
