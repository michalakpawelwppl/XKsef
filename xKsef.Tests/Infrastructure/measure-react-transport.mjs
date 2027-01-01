import fs from 'node:fs';
import crypto from 'node:crypto';
import { writeDraft } from '../../xKsef.Web/src/features/salesInvoices/productSources.ts';
const [input,output]=process.argv.slice(2),request=JSON.parse(fs.readFileSync(input,'utf8'));
if(request.data)request.data=writeDraft(request.data);else if(request.draft)request.draft=writeDraft(request.draft);else throw new Error('Invoice envelope required');
const bytes=Buffer.from(JSON.stringify(request),'utf8');
fs.writeFileSync(output,JSON.stringify({input,requestBytes:bytes.length,sha256:crypto.createHash('sha256').update(bytes).digest('hex'),nodeMaxRssBytes:process.resourceUsage().maxRSS*1024},null,2),{flag:'wx'});
console.log(bytes.length);
