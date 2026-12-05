// Independent rational oracle. No application assembly/helpers; regenerate with node.
import { writeFileSync } from 'node:fs';
const gcd = (a,b) => b ? gcd(b,a%b) : a;
class Q {
  constructor(n,d=1n) { const g=gcd(n<0n?-n:n,d); this.n=n/g; this.d=d/g; }
  static of(s) { const [a,b='']=String(s).split('.'); return new Q(BigInt(a+b),10n**BigInt(b.length)); }
  add(v) { return new Q(this.n*v.d+v.n*this.d,this.d*v.d); }
  sub(v) { return new Q(this.n*v.d-v.n*this.d,this.d*v.d); }
  mul(v) { return new Q(this.n*v.n,this.d*v.d); }
  div(v) { return new Q(this.n*v.d,this.d*v.n); }
  cents() { return (this.n*200n+this.d)/(2n*this.d); }
}
const q=Q.of, sum=vs=>vs.reduce((a,b)=>a.add(b),q('0'));
const money=c=>`${c/100n}.${String(c%100n).padStart(2,'0')}`;
const cases=[];
for(let method=0;method<4;method++) for(let basis=0;basis<2;basis++) for(let kind=-1;kind<3;kind++) for(let seed=0;seed<6;seed++) {
  const rate=['23','8','0 KR','5','22','7'][seed], percent=rate==='0 KR'?'0':rate;
  const fx=['4.321234','4.123456789012','1','123.456789012345','0.000000000001','99999.123456789012'][seed];
  const units=seed===3?'100':'1';
  const lines=[0,1].map(i=>({quantity:i?'1.098765':'0.123456',price:i?'2.89364589':'1.23456789',basis:i?1-basis:basis,tax:rate,
    discount:kind<0?null:{kind,value:kind===0?'12.3456':kind===1?'0.01':'0.00345678'}}));
  const work=lines.map(l=>{
    const raw=q(l.quantity).mul(q(l.price)); const d=l.discount;
    const discount=!d?q('0'):d.kind===0?raw.mul(q(d.value)).div(q('100')):d.kind===1?q(d.value):q(l.quantity).mul(q(d.value));
    const net=l.basis===0?raw.sub(discount):raw.sub(discount).mul(q('100')).div(q(String(100+Number(percent))));
    const base=method%2===0?net:net.mul(q(String(100+Number(percent)))).div(q('100'));
    const bc=base.cents();
    // VAT formula consumes a money base; compute its integer cents directly.
    const vat=new Q(bc,100n).mul(q(percent)).div(q(method%2===0?'100':String(100+Number(percent)))).cents();
    return {net,base,netC:method%2===0?bc:bc-vat,vatC:vat,grossC:method%2===0?bc+vat:bc};
  });
  let netC,vatC,grossC;
  if(method<2) {netC=work.reduce((s,w)=>s+w.netC,0n);vatC=work.reduce((s,w)=>s+w.vatC,0n);grossC=work.reduce((s,w)=>s+w.grossC,0n);}
  else {const b=sum(work.map(w=>w.base)).cents();vatC=new Q(b,100n).mul(q(percent)).div(q(method===2?'100':String(100+Number(percent)))).cents();netC=method===2?b:b-vatC;grossC=method===2?b+vatC:b;}
  const plnBase=sum(work.map(w=>w.net.mul(q(fx)).div(q(units)))).cents();
  const pln=new Q(plnBase,100n).mul(q(percent)).div(q('100')).cents();
  cases.push({id:`m${method}-b${basis}-d${kind}-s${seed}`,method,currency:'EUR',rate:fx,units,lines,
    net:money(netC),vat:money(vatC),gross:money(grossC),vatPln:money(pln),lineMoney:work.map(w=>[money(w.netC),money(w.vatC),money(w.grossC)])});
}
writeFileSync(new URL('./sales-invoice-4bc-vectors.json',import.meta.url),JSON.stringify({oracle:'Independent BigInt rational arithmetic; round half up for nonnegative amounts',cases},null,2)+'\n');
console.log(`${cases.length} independent FX vectors`);
