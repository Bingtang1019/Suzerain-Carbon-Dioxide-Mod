#!/usr/bin/env node
















'use strict';
const fs = require('fs');
const path = require('path');

const here = __dirname;
const oik = path.resolve(here, '..');
const probePath = process.argv[2] || path.join(oik, 'src', 'Oikonomia', 'CompanyProbe.cs');
const tablePath = process.argv[3] || path.resolve(oik, '..', '..', 'archive', '_probe', 'agent135', 'live_tables', '_Variables.json');

const src = fs.readFileSync(probePath, 'utf8');
const table = JSON.parse(fs.readFileSync(tablePath, 'utf8'));
const names = new Set((table.items || []).map(x => x.name));


function literalsInBlock(startIdx, openChar, closeChar) {
  let i = src.indexOf(openChar, startIdx);
  if (i < 0) return [];
  let depth = 0, end = -1;
  for (let k = i; k < src.length; k++) {
    if (src[k] === openChar) depth++;
    else if (src[k] === closeChar) { depth--; if (depth === 0) { end = k; break; } }
  }
  if (end < 0) return [];
  const block = src.slice(i, end + 1);
  const out = [];
  const re = /"([^"\\]*(?:\\.[^"\\]*)*)"/g;
  let m;
  while ((m = re.exec(block)) !== null) out.push(m[1]);
  return out;
}

const groups = [];


{
  const out = [];
  const re = /CfgGuard\.(FlagBool|FlagStr)\("([^"]+)"\)/g;
  let m;
  while ((m = re.exec(src)) !== null) out.push(m[2]);
  if (out.length) groups.push({ label: 'CfgGuard.FlagBool/FlagStr 字面量', names: out });
}


{
  const at = src.indexOf('SnapNames = new string[]');
  if (at >= 0) {
    const out = literalsInBlock(at, '{', '}');
    if (out.length) groups.push({ label: 'SnapNames（8 位快照）', names: out });
  }
}


for (const v of ['h3', 'l1']) {
  const at = src.indexOf('string[] ' + v + ' =');
  if (at >= 0) {
    const out = literalsInBlock(at, '{', '}');
    if (out.length) groups.push({ label: 'W5Cluster.' + v, names: out });
  }
}

let total = 0, miss = 0;
console.log('CompanyProbe.cs : ' + probePath);
console.log('变量表          : ' + tablePath + '（items=' + names.size + '）');
console.log('');
for (const g of groups) {
  console.log('── ' + g.label + '（' + g.names.length + ' 个）──');
  for (const n of g.names) {
    total++;
    const hit = names.has(n);
    if (!hit) miss++;
    
    let hint = '';
    if (!hit) {
      const cand = [...names].filter(x => x.endsWith('.' + n)).slice(0, 3);
      hint = cand.length ? '   ⇒ 真表里同后缀的有：' + cand.join(' / ') : '   ⇒ 真表里连同后缀都没有';
    }
    console.log('  ' + (hit ? 'HIT ' : 'MISS') + '  ' + n + hint);
  }
  console.log('');
}
console.log('═══ 结果：' + (total - miss) + '/' + total + ' 精确命中，MISS=' + miss + ' ═══');
process.exit(miss === 0 ? 0 : 1);
