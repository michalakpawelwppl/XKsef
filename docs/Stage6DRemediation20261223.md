# Etap 6D — pakiet poprawek po audycie, 2026-12-23

**Oba ustalenia poprawione implementacyjnie i zweryfikowane wykonawczo; pakiet do niezależnego reaudytu. Pełna obowiązkowa regresja 6472/6472: +56 do 6416, +177 do formalnego 6295.** Zachowano nierozstrzygniętą dodatkową obserwację REM-O01 opisaną w sekcji 6. Ten raport nie stanowi formalnej akceptacji 6D ani niezależnego reaudytu. Formalny baseline pozostaje **6295/6295**. 6A–6C pozostają formalnie zamknięte; 6E nierozpoczęte.

## 1. Zlecenie, stan wejściowy i metoda

Właściciel zlecił usunięcie obu ustaleń z [niezależnego audytu](Stage6DIndependentAudit20261222.md): S6D-AUD-R01 Medium blokujące, dotyczącego utraty nazwy, oraz S6D-AUD-R02 Low, dotyczącego niewybranych grup snapshotu. Punktem odniesienia jest [implementacja 6D](../artifacts/stage6d-implementation/Stage6DImplementation20261222.md): 6416/6416, +121 do formalnego 6295/6295. Audyt wykonał dodatkowe 81 prób, z których 78 przeszło; trzy niezgodne wykonania oznaczały dwa ustalenia, nie trzy odrębne defekty.

Przed zmianami zapisano [manifest wejściowy](../artifacts/stage6d-remediation/entry-manifest.json) oraz kopie zmienianych mechanizmów w `artifacts/stage6d-remediation/pre-fix/`. Zastany kod 6D i raport audytu nie zostały zastąpione inną wersją. Weryfikacja obejmuje analizę obu historycznych śladów, deterministyczne red/green, nowe trwałe testy, powtórzenie prób audytowych, pełną obowiązkową regresję i sprawdzenie zakresu zmian względem manifestu wejściowego. Wyniki prób dodatkowych i powtórzeń są rozliczane poza proponowanym zestawem regresji.

Nie zmieniono decyzji A1–A6, PLAN-R01–R05 ani PLAN6D-R01–R04. Nie zmieniono biznesowego zachowania Select, LinkCreated, świadomego częściowego Refresh, zmiany waluty, kopiowania, limitów ani reguł finansowych. Pakiet nie wymagał nowej decyzji biznesowej, UX ani architektonicznej. Nie zmieniono backendu, kontraktów HTTP, modelu, migracji, zależności, mechanizmów poświadczeń ani WPF.

## 2. S6D-AUD-R01 — przyczyna i odtworzenie utraty nazwy

### Oba odtworzenia audytu

1. `name-real-cpu1.json`: dwudziesta sekwencja, indeks 19. Zdarzenie input i mikropróba widziały pełne `Nowa lokalna pozycja`; następna klatka widziała pusty, nadal podłączony input. Puste były potem komórka i prefill produktu.
2. `name-diagnostic-current6d.json`: dziewiąta sekwencja, indeks 8. Input zawierał pełny tekst, po czym setter kontrolowanego inputu React wpisał pusty tekst; Enter i prefill odczytały już pustą wartość.

W obu przypadkach dane ginęły przed utworzeniem produktu, podczas edycji nowej ręcznej pozycji zapisanego dokumentu. Nie było katalogowego Refresh, zmiany waluty ani oczekującego zapisu, który uzasadniałby podmianę nazwy. Wymaganie nazwy w ProductDialog działało prawidłowo. `productFromLine` odczytywało wartość, która została wcześniej utracona; nie było pierwotną przyczyną.

### Ustalony mechanizm

`LineGrid.onInputCapture` synchronicznie wysyłało `touchLine` przed obsługą `onChange` przez `ProductLineEditor`. Reducer tworzył nowy `FormState` także dla ręcznej albo już oznaczonej pozycji. Powodowało to kolejne obliczenia i generowanie definicji kolumn, w tym nowych funkcji `valueGetter`.

Jeśli AG Grid zatwierdziło aktualizację kolumn w tym miejscu obsługi zdarzenia, odświeżało aktywny edytor, którego proxy nadal przechowywało starą wartość. React mógł wtedy wpisać tę wartość do kontrolowanego DOM przed obsługą zmiany przez edytor. W nowej pozycji była to pustka, w istniejącej — poprzednia nazwa. Wymuszony ślad przed poprawką pokazuje odświeżenie z pustą wartością przed przekazaniem nowego tekstu do proxy. Po poprawce `updateValue("Nowa lokalna pozycja")` poprzedza to samo odświeżenie, a proxy zachowuje pełny tekst.

To błąd kolejności publikacji wartości i aktualizacji stanu formularza, nie brak zastępczej nazwy. Historyczne ślady nie zawierają pełnego logu dispatch/kolumn pozwalającego odtworzyć każdy szczegół obu dawnych harmonogramów. Oba zarejestrowane objawy są jednak zgodne z mechanizmem odtworzonym deterministycznie; nie przypisano ich do SQL, 404, limitera ani ProductDialog na podstawie samego współwystępowania.

### Dowód red przed poprawką

Dodano dwa scenariusze przeglądarkowe: nowa pozycja zapisanego dokumentu oraz zmiana istniejącej nazwy. Test wymusza zatwierdzenie definicji kolumn w callbacku oznaczającym edycję, z nowymi, zachowującymi wynik funkcjami `valueGetter`, tak jak rzeczywiste ponowne generowanie kolumn. Nie wpisuje starej ani pustej wartości do inputu i nie zastępuje `onValueChange`, resolvera ani danych użytkownika. Udostępnia istniejące `ReactDOM.flushSync` wyłącznie w odpowiedzi zasobu dla przeglądarki testowej; kontroluje wykonanie instrumentacji.

Na zasobach sprzed poprawki oba testy nie przeszły: nowy input otrzymał `""`, istniejący `"Pierwsza"`, zamiast wpisanego tekstu. Dowody: [red 2/2](../artifacts/stage6d-remediation/name-deterministic-red11.json), [log](../artifacts/stage6d-remediation/name-deterministic-red11.log), screenshoty i trace w `name-deterministic-red11-results/`. Zwykłe serie przed poprawką również przechodziły, m.in. 80 powtórzeń mock i serie rzeczywiste 60 oraz 100; potwierdza to, dlaczego samo wielokrotne zielone powtórzenie nie mogło być uznane za naprawę. Wstępne eksperymenty instrumentacyjne i błędy samego harnessu zachowano w artefaktach, poza liczeniem regresji i dowodami red.

### Zmiana i jej uzasadnienie

- Usunięto aktualizację stanu z fazy `input capture`. Kontrolowane edytory publikują wartość w swoim `onChange`, a dopiero potem obsługa `onChange` kontenera oznacza pozycję.
- Dla natywnych inputów AG Grid, które nie zawsze uczestniczą w syntetycznym React `onChange`, obsługa `onInput` zapamiętuje identyfikator pozycji i odkłada samo oznaczenie do mikro-zadania po obsłudze zdarzenia. Nie odkłada odczytu wartości ani zapisu edytora.
- `touchLine` zwraca dotychczasowy stan, jeśli identyfikator nie znajduje się w `automaticEmpty`. Pierwszy niepusty wpis nadal chroni automatyczny wiersz; kolejne oznaczenia są idempotentne i nie uruchamiają zbędnych renderów.

Nie dodano fallbacku nazwy, odczytu starej nazwy produktu ani uzupełniania pustych danych. `ProductLineEditor`, `productFromLine` i ProductDialog nie wymagają zmiany. Testy potwierdzają świadome usunięcie nazwy, Escape, ręczną jednostkę, ilość, cenę i rabat. Istniejąca regresja zachowuje sprawdzanie automatycznych wierszy, detali, fokusu, podpowiedzi, Select i barier zapisu.

Dowód green: [dwa wymuszone scenariusze i kolejność proxy](../artifacts/stage6d-remediation/name-actual-green.json), [log](../artifacts/stage6d-remediation/name-actual-green.log), [osiem trwałych scenariuszy UI](../artifacts/stage6d-remediation/remediation-ui-green.json). Testy wymuszone sprawdzają input, zatwierdzoną komórkę i prefill produktu, a nie sam brak wyjątku.

### Pochodzenie problemu

Ten sam niebezpieczny mechanizm capture/touchLine występował już w zaakceptowanym kodzie 6C. Dodatkowo podstawiono zachowany, osobno zbudowany frontend HEAD 6C do tych samych dwóch wymuszonych scenariuszy. Oba odtworzyły utratę wpisu: pustkę i poprzednią nazwę. [Kontrola referencyjna](../artifacts/stage6d-remediation/genealogy-control.json) zawiera **dwa oczekiwane wyniki negatywne starej wersji**, poza baseline i poza dodatnimi próbami bieżącej wersji. Nie cofnięto formalnego odbioru 6C. Ustalono odziedziczony mechanizm; nie zmierzono, w jakim stopniu nowe rendery 6D zmieniły jego częstość w naturalnej pracy.

## 3. S6D-AUD-R02 — niewybrane grupy snapshotu

### Przyczyna źródłowa i red

Walidator `readSelectionResponse` sprawdzał maskę, identyfikatory i strukturę odpowiedzi, ale nie porównywał grup spoza maski z lokalnym snapshotem sprzed żądania. `applyRefresh` ograniczało zwykłe pola pozycji do maski, lecz kopiowało cały zwrócony `productSourceSnapshot`. Niespójna odpowiedź mogła zatem zmienić niewybrany cenowy baseline przy zachowaniu ręcznej ceny pozycji.

Nowe testy przed poprawką wykazały siedem odrzuconych oczekiwań: sześć niezależnych niewybranych grup z inną wersją źródła oraz dokładny przypadek audytu `Name` z `Price.Value.Amount=999`. 31 pozytywnych masek już przechodziło. [Wynik red: 31 passed / 7 failed](../artifacts/stage6d-remediation/snapshot-red.json). Jest to odporność na niespójną odpowiedź; audyt nie wykazał, aby prawidłowe API produkowało taką odpowiedź ani zapisywało zmieniony niewybrany baseline.

### Poprawka w dwóch miejscach

`selectionRequest` zapisuje zamrożony lokalny baseline wyłącznie dla własnego obiektu żądania w prywatnym `WeakMap`. Snapshot nadal nie jest wysyłany w HTTP. Mapowanie znika wraz z żądaniem i nie jest cache'em produktów, tenantów ani sesji. Równoległe żądania dla tej samej pozycji mają niezależne kopie. Nie wolno zastąpić korelacji obrazem zmienionego później Draftu.

`readSelectionResponse` porównuje każdą niewybraną grupę, łącznie z `sourceVersion` i zagnieżdżonym pochodzeniem. Niespójność daje odmowę przed przyjęciem wyniku. Porównanie pomija kolejność kluczy obiektu i równoważne nieobecne/null opcjonalne właściwości; nie ignoruje zmienionych wartości, wersji ani grup. Maski i atomowe Vat+Exemption pozostają bez zmian.

Przy zastosowaniu `applyRefresh` niezależnie ponawia kontrolę względem bieżącej pozycji, zaczyna od kopii jej snapshotu i wymienia wyłącznie wybrane grupy. Nie ufa całemu obiektowi propozycji. W razie niespójności nie zmienia Draftu, historii źródeł, kopii, ręcznej ceny ani wybranych opcji dialogu. Zmiana waluty korzysta z tej samej ochrony dla maski Price. Backend nadal samodzielnie kanonizuje i autoryzuje zapis.

### Dowody skuteczności

- Sześć grup, wersje, zmieniona cena 999, 31 masek, brak mutacji wejścia i brak współdzielenia snapshotu z odpowiedzią.
- Zamrożenie obrazu sprzed żądania, brak snapshotu w JSON HTTP i niezależność nakładających się żądań.
- Pięć rzeczywistych scenariuszy, po jednym dla każdej atomowej grupy UI: pełne obiekty grup niewybranych są równe w stanie formularza, odpowiedzi zapisu i GET. W SQL porównywane są pełne obiekty sprzed/po, z uwzględnieniem domenowej reprezentacji PascalCase, oraz wersje każdej grupy. Sprawdzono ponowne otwarcie formularza i zachowanie ręcznych cen/jednostek.
- Szósty rzeczywisty scenariusz podstawia niespójną odpowiedź prawdziwego resolvera. Formularz odmawia zastosowania, zachowuje zaznaczoną nazwę i cały poprzedni stan pozycji; obraz SQL jest niezmieniony.

Dowody: [testy jednostkowe](../artifacts/stage6d-remediation/react.json), [rzeczywiste 6/6](../artifacts/stage6d-remediation/real-remediation-green2.json). Pierwsza próba builda nie powstała z powodu dwóch błędów typów null; błędne uruchomienia na starych zasobach oraz początkowe niedopasowanie reprezentacji SQL zachowano jako diagnostykę, nie dowód green.

## 4. Nowe testy i proponowany przyrost

| Nowy plik | Rejestracje | Znaczenie |
|---|---:|---|
| `productRefreshRemediation.test.ts` | 42 | 6 grup + przypadek 999 + 31 masek + 2 korelacje żądań + 2 przypadki oznaczania wierszy |
| `tests/e2e/stage6d-remediation.spec.ts` | 8 | 2 wymuszone wyścigi, 4 ręczne pola i zapis, 2 przypadki pustki/anulowania |
| `tests/stage6d/remediation.spec.ts` | 6 | 5 pełnych kontroli grup formularz–zapis–GET–SQL i 1 odmowa niespójnej odpowiedzi |
| **Razem** | **56** | Rejestracje runnerów; warianty macierzy nie są 56 niezależnymi funkcjami biznesowymi |

Zachowano wszystkie zastane pliki testów i ich asercje. Nowe trwałe przypadki są oddzielone od skryptów audytowych, diagnostyki i powtórzeń w `artifacts/`. Nie dolicza się automatycznie historycznych 72 prób reaudytu 6C, starych prób audytu 6D, kontroli referencyjnych, iteracji wewnątrz jednego testu ani ponownych wykonań.

## 5. Pełna obowiązkowa regresja

| Zestaw | Formalny 6295 | Implementacja 6416 | Pakiet poprawek | Przyrost do 6416 | Przyrost do 6295 | Dowód |
|---|---:|---:|---:|---:|---:|---|
| .NET bez dokładnego namespace WPF | 4771 | 4786 | **4786/4786** | 0 | +15 | [TRX](../artifacts/stage6d-remediation/dotnet/regression.trx) |
| GUS offline | 13 | 13 | **13/13** | 0 | 0 | [TRX](../artifacts/stage6d-remediation/gus/gus-offline.trx) |
| React/Vitest | 1110 | 1181 | **1223/1223** | +42 | +113 | [JSON](../artifacts/stage6d-remediation/react.json) |
| Standardowy Playwright | 362 | 375 | **383/383** | +8 | +21 | [JSON](../artifacts/stage6d-remediation/playwright-full.json) |
| Rzeczywiste React–API–SQL | 39 | 61 | **67/67** | +6 | +28 | Rozłączne zestawy poniżej |
| **Razem** | **6295** | **6416** | **6472/6472** | **+56** | **+177** | **0 błędów i pominięć w końcowych zestawach obowiązkowych** |

Rzeczywiste zestawy: [VAT 4/4](../artifacts/stage6d-remediation/real-vat.json), [produkty 6A 13/13](../artifacts/stage6d-remediation/real-products.json), [źródła/kopie 6B 5/5](../artifacts/stage6d-remediation/real-sources.json), [6C 17/17](../artifacts/stage6d-remediation/real-stage6c.json), [6D 28/28](../artifacts/stage6d-remediation/real-stage6d.json). Wszystkie końcowe raporty przeglądarkowe mają retries=0, 0 skipped i 0 flaky. Standardowy przebieg trwał 16,9 min, .NET 32 min 21 s, rzeczywiste 6D 5,3 min. Nie są to deklaracje SLA.

[Uzgodnienie wyników i inwentarzy](../artifacts/stage6d-remediation/results-summary.json) potwierdza brak brakujących starych rejestracji: React 1181→1223, standardowy Playwright 375→383, rzeczywiste 6D 22→28. Porównanie jest wielozbiorem przypadków, nie samą liczbą ani zestawem unikalnych tytułów. Pozostałe źródła testów i liczniki .NET/GUS/rzeczywistych 6A–6C zachowano.

Osiem profili 6D z dwoma pełnymi powtórzeniami daje 16 pomiarów, nadal tylko osiem przypadków runnera. [Profile](../artifacts/stage6d-remediation/artifacts/stage6d-implementation/M02-M03-profiles.json) obejmują 1/100/1000/10000 linii, produkty powtarzane i różne, rzeczywisty zapis i ponowne otwarcie oraz kartotekę 100000 produktów. Lokalne maksima: compare 2870 ms, Refresh 6436 ms, save 11374 ms; największe żądanie zapisu 6245313 B. Limity 4 000 000 / 8 000 000 B i 10000 pozycji pozostały bez zmian. Pomiary mają ograniczenia lokalnego środowiska; nie są przekrojowym etapem 6E ani porównaniem wydajności w identycznych warunkach.

WPF wyłączono dokładnie filtrem `FullyQualifiedName!~xKsef.Tests.Wpf.`. Pozostałe współdzielone Domain/Application/Infrastructure/API/SQL/bezpieczeństwo i projekt Windows pozostały w obowiązkowym zakresie. GUS uruchomiono wyłącznie w zestawie offline. Standardowy Playwright ma jeden pełny przebieg, workers=1, retries=0; powtórzenia celowane nie zastępują tego przebiegu.

Budowy .NET i TypeScript/Vite, diagnostyka projektu React, kontrola licencji, `git diff --check` i brak oczekujących zmian modelu EF są rozliczone w [artefaktach pakietu](../artifacts/stage6d-remediation/). Build .NET używał `--disable-build-servers -m:1 -p:UseSharedCompilation=false`. Nie zmieniono 25 migracji ani zależności. Istniejące ostrzeżenia kompilacji/NuGet pozostają opisane w logu; pakiet nie jest ich naprawą.

## 6. Próby dodatkowe, trzy niezgodności audytu i ograniczenia

| Zestaw poza proponowanym baseline | Pierwsze wykonanie | Ponowienie / wynik końcowy zestawu |
|---|---:|---:|
| Powtórzenie czystych prób audytu | 64/64 | 64/64 |
| Powtórzenie mock UI audytu | 6/6 | 6/6 |
| Powtórzenie rzeczywistych prób audytu | **8/9** | **9/9**, ten sam skrypt i asercje |
| Diagnostyka nazwy: 40 sekwencji referencji 6C i 40 bieżącego 6D | 2/2 | 2/2 |
| Nowe dodatkowe REM-X01/02: sześć pól szczegółów, procedura i automatyczny wiersz | 2/2 | 2/2 |
| **Razem rejestracji** | **82/83** | **83/83 w końcowych zestawach, z zachowaniem wcześniejszego niepowodzenia** |

Dowody: [64 przypadki](../artifacts/stage6d-remediation/audit-unit-results.json), [6 mock UI](../artifacts/stage6d-remediation/additional-ui.json), [pierwsze 8/9 rzeczywistych](../artifacts/stage6d-remediation/additional-real.json), [powtórzenie 9/9](../artifacts/stage6d-remediation/additional-real-rerun.json), [diagnostyka 2/2](../artifacts/stage6d-remediation/additional-name-diagnostic.json), [REM-X01/02](../artifacts/stage6d-remediation/additional-manual-fields.json). Rejestracje nie sumują iteracji wewnętrznych ani powtórzeń tego samego przypadku. Z pierwotnych 81 prób audytu zachowano ich znaczenie; w kopii skryptu AUD-U-WIRE usunięto jedynie wstępny, bezwarunkowy odczyt niespójnej odpowiedzi przed `assert.throws`, który po poprawce sam prawidłowo rzuca wyjątek. Asercja wymaganego odrzucenia pozostała i została uzupełniona odmową na poziomie apply. Oryginału audytu nie zmieniono.

Osobno wykonano dwa oczekiwane negatywne scenariusze na starym frontendzie 6C (sekcja 2), 15 profili narzędzia M03 dla grafów 2/32/256/1000/10000 węzłów i powtórzenia celowane testów trwałych. M03 zachowało graf i odmowę ponad 4 000 000 B przed HTTP; [wynik](../artifacts/stage6d-remediation/M03-source-graphs.json) oraz [log](../artifacts/stage6d-remediation/source-graphs.log). Nie doliczono tego do 83 ani do baseline. Zwykłe 40/40 przejść starej referencji nie przeczy dwóm wymuszonym negatywnym kontrolom tego samego mechanizmu.

**Obserwacja REM-O01, nierozstrzygnięta, poza dwoma naprawianymi ustaleniami:** w pierwszej rzeczywistej serii CPU4 czternasta sekwencja (indeks 13) przekroczyła 10 s oczekiwania na „Zapisz jako produkt” w szczegółach pozycji. Wykonano wcześniej 13 pełnych poprawnych sekwencji tej serii. Snapshot nieudanej próby zawiera zatwierdzoną nazwę `Nowa lokalna pozycja`, a nie utratę nazwy. Ślad rejestruje udaną akcję kliknięcia „Szczegóły”, lecz w stanie końcowym panel nie jest otwarty. Nie udowodniono przyczyny; przebudowa kontrolki pomiędzy zdarzeniami wskaźnika jest hipotezą. [Trace i screenshot](../artifacts/stage6d-remediation/additional-real-results/audit-real-AUD-N02-real-sa-e374e-e-CPU-4-20-full-repetitions/trace.zip), [log](../artifacts/stage6d-remediation/additional-real.log). Niezmienione ponowienie całego 9-przypadkowego zestawu przeszło, w tym 20 pełnych sekwencji CPU1 i 20 CPU4. **Nie uznano tej dodatkowej obserwacji za naprawioną przez 9/9; należy objąć ją niezależnym reaudytem.** Nie zmieniano implementacji otwierania paneli, timeoutów ani asercji, aby uzyskać wynik dodatni. „0 flaky” w końcowych raportach runnerów nie oznacza braku tego wcześniejszego niestabilnego zachowania.

Orkiestracja wymagała także poprawienia obsługi PowerShell: ostrzeżenie `NO_COLOR` na stderr przy `ErrorActionPreference=Stop` przerywało skrypt po zakończeniu poprawnych testów diagnostycznych. Ich JSON potwierdza 2/2; konfiguracji i asercji testów nie zmieniano. Polecenia Playwright są odtąd oceniane po rzeczywistym kodzie zakończenia i statystykach runnera. Ten incydent jest oddzielony od REM-O01 i nie jest niepowodzeniem przypadku produktu.

Trzy pierwotne niezgodne wykonania należy oceniać oddzielnie: AUD-U-WIRE wymaga teraz odmowy niespójnej odpowiedzi; AUD-N02 CPU1 oraz AUD-NDIAG current6d wymagają zachowania rzeczywiście wpisanej nazwy. Pozytywny wynik pełnej regresji sam nie zamyka żadnego z tych dowodów. Kontrolowane red/green i powtórzenie historycznych przepływów są osobnymi elementami weryfikacji.

Ograniczenia: lokalny Chromium/Windows/LocalDB, bez SLA i dowodu dla każdego możliwego harmonogramu zdarzeń. Wymuszony test edytora korzysta z wewnętrznych właściwości React oraz wzorca zasobu builda wyłącznie w harnessie; po aktualizacji tych zależności może wymagać dostosowania i jawnie odmawia przy braku instrumentacji. Zależności i kod produkcyjny nie zawierają takiego haka. Nie dodano auto-naprawy błędnej odpowiedzi ani zastępczych danych użytkownika.

Otwarte historyczne S6B-AUD-R03, OPT1-AUD-R01, 4C-REAUD-R01 i Deferred 4B-B pozostają poza pakietem, bez zmiany ich statusów. Nierozwiązanych problemów WPF nie uznano za naprawione.

## 7. Zakres zmian i zachowanie 6A–6C

| Plik zmieniony względem wejścia do pakietu | Uzasadnienie |
|---|---|
| `xKsef.Web/src/features/salesInvoices/LineGrid.tsx` | Kolejność oznaczania edycji kontrolowanej i natywnej |
| `xKsef.Web/src/features/salesInvoices/formState.ts` | Idempotentne `touchLine`, bez nowego stanu dla oznaczonych/ręcznych wierszy |
| `xKsef.Web/src/features/salesInvoices/productSelection.ts` | Lokalna korelacja żądania, kontrola i maskowane składanie snapshotu |
| `xKsef.Web/src/features/salesInvoices/productRefresh.ts` | Ponowna kontrola i składanie wyłącznie wybranych grup przy apply |
| `xKsef.Web/src/features/salesInvoices/productRefreshRemediation.test.ts` | Nowe 42 przypadki jednostkowe |
| `xKsef.Web/tests/e2e/stage6d-remediation.spec.ts` | Nowe 8 przypadków standardowego UI |
| `xKsef.Web/tests/stage6d/remediation.spec.ts` | Nowe 6 przypadków rzeczywistego API/SQL |
| `docs/Stage6DRemediation20261223.md` | Niniejszy raport wykonawczy |
| `AGENTS.md`, `docs/XKSEF_CONTEXT.md`, `docs/Stage6Acceptance.md` | Aktualny status pakietu i punkt wznowienia, bez odbioru ani zmiany baseline |

Pliki innych zmian 6D zastane w worktree nie są zmianami tego pakietu. Kontrola wejściowych 1270 plików wykazała dokładnie siedem zamierzonych zmian istniejących plików z tabeli i cztery nowe pliki, łącznie 11 plików pakietu; pozostałe 1263 zachowano bajtowo. Nie zmieniono żadnego zastanego pliku testowego. Historyczny manifest dowodów implementacji jest zgodny **3764/3764**, audytu **421/421**, łącznie z historycznym raportem audytu. [Dowód kontroli](../artifacts/stage6d-remediation/results-summary.json), [log](../artifacts/stage6d-remediation/verification.log).

Przedstawione w sekcji 4 nowe testy nie zastępują żadnego przypadku 6A–6C. Obowiązkowe rzeczywiste zestawy obejmują nadal kartotekę 6A, źródła i kopie 6B, integrację 6C oraz granice +1 i atomową odmowę S6C-AUD-R01. Autoryzacja, izolacja tenantów, replay, formaty snapshotów/receptur, finanse i limity nie zostały zmienione implementacyjnie.

## 8. Izolacja, porządki i przekazanie właścicielowi

Użyto wyłącznie dwóch własnych izolowanych hostów i baz LocalDB, z syntetycznymi użytkownikami, tenantami, produktami i fakturami. Zastane migracje i publikację technicznego katalogu uruchomiono jedynie w tych bazach. Host miał blokadę wychodzącego HTTP i wyłączone zadania tła; nie wykonywano operacji bazy roboczej/produkcyjnej ani live KSeF/GUS. Druga świeża baza zapewniła jednoznaczność istniejącego SQL-probe dla kartoteki 100000 produktów.

Cleanup potwierdza brak każdego własnego procesu API, bazy i keyringu: [pierwszy host](../artifacts/stage6c-implementation/stage6d-remediation-owned-20261223/cleanup.json), [host pomiarów](../artifacts/stage6c-implementation/stage6d-remediation-owned-profiles-20261223/cleanup.json). Usuwano wyłącznie zasoby o sprawdzonym dowodzie własności; nie usuwano cudzych baz, procesów ani historycznych artefaktów. Własny błędnie utworzony katalog tymczasowego JSON pod `xKsef.Web/artifacts` usunięto po zachowaniu dowodu w katalogu pakietu; [potwierdzenie](../artifacts/stage6d-remediation/temporary-cleanup.json). Logi, trace, screenshoty i skrypty odtworzeń pozostają dowodami, nie zasobami do usunięcia.

Narzędzia historyczne zapisujące pomiary do stałych ścieżek `artifacts/stage6d-implementation/M01-*.json` i `M03-source-graphs.json` miały kopie przed uruchomieniem. Własne wyniki zachowano w katalogu poprawek, a oryginały przywrócono bajtowo, co potwierdza pełne 3764/3764. [Manifest źródeł pakietu](../artifacts/stage6d-remediation/sources-manifest.json) oraz [manifest dowodów](../artifacts/stage6d-remediation/evidence-manifest.json) umożliwiają dalszą weryfikację.

**Rekomendacja wykonawcza: przekazać pakiet do osobno zleconego niezależnego reaudytu S6D-AUD-R01 i S6D-AUD-R02, obejmując również obserwację REM-O01.** Obie przyczyny poprawiono, a wszystkie trzy pierwotne niezgodne wykonania mają pozytywne dowody po poprawce. R01 i R02 pozostają formalnie otwarte do niezależnej weryfikacji i decyzji właściciela. Wynik 6472/6472 oraz końcowe dodatkowe 83/83 nie są samodzielną podstawą do uznania REM-O01 za usunięte ani do formalnego odbioru 6D.

Nie wykonano commita, push, formalnej akceptacji 6D ani zmiany formalnego baseline. Nie rozpoczęto 6E. Pakiet jest weryfikacją wykonawczą poprawek; zamknięcie S6D-AUD-R01/R02 i odbiór 6D wymagają osobno zleconego niezależnego reaudytu oraz decyzji właściciela.
