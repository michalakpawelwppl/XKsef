# Rzeczywiste testy implementacji 6C

Wymagania środowiska są takie jak dla istniejących testów 6A/6B: Windows, .NET 10, LocalDB, sqlcmd, Node i zainstalowany Playwright. Nie potrzeba nowych pakietów. Wszystkie poniższe polecenia wykonuje się z katalogu repozytorium. Użyć nowego podkatalogu dowodów przy każdym niezależnym przebiegu; wcześniejszych wyników nie nadpisywać.

```powershell
npm.cmd --prefix xKsef.Web run build
dotnet build xKsef.Web/tests/stage6c/host/bootstrap/Bootstrap.csproj -p:NuGetAudit=false
dotnet build xKsef.Web/tests/stage6c/host/offline/IsolatedApiGuard.csproj -p:NuGetAudit=false
dotnet build xKsef.Api/xKsef.Api.csproj -p:NuGetAudit=false
$evidence = Join-Path (Get-Location) 'artifacts/stage6c-implementation/real-new-run'
dotnet xKsef.Web/tests/stage6c/host/bootstrap/bin/Debug/net10.0/Bootstrap.dll $evidence
./xKsef.Web/tests/stage6c/host/Manage-IsolatedHost.ps1 -Action Start -EvidenceDirectory $evidence
node xKsef.Web/tests/stage6c/host/Warm-IsolatedHost.mjs $evidence
$env:XKSEF_STAGE5_DATABASE = (Get-Content -Raw (Join-Path $evidence 'database-created.json') | ConvertFrom-Json).database
$env:XKSEF_STAGE6C_EVIDENCE = $evidence
$env:PLAYWRIGHT_JSON_OUTPUT_NAME = Join-Path $evidence 'playwright.json'
Push-Location xKsef.Web
npx.cmd playwright test --config playwright.stage6c.config.ts --reporter=json
Pop-Location
./xKsef.Web/tests/stage6c/host/Manage-IsolatedHost.ps1 -Action Stop -EvidenceDirectory $evidence
```

Bootstrap tworzy wyłącznie losową własną bazę `xKsef_Tests_GUID`, potwierdza LocalDB i zapisuje dowód własności **przed** zastosowaniem istniejących 25 migracji oraz publikacją katalogu technicznego. Nie korzysta z konfiguracji bazy aplikacji. Host ma osobny tymczasowy key-ring poza repozytorium, ukryte okno oraz guard blokujący zewnętrzne żądania HttpClientFactory i zastępujący pobieranie certyfikatów syntetycznym pustym wynikiem. Guard pochodzi z zachowanego pomocnika 6B; nie jest częścią produkcyjnej aplikacji.

Konfiguracja Playwright dziedziczy bramkę rzeczywistego PID/ścieżki API oraz jego sesji SQL. Nie omijać tej bramki. Po bezczynności pula SQL może zamknąć wszystkie połączenia; Warm-IsolatedHost weryfikuje tożsamość procesu i bazę, a tylko przy pustej puli wykonuje jeden odrzucony login syntetyczny. Ten login podlega istniejącemu limiterowi. W razie HTTP 429 odczekać normalne okno; nie zwiększać limitów ani retry. Istniejące zestawy VAT/produkty/6B wykonywać osobno, z uwzględnieniem wspólnego okna logowania.

Testy funkcjonalne używają rzeczywistych nowych kontrolek React. API służy do przygotowania danych i istniejących operacji approve/unapprove; SQL osobno potwierdza persystencję. Utrata odpowiedzi jest kontrolowaną usterką transportu **po rzeczywistym COMMIT**, a nie atrapą zapisu. Sesja konta pozostaje w pamięci testów, bez pliku storageState.

Pomiar R05-C ma osobny timeout 300 s i tworzy syntetyczne 100 tys. produktów oraz cen przez SQL wyłącznie w bazie z dowodem własności. Klonowanie rekordów jest fixture pomiaru list/wyboru, nie testem stu tysięcy operacji POST ani gwarancją ich create/replay. Rzeczywisty UI obejmuje 1/100/1000/10000 linii z nowym wyborem do jednej istniejącej pozycji; pełne zestawy źródeł jednego/różnych produktów mierzą osobne testy Vitest. Żaden wynik nie jest SLA, pomiarem produkcyjnym ani końcowym benchmarkiem 6E. Próbki heap nie są szczytem ani sumą alokacji. Źródła pomiarów są wersjonowane, wyniki pozostają w ignorowanym artifacts/.

Stop usuwa wyłącznie PID/bazę/key-ring wskazane w dowodzie własności, po sprawdzeniu ścieżek i nazw, i potwierdza ich brak. Nie usuwać obcych procesów, baz ani historycznych artefaktów. Jeżeli start albo testy się nie powiodą, zachować logi i nadal posprzątać własne zasoby.
