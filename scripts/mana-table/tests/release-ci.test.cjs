const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const { REPO, WORKFLOWS, validateSource, validateComparison, readComparison, iosApplicability, assessJobs, inspect, waitForCI } = require('../wait-release-ci.cjs');
const SHA = 'a'.repeat(40), OTHER = 'b'.repeat(40);
function fixture(options = {}) {
  const calls = [], observed = new Map();
  const api = async resource => {
    calls.push(resource);
    if (resource.endsWith('/git/ref/heads/master')) return { object: { sha: options.master || SHA } };
    const file = WORKFLOWS.find(spec => resource.includes('/workflows/' + spec.file + '/runs'));
    if (file) {
      let runs = file.required || options.ios ? [{ id: 10 + WORKFLOWS.indexOf(file), run_attempt: options.attempt || 1,
        head_sha: SHA, head_branch: 'master', event: 'push', repository: { full_name: REPO },
        path: '.github/workflows/' + file.file, status: 'completed', conclusion: 'success', html_url: 'https://github.com/' + REPO + '/actions/runs/10' }] : [];
      if (options.runs) runs = options.runs(file, runs);
      for (const run of runs) observed.set(run.id, run);
      return { total_count: runs.length, workflow_runs: runs };
    }
    const detail = resource.match(/\/actions\/runs\/(\d+)$/);
    if (detail) { const run = observed.get(Number(detail[1])); return options.latest ? options.latest(run) : run; }
    const match = resource.match(/\/runs\/(\d+)\/jobs\?filter=latest&per_page=100$/);
    assert.ok(match, 'Unexpected API request ' + resource);
    const spec = WORKFLOWS[Number(match[1]) - 10];
    let jobs = spec.jobs.map(name => ({ name, run_id: Number(match[1]), head_sha: SHA, status: 'completed', conclusion: 'success' }));
    if (options.jobs) jobs = options.jobs(spec, jobs);
    return { total_count: jobs.length, jobs };
  };
  return { api, calls, repo: REPO, sha: SHA, iosRequired: !!options.iosRequired };
}
test('requires exact repository and full source before any request', async () => {
  assert.throws(() => validateSource('somewhere/else', SHA), /restricted/);
  for (const sha of ['', 'abc', SHA.toUpperCase()]) assert.throws(() => validateSource(REPO, sha), /SHA/);
  const f = fixture(); await assert.rejects(inspect({ ...f, repo: 'else/repo' }), /restricted/); assert.equal(f.calls.length, 0);
});

test('every CI lookup including the final master check shares one deadline', async () => {
  const f = fixture(), deadlines = [];
  const result = await waitForCI({ ...f, now: () => 100, timeoutMs: 400,
    api: (resource, options) => { deadlines.push(options.deadline); return f.api(resource); } });
  assert.equal(result.ready, true);
  assert.ok(deadlines.length > 5 && deadlines.every(deadline => deadline === 500));
  assert.ok(f.calls.at(-1).endsWith('/git/ref/heads/master'));
  const wrong = fixture({ master: OTHER });
  await assert.rejects(waitForCI({ ...wrong, now: () => 100, timeoutMs: 400,
    sleep: async () => assert.fail('Wrong source must fail immediately.') }), /Master advanced/);
  assert.equal(wrong.calls.length, 1);
});
test('accepts both full Java jobs and the shared-tooling context, never waits on native publication', async () => {
  const f = fixture(); const result = await inspect(f); assert.equal(result.ready, true);
  assert.deepEqual(result.evidence.map(x => x.state), ['passed', 'passed', 'optional']);
  assert.ok(f.calls.every(url => !url.includes('mana-table-native')));
});
test('missing required shared-tooling context remains pending', async () => {
  const f = fixture({ runs: (spec, runs) => spec.file === 'mana-table.yml' ? [] : runs });
  assert.equal((await inspect(f)).ready, false);
});
test('queued workflow remains pending without requesting nonexistent job evidence', async () => {
  const f = fixture({ runs: (spec, runs) => runs.map(r => ({ ...r, status: 'queued', conclusion: null })) });
  assert.equal((await inspect(f)).ready, false); assert.ok(!f.calls.some(url => url.includes('/jobs?')));
});
test('in-progress jobs cannot count as a green workflow', async () => {
  const f = fixture({ runs: (spec, runs) => runs.map(r => ({ ...r, status: 'in_progress', conclusion: null })) });
  assert.equal((await inspect(f)).ready, false);
});
test('a failed matrix job blocks before its sibling finishes', async () => {
  const f = fixture({ runs: (spec, runs) => runs.map(r => ({ ...r, status: 'in_progress', conclusion: null })),
    jobs: (spec, jobs) => jobs.map((j, i) => i ? { ...j, status: 'in_progress', conclusion: null } : { ...j, conclusion: 'failure' }) });
  await assert.rejects(inspect(f), /failed or skipped/);
});
test('every non-success completed conclusion blocks publication', async () => {
  for (const conclusion of ['failure', 'cancelled', 'skipped', 'neutral', 'timed_out', 'action_required', null]) {
    const f = fixture({ runs: (spec, runs) => runs.map(r => ({ ...r, conclusion })) });
    await assert.rejects(inspect(f), /failed/);
  }
});
test('a successful workflow must contain both Java versions', async () => {
  const f = fixture({ jobs: (spec, jobs) => spec.file === 'test-build.yaml' ? jobs.slice(0, 1) : jobs });
  await assert.rejects(inspect(f), /Missing required job: Test with Java 21/);
});
test('a skipped job blocks even when the enclosing workflow says success', async () => {
  const f = fixture({ jobs: (spec, jobs) => jobs.map(j => ({ ...j, conclusion: 'skipped' })) });
  await assert.rejects(inspect(f), /failed or skipped/);
});
test('wrong source, branch, event, workflow, or repository responses are rejected', async () => {
  for (const patch of [{ head_sha: OTHER }, { head_branch: 'feature' }, { event: 'pull_request' },
    { path: '.github/workflows/other.yml' }, { repository: { full_name: 'else/repo' } }]) {
    await assert.rejects(inspect(fixture({ runs: (spec, runs) => runs.map(r => ({ ...r, ...patch })) })), /Wrong source/);
  }
});
test('a wrong-source matrix job is rejected', async () => {
  await assert.rejects(inspect(fixture({ jobs: (spec, jobs) => jobs.map(j => ({ ...j, head_sha: OTHER })) })), /Job evidence/);
});
test('fresh latest jobs are used, with no dependency on an undocumented job attempt field', async () => {
  const f = fixture({ attempt: 2 }); assert.equal((await inspect(f)).ready, true);
  assert.ok(f.calls.some(url => url.includes('/jobs?filter=latest')));
});
test('a repaired failed-job rerun retains successful jobs from the earlier attempt', async () => {
  const f = fixture({ attempt: 2, jobs: (spec, jobs) => jobs.map((j, index) => ({ ...j, run_attempt: index ? 2 : 1 })) });
  assert.equal((await inspect(f)).ready, true);
});
test('a rerun started during job inspection must wait for its current attempt', async () => {
  const f = fixture({ latest: run => ({ ...run, run_attempt: 2, status: 'in_progress', conclusion: null }) });
  assert.equal((await inspect(f)).ready, false);
});
test('a newly failed attempt during final inspection blocks publication', async () => {
  await assert.rejects(inspect(fixture({ latest: run => ({ ...run, run_attempt: 2, conclusion: 'failure' }) })), /failed/);
});
test('an observed failed iOS run blocks even when path inference made it optional', async () => {
  const f = fixture({ ios: true, runs: (spec, runs) => spec.required ? runs : runs.map(r => ({ ...r, conclusion: 'failure' })) });
  await assert.rejects(inspect(f), /ios-compat-gate.yml failed/);
});
test('applicable but missing iOS run waits instead of treating absence as success', async () => {
  assert.equal((await inspect(fixture({ iosRequired: true }))).ready, false);
  assert.equal((await inspect(fixture({ iosRequired: true, ios: true }))).ready, true);
});
test('iOS applicability includes root/nested POMs, renames, deletion paths, and capped diffs', () => {
  for (const filename of ['pom.xml', 'forge-api/pom.xml', 'forge-api/X.java', 'forge-gui-ios/a', '.github/workflows/ios-compat-gate.yml'])
    assert.equal(iosApplicability({ files: [{ filename, status: 'removed' }] }), true);
  assert.equal(iosApplicability({ files: [{ filename: 'new.txt', previous_filename: 'old.java' }] }), true);
  assert.equal(iosApplicability({ files: Array.from({ length: 300 }, () => ({ filename: 'readme.txt' })) }), true);
  assert.equal(iosApplicability({ files: [{ filename: 'mana-native/A.cs' }] }), false);
  assert.throws(() => iosApplicability({}), /comparison/);
});
test('real compare response shape binds base and final commit without a head_commit field', () => {
  validateComparison({ base_commit: { sha: OTHER }, status: 'ahead', total_commits: 2, commits: [{ sha: 'c'.repeat(40) }, { sha: SHA }] }, OTHER, SHA);
});
test('compare rejects another base, terminal source, or diverged history', () => {
  const comparison = { base_commit: { sha: OTHER }, status: 'ahead', total_commits: 1, commits: [{ sha: SHA }] };
  assert.throws(() => validateComparison({ ...comparison, base_commit: { sha: SHA } }, OTHER, SHA), /another base/);
  assert.throws(() => validateComparison({ ...comparison, commits: [{ sha: OTHER }] }, OTHER, SHA), /another head/);
  assert.throws(() => validateComparison({ ...comparison, status: 'diverged' }, OTHER, SHA), /diverged/);
});
test('a fabricated head_commit field cannot substitute for complete comparison evidence', () => {
  assert.throws(() => validateComparison({ base_commit: { sha: OTHER }, status: 'ahead', head_commit: { sha: SHA } }, OTHER, SHA), /incomplete/);
});
test('truncated comparison history blocks even if its last returned commit looks correct', () => {
  assert.throws(() => validateComparison({ base_commit: { sha: OTHER }, status: 'ahead', total_commits: 251,
    commits: Array.from({ length: 250 }, () => ({ sha: SHA })) }, OTHER, SHA), /incomplete/);
});
test('identical compare is accepted only for the exact same source and empty history', () => {
  const comparison = { base_commit: { sha: SHA }, status: 'identical', total_commits: 0, commits: [] };
  validateComparison(comparison, SHA, SHA);
  assert.throws(() => validateComparison(comparison, SHA, OTHER), /another head/);
});

function comparisonPages(total = 1215, alter = page => page) {
  const calls = [], files = [{ filename: 'README.md' }];
  const commits = Array.from({ length: total }, (_, index) => ({ sha: index === total - 1 ? SHA : (index + 1).toString(16).padStart(40, '0') }));
  const api = async (resource, options) => {
    calls.push({ resource, deadline: options.deadline });
    const match = resource.match(new RegExp('^/repos/' + REPO + '/compare/' + OTHER + '\\.\\.\\.' + SHA + '\\?per_page=100&page=([1-9][0-9]*)$'));
    assert.ok(match, 'Every page must pin the exact repository, base, head and page size.');
    const page = Number(match[1]);
    return alter({ base_commit: { sha: OTHER }, merge_base_commit: { sha: OTHER }, status: 'ahead',
      total_commits: total, ahead_by: total, behind_by: 0,
      commits: commits.slice((page - 1) * 100, page * 100), ...(page === 1 ? { files } : {}) }, page);
  };
  return { api, calls, files, commits, repo: REPO, before: OTHER, sha: SHA, deadline: 500, now: () => 100 };
}

test('1215 compared commits are read once in API page order with one shared deadline and the first file list', async () => {
  const f = comparisonPages();
  const comparison = await readComparison(f);
  assert.deepEqual(comparison.commits, f.commits);
  assert.equal(comparison.files, f.files);
  assert.equal(comparison.total_commits, 1215);
  assert.equal(f.calls.length, 13);
  assert.deepEqual(f.calls.map(call => Number(call.resource.match(/page=(\d+)$/)[1])), Array.from({ length: 13 }, (_, i) => i + 1));
  assert.ok(f.calls.every(call => call.deadline === 500));
  assert.equal(iosApplicability(comparison), false);
});

test('capped first-page files still require iOS when all later pages omit files', async () => {
  const f = comparisonPages(201, (data, page) => page === 1 ? { ...data, files: Array.from({ length: 300 }, () => ({ filename: 'README.md' })) } : data);
  assert.equal(iosApplicability(await readComparison(f)), true);
  assert.equal(f.calls.length, 3);
});

test('comparison requires exact source inputs and a shared deadline before its first request', async () => {
  for (const patch of [{ repo: 'else/repo' }, { sha: SHA.toUpperCase() }, { before: 'short' },
    { before: '0'.repeat(40) }, { deadline: NaN }]) {
    const f = comparisonPages();
    await assert.rejects(readComparison({ ...f, ...patch }), /restricted|SHA|deadline/);
    assert.equal(f.calls.length, 0);
  }
});

test('the maximum admitted history uses exactly100 pages and a failed page never yields partial readiness', async () => {
  const maximum = comparisonPages(10000);
  assert.equal((await readComparison(maximum)).commits.length, 10000);
  assert.equal(maximum.calls.length, 100);
  const failed = comparisonPages();
  await assert.rejects(readComparison({ ...failed, api: async (...args) => {
    const page = await failed.api(...args);
    if (failed.calls.length === 2) throw new Error('HTTP 403');
    return page;
  } }), /HTTP 403/);
  assert.equal(failed.calls.length, 2);
});

test('comparison reads the last full page once and handles a genuinely identical source', async () => {
  const full = comparisonPages(200); await readComparison(full); assert.equal(full.calls.length, 2);
  const calls = [];
  const identical = await readComparison({ repo: REPO, before: SHA, sha: SHA, deadline: 500, now: () => 100,
    api: async (resource, options) => { calls.push({ resource, options }); return {
      base_commit: { sha: SHA }, merge_base_commit: { sha: SHA }, status: 'identical', total_commits: 0,
      ahead_by: 0, behind_by: 0, commits: [], files: [] }; } });
  assert.equal(calls.length, 1); assert.equal(identical.commits.length, 0);
});

test('a missing, short, oversized, duplicate or malformed comparison page fails closed', async () => {
  const variants = [
    data => ({ ...data, commits: undefined }),
    data => ({ ...data, commits: data.commits.slice(1) }),
    data => ({ ...data, commits: [...data.commits, { sha: 'c'.repeat(40) }] }),
    data => ({ ...data, commits: [{ sha: '1'.padStart(40, '0') }, ...data.commits.slice(1)] }),
    data => ({ ...data, commits: [{ sha: 'not-a-full-sha' }, ...data.commits.slice(1)] }),
    data => ({ ...data, commits: [{ sha: OTHER }, ...data.commits.slice(1)] }),
  ];
  for (const variant of variants) {
    const f = comparisonPages(201, (data, page) => page === 2 ? variant(data) : data);
    await assert.rejects(readComparison(f), /history|duplicate|identity/);
    assert.equal(f.calls.length, 2, 'No later page may hide the first invalid page.');
  }
});

test('every page binds the same base, merge base, status, totals and ahead/behind metadata', async () => {
  for (const patch of [{ base_commit: { sha: SHA } }, { merge_base_commit: { sha: SHA } }, { status: 'diverged' },
    { status: 'identical' }, { total_commits: 202, ahead_by: 202 }, { ahead_by: 202 }, { behind_by: 1 }]) {
    const f = comparisonPages(201, (data, page) => page === 2 ? { ...data, ...patch } : data);
    await assert.rejects(readComparison(f), /base|diverged|metadata/);
    assert.equal(f.calls.length, 2);
  }
});

test('the final page cannot invent, omit or substitute the requested head', async () => {
  const f = comparisonPages(201, (data, page) => page === 3 ? { ...data, commits: [{ sha: 'c'.repeat(40) }] } : data);
  await assert.rejects(readComparison(f), /another head/);
  const duplicate = comparisonPages(201, (data, page) => page === 1 ? { ...data, commits: [data.commits[0], data.commits[0], ...data.commits.slice(2)] } : data);
  await assert.rejects(readComparison(duplicate), /duplicate/);
});

test('comparison bounds reject excessive history, invalid files and deadline expiry without reading onward', async () => {
  for (const total of [10001, -1, 1.5]) {
    const f = comparisonPages(201, data => ({ ...data, total_commits: total, ahead_by: total }));
    await assert.rejects(readComparison(f), /bounded/); assert.equal(f.calls.length, 1);
  }
  for (const files of [undefined, [{ filename: 3 }], Array.from({ length: 301 }, () => ({ filename: 'README.md' }))]) {
    const f = comparisonPages(201, (data, page) => page === 1 ? { ...data, files } : data);
    await assert.rejects(readComparison(f), /files|changed-file/); assert.equal(f.calls.length, 1);
  }
  const lateFiles = comparisonPages(201, (data, page) => page === 2 ? { ...data, files: [{ filename: 'late.java' }] } : data);
  await assert.rejects(readComparison(lateFiles), /Later/);
  const expired = comparisonPages();
  await assert.rejects(readComparison({ ...expired, now: () => 500 }), /deadline/); assert.equal(expired.calls.length, 0);
  let tick = 100; const during = comparisonPages();
  await assert.rejects(readComparison({ ...during, now: () => tick, api: async (...args) => { const data = await during.api(...args); tick = 500; return data; } }), /deadline/);
  assert.equal(during.calls.length, 1);
});
test('master advancing blocks before checks and immediately before returning ready', async () => {
  await assert.rejects(inspect(fixture({ master: OTHER })), /Master advanced/);
  const f = fixture(); let masterReads = 0;
  const api = async url => url.endsWith('/git/ref/heads/master') && ++masterReads === 2 ? { object: { sha: OTHER } } : f.api(url);
  await assert.rejects(waitForCI({ ...f, api }), /Master advanced/);
});
test('waits pending then succeeds with a fresh exact-source snapshot', async () => {
  let tick = 0; const snapshots = [], missing = fixture({ runs: () => [] }), ready = fixture();
  const api = url => (tick ? ready.api(url) : missing.api(url));
  const result = await waitForCI({ ...ready, api, now: () => tick, sleep: async ms => { tick += ms; }, pollMs: 20, timeoutMs: 100, report: x => snapshots.push(x.ready) });
  assert.equal(result.ready, true); assert.deepEqual(snapshots, [false, true]);
});
test('bounded timeout rejects permanently missing checks with no real sleeping', async () => {
  let tick = 0; const f = fixture({ runs: () => [] });
  await assert.rejects(waitForCI({ ...f, now: () => tick, sleep: async ms => { tick += ms; }, pollMs: 20, timeoutMs: 100 }), /Timed out/);
  assert.equal(tick, 100);
});
test('network/API errors fail closed rather than manufacturing green evidence', async () => {
  await assert.rejects(inspect({ ...fixture(), api: async () => { throw new Error('HTTP 403'); } }), /HTTP 403/);
});
test('incomplete result pages and duplicate observed failure cannot be hidden', async () => {
  const f = fixture(); const api = async url => { const r = await f.api(url); return r.workflow_runs ? { ...r, total_count: 100 } : r; };
  await assert.rejects(inspect({ ...f, api }), /Incomplete/);
  const duplicate = fixture({ runs: (spec, runs) => runs.length ? [...runs, { ...runs[0], id: 99, conclusion: 'failure' }] : runs });
  await assert.rejects(inspect(duplicate), /failed/);
});

function nativeJobs(filename = 'mana-table-native-release.yml') {
  const workflow = fs.readFileSync(path.join(__dirname, '../../../.github/workflows', filename), 'utf8').replace(/\r\n/g, '\n');
  const source = workflow.slice(workflow.indexOf('\njobs:\n') + '\njobs:\n'.length);
  const headings = [...source.matchAll(/^  ([a-z][\w-]*):[ \t]*$/gm)];
  return new Map(headings.map((heading, index) => [heading[1], source.slice(heading.index, headings[index + 1]?.index)]));
}
function dependencies(job) {
  const declaration = job.match(/^    needs:\s*(.+)$/m);
  assert.ok(declaration, 'Required native job must declare its prerequisites.');
  return declaration[1].replace(/^\[|\]$/g, '').split(',').map(value => value.trim());
}
function jobSteps(job) {
  const headings = [...job.matchAll(/^      - (?:name|uses):.+$/gm)];
  return headings.map((heading, index) => job.slice(heading.index, headings[index + 1]?.index));
}
function checkoutStep(job) {
  const steps = jobSteps(job).filter(step => /uses: actions\/checkout@/.test(step));
  assert.equal(steps.length, 1, 'Each native job must select its source checkout once.');
  return steps[0];
}
function sparseDirectories(job) {
  const checkout = checkoutStep(job);
  assert.match(checkout, /^          persist-credentials: false$/m);
  assert.match(checkout, /^          sparse-checkout-cone-mode: true$/m, 'Ancestor build scripts and root configuration rely on cone mode.');
  assert.doesNotMatch(checkout, /^          filter:/m, 'An explicit filter overrides checkout action sparse selection.');
  const declaration = checkout.match(/^          sparse-checkout: ([^\n]+)$/m);
  assert.ok(declaration, 'Declare the consumer source directories explicitly.');
  if (declaration[1] !== '|') return [declaration[1]];
  const selected = checkout.match(/^          sparse-checkout: \|\n((?:^            [^\n]+\n?)+)/m);
  assert.ok(selected, 'The sparse directory block must not be empty.');
  return selected[1].trim().split('\n').map(line => line.trim());
}
test('native consumers check out only their source dependencies while producers and publisher remain full', () => {
  const jobs = nativeJobs();
  const cases = [
    ['native-verification', jobs.get('native-verification'), ['mana-native/ci']],
    ['mixed-game-qualification', jobs.get('mixed-game-qualification'), ['mana-native/ci', 'scripts/mana-table']],
    ['native-ui', jobs.get('native-ui'), ['mana-native/ci']],
    ['installer-lifecycle', jobs.get('installer-lifecycle'), ['mana-native/ci', 'mana-native/installer']],
    ['managed-updates', jobs.get('managed-updates'), ['mana-native/ci', 'mana-native/installer']],
    ['update-installer', jobs.get('update-installer'), ['mana-native/ci', 'mana-native/installer']],
    ['sdk-updates', jobs.get('sdk-updates'), ['mana-native/ci', 'mana-native/updates', 'mana-native/Mana.Update.Lifecycle.Tests', 'mana-native/Mana.Client', 'mana-native/Mana.Contracts', 'mana-native/Mana.Runtime']],
    ['production installer', nativeJobs('mana-table-native-installer.yml').get('build'), ['mana-native/ci', 'mana-native/installer', 'scripts/mana-table']]
  ];
  for (const [name, job, directories] of cases)
    assert.deepEqual(sparseDirectories(job).sort(), [...directories].sort(), `${name} must retain exactly its audited source dependencies.`);
  for (const name of ['checks', 'tools', 'package', 'publish'])
    assert.doesNotMatch(checkoutStep(jobs.get(name)), /^          (?:sparse-checkout(?:-cone-mode)?|filter):/m,
      `${name} retains its complete source checkout, including the package producer's clean-tree and git archive authority.`);
});
test('the SDK lifecycle sparse checkout includes every transitive project reference', () => {
  const root = path.resolve(__dirname, '../../..');
  const directories = sparseDirectories(nativeJobs().get('sdk-updates'));
  const seen = new Set();
  function visit(project) {
    const relative = path.relative(root, project).replaceAll(path.sep, '/');
    assert.ok(directories.some(directory => relative.startsWith(directory + '/')),
      `The SDK lifecycle needs a reviewed sparse directory for ${relative}.`);
    if (seen.has(project)) return;
    seen.add(project);
    const xml = fs.readFileSync(project, 'utf8').replace(/<!--[\s\S]*?-->/g, '');
    for (const match of xml.matchAll(/<ProjectReference\b[^>]*\bInclude\s*=\s*(["'])([^"']+)\1/g)) {
      assert.doesNotMatch(match[2], /\$\(|[?*;]/, 'Dynamic project references require an explicit sparse dependency review.');
      visit(path.resolve(path.dirname(project), match[2].replaceAll('\\', '/')));
    }
  }
  visit(path.join(root, 'mana-native/Mana.Update.Lifecycle.Tests/Mana.Update.Lifecycle.Tests.csproj'));
});
test('native consumers receive only their required pinned tool archives', () => {
  const jobs = nativeJobs(), producer = jobs.get('tools');
  const artifact = kind => `mana-native-tools-${kind}-\${{ github.sha }}`;
  const producers = jobSteps(producer).filter(step => /uses: actions\/upload-artifact@/.test(step));
  assert.deepEqual(producers.map(step => step.match(/^          name: (.+)$/m)?.[1]).sort(),
    ['graphics', 'installer', 'update'].map(artifact).sort(), 'Publish every tool type once, without a combined archive.');
  const directories = [];
  for (const [kind, script, flag] of [['graphics', 'tools.ps1', '-Graphics'], ['installer', 'tools.ps1', '-Installer'], ['update', 'update-tools.ps1', null]]) {
    const upload = producers.find(step => step.includes(`name: ${artifact(kind)}\n`));
    const directory = upload.match(/^          path: ([^\n]+)$/m)?.[1].replace(/\/$/, '');
    assert.ok(directory?.startsWith('dist/'), `${kind} must share its own prepared directory.`);
    directories.push(directory);
    const command = producer.split('\n').find(line => line.trim().startsWith(`./mana-native/ci/${script} `) && line.includes(`-Directory ${directory} `));
    assert.ok(command?.includes('-DownloadOnly'), `${kind} must come from the pinned download verifier.`);
    if (flag) {
      assert.ok(command.split(/\s+/).includes(flag), `${kind} must select its actual tool files.`);
      assert.ok(!command.split(/\s+/).includes(flag === '-Graphics' ? '-Installer' : '-Graphics'), `${kind} must omit unrelated tool files.`);
    }
    assert.match(upload, /if-no-files-found: error/);
  }
  assert.equal(new Set(directories).size, 3, 'Tool types must not upload the same combined directory.');
  const consumers = [
    ['native-verification', jobs.get('native-verification'), [], ['package']],
    ['mixed-game-qualification', jobs.get('mixed-game-qualification'), [], ['package']],
    ['native-ui', jobs.get('native-ui'), ['graphics'], ['package', 'tools']],
    ['installer-lifecycle', jobs.get('installer-lifecycle'), ['graphics', 'installer'], ['package', 'tools']],
    ['update-installer', jobs.get('update-installer'), ['installer'], ['tools']],
    ['managed-updates', jobs.get('managed-updates'), ['installer', 'update'], ['package', 'tools']],
    ['sdk-updates', jobs.get('sdk-updates'), ['update'], ['tools']],
    ['production installer', nativeJobs('mana-table-native-installer.yml').get('build'), ['installer', 'update'], null]
  ];
  for (const [name, job, kinds, prerequisites] of consumers) {
    const downloads = jobSteps(job).filter(step => /uses: actions\/download-artifact@/.test(step));
    const selected = downloads.map(step => step.match(/^          name: (.+)$/m)?.[1]).filter(value => value?.startsWith('mana-native-tools'));
    assert.deepEqual(selected.sort(), kinds.map(artifact).sort(), `${name} must not transfer unrelated tool archives.`);
    for (const kind of kinds) {
      const download = downloads.find(step => step.includes(`name: ${artifact(kind)}\n`));
      assert.match(download, /^          path: dist\/ci-tools\/?$/m, `${name} must restore ${kind} where the verifier consumes it.`);
    }
    if (prerequisites) assert.deepEqual(dependencies(job).sort(), prerequisites, `${name} retains its required production prerequisites.`);
  }
});
test('the producer builds the source-bound harness before sharing immutable artifacts for verification', () => {
  const producer = nativeJobs().get('package');
  const steps = jobSteps(producer);
  function onlyStep(pattern, description) {
    const matches = steps.map((source, index) => ({ source, index })).filter(step => pattern.test(step.source));
    assert.equal(matches.length, 1, `${description} must run once.`);
    return matches[0];
  }
  const build = onlyStep(/dotnet build mana-native\/Mana.Table.Tests\/Mana.Table.Tests.csproj /, 'Build the source-bound harness');
  const wait = onlyStep(/run: node scripts\/mana-table\/wait-ci-engine.cjs/, 'Find the exact-source engine');
  const verify = onlyStep(/node scripts\/mana-table\/ci-engine-artifact.cjs verify/, 'Verify the downloaded engine');
  const packaged = onlyStep(/\.\/mana-native\/package.ps1 -Release /, 'Build the clean production package');
  assert.ok(wait.index < verify.index && verify.index < packaged.index, 'Packaging must use the verified engine.');
  assert.doesNotMatch(producer, /--smoke-[\w-]+/, 'Controlled tests must not delay artifact sharing.');
  assert.ok(build.index < wait.index, 'Compile the harness while Java produces its engine.');
  assert.match(build.source, /"-p:Version=\$env:MANA_RELEASE_VERSION" "-p:InformationalVersion=\$env:MANA_RELEASE_VERSION\+\$env:GITHUB_SHA"/);
  assert.match(build.source, /dotnet build [^\n]+\n\s+if \(\$LASTEXITCODE -ne 0\) \{ throw /);
  assert.match(build.source, /phase='harness-build'; seconds=\$elapsed.Elapsed.TotalSeconds/);
  const manifest = onlyStep(/Set-Content dist\/ci-harness-manifest.json/, 'Bind the checked harness');
  const shared = onlyStep(/name: mana-native-ui-inputs-/, 'Share the checked harness');
  assert.ok(packaged.index < manifest.index && manifest.index < shared.index,
    'Publish the immutable harness only after overlaying the actual packaged assemblies.');
  assert.match(packaged.source, /foreach \(\$name in @\('Mana.AI','Mana.Planning','Mana.Contracts','Mana.Runtime','Mana.Forge'\)\)/);
  assert.match(packaged.source, /Copy-Item "dist\/package\/\$name.dll" dist\/harness/);
  assert.match(shared.source, /dist\/forge-engine-fixtures.jar/);
  assert.match(shared.source, /dist\/ci-source-receipt.json/);
});
test('package timing evidence survives failure without becoming an immutable product input', () => {
  const steps = jobSteps(nativeJobs().get('package'));
  const evidence = steps.filter(step => /name: mana-native-package-evidence-/.test(step));
  assert.equal(evidence.length, 1, 'Use the existing package evidence upload.');
  assert.match(evidence[0], /if: always\(\)/);
  assert.match(evidence[0], /^            dist\/package-timings.jsonl$/m);
  for (const step of steps.filter(step => /name: mana-native-(?:ui|installer)-inputs-/.test(step))) {
    assert.doesNotMatch(step, /timings/, 'Timing rows are diagnostics, not consumer provenance.');
  }
  const checks = nativeJobs().get('checks');
  assert.match(checks, /powershell.exe -NoProfile -NonInteractive -ExecutionPolicy Bypass -File mana-native\/ci\/test-phase-timing.ps1\n\s+if \(\$LASTEXITCODE -ne 0\) \{ throw /);
  const fixtures = fs.readFileSync(path.join(__dirname, '../../../mana-native/ci/test-native-ci.ps1'), 'utf8');
  assert.match(fixtures, /Join-Path \$PSScriptRoot 'test-phase-timing.ps1'/);
});

test('a closed two-suite matrix preserves every controlled and real-engine check against immutable artifacts', () => {
  const verification = nativeJobs().get('native-verification');
  assert.deepEqual(dependencies(verification), ['package'], 'Both suites can run alongside installer and UI verification.');
  assert.match(verification, /strategy:\n      fail-fast: false\n      matrix:\n        suite: \[presentation, engine\]/);
  assert.doesNotMatch(verification, /^        (?:include|exclude):/m, 'The matrix cannot add or omit a required suite.');
  assert.doesNotMatch(verification, /\bcontinue-on-error:/, 'A failing suite must fail the required matrix aggregate.');
  assert.match(verification, /^    timeout-minutes: 20$/m, 'The mixed-lobby journey must stay within the existing verification job budget.');
  assert.match(verification, /^      MANA_RELEASE_VERSION: 0\.2\.\$\{\{ github.run_number \}\}$/m);
  assert.match(verification, /^      MANA_VERIFICATION_SUITE: \$\{\{ matrix.suite \}\}$/m);
  assert.doesNotMatch(verification, /dotnet (?:build|publish)|mvn |package\.ps1 -Release|name: package-source.zip|name: mana-native-tools-/,
    'Verify the immutable artifacts without rebuilding or transferring unrelated source/tools.');
  assert.match(verification, /name: mana-native-ui-inputs-\$\{\{ github.sha \}\}\n          path: dist\/ci-inputs\n          digest-mismatch: error/);
  assert.match(verification, /name: package-windows-x64.zip\n          path: dist\/ci-inputs\n          skip-decompress: true\n          digest-mismatch: error/);
  const steps = jobSteps(verification);
  const restores = steps.filter(step => /restore-package\.ps1 @restore/.test(step));
  const runs = steps.filter(step => /--smoke-headless-engine\b/.test(step));
  assert.equal(restores.length, 1); assert.equal(runs.length, 1);
  assert.ok(steps.indexOf(restores[0]) < steps.indexOf(runs[0]), 'Verify transferred bytes before running either suite.');
  assert.match(restores[0], /\$restore = @\{ Directory='dist\/ci-inputs'; RequireHarness=\$true \}/);
  assert.match(restores[0], /'presentation' \{ \}\n\s+'engine' \{ \$restore.RequireEngineLauncher = \$true \}/);
  for (const step of [restores[0], runs[0]]) {
    assert.equal([...step.matchAll(/switch -CaseSensitive \(\$env:MANA_VERIFICATION_SUITE\)/g)].length, 1);
    assert.match(step, /default \{ throw "Unknown native verification suite: \$env:MANA_VERIFICATION_SUITE" \}/,
      'Empty, unknown and differently cased suites must never pass without executing their checks.');
  }
  const independent = ['presentation', 'headless-presentation', 'headless-clutter', 'headless-priority-flow'].map(mode => '--smoke-' + mode);
  assert.deepEqual([...verification.matchAll(/--smoke-[\w-]+/g)].map(match => match[0]), [...independent, '--smoke-headless-engine'],
    'Run every existing controlled mode and the complete real-engine journey exactly once.');
  assert.equal([...verification.matchAll(/--smoke\b(?!-)/g)].length, 1, 'The existing four-client NativeSmoke journey must also run exactly once.');
  const modes = runs[0].match(/foreach \(\$mode in @\(([^)]*)\)\)/);
  assert.ok(modes, 'The presentation suite must execute its complete declared inventory.');
  assert.deepEqual([...modes[1].matchAll(/'([^']+)'/g)].map(match => match[1]), independent);
  assert.match(runs[0], /dotnet \.\/dist\/ci-inputs\/harness\/Mana.Table.Tests.dll \$mode --profile \("dist\/" \+ \$mode.Substring\(8\) \+ "-checks"\)\n\s+if \(\$LASTEXITCODE -ne 0\) \{ throw /,
    'Each controlled mode keeps its profile and must stop the suite on failure.');
  assert.match(runs[0], /phase=\$mode; seconds=\$elapsed.Elapsed.TotalSeconds/);
  assert.match(runs[0], /--engine-jar \$env:MANA_NATIVE_FIXTURE_LAUNCHER/);
  assert.match(runs[0], /--production-engine-jar \(Join-Path \$env:MANA_NATIVE_PACKAGE 'engine\/forge-engine.jar'\)/);
  assert.match(runs[0], /--engine-resources \(Join-Path \$env:MANA_NATIVE_PACKAGE 'engine'\)/);
  assert.match(runs[0], /--source-revision \$env:GITHUB_SHA --source-manifest dist\/ci-inputs\/ci-engine-manifest.json/);
  assert.match(runs[0], /--profile dist\/headless-engine-checks\n\s+if \(\$LASTEXITCODE -ne 0\) \{ throw /);
  assert.match(runs[0], /dotnet \.\/dist\/ci-inputs\/harness\/Mana.Table.Tests.dll --smoke --engine-jar \(Join-Path \$env:MANA_NATIVE_PACKAGE 'engine\/forge-engine.jar'\) --engine-resources \(Join-Path \$env:MANA_NATIVE_PACKAGE 'engine'\) --profile dist\/mixed-lobby-checks\n\s+if \(\$LASTEXITCODE -ne 0\) \{ throw /,
    'The four-client TCP/mixed-lobby journey must use the verified production engine, not the fixture launcher, and fail the same required job.');
  assert.ok(runs[0].indexOf('--profile dist/headless-engine-checks') < runs[0].indexOf('--profile dist/mixed-lobby-checks'),
    'The existing headless suite remains required before the additional mixed-lobby command.');
  const acquisition = [...runs[0].matchAll(/^\s+dotnet \.\/dist\/ci-inputs\/harness\/Mana.Table.Tests.dll --ai-library-acquisition-journey[^\n]+$/gm)];
  assert.equal(acquisition.length, 1, 'One actual baseline/candidate acquisition journey must run in the required engine suite.');
  assert.match(acquisition[0][0], /--fixture-mode bundle --engine-jar \$env:MANA_NATIVE_FIXTURE_LAUNCHER/);
  assert.match(acquisition[0][0], /--production-engine-jar \(Join-Path \$env:MANA_NATIVE_PACKAGE 'engine\/forge-engine.jar'\)/);
  assert.match(acquisition[0][0], /--engine-resources \(Join-Path \$env:MANA_NATIVE_PACKAGE 'engine'\)/);
  assert.match(acquisition[0][0], /--source-revision \$env:GITHUB_SHA --source-manifest dist\/ci-inputs\/ci-engine-manifest.json --profile dist\/library-acquisition-checks$/);
  assert.match(runs[0], /--profile dist\/library-acquisition-checks\n\s+if \(\$LASTEXITCODE -ne 0\) \{ throw 'Actual baseline\/candidate library acquisition continuation failed\.' \}/,
    'A failed actual acquisition must stop verification before the mixed-lobby and campaign checks.');
  assert.ok(runs[0].indexOf('--profile dist/headless-engine-checks') < acquisition[0].index
    && acquisition[0].index < runs[0].indexOf('--profile dist/mixed-lobby-checks'),
  'Actual acquisition must follow headless engine checks and precede the mixed-lobby command.');
  const acquisitionEvidence = steps.find(step => /name: mana-native-verification-evidence-/.test(step));
  const typedReturn = [...runs[0].matchAll(/^\s+dotnet \.\/dist\/ci-inputs\/harness\/Mana.Table.Tests.dll --ai-typed-return-golden[^\n]+$/gm)];
  assert.equal(typedReturn.length, 1, 'The required engine suite runs the typed return real-engine regression exactly once.');
  assert.match(typedReturn[0][0], /--engine-jar \$env:MANA_NATIVE_FIXTURE_LAUNCHER --production-engine-jar \(Join-Path \$env:MANA_NATIVE_PACKAGE 'engine\/forge-engine.jar'\)/);
  assert.match(typedReturn[0][0], /--engine-resources \(Join-Path \$env:MANA_NATIVE_PACKAGE 'engine'\) --source-revision \$env:GITHUB_SHA --source-manifest dist\/ci-inputs\/ci-engine-manifest.json --profile dist\/typed-return-golden-checks$/);
  assert.match(runs[0], /--profile dist\/typed-return-golden-checks\n\s+if \(\$LASTEXITCODE -ne 0\) \{ throw 'Actual typed return vigilance elimination golden failed\.' \}/);
  assert.ok(acquisition[0].index < typedReturn[0].index && typedReturn[0].index < runs[0].indexOf('--profile dist/mixed-lobby-checks'),
    'The typed return check follows verified engine/acquisition inputs and precedes the mixed-lobby journey.');
  assert.ok(acquisitionEvidence, 'The acquisition journey must retain evidence through the existing native verification upload.');
  assert.match(acquisitionEvidence, /if: always\(\)/, 'Failed acquisition evidence must also be retained.');
  for (const extension of ['json', 'log', 'jsonl.gz']) assert.ok(acquisitionEvidence.includes(`dist/*-checks/**/*.${extension}`),
    `The existing ${extension} artifact glob must cover the acquisition check's unique profile.`);
  assert.match(runs[0], /\$prefixPath = 'dist\/mixed-lobby-checks\/mixed-lobby\/prefix-results.json'/);
  assert.match(runs[0], /\$prefixFile.Length -le 0 -or \$prefixFile.Length -gt 1048576/);
  assert.match(runs[0], /\$prefix.PSObject.Properties.Name -cnotcontains 'failure' -or \$null -ne \$prefix.failure/);
  assert.match(runs[0], /\$prefix.continued -isnot \[bool\] -or -not \$prefix.continued/);
  assert.match(runs[0], /private observations and test hands are CI evidence, not public release assets/);
  assert.match(verification, /if: always\(\)\n        uses: actions\/upload-artifact@/);
  assert.match(verification, /name: mana-native-verification-evidence-\$\{\{ matrix.suite \}\}-\$\{\{ github.run_attempt \}\}/,
    'Both suites must retain distinct evidence even when their sibling fails.');
  for (const evidence of ['json', 'log', 'whole-seat-ai-public.jsonl']) assert.ok(verification.includes(evidence));
});
test('completed mixed games and real110-trigger projection qualification are mandatory independent exact-source consumers', () => {
  const job = nativeJobs().get('mixed-game-qualification');
  assert.deepEqual(dependencies(job), ['package']);
  assert.match(job, /^    timeout-minutes: 20$/m);
  assert.doesNotMatch(job, /continue-on-error:|dotnet (?:build|publish)|package\.ps1 -Release|name: mana-native-tools-/);
  const steps = jobSteps(job);
  const restore = steps.findIndex(step => /restore-package\.ps1 -Directory dist\/ci-inputs -RequireHarness -RequireEngineLauncher/.test(step));
  const natural = steps.findIndex(step => /--qualify-mixed-game --mixed-game-mode polled-background --campaign-profile natural/.test(step));
  const workload = steps.findIndex(step => /--smoke-polled-fanout/.test(step));
  const payment = steps.findIndex(step => /--smoke-polled-mana-output/.test(step));
  const admit = steps.findIndex(step => /node scripts\/mana-table\/mixed-game-qualification.cjs /.test(step));
  assert.ok(restore >= 0 && restore < natural && natural < workload && workload < payment && payment < admit);
  assert.match(steps[natural], /--engine-jar \(Join-Path \$env:MANA_NATIVE_PACKAGE 'engine\/forge-engine.jar'\)/);
  assert.match(steps[natural], /--profile dist\/mixed-game-qualification-checks\n\s+if \(\$LASTEXITCODE -ne 0\) \{ throw /);
  assert.match(steps[workload], /--engine-jar \$env:MANA_NATIVE_FIXTURE_LAUNCHER --production-engine-jar \(Join-Path \$env:MANA_NATIVE_PACKAGE 'engine\/forge-engine.jar'\)/);
  assert.match(steps[workload], /--source-revision \$env:GITHUB_SHA --source-manifest dist\/ci-inputs\/ci-engine-manifest.json/);
  assert.match(steps[workload], /--profile dist\/mixed-game-fanout-checks\n\s+if \(\$LASTEXITCODE -ne 0\) \{ throw /);
  assert.match(steps[payment], /--engine-jar \$env:MANA_NATIVE_FIXTURE_LAUNCHER --production-engine-jar \(Join-Path \$env:MANA_NATIVE_PACKAGE 'engine\/forge-engine.jar'\)/);
  assert.match(steps[payment], /--source-revision \$env:GITHUB_SHA --source-manifest dist\/ci-inputs\/ci-engine-manifest.json/);
  assert.match(steps[payment], /--profile dist\/mixed-game-mana-output-checks\n\s+if \(\$LASTEXITCODE -ne 0\) \{ throw /);
  assert.match(steps[admit], /--mana-output dist\/mixed-game-mana-output-checks\/polled-mana-output/);
  assert.match(steps[admit], /--source-revision \$env:GITHUB_SHA --output dist\/mixed-game-qualification-checks\/qualification.json\n\s+if \(\$LASTEXITCODE -ne 0\) \{ throw /);
  assert.match(job, /name: mana-native-ui-inputs-\$\{\{ github.sha \}\}\n          path: dist\/ci-inputs\n          digest-mismatch: error/);
  assert.match(job, /name: package-windows-x64.zip\n          path: dist\/ci-inputs\n          skip-decompress: true\n          digest-mismatch: error/);
  assert.match(job, /if: always\(\)\n        uses: actions\/upload-artifact@/);
  assert.match(job, /private hands\/observations remain CI evidence/);
  for (const extension of ['json', 'log', 'jsonl.gz']) assert.ok(job.includes(`dist/mixed-game-mana-output-checks/**/*.${extension}`));
  assert.match(job, /name: mana-native-mixed-game-evidence-[\s\S]*compression-level: 1/,
    'Compress only the new highly repetitive private qualification JSON evidence.');
});
test('native verification dispatch fixtures remain wired into the required native checks', () => {
  const checks = jobSteps(nativeJobs().get('checks')).filter(step => /run: \.\/mana-native\/ci\/test-native-ci.ps1/.test(step));
  assert.equal(checks.length, 1, 'The required checks job must execute the real native CI fixture entry point.');
  const directory = path.join(__dirname, '../../../mana-native/ci');
  const fixtures = fs.readFileSync(path.join(directory, 'test-native-ci.ps1'), 'utf8').replace(/\r\n/g, '\n');
  assert.ok(fixtures.includes("& (Join-Path $PSScriptRoot 'test-native-verification.ps1') -TestDirectory (Join-Path $TestDirectory 'verification')"),
    'Native CI fixtures must execute the actual workflow-block dispatch checks.');
  assert.match(fixtures, /foreach \(\$size in @\('1000x740','1540x980'\)\)/,
    'The actual native inventory fixture must require both card-state window sizes.');
  assert.match(fixtures, /\$_\.mode -ceq '--smoke-card-states' -and \$_\.size -ceq \$size -and \$_\.result -ceq 'card-states-results\.json'/,
    'Window coverage must bind to the actual card-state mode and receipt, not names alone.');
  assert.ok(fs.statSync(path.join(directory, 'test-native-verification.ps1')).isFile());
});
test('full SDK fixture verification starts from tools while product migration retains its exact package', () => {
  const jobs = nativeJobs(), sdk = jobs.get('sdk-updates'), migration = jobs.get('managed-updates');
  assert.ok(sdk && migration, 'Both isolated lifecycle jobs must exist.');
  assert.deepEqual(dependencies(sdk), ['tools']);
  assert.deepEqual(dependencies(migration).sort(), ['package', 'tools']);
  assert.match(sdk, /run: \.\/mana-native\/updates\/test-installed-updates\.ps1 -VpkDll \$env:MANA_VPK -TestDirectory/);
  assert.doesNotMatch(sdk, /-ShutdownOnly|-KeepInstalled|MANA_NATIVE_PACKAGE|restore-package\.ps1/);
  assert.match(migration, /test-managed-migration\.ps1 -InputPackageDirectory \$env:MANA_NATIVE_PACKAGE/);
  for (const [job, directory] of [[sdk, 'mana-managed-updates'], [migration, 'mana-managed-migration']]) {
    assert.match(job, /if: always\(\)\n        uses: actions\/upload-artifact@/);
    for (const extension of ['json', 'log']) assert.ok(job.includes(`${directory}/**/*.${extension}`), 'Retain independent lifecycle evidence.');
  }
});
test('the actual Windows aggregate requires every check and exactly the authorized installer lane', () => {
  const gate = nativeJobs().get('windows'), required = dependencies(gate);
  assert.match(gate, /^    if: \$\{\{ always\(\) && !\(github.event_name == 'workflow_dispatch' && inputs.benchmark_transport\) \}\}$/m);
  assert.deepEqual([...required].sort(), ['checks', 'tools', 'package', 'native-verification', 'mixed-game-qualification', 'native-ui', 'installer', 'installer-release',
    'installer-lifecycle', 'update-installer', 'managed-updates', 'sdk-updates'].sort(), 'Every native release gate remains required.');
  const embedded = gate.match(/          node <<'NODE'\n([\s\S]*?)^          NODE$/m);
  assert.ok(embedded, 'Exercise the shipping aggregate rather than a second gate implementation.');
  const script = embedded[1].replace(/^          /gm, '');
  function run(installer, job, result, remove, extra) {
    const inactive = installer === 'installer' ? 'installer-release' : 'installer';
    const results = Object.fromEntries(required.map(name => [name, { result: name === job ? result : name === inactive ? 'skipped' : 'success' }]));
    if (remove) delete results[remove];
    if (extra) results[extra] = { result: 'success' };
    const process = { env: { JOB_RESULTS: JSON.stringify(results), INSTALLER_JOB: installer }, exitCode: 0 };
    vm.runInNewContext(script, { process, console: { log() {}, error() {} } }, { timeout: 1000 });
    return process.exitCode;
  }
  for (const installer of ['installer', 'installer-release']) {
    const inactive = installer === 'installer' ? 'installer-release' : 'installer';
    assert.equal(run(installer), 0);
    for (const job of required.filter(name => name !== inactive))
      for (const result of ['failure', 'cancelled', 'skipped', 'neutral', 'timed_out', null])
        assert.equal(run(installer, job, result), 1, `${installer}: ${job}=${result} must remain red.`);
    for (const result of ['success', 'failure', 'cancelled', null]) assert.equal(run(installer, inactive, result), 1);
    for (const missing of required) assert.throws(() => run(installer, null, null, missing), /exactly the declared verification jobs/,
      `Missing ${missing} must not disappear from the aggregate's result loop.`);
    assert.throws(() => run(installer, null, null, null, 'unreviewed-check'), /exactly the declared verification jobs/,
      'A successful foreign job cannot replace a required verification result.');
  }
  assert.throws(() => run('arbitrary-lane'), /Unknown installer lane/);
});

test('private staging runs during verification with release access confined to trusted master', () => {
  const jobs = nativeJobs(), readOnly = jobs.get('installer'), stage = jobs.get('installer-release'), publish = jobs.get('publish');
  for (const job of [readOnly, stage]) assert.deepEqual(dependencies(job), ['package', 'tools']);
  assert.match(readOnly, /contents: read/); assert.match(readOnly, /stage_release: false/);
  assert.match(stage, /contents: write/); assert.match(stage, /stage_release: true/);
  assert.match(stage, /github.repository == 'proflayton\/Mana-Table' && github.ref == 'refs\/heads\/master' && github.event_name != 'pull_request'/);
  assert.match(readOnly, /&& !\(github.repository == 'proflayton\/Mana-Table'/);
  assert.deepEqual(dependencies(publish), ['windows']);
  assert.match(publish, /name: mana-native-release-stage-\$\{\{ github.sha \}\}/);
  assert.match(publish, /release-assets\.cjs promote --receipt stage\/release-stage-receipt.json/);
  assert.doesNotMatch(publish, /mana-native-windows-x64-|gh release upload|path: downloads/);
});

test('previous update discovery receives the existing token only in its lookup step', () => {
  const production = nativeJobs('mana-table-native-installer.yml').get('build');
  assert.doesNotMatch(production.slice(0, production.indexOf('    steps:')), /GH_TOKEN:/,
    'The installer job must not expose its credential to every step.');
  const steps = jobSteps(production), lookup = steps.filter(step => /run: \.\/mana-native\/ci\/previous-update\.ps1 /.test(step));
  assert.equal(lookup.length, 1);
  assert.match(lookup[0], /^        env:\n          GH_TOKEN: \$\{\{ github.token \}\}$/m);
  const authenticated = steps.filter(step => /^          GH_TOKEN:/m.test(step));
  assert.deepEqual(authenticated.map(step => step.match(/^      - name: (.+)$/m)?.[1]), [
    'Find the verified previous published update base', 'Stage verified release assets privately while checks finish'
  ], 'Only the releases lookup and the existing explicit staging step receive a token.');
  for (const step of authenticated) assert.match(step, /^          GH_TOKEN: \$\{\{ github.token \}\}$/m);
});

test('publication follows a successful aggregate despite its intentionally skipped installer ancestor', () => {
  const jobs = nativeJobs(), publish = jobs.get('publish');
  const expression = publish.match(/^    if:\s*(.+)$/m)[1].replace(/^\$\{\{\s*|\s*\}\}$/g, '');
  const ancestors = new Set();
  function visit(name) {
    if (ancestors.has(name)) return;
    ancestors.add(name);
    if (/^    needs:/m.test(jobs.get(name))) for (const dependency of dependencies(jobs.get(name))) visit(dependency);
  }
  for (const dependency of dependencies(publish)) visit(dependency);
  assert.ok(ancestors.has('installer') && ancestors.has('installer-release'), 'Exercise the actual mutually exclusive installer graph.');
  assert.ok(ancestors.has('native-verification'), 'Both independent native verification suites must remain publication prerequisites.');
  assert.ok(ancestors.has('mixed-game-qualification'), 'Completed mixed games and real trigger/UI qualification must block publication independently.');
  const master = { repository: REPO, ref: 'refs/heads/master', event_name: 'push' };
  function selected(github = master, aggregate = 'success', inputs = {}) {
    const results = Object.fromEntries([...ancestors].map(name => [name, name === 'installer' ? 'skipped' : name === 'windows' ? aggregate : 'success']));
    const success = () => Object.values(results).every(result => result === 'success');
    // Actions implicitly applies success() when a condition has no status
    // function, including skipped ancestors behind an always-running gate.
    if (!/\b(always|success|failure|cancelled)\s*\(/.test(expression) && !success()) return false;
    return Boolean(vm.runInNewContext(expression, { github, inputs, needs: { windows: { result: aggregate } }, always: () => true, success }, { timeout: 1000 }));
  }
  assert.equal(selected(), true, 'A successful master aggregate must promote its staged draft.');
  assert.equal(selected({ ...master, event_name: 'workflow_dispatch' }, 'success', { benchmark_transport: false }), true);
  for (const result of ['failure', 'cancelled', 'skipped', null]) assert.equal(selected(master, result), false, `Aggregate ${result} must block publication.`);
  for (const github of [{ ...master, repository: 'fork/repo' }, { ...master, ref: 'refs/heads/feature' }, { ...master, event_name: 'pull_request' }])
    assert.equal(selected(github), false);
  assert.equal(selected({ ...master, event_name: 'workflow_dispatch' }, 'success', { benchmark_transport: true }), false);
});

test('installer smoke inputs omit source bytes while production still consumes the actual raw source ZIP', () => {
  const jobs = nativeJobs(), producer = jobs.get('package');
  const metadata = producer.slice(producer.indexOf('name: mana-native-installer-inputs-'));
  assert.match(metadata, /dist\/ci-source-receipt.json/);
  assert.doesNotMatch(metadata, /^            dist\/package-(?:source|windows-x64)\.zip$/m);
  for (const name of ['installer-lifecycle', 'managed-updates']) {
    const job = jobs.get(name);
    assert.match(job, /-SourceReceipt \$env:MANA_NATIVE_SOURCE_RECEIPT/);
    assert.doesNotMatch(job, /name: package-source.zip|\-SourceArchive/);
    assert.match(job, /name: package-windows-x64.zip\n          path: dist\/ci-inputs\n          skip-decompress: true\n          digest-mismatch: error/);
  }
  const production = fs.readFileSync(path.join(__dirname, '../../../.github/workflows/mana-table-native-installer.yml'), 'utf8');
  assert.match(production, /name: package-source.zip/);
  assert.match(production, /build-installer\.ps1 .* -SourceArchive \$env:MANA_NATIVE_SOURCE/);
  assert.doesNotMatch(production, /build-installer\.ps1 .* -SourceReceipt/);
});

test('the transport benchmark is manual-only, read-only, and outside release publication', () => {
  const jobs = nativeJobs(), benchmark = jobs.get('artifact-transport-benchmark');
  assert.match(benchmark, /if: github.event_name == 'workflow_dispatch' && inputs.benchmark_transport/);
  assert.match(benchmark, /contents: read/); assert.doesNotMatch(benchmark, /contents: write|needs:/);
  assert.match(benchmark, /gh release download mana-native-v0\.2\.89/);
  assert.ok(!dependencies(jobs.get('windows')).includes('artifact-transport-benchmark'));
  assert.match(jobs.get('windows'), /inputs.benchmark_transport && 'Release checks not run \(transport benchmark\)' \|\| 'Verify and package Windows x64'/);
  for (const name of ['checks', 'tools', 'package', 'native-verification', 'native-ui', 'installer', 'installer-release', 'installer-lifecycle', 'managed-updates', 'sdk-updates', 'update-installer', 'windows', 'publish'])
    assert.match(jobs.get(name), /!\(github.event_name == 'workflow_dispatch' && inputs.benchmark_transport\)/, `${name} must skip benchmark-only runs.`);
});
