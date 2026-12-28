import { readdir, lstat, readlink, symlink, unlink, mkdir, access } from 'node:fs/promises';
import { fileURLToPath } from 'node:url';
import path from 'node:path';

const root = fileURLToPath(new URL('../../', import.meta.url));
const canonical = path.join(root, '.agents/skills');
const destination = path.join(root, '.claude/skills');
const check = process.argv.includes('--check');
const names = (await readdir(canonical, { withFileTypes: true }))
  .filter(entry => entry.isDirectory()).map(entry => entry.name);
const changes = [];

await mkdir(destination, { recursive: true });

// Validate every destination before mutating links; local skills retain ownership.
for (const name of names) {
  await access(path.join(canonical, name, 'SKILL.md'));
  const target = `../../.agents/skills/${name}`;
  const link = path.join(destination, name);
  const stat = await lstat(link).catch(error => {
    if (error.code !== 'ENOENT') throw error;
    return undefined;
  });

  if (!stat) {
    changes.push({ link, target });
  } else if (!stat.isSymbolicLink() || await readlink(link) !== target) {
    throw new Error(`Destination conflict: ${link}`);
  }
}

for (const name of await readdir(destination)) {
  if (names.includes(name)) continue;
  const link = path.join(destination, name);

  // Only remove obsolete links with this tool's exact target convention.
  if ((await lstat(link)).isSymbolicLink()
      && await readlink(link) === `../../.agents/skills/${name}`) {
    changes.push({ link });
  }
}

if (check && changes.length) {
  throw new Error(`Skill links need synchronization: ${changes.map(change => change.link).join(', ')}`);
}

if (!check) {
  for (const { link, target } of changes) {
    if (target) await symlink(target, link, 'dir');
    else await unlink(link);
  }
}

console.log(`Validated ${names.length} shared skill links; ${changes.length} changes${check ? ' required' : ' applied'}.`);
