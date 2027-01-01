# Niezależny reaudyt 7A po S7A-AUD-R01–R05 — 2026-12-31

**S7A-AUD-R01–R05: poprawki potwierdzone niezależnie w zbadanym zakresie; rekomendowane do formalnego zamknięcia przez właściciela. Pełna obowiązkowa regresja: 6706/6706.** Nie pozostał potwierdzony blokujący Medium pierwotnego audytu. Reaudyt ujawnił **0 nowych Critical, 0 High, 0 Medium i 2 Low**: błędne 500 dla wadliwego chunked oraz brak aktualnej, jednoznacznej instrukcji operatorskiej M7-A w przekazanym kandydacie.

**Rekomendacja: wstrzymać formalny odbiór do rozliczenia dwóch nowych Low przez właściciela — naprawy i osobnej weryfikacji albo jawnego przyjęcia ryzyka.** Nie przypisuję nowym Low wcześniejszej akceptacji pięciu odziedziczonych ustaleń. Nie jest to formalna akceptacja 7A ani zgoda na aktualizację bazy użytkownika. **Baseline pozostaje 6507/6507; 7A i etap 7 nieodebrane; 7B–7J nierozpoczynane.**

## 1. Rola i podstawa

Praca odbyła się wyłącznie w roli audytora, w odrębnej sesji od implementacji i remediation. Nie poprawiano aplikacji ani istniejących testów implementacyjnych. Własne programy, przypadki i wyniki znajdują się w [osobnym dossier](../artifacts/stage7a-reaudit-20261231/). To niezależna weryfikacja wykonania, nie certyfikacja zewnętrznej organizacji.

Podstawa: [pierwotny audyt](Stage7AIndependentAudit20261231.md), [remediation](Stage7ARemediation20261231.md), [implementacja](Stage7AImplementation20261231.md), [przygotowanie](Stage7AImplementationPreparation.md), zaakceptowane [kontrakty](Stage7ContractDecisions20261229.md), [plan](Stage7SalesInvoiceFormImplementationPlan.md), [aktualna analiza](Stage7SalesInvoiceFormAnalysisUpdated.md) i [odbiór 7.0](Stage7PlanAcceptance20261229.md), wraz z audytem/reaudytem planu i rejestrem odziedziczonych ustaleń. Zachowano 18 decyzji D01–D10/U01–U07/GUS-01 i ich granice. O01 nadal rozdziela profil/provider/prawa 7A od pełnej ochrony przyjmowania Seller w 7C/7I.

Metoda obejmowała porównanie źródeł i archiwów, analizę przyczyn i asercji, niezależną kompilację, pełną regresję oraz własne próby rzeczywistego HTTP/1, HTTP/2, React, SQL, startu API, upgrade i native restore. Wszystkie zapisy dotyczyły wyłącznie własnych syntetycznych baz LocalDB. Hosty miały izolowane keyringi i blokadę zewnętrznego HTTP. Nie używano live KSeF/GUS ani bazy użytkownika.

## 2. Kandydat i integralność

Stan kandydata utrwalono **2026-12-31 15:00:29 UTC**, przed niezależnymi buildami i regresją.

| Element | Potwierdzony stan |
|---|---|
| HEAD / gałąź | `f237f7030f897c4f74f7b14de630ea918037d3da`, master |
| Lokalne master i origin/master | Ta sama referencja; bez nowego odczytu zdalnego serwera |
| Staging | Pusty; bez staged diff |
| SHA-256 indeksu | `7C9FF9980A3C5C264D42886762E4BA04DBF7FE113EF4823BD71498A899CB9FD9` |
| Zakres kandydata | **1338 plików** HEAD wraz z utrwalonym katalogiem roboczym, także plikami nieśledzonymi |
| Własne archiwum | 1338/1338 zgodnych wpisów; SHA-256 `5E64B782706EC8D4740D2BBB1CC14A587DF0007041A821AC1F1161C4344E75BB` |
| Archiwum po remediation | 1338/1338 zgodnych wpisów; SHA-256 `07D10CA7CF3CD46530329EECEE9CF4EAEC367D18C8CBCAC111359F51DDF6D199` |
| Archiwum pierwotnie audytowane | 1330/1330 zgodnych wpisów; SHA-256 `7E73124F710FF8418CFDD22732220EAEB7F63EF21D2D35E2A65A5F518C3EDAB0` |

Przedmiotem reaudytu jest katalog roboczy związany tymi sumami, nie sam czysty checkout HEAD. Względem wejścia remediation: **osiem zmian i siedem dodatków, bez usunięć**, dokładnie deklarowane 15 plików. Względem pierwotnego inwentarza audytu: osiem zmian i osiem dodatków; dodatkową pozycją jest zachowany raport pierwszego audytu. Pięć zmienionych plików produkcyjnych to kontroler i handler profilu, klient i strona profilu oraz `SalesInvoiceForm.tsx`. Pozostały przyrost dotyczy harnessu, nowych testów i dokumentacji. Nie zmieniono dawnych plików z asercjami w ramach remediation.

| Kontrola | Wynik |
|---|---:|
| Historyczne dowody implementacji i audytu chronione przez remediation | **7427/7427**, bez rozbieżności |
| Pozycje końcowego manifestu dowodów remediation | **1648/1648**, bez rozbieżności |
| Sześć obiektów pieczęci remediation | **6/6** |
| Dziewięć obiektów pieczęci pierwotnego audytu | **9/9** |
| Referencje: osiem dokumentów, 50 plików dawnych migracji, 18 projektów/zależności | **76/76** |
| Niezależnie zbudowane biblioteki produkcyjne | **5/5 bajtowo identycznych** z bibliotekami badanego kandydata i uruchamianego API |
| Własny świeży `xKsef.Tests.dll` | Bajtowo identyczny z końcowym zestawem remediation |
| Niezależny build React | **30/30 identycznych plików** |

Pierwszy skrypt freeze odnotował różnicę `AGENTS.md` względem pieczęci sprzed remediation. Rozliczono ją jako deklarowaną późniejszą aktualizację statusu, zgodną z manifestem ośmiu zmian. Nie oznaczała naruszenia bieżącego kandydata lub historycznych wyników. Początkowy sandbox odrzucił spawn Git; następne utrwalenie ma własny zapis i rzeczywiste sumy.

Dowody: [wejście](../artifacts/stage7a-reaudit-20261231/candidate-entry.json), [archiwa](../artifacts/stage7a-reaudit-20261231/archive-integrity.json), [kontrola po regresji](../artifacts/stage7a-reaudit-20261231/integrity-after-regression.json). Integralność hashy jest kontrolą lokalnych bajtów, nie dowodem zewnętrznego przechowania lub semantycznej kompletności każdej dawnej asercji.

## 3. Ocena S7A-AUD-R01–R05

### R01 — Medium: limit payloadu i framing

**Przyczyna źródłowa usunięta.** Natywny budżet transportu PUT wynosi teraz **416025 B**, a osobny filtr bezwzględnie liczy **32000 B całego envelope UTF-8**. Wzór transportu `13 × (32000 + 1) + 12` obejmuje zwykły framing najmniejszych chunków z ośmiocyfrowym prefiksem i pierwszy nadmiarowy bajt. Nie zwiększa dopuszczalnej ilości danych profilu. Nadmierne rozszerzenia chunków pozostają objęte skończonym budżetem.

Filtr czyta porcjami najwyżej 4096 B, ogranicza odczyt i bufor do 32001 B, odmawia znanemu nadmiernemu Content-Length przed odczytem i przewija poprawne body przed bindingiem. Kolejność `IOrderedFilter` umieszcza go po filtrach autoryzacji i przed globalnym CSRF mogącym czytać form data. CSRF, tenant i prawa pozostają wymagane. Nie ma zmiany modelu, kontraktowych limitów lub globalnej polityki starszych tras.

Własne IA01–IA04/IA08 oraz IC01 potwierdziły maksymalny profil, granice także na istniejącym rekordzie, brak częściowego DML, odmowę nieukończonemu nadmiernemu strumieniowi oraz brak obejścia przez nieprawdziwy Content-Length przy chunked. Szczegóły w §4. Nowe trwałe testy wykonawcy rzeczywiście używają Kestrel/TLS i ramek, a nie samego TestServer. Obejmują również największe prefiksy, nadmierne rozszerzenie i kolejność przed CSRF.

Red 22176 B 200/413 odpowiada staremu kodowi i utrwalonym odpowiedziom. Dodatkowy red form data 32001 B → 400 ujawnił rzeczywistą lukę kolejności; green daje 413. Nie deklaruję ponownego uruchomienia starego API w tej sesji: zweryfikowano integralność red, przyczynę w starym/nowym kodzie i powtórzono niezależnie postconditions na poprawionym runtime. **R01 rekomendowane do formalnego zamknięcia.** Nowe ustalenie dotyczące wadliwych ramek w §5 nie jest powrotem błędu limitu.

### R02 — Low: timeout authorization locka

**Przyczyna usunięta w nowej trasie.** Handler rozpoznaje konkretny istniejący `SalesInvoiceOperationConflictException` z kodem `ConcurrencyConflict` i mapuje go na 409 `SellerProfileLockUnavailable`. Analiza osiągalnych wywołań potwierdza kontrolowaną odmowę ochrony transakcyjnej; nie dodano retry ani zapewnienia rollbacku dla dowolnego wyjątku po COMMIT. Inne kody/wyjątki nadal pozostają unknown, a obsługa jest ograniczona do ścieżki profilu.

Własna IA05 utrzymywała rzeczywistą blokadę authorization A. PUT otrzymał właściwy 409 po timeout, cały istniejący rekord pozostał identyczny, lokalny surowy tekst nie zniknął. Tenant B mógł wykonać zapis; następna świadoma próba A po zwolnieniu przeszła. Piętnaście nowych przypadków .NET obejmuje m.in. oba warianty ścieżki, unknown i separację starszych endpointów. Red 500 → green 409 jest wiarygodny lokalnie i zgodny z przyczyną. **R02 rekomendowane do zamknięcia.**

### R03 — Low: diagnoza 409 w UI

**Przyczyna usunięta.** UI rozróżnia kody LockUnavailable, AlreadyExists i VersionConflict, a nierozpoznanego 409 nie nazywa automatycznie zmianą wersji. Nie podmienia tokena ani nie wysyła automatycznego PUT.

Własna IA05, oddzielnie dla authorization i seller-profile locka, potwierdziła tekst o chwilowej niedostępności, zachowanie danych i jawne ponowienie. Następnie rzeczywisty konkurencyjny update na tej samej sesji dał odrębny VersionConflict i komunikat o wersji; cały stan SQL pozostał bez zmian po odmowie. Nowe testy React/standardowe UI utrwalają także AlreadyExists i nieznany kod. Red/green odpowiada zmianie logiki wyboru komunikatu. **R03 rekomendowane do zamknięcia.**

### R04 — Low: MissingProfile w istniejącym dokumencie

**Przyczyna usunięta.** Informacja zależy od stanu źródła również przy istniejącym `id`; nie jest ograniczona do nowego formularza. Zmiana dotyczy informacji, bez refresh/rebind.

IA06 otworzyła zapisany historyczny snapshot z kontaktami, korespondencją i EORI przy Missing, sprawdziła informację, następnie utworzyła profil i ponownie otworzyła dokument. Dane historyczne, wersja DTO oraz pełne rekordy Party pozostały identyczne. Standardowa regresja dodatkowo obejmuje Draft/Approved bez zapisu. Rzeczywista własna próba dotyczyła Draft; nie przedstawiam wariantu Approved z mocka jako nowego dowodu SQL. **R04 rekomendowane do zamknięcia.**

### R05 — Low: błędy i właściwa kontrolka

**Przyczyna usunięta w zbadanych ścieżkach.** Walidacja zachowuje strukturalne ścieżki; kontrolki mają identyfikatory, `aria-invalid` i `aria-describedby`, a lista błędów linki kierujące fokus. Potwierdzone issues API 400 ustawiają fokus na liście; 503 z podobną treścią pozostaje unknown. Pisanie nie przenosi automatycznie fokusu.

IA07 niezależnie sprawdziła zmianę kolejności i usunięcie kontaktu: błąd wskazywał aktualne pole po zmianie indeksów, link klawiaturowy kierował do niego, poprawienie usuwało nieaktualny opis, a nazwa i brak zapisu SQL pozostawały zachowane. Pełny standard sprawdza również wiele pól jednocześnie, fokus po API i zachowanie innych danych. Red braku atrybutu i green są spójne z DOM i kodem. Nie jest to certyfikacja wszystkich czytników ekranu. **R05 rekomendowane do zamknięcia.**

## 4. Własna kontrola HTTP i zasobów

| Próba | Rzeczywisty wynik |
|---|---|
| Maksymalny kanoniczny profil, **22176 B**, wszystkie pola na dopuszczalnych granicach, escaped Unicode | 200 z Content-Length, chunked po 1 B oraz zmiennym podziałem 3/1/7/31 B; pełne Data zgodne z wejściem i kontrola SQL |
| Istniejący profil: **31998/31999/32000/32001/32002/2000000 B** | Odpowiednio 200/200/200/413/413/413; Content-Length i dwa różne podziały chunked; niewysłane EORI zachowane, przy odmowie pełny stan profili/Party/grantów identyczny |
| Chunked 32001 B bez końcowego chunku | 413 odebrane przed zakończeniem strumienia; brak DML |
| Content-Length **1000000000**, bez wysłania body | 413 odebrane bez dostarczenia gigabajta; brak DML |
| HTTP/2 z wynegocjowanym ALPN **h2**, z Content-Length i bez niego | W obu wariantach 31999/32000/32001 → 200/200/413, SQL identyczny po odmowie |
| Chunked przy jednoczesnym Content-Length **1** albo **1000000000** | W obu wariantach payload 32000/32001 → 200/413; serwer zamknął połączenie; brak zapisu po 413 |
| Brak sesji / obcy tenant / brak lub zły CSRF / brak Manage / token drugiego tenanta | 401 / 403 / 400 / 403 / 409; brak niepożądanej zmiany danych |
| Nadmierne form data chunked bez CSRF | 413 przed odczytem form data przez CSRF, bez DML |
| Trwała regresja wykonawcy: skrajne prefiksy i nadmierne rozszerzenie chunku | Poprawny 32000 przyjęty, 32001 odrzucony; nadmierny framing odrzucony, brak DML |

Wariant CL+TE rozliczono po sprawdzeniu [RFC 9112 §6.1 i §6.3](https://www.rfc-editor.org/rfc/rfc9112.html#section-6.1): serwer może odrzucić taki request albo przetworzyć go według TE, zamykając połączenie. Własne początkowe wymaganie zawsze 400 było zbyt silne. Nie klasyfikuję zgodnego zapisu małego body jako obejścia limitu; dodatkowe IC01 rzeczywiście sprawdzają oba progi i zamknięcie połączenia.

Ochrona przed niekontrolowanym buforowaniem jest potwierdzona analizą ograniczonego odczytu, trwałymi wirtualnymi próbami 1 GB oraz własną odpowiedzią przed końcem strumienia/bez body. Nie mierzono całego RSS, wszystkich alokacji serwera lub skali wielu równoległych połączeń. Nie rozszerzam wyniku na dowolny reverse proxy, HTTP/3 lub dowolnie wielki narzut protokołu.

## 5. Nowe ustalenia

### S7A-REAUD-R01 — Low, otwarte: wadliwy chunked zamieniany na 500/unknown

Poprawnie uwierzytelniony PUT do profilu z `Transfer-Encoding: chunked` i body `Z\r\n` albo `1\r\nx!!0\r\n\r\n` zwraca **500 `UnexpectedError`**, zamiast kontrolowanego błędu klienta 400. Oba warianty odtworzono w IA10 oraz na drugiej świeżej bazie w ID02: **cztery niezgodne wykonania, bez zmiany pełnego stanu profili**, także już istniejących.

Przyczyna: parser zgłasza `BadHttpRequestException` dotyczący niepoprawnego framingu. [Filtr body](../xKsef.Api/Controllers/SellerProfileController.cs) przechwytuje wyłącznie 413, a [handler profilu](../xKsef.Api/ExceptionHandlers/SellerProfileExceptionHandler.cs) pozostały znany błąd odczytu requestu klasyfikuje jako nieoczekiwany błąd serwera. Klient przechodzi w unknown mimo odmowy przed bindingiem i DML. To narusza rozróżnienie niepoprawnego wejścia od niepewnego zapisu.

Nie wykazano obejścia 32000 B, utraty danych lub autoryzacji. Nie przypisuję wprowadzenia tej luki remediation: analogiczne domyślne mapowanie występowało już w pierwotnym 7A. To nowe ustalenie reaudytu, odrębne od poprawionego R01 i starszego S6B-AUD-R03.

Zalecenie do osobnego zlecenia: ograniczona klasyfikacja znanych błędów odczytu requestu, z trwałą próbą rzeczywistego Kestrel dla wadliwych ramek, całym SQL bez zmian i zachowaniem unknown dla rzeczywistej utraty wyniku po COMMIT. Nie zmieniać globalnie wszystkich wyjątków w pewną odmowę. Dowody: [pierwszy zestaw](../artifacts/stage7a-reaudit-20261231/independent.json), [powtórzenie](../artifacts/stage7a-reaudit-20261231/diagnostic.json), załączniki w `extracted/`.

### S7A-REAUD-R02 — Low, otwarte: brak aktualnej procedury operatorskiej M7-A

W przekazanym kandydacie istnieją plan i zasady rollout/restore, opis testów oraz stare przykłady poleceń migracyjnych dla wcześniejszych etapów. Brakuje jednej aktualnej instrukcji wiążącej **konkretną M7-A, rzeczywistą bazę docelową, zgodne binaria/UI, preflight, kopię/restore, jawne polecenie i kontrolę po aktualizacji**. README 7A dotyczy syntetycznego harnessu. Plan przyszłego wdrożenia i bootstrap tworzący nową bazę nie zastępują instrukcji aktualizacji istniejącej bazy użytkownika.

Ryzyko jest operacyjne: nowy API prawidłowo odmówi startu na starym schemacie, a kopiowanie dawnych poleceń może wybrać niewłaściwy target lub bazę. Nie jest to wada wykonania M7-A — upgrade i start zweryfikowano dodatnio. Brak planowanego samodzielnego wdrożenia 7A ogranicza bieżący wpływ, stąd Low.

Zalecenie: osobno przygotować i przejrzeć aktualny runbook przed zezwoleniem na aktualizację bazy użytkownika. §8 podaje zweryfikowane elementy i wymagane bramki jako rekomendację audytową; nie oznacza istnienia gotowego runbooka w badanym kandydacie ani zgody na jego wykonanie. [Wynik przeglądu dokumentacji](../artifacts/stage7a-reaudit-20261231/migration-procedure-search.txt).

## 6. Pełna regresja i sposób liczenia

| Zestaw | Formalny baseline | Pierwotne 7A | Po poprawkach | Niezależny reaudyt |
|---|---:|---:|---:|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4794 | 4879 | 4894 | **4894/4894** |
| GUS offline | 13 | 13 | 13 | **13/13** |
| React | 1223 | 1262 | 1269 | **1269/1269** |
| Standardowy Playwright | 409 | 426 | 434 | **434/434** |
| Rzeczywiste React–API–SQL | 68 | 76 | 96 | **96/96** |
| **Razem** | **6507** | **6656** | **6706** | **6706/6706** |

Końcowe obowiązkowe zestawy: **0 failed, 0 skipped, 0 flaky**. Standard to **jeden pełny przebieg, workers=1, retries=0**, 21,3 min. .NET: jeden pełny przebieg, około 27 min 14 s, ze świeżego własnego `candidate/bin/Debug/net10.0-windows/xKsef.Tests.dll`, z dotychczasowym `GusQuota.Sql.runsettings` i włączonym SQL quota. GUS to wyłącznie 13 testów bezpieczeństwa offline. Nie składano zestawu z wyników pojedynczych powtórek.

Pełne rzeczywiste konfiguracje: VAT **4/4**, produkty **13/13**, sources **5/5**, 6C **17/17**, 6D **29/29**, 7A **28/28**. Każda miała własną bazę/host/keyring; guard potwierdzał rzeczywisty PID i bazę API. Zachowano próby do 100000 produktów i 10000 linii oraz testy konkurencji i replay. Nie utożsamiam tego z nową pełną kampanią E9 lub SLA.

Porównano multizbiory rejestracji, nie same sumy: zachowane **6507 formalnego baseline, 6656 pierwotnego kandydata i 6706 remediation**; brak usuniętych dawnych przypadków. Przyrost pozostaje **+50 do 6656 i +199 do 6507**, bez zmiany formalnego baseline. Licencje, diagnostyka sekretów uruchamiana przez npm test, TypeScript/Vite i buildy przeszły. Istniejące ostrzeżenia NuGet/nullable są w logach; nie audytowano ponownie wszystkich zależności i nie zmieniano ich wersji.

Raw i inwentarze: [regression-summary.json](../artifacts/stage7a-reaudit-20261231/regression-summary.json), `dotnet/regression.trx`, `gus/gus.trx`, `react.json`, `standard.json`, `real-{vat,products,sources,stage6c,stage6d,stage7a}.json` oraz odpowiadające logi i exit codes.

## 7. Dodatkowe próby i rozliczenie niepowodzeń

### 7.1. Własne wykonania

| Wykonanie | Rzeczywisty wynik i rozliczenie |
|---|---|
| Pełny własny zestaw, 15 rejestracji | **12 passed / 3 failed / 0 skipped**. Dwa failed to IA10, nowe rzeczywiste 500. IA09 użył `socket.end` i nie odebrał odpowiedzi; wynik NaN nie dowodzi statusu HTTP ani odmowy, a pełnej przyczyny braku odpowiedzi nie ustalono |
| Osobna diagnostyka na nowym hoście, trzy rejestracje | **0 passed / 3 failed**. Dwa ID02 potwierdziły 500. ID01 odebrał 200 i zapis małego poprawnego payloadu; własne oczekiwanie zawsze 400 przy CL+TE było błędne |
| IC01 po rozliczeniu semantyki TE, nowy host | **2/2**, cztery żądania: oba progi przy CL=1 i CL=1 GB, zamknięcie połączenia i SQL. Nie zastępuje wcześniejszych wyników i nie naprawia czterech rzeczywistych 500 |
| IL01 we własnym zestawie | Charakterystyka starszego długu, opisana w §9; dodatni wynik asercji narzędzia nie oznacza zgodności 500 z kontraktem 413 |
| Narzędzie migracji, pierwszy build | Failed: brak using dla ApplicationUser i niewłaściwy konstruktor InvoiceContact. Poprawiono wyłącznie własny program; pierwsze log/exit zachowane |
| Migracja, próba 1 | API zatrzymał guard keyringu w repozytorium, przed sprawdzeniem migracji. To błąd runnera; brak dowodu wymaganej odmowy schematu. Własna baza/keyring posprzątane |
| Migracja, próba 2 | Prawidłowa odmowa startu z brakującą M7-A i 25 migracjami bez zmian. Runner przerwał się przy ostrzeżeniu stderr EF potraktowanym przez PowerShell jako wyjątek. Cleanup potwierdzony |
| Migracja, próba 3 | Upgrade/start poprawne, ale porównanie trzech dużych tabel obejmowało tylko pierwszy fragment `FOR JSON`; wynik zachowany jako **niepełny dowód danych**, nie pełne 46/46 |
| Migracja, próba 4 | Własna dodatkowa kontrola kompletnego JSON przerwała przygotowanie przy pustym wyniku nowego wariantu helpera. Nie wykonano właściwej próby startu; baza usunięta z dowodu własności |
| Migracja, próba 5 | **Pełny dodatni cykl**: 25 → odmowa startu → jawne M7-A → 26 → start; kompletne JSON i całe dane 46 istniejących tabel zgodne, zero backfill, model zgodny |
| Native restore, pierwsze własne wykonanie | Failed przed backup: deserializacja camelCase używała domyślnych opcji zamiast Web. Dwie własne bazy usunięte; log/exit zachowane |
| Native restore, końcowe własne wykonanie | **1/1**, BACKUP COPY_ONLY/CHECKSUM, VERIFYONLY, RESTORE do drugiej własnej bazy, kompletne dane 47 tabel i granty bez zmian; obie bazy i własna kopia usunięte |

Nie ma ukrytego automatycznego retry. Własne wyniki przeglądarkowe są łącznie **20 wykonaniami: 14 passed i 6 failed**: cztery failed to odtworzony błąd aplikacji, jeden to błędne własne oczekiwanie 400, a jeden pozostaje nierozstrzygniętą obserwacją braku odpowiedzi w pierwszym helperze TLS. Dodatnie IC01 nie oznacza naprawy tej historycznej obserwacji. Nie przedstawiam tych wykonań jako dodatniej pełnej regresji funkcjonalnej. Weryfikacja cleanup miała także pierwszy błąd niezgodnych opcji `sqlcmd -h/-y 0`; poprawiono wyłącznie odczyt katalogu i zachowano historię narzędziową.

### 7.2. Pierwsze .NET wykonawcy: 4891/4894

**Trzy błędy wynikają z deterministycznego układu uruchomienia testów, nie z wykazanej wady implementacji, losowej niestabilności lub usuniętej asercji.** Historyczny TRX zawiera dokładnie trzy failed, bez pominięć:

- `SalesInvoiceOperationCompletedCreateCanBeReplayedFromAnotherOperatingSystemProcess` — sprawdzenie istnienia DLL zakończone false;
- `SalesInvoiceOperationHardProcessKillRollsBackUncommittedWorkOrReplaysCommittedWork`, committed=false i true — tekst błędu dotnet zamiast `READY`.

Obie klasy wyliczają konfigurację z nazwy rodzica `AppContext.BaseDirectory`. Dla płaskiego `.../stage7a-remediation-20261231/test-bin` otrzymują `stage7a-remediation-20261231`, przez co budują **nieistniejący** `xKsef.Tests.OperationReplayProbe/bin/stage7a-remediation-20261231/net10.0/xKsef.Tests.OperationReplayProbe.dll`. Dla `.../candidate/bin/Debug/net10.0-windows` wyliczają `Debug` i istniejącą bibliotekę.

Niezależnie wyliczono obie ścieżki i uruchomiono błędną: exit **1**, błąd uruchomienia bez wejścia do probe. Poprawny program bez argumentów osiągnął własny guard: oczekiwany exit **2**, bez dostępu do bazy. Sumy obu dawnych klas są identyczne z pierwotnie audytowanymi. Krótkie historyczne czasy failed, miejsce asercji i komunikaty zgadzają się z tą przyczyną. Nowy pełny 4894/4894 dodatkowo wykonuje rzeczywisty replay/kill w poprawnym układzie.

To dowód przyczyny niezależny od dodatniego powtórzenia. Nie zmieniano kodu aplikacji, tych testów, ich timeoutów lub filtrów, aby uzyskać sukces. Pozostaje zależność fixture od konwencji katalogu bin/Debug/framework — własny runner musi ją zachować. [Diagnoza i dokładne ścieżki](../artifacts/stage7a-reaudit-20261231/original-dotnet-diagnosis.json).

### 7.3. Zachowana historia wykonawcy i poprzedniego audytu

Zweryfikowano raw TRX/JSON remediation: red **0/5**, dodatkowy red CSRF **0/1**, target .NET **15/15**, React **46/46**, standard **8/8**, realne **17/17**, wstępne **27/27**, końcowe **28/28**, pierwszy .NET **4891/4894**, target-final **18/18**, końcowy .NET **4894/4894**, oba GUS **13/13**. Pierwsze realne pięć konfiguracji **68/68** i ich pełne końcowe powtórzenie **68/68** pozostają oddzielne. Dwie serie HTTP/2 **3/3**, pomiarów **9/9**, fixture **1/1** i charakterystyki starszych błędów nie zwiększają baseline. Błąd TypeScript exit 2, późniejszy sukces i błąd ścieżki manifestu ENOENT są zachowane.

Historia pierwszego audytu pozostaje zgodna z jego raportem: obowiązkowe 6656/6656; pierwsze realne 6D 20 pass/2 fail/7 niewykonanych i pełne 29/29 po poprawie runnera; własne 6 pass/4 fail/6 niewykonanych, następnie 10 pass/6 fail; celowane locki 0/2; diagnostyki ingressu 13/15, 16/20 i 14/20 zgodnych obserwacji. Nie zmieniono ich na sukces.

Zachowano również historię pierwotnej implementacji: 7A3 8/8, 12/20, 20/20; 7A4 61/62 → 62/62; UI 13/15 → 18/18 → 18/18; rozszerzenia 69/71 → 71/71, błąd kompilacji, 74/74, 80/80, 1/1, 3/3; celowe red 0/1; dwa przerwane standardy; pełne .NET 4763/4878 i 4875/4879 przed 4879/4879; korekty 54/55 → 56/56; standard 421/426 przed 426/426; realne 6C 16/17 i 7A 7/8 przed pełnymi 17/17 i 8/8. Są to dawne wykonania potwierdzone w dossier, nie ponownie wykonane prototypy tej sesji. [Przeliczenie historycznych prób](../artifacts/stage7a-reaudit-20261231/historical-attempts.json).

## 8. M7-A, start i procedura aktualizacji

Końcowa własna próba użyła istniejącej syntetycznej bazy dokładnie na `20261218080429_AddSalesInvoiceProductSources`, **25 migracji**. Zawierała użytkownika, dwa tenanty jednego TaxEntity, role, historyczną fakturę z kontaktem oraz opublikowane dane referencyjne. Zapisywano pełne rekordy wszystkich 46 istniejących tabel, w tym JSON, audyt i RowVersion.

API przed migracją zakończył proces z diagnostyką wskazującą brak `20261230115702_AddTenantSellerProfiles`; nie uruchomił listenera i nie wykonał automatycznej migracji. Dane i 25 migracji pozostały bez zmian. `Start-Process` nie udostępnił liczbowego exit code w tym runnerze; dowodem odmowy są zakończenie procesu, konkretna diagnostyka, brak listenera i ponowna kontrola bazy — nie przypisuję null wartości niezerowego kodu.

Po wygenerowaniu i przejrzeniu SQL zastosowano **jawną M7-A przez EF CLI z connection stringiem własnej bazy**. API następnie wystartował, chroniona trasa odpowiedziała 401 anonimowi; model nie miał pending changes. Istniejące dane **46/46 tabel** pozostały identyczne przed/po migracji i po starcie; jedyną nową tabelą był pusty `TenantSellerProfiles`, migracji było 26. Nie było backfill. W pełnym odczycie `ReferenceCurrencies` ma 85385 znaków/307 rekordów, `ReferenceVatRates` 2600/14, `SalesInvoices` 4872/1 — wszystkie JSON są kompletne i parsowalne.

Dodatkowo własny native restore zachował **47/47 tabel**, profile A/B, tożsamość, audyt, tokeny, fakturę i Manage bez Read; duże JSON obejmują całe 21971 znaków profili i 8352 faktur. Oryginalny plik AM02 wcześniejszego audytu miał dla SalesInvoices tylko niekompletne 2033 znaki przed i po restore. To ograniczenie kompletności starego dowodu, mimo zgodnych hashy; nie uznaję go za pełne porównanie siedmiu tabel. Nowy pełny dowód uzupełnia ten brak, bez przepisywania starego pliku. Guard Down 51171 przy profilu/grancie pozostaje zachowany w kodzie i obowiązkowych testach.

Dowody: [pełny upgrade](../artifacts/stage7a-reaudit-20261231/migration5/upgrade-result.json), [dane przed](../artifacts/stage7a-reaudit-20261231/migration5/before.json), [stan po starcie](../artifacts/stage7a-reaudit-20261231/migration5/check-after-full-state.json), [native restore](../artifacts/stage7a-reaudit-20261231/restore-final/restore-result.json), [pełne dane restore](../artifacts/stage7a-reaudit-20261231/restore-final/restore-full-state.json).

Przyszły runbook powinien wymagać osobnej zgody na wdrożenie, identyfikacji rzeczywistej bazy i znanej historii migracji, odcięcia starych writerów, sprawdzonej kopii/odtwarzania, zamrożenia zgodnych binariów/UI oraz kontroli danych i uprawnień po aktualizacji. Nie wolno zakładać, że lokalna baza użytkownika ma dziś 25 migracji — w tym reaudycie jej stanu nie odczytywano. Dla zweryfikowanej referencji 25 migracji sprawdzony rdzeń poleceń to:

```powershell
dotnet ef migrations script 20261218080429_AddSalesInvoiceProductSources 20261230115702_AddTenantSellerProfiles --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --context AppDbContext --no-build --output '<plik-do-przeglądu.sql>'
dotnet ef database update 20261230115702_AddTenantSellerProfiles --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --context AppDbContext --no-build --connection "$env:XKSEF_MIGRATION_CONNECTION"
```

To rekomendacja do przygotowania procedury, **nie polecenie wykonania na bazie użytkownika**. Po zgodzie operator musi sam jawnie związać zmienną z zatwierdzoną bazą, sprawdzić jej tożsamość i historię oraz przejrzeć SQL przed update. Po nim wymagane są 26 znanych migracji, zgodny model, zachowane wcześniejsze dane i kontrolowany smoke zgodnego API/UI. Nie stosować dawnego programu/Down jako rollbacku po użyciu nowych danych lub grantów; potrzebny jest wcześniej sprawdzony restore albo roll-forward. Pełny rollout źródłowego Seller nadal należy do 7C/7I, bez równoległych starych writerów.

## 9. Odziedziczone ustalenia i wpływ na starsze trasy

Własny IL01 potwierdził cztery nadmierne body: Products **256001 B**, create faktury **8000001 B**, resolve i compare po **4000001 B** — wszystkie nadal **500 zamiast 413**, bez przyrostu Products/Invoices/Operations/Profiles. Ten sam poprawny produkt 256000 B dał **500 chunked / 201 Content-Length**; po odmowie chunked nie było produktu. To **0/4 zgodnych odpowiedzi +1 B i jedna odmowa poprawnego wejścia**, nie dodatnia regresja funkcjonalna starszych limitów.

Potwierdza to analizę wspólnego mechanizmu natywnego framingu i starszej obsługi błędów. Naprawa profilu jest lokalna; nie zamyka S6B-AUD-R03 ani nie zmienia limitów starszych tras. Nie wykazano nowego pogorszenia tych tras przez poprawkę.

| Ustalenie | Stan pozostający w mocy |
|---|---|
| **S6E-AUD-R02** | **Low, otwarte.** Pełne 6D zachowuje konkurencyjne zapisy po 10000 linii i replay. Nie ponowiono całej kampanii E9 z korelacją XE/OS ani nie uzupełniono historycznych luk dwóch operacji/czterech dokumentów |
| **S6E-REAUD-R01** | **Low, otwarte.** Jeden pełny standard 434/434 nie wyjaśnia dawnych opóźnień i timeoutów. Nie zmieniano deadline lub retry |
| **S6B-AUD-R03** | **Low, otwarte.** Cztery własne +1 i dodatkowa odmowa poprawnego chunked potwierdzają dług; bez automatycznego rozszerzenia zakresu poprawki |
| **OPT1-AUD-R01** | **Low, otwarte.** Brak zmiany EF i objętych dawnych zapytań w remediation. Regex guardu nie staje się pełnym parserem ani ochroną przed dowolnym DBA SQL |
| **4C-REAUD-R01** | **Low, otwarte.** Finanse i rabaty bez zmian; nie powtarzano wszystkich dawnych różnic diagnostycznych; warunek powrotu z 4B-B zachowany |

**4B-B Deferred; WPF poza rozwojem i obowiązkową regresją.** Historyczne 402/409 i E9 26/38 oraz ograniczenia dowodowe nadal obowiązują. Nowych dwóch Low nie dopisano samodzielnie do formalnie zaakceptowanego zbioru ryzyk.

## 10. Sprzątanie, niezmienność i ograniczenia

Zweryfikowano cleanup **9/9 własnych hostów**, baz i keyringów; **5/5 własnych baz prób migracji** oraz **4/4 baz dwóch prób restore**. Dotyczy to również nieudanych prób. Własne pliki kopii native backup usunięto; logi, źródła narzędzi, archiwa źródeł, TRX/JSON, trace i zrzuty pozostają jako dowody. Fixture .NET zakończyły disposal. Końcowy katalog zawiera dokładnie **11 historycznych baz testowych**, z tymi samymi nazwami, datami utworzenia i stanem jak w zachowanym wykazie — bez dodatkowych lub brakujących baz. Nie badano ponownie ich zawartości.

Kontrole końcowe obejmują wszystkie **1338/1338 plików kandydata**, HEAD, indeks i pusty staging, 7427 wcześniejszych dowodów i 1648 pozycji dossier remediation. Jedyny nowy dokument repozytorium to niniejszy raport; własne testy są w ignorowanym dossier. Nie redagowano centralnych rejestrów, formalnego baseline, zaakceptowanych kontraktów lub historycznych raportów. Nie wykonano stagingu, commita ani push. [Cleanup](../artifacts/stage7a-reaudit-20261231/owned-cleanup.json), [końcowa kontrola kandydata](../artifacts/stage7a-reaudit-20261231/candidate-final-verification.json), manifest i pieczęć w dossier wiążą wyniki z tym kandydatem.

Ograniczenia: Windows/Chromium, target .NET 10, runtime 10.0.16, SDK 11.0.101, Node 22.15.0, LocalDB; brak produkcyjnego proxy, HTTP/3, wielu węzłów i pełnego badania obciążenia. Nie mierzono całości pamięci procesu, nie deklaruje się SLA. Nie wykonywano nowego audytu kryptografii, CredentialService, prawa, live integracji lub wszystkich zależności. Nie ma autosave/receipt profilu po utracie całej przeglądarki ani potwierdzenia pełnego U06 przed 7C/7I.

Surowe dowody pozostają lokalne, ignorowane przez Git; **zewnętrznej kopii nie wykonano**, a czysty klon ich nie zawiera. Hashy nie traktuje się jako potwierdzenia niezależnej archiwizacji. Przy odtwarzaniu należy użyć nowych nazw katalogów i własnych baz; nie uruchamiać runnerów pod zakończonymi nazwami dowodów.

## 11. Rekomendacja właścicielowi

**Potwierdzam poprawki wszystkich pięciu S7A-AUD-R01–R05 i rekomenduję ich formalne zamknięcie przez właściciela.** W szczególności nie odtworzono odrzucania poprawnego profilu 22176 B lub poprawnych granic chunked; 32000 B pozostaje rzeczywistym limitem, z kontrolą SQL po odmowie. Wynik .NET 4891/4894 ma odtworzoną przyczynę w układzie runnera, a nowa pełna regresja wynosi **6706/6706**.

**Na dziś rekomenduję wstrzymanie formalnego odbioru 7A do rozliczenia S7A-REAUD-R01 i S7A-REAUD-R02.** Właściciel może osobno zlecić ich usunięcie i niezależną weryfikację albo jawnie przyjąć oba ryzyka Low. Nie przyjmuję takiej decyzji za niego. Dodatni pełny zestaw nie unieważnia czterech rzeczywistych niezgodnych odpowiedzi nowego kontrprzykładu ani braku runbooka.

**Formalny baseline 6507/6507 bez zmian. Pięć odziedziczonych Low pozostaje otwartych. 7A i etap 7 niezaakceptowane; 7B–7J nierozpoczęte. Raport przekazany; dalsze działania wyłącznie po decyzji właściciela.**
