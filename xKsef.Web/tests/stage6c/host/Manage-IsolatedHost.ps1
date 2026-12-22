param([Parameter(Mandatory=$true)][ValidateSet('Start','Stop')][string]$Action,[Parameter(Mandatory=$true)][string]$EvidenceDirectory)
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../../..'))
$evidence=[IO.Path]::GetFullPath($EvidenceDirectory)
$allowed=[IO.Path]::GetFullPath((Join-Path $repo 'artifacts/stage6c-implementation')).TrimEnd('\')+'\'
if(!$evidence.StartsWith($allowed,[StringComparison]::OrdinalIgnoreCase)){throw 'Evidence must be within artifacts/stage6c-implementation.'}
$proof=Get-Content -Raw -LiteralPath (Join-Path $evidence 'database-created.json')|ConvertFrom-Json
if($proof.createdBy -ne 'stage6c-implementation' -or !$proof.localDbVerified -or $proof.database -notmatch '^xKsef_Tests_[a-f0-9]{32}$'){throw 'Verified ownership of the isolated LocalDB database is required.'}
$ownedFile=Join-Path $evidence 'api-owned.json'
if($Action -eq 'Start'){
 if(Test-Path -LiteralPath $ownedFile){throw 'Use a fresh host evidence directory.'}
 if(Get-NetTCPConnection -LocalPort 7183 -State Listen -ErrorAction SilentlyContinue){throw 'Port occupied; preserve the existing process.'}
 $keys=[IO.Path]::GetFullPath((Join-Path ([IO.Path]::GetTempPath()) ('xksef-stage6c-'+[Guid]::NewGuid().ToString('N'))));New-Item -ItemType Directory -Path $keys|Out-Null
 $names=@('ASPNETCORE_ENVIRONMENT','ASPNETCORE_URLS','Ksef__WarmupOnStartup','ConnectionStrings__DefaultConnection','BrowserFrontend__Path','DataProtection__KeyRingPath','Jwt__SigningKey','Jwt__Issuer','Jwt__Audience','BrowserSessions__Cleanup__Enabled','DOTNET_STARTUP_HOOKS','ASPNETCORE_HOSTINGSTARTUPASSEMBLIES','XKSEF_TEST_HTTP_AUDIT');$previous=@{}
 foreach($name in $names){$previous[$name]=[Environment]::GetEnvironmentVariable($name,'Process')}
 try{
  $env:ASPNETCORE_ENVIRONMENT='Test';$env:ASPNETCORE_URLS='https://localhost:7183';$env:Ksef__WarmupOnStartup='false'
  $env:ConnectionStrings__DefaultConnection="Server=(LocalDb)\MSSQLLocalDB;Database=$($proof.database);Integrated Security=true;TrustServerCertificate=true"
  $env:BrowserFrontend__Path=Join-Path $repo 'xKsef.Web/dist';$env:DataProtection__KeyRingPath=$keys
  $bytes=New-Object byte[] 64;$random=[Security.Cryptography.RandomNumberGenerator]::Create();$random.GetBytes($bytes);$random.Dispose();$env:Jwt__SigningKey=[Convert]::ToBase64String($bytes)
  $env:Jwt__Issuer='stage6c-isolated';$env:Jwt__Audience='stage6c-isolated';$env:BrowserSessions__Cleanup__Enabled='false'
  $env:DOTNET_STARTUP_HOOKS=Join-Path $PSScriptRoot 'offline/bin/Debug/net10.0/IsolatedApiGuard.dll';$env:ASPNETCORE_HOSTINGSTARTUPASSEMBLIES='IsolatedApiGuard';$env:XKSEF_TEST_HTTP_AUDIT=Join-Path $evidence 'http-audit.jsonl'
  $exe=Join-Path $repo 'xKsef.Api/bin/Debug/net10.0/xKsef.Api.exe'
  $process=Start-Process -FilePath $exe -WorkingDirectory (Join-Path $repo 'xKsef.Api') -WindowStyle Hidden -RedirectStandardOutput (Join-Path $evidence 'api.stdout.log') -RedirectStandardError (Join-Path $evidence 'api.stderr.log') -PassThru
  [ordered]@{pid=$process.Id;executable=$exe;database=$proof.database;keyRing=$keys;createdUtc=[DateTime]::UtcNow.ToString('o');environment='Test';outboundHttpBlocked=$true}|ConvertTo-Json|Set-Content -LiteralPath $ownedFile -Encoding UTF8
  Write-Output "Owned 6C API PID=$($process.Id) DB=$($proof.database)"
 }finally{foreach($name in $names){[Environment]::SetEnvironmentVariable($name,$previous[$name],'Process')}}
}else{
 $owned=Get-Content -Raw -LiteralPath $ownedFile|ConvertFrom-Json
 if($owned.database -ne $proof.database){throw 'Host/database ownership mismatch.'}
 $process=Get-Process -Id $owned.pid -ErrorAction SilentlyContinue
 if($process){if($process.Path -ne $owned.executable -or [math]::Abs(($process.StartTime.ToUniversalTime()-[datetime]::Parse($owned.createdUtc).ToUniversalTime()).TotalSeconds) -gt 60){throw 'PID was reused; preserve the process.'};Stop-Process -Id $owned.pid;Wait-Process -Id $owned.pid -Timeout 20 -ErrorAction SilentlyContinue}
 & sqlcmd -S '(LocalDB)\MSSQLLocalDB' -d master -E -b -Q ("IF CONVERT(int,SERVERPROPERTY('IsLocalDB'))<>1 THROW 51000,'LocalDB required',1; ALTER DATABASE ["+$owned.database+"] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE ["+$owned.database+"];")
 if($LASTEXITCODE -ne 0){throw 'Owned database cleanup failed.'}
 $keys=[IO.Path]::GetFullPath($owned.keyRing)
 $temporaryRoot=[IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd('\')+'\'
 if(!$keys.StartsWith($temporaryRoot,[StringComparison]::OrdinalIgnoreCase) -or [IO.Path]::GetFileName($keys) -notmatch '^xksef-stage6c-[a-f0-9]{32}$'){throw 'Unsafe key-ring cleanup target.'}
 if(Test-Path -LiteralPath $keys){Remove-Item -LiteralPath $keys -Recurse -Force}
 $remaining=& sqlcmd -S '(LocalDB)\MSSQLLocalDB' -d master -E -b -h -1 -W -Q ("SET NOCOUNT ON;SELECT COUNT(*) FROM sys.databases WHERE name='"+$owned.database+"'")
 if($LASTEXITCODE -ne 0 -or [int](($remaining|Select-Object -First 1).Trim()) -ne 0 -or (Test-Path -LiteralPath $keys) -or (Get-Process -Id $owned.pid -ErrorAction SilentlyContinue)){throw 'Cleanup verification failed.'}
 [ordered]@{database=$owned.database;databaseAbsent=$true;pid=$owned.pid;processAbsent=$true;keyRingAbsent=$true;otherResourcesRemoved=$false;verifiedUtc=[DateTime]::UtcNow.ToString('o')}|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $evidence 'cleanup.json') -Encoding UTF8
 Write-Output 'Owned API, database and key ring removed; absence verified.'
}
