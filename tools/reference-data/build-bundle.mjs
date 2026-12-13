// Offline deterministic technical catalog preparation. No tax-law interpretation.
import fs from 'node:fs';
import crypto from 'node:crypto';
const root=new URL('../../',import.meta.url);
const read=p=>fs.readFileSync(new URL(p,root));
const text=p=>read(p).toString('utf8').replace(/^\uFEFF/,'');
const hash=p=>crypto.createHash('sha256').update(read(p)).digest('hex').toUpperCase();
const dir='docs/analysis/reference-data-sources/';
const verified='2026-12-13';
const period=()=>({from:null,until:null,fromKind:0,untilKind:0});
const source=(id,url,edition,file)=>({id,url,edition,verifiedOn:verified,sha256:hash(file)});
const sources=[
 source('iso-current','https://www.six-group.com/dam/download/financial-information/data-center/iso-currrency/lists/list-one.xml','SIX List One, publication 2026-09-17',dir+'iso-list-one.xml'),
 source('iso-history','https://www.six-group.com/dam/download/financial-information/data-center/iso-currrency/lists/list-three.xml','SIX List Three, publication 2026-01-01',dir+'iso-list-three.xml'),
 source('fa3','https://crd.gov.pl/wzor/2025/06/25/13775/schemat.xsd','FA(3) 1-0E','docs/analysis/fa3-sources/schemat.xsd')];
const vatRates=[...['23','22','8','7','5','4','3'].map(code=>({code,value:Number(code),treatment:0,description:code+'%'})),
 ...[['0 KR',1],['0 WDT',2],['0 EX',3],['zw',4],['np I',5],['np II',6],['oo',7]].map(([code,treatment])=>({code,value:0,treatment,description:code}))].map(v=>({id:'vat-'+v.code.replaceAll(' ','-').toLowerCase(),...v,sourceId:'fa3'}));
const exemptions=JSON.parse(text('tools/reference-data/exemptions.json')).map(e=>({...e,sourceId:'curated-exemptions'}));
// Curated text suggestions; provenance is a bundled edition, not a certificate of eligibility.
sources.push(source('curated-exemptions','https://isap.sejm.gov.pl/isap.nsf/DocDetails.xsp?id=WDU20040540535','Curated citation suggestions; user selects the basis', 'tools/reference-data/exemptions.json'));
const decode=s=>s.replace(/&amp;/g,'&').replace(/&apos;/g,"'").replace(/&quot;/g,'"').replace(/&lt;/g,'<').replace(/&gt;/g,'>');
const value=(block,tag)=>decode(block.match(new RegExp(`<${tag}(?: [^>]*)?>([^<]*)</${tag}>`))?.[1]?.trim()??'');
const currencies=new Map();
for(const block of text(dir+'iso-list-three.xml').matchAll(/<HstrcCcyNtry>([\s\S]*?)<\/HstrcCcyNtry>/g)) {
 const code=value(block[1],'Ccy'); if(!/^[A-Z]{3}$/.test(code)) continue;
 const row={code,name:value(block[1],'CcyNm'),symbol:null,minorUnits:null,isActive:false,period:period(),withdrawalPeriod:value(block[1],'WthdrwlDt')||null,sourceId:'iso-history'};
 if(!currencies.has(code) || (row.withdrawalPeriod??'')>(currencies.get(code).withdrawalPeriod??'')) currencies.set(code,row);
}
for(const block of text(dir+'iso-list-one.xml').matchAll(/<CcyNtry>([\s\S]*?)<\/CcyNtry>/g)) {
 const code=value(block[1],'Ccy'); if(!code) continue;
 const units=value(block[1],'CcyMnrUnts'); const minorUnits=units==='N.A.'?null:Number(units);
 const row={code,name:value(block[1],'CcyNm'),symbol:null,minorUnits,isActive:true,period:period(),withdrawalPeriod:null,sourceId:'iso-current'};
 const old=currencies.get(code); if(old?.isActive && old.minorUnits!==minorUnits) throw Error('Conflicting ISO precision '+code);
 currencies.set(code,row);
}
// ISO does not publish currency symbols or exact inception dates: leave unknown values null.
const packageData={schemaVersion:3,sequence:2,version:'central-technical-2026-12-13',verifiedThrough:verified,sources,vatRates,exemptions,currencies:[...currencies.values()].sort((a,b)=>a.code.localeCompare(b.code,'en'))};
fs.writeFileSync(new URL('xKsef.Infrastructure/ReferenceData/Data/2026-12-12.json',root),JSON.stringify(packageData,null,2)+'\n');
console.log(JSON.stringify({vat:vatRates.length,exemptions:exemptions.length,currencies:currencies.size}));
