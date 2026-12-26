# Niezależny reaudyt 6D po poprawkach — 2026-12-23

**Rekomendacja: zaakceptować 6D z jawnym pozostawieniem otwartego, nieblokującego S6D-REAUD-R01 Low.** Usunięcie przyczyn S6D-AUD-R01 i S6D-AUD-R02 potwierdzono niezależnie; rekomenduję ich zamknięcie decyzją właściciela. REM-O01 odtworzono i powiązano z utratą aktywacji przy przebudowie przycisku. Pozostaje rzeczywistym, nienaprawionym problemem interakcji, opisanym jako **S6D-REAUD-R01 Low, nieblokujące**. Nie utożsamiam tego z utratą nazwy.

Obowiązkowa regresja: **6472/6472, 0 błędów i pominięć w końcowych zestawach**. Proponowany zestaw **6472/6472: potwierdzony jako kandydat do formalnego odbioru**, formalny baseline nadal **6295/6295**. Dodatkowe próby są rozliczone osobno, łącznie z niepowodzeniami i kontrolami negatywnymi. Raport nie jest formalną akceptacją 6D ani zamknięciem ustaleń przez właściciela. 6A–6C pozostają zamknięte, 6E nierozpoczęte.

## 1. Zakres, niezależność i stan wejściowy

Reaudyt wykonano w odrębnej sesji od implementacji i poprawek: własna ocena kodu, weryfikacja historycznych artefaktów, odtworzenia, nowe próby oraz pełna regresja. To niezależność sesji i oceny; nie poświadczenie niezależności organizacyjnej zewnętrznej firmy. Użyto tego samego komputera, LocalDB, Chromium i przejrzanych fixture projektu. Wyniki wykonawcy nie zostały przedstawione jako nowe wykonania audytora.

Dokumenty wejściowe: [implementacja 6D](../artifacts/stage6d-implementation/Stage6DImplementation20261222.md), [pierwotny audyt](Stage6DIndependentAudit20261222.md), [poprawki](Stage6DRemediation20261223.md). Uwzględniono [kontekst](XKSEF_CONTEXT.md), AGENTS.md, [plan produktów](Stage6ProductCatalogImplementationPlan.md), [szczegółowy kontrakt 6D](Stage6DImplementationPreparation.md), A1–A6 i formalne odbiory 6A–6C.

HEAD: `4c70b60876508f112da557c39e58d79883213732`. Reaudyt dotyczy zastanego niezacommitowanego 6D i pakietu poprawek. Utrwalono [manifest wejściowy 1274 plików](../artifacts/stage6d-reaudit/entry-manifest.json) i [stan Git](../artifacts/stage6d-reaudit/git-entry.txt). Nie zmieniano implementacji, istniejących testów, kontraktów, migracji, zależności, danych roboczych ani formalnych rejestrów statusu.

Zgodność na wejściu:

| Zbiór | Zgodne pliki |
|---|---:|
| Źródła i dokumentacja po poprawkach | 1274/1274 |
| Historyczne dowody implementacji | 3764/3764 |
| Historyczne dowody pierwszego audytu | 421/421 |
| Historyczne dowody poprawek | 435/435 |

[Kontrola historycznych manifestów](../artifacts/stage6d-reaudit/entry-historical-verification.json) potwierdza integralność bajtów, nie sama w sobie prawdziwość wniosków raportów. Wnioski oceniono oddzielnie. Przebiegi i porządki zakończono 2026-12-23T13:05:32.796Z.

## 2. Metoda i zakres skutków ubocznych

1. Porównano wszystkie 11 plików pakietu z jego manifestem wejściowym; cztery zmienione moduły implementacji przejrzano w pełnym kontekście wywołań, nie tylko jako diff.
2. Prześledzono input capture/bubble, proxy edytora, `touchLine`, automatyczne wiersze, `valueSetter`, szczegóły, editorBarrier i zapis. Sprawdzono także natywne edytory liczb/tekstu, datę, selecty VAT/typu ceny/rabatu oraz kontrolowane pola szczegółów.
3. Prześledzono request-local baseline, walidację odpowiedzi, niezależną kontrolę apply, atomowość reducera, maski/raw/invalid, kontrolę sesji/wersji/revision, częściowy Refresh, walutę i kanonizację przy zapisie.
4. Powtórzono pierwotne 81 rejestracji, zachowując ich znaczenie; historyczny wadliwy etap obserwacyjny AUD-U-WIRE dostosowano do prawidłowej wczesnej odmowy. Oryginały pozostały nienaruszone.
5. Zbudowano osobną referencję sprzed poprawek, wykonano własne red/green i nowe próby wartości/pochodzenia, atomowej odmowy, aktywnego edytora i sekwencji Refresh–waluta–zapis–GET–SQL.
6. REM-O01 badano przez historyczne trace/network, pasywny rejestrator zdarzeń w naturalnych seriach CPU1/CPU4 oraz kontrolowane dostarczenie poprawnej odpowiedzi preview w trakcie gestu myszy. Nie zwiększano timeoutów aplikacji ani istniejących testów.
7. Uruchomiono pełną regresję z dokładnym wyłączeniem `xKsef.Tests.Wpf.`, a nie całego projektu Windows. GUS wyłącznie offline. Wszystkie zestawy przeglądarkowe mają retries=0.

Nie ograniczano oceny do dwóch ustaleń: pierwotne próby obejmują 201 linii i błąd drugiej porcji, cancel/late response, brak ceny, cztery metody VAT i literalne sumy, prawa/tenanty, brak DML przy compare. Pełne zestawy zachowują Select, LinkCreated, kopie/receptury, +1/S6C-AUD-R01, replay, finanse i limity. Profile 6D wykonują pełne operacje do 10000 linii na kartotece 100000 produktów; nie są rozpoczęciem przekrojowego etapu 6E.

## 3. S6D-AUD-R01 Medium — utrata ręcznie wpisanej nazwy

**Ocena: przyczyna usunięta; rekomendowane zamknięcie ustalenia.**

### Przyczyna i charakter poprawki

Wersja przed poprawką synchronicznie dispatchowała `touchLine` w `onInputCapture`, zanim kontrolowany `ProductLineEditor.onChange` opublikował nową wartość do proxy AG Grid. `touchLine` tworzyło nowy stan również dla ręcznego i już oznaczonego wiersza. Nowy stan uruchamiał obliczenia oraz tworzenie nowych definicji kolumn i funkcji `valueGetter`. Odświeżenie aktywnego edytora mogło zatem odczytać z proxy poprzednią wartość i wpisać ją do DOM przed obsługą zmiany użytkownika.

Poprawka usuwa tę kolejność: kontrolowany edytor publikuje wartość przed `onChange` kontenera; natywny input oznacza wiersz w microtask po swoim zdarzeniu, z wcześniej przechwyconym LineId. Reducer zwraca ten sam obiekt, jeżeli wiersza nie ma już w `automaticEmpty`. Pierwszy niepusty wpis nadal chroni automatyczny wiersz przed usunięciem.

To naprawa przyczyny, a nie odtwarzanie wartości po utracie. Nie dodano fallbacku, podstawiania nazwy produktu, rekonstrukcji z DOM ani zastępowania świadomej pustki. ProductDialog i `productFromLine` odczytują rzeczywiście zatwierdzoną pozycję. Zmiana nie ingeruje w obliczenia, HTTP ani zapis backendu.

### Niezależna kontrola red/green

Cztery pliki referencji `LineGrid.tsx`, `formState.ts`, `productSelection.ts`, `productRefresh.ts` są bajtowo zgodne z manifestem wejściowym do poprawek. Skopiowano pozostały frontend, zbudowano odrębną referencję w katalogu reaudytu i skierowano do niej wyłącznie przeglądarkę testową. Bieżących źródeł nie podmieniano. [Weryfikacja pochodzenia referencji i osi czasu REM](../artifacts/stage6d-reaudit/red-green-and-rem-review.json).

- [Własna referencja sprzed poprawek](../artifacts/stage6d-reaudit/before-control.json): oba wymuszone przypadki niezgodne — nowa nazwa wraca do pustki, istniejąca do `Pierwsza`.
- [Kontrola starego odbiorowego 6C](../artifacts/stage6d-reaudit/genealogy-control.json): te same dwa oczekiwane wyniki negatywne. Dowodzi obecności mechanizmu przed 6D, nie zmienia odbioru 6C.
- Bieżący standardowy zestaw zawiera oba wymuszone przypadki oraz cztery pola natywne, świadomą pustkę i Escape: 8/8 w jednym pełnym przebiegu 383/383, bez ponowień runnera.
- Własne próby aktywnego wpisu bez Enter przed zapisem, compare i walutą przeszły 3/3; kontrola natywnego automatycznego wiersza i późniejszego wyczyszczenia jednostki przeszła.

Harness wymusza publikację kolumn w callbacku oznaczającym edycję i udostępnia istniejące `flushSync` w odpowiedzi zasobu dla testu. Nie wpisuje pustej/starej nazwy, nie podmienia `onValueChange` ani resolvera. Wymaga znalezienia instrumentacji i wykonania callbacku. Jest wiarygodnym dowodem możliwej kolejności, ale zależy od wewnętrznych właściwości React/AG Grid i wzorca builda. Sam nie dowodzi częstości naturalnej awarii. Historyczny `red11` 0/2 i `green` 2/2 oceniono razem ze śladami proxy; wcześniejsze błędy eksperymentalnych harnessów nie zostały uznane za odtworzenia produktu.

### Oba historyczne przepływy i pozostałe pola

AUD-N02 CPU1 i CPU4 wykonano ponownie: **20/20 pełnych sekwencji każdej serii**, wraz z prefill, utworzeniem produktu, LinkCreated, zapisem i SQL. To obejmuje dawną sekwencję 20 z utratą nazwy. Drugi historyczny przepływ z rejestratorem settera, do 40 sekwencji: **`current6d` 40/40 poprawnych prefilli, także dawna dziewiąta sekwencja; `reference6c` 40/40 w zwykłym harmonogramie. [Raport 2/2](../artifacts/stage6d-reaudit/audit-name-diagnostic.json). Zwykłe dodatnie wykonania starej wersji nie podważają jej wymuszonych kontroli negatywnych**. Nie ukryto odrębnych problemów otwierania szczegółów pod hasłem „nazwa naprawiona”.

Kontrolowane pola szczegółów aktualizują wartość w swoim `onChange`; natywne inputy AG Grid przyjmują zdarzenie przy elemencie przed handlerem kontenera; selecty nie podlegają `editedLine`, które wymaga HTMLInputElement. `valueSetter` zatwierdza wartość przez istniejący reducer. Kolejkowany `touchLine` dla nieistniejącego/already touched ID jest no-op. Nie wykazano analogicznej utraty ręcznej wartości po poprawce.

Dowody obejmują dokładne teksty ilości/ceny/rabatu, jednostkę, sześć pól szczegółów i procedurę, pustkę/Escape, automatyczny wiersz, aktywne bariery oraz istniejącą regresję daty/VAT/Net–Gross/fokusu. [REM-X01/02 2/2](../artifacts/stage6d-reaudit/manual-fields.json). Własny łańcuch szczegóły → Name Refresh → EUR Price → zapis/GET/SQL: **1/1; wzmocnione powtórzenie nie zwiększa liczby rejestracji. [Formularz i GET](../artifacts/stage6d-reaudit/chain-sql-final.json), [niezależny obraz SQL przed/po](../artifacts/stage6d-reaudit/chain-before-after-sql.json), [literalna kontrola SQL](../artifacts/stage6d-reaudit/chain-sql-verification.json)**. Zakres nie jest dowodem dla każdego możliwego harmonogramu zdarzeń lub metody wprowadzania tekstu.

## 4. S6D-AUD-R02 Low — niewybrane grupy snapshotu

**Ocena: przyczyna usunięta; rekomendowane zamknięcie ustalenia.**

Przed poprawką walidacja sprawdzała strukturę i maskę, a apply kopiowało całe `productSourceSnapshot`. Niespójna odpowiedź Name-only mogła zmienić cenowy baseline mimo zachowania ręcznej ceny. W pierwszym audycie nie wykazano generowania takiej odpowiedzi przez prawidłowy backend.

Po poprawce `selectionRequest` przechowuje sklonowany baseline w prywatnym WeakMap dla konkretnego obiektu żądania. Baseline nie trafia do JSON HTTP, nie jest globalnym cache produktów i nie zmienia kontraktu serwera. Każda porcja i ponowne żądanie VAT otrzymują własną korelację. Równoległe żądania tej samej linii nie współdzielą mutowalnego obrazu.

`readSelectionResponse` odrzuca zmienione niewybrane grupy wraz z ich wersją i zagnieżdżonym pochodzeniem. `applyRefresh` niezależnie porównuje je z bieżącym snapshotem, zaczyna od jego kopii i wymienia wyłącznie grupy z maski. Vat+Exemption pozostają atomowe. Normalizacja porządkuje klucze i uznaje brak/null opcjonalnego pola za równoważne; obowiązkowe nullable właściwości nadal muszą przejść `readSnapshot`. Nie ignoruje zmienionych wartości, pochodzenia ani SourceVersion.

Weryfikacja:

- Wszystkie 31 niepustych masek pięciu atomowych grup UI; sześć niezależnych zmian wersji, przypadek Price.Amount=999, zamrożenie i rozdzielenie żądań.
- Własne sześć zmian **wartości** niewybranych grup, w tym origin VAT/podstawy; odmowa zarówno wire, jak i apply, bez mutacji wejścia.
- Inna kolejność kluczy i brak opcjonalnego currencyReference, niezależność zwracanych kopii od obu wejść, nieznany obiekt żądania, zmiana bieżącego baseline po poprawnym wire, zła druga linia po poprawnej pierwszej.
- Odmowa reducera zachowuje dokładnie ten sam cały FormState, w tym raw/invalid i productOperation. Niespójność ceny przy zmianie waluty nie czyści kursu ani rabatu kwotowego.
- Sześć istniejących rzeczywistych przypadków: **6/6 w końcowym [pełnym 6D 28/28](../artifacts/stage6d-reaudit/real-stage6d-final.json)**. Pięć atomowych grup kontroluje pełne niewybrane obiekty w formularzu, save i GET, a w SQL pełne niewybrane grupy w domenowej reprezentacji PascalCase, ich wersje i reopen. Szósty podstawia niespójną odpowiedź prawdziwego resolvera i wymaga odmowy z zachowaniem wyboru, formularza i SQL.

[Własne funkcje: 16/16](../artifacts/stage6d-reaudit/independent-unit.json); obejmują też trzy kontrole touchLine. Te same oczekiwania na zachowanych modułach sprzed poprawki dały [1 zgodne/16](../artifacts/stage6d-reaudit/independent-unit-before.json). Nie oznacza to 15 odrębnych defektów: wiele asercji bada ten sam brak ochrony/normalizacji/idempotencji. Red wykonawcy 31/38 i green są spójne z nowym niezależnym dowodem.

Asercje niewybranych grup w sześciu testach SQL są istotne i kompletne dla ich wybranych danych. Część oczekiwań wybranej grupy pochodzi ze stanu formularza, więc nie jest niezależnym oracle mapowania tej grupy; uzupełniają ją istniejące testy 6D i własny łańcuch z literalnymi wartościami. Macierz 31 masek nie wyczerpuje kombinacji wszystkich zagnieżdżonych wartości/proweniencji.

## 5. REM-O01 i nowe S6D-REAUD-R01 Low

### Fakty historyczne

W pierwotnej serii poprawek CPU4 indeks 13 zakończył się timeoutem oczekiwania na „Zapisz jako produkt”. Nazwa w zatwierdzonej komórce była poprawna. Trace rejestruje udaną akcję kliknięcia „Szczegóły”, a potem zamknięty panel. Ostatnie żądanie preview zwróciło 200 w około 14 ms, w pobliżu tej akcji. Nie ma dowodu 10-sekundowego oczekiwania aplikacji na backend, błędu nazwy, SQL, 404 ani limitera. Historyczny trace nie rejestrował tożsamości elementów dla każdego zdarzenia myszy.

### Własne odtworzenia i wyjaśnienie

W naturalnej serii CPU4 nr 1 awaria wystąpiła **w czwartej próbie, indeks 3**, po trzech pełnych poprawnych sekwencjach. Zachowano `Nowa lokalna pozycja`; pierwsza aktywacja szczegółów nie zadziałała, panelCount=0. Pasywny rejestrator, bez zmieniania zdarzeń, zapisał:

| Czas performance.now [ms] | Zdarzenie | Cel |
|---:|---|---|
| 4509,0 | pointerdown | przycisk Szczegóły, ID 2 |
| 4562,2 | mousedown | DIV tej samej linii, bez przycisku |
| 4591,0 | pointerup | nowy przycisk Szczegóły, ID 5 |
| 4591,6 | mouseup | nowy przycisk ID 5 |
| — | click | brak |

Ponowny pojedynczy click otworzył ten sam panel. [Pełny zapis tej serii](../artifacts/stage6d-reaudit/natural-rem-1-cpu4.json), [trace](../artifacts/stage6d-reaudit/independent-real-results/independent-real-RE-REM-na-da242-s-1-CPU4-twenty-repetitions/trace.zip). Wynik negatywny pozostał negatywny mimo diagnostycznej próby odzyskania panelu.

Oddzielna kontrolowana próba opóźnia **prawidłową** odpowiedź preview, rozpoczyna gest na widocznym przycisku, dostarcza odpowiedź, a po 150 ms puszcza mysz. Rejestrator potwierdza odłączenie starego przycisku, nowe cele pointerup/mouseup i brak click. Drugie kliknięcie otwiera panel, ręczna nazwa pozostaje, brak zapisów. [Bieżąca wersja](../artifacts/stage6d-reaudit/independent-ui-final.json), [zdarzenia](../artifacts/stage6d-reaudit/pointer-preview.json). Ten sam eksperyment [sprzed poprawek](../artifacts/stage6d-reaudit/pointer-before.json) odtwarza tę samą klasę awarii.

Kod wyjaśnia mechanizm: `useCalculation` publikuje asynchroniczny wynik preview, `LineGrid` przelicza definicje kolumn zależne m.in. od results i tworzy nową funkcję rendererów przycisków. Wymiana elementu pomiędzy zdarzeniami wskaźnika gubi aktywację. Poprawki inputu/snapshotu nie stabilizują tych rendererów i nie zmieniają `details`/`setExpanded`.

**Rozróżnienie:** to defekt aplikacyjnej interakcji i synchronizacji renderowania z gestem użytkownika. Sam brak oczekiwania testu na „ustabilizowanie obliczeń” nie wyjaśnia go jako błędu testu: użytkownik może nacisnąć aktywny przycisk w czasie odpowiedzi preview. Chromium/CPU4 i równoległe testy mogą zwiększać okno czasowe, lecz nie są dowodem wyłącznej przyczyny środowiskowej. Timeout jest skutkiem niedostarczonego click; wydłużenie oczekiwania na nieotwarty panel nie usuwa przyczyny.

**Granica ustalenia:** wykazano mechanizm i naturalne odtworzenie o tym samym objawie. Nie zarejestrowano profilera React w historycznym zdarzeniu; dokładne przypisanie jego konkretnego renderu do jednej odpowiedzi preview pozostaje hipotezą. Nie deklaruję rekonstrukcji każdego szczegółu dawnego harmonogramu. Mechanizm istnieje również przed poprawkami; nie zmierzono zmiany jego częstości wskutek pakietu.

### Powtórzenia i ryzyko

| Seria / kontrola | Wykonano | Wynik |
|---|---:|---|
| Pierwotne AUD-N02 CPU1 | 20 pełnych | 20 poprawnych |
| Pierwotne AUD-N02 CPU4 | 20 pełnych | 20 poprawnych |
| Nowa seria 1 CPU4 | 4 z planowanych 20 | 3 pełne poprawne, indeks 3: utracony click; retry otwiera panel |
| Nowa seria 2 CPU4 | 16 z planowanych 20 | 15 pełnych poprawnych, indeks 15: ten sam defekt i odzyskanie panelu |
| Nowa seria 3 CPU1 | 20 pełnych | 20 poprawnych |
| AUD-NDIAG current6d | 40 prefilli | 40 poprawnych; bez pełnego create/Link/save produktu w tej pętli |
| Kontrolowane preview podczas gestu, bieżący kod | 2 wykonania tej samej próby | 2 razy utrata pierwszej aktywacji; w uzupełnionym wykonaniu potwierdzone odzyskanie i zachowanie danych |
| Ta sama kontrola sprzed poprawek | 1 | Utrata aktywacji odtworzona |

W naturalnych własnych seriach było łącznie 38 pełnych poprawnych sekwencji i 2 nieudane aktywacje, przy poprawnej nazwie w obu awariach. [Druga seria CPU4](../artifacts/stage6d-reaudit/natural-rem-2-cpu4.json), [CPU1](../artifacts/stage6d-reaudit/natural-rem-3-cpu1.json), [wynik wszystkich czterech własnych testów real](../artifacts/stage6d-reaudit/independent-real.json). Żadnego z dwóch błędów nie zastąpiono dodatnim ponowieniem.

Próby uruchomiono na lokalnym Windows/LocalDB, jednym workerze na zestaw, z CPU throttling 1 lub 4, bez zwiększania actionTimeout=10 s. Pierwsze serie nakładały się na .NET i standardowy Playwright; późniejsze warunki podaje [podsumowanie](../artifacts/stage6d-reaudit/results-summary.json). Pętle kończą się na pierwszym błędzie, dlatego wykonanej liczby nie zastąpiono planowanym 20 i nie wyliczano pozornej częstości produkcyjnej.

**S6D-REAUD-R01, Low, nieblokujące:** utrata pojedynczej aktywacji panelu po przebudowie elementu. Nie wykazano utraty danych, nieprawidłowego zapisu, obejścia uprawnień, naruszenia obliczeń ani braku możliwości wykonania operacji po ponownym kliknięciu. Ryzyko: frustracja użytkownika i niestabilność automatyzacji interakcji; może dotyczyć także innych przycisków tego renderera. Nie rozszerzam dowodu na nieprzetestowane akcje usuwania/duplikowania.

**REM-O01 nie powinno blokować formalnej akceptacji 6D.** Powinno pozostać jawnym otwartym Low do decyzji właściciela, wraz z dowodami i warunkiem przyszłej naprawy stabilności aktywnego elementu. Nie jest naprawione ani zamknięte pozytywnymi ponowieniami. To oddzielna ocena ryzyka po wyjaśnieniu mechanizmu, nie przemianowanie utraty danych Medium na Low.

## 6. Pełna obowiązkowa regresja i baseline

| Zestaw | Formalny 6295 | Implementacja 6416 | Po poprawkach / reaudyt | Dowód reaudytora |
|---|---:|---:|---:|---|
| .NET bez dokładnego namespace WPF | 4771 | 4786 | **4786/4786** | [TRX](../artifacts/stage6d-reaudit/dotnet/regression.trx) |
| GUS offline | 13 | 13 | **13/13** | [TRX](../artifacts/stage6d-reaudit/gus/offline.trx) |
| React/Vitest | 1110 | 1181 | **1223/1223** | [JSON](../artifacts/stage6d-reaudit/react.json) |
| Standardowy Playwright | 362 | 375 | **383/383** | [Jeden pełny przebieg](../artifacts/stage6d-reaudit/playwright-standard-full.json) |
| Rzeczywiste React–API–SQL | 39 | 61 | **67/67** | Rozłączne konfiguracje niżej |
| **Razem** | **6295** | **6416** | **6472/6472** | **+56 / +177** |

Real: [VAT 4/4](../artifacts/stage6d-reaudit/real-vat.json), [6A 13/13](../artifacts/stage6d-reaudit/real-products.json), [6B 5/5](../artifacts/stage6d-reaudit/real-sources.json), [6C 17/17](../artifacts/stage6d-reaudit/real-stage6c.json), [6D 28/28](../artifacts/stage6d-reaudit/real-stage6d-final.json).

Końcowe raporty mają 0 skipped/flaky i po jednej próbie na rejestrację, retries=0. Standardowy Playwright: 18,0 min; .NET: 32 min 9 s. Pierwsze błędnie uruchomione real 6D **19 passed / 2 failed / 7 nieuruchomionych** zachowano w [osobnym raporcie](../artifacts/stage6d-reaudit/real-stage6d.json); końcowe pełne 28/28 nie usuwa tego błędu uruchomienia z historii. Nie był to timeout ani osłabiona asercja produktu.

Osiem profili daje 16 pomiarów, a nie 16 dodatkowych rejestracji. [Pełne M02/M03](../artifacts/stage6d-reaudit/profiles/artifacts/stage6d-implementation/M02-M03-profiles.json): maksymalnie 27 wierszy DOM, compare 2980 ms, Refresh 6897 ms, zapis 12822 ms; największe żądanie zapisu 6245313 B. Te końcowe profile wykonano po zakończeniu pozostałych dużych zestawów, bez deklaracji izolacji całego komputera. To lokalne wyniki z kontrolą wszystkich linii SQL i zachowaniem limitów, bez SLA.

Zestawy są rozłączne. WPF wyłączono dokładnym filtrem `FullyQualifiedName!~xKsef.Tests.Wpf.`, pozostawiając współdzielone Domain/Application/Infrastructure/API/SQL/bezpieczeństwo i projekt targetujący Windows. Nie uruchomiono live KSeF/GUS ani testów pracujących na roboczej bazie.

[Inwentarz wykonań](../artifacts/stage6d-reaudit/official-cases.json) i [uzgodnienie](../artifacts/stage6d-reaudit/results-summary.json) potwierdzają wszystkie 6472 rejestracje po poprawkach oraz zachowanie wszystkich 6295 formalnego baseline. Porównano wielozbiory nazw z krotnością, dekodując encje XML i używając tytułów przypadków Playwright. Nie deduplikowano parametryzacji. Źródła starych testów pozostały bajtowo niezmienione. Przyrost wobec 6416 wynosi dokładnie React +42, standardowy UI +8 i real +6; wobec 6295: .NET +15, React +113, UI +21, real +28. Próby dodatkowe i powtórzenia nie zwiększają kandydata 6472.

Build .NET i TypeScript/Vite, diagnostyka projektu React, [licencje 93 lockfile/16 runtime](../artifacts/stage6d-reaudit/licenses.log) i [brak różnicy modelu EF](../artifacts/stage6d-reaudit/ef-model.log) poprawne. Zachowane 25 migracji zastosowano jedynie na własnych bazach syntetycznych. Istniejące ostrzeżenia kompilatora/NuGet/Vite/Node pozostają, bez deklaracji ich naprawy ani nowego audytu zależności.

## 7. Próby dodatkowe i jakość +56

| Rozłączna grupa dodatkowa | Zgodne / wykonane | Uwagi |
|---|---:|---|
| Pierwotne czyste próby audytu | 64/64 | W tym AUD-U-WIRE wymagające teraz odmowy |
| Pierwotne UI | 6/6 | Te same asercje |
| Pierwotne real | 9/9 | CPU1/CPU4 po 20 pełnych sekwencji |
| Pierwotna diagnostyka nazwy | 2/2 | Po 40 zwykłych sekwencji current6d/reference6c |
| **Powtórzone pierwotne razem** | **81/81** | Poza proponowanym baseline |
| Nowe własne funkcje | 16/16 | Wartości/proweniencja, kopie, korelacja, atomowa odmowa i touchLine |
| Nowe własne UI | 4/5 | 1 niezgodny: utrata aktywacji przy kontrolowanym preview |
| Nowe własne real | 2/4 | 2 niezgodne naturalne serie CPU4; CPU1 i łańcuch operacji zgodne |
| **Nowe własne razem** | **22/25** | Wszystkie 3 niezgodne wykonania dotyczą S6D-REAUD-R01 Low |

Nie sumowano wierszy podsumowań ponownie. Dodatkowe powtórzenie REM-X01/02 ma 2/2 i jest osobno od 81 oraz 25. Poza nimi pozostają oczekiwane negatywne kontrole: dwa przypadki na referencji sprzed poprawek, dwa na starym 6C, jeden preview-pointer sprzed poprawek oraz red tych samych 16 funkcji. Nie są dodatnimi wykonaniami kandydata baseline. [Wyniki i przypadki](../artifacts/stage6d-reaudit/results-summary.json) zachowują statusy ujemne.

Pierwotne 81 zachowuje 31 masek, 24 literalne kombinacje finansowe, decimal/raw, sześć kontrolek, dziewięć rzeczywistych scenariuszy i dwie diagnostyki nazwy. W kopii AUD-U-WIRE usunięto tylko bezwarunkowy odczyt błędnej odpowiedzi przed `assert.throws`; pozostawiono wymaganą odmowę i dodano niezależną odmowę apply. Własne skrypty zapisują dowody w nowym katalogu. Zmienione względne ścieżki/config/output nie zmieniają znaczenia prób.

Nowe trwałe **+56 = 42 React + 8 standardowy UI + 6 real** są zasadne. Zwiększenie jest liczbą rejestracji, a nie 56 odrębnych funkcji biznesowych:

| Plik dodany w poprawkach | Ocena |
|---|---|
| productRefreshRemediation.test.ts — 42 | Istotne negatywne kontrole wersji/999 i request correlation, 31 masek, idempotencja. W maskach dominują wersje i kształt, dlatego uzupełniono własne zmiany zagnieżdżonych wartości i atomową odmowę |
| stage6d-remediation.spec.ts — 8 | Dwa wymuszone harmonogramy ujawniają wcześniejszą lukę; cztery pola i save, pustka/Escape zabezpieczają brak maskowania. Instrumentacja zależy od internals, lecz jawnie wymaga ich dostępności |
| tests/stage6d/remediation.spec.ts — 6 | Pełne niewybrane grupy formularz–save–GET–SQL/reopen oraz odmowa niespójnego resolvera. Nie zastępują niezależnych oczekiwań mapowania wybranej grupy |

Nie zmieniono żadnego zastanego pliku testowego w pakiecie poprawek. Nie dodano skip/only ani nie osłabiono starych asercji. Brak trwałego testu utraty aktywacji przycisku to ujawniona luka pokrycia REM-O01; zielone 6472 nie przeczy temu defektowi.

## 8. Zakres zmian i zachowanie decyzji 6A–6D

[Kontrola zakresu](../artifacts/stage6d-reaudit/scope-verification.json): dokładnie **7 zmienionych + 4 nowe** pliki pakietu, pozostałe **1263 z 1270** wejściowych zachowane bajtowo.

| Pliki | Ocena |
|---|---|
| LineGrid.tsx, formState.ts | Kolejność oznaczania edycji i no-op touchLine; powiązane z R01, bez zastępczych danych |
| productSelection.ts, productRefresh.ts | Lokalna korelacja i maskowane składanie; powiązane z R02, kontrakt HTTP i kanonizacja bez zmian |
| Trzy nowe pliki testowe z §7 | Powiązana trwała regresja, bez zastąpienia starych przypadków |
| docs/Stage6DRemediation20261223.md | Wykonawcze dowody i jawne ograniczenia, nie odbiór |
| AGENTS.md, docs/XKSEF_CONTEXT.md, docs/Stage6Acceptance.md | Bieżący status bez formalnego zamknięcia i przesunięcia baseline |

Zachowano A1–A6: identyfikację produktu w tenancie; prawa produktów; niezależne create/Link; ilość bez zmian przy Refresh; jawne maski i odrębny pełny Select; Product.Name zamiast opisu katalogowego. Zachowano PLAN-R01–R05, PLAN6D-R01–R04, grupowe pochodzenie, kopie/receptury, chronione zapisy, kontrolę +1 i atomową odmowę S6C-AUD-R01.

Brak zmian backendu, HTTP, EF/modelu/migracji, zależności, finansów sales-v4/B2, magazynu poświadczeń, WPF i limitów: 10000 pozycji, 200 celów/4000000 B resolve/compare, 8000000 B zapisu, 32 kroki, 2000 kontekstów i 10000 receptur. Nie dodano interpretacji prawa, ostrzeżeń podatkowych ani automatycznego rebase. Zwykła edycja zachowanych danych nadal nie wymaga dostępu do bieżącej kartoteki.

Otwarte historyczne S6B-AUD-R03, OPT1-AUD-R01, 4C-REAUD-R01 i Deferred 4B-B pozostają bez zmiany statusu. Nierozwiązanych problemów WPF nie uznano za naprawione.

## 9. Próby pośrednie, ograniczenia i porządki

- Pierwszy start standardowego Playwright z katalogu repozytorium zatrzymał discovery na względnej ścieżce wektorów. Nie wykonano testów; pełny przebieg z katalogu frontendu ma osobny raport.
- Pierwsze rozgrzanie własnego API nastąpiło przed zakończeniem startu i dostało ECONNREFUSED. Przed testami poczekano na `Now listening` i wykonano pełny istniejący guard PID/SQL.
- Pierwszy build kopii referencyjnej nie zawierał fixtures importowanych przez testy TypeScript. Uzupełniono wyłącznie własną kopię; dopiero poprawny build posłużył do red.
- Pierwszy pełny zestaw real 6D otrzymał niewłaściwy sufiks katalogu dowodów: 19 passed, 2 failed na strażniku ścieżki, 7 nieuruchomionych po błędzie beforeAll. Nie zaliczono go jako zielonej regresji. Poprawiono wyłącznie parametr uruchomienia i wykonano cały niezmieniony zestaw na świeżej własnej bazie, z osobnym raportem.
- Pierwsza własna próba normalizacji błędnie pominęła obowiązkowe nullable pola identity. Pierwszy własny przypadek automatycznego wiersza opuścił pustą komórkę przed wpisem, uruchamiając udokumentowane usuwanie wiersza. Poprawiono wyłącznie harnessy, zachowując pierwsze wyniki w plikach `*-first`. Nie zaliczono tych błędów narzędzia jako defektów produktu. Utraty click nie usunięto z wyników.
- Uzupełniając własny łańcuch operacji, wzmocniono dodatkowy harness o rzeczywisty SQL obraz sprzed operacji zamiast ponownego odczytu tego samego ID po niej. Osobny literalny odczyt SQL początkowo oczekiwał liczby 123 zamiast kontraktowego tekstu ExactDecimal `123.00000000`; poprawiono wyłącznie to oczekiwanie. Obie wersje dowodów zachowano, powtórzenie nie zwiększa liczby przypadków.
- Automatyczna weryfikacja uprawnień raz odmówiła wykonania pomocniczego odczytu SQL z powodu wyczerpania kredytów środowiska; nie była to ocena niebezpieczeństwa polecenia. Po odnowieniu limitu przez użytkownika dokończono pracę i odczyt, bez obejścia weryfikacji. Wyniki ukończonych w tle testów i manifesty zostały ponownie odczytane.
- Ostrzeżenia NO_COLOR/FORCE_COLOR na stderr nie są oceniane jako wynik testu; zachowano rzeczywiste kody wyjścia i raporty runnerów.

Środowisko: [Windows 11, Core Ultra 7 155H, około 32 GiB RAM, Node 22.15.0, zainstalowany SDK .NET 11.0.101](../artifacts/stage6d-reaudit/environment.json); projekty i targety pozostały .NET 10. Część zestawów działała równolegle. CPU4 jest diagnostycznym spowolnieniem Chromium, nie równoważnikiem osobnego modelu procesora. Czasy i próbki heap nie są SLA, izolowanym peak/alokacją ani produkcyjnym rozkładem częstości. Nie badano każdego harmonogramu, każdej przeglądarki/IME ani niezależnej maszyny/czystego klonu.

Użyto wyłącznie własnych losowych baz `xKsef_Tests_<guid>`, syntetycznych kont/tenantów/produktów/dokumentów, istniejącego blokującego outbound HTTP guardu i wyłączonych zadań tła. Nie wykonywano operacji bazy roboczej/produkcyjnej ani live KSeF/GUS.

Posprzątano trzy własne API, ich bazy i keyringi, z dowodem własności i potwierdzoną nieobecnością: [pierwszy host](../artifacts/stage6c-implementation/stage6d-reaudit-owned-20261223/cleanup.json), [pierwszy host profili](../artifacts/stage6c-implementation/stage6d-reaudit-profiles-20261223/cleanup.json), [końcowy host](../artifacts/stage6c-implementation/stage6d-reaudit-final-owned-20261223/cleanup.json). Usunięto wyłącznie własne [dowiązanie node_modules](../artifacts/stage6d-reaudit/reference-junction-cleanup.json), po sprawdzeniu absolutnej ścieżki i celu; właściwe zależności pozostały. Nie usuwano cudzych baz, procesów lub historii. Zestaw .NET zakończył istniejące fixture bez błędu cleanup; nie jest to inwentarz każdej jego krótkotrwałej bazy.

Narzędzia M01 zapisują do stałych ścieżek historycznej implementacji. Przed regresją zabezpieczono oryginały, własne wyniki zachowano w katalogu reaudytu, a historyczne pliki przywrócono bajtowo. Nie przeliczano manifestów historii wstecz. Własne trace, screenshoty, skrypty i referencje pozostają dowodami, nie zasobami do usunięcia.

Końcowa weryfikacja potwierdza niezmienność wszystkich 1274 wejściowych plików oraz historycznych manifestów 3764/3764, 421/421 i 435/435. Jedynym nowym nieignorowanym plikiem reaudytu jest niniejszy raport. [Weryfikacja końcowa](../artifacts/stage6d-reaudit/final-verification.json), [manifest dowodów](../artifacts/stage6d-reaudit/evidence-manifest.json). Własne wyniki/skrypty są w ignorowanym artifacts/stage6d-reaudit. Staging i HEAD bez zmian, `git diff --check` poprawne; zastany brak końcowej nowej linii XKSEF_CONTEXT pozostawiono bez zmiany.

## 10. Decyzja dla właściciela

| Pozycja | Wniosek niezależnego reaudytu |
|---|---|
| S6D-AUD-R01 Medium | Przyczyna i skuteczność poprawki potwierdzone; rekomenduję zamknięcie |
| S6D-AUD-R02 Low | Ochrona niewybranych grup na wire/apply i persystencja potwierdzone; rekomenduję zamknięcie |
| REM-O01 / S6D-REAUD-R01 Low | Odtworzone, nienaprawione; nie blokuje akceptacji, pozostawić jawnie otwarte do decyzji właściciela |
| Proponowane 6472/6472 | potwierdzony jako kandydat do formalnego odbioru; formalny 6295/6295 pozostaje bez zmian |
| 6D | zaakceptować 6D z jawnym pozostawieniem otwartego, nieblokującego S6D-REAUD-R01 Low |

Nie stwierdzono nowych Critical, High ani Medium w badanym zakresie. Nie jest to pełny audyt bezpieczeństwa całego projektu. **Rekomenduję formalną akceptację 6D** z jawnym pozostawieniem nieblokującego S6D-REAUD-R01 Low. Nie ma podstaw do ogłaszania REM-O01 naprawionym. Właściciel podejmuje formalną decyzję o przyjęciu 6D, zamknięciu wcześniejszych ustaleń i ewentualnym ustanowieniu baseline.

W tej sesji nie dokonano formalnej akceptacji, nie zmieniono baseline, nie wykonano commita/push i nie rozpoczęto 6E.
