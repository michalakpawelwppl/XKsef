import fs from 'node:fs';
import path from 'node:path';
import {fileURLToPath} from 'node:url';

const escape = text => text.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
export function definition(lines, id) {
  const pattern = /^D\d$/.test(id) ? new RegExp('^### '+escape(id)+'(?:\\s|$)') : new RegExp('^\\|\\s*'+escape(id)+'(?:\\s|\\|)');
  const hits = lines.flatMap((excerpt,i) => pattern.test(excerpt) ? [{line:i+1,excerpt,kind:'definition'}] : []);
  if (hits.length !== 1) throw Error(`Expected one definition for ${id}; found ${hits.length}`);
  return hits[0];
}
export function buildIndex(root) {
  const rows=[];
  for (const stage of ['B','C','D']) {
    const document=`docs/Stage6${stage}ImplementationPreparation.md`, lines=fs.readFileSync(path.join(root,document),'utf8').split(/\r?\n/);
    const ids=stage==='B'?Array.from({length:6},(_,i)=>'B'+(i+1)):[...Array.from({length:stage==='C'?7:8},(_,i)=>stage+i),...Array.from({length:stage==='C'?12:20},(_,i)=>stage+'-F'+String(i+1).padStart(2,'0'))];
    for (const id of ids) rows.push({id,document,...definition(lines,id)});
    if(stage==='B') continue;
    // The full IDs occur as a range in owner decisions. Each individual requirement
    // is defined by a short Rxx marker within the same explicitly named group.
    const at=lines.findIndex(l=>l.startsWith('> **'+(stage==='C'?'Decyzja właściciela 2026-12-20':'Akceptacja właściciela 2026-12-22')));
    if(at<0 || !lines[at].includes('PLAN6'+stage+'-R01–R04'))throw Error('Missing owner refinement for '+stage);
    for(let i=1;i<=4;i++) {
      const short='R'+String(i).padStart(2,'0');
      const pattern=new RegExp('(?:\\*\\*)?'+short+'(?:\\*\\*)? — (.*?)(?=; (?:\\*\\*)?R0[1-4]|\\. \\*\\*Implementacja|\\. Implementacja)');
      const match=lines[at].match(pattern);
      if(!match)throw Error('Missing individual refinement '+stage+short);
      rows.push({id:'PLAN6'+stage+'-'+short,document,line:at+1,excerpt:lines[at],kind:'owner-refinement',group:'PLAN6'+stage+'-R01–R04',marker:short,meaning:match[1]});
    }
  }
  if(rows.length!==61 || new Set(rows.map(r=>r.id)).size!==61)throw Error('Incomplete or duplicate contract inventory');
  return rows;
}
if (process.argv[1] && path.resolve(process.argv[1])===fileURLToPath(import.meta.url)) {
  const target=process.argv[2];if(!target)throw Error('Provide a fresh output filename');
  fs.writeFileSync(target,JSON.stringify(buildIndex(path.resolve(path.dirname(fileURLToPath(import.meta.url)),'..')),null,2),{flag:'wx'});
}
