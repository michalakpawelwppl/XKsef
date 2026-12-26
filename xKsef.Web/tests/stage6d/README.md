# Rzeczywista weryfikacja 6D

Wymagane są istniejące narzędzia projektu: Windows, .NET, LocalDB, sqlcmd, Node i Playwright. Nie dodano zależności. Funkcjonalne testy używają rzeczywistych kontrolek React; API przygotowuje dane i kontrolowane zmiany źródła, SQL niezależnie sprawdza persystencję.

Uruchamiać wyłącznie na własnym izolowanym hoście zgodnie z [procedurą 6C](../stage6c/README.md). Zachowano ten sam przejrzany bootstrap, blokadę zewnętrznych wywołań i cleanup. Utworzyć **nowy** katalog pod `artifacts/stage6c-implementation/` (ograniczenie istniejącego helpera), np. `stage6d-owned-<unikalny-sufiks>`. Nazwa `createdBy=stage6c-implementation` w dowodzie własności wynika z użycia niezmienionego helpera, nie z przypisania testów 6D do historycznego wyniku 6C.

Po buildach API, React i helperów, bootstrapie i starcie hosta poczekać na komunikat `Now listening` w jego własnym logu, a następnie wykonać Warm-IsolatedHost. Nie zmieniać zajętego portu lub nieznanego procesu. Konfiguracja dziedziczy bramkę PID/ścieżki API i rzeczywistej sesji SQL z konfiguracji VAT. Zmienne środowiska ustawiane dla procesu testowego:

```powershell
$env:XKSEF_STAGE5_DATABASE = '<baza z własnego database-created.json>'
$env:XKSEF_STAGE6C_EVIDENCE = '<absolutny katalog własnego hosta z dowodem własności>'
$env:XKSEF_STAGE6D_EVIDENCE = Join-Path (Get-Location) 'artifacts/stage6d-implementation'
$env:PLAYWRIGHT_JSON_OUTPUT_NAME = Join-Path $env:XKSEF_STAGE6D_EVIDENCE 'real-new-run.json'
Push-Location xKsef.Web
npx.cmd playwright test --config playwright.stage6d.config.ts --reporter=json
Pop-Location
```

Każdemu ponowieniu przydzielić nowy plik raportu i katalog `--output`, zachowując wyniki/trace poprzedniej próby. Po testach wykonać Stop istniejącego helpera dla dokładnie własnego katalogu dowodów. Stop usuwa tylko zweryfikowany PID, bazę i tymczasowy keyring; nie usuwać obcych procesów, baz i historycznych artefaktów. Sesje syntetycznych kont pozostają w pamięci, bez storageState. Limiterów logowania nie omijać i nie zwiększać.

`performance.spec.ts` tworzy 100000 produktów z dwiema cenami w syntetycznym tenancie oraz przygotowuje dokumenty 1/100/1000/10000 linii dla jednego i różnych produktów. SQL bulk służy wyłącznie jako fixture; nie dowodzi 100000 operacji POST/replay ani rozwoju WPF. Pełny Refresh i zmiana waluty wykonują się kontrolkami aplikacji na wszystkich liniach. Wynik SQL obejmuje liczbę zmienionych linii, nie tylko pierwszą widoczną komórkę. Zapisywane metryki zawierają rzeczywiste bajty żądań, czasy etapów i próbkę heap; próbka nie jest szczytem ani sumą alokacji, wyniki nie stanowią SLA. Każdy profil i nieudana próba musi pozostać w raporcie wykonawczym. Nie podnosić limitów, aby zaliczyć pomiar.

Każdy z ośmiu profili ma własny kontekst przeglądarki i dwa pełne powtórzenia na osobnych dokumentach w tym samym kontekście. Powtórzenia nie zwiększają liczby przypadków runnera. Pomiary wyłączają trace, aby nie kopiować wielkich odpowiedzi dokumentu do inspektora; zachowują asercje kontrolek, pełne kontrole SQL, metryki, raport runnera i screenshot niepowodzenia. Funkcjonalne specyfikacje 6D nadal zachowują trace niepowodzeń. Wcześniejsze trace/próby pozostają w dowodach. Duże body odpowiedzi nie jest ponownie pobierane przez inspektor do samego komunikatu asercji — status HTTP i niezależna weryfikacja wszystkich zapisanych wierszy pozostają wymagane.

Standardowe testy kontrolek z kontrolowanym API są w `tests/e2e/stage6d-refresh.spec.ts`, jednostkowe w `src/features/salesInvoices/productRefresh.test.ts`, a API/SQL i pomiary rund protokołu w `xKsef.Tests/Integration/Stage6D*.cs`. Nie liczyć ponownych przebiegów, asercji i historycznych prób audytowych jako nowych przypadków.

`node xKsef.Web/tests/stage6d/measure-source-graphs.mjs` (z katalogu repozytorium) wykonuje dodatkowy lokalny pomiar M03 rzeczywistych funkcji writeDraft/selectionRequest i strażnika bajtowego klienta. Używa istniejącego TypeScript do załadowania modułów, bez nowych zależności. Mierzy po trzy powtórzenia grafów 2/32/256/1000/10000 receptur, zachowanie wszystkich osiągalnych kroków i odmowę przed HTTP dla niepodzielnego żądania ponad 4 MB. Tokeny mają syntetyczny kształt i nie są przedstawiane jako zweryfikowane digesty serwera; ten pomiar nie wchodzi do liczby przypadków runnera. Osobny scenariusz M03 w product-refresh.spec.ts wykonuje kontrolkami kopię odświeżonej kopii, dwie niezapisane zmiany waluty i rzeczywisty zapis z pełnymi recepturami oraz weryfikacją SQL. Czas odpowiedzi obejmuje transport i kanonizację; nie jest izolowanym pomiarem CPU samej kanonizacji.

Pomocniczy `sql-probe/SqlProbe.csproj` ma wyłącznie referencję do istniejącej Infrastructure, bez nowych pakietów. Po buildzie (`-p:BuildProjectReferences=false -p:NuGetAudit=false`) uruchomić jego DLL z absolutnym katalogiem dowodu własności jako jedynym argumentem. Wymaga istniejącej, niesprzątniętej syntetycznej bazy LocalDB i jednego tenanta z kartoteką 100 tys. produktów. Wykonuje tylko compare (bez DML), z rzeczywistymi TenantPermissionService/TenantAccessService i przechwyceniem liczby komend EF osobno od ServerRoundtrips SqlClient. Trzy powtórzenia 1/200/201/1000 źródeł zapisuje w M01-sql-catalog-profiles.json. Pierwsza próba rozmiaru nie oznacza zimnego cache systemu/SQL; bajty DTO nie są bajtami pakietów HTTP. Pomiar pozostaje poza liczbą przypadków runnera.
