# Formalny odbiór 6C — decyzja właściciela 2026-12-22

Właściciel przyjął [niezależny reaudyt](../artifacts/stage6c-reaudit/Stage6CIndependentReaudit20261222.md) i z datą **2026-12-22 formalnie akceptuje i zamyka pakiet 6C oraz S6C-AUD-R01**. Przyjęto C0–C6, C-F01–C-F12, PLAN6C-R01–R04 i wszystkie dziesięć kryteriów zakończenia w zweryfikowanym zakresie. Reaudyt nie wykazał nowych ustaleń Critical/High/Medium/Low. **Nowy formalny baseline: 6295/6295.** 6A/6B pozostają zamknięte; cały etap 6 pozostaje nieodebrany, 6D/6E nierozpoczęte.

## Zweryfikowana podstawa

Przed zmianami dokumentacji potwierdzono zgodność **1254/1254** reaudytowanych źródeł, **150/150** historycznych plików dowodowych audytu, **158/158** poprawki i **194/194** reaudytu. Brak zmian aplikacji, istniejących testów, kontraktów, modelu, migracji i zależności po zakończeniu reaudytu. Git: master, HEAD `ad5ef7052bb648250234f44e65fe191bacaf8f49`, **14 M / 32 nowe / 0 usunięć**, staging pusty; pełna lista odpowiada stanowi reaudytowanemu, bez obcych nieignorowanych plików. Świeży `git ls-remote --exit-code origin refs/heads/master` potwierdził ten sam rzeczywisty zdalny commit. Próba odczytu w sandboxie bez dostępu do sieci nie powiodła się; odczyt w dozwolonym środowisku potwierdził zgodność. Nie stwierdzono rozbieżności historii.

Dowody odbiorowe: [weryfikacja manifestów](../artifacts/stage6c-acceptance/entry-verification.json), [Git na wejściu](../artifacts/stage6c-acceptance/entry-git.json), [świeży zdalny master](../artifacts/stage6c-acceptance/remote-before.json). Nie powtarzano regresji ani audytu wyłącznie dla dokumentacji. Wynik przyjęto z niezależnego wykonania na identycznych źródłach.

## Historia i formalne zamknięcie S6C-AUD-R01

| Etap | Wynik / decyzja | Dowód |
|---|---|---|
| Implementacja C0–C6, 2026-12-21 | 6271/6271, +132 do formalnych 6139; bez odbioru | [Implementacja](../artifacts/stage6c-implementation/Stage6CImplementation20261221.md) |
| Pierwszy niezależny audyt | 6271/6271 i 25/27 dodatkowych prób; jedno blokujące Medium R01 | [Pierwotne ustalenie](../artifacts/stage6c-audit/Stage6CIndependentAudit20261221.md) |
| Poprawka R01 | Dokładna kontrola zakresu wyniku +1 przed resolve i zastosowaniem; 6295/6295; trwałe red/green | [Poprawka i dowody](../artifacts/stage6c-remediation/Stage6CRemediation20261221.md) |
| Niezależny reaudyt, 2026-12-22 | 6295/6295, 72 dodatkowe przypadki osobno; R01 skutecznie usunięte; 0 nowych ustaleń | [Reaudyt](../artifacts/stage6c-reaudit/Stage6CIndependentReaudit20261222.md) |
| Decyzja właściciela, 2026-12-22 | **R01 formalnie zamknięte; 6C formalnie zaakceptowany i zamknięty** | Niniejszy rejestr |

Przyczyna R01: dokładne dodawanie w ogólnym decimal 96-bit nie kontrolowało węższego zakresu ilości decimal(22,6). Dialog mógł zamknąć się i zastosować niezapisywalną ilość wraz z nową pozycją; backend prawidłowo odmawiał zapisu, zachowując SQL. Poprawka sprawdza dokładny wynik wszystkich zwiększeń przed pierwszym resolve oraz przed applySelection w reducerze. Odmowa zachowuje cały Draft, raw/invalid, snapshoty, receptury, komendy, revision/savedRevision, dialog, zaznaczenie i rozstrzygnięcia. Zwiększenie nie odświeża ceny, VAT ani rabatu. Ostatnie poprawne wejście daje dokładnie `9999999999999999.999999`; pierwsze przekroczenie jest odrzucane bez zaokrąglania. Zachowano null, zero, ujemne i ułamkowe ilości.

Niezależny reaudyt potwierdził czułość niezmienionych 18 testów na zweryfikowanych archiwalnych modułach: 13 zgodnych / 5 niezgodnych przed poprawką, 18/18 po niej. Sprawdził źródła testów osadzone w trace, niezmienione normatywne oczekiwania, oba zamrożenia wykonawcy i uzasadnioną korektę reprezentacji HTTP `1` przy zachowaniu dokładnej asercji SQL `1.000000`. Pierwotnych raportów, źródeł i dowodów nie przepisano. Ich wcześniejsze oceny pozostają historią, zastąpioną aktualną decyzją formalną.

## Zaakceptowany zakres i wymagania

Przyjęto **C0** — kontrakty zachowań/testy, **C1** — klient i wspólny formularz produktu, **C2** — stan/protokół/kopie/raw/saved, **C3** — selektor w wierszu, **C4** — wielokrotny wybór/powtórzenia/porcje, **C5** — produkt z pozycji i niezależny create/LinkCreated, **C6** — integracja, regresja, rzeczywiste SQL i pomiary. A1–A6 i PLAN-R01–R05 pozostają wiążące. Użytkownik wybiera VAT; brak interpretacji prawa pozostaje zasadą nadrzędną.

| Wymaganie | Przyjęte zachowanie |
|---|---|
| C-F01 | Pełnoprawna ręczna pozycja bez niejawnego przypisania produktu |
| C-F02 | Jawny pełny Select w pustej/wypełnionej pozycji i reselect bez pytania o nadpisanie |
| C-F03 | Nowe GUID, ilość 1 i stabilna kolejność nowych pozycji |
| C-F04 | Powtórzenie: zwiększ wskazany cel / nowa pozycja / anuluj; dokładny zakres i atomowa odmowa po R01 |
| C-F05 | Ręczna autonomia i brak odświeżania pozostałych danych przy zwiększeniu |
| C-F06 | Wspólny formularz i niezależny create→LinkCreated bez nadpisania faktury |
| C-F07 | Niezależne zamrożone kopie, kopie kopii i prawidłowe usuwanie zależności |
| C-F08 | Istniejący zapis/GET, SQL i ponowne otwarcie bez niejawnego odświeżenia |
| C-F09 | Aktywność i wersje nowego wyboru, autonomia historycznych snapshotów |
| C-F10 | Aktualne prawa, tenant i kontekst; ręczny dokument bez Products.Read |
| C-F11 | Bariera aktywnego edytora, raw/invalid, fokus, szczegóły i wirtualizacja |
| C-F12 | Ochrona przed starymi odpowiedziami i zachowanie retry/saved |

Przyjęto **PLAN6C-R01** — przegląd i zmiana pełnego zaznaczenia między stronami; **R02** — jeden wspólny dialog wielu powtórzeń z zachowaniem decyzji po odmowie; **R03** — widoczny postęp/cancel i jedno atomowe zastosowanie wszystkich porcji; **R04** — jawny wynik create i ponowienie wyłącznie Link po jego błędzie. Nie otwarto ponownie zamkniętych S6B-AUD-R01/R02.

## Dziesięć kryteriów zakończenia — formalnie przyjęte

| Nr | Przyjęta ocena na podstawie reaudytu |
|---|---|
| 1 | C-F01–C-F12 spełnione w zweryfikowanym zakresie, w tym C-F04 po R01 |
| 2 | Serwerowy resolver, mapowanie i finanse; A1–A6 zachowane |
| 3 | Multiselect, cele, trzy reakcje na powtórzenia, limit 10000 i atomowość po R01 |
| 4 | Jeden formularz, niezależny create/Link i poprawne retry |
| 5 | Aktywny edytor, raw/invalid, automaticEmpty, klawiatura/fokus i wirtualizacja |
| 6 | Guardy kontekstu/intencji i late saved bez utraty nowszej edycji |
| 7 | Gwarancje kopii i grafu 6B R01/R02 zachowane w nowych kontrolkach |
| 8 | Pełna regresja 6295/6295, buildy, rzeczywista persystencja i brak nowych blokad |
| 9 | Pomiary 6C przyjęte z opisanymi ograniczeniami, bez SLA i bez zakończenia 6E |
| 10 | Kompletne raporty/dowody/manifesty i cleanup, zachowane granice zakresu |

Oceny przyjęto wraz z rzeczywistymi granicami dowodów, a nie jako zapewnienie kompletności wszystkich kombinacji lub całego etapu 6.

## Nowy formalny baseline

**6295/6295**, zero błędów, pominięć i flaky w końcowych zestawach niezależnego reaudytu. Poprzednie formalne 6139/6139 jest odtąd historyczne.

| Rozłączny zestaw | Baseline 6B | Przed R01 | Nowy baseline | Do 6B | Do 6271 |
|---|---:|---:|---:|---:|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4771 | 4771 | 4771 | 0 | 0 |
| GUS offline | 13 | 13 | 13 | 0 | 0 |
| React/Vitest | 1002 | 1092 | 1110 | +108 | +18 |
| Standardowy Playwright | 331 | 358 | 362 | +31 | +4 |
| Rzeczywiste React–API–SQL | 22 | 37 | 39 | +17 | +2 |
| **Razem** | **6139** | **6271** | **6295** | **+156** | **+24** |

Całe 362 standardowe przypadki wykonano w jednym pełnym przebiegu, bez retry. Zestaw rzeczywisty: VAT 4 + katalog 13 + 6B 5 + 6C 17 = 39. .NET wyłącza dokładnie `FullyQualifiedName!~xKsef.Tests.Wpf.`, nie cały projekt lub target Windows. Trzynaście quota SQL pozostaje wewnątrz 4771 z istniejącym GusQuota.Sql.runsettings; osobne GUS offline 13 to GusBirLoginOnlySafetyTests. Kod/testy WPF i nierozwiązane problemy pozostają zachowane; wyłączenie nie jest naprawą ani dodatkowym zaliczeniem.

**Nie doliczono 72 dodatkowych przypadków reaudytu**, historycznych 27 prób 6B, 27 prób pierwszego audytu 6C ani powtórzeń red/green/asercji. [Inwentarz regresji](../artifacts/stage6c-reaudit/case-inventory.json), [dodatkowe próby](../artifacts/stage6c-reaudit/additional-cases.json), [manifest źródeł](../artifacts/stage6c-reaudit/source-manifest.json), [manifest dowodów](../artifacts/stage6c-reaudit/evidence-manifest.json).

## Ograniczenia i odziedziczone długi

- Niezależność to osobna sesja audytowa, własny przegląd i próby; nie zewnętrzna niezależność organizacyjna. Użyto tych samych bibliotek/LocalDB i częściowo przejrzanych fixture. Brak instalacji na drugim komputerze i czystego klonu; publikacja źródeł ma osobną kontrolę kompletności.
- Przyjęto jawne próby pośrednie: EPERM, dwa nieudane starty builda MSBuild, błędny końcowy cleanup starego scenariusza i dwie korekty własnych oczekiwań audytora dotyczące reprezentacji liczb. Oryginały, trace i wyniki zachowano. Normatywnych oczekiwań R01 i testów projektu nie osłabiono. Historyczny obserwacyjny test wadliwego klienta nie jest normą po poprawce.
- Dwie rejestracje syntetycznych kont 6B dostały HTTP 429; po zwykłym oknie limitera cały niezmieniony zestaw przeszedł 5/5, bez zmiany limitów/retry. Końcowe wyniki nie usuwają tej historii.
- Nie potwierdzono wszystkich harmonogramów współbieżności i kombinacji maksymalnych pól. Regresja 6A/6B nie stanowi nowego pełnego audytu tych etapów. Brak początkowej pełnej listy baz LocalDB wyklucza deklarację porównania każdej bazy przed/po; własny host/baza/keyring mają potwierdzenie cleanup.
- Pomiary są lokalnymi próbkami przy równoległej regresji. Realne profile 1/100/1000/10000 linii zmieniają jedną istniejącą pozycję; osiem profili Vitest mierzy pełne zastosowanie jednego/różnych produktów. Bulk seed 100 tys. produktów nie dowodzi 100 tys. POST/replay. Heap jest próbką, nie maksimum/alokacjami. Bez SLA, produkcyjnego benchmarku i zakończenia 6E; wcześniejsze ograniczenia R05 pozostają.
- Istniejące ostrzeżenia NU1510/NU1902/NU1903, duży bundle Vite i ostrzeżenia Node pozostają. NuGetAudit=false nie stanowi świeżego audytu podatności; zależności nie zaktualizowano.

**S6B-AUD-R03 pozostaje otwarte Low, nieblokujące, poza zakresem, bez naprawy** (500 zamiast 413 po przekroczeniu body). **OPT1-AUD-R01 i 4C-REAUD-R01 pozostają otwarte nieblokujące; 4B-B pozostaje Deferred.** Nierozwiązanych problemów WPF nie naprawiono. Odbiór 6C nie zamyka tych długów.

Limity i decyzje bez zmian: decimal(22,6), maksimum 10000 pozycji, resolve 200/4000000 B, produkt 256000 B, create/PUT/save-and-approve 8000000 B, konteksty 2000, kroki 32, receptury 10000. Nie wykonano migracji ani operacji na bazie roboczej/produkcyjnej i live KSeF/GUS. Nie zmieniano aplikacji, kodu wykonywalnego ani asercji testów, kontraktów, zależności i limitów. Jedyny wyjątek formatowania helpera opisano poniżej.

## Dokumentacja, publikacja i przechowanie dowodów

Zaktualizowano AGENTS.md, XKSEF_CONTEXT.md, Stage6Acceptance.md, Stage6ProductCatalogImplementationPlan.md, Stage6ProductCatalogAnalysis.md i Stage6CImplementationPreparation.md oraz dodano niniejszy raport. Historyczne decyzje i raporty pozostają zachowane. Zamierzone różnice względem manifestu reaudytu obejmują sześć dokumentów, nowy rejestr odbioru oraz wyłącznie zatwierdzone formatowanie helpera opisane poniżej; nie przepisuje się wstecz historycznych manifestów.

### Jednorazowy wyjątek właściciela — końcowa pusta linia helpera

Po przygotowaniu stagingu `git diff --cached --check` ujawnił nadmiarową pustą linię na końcu `xKsef.Web/tests/fixtures/productInvoiceApi.ts:47`. Wcześniejszy `git diff --check` nie obejmował tego nowego, nieśledzonego pliku. Helper był nadal bajtowo identyczny z reaudytowanym źródłem (SHA-256 `23953c3f7913def73350f40cc247057d93d6cc9da607f35d736eb8e2587036ea`). Commit i push wstrzymano.

Właściciel udzielił następnie **jednorazowej, ściśle ograniczonej zgody na usunięcie wyłącznie wskazanej pustej linii**, zgodnie z [proposed-eof-fix.patch](../artifacts/stage6c-acceptance/proposed-eof-fix.patch), i polecił dokończyć jeden commit oraz zwykły push. Zachowano końcowy znak nowej linii; nie zmieniono instrukcji, asercji, importów ani zachowania helpera. Różnicę weryfikuje przywrócenie jednego bajtu LF i porównanie SHA-256 z historycznym manifestem. Dowód: [eof-exception-verification.json](../artifacts/stage6c-acceptance/eof-exception-verification.json).

To jawny wyjątek formatowania, nie dodatkowa poprawka aplikacji lub ponowny audyt. Historyczne manifesty i dowody zachowano bez zmian, a formalny baseline nadal wynosi **6295/6295**. Zgodnie z decyzją właściciela nie powtarza się pełnej regresji ani reaudytu dla tej wyłącznie formatowej korekty. Po korekcie wymagane są ponowna kontrola pełnego stagingu i `git diff --cached --check`.

Właściciel zlecił jeden commit kompletnej zaakceptowanej implementacji 6C, R01, trwałych testów i dokumentacji, z komunikatem `Complete and formally accept Stage 6C product catalog selection`, a następnie zwykły push do origin/master bez force. Końcowy wykaz stagingu, kontrole publikacji, hash commita, wynik push i świeża zgodność referencji są zapisywane w `artifacts/stage6c-acceptance/` oraz przekazywane w podsumowaniu wykonania; raport nie zawiera własnego samoodnoszącego hasha commita.

Surowe artefakty implementacji/audytu/poprawki/reaudytu pozostają lokalne i ignorowane, bez usuwania oraz bez dodawania logów, baz, keyringów i plików tymczasowych do Git. Do ich archiwizacji trzeba zachować istniejące katalogi poza samym klonem repozytorium. Trwałe źródła, fixture i pomocniki mają znaleźć się w commicie; dotychczasowy śledzony `artifacts/stage6b-implementation/measure-react-transport.mjs` pozostaje zachowany.

## Jednoznaczny punkt wznowienia

**6A, 6B i 6C formalnie zamknięte. S6C-AUD-R01 formalnie zamknięte 2026-12-22. Cały etap 6 nieodebrany.** Następny punkt: **6D — przygotowanie szczegółowego planu wykonawczego odświeżania danych produktów na fakturze oraz obsługi zmiany waluty.** Status 6D i 6E: **nierozpoczęte**. W tej sesji nie rozpoczyna się ich analizy, przygotowania ani implementacji. Praca po odbiorze i zleconym commicie/push zostaje zatrzymana; oczekiwanie na kolejną decyzję właściciela.
