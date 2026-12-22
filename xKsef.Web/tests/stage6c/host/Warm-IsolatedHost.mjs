import { execFileSync } from 'node:child_process';
import { readFileSync, writeFileSync } from 'node:fs';
import { resolve, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { request } from '@playwright/test';
const directory=resolve(process.argv[2]??''),read=name=>JSON.parse(readFileSync(join(directory,name),'utf8').replace(/^\uFEFF/,''));
const proof=read('database-created.json'),owned=read('api-owned.json'),expected=fileURLToPath(new URL('../../../../xKsef.Api/bin/Debug/net10.0/xKsef.Api.exe',import.meta.url));
if(proof.createdBy!=='stage6c-implementation'||!proof.localDbVerified||proof.database!==owned.database||!/^xKsef_Tests_[a-f0-9]{32}$/.test(proof.database)||!Number.isSafeInteger(owned.pid)||owned.pid<=0||owned.executable.toLowerCase()!==expected.toLowerCase())throw Error('Verified ownership of the isolated host is required.');
const processInfo=JSON.parse(execFileSync('powershell.exe',['-NoProfile','-Command',`$stage6cProcess=Get-Process -Id ${owned.pid} -ErrorAction Stop; [pscustomobject]@{path=$stage6cProcess.Path;started=$stage6cProcess.StartTime.ToUniversalTime().ToString('o')}|ConvertTo-Json -Compress`],{encoding:'utf8'}));
if(processInfo.path.toLowerCase()!==expected.toLowerCase()||Math.abs(Date.parse(processInfo.started)-Date.parse(owned.createdUtc))>60_000)throw Error('PID was reused; preserve the process.');
const connected=()=>execFileSync('sqlcmd',['-S','(LocalDB)\\MSSQLLocalDB','-d','master','-E','-b','-h','-1','-W','-Q',`SET NOCOUNT ON;SELECT DISTINCT DB_NAME(database_id) FROM sys.dm_exec_sessions WHERE is_user_process=1 AND host_process_id=${owned.pid};`],{encoding:'utf8'}).trim();
const before=connected();let loginAttempted=false;
if(before&&before!==proof.database)throw Error('Host uses an unexpected database; do not warm it.');
if(!before){
  const api=await request.newContext({baseURL:'https://localhost:7183',ignoreHTTPSErrors:true});
  try{
    const csrf=await(await api.get('/api/browser-auth/csrf')).json();
    const response=await api.post('/api/browser-auth/login',{data:{login:'stage6c-warm-probe',password:'Synthetic-Stage6C-123!'},headers:{'X-CSRF-TOKEN':csrf.requestToken}});
    loginAttempted=true;if(response.status()!==401)throw Error('Expected one rejected synthetic warm-up login; preserve authentication limits.');
  }finally{await api.dispose();}
}
if(connected()!==proof.database)throw Error('Isolated host database could not be verified.');
const result={verifiedUtc:new Date().toISOString(),pid:owned.pid,database:proof.database,loginAttempted,exclusiveDatabaseVerified:true};
writeFileSync(join(directory,'warm-'+Date.now()+'.json'),JSON.stringify(result,null,2));console.log(JSON.stringify(result));
