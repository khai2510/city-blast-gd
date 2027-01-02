// The web page with Unity's stacked-bomb rule (U-203, Sim.Blast(at, N)): N TNT on the same block, less than 0.6 m apart, go off as ONE blast:
// damage x N, radius x N^0.34, push x N^0.85, N up to 6. The web game itself fires them one by one with the single radius, so a pier that
// needs 2-3 stacked bombs stands on the web and breaks on Unity (L54: 11 bombs, web 26 %, Unity 87-91 %, web with this rule 80 %).
// Changes only the copy of the page that ugate.js runs in Node. NOSTACK=1 = the old behaviour.
'use strict';
module.exports = function(h){
  const rep = (a, b) => { const n = h.split(a).length - 1; if(n !== 1) throw new Error('stack-patch: ' + n + ' places for "' + a.slice(0, 50) + '"'); h = h.replace(a, () => b); };
  rep('  var wv = charges.filter(function(c){ return !c.fired; });\n  waveN = wv.length;',
    '  var wv = charges.filter(function(c){ return !c.fired; }), sk = []; wv.forEach(function(c){ if(c.def.kind !== "std"){ sk.push(c); return; }\n' +
    '    var q = sk.find(function(s){ return s.def.kind === "std" && s.host === c.host && (s.sn || 1) < 6 && s.mesh.position.distanceTo(c.mesh.position) < 0.6; });\n' +
    '    if(q){ q.sn = (q.sn || 1) + 1; c.fired = true; scene.remove(c.mesh); scene.remove(c.ghost); } else sk.push(c); }); wv = sk;\n' +
    '  waveN = wv.length;');
  rep('  blast(o, c.def, c.aim, 1, {cause:"primary", id:c.id});',
    '  var sn = c.sn || 1, sd = c.def; if(sn > 1) sd = Object.assign({}, c.def, { dmg:c.def.dmg*sn, imp:c.def.imp*Math.pow(sn, 0.85), radius:c.def.radius*Math.pow(sn, 0.34) });\n' +
    '  blast(o, sd, c.aim, 1, {cause:"primary", id:c.id});');
  return h;
};
