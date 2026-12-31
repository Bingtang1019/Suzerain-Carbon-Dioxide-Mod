'use strict';

















const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');          
const json = process.argv.includes('--json');







const REPO_BASES = [path.resolve(root, '..'), path.resolve(root, '../..'), path.resolve(root, '../../..')];
const repo = REPO_BASES.map(b => b + ' 或').join(' ');   

const problems = [];
const warns = [];
const lines = [];
const log = (s) => { lines.push(s); if (!json) console.log(s); };
const note = (s) => log('  ' + s);



function findMod(rel) {
  for (const base of REPO_BASES) {
    const p = path.join(base, rel);
    if (fs.existsSync(p)) return p;
  }
  return null;
}




function findGui(name) {
  const inSrc = path.join(root, 'src', name);
  if (fs.existsSync(inSrc)) return inSrc;
  const sharedName = name.replace(/^SuzerainGUI\./, '');   
  const inShared = path.join(root, '..', '..', 'shared', 'ModBridge', sharedName);
  return fs.existsSync(inShared) ? inShared : null;
}

const MODS = [
  {
    id: 'Oikonomia',
    name: '安济艺术',
    bridgeClass: 'OiBridge',
    mod: findMod('Oikonomia/src/Oikonomia/Bridge.cs'),
    gui: findGui('SuzerainGUI.Bridge.Oi.cs'),
    modPrefix: '模组 Oikonomia',
  },
  {
    id: 'HB',
    name: 'Horrifying Bombardment',
    bridgeClass: 'HbBridge',
    mod: findMod('Horrifying Bombardment/src/HorrifyingBombardment/Bridge.cs'),
    gui: findGui('SuzerainGUI.Bridge.Hb.cs'),
    
    modAlt: findMod('Horrifying Bombardment/src/HorrifyingBombardment'),
    modPrefix: '模组 HB',
  },
  {
    



    id: 'TP',
    name: 'Terra promissa',
    bridgeClass: 'TpBridge',
    mod: findMod('Terra promissa/src/TerraPromissa/Bridge.cs'),
    modOvExtra: findMod('Terra promissa/src/TerraPromissa/Plugin.cs'),
    gui: findGui('SuzerainGUI.Bridge.Tp.cs'),
    modPrefix: '模组 TP',
  },
];


function guiFiles(primary) {
  const dir = path.join(root, 'src');
  const list = [];
  if (primary) list.push(primary);
  if (fs.existsSync(dir)) {
    for (const f of fs.readdirSync(dir)) {
      if (/^SuzerainGUI.*\.cs$/.test(f)) {
        const p = path.join(dir, f);
        if (!list.includes(p)) list.push(p);
      }
    }
  }
  return list;
}




const META_STATE_KEYS = new Set(['apiVersion', 'name', 'pid', 'updatedAt', 'source', 'reason',
  
  'mod']);



const META_STATE_KEYS_EXCLUDED = new Set(['time', 'what', 'value', 'n']);

const META_OVERRIDE_KEYS = new Set(['apiVersion', 'updatedAt', 'source']);


function readAllCs(dirOrFile) {
  if (!dirOrFile) return '';
  const st = fs.statSync(dirOrFile);
  if (st.isFile()) return fs.readFileSync(dirOrFile, 'utf8');
  const out = [];
  (function walk(d) {
    for (const e of fs.readdirSync(d, { withFileTypes: true })) {
      const p = path.join(d, e.name);
      if (e.isDirectory()) { if (e.name !== 'obj' && e.name !== 'bin') walk(p); }
      else if (e.name.endsWith('.cs')) out.push(fs.readFileSync(p, 'utf8'));
    }
  })(dirOrFile);
  return out.join('\n');
}


const uniqSorted = (a) => [...new Set(a)].sort();





function modStateKeys(src) {
  const keys = [];
  let m;
  const re = /Append(?:Line)?\(\s*"\s*\\?"([A-Za-z_]\w*)\\?"\s*:/g;
  while ((m = re.exec(src))) keys.push(m[1]);
  const re2 = /\\"([A-Za-z_]\w*)\\"\s*:/g;
  while ((m = re2.exec(src))) keys.push(m[1]);
  return uniqSorted(keys);
}




function modOverrideKeys(src) {
  const keys = [];
  let m;
  const re = /(?:Read|Get)(?:NullableInt|Int|Bool|String|Double|Float)\(\s*\w+\s*,\s*"([A-Za-z_]\w*)"/g;
  while ((m = re.exec(src))) keys.push(m[1]);
  
  
  const re2 = /\b(?:Read|Get)\w*Override\(\s*"([A-Za-z_]\w*)"/g;
  while ((m = re2.exec(src))) keys.push(m[1]);
  return uniqSorted(keys);
}



function guiStateKeys(src, bridgeClass) {
  const keys = [];
  const re = new RegExp(bridgeClass + '\\.State\\(\\s*"([A-Za-z_]\\w*)"', 'g');
  let m;
  while ((m = re.exec(src))) keys.push(m[1]);
  return uniqSorted(keys);
}



function guiOverrideReadKeys(src, bridgeClass) {
  const keys = [];
  const re = new RegExp(bridgeClass + '\\.Override(?:Int|Bool)\\(\\s*"([A-Za-z_]\\w*)"', 'g');
  let m;
  while ((m = re.exec(src))) keys.push(m[1]);
  return uniqSorted(keys);
}



function guiOverrideWriteKeys(src, bridgeClass) {
  const keys = [];
  const m = src.match(new RegExp('class\\s+' + bridgeClass + '\\b[\\s\\S]*?(?=\\n\\s*(?:internal|public|private|protected|static)\\s+(?:static\\s+)?class\\s|$)'));
  const body = m ? m[0] : src;
  const re = /Append(?:Line)?\(\s*"\s*\\?"([A-Za-z_]\w*)\\?"\s*:/g;
  let x;
  while ((x = re.exec(body))) keys.push(x[1]);
  return uniqSorted(keys);
}


log('桥协议契约核对（模组只读，不修改任何文件）');
log('工程根：' + root);
log('模组侧基准（逐层向上试）：' + repo);
log('');

let totalGaps = 0;











let reconciled = 0;
let totalKeysRead = 0;
const unreadable = [];

for (const M of MODS) {
  log('── ' + M.name + ' (' + M.id + ') ──');
  if (!M.gui) { warns.push(M.id + ' 缺少修改器桥文件，跳过'); unreadable.push(M.id + ': 修改器侧 src/' + ' 下无桥文件'); log('  ⚠ 缺少修改器侧桥文件，跳过'); log(''); continue; }
  const modSrc = M.mod ? fs.readFileSync(M.mod, 'utf8') : (M.modAlt ? readAllCs(M.modAlt) : '');
  if (!modSrc) { warns.push(M.id + ' 找不到模组侧 Bridge.cs，跳过'); unreadable.push(M.id + ': 模组侧 Bridge.cs 未找到'); log('  ⚠ 找不到模组侧 Bridge.cs，跳过（只读侧无法核对）'); log(''); continue; }
  
  
  const modOvSrc = M.modOvExtra ? (fs.readFileSync(M.modOvExtra, 'utf8')) : modSrc;
  
  const guiSrc = guiFiles(M.gui).map(f => fs.readFileSync(f, 'utf8')).join('\n');

  const mState = modStateKeys(modSrc);
  const mOvRead = modOverrideKeys(modOvSrc);
  const gState = guiStateKeys(guiSrc, M.bridgeClass);
  const gOvRead = guiOverrideReadKeys(guiSrc, M.bridgeClass);
  const gOvWrite = guiOverrideWriteKeys(guiSrc, M.bridgeClass);

  log('  模组写 state 键 ' + mState.length + ' 个；修改器读 state 键 ' + gState.length + ' 个');
  log('  模组读 override 键 ' + mOvRead.length + ' 个；修改器写 override 键 ' + gOvWrite.length + ' 个；修改器自读 override 键 ' + gOvRead.length + ' 个');
  const readHere = mState.length + mOvRead.length + gState.length + gOvWrite.length + gOvRead.length;
  totalKeysRead += readHere;
  if (readHere === 0) {
    unreadable.push(M.id + ': 五项抽取全为 0（文件读到了但抽取器一个键都没抓到）');
    log('  ⚠ 本模组五项抽取全为 0 ⇒ 视为**未读**，不计入已对账');
  } else {
    reconciled++;
  }
  log('');

  
  const stateMissing = mState.filter(k => !META_STATE_KEYS.has(k) && !META_STATE_KEYS_EXCLUDED.has(k) && !gState.includes(k));
  
  const stateExtra = gState.filter(k => !mState.includes(k));
  
  const ovNotRead = gOvWrite.filter(k => !META_OVERRIDE_KEYS.has(k) && !mOvRead.includes(k));
  
  const ovReadNotWritten = gOvRead.filter(k => !gOvWrite.includes(k));
  const ovReadNotModRead = gOvRead.filter(k => !mOvRead.includes(k));

  const report = (title, list, hint) => {
    if (list.length === 0) { note('✓ ' + title + '：无缺口'); return 0; }
    for (const k of list) { problems.push(M.id + ' ' + title + ' 缺 ' + k); note('✗ ' + title + '：' + k + (hint ? '  （' + hint + '）' : '')); }
    return list.length;
  };

  let gaps = 0;
  gaps += report('模组 state → 修改器', stateMissing, '模组写了但修改器没有读取代码');
  gaps += report('修改器 → 模组 state（反向）', stateExtra, '修改器读了但模组不写该键');
  gaps += report('修改器 override → 模组', ovNotRead, '修改器写了但模组不读该键');
  gaps += report('修改器自读 override → 写入', ovReadNotWritten, '修改器读了自己不写的键（会一直取 fallback）');
  gaps += report('修改器自读 override → 模组读取', ovReadNotModRead, '修改器读的键模组不读，写了也不生效');

  log('');
  log('  清单（模组 state 键，非元数据）：' + ((mState.filter(k => !META_STATE_KEYS.has(k) && !META_STATE_KEYS_EXCLUDED.has(k)).join(', ')) || '（无）'));
  log('  清单（修改器正确读取的 state 键）：' + (gState.filter(k => mState.includes(k)).join(', ') || '（无）'));
  log('  清单（修改器写 override 键）：' + (gOvWrite.join(', ') || '（无）'));
  log('  清单（模组读 override 键）：' + (mOvRead.join(', ') || '（无）'));
  log('');
  totalGaps += gaps;
}

log('────────────────────────────────────────────');

log('覆盖：已对账模组 ' + reconciled + '/' + MODS.length + ' 个；抽取到的键合计 ' + totalKeysRead + ' 个');
if (reconciled === 0 || totalKeysRead === 0) {
  log('结果：**仪器无效**（INSTRUMENT_INVALID）—— 两侧一个字节都没读到，不能给出契约结论');
  for (const u of unreadable) log('  ✗ ' + u);
  log('  处置：查路径基准（模组侧 = 本工程根逐层向上；修改器侧 = 本工程 src\\），而不是去改被核对的代码。');
  log('  说明：本工具的基准是**目录布局**，任何目录重组都必须同批更新这里，否则它会退化成假绿。');
  if (json) process.stdout.write(JSON.stringify({ problems, warnings: warns, instrumentInvalid: true, reconciled, totalKeysRead, exitCode: 2 }, null, 2) + '\n');
  process.exit(2);
}
if (warns.length > 0) {
  log('注意：覆盖不完整（' + warns.length + ' 个模组被跳过）—— 下面的「一致」只对已对账的那部分成立');
  for (const u of unreadable) log('  ⚠ ' + u);
}
if (totalGaps === 0 && problems.length === 0) {
  log('结果：桥协议契约一致（0 缺口；已对账 ' + reconciled + ' 个模组' + (warns.length ? '，' + warns.length + ' 项跳过' : '') + '）');
} else {
  log('结果：发现 ' + problems.length + ' 项契约缺口');
  for (const p of problems) log('  ✗ ' + p);
}
if (warns.length) for (const w of warns) log('  ⚠ ' + w);

if (json) {
  process.stdout.write(JSON.stringify({ problems, warnings: warns, reconciled, totalKeysRead, exitCode: problems.length ? 1 : 0 }, null, 2) + '\n');
}
process.exit(problems.length ? 1 : 0);
