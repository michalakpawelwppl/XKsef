# Remediation 7A — 2026-12-31

**Usunięto wykonawczo wszystkie pięć nowych ustaleń S7A-AUD-R01–R05 (historycznie 1 Medium i 4 Low). Wymagają osobnego niezależnego reaudytu; nie zostały formalnie zamknięte.** Właściciel wstrzymał odbiór 7A i niniejsze wykonanie tego statusu nie zmienia.

**Formalny baseline pozostaje 6507/6507.** Punktem odniesienia jest audytowany kandydat 6656/6656. Nie przeprowadzano niezależnego reaudytu własnych poprawek, formalnego odbioru, stagingu, commita ani push. Nie rozpoczynano 7B–7J.

## 1. Zlecenie, wymagania i kandydat wejściowy

Podstawą jest decyzja właściciela o naprawie wszystkich pięciu nowych ustaleń z [niezmienionego raportu audytu](Stage7AIndependentAudit20261231.md). Przeczytano pełny raport i jego dowody, [zaakceptowane kontrakty](Stage7ContractDecisions20261229.md), [plan](Stage7SalesInvoiceFormImplementationPlan.md), [analizę](Stage7SalesInvoiceFormAnalysisUpdated.md), [formalny odbiór 7.0](Stage7PlanAcceptance20261229.md), [przygotowanie 7A](Stage7AImplementationPreparation.md) i [raport implementacji](Stage7AImplementation20261231.md). Wcześniejsze audyty i pięć odziedziczonych Low zachowują swoje ograniczenia.

Poprawki realizują istniejące A-R06/A-R08/A-R09, §6.3, §9.1 i rozróżnienie historii od źródła. Nie stwierdzono potrzeby zmiany żadnej z 18 zaakceptowanych decyzji biznesowych, modelu danych, kontraktów DTO, uprawnień lub limitu logicznego 32000 B. Nie redagowano ośmiu zaakceptowanych dokumentów.

Stan wejściowy utrwalono **2026-12-31 13:42:43 UTC**, przed zmianami produkcyjnymi:

| Element | Potwierdzony stan |
|---|---|
| HEAD / gałąź | `f237f7030f897c4f74f7b14de630ea918037d3da`, master |
| Lokalne referencje | master/origin/master, ahead/behind 0/0; bez nowej kontroli zdalnego serwera |
| Staging | Pusty |
| SHA-256 indeksu Git | `7C9FF9980A3C5C264D42886762E4BA04DBF7FE113EF4823BD71498A899CB9FD9` |
| Audytowany katalog roboczy | 1330/1330 plików zgodnych z manifestem audytu; 61 zmian pierwotnej implementacji zachowanych |
| Wejście remediation | 1331 plików: audytowany kandydat i dodany raport audytu |
| Raport audytu SHA-256 | `A28BA0BD53FD48468BB4E3B2DBFCDFB834BA366A8FE4FCEBDA110CD5CBEAE697` |
| Ochrona historii | 7427/7427 plików dowodowych implementacji i audytu zgodnych na wejściu |

Kandydat wejściowy nie był czystym checkoutem. Podczas remediation jest celowo zmieniany w opisanym poniżej zakresie; nie deklaruje się jego niezmienności po poprawkach. Niezmienność potwierdzono **przed** rozpoczęciem oraz oddzielnie dla historii, referencji i źródeł użytych w końcowych testach. [entry.json](../artifacts/stage7a-remediation-20261231/entry.json) i [preflight-integrity.json](../artifacts/stage7a-remediation-20261231/preflight-integrity.json) zachowują stan i sumy.

## 2. Rozliczenie ustaleń i przyczyn

| Ustalenie | Przyczyna źródłowa | Zmiana | Dowód red → green |
|---|---|---|---|
| **S7A-AUD-R01, Medium** | Natywny limit Kestrel 32000 obejmował także framing HTTP/1 chunked, a osobny filtr miał liczyć logiczne body. Ten sam JSON miał różne wyniki zależnie od segmentacji | Rozdzielono ścisły limit payloadu od skończonego budżetu transportu, wyłącznie na PUT profilu; ograniczono buforowanie do pierwszego nadmiarowego bajtu i ustawiono licznik przed globalnym CSRF | Maksymalny kanoniczny JSON 22176 B: red Content-Length 200 / chunked 413; green 200/200, pełne Data odpowiedzi równe wejściu i kontrola SQL. Granice, framing oraz dodatkowy red/green kolejności w §3 |
| **S7A-AUD-R02, Low** | Istniejący timeout authorization applocka zgłaszał `SalesInvoiceOperationConflictException("ConcurrencyConflict")`, którego handler nowej trasy nie rozpoznawał | Znany kontrolowany konflikt na trasie profilu mapuje się na 409 `SellerProfileLockUnavailable`; inne kody i wyjątki pozostają unknown | Przy rzeczywistym Exclusive authorization lock: red 500; green 409, poprawny kod, pełny rekord profilu bez zmian, lokalna edycja zachowana |
| **S7A-AUD-R03, Low** | UI traktował każdy HTTP 409 jako zmianę wersji | Rozróżnienie AlreadyExists, VersionConflict i LockUnavailable po kodzie; ostrożny tekst dla nieznanego 409 | Rzeczywisty lock profilu: red tekst o innej wersji; green komunikat o chwilowej niedostępności, pełny SQL bez zmian i udane jawne ponowienie po zwolnieniu blokady |
| **S7A-AUD-R04, Low** | `sourceMissing` przekazywano tylko dla `!id`, wykluczając zapisane dokumenty | Informacja Missing zależy od stanu źródła także przy istniejącym dokumencie | Red brak informacji; green informacja w rzeczywistym historycznym Draft, cały Party SQL, wersja i DTO Seller bez zmian; dodatkowo standardowe Draft/Approved bez zapisu |
| **S7A-AUD-R05, Low** | Walidacja zwracała luźne teksty bez ścieżek, identyfikatorów błędów i obsługi fokusu | Strukturalne ścieżki, `aria-invalid`, `aria-describedby`, lista błędów z linkami do aktualnych kontrolek i fokus po odrzuconym zapisie | Red brak atrybutu; green błąd e-maila powiązany z polem i aktywacja klawiaturą, lokalna nazwa zachowana/SQL pusty; dodatkowe mapowania i fokus po API 400 |

Wszystkie pięć prób red wykonano na rzeczywistym pierwotnym React/API/SQL, przed podmianą implementacji produkcyjnej. Użyto nowych, trwałych testów, które następnie przeszły na poprawce. **Wynik red to 0/5 zgodnych, 5/5 oczekiwanych błędów asercji**, a nie dodatni wynik funkcjonalny. JSON, screenshoty i trace zachowano w `red-real.*` i `red-real-results/`. Dodanie trybu bariery do istniejącego harnessu nie zmieniało aplikacji badanej w red.

Nie zmieniano modelu domenowego, presence, walidacji backendu, polityki Manage/Read, delegowania ani kolejności blokad. Naprawa R02 zmienia odpowiedź kontrolowanego błędu już po pewnym wyjściu z odmówionej transakcji; nie dodaje retry i nie oznacza utraty odpowiedzi po COMMIT jako pewnego rollbacku. Testy osobno utrzymują 500/UnexpectedError dla nieznanego kodu i syntetycznej utraty odpowiedzi po COMMIT oraz brak przejęcia starszych tras przez handler.

## 3. Limit body, ochrona zasobów i rzeczywisty HTTP

**Limit całego logicznego envelope pozostaje dokładnie 32000 B UTF-8.** Nie wyłączono limitowania żądań i nie zwiększono dopuszczalnej ilości danych profilu. Limit transportu na PUT ma inną jednostkę znaczeniową: uwzględnia kodowanie ramek, którego poprzednie porównanie nie rozróżniało.

W użytej implementacji HTTP/1 Kestrel prefiks chunku ma najwyżej osiem cyfr hex oraz CRLF. Dla jednobajtowego chunku z takim prefiksem framing i bajt danych zajmują łącznie 13 B; końcowy pusty chunk z takim prefiksem zajmuje 12 B. Skończony budżet to **`13 × (32000 + 1) + 12 = 416025 B`**. Uwzględnia także pierwszy nadmiarowy bajt potrzebny do pewnego 413. Nie jest to dowolne zwiększenie kontraktowego limitu; wynika z maksymalnego zwykłego framingu przy najdrobniejszej fragmentacji. Wyjątkowo rozbudowane rozszerzenia chunków pozostają ograniczone tym samym budżetem. Przyjęcie dowolnie dużego narzutu protokołu nie jest obiecywane.

Podstawę techniczną sprawdzono w źródłach [HTTP/1 chunked Kestrel 10.0.0](https://raw.githubusercontent.com/dotnet/aspnetcore/v10.0.0/src/Servers/Kestrel/Core/src/Internal/Http/Http1ChunkedEncodingMessageBody.cs) i [licznika MessageBody](https://raw.githubusercontent.com/dotnet/aspnetcore/v10.0.0/src/Servers/Kestrel/Core/src/Internal/Http/MessageBody.cs). Natywny licznik obejmuje prefiksy, rozszerzenia i sufiksy; nagłówki/trailery mają też istniejące zabezpieczenia serwera. PUT otrzymuje lokalny limit transportowy; klasowy limit GET i inne kontrolery pozostają bez zmian.

Sprawdzono także metadane rzeczywiście zainstalowanego **Kestrel 10.0.16**: `MaxChunkPrefixBytes=10` (osiem cyfr i CRLF), zgodnie z podstawą wyliczenia. [installed-kestrel-framing.json](../artifacts/stage7a-remediation-20261231/installed-kestrel-framing.json) podaje runtime, wersję, ścieżkę biblioteki i odczytaną stałą; osobny program jedynie odczytuje metadane, bez sieci lub SQL. Testy rzeczywistych ramek dotyczą tej instalacji. Zmiana parsera/wersji Kestrel wymaga ponowienia tych prób i sprawdzenia podstawy budżetu, nie automatycznego podnoszenia limitu danych.

Filtr odmawia Content-Length >32000 przed czytaniem. Dla nieznanej długości czyta najwyżej **32001 bajtów logicznych**, przez stały bufor 4096 B, z `EnableBuffering` threshold/limit 32001. Nie kopiuje całego nadmiernego body ani nie buforuje 416025 B treści. Poprawne wejście jest przewijane do model bindingu; +1 daje `413 application/problem+json`, kod `PayloadTooLarge`, bez utworzenia profilu. Dodatkowe testy wirtualnego strumienia 1 GB potwierdzają odczyt 0 B przy znanym nadmiarowym Content-Length i 32001 B bez niego, żaden pojedynczy read >4096 B i długość bufora ≤32001 B. To dowód ograniczenia tej ścieżki, nie pomiar całej pamięci procesu Kestrel.

Podczas końcowej kontroli w ramach R01 dodano osobną próbę kolejności: chunked form-urlencoded 32001 B bez tokena CSRF. Wstępny wariant poprawki zwracał **400**, ponieważ globalny CSRF mógł odczytać form data przed licznikiem logicznym. Ten red zachowano w `bounded-csrf-red-real.*`. Końcowy lokalny filtr implementuje `IOrderedFilter` z pierwszeństwem w fazie resource: limit body działa **przed** globalnym CSRF, a **po wszystkich filtrach autoryzacji**, w tym ustawiającym natywny budżet. Green daje **413 PayloadTooLarge** bez profilu. Nie pominięto CSRF: zwykłe żądanie z brakującym/złym tokenem nadal jest odrzucane, a prawidłowy zapis nadal wymaga dotychczasowej autoryzacji. Nie zmieniano globalnego filtra ani starszych tras.

| Próba rzeczywistego Kestrel | Wynik końcowy |
|---|---|
| Kanoniczny maksymalny profil, wszystkie dopuszczalne pola, escaped Unicode, 22176 B | 200 z Content-Length i chunked po 8 B; Data odpowiedzi równe całemu wejściu; profil zapisany |
| 31999 / 32000 / 32001 B, Content-Length | 200 / 200 / 413 |
| Te same granice, jawne chunked po 1 / 8 / 4096 B | W każdej segmentacji 200 / 200 / 413 |
| Jednobajtowe chunki z ośmiocyfrowym prefiksem, body 32000 / 32001 B | 200 / 413; wire 416012 / 416025 B; odpowiednio 1 / 0 profili |
| Rozszerzenie chunku przekraczające skończony budżet transportu | 413 przed DML profilu |
| Chunked form-urlencoded 32001 B, brak CSRF | 413 przed odczytem form data przez CSRF, bez profilu |

Zestaw zawiera 20 nowych rzeczywistych przypadków: pięć ustaleń, 12 kombinacji granic, dwie próby framingu i kontrolę kolejności względem CSRF. Nie zastępuje się rzeczywistego chunked testem TestServer bez Content-Length. Native helper wysyła jawne nagłówki HTTP/1, a próba skrajnych prefiksów rzeczywiste ramki po testowym TLS. Wartości wire w tabeli oznaczają zakodowane body HTTP/1, bez nagłówków i narzutu TLS. Brak osłabienia uwierzytelnienia, CSRF, tenanta lub uprawnień; testowe pominięcie weryfikacji lokalnego certyfikatu występuje wyłącznie w harnessie.

## 4. React, zachowanie danych i dostępność

R03 zmienia treść diagnozy według kodu błędu, zachowując istniejące osobne base/sent/local/server i token. Żaden komunikat nie inicjuje PUT, automatycznej zmiany wersji lub merge. Rzeczywisty timeout profilu kończy się kontrolowanym konfliktem, a zapis po zwolnieniu bariery następuje dopiero po kolejnym kliknięciu użytkownika.

R05 zachowuje dotychczasowe zasady walidacji surowych wartości i pomijanych historycznych kontaktów. `profileIssues` nadal udostępnia dotychczasowy interfejs tablicy tekstów; nowe `profileValidationIssues` udostępnia precyzyjne ścieżki nazwy, EORI, obu adresów, całej listy kontaktów i indeksowanych pól kontaktu. Nie dodano trimowania, lowercase ani obcinania wartości.

Lista błędów grupuje opisy według pola i udostępnia link kierujący fokus do aktualnej kontrolki. Przy błędzie potwierdzonego API 400 lista otrzymuje fokus; wpisywanie nie przenosi go automatycznie. Korekta usuwa nieaktualne błędy serwera. Testy obejmują osiem niepoprawnych kontrolek jednocześnie, dokładne mapowanie ścieżek, działanie klawiatury, zachowanie pozostałych danych i brak dodatkowego PUT. Odpowiedź 503 z treścią przypominającą `issues` nadal jest unknown i blokuje retry; nie staje się fałszywą odmową walidacji.

R04 jest zmianą informacji w istniejącym `SellerSummary`. Nie wykonuje refresh/rebind, nie zmienia Party, wersji lub gotowości historycznej faktury i nie rozpoczyna protokołu chronionej edycji Seller z 7C. Pełne wcześniejsze przypadki generacji sesji/tenanta, A→B→A, cofnięcia praw i niepewnego PUT pozostają w regresji.

## 5. Pełna obowiązkowa regresja

| Zestaw | Formalny baseline | Audytowany kandydat | Końcowe wykonanie remediation | Przyrost do kandydata |
|---|---:|---:|---:|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4794 | 4879 | **4894/4894** | +15 |
| GUS offline | 13 | 13 | **13/13** | +0 |
| React | 1223 | 1262 | **1269/1269** | +7 |
| Standardowy Playwright | 409 | 426 | **434/434** | +8 |
| Rzeczywiste React–API–SQL | 68 | 76 | **96/96** | +20 |
| **Razem** | **6507/6507** | **6656/6656** | **6706/6706** | **+50** |

**6706/6706, +50 do audytowanego kandydata i +199 do formalnego baseline, który pozostaje 6507/6507.** W zestawach końcowych: 0 failed, 0 skipped i 0 flaky. Standardowy Playwright to **jeden pełny przebieg**, workers=1, retries=0, 21.09 min. Końcowy .NET wykonano w jednym pełnym przebiegu, z obowiązującymi `GusQuota.Sql.runsettings`; nie wyłączano SQL quota. Wcześniejszy pełny przebieg 4891/4894 i przyczynę jego trzech błędów rozlicza §6. GUS to wyłącznie 13 testów bezpieczeństwa offline.

Rzeczywiste konfiguracje: VAT **4/4**, produkty **13/13**, źródła **5/5**, 6C **17/17**, 6D **29/29**, 7A **28/28**. Każda ma własny host/bazę/keyring, guard oraz osobny JSON/log/exit. Pełne 7A to osiem zachowanych przypadków oraz 20 nowych. Pięć wcześniejszych konfiguracji powtórzono po ostatniej zmianie kolejności filtra, na końcowych bibliotekach API; oba komplety wyników zachowano. Standardowy Playwright i React dotyczą niezmienionego kodu UI; 30/30 plików jego builda pozostało identycznych po końcowej zmianie backendu. 6C obejmuje kartotekę 100000 produktów; 6D dokumenty do 10000 linii, równoległe zapisy i replay. Te dane są syntetyczne.

Porównano **multizbiory nazw przypadków**, a nie tylko sumy: zachowano wszystkie **6656** przypadków audytowanego kandydata oraz wszystkie **6507** formalnego baseline; brak usuniętych lub przemianowanych dawnych rejestracji. Wszystkie wykonania przeglądarkowe końcowej regresji mają po jednym wyniku na przypadek i retry=0. Kontrola licencji, TypeScript oraz produkcyjne buildy API/React przeszły. [regression-summary.json](../artifacts/stage7a-remediation-20261231/regression-summary.json) zawiera statystyki, tożsamość każdego przypadku, przyrosty i puste listy braków.

## 6. Dodatkowe wykonania i historia prób

Nie sumuje się powtórzonych wykonań z liczbą unikalnych przypadków końcowej regresji. Wstępny komplet przed ostatecznym uporządkowaniem filtra dawał **6702/6705**, z trzema błędami .NET opisanymi niżej. Wszystkie poniższe dodatkowe wyniki pozostają poza przyrostem +50, z wyjątkiem wskazanego pełnego zestawu 28 już rozliczonego w §5.

| Wykonanie | Wynik | Rozliczenie |
|---|---|---|
| `red-real` | **0/5 zgodnych, 5 failed** | Pięć nowych regresji ujawnia pięć pierwotnych błędów; oczekiwane red, żadnego automatycznego retry |
| `target-dotnet` | **15/15** | Celowane mapowanie błędów i ograniczenie zasobów, w tym wirtualny 1 GB |
| `target-react` | **46/46** | Zachowane 39 przypadków modułu i siedem nowych |
| `target-standard` | **8/8** | Nowe konflikty, issues/fokus, unknown i historyczne Draft/Approved |
| `green-target-real` | **17/17** | R01–R05 i 12 granic; filtr grep objął cały nowy plik obecny w chwili discovery, a nie tylko planowane pięć nazw |
| `green-complete-real` | **27/27** | Wstępny pełny zestaw, przed dodatkową kontrolą kolejności CSRF; zachowany osobno |
| `bounded-csrf-red-real` | **0/1, 1 failed** | Dodatkowy red R01: 32001 B chunked form data docierało najpierw do globalnego CSRF i dawało 400 |
| `green-final-real` | **28/28** | Końcowy pełny zestaw 7A po pierwszeństwie lokalnego filtra; **już w 96/96**, bez ponownego doliczania |
| Pierwsze pięć konfiguracji rzeczywistych | **68/68** | Wyniki sprzed końcowego uporządkowania filtra; po zmianie wykonano od nowa całe 68/68 z §5 |
| Pierwszy pełny .NET / GUS | **4891/4894, 3 failed / 13/13** | Nieprawidłowy płaski OutDir wybrał złą ścieżkę programu OS probe; cały przebieg i błędy zachowane |
| `target-final` | **18/18** | Trzy dotąd nieudane przypadki OS replay/kill i 15 nowych regresji w prawidłowym układzie bin/Debug/framework |
| `extra-measurement-fixture` i `final-extra-measurement-fixture` | **1/1 oraz 1/1** | Powtórzenia istniejącego przypadku maksymalnego profilu do dwóch oddzielnych pomiarów, przed i po końcowym uporządkowaniu filtra |
| Odczytowy SQL probe | **9/9 oraz 9/9 obserwacji** | Obie serie: stałe 10 komend EF i 25 rund SqlClient przy 1/100/10000 zapisanych linii, dane/token bez zmian; bez SLA |
| Dodatkowy rzeczywisty HTTP/2 | **3/3 oraz 3/3** | Wynegocjowane ALPN h2, body 31999/32000/32001 → 200/200/413, pełny rekord profilu porównany przy odmowie; druga seria na końcowym API |
| Starsze endpointy, §7, dwie serie | **W każdej: cztery +1 nadal 500; produkt chunked 500 / CL 201** | Charakterystyka otwartego długu, **nie dodatnia regresja funkcjonalna** i nie poprawka tych tras |

Niepowodzenie narzędziowe `target-typescript` (exit 2) zachowano: nieużywana stała `fields` w nowym teście UI oraz nieobsługiwane typowo `family` w `tls.ConnectionOptions` nowego helpera. Usunięto martwą stałą; dla lokalnego TLS użyto jawnego hosta 127.0.0.1 z servername localhost. Nie zmieniano asercji lub aplikacji w celu obejścia błędu. Następne `target-typescript-fixed`, pełne TypeScript i końcowy build React przeszły. Pierwsze błędne logi pozostały.

Pierwszy pełny .NET trwał około 27 min i wykonał wszystkie 4894 przypadki: 4891 passed, trzy failed, bez pominięć. Przyczyna po stronie mojego uruchomienia: wybrany płaski `test-bin` nie zachowywał układu, którego dawne testy używają do ustalenia konfiguracji `Debug` i ścieżki `OperationReplayProbe.dll`. `SalesInvoiceOperationCompletedCreateCanBeReplayedFromAnotherOperatingSystemProcess` odmawiał na sprawdzeniu istnienia pliku; dwa warianty `SalesInvoiceOperationHardProcessKillRollsBackUncommittedWorkOrReplaysCommittedWork` otrzymywały tekst błędu uruchomienia dotnet zamiast READY. Nie zmieniono żadnego z tych testów, asercji ani timeoutów. Nowy własny OutDir ma prawidłowy układ `candidate/bin/Debug/net10.0-windows`. Po celowanym 18/18 uruchomiono od początku pełny .NET na ostatecznym kodzie API, zamiast dopisywać trzy sukcesy do pierwszego zestawu. Obie biblioteki i oba pełne TRX/log/exit są zachowane. GUS 13/13 wykonano w obu seriach; do §5 wybrano tylko końcową.

Jedna początkowa próba skryptu manifestu zakończyła się ENOENT, ponieważ wskazywała `xKsef.Application.dll` zamiast istniejącej nazwy `xKesf.Application.dll`. Nie utworzyła manifestu i nie dotyczyła wykonania testów. Korekta wyłącznie skryptu oraz [osobny zapis próby](../artifacts/stage7a-remediation-20261231/source-freeze-initial-attempt.json) są zachowane; późniejszy manifest został zweryfikowany.

Buildy bootstrapu, API, testów i frontendu mają oddzielne logi/exit. Po poprawce ostatniego guardu UI chroniącego unknown wykonano końcowy build frontendu przed pełną regresją; nie przebudowywano go podczas przeglądarkowych zestawów. **Nie było przerwanego wykonania testów remediation ani nieoczekiwanego failed w końcowych zestawach.** Zamierzone red, błąd TypeScript, wykonania celowane i każde powtórzenie są rozliczone powyżej. Historia wszystkich wcześniejszych nieudanych/przerwanych prób implementacji i audytu pozostaje nienaruszona w ich dossier; nie została zastąpiona nowym wynikiem.

## 7. Pozostałe trasy i odziedziczone ustalenia

Przejrzano wszystkie wystąpienia lokalnego limitowania w kontrolerach i ich mapowanie błędów. Products zachowuje natywne 256000 B, SalesInvoices bazowo 4000000 B oraz 8000000 B dla create/PUT/save-and-approve, a VAT natywne 16000 B. Te natywne limity także korzystają z licznika Kestrel obejmującego framing HTTP/1. Dotychczasowy ogólny błąd model bindingu/natywnego odczytu może nadal trafić do starszej ścieżki 500. Naprawa handlera i limitów jest ograniczona do `/api/tenant/seller-profile`; testy odmowy obsługi innych tras to potwierdzają. W tym wykonaniu nie badano osobno maksymalnego payloadu chunked VAT; jego 4/4 funkcjonalnej regresji nie jest dowodem poprawnej granicy ingressu.

Dodatkowa charakterystyka na nowym własnym hoście potwierdziła:

| Starsza trasa | Body UTF-8 | Wynik | Skutek |
|---|---:|---|---|
| POST `/api/products` | 256001 B | **500 zamiast 413** | Bez utworzenia produktu |
| POST `/api/sales-invoices` | 8000001 B | **500 zamiast 413** | Bez faktury i operacji |
| POST `/api/sales-invoices/product-selections/resolve` | 4000001 B | **500 zamiast 413** | Bez faktury/operacji |
| POST `/api/sales-invoices/product-sources/compare` | 4000001 B | **500 zamiast 413** | Bez faktury/operacji |
| POST `/api/products`, poprawny produkt z paddingiem, identyczne body 256000 B | Chunked w dwóch fragmentach / Content-Length | **500 / 201** | Po chunked brak produktu, po Content-Length jeden produkt |

To **cztery niezgodności normatywnego 413 oraz jedna odmowa poprawnego wejścia** w odziedziczonej ścieżce, a nie sześć dodatnich testów funkcjonalnych. Skrypt charakterystyki potwierdza oczekiwane zastane zachowanie; jego exit 0 nie oznacza naprawienia tych endpointów. Pełne liczniki Products/Invoices/Operations/Profiles przed i po czterech +1 są identyczne. Ostatnie dwa żądania mają ten sam productId i dokładnie te same dane; odmowa chunked następuje przed udanym create z Content-Length. [final-extra-legacy.json](../artifacts/stage7a-remediation-20261231/final-extra-legacy.json) zachowuje końcowe statusy, body odpowiedzi i kontrolę SQL. Wstępne identyczne wyniki pozostają w `extra-legacy.json`. Nie są to kolejne nowe ustalenia niezależnego audytu.

Nie poprawiano starszych kontrolerów, handlerów, ich limitów ani kontraktów. Zaobserwowany wspólny mechanizm jest materiałem do osobnej decyzji właściciela, a nie samodzielnym rozszerzeniem remediation 7A lub zamknięciem S6B-AUD-R03.

| Odziedziczone ustalenie | Wpływ i pozostawiony status |
|---|---|
| **S6E-AUD-R02** | **Low, nadal otwarte.** Poprawki nie zmieniają transakcji, hierarchii zasobów ani zapytań. Rzeczywista obowiązkowa regresja 6D ponownie sprawdza dwa równoczesne zapisy po 10000 linii, persystencję i replay. Nie wykonuje się ponownie całej kampanii E9 z korelacją XE/OS i nie wypełnia historycznych luk czterech dokumentów/dwóch operacji |
| **S6E-REAUD-R01** | **Low, nadal otwarte.** Pełny standard jest pojedynczym przebiegiem, bez zmiany deadline lub retry. Nawet dodatni wynik nie zamyka historycznych opóźnień ani ich nieustalonej przyczyny |
| **S6B-AUD-R03** | **Low, nadal otwarte.** Starsze limity i 500/413 pozostają poza implementacją; nowe próby są jawnie oddzielone od dodatniej regresji poprawki |
| **OPT1-AUD-R01** | **Low, nadal otwarte.** Bez zmiany EF, objętych zapytań, regexu i mechanizmów guardów; warunek powrotu przy zmianie EF/objętego SQL zachowany. Regresja nie czyni regexu pełnym parserem ani ochroną przed dowolnym DBA SQL |
| **4C-REAUD-R01** | **Low, nadal otwarte.** Algorytmy finansowe, rabaty i ich diagnostyka poza zmianą; bez ponowienia wszystkich 16 historycznych różnic diagnostycznych; warunek wznowienia z 4B-B zachowany |

Nie wykazano pogorszenia tych przekrojów przez poprawki 7A. **4B-B pozostaje Deferred, WPF poza rozwojem i obowiązkową regresją.** Historyczne niepowodzenia oraz zaakceptowane wcześniej ograniczenia nie zostały usunięte z dowodów.

## 8. Zakres zmian i pliki

Poniższy wykaz dotyczy **przyrostu remediation względem utrwalonego wejścia**, nie całego Git diff względem HEAD zawierającego także pierwotne 61 zmian 7A.

| Pliki | Zmiana |
|---|---|
| `xKsef.Api/Controllers/SellerProfileController.cs` | Rozdzielenie limitu payloadu/transportu, skończony read i bufor |
| `xKsef.Api/ExceptionHandlers/SellerProfileExceptionHandler.cs` | Ograniczone mapowanie znanego konfliktu autoryzacji |
| `xKsef.Web/src/features/sellerProfile/SellerProfileClient.ts` | Rozróżnienie kodów konfliktu i strukturalne issues, zgodny wrapper tekstowy |
| `xKsef.Web/src/features/sellerProfile/SellerProfilePage.tsx` | Komunikaty, powiązania błędów, fokus i zachowanie unknown |
| `xKsef.Web/src/features/salesInvoices/SalesInvoiceForm.tsx` | Usunięcie ograniczenia Missing wyłącznie do nowego dokumentu |
| `xKsef.Web/tests/stage6c/host/bootstrap/Program.cs` | Addytywny tryb bariery dla własnych testów profilu; dawne wykonanie bootstrapu zachowane |
| **Nowy** `xKsef.Web/tests/stage6c/host/bootstrap/SellerProfileLockHolder.cs` | Własna syntetyczna baza, natywna blokada, sygnały, deadline i rollback |
| **Nowy** `xKsef.Tests/Integration/SellerProfileRemediationTests.cs` | 15 przypadków mapowania, separacji tras i ograniczonego buforowania |
| **Nowy** `xKsef.Web/src/features/sellerProfile/SellerProfileRemediation.test.ts` | Siedem przypadków komunikatów i walidacji |
| **Nowy** `xKsef.Web/tests/e2e/seller-profile-remediation.spec.ts` | Osiem przypadków UI |
| **Nowe** `xKsef.Web/tests/stage7a/seller-profile-remediation.spec.ts`, `sellerProfileHttp.ts` | 20 rzeczywistych przypadków i pomocnik HTTP/SQL |
| `xKsef.Web/tests/stage7a/README.md` | Aktualne 28 przypadków, odtwarzanie i bariery |
| `docs/Stage7ARemediation20261231.md`, `AGENTS.md` | Niniejszy raport oraz bieżący status przekazania bez formalnego odbioru |

Łącznie: **osiem zmodyfikowanych plików wejściowych i siedem nowych, 15 plików**. Z tego pięć zmienionych plików produkcyjnych; pozostałe to testy, harness i dokumentacja. Żaden dawny plik testowy z asercjami nie został zmieniony ani usunięty. Jedyną zmianą istniejącego harnessu jest dodatkowa gałąź bootstrapu; nowe regresje mają własne pliki. Szczegóły i sumy przed/po: [final-change-manifest.json](../artifacts/stage7a-remediation-20261231/final-change-manifest.json).

W domenie, Application, Contracts i Infrastructure nie ma przyrostu remediation. M7-A i wcześniejsze migracje, zależności, polityki tenanta/Manage/Read, finanse, provider danych oraz protokół starszych operacji nie zostały zmienione. R04 ma ograniczony wpływ na istniejący formularz sprzedaży: pokazuje informację bez modyfikacji danych. Pokrycie tego wpływu obejmuje nowe Draft/Approved i dotychczasowe moduły pełnej regresji.

## 9. Dossier, sprzątanie i ograniczenia

Końcowe źródła C# i użyte biblioteki zamrożono przed końcową pełną regresją .NET w `dotnet-source-binary-freeze-final.json`. Testy uruchomiono ze **świeżo skompilowanego własnego `candidate/bin/Debug/net10.0-windows/xKsef.Tests.dll`**, nie ze starej biblioteki kandydata. Oddzielny OutDir chroni historyczne artefakty przed nadpisaniem, również przy istniejących hardlinkach, a układ Debug zachowuje wymaganie dawnych testów OS probe. Wcześniejszy błędny układ i jego 4891/4894 są rozliczone w §6. Zgodność 5/5 bibliotek API używanych w testach z uruchamianym API jest sprawdzona hashami. Osobny `verification-source-freeze-final.json` obejmuje 1265 plików innych niż Markdown, 30 plików zbudowanego frontendu i pięć bibliotek uruchamianego API. Późniejsze zmiany dotyczą wyłącznie dokumentacji i własnych skryptów dowodowych. Pierwszych wersji manifestów nie nadpisano; opisują wcześniejszy wariant poprawki.

Końcowo potwierdzono ponownie **7427/7427 historycznych plików dowodowych**, raport audytu, 76 referencji (osiem zaakceptowanych dokumentów, 50 plików wcześniejszych migracji i 18 projektów/zależności), HEAD i SHA-256 indeksu. Staging pozostaje pusty. Źródła i binaria wykorzystane przez końcowe testy są zgodne z zamrożonymi sumami. Poprawiony kandydat obejmuje **1338 plików źródłowych/dokumentacyjnych**; dokładny przyrost to 15 plików z §8, bez usunięć.

Potwierdzono sprzątnięcie **17/17 własnych hostów, ich baz i keyringów**, również po red. Przeprowadzono końcowy odczyt samego katalogu LocalDB: dokładnie **11 historycznych baz testowych**, z tymi samymi nazwami, datami utworzenia i stanem jak po audycie. Nie usuwano ich. Fixture .NET zakończyły disposal; brak dodatkowej pozostawionej bazy. Dowody własności i `cleanup.json` pozostały w 17 katalogach `artifacts/stage6c-implementation/stage7a-remediation-20261231-*`; własnego katalogu dowodów nie usuwano. [Końcowy katalog](../artifacts/stage7a-remediation-20261231/final-test-databases.json) i zbiorcza kontrola są w dossier.

Dossier [artifacts/stage7a-remediation-20261231](../artifacts/stage7a-remediation-20261231/) zawiera:

- [wejściowy stan](../artifacts/stage7a-remediation-20261231/entry.json), chroniony wykaz historii i sumy źródeł/bibliotek;
- [pełne wyniki i porównanie nazw przypadków](../artifacts/stage7a-remediation-20261231/regression-summary.json), TRX/JSON/log/exit dla każdego wykonania, failed screenshot/trace z red oraz wyodrębnione załączniki w `extracted/`;
- [końcową kontrolę kandydata](../artifacts/stage7a-remediation-20261231/final-candidate-verification.json), [zmiany względem wejścia](../artifacts/stage7a-remediation-20261231/final-change-manifest.json) i [archiwum poprawionych źródeł](../artifacts/stage7a-remediation-20261231/remediated-candidate-source.zip), obejmujące również pliki nadal nieśledzone przez Git;
- [manifest własnych dowodów](../artifacts/stage7a-remediation-20261231/final-evidence-manifest.json) i [pieczęć raportu/archiwum/manifestów](../artifacts/stage7a-remediation-20261231/remediation-seal.json);
- `Run-TargetReal.ps1`, `Run-FullDotnetFinal.ps1`, `Run-FullWeb.ps1`, `Run-OtherRealFinal.ps1`, `Run-CharacterizationFinal.ps1`, helpery i dokładne konfiguracje odtworzenia. Wersje skryptów wcześniejszych uruchomień pozostają osobno. Skrypty hostów wymagają **nowych, nieistniejących katalogów dowodów**; nie uruchamiać ich ponownie pod nazwą już zakończonego wykonania. Niezależny reaudytor powinien zachować własny zakres/nazwy i samodzielnie zweryfikować kandydata.

Wszystkie migracje i zapisy biznesowe wykonano wyłącznie na własnych syntetycznych bazach. Testowy host weryfikuje faktyczny PID, bazę API i blokuje outbound. Dodatkowy pomocnik blokad wymaga dowodu utworzenia LocalDB, właściwego DB_NAME, dozwolonego namespace oraz własnej ścieżki sygnałów; ma deadline i rollback. Nie przejmowano cudzego portu ani nie operowano na bazie użytkownika, live KSeF/GUS lub zasobach wcześniejszych kampanii.

Ograniczenia i ryzyka rezydualne:

- Jest to weryfikacja wykonawcza remediation, **nie niezależny reaudyt**. Wyniki nie zamykają ustaleń ani nie są odbiorem właściciela.
- Windows, Chromium, .NET target 10 / runtime 10.0.16 / lokalny SDK 11.0.101, Node 22.15.0 i SQL Server LocalDB. Sprawdzono rzeczywisty HTTP/1 chunked i dodatkowo HTTP/2; bez HTTP/3, produkcyjnego reverse proxy, wielu węzłów i obciążenia rozproszonego.
- Bufor logicznego body ma wykazaną granicę; nie mierzono pełnego RSS procesu, wszystkich alokacji serwera lub dowolnej topologii transportu. Skończony budżet chroni przed nadmiarem framingu, lecz nie gwarantuje przyjęcia arbitralnie wielkich rozszerzeń chunków.
- Pomiary 9/9 są lokalne i odczytowe, z rozgrzanego hosta. Równolegle wykonywana regresja na jednym komputerze nie jest kontrolowanym benchmarkiem; brak nowego SLA. Nie przypisuje się 7A gwarancji wydajności dla dowolnej instalacji.
- Nie przeprowadzano pełnego audytu czytników ekranu. Sprawdzono semantykę DOM, powiązania błędów i obsługę klawiaturą; nie rozszerza się tego dowodu na wszystkie technologie asystujące.
- Buildy zakończyły się bez błędów kompilacji, lecz zachowują zgłoszone ostrzeżenia NU1902/NU1903 (Identity EF/Bcl.Cryptography), NU1510 oraz dotychczasowe ostrzeżenia nullable. Są w pełnych logach; nie zmieniano zależności w celu ich usunięcia. Kontrola licencji przeszła, co nie zastępuje oceny bezpieczeństwa zależności.
- Surowe dowody pozostają lokalne i ignorowane przez Git; **zewnętrznej kopii nie wykonano**, czysty klon ich nie zawiera. Hashy nie traktuje się jako potwierdzenia zewnętrznego przechowania.
- Zachowane ograniczenia 7A: brak autosave/receipt po utracie całej przeglądarki; brak zaliczenia protokołu chronionej edycji Seller U06/7C/7I na podstawie samego profilu i informacji Missing. Pozostałe moduły nie były poddane nowemu pełnemu audytowi.

## 10. Przekazanie właścicielowi

Wykonawczo poprawiono S7A-AUD-R01–R05. Raport i dowody są materiałem do **odrębnie zleconego niezależnego reaudytu**, szczególnie rozdzielenia limitów, rzeczywistego ingressu, mapowania pewnej odmowy versus unknown i ochrony lokalnej pracy. Dopiero właściciel podejmuje decyzję o formalnym zamknięciu ustaleń i odbiorze.

**7A oraz cały etap 7 pozostają nieodebrane; formalny baseline 6507/6507 bez zmian. Pięć odziedziczonych Low pozostaje otwartych. Punkt zatrzymania: oczekiwanie na decyzję właściciela i osobne zlecenie niezależnego reaudytu. Bez stagingu/commita/push i rozpoczynania 7B–7J.**
