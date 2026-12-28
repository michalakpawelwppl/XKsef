import {test} from 'node:test';
import assert from 'node:assert/strict';
import {definition,buildIndex} from './stage6-evidence-index.mjs';
import {fileURLToPath} from 'node:url';
test('SHA fragments, mentions, case and longer IDs cannot replace B2/B6 definitions',()=>{
  const lines=['| HEAD | `3deff56b2ea3a1e7fb85e098b6ffd9d49555df35` |','B2 is mentioned here','| b2 | wrong case |','| B20 | longer |','| B2 — model | actual definition |','| B6 — tests | actual definition |'];
  assert.equal(definition(lines,'B2').line,5);assert.equal(definition(lines,'B6').line,6);
});
test('D packages use their heading; table mentions are not definitions',()=>{
  assert.equal(definition(['| Package | D0 |','### D01 other','### D0 — contract'],'D0').line,3);
});
test('missing and ambiguous definitions fail closed',()=>{
  assert.throws(()=>definition(['| Else | B2 |'],'B2'));
  assert.throws(()=>definition(['| B2 | first |','| B2 | second |'],'B2'));
});
test('all 61 repository contracts have definitions; eight owner refinements are individual',()=>{
  const rows=buildIndex(fileURLToPath(new URL('../',import.meta.url)));
  assert.equal(rows.length,61);assert.equal(rows.filter(r=>r.kind==='definition').length,53);
  assert.equal(rows.filter(r=>r.kind==='owner-refinement'&&r.meaning.length>40).length,8);
});
