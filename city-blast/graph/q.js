#!/usr/bin/env node
/* Search the City Blast game map (city-blast/graph/graph.json; rebuild with build-graph.js).
 *   node city-blast/graph/q.js <term>          nodes whose label matches (case-insensitive), with their edges
 *   node city-blast/graph/q.js step:polish     one node by id (step:, fn:, flag:, api:, dom:#, decision:, doc:, file:)
 *   node city-blast/graph/q.js -k flag rs      only one kind (step fn flag api dom decision doc file)
 *   node city-blast/graph/q.js -g <text>       full-text search (git grep) in src/, docs/, city-blast/ when the map has no node for it
 * Examples: q.js startLevel · q.js -k flag frame · q.js D-blast-TAP2 · q.js "#blast" · q.js step:g7-hard */
'use strict';
const fs = require('fs'), path = require('path');
const G = JSON.parse(fs.readFileSync(path.join(__dirname, 'graph.json'), 'utf8')), cp = require('child_process'), ROOT = path.resolve(__dirname, '..', '..');
let args = process.argv.slice(2), kind = null, grep = false;
if (args[0] === '-k') { kind = args[1]; args = args.slice(2); }
if (args[0] === '-g') { grep = true; args = args.slice(1); }
// stale map warning: source changed since the map's commit
try { const ch = cp.execSync('git -C ' + JSON.stringify(ROOT) + ' diff --name-only ' + G.commit + ' HEAD -- src city-blast/levels-gd docs', { encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] }).trim();
  if (ch) console.log('! map built at ' + G.commit + ', ' + ch.split('\n').length + ' source file(s) changed since: rebuild with  node city-blast/graph/build-graph.js'); } catch (e) {}
if (grep) { const term = args.join(' '); try { process.stdout.write(cp.execFileSync('git', ['-C', ROOT, 'grep', '-n', '-I', '-i', '--max-count=5', '-e', term, '--', 'src', 'docs', 'city-blast', ':!*.html', ':!*graph.json'], { encoding: 'utf8', maxBuffer: 1 << 24 }).split('\n').slice(0, +(process.env.MAX || 40)).map(l => l.slice(0, 220)).join('\n') + '\n'); } catch (e) { console.log('no match for "' + term + '"'); } process.exit(0); }
const term = args.join(' ').trim(); if (!term) { console.log(fs.readFileSync(__filename, 'utf8').split('\n').slice(1, 7).join('\n')); process.exit(0); }
const byId = new Map(G.nodes.map(n => [n.id, n])), out = new Map(), inn = new Map();
G.edges.forEach(e => { (out.get(e.from) || out.set(e.from, []).get(e.from)).push(e); (inn.get(e.to) || inn.set(e.to, []).get(e.to)).push(e); });
let hits = byId.has(term) ? [byId.get(term)] : G.nodes.filter(n => (!kind || n.kind === kind) && (n.label.toLowerCase().includes(term.toLowerCase()) || (n.title || '').toLowerCase().includes(term.toLowerCase())));
hits.sort((a, b) => (a.label.toLowerCase() === term.toLowerCase() ? -1 : 0) - (b.label.toLowerCase() === term.toLowerCase() ? -1 : 0) || a.label.length - b.label.length);
if (!hits.length) { console.log('no map node for "' + term + '"; full-text:'); try { process.stdout.write(cp.execFileSync('git', ['-C', ROOT, 'grep', '-n', '-I', '-i', '--max-count=3', '-e', term, '--', 'src', 'docs', 'city-blast', ':!*.html', ':!*graph.json'], { encoding: 'utf8', maxBuffer: 1 << 24 }).split('\n').slice(0, 20).map(l => l.slice(0, 220)).join('\n') + '\n'); } catch (e) { console.log('  nothing in src/, docs/, city-blast/'); } process.exit(0); }
const MAX = +(process.env.MAX || 12);
console.log(hits.length + ' match(es) for "' + term + '"' + (kind ? ' [' + kind + ']' : '') + ' · map at commit ' + G.commit + (hits.length > MAX ? ' · showing ' + MAX + ' (MAX=n for more)' : ''));
const show = (e, dir) => { const o = byId.get(dir === 'out' ? e.to : e.from) || { label: dir === 'out' ? e.to : e.from };
  return '    ' + (dir === 'out' ? '-> ' + e.rel : '<- ' + e.rel) + ' ' + (o.kind ? o.kind + ' ' : '') + o.label + (e.line ? ':' + e.line : '') + (e.times ? ' x' + e.times : '') + (e.text ? '  "' + e.text + '"' : ''); };
for (const n of hits.slice(0, MAX)) {
  console.log('\n' + n.kind.toUpperCase() + '  ' + n.label + (n.src ? '   ' + n.src + ':' + n.srcLine : '') + (n.from ? '   (added by step ' + n.from + (n.line && !n.src ? ', line ~' + n.line + ' of that stage' : '') + ')' : '') + (n.title ? '   "' + n.title + '"' : '') + (n.what ? '\n    ' + n.what : ''));
  const o = out.get(n.id) || [], i = inn.get(n.id) || [], LIM = +(process.env.EDGES || 15);
  o.slice(0, LIM).forEach(e => console.log(show(e, 'out'))); if (o.length > LIM) console.log('    ... +' + (o.length - LIM) + ' more out');
  i.slice(0, LIM).forEach(e => console.log(show(e, 'in'))); if (i.length > LIM) console.log('    ... +' + (i.length - LIM) + ' more in');
}
