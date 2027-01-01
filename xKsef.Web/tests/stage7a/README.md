# Rzeczywiste przekroje 7A

`playwright.stage7a.config.ts` obejmuje 46 scenariuszy React–API–SQL profilu sprzedawcy: osiem pierwotnych, 20 dodanych w remediation S7A-AUD-R01–R05, dwa malformed chunked z drugiej rundy oraz 16 przypadków ingressu z trzeciej rundy. Dziedziczy kontrolę faktycznego PID/ścieżki API oraz jego połączeń SQL. Nie uruchamiać ich przeciw bazie roboczej. Dane, konta i profile są syntetyczne.

`seller-profile-ingress.spec.ts` sprawdza cztery przepełnienia rozmiaru chunku w podzielonych zapisach TLS, składnię prefiksów/separatorów/rozszerzeń/trailerów, natywne statusy 408 i 431, przerwanie niekompletnego Content-Length/chunked oraz HTTP/2 RST_STREAM. Porównuje SQL przed/po i sprawdza działanie poprawnego odczytu lub jawnego zapisu po odmowie. Rozłączenie nie obiecuje dostarczenia odpowiedzi problemowej do zamkniętego połączenia. Nie zastępuje testów rzeczywistych awarii I/O i COMMIT w .NET.

Nowy zestaw `seller-profile-remediation.spec.ts` sprawdza kanoniczny profil 22176 B z Content-Length i jawnym chunked, 12 kombinacji granic 31999/32000/32001 B i fragmentacji, jednobajtowe ramki z ośmiocyfrowym prefiksem, nadmierne rozszerzenia chunków, limit logiczny przed odczytem form data przez globalny CSRF, rzeczywiste timeouty autoryzacji/profilu, informację MissingProfile w historii oraz powiązanie błędu z kontrolką. Bariery SQL używają wyłącznie dowodu własności tej samej syntetycznej bazy i zwalniają blokadę w `finally`; pomocnik ma także własny deadline i rollback. Testy używają istniejącego bootstrapu z addytywnym trybem `--hold-seller-profile-lock`.

Uruchamiać z katalogu repozytorium po buildzie rozwiązania i `npm run build` w `xKsef.Web`. Wymagane są LocalDB, sqlcmd, Node i zainstalowana przeglądarka Playwright. Nie zmieniać zależności w celu odtworzenia wykonania.

1. Zbudować istniejące projekty pomocnicze:

   ```powershell
   dotnet build xKsef.Web/tests/stage6c/host/bootstrap/Bootstrap.csproj
   dotnet build xKsef.Web/tests/stage6c/host/offline/IsolatedApiGuard.csproj
   dotnet build xKsef.Web/tests/stage6d/sql-probe/SqlProbe.csproj
   ```

2. Wybrać **nowy, nieistniejący** katalog dowodów pod `artifacts/stage6c-implementation/`, np. `stage7a-owner-<unikalny-sufiks>`, i podać jego absolutną ścieżkę:

   ```powershell
   $ownedEvidence = [IO.Path]::GetFullPath('artifacts/stage6c-implementation/stage7a-owner-unikalny-sufiks')
   dotnet xKsef.Web/tests/stage6c/host/bootstrap/bin/Debug/net10.0/Bootstrap.dll $ownedEvidence
   ```

   Bootstrap tworzy własną bazę `xKsef_Tests_<GUID>`, zapisuje dowód własności, wykonuje migracje i publikuje lokalny katalog referencyjny. Dowód zachowuje nazwę istniejącego harnessu `stage6c-implementation`.

3. Uruchomić `Manage-IsolatedHost.ps1 -Action Start -EvidenceDirectory $ownedEvidence` z `xKsef.Web/tests/stage6c/host/`, zaczekać na `Now listening` w `api.stdout.log`, następnie wykonać:

   ```powershell
   node xKsef.Web/tests/stage6c/host/Warm-IsolatedHost.mjs $ownedEvidence
   ```

   Host ma oddzielny keyring i blokadę zewnętrznego HTTP. Zajętego portu nie przejmować od innego procesu.

4. Ustawić kontekst wyłącznie z zapisanego dowodu:

   ```powershell
   $env:XKSEF_STAGE5_DATABASE = (Get-Content -Raw (Join-Path $ownedEvidence 'database-created.json') | ConvertFrom-Json).database
   $env:XKSEF_STAGE6C_EVIDENCE = $ownedEvidence
   ```

5. W `xKsef.Web` wykonać `npx playwright test --config playwright.stage7a.config.ts`. Wyniki JSON, HTML i output kierować do nowego katalogu bieżącego wykonania przez standardowe zmienne Playwright i `--output`. Zachować failed/trace; retries pozostają 0.

6. Przed sprzątaniem, po pozytywnym pełnym zestawie, wykonać odczytowy pomiar:

   ```powershell
   dotnet xKsef.Web/tests/stage6d/sql-probe/bin/Debug/net10.0/SqlProbe.dll $ownedEvidence --seller-profile
   ```

   Powstaje `seller-profile-sql-cost.json`: trzy odczyty dla każdego z dokumentów 1/100/10000 linii, osobne liczniki komend EF i rund SqlClient, dane/token bez zmiany. Program wymaga istniejącej własnej bazy i kompletu danych utworzonego przez scenariusz maksymalnego profilu. Nie wykonuje biznesowego DML.

7. W `finally` uruchomić `Manage-IsolatedHost.ps1 -Action Stop -EvidenceDirectory $ownedEvidence`. Skrypt weryfikuje tożsamość procesu, bazy i keyringu, usuwa własne zasoby i zapisuje kontrolę ich nieobecności w `cleanup.json`. Katalogu dowodów nie usuwać.

Pełna regresja 7A zachowuje również pięć wcześniejszych konfiguracji: VAT, produkty, powiązania produktów, 6C i 6D. Każdą uruchamiać na osobnym świeżym hoście/bazie. To odrębne przypadki od 46 powyżej. Skrypty konkretnego wykonania i manifesty znajdują się w dossier wskazanym w raporcie implementacji lub remediation; surowe artefakty są lokalne i nie wchodzą do czystego klonu.
