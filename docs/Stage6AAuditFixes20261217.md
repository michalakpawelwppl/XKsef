# Pakiet naprawczy 6A — S6A-AUD-R01–R06 — 2026-12-17

**S6A-AUD-R01–R06 poprawione implementacyjnie i zweryfikowane. Pełna świeża regresja: 5931/5931, 0 błędów i pominięć, +107 względem 5824/5824.** Właściciel zlecił jeden pakiet; formalny baseline nadal **5760/5760**, 6A pozostaje nieodebrany. Po zakończeniu weryfikacji następnym krokiem jest osobno zlecony niezależny reaudyt. Niniejsza praca jest implementacją i weryfikacją wykonawcy, nie formalnym niezależnym reaudytem ani zamknięciem ustaleń.

## 1. Stan wejściowy i granice

Master, HEAD i lokalne origin/master `e7a6847fd4e411f2b1968b978ba2d12ab7b9137e`; staging pusty. **17 zmienionych śledzonych +29 nieśledzonych =46 plików**, zgodnie ze zleceniem. Zabezpieczono wejściowy status i SHA-256 wszystkich 46 plików w `artifacts/stage6a-fixes/input-status.txt` i `input-manifest.json`. Nie usuwano zastanych zmian.

Przeczytano AGENTS, XKSEF_CONTEXT, analizę i zaakceptowany plan etapu 6, raport implementacji oraz pełny [niezależny audyt](Stage6AIndependentAudit20261216.md) z zachowanymi próbami i dowodami. Uwzględniono kontrakty 3D/3E/3F/OPT1, C1_AUTHORIZATION_MAINTENANCE oraz odbiór i poprawki etapu 5. Pierwszeństwo mają A1–A6, PLAN-R01–R05 i aktualne zlecenie napraw wszystkich R01–R06.

Zakres to zarządzanie katalogiem 6A i niezbędne zmiany współdzielonego transportu/interceptora. Architektura Domain → Application → Infrastructure/API → React pozostaje. Brak nowych migracji, zmian finansów, VAT, historii/snapshotów faktur, przechowywania poświadczeń i WPF. Pozostałe pakiety 6B–6E są nierozpoczęte. Wszystkie operacje SQL dotyczyły wyłącznie izolowanych lokalnych baz z syntetycznymi danymi; bazy roboczej nie otwierano. Bez commita/push.

## 2. R01 — nieustalony wynik tworzenia i kopii

**Przyczyna:** formularz rozpoznawał wyłącznie status 0. Ucięte body prawidłowej odpowiedzi 2xx i błąd kontraktu sukcesu stawały się lokalnym 502, mimo zatwierdzonego zapisu. Nie odróżniano też sieciowego błędu pobierania CSRF przed wysłaniem mutacji od utraty transportu jej samej.

**Zmiana:** ApiError ma opcjonalne `mutationOutcomeUnknown`, domyślnie false. ApiClient ustawia je po utracie transportu wysyłanej mutacji albo po nieczytelnej/nieoczekiwanej odpowiedzi 2xx. CSRF jest rozstrzygany przed tym zakresem. Błędy starego kontekstu i anulowanie nadal podlegają RequestContext. Sam status 502 z odrzucenia HTTP nie ustawia flagi. Kod statusu i dotychczasowe publiczne właściwości błędu pozostają zgodne dla innych konsumentów.

ProductClient oznacza nieustalony wynik przy niezgodnym kontrakcie już otrzymanego sukcesu zapisu/statusu; kontroluje również tożsamość zapisanego produktu. Formularz create/copy zachowuje głęboką kopię pierwotnego ProductWrite, GUID i źródłową wersję kopii w `pending`, blokuje dane i wczytanie nowego źródła, a użytkownik jawnie ponawia ten sam payload. Zwykła odmowa pozwala edytować formularz. Nie dodano automatycznych retry ani podmiany RowVersion dla edycji.

**Testy:** nowe testy ApiMutationOutcome i ProductMutationOutcome obejmują POST/PUT/PATCH/DELETE, transport, preflight CSRF, ucięte body, typ odpowiedzi, błędny kontrakt/Id, potwierdzone 400/401/403/409/429/500/502/503 oraz zmianę tenanta. Standardowy Playwright sprawdza zamrożenie i identyczny retry create/copy dla trzech rodzajów utraty oraz edytowalną odmowę i spóźnioną odpowiedź starego tenanta.

**Rzeczywisty dowód:** sześć nowych scenariuszy `products-retry-real.spec.ts` przepuszcza POST do API i potwierdza 201 przed przerwaniem lub uszkodzeniem odpowiedzi. GET potwierdza COMMIT; retry ma identyczny GUID i payload, otrzymuje 200/Replayed=true, a licznik produktów zwiększa się dokładnie o jeden. Sprawdzono create i copy dla transport/truncated/contract. Pozostałe ścieżki ProductClient oraz konsumenci wspólnego ApiClient są objęci pełną regresją React i rzeczywistymi wcześniejszymi przepływami faktur/VAT.

## 3. R02 — 1205/1222 przez rzeczywisty pipeline HTTP

**Przyczyna:** EF może opakować SqlException w DbUpdateException i InvalidOperationException. ProductsController rozpoznawał tylko bezpośredni SqlException. Istniejący SalesInvoiceOperationExecutor już rozpoznaje łańcuch; nie zmieniano jego polityki ani pozostałych repozytoriów.

**Zmiana lokalna:** kontroler katalogu przegląda InnerException i mapuje wyłącznie SqlException 1205/1222 na HTTP 409 z `code=ConcurrencyConflict`. Nie mapuje dowolnego InvalidOperationException/DbUpdateException. Aktywne RequestAborted zachowuje obsługę anulowania. Repozytorium i jego transakcja nadal odpowiadają za rollback; polityka retry pozostaje niezmieniona.

**Dowód:** cztery trwałe warianty ProductSaveSqlLockFailuresReturnHttpConflictAndRollback: 1205/1222 × edycja/aktywność. TestServer uruchamia rzeczywiste kontrolery, uwierzytelnienie cookie, CSRF, filtry tenantowe, serwisy i SQL. Bariera przed faktycznym SaveChanges oraz druga sesja SQL wymuszają prawdziwy deadlock albo lock timeout; SaveChangesInterceptor odczytuje numer oryginalnego wyjątku. Odpowiedź HTTP ma 409/ConcurrencyConflict. Porównanie GET przed i po wykazuje identyczność całego zapisanego DTO, wersji i cennika. Ta sama komenda po zwolnieniu blokady przechodzi. Nieznany błąd nadal daje 500 bez ujawnienia jego treści i bez mutacji danych.

Nie używano syntetycznego SqlException ani triggera niezgodnego z OUTPUT INSERTED. Dotychczasowe protokoły COMMIT/rollback i gwarancje etapów 3D–OPT1 pozostają objęte pełną regresją.

## 4. R03 — ochrona celów DML i aliasów

**Przyczyna:** rozstrzygnięcie aliasu zależało od długości najwyżej dwóch znaków i pierwszego FROM.

**Zmiana:** interceptor rozpoznaje powiązania aliasów w FROM/JOIN w obrębie pojedynczego polecenia. Uwzględnia nazwy kwalifikowane i nawiasy kwadratowe, pomija komentarze i literały tekstowe. Bezpośrednio wskazany chroniony cel pozostaje chroniony również wtedy, gdy podzapytanie używa jego nazwy jako lokalnego aliasu. Nie reinterpretujemy go na podstawie zagnieżdżonego SELECT.

Chronione są nadal Products/ProductPrices, UserTenants, TenantPermissionOverrides, Tenants oraz usuwanie AspNetUsers. Prawidłowy śledzony SaveChanges korzysta z istniejącej bramki i flagi chronionego zapisu. Nie zmieniono zakazu fizycznego usunięcia produktu, ochrony cen i wymuszenia RowVersion korzenia.

**Dowód:** 28 trwałych przypadków ProductDmlGuardTests: aliasy długości 1/2/3/długie, schema, UPDATE/DELETE FROM, joiny, wiele poleceń, cień aliasu w podzapytaniu, pozostałe chronione tabele i prawidłowe niepowiązane zapisy czytające chronioną tabelę. Zachowana P08 przechodzi po poprawce. Pełne wcześniejsze operacje EF pozostają w regresji.

To ograniczony guard statycznych kształtów SQL używanych w aplikacji, nie ogólny parser T-SQL ani ochrona dowolnego dynamicznego SQL. OPT1-AUD-R01 pozostaje otwarte w swoim wcześniejszym zakresie.

## 5. R04 — ranga przed sortowaniem i paginacją

Wspólna funkcja Sort stosowana w wyborze ID i ponownym odczycie strony realizuje: **0 — dokładny Code/GTIN, 1 — prefiks nazwy/kodu/GTIN, 2 — pozostałe dopasowanie nazwy/kodu/GTIN**. Następnie obowiązuje wybrane name/code/kind i kierunek, z Id jako rozstrzygnięciem remisu. Całość tłumaczy się na SQL przed OFFSET/TOP; klient nie ranguje pełnej kartoteki.

Zachowano trim q, parametryzację, tenant i aktywność/typ, kolację Code i literalne `%`, `_`, `[`. Pozostałe dopasowanie realizuje Contains, zgodnie z zaakceptowanym wymaganiem wyszukiwania. Nie zmieniono unikalności powtarzalnego GTIN.

Sześć trwałych wariantów SQL sprawdza wszystkie sortowania/kierunki, dokładny indeks, powtarzalne dokładne GTIN, prefiks i dopasowanie wewnętrzne, obcy tenant, remis po SQL Id oraz każdą granicę pageSize=1. Ten sam porządek jest potwierdzony dla całej strony i kolejnych stron. Zachowana rzeczywista A02 również przechodzi.

## 6. R05 — focus i kontekst dialogów

Wspólny lokalny hook `useProductDialog` zapisuje element otwierający i snapshot kontekstu, otwiera dialog i przy zamknięciu przywraca focus do nadal podłączonego elementu. Natywne close i jawny focus są wykonywane wyłącznie dla aktualnego tenanta/sesji; odmontowany element jest pomijany. Hook obsługuje produkt oraz panel uprawnień, bez ogólnej przebudowy dialogów aplikacji.

Playwright potwierdza Escape i przycisk Zamknij dla create/edit/copy/uprawnień, brak elementu otwierającego, zmianę tenanta i wygaśnięcie sesji. Zachowano regułę blokowania Escape/Zamknij podczas oczekującej mutacji. Wpisane dane i mechanizm zamrożonego retry pozostają niezależne od przywracania fokusu. Historyczny problem WPF pozostaje poza zakresem.

## 7. R06 — stały budżet komunikacji z SQL

**Przyczyna:** trzy paczkowe zapytania danych były otoczone pętlą: weryfikacja rzeczywistej blokady autoryzacji i sp_getapplock osobno dla każdego produktu, czyli 2N+6 rund dla repozytorium bez zapytań polityki.

**Zmiana:** ProductWriteGuard przyjmuje najwyżej 100 ID strony. Jedna weryfikacja bramki sprawdza rzeczywistą transakcję/połączenie, tenant i APPLOCK_MODE. Jeden parametryzowany batch przekazuje posortowane i odduplikowane GUID przez JSON i pozyskuje per-product Shared w tej samej kolejności ordinalnej co wcześniej. WHILE działa wewnątrz SQL, bez osobnego RPC dla każdego ID. Dane/ceny są odczytywane dopiero po uzyskaniu całej paczki.

Zachowane gwarancje:

- Shared autoryzacji i produktów ma właściciela Transaction i trwa do rzeczywistego COMMIT.
- Nie zmieniono hierarchii faktur/serii/liczników, poziomu READ COMMITTED, kolejności ID ani writerów używających Exclusive.
- Brak cache uprawnień, usuniętych checkpointów autoryzacji, wyłącznej blokady całego tenanta i nowych globalnych blokad.
- Timeout/ujemny wynik applock zachowuje kontrolowany konflikt; anulowanie jest mapowane na OperationCanceledException. Dispose transakcji cofa również częściowo uzyskane blokady.
- Odrębne produkty poza stroną nadal mogą być zmieniane niezależnie.

### Budżet i koszt autoryzacji

| Zakres pomiaru | Przed: strona 1 / 50 / 100 | Po: strona 1 / 50 / 100 |
|---|---:|---:|
| Repozytorium, zgoda stub — koszt protokołu | 8 / 106 / 206 | **8 / 8 / 8** |
| Repozytorium, rzeczywisty TenantPermissionService | 24 / 122 / 222 | **24 / 24 / 24** |
| Dodatkowy koszt rzeczywistych kontroli polityki w repozytorium | 16 / 16 / 16 | **16 / 16 / 16** |

Dodatkowo po poprawce pełny ProductService z rzeczywistymi kontrolami przed i po wywołaniu repozytorium wykonuje **36 / 36 / 36** rund. Tego wariantu Application nie przedstawiamy jako zmierzonego przed poprawką. Pomiar nie obejmuje osobnych zapytań middleware sesji HTTP, CSRF i TenantAuthorizationFilter.

Budżet trwałego testu: **≤8 rund bez zapytań polityki i ≤24 z rzeczywistą autoryzacją repozytorium**, dodatkowo równość liczby rund dla wszystkich trzech rozmiarów strony. Test używa SqlConnection.StatisticsEnabled, uwzględnia natywne APPLOCK_MODE/sp_getapplock oraz BEGIN/COMMIT, a nie tylko komendy EF. Baza ma 100000 produktów z ceną oraz 100 produktów drugiego tenanta; sprawdzane są oba tenanty.

### Porównywalne pomiary

Ta sama izolowana baza `xKsef_Tests_dd526974c2d442c4be998c590879ea58`, 100000 cen PLN i drugi tenant 100 produktów, to samo środowisko LocalDB, ustawienia połączeń i skrypt. Po trzy pomiary na wariant, statystyki resetowane po otwarciu połączenia. Bez DBCC i zmian ustawień serwera. 

| Tenant / autoryzacja repozytorium | Strona | Rundy przed → po | Mediana ms przed → po |
|---|---:|---:|---:|
| 100000 produktów / stub | 1 | 8 → 8 | 68.553 → 169.765 |
| 100000 produktów / stub | 50 | 106 → 8 | 31.864 → 23.75 |
| 100000 produktów / stub | 100 | 206 → 8 | 76.254 → 20.576 |
| 100000 produktów / rzeczywista | 1 | 24 → 24 | 17.625 → 16.142 |
| 100000 produktów / rzeczywista | 50 | 122 → 24 | 35.45 → 19.653 |
| 100000 produktów / rzeczywista | 100 | 222 → 24 | 54.42 → 22.054 |
| Drugi tenant, 100 produktów / stub | 1 | 8 → 8 | 3.408 → 5.229 |
| Drugi tenant, 100 produktów / stub | 50 | 106 → 8 | 17.811 → 8.817 |
| Drugi tenant, 100 produktów / stub | 100 | 206 → 8 | 35.594 → 10.953 |
| Drugi tenant, 100 produktów / rzeczywista | 1 | 24 → 24 | 5.894 → 8.946 |
| Drugi tenant, 100 produktów / rzeczywista | 50 | 122 → 24 | 22.213 → 13.036 |
| Drugi tenant, 100 produktów / rzeczywista | 100 | 222 → 24 | 44.68 → 15.55 |

Nie ma zdalnego SQL ani kontrolowanego rzeczywistego RTT w tym środowisku. Nie wprowadzano sztucznych sleepów do kodu produkcyjnego i nie przedstawiamy LocalDB jako benchmarku produkcyjnego SLA. Gwarancję usunięcia liniowego kosztu komunikacji dokumentują liczby rund; czasy są pomocnicze. Odrębny wariant po poprawce na tle regresji również zapisano, a do końcowego porównania czasów użyto pomiaru po zakończeniu obciążenia testami.

Trzy próbki na wariant nie eliminują kosztu rozgrzewania EF/JIT i lokalnych wahań. Mediana pojedynczego odczytu dużego tenanta ze stubem wzrosła z 68,553 do 169,765 ms, przy niezmienionych 8 rundach; również dwa małe warianty strony 1 były wolniejsze. Wyniki nie uzasadniają deklaracji przyspieszenia każdego odczytu. Wszystkie warianty stron 50/100 miały niższe mediany w tym pomiarze, a stały budżet komunikacji jest dodatkowo wymuszany automatycznym testem.

**Współbieżność:** trwałe testy potwierdzają spójność korzenia/ceny/RowVersion dla listy i szczegółów wobec piszącego, równoległą zmianę produktu poza stroną, cofnięcie prawa/członkostwa/aktywności tenanta oczekujące do rzeczywistego COMMIT, zwolnienie części Shared po anulowaniu batcha oraz rollback po awarii odczytu. Zachowane próby P11–P14 i pełne wcześniejsze macierze etapów 3F/OPT1 uzupełniają tę weryfikację.

## 8. Testy i rozliczenie regresji

| Zestaw | Punkt odniesienia 6A | Wynik końcowy | Przyrost |
|---|---:|---:|---:|
| .NET bez dokładnego namespace WPF | 4575 | 4626/4626 | +51 |
| GUS offline | 13 | 13/13 | 0 |
| React/Vitest | 932 | 959/959 | +27 |
| Standardowy Playwright | 299 | 322/322 | +23 |
| Rzeczywiste React–API–SQL | 5 | 11/11 | +6 |
| Razem, bez powtórzeń | 5824 | **5931/5931** | +107 |

Nowe trwałe .NET: ProductDmlGuardTests 28, ProductSqlConflictTests 5, ProductReadProtocolTests 18 = **51**. Nowe React: ApiMutationOutcome 16 i ProductMutationOutcome 11 = **27**. Nowe standardowe Playwright: **23** w products-audit-fixes. Nowe rzeczywiste: **6** w products-retry-real. Nie usunięto testów ani nie osłabiono dawnych asercji. Jedyny zmieniony dawny plik testowy to BrowserAuthenticationFixture: opcjonalne dodatkowe interceptory, domyślnie puste, bez zmiany dotychczasowej konfiguracji.

Pełny .NET ma włączone XKSEF_RUN_GUS_QUOTA_SQL_TESTS=1, więc 13 przypadków SQL nie wymaga osobnego zaliczenia zamiast pominięcia. To odrębne przypadki od 13 GUS offline. WPF wykluczono tylko przez FullyQualifiedName!~xKsef.Tests.Wpf.; zachowano jego kod/testy i nierozwiązane problemy.

Dodatkowo: celowane 60/60 przed dwoma dodatkowymi kontrprzykładami R03, finalne DML 28/28 i końcowy kompletny zakres nowych testów backendu 51/51, zachowane SQL probe 21/21, stare UI 6/6 i trzy wiarygodne rzeczywiste próby A01/A02/A04 3/3. Nie doliczamy ich ponownie do regresji ani baseline.

## 9. Przebiegi pośrednie i ograniczenia dowodów

- Pierwszy test HTTP potwierdzał 409, ale jego CommandFailed interceptor nie widział numeru błędu odczytanego później ze strumienia SQL. Przeniesiono obserwację do SaveChangesFailed; cztery warianty potwierdzają rzeczywiste 1205/1222.
- Kolejny przebieg wykrył różnicę reprezentacji decimal 20 i 20.00000000 między odpowiedzią create a ponownym GET. Baseline rollbacku pobierany jest teraz przez GET przed komendą; porównanie całego DTO pozostało ścisłe.
- Poprawiono deklarację nazwanych krotek w nowym teście rankingu po błędzie kompilacji.
- Przegląd wykonawcy ujawnił kontrprzykład zagnieżdżonego aliasu dla bezpośredniego celu DML. Dodano ochronę i dwa nowe testy. Pierwszy pełny .NET przerwano; nie ma zaliczonego końcowego wyniku i nie jest użyty do wyniku końcowego. Finalna pełna regresja ruszyła od początku po zmianie. Zachowano log i identyfikatory zatrzymanego własnego drzewa procesów.
- Kontrola R06 doprecyzowała zachowanie limitów oczekiwania: timeout pojedynczego batcha wynosi 30+10×liczba ID sekund, aby nie skrócić dotychczasowych dziesięciu sekund na każdą blokadę do łącznych 30 sekund. Cztery rzeczywiste, obserwowane w DMV oczekiwania po osiem sekund przechodzą bez błędu i zmiany danych. Po tej zmianie drugi nieukończony pełny .NET również przerwano i ponowiono cały zestaw od początku dla zamrożonej wersji; obu przerwanych prób nie wykorzystano jako wyniku końcowego.
- Dla wspólnego końcowego punktu po wszystkich zmianach backendu ponowiono także pełny React, standardowy Playwright, build frontendu, diagnostykę i licencje, mimo niezmienionych hashy frontendu. Końcowe zestawienie wskazuje nowe pliki `*-complete`, a wcześniejsze zielone przebiegi pozostają dodatkowymi dowodami.
- Build przy nadal uruchomionym własnym API napotkał blokadę apphosta; zatrzymano własny proces i ponowiono build. Wyszukiwanie runnera początkowo zwróciło dwa dotnet.exe — rodzica i VSTest — więc pierwsza ostrożna próba zatrzymania nie wykonała operacji. Po rozróżnieniu rodzica zatrzymano wyłącznie jego potomków.
- Pierwsza selekcja starych rzeczywistych prób użyła grep zakotwiczonego do początku pełnego tytułu i nie znalazła testów. Nie uznano tego za zaliczenie; skorygowana selekcja na kopii z nowymi ścieżkami dowodów dała 3/3. Nie uruchamiano wadliwej dawnej próby triggerowej A03; zastępują ją trwałe testy SQL/HTTP.
- Pomocnicza agregacja JSON raz zatrzymała się na błędnej składni PowerShell; zastąpiono ją zapisanym skryptem Node, który sprawdza kompletność próbek i budżet.
- Pierwsze sprzątanie zakończyło etap imiennych baz, po czym bezpieczny guard odmówił usunięcia keyringu z powodu różnicy krótkiej ścieżki `PMICHA~1` i długiej nazwy użytkownika. Zweryfikowano oba katalogi TEMP i wyznaczono pełny cel pod długim TEMP z wcześniej sprawdzonej nazwy. Następnie zapis manifestu wymagał zastąpienia problematycznej konwersji generycznej listy PowerShell przez ToArray. Końcowy manifest potwierdza brak pięciu własnych baz i keyringu oraz zachowanie obu wcześniejszych baz audytowych; nie przypisuje ostatniemu, weryfikacyjnemu przebiegowi wcześniejszych usunięć.
- Buildy/restore zachowują zastane ostrzeżenia NU1510/NU1902/NU1903 i wcześniejsze ostrzeżenia kompilacji/analyzera. Vite zachowuje ostrzeżenie rozmiaru chunku. Nie aktualizowano zależności w pakiecie.

### Jawna uwaga o pomocniczym obrazie audytowym

Podczas dodatkowego uruchomienia niezmienionej B01 nadpisano `artifacts/audit6a/body-loss.png`, ponieważ test miał stałą ścieżkę zapisu. Pierwotne trace, JSON, error-context i `test-failed-1.png` pozostały zachowane. Nowy obraz zachowano oddzielnie jako `body-loss-after-fix.png`. Pod historyczną nazwą umieszczono identyczną kopię zachowanego pierwotnego zrzutu awarii z poprzedniego audytu. **Nie jest to odzyskanie pierwotnego pomocniczego pliku bajt w bajt.** Źródło kopii i oba SHA-256 podaje `artifacts/stage6a-fixes/screenshot-provenance.json`. Nie ukrywamy tego ograniczenia zachowania pomocniczego artefaktu.

## 10. Pliki, artefakty i stan końcowy

Kod: ProductsController; ProductRepository; ProductWriteGuard; AuthorizationWriteInterceptor; ApiError/ApiClient; ProductClient; ProductsPage; ProductPermissions; nowy useProductDialog. Testy: BrowserAuthenticationFixture oraz siedem nowych plików testowych wskazanych w §8. Dokumentacja: niniejszy raport i aktualizacje bieżącego statusu AGENTS, XKSEF_CONTEXT, analizy i planu etapu 6. Historyczny raport audytu i implementacji pozostają niezmienione.

Artefakty nowych prac: `artifacts/stage6a-fixes/`, manifest wejścia, frozen-code.json, TRX/JSON/logi, pomiary przed/po i Application, pomocniki startu/sprzątania oraz jawne pochodzenie pomocniczego obrazu. Tymczasowe kopie dodatkowych testów archiwizowano poza standardowym testDir. Stan końcowy i sprzątanie: **19 zmienionych śledzonych +38 nieśledzonych =57 plików**, staging pusty. Po sprzątaniu potwierdzono brak 5 imiennie udokumentowanych własnych baz testowych, zatrzymano własny proces API i usunięto własny tymczasowy keyring. Nie usuwano innych baz na podstawie samego prefiksu ani czasu utworzenia. Dla drugiego przerwanego runnera nie odzyskano nazwy bazy — ewentualnego nieprzypisanego pozostałego zasobu nie usuwano. Szczegóły w [manifeście sprzątania](../artifacts/stage6a-fixes/cleanup.json). Bez zmian HEAD/stagingu, commita/push i bazy roboczej. Dwa wcześniejsze zidentyfikowane audytowe DB pozostają zachowane; usuwa się wyłącznie nowe zasoby własne.


### Pełna lista plików zmienionych w tym pakiecie

Lista dotyczy różnicy względem 46 plików wejściowych; wcześniejsza niezakomitowana implementacja 6A pozostaje zachowana.

| Obszar | Pliki |
|---|---|
| API | `xKsef.Api/Controllers/ProductsController.cs` |
| Infrastructure | `xKsef.Infrastructure/Persistance/AuthorizationWriteInterceptor.cs`, `xKsef.Infrastructure/Persistance/ProductWriteGuard.cs`, `xKsef.Infrastructure/Products/ProductRepository.cs` |
| Transport React | `xKsef.Web/src/platform/api/ApiError.ts`, `xKsef.Web/src/platform/api/ApiClient.ts` |
| Katalog React | `xKsef.Web/src/features/products/ProductClient.ts`, `ProductPermissions.tsx`, `ProductsPage.tsx`, nowy `useProductDialog.ts` w tym samym katalogu |
| Testy .NET | `xKsef.Tests/Integration/BrowserAuthenticationFixture.cs` oraz nowe `ProductDmlGuardTests.cs`, `ProductReadProtocolTests.cs`, `ProductSqlConflictTests.cs` w tym samym katalogu |
| Testy React | nowe `xKsef.Web/src/platform/api/ApiMutationOutcome.test.ts`, `xKsef.Web/src/features/products/ProductMutationOutcome.test.ts` |
| Testy przeglądarkowe | nowe `xKsef.Web/tests/e2e/products-audit-fixes.spec.ts`, `xKsef.Web/tests/stage6a/products-retry-real.spec.ts` |
| Dokumentacja | `AGENTS.md`, `docs/XKSEF_CONTEXT.md`, `docs/Stage6ProductCatalogAnalysis.md`, `docs/Stage6ProductCatalogImplementationPlan.md`, nowy `docs/Stage6AAuditFixes20261217.md` |

Łącznie **23 pliki**: 10 produkcyjnych, 8 testowych (7 nowych i jeden helper) i 5 dokumentów. Pełny stan Git i porównanie hashy zawiera [manifest końcowy](../artifacts/stage6a-fixes/final-verification.json). Wszystkie 48 zmienionych/nieśledzonych plików kodu miało niezmienione SHA-256 od zamrożenia wersji do końca regresji. Zastane migracje i snapshot modelu, raport implementacji oraz raport audytu mają te same hashe co na wejściu.

### Dowody końcowe

- [Zbiorcze wyniki i inwentarz 51 nowych przypadków .NET](../artifacts/stage6a-fixes/final-results.json).
- [.NET — końcowy pełny TRX](../xKsef.Tests/TestResults/stage6a-fixes-regression-complete.trx), [log pełnego przebiegu](../artifacts/stage6a-fixes/dotnet-regression-complete.log), [nowe testy backendu 51/51](../xKsef.Tests/TestResults/stage6a-fixes-verification-final.trx).
- [GUS offline TRX](../xKsef.GusBir.ManualTests/TestResults/stage6a-fixes-gus-complete.trx), [React JSON](../artifacts/stage6a-fixes/react-regression-complete.json), [standardowy Playwright JSON](../artifacts/stage6a-fixes/playwright-regression-complete.json).
- [Rzeczywiste produkty 7/7](../artifacts/stage6a-fixes/real-products-complete.json), [rzeczywiste VAT 4/4](../artifacts/stage6a-fixes/real-vat-complete.json).
- [Build rozwiązania](../artifacts/stage6a-fixes/solution-build-complete.log), [TypeScript i build frontendu](../artifacts/stage6a-fixes/web-build-complete.log), [zgodność EF](../artifacts/stage6a-fixes/ef-model-complete.log), [24 migracje w izolowanej bazie](../artifacts/stage6a-fixes/isolated-api-schema.log), [diagnostyka](../artifacts/stage6a-fixes/diagnostics-complete.log), [licencje](../artifacts/stage6a-fixes/licenses-complete.log), [diff --check](../artifacts/stage6a-fixes/diff-check.log).
- R06: [przed](../artifacts/stage6a-fixes/performance/before.json), [po, bez równoległej regresji](../artifacts/stage6a-fixes/performance/after-idle.json), [Application po](../artifacts/stage6a-fixes/performance/application-idle.json), [zestawienie i mediany](../artifacts/stage6a-fixes/performance/comparison.json), [powtarzalny pomocnik](../artifacts/stage6a-fixes/perf/Program.cs).
- Dodatkowe zachowane próby: [SQL 21/21](../artifacts/stage6a-fixes/audit-probe-final/sql-probes.json), [UI 6/6](../artifacts/stage6a-fixes/audit-browser.json), [rzeczywiste 3/3](../artifacts/stage6a-fixes/audit-real-final.json). [Pochodzenie obrazu pomocniczego](../artifacts/stage6a-fixes/screenshot-provenance.json).

Build rozwiązania: 0 błędów, 6 zastanych ostrzeżeń; TypeScript i build Vite poprawne. EF nie wykazuje różnicy wobec migracji. Izolowana baza API miała 24 migracje, w tym zastaną migrację 6A; roboczy formalny stan 23 migracji nie był sprawdzany ani zmieniany. Diagnostyka: 3 pliki, 0 ustaleń. Licencje: 93 zależności lockfile / 16 runtime. git diff --check: kod 0. Nie dodano ani nie zmieniono migracji.

Pierwsze wywołanie końcowych testów VAT zostało zatrzymane przez istniejący guard konfiguracji przed uruchomieniem testów, ponieważ nie przekazano zmiennej z nazwą izolowanej bazy. Po jej jawnym wskazaniu testy sprawdziły proces nasłuchujący i jego rzeczywiste sesje SQL, a pełny zestaw przeszedł 4/4; odmowy konfiguracji nie liczono jako wyniku testów.

Formalny baseline właściciela pozostaje **5760/5760**. Wynik wykonawcy 5931 jest o **171** większy od niego (64 pierwotnego 6A +107 napraw); nie stanowi formalnej zmiany baseline ani odbioru.

**Następny krok: niezależny reaudyt całego pakietu R01–R06 na osobne zlecenie właściciela.** Ustalenia są poprawione implementacyjnie; nie zostały formalnie zamknięte przez niezależny audyt. 6A i etap 6 pozostają bez formalnego odbioru.
