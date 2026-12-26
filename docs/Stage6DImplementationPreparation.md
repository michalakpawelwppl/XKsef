> **Formalny odbiór 6D — decyzja właściciela 2026-12-26:** 6D (D0–D7, D-F01–D-F20, PLAN6D-R01–R04 i dwanaście kryteriów w zweryfikowanym zakresie) **zaakceptowane i zamknięte** na podstawie niezależnego reaudytu. **S6D-AUD-R01 i S6D-AUD-R02 formalnie zamknięte. Nowy formalny baseline 6472/6472: +177 do 6295/6295** (.NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4786, GUS offline 13, React 1223, standardowy Playwright 383 — jeden pełny przebieg, retries=0, rzeczywiste React–API–SQL 67). Powtórzone pierwotne próby audytu **81/81** oraz nowe **22/25** pozostają oddzielnie, poza baseline. Trzy niezgodne wykonania nowych prób dotyczą **S6D-REAUD-R01 / REM-O01: Low, otwarte, nieblokujące**, jawnie zaakceptowanego przez właściciela; problem utraty kliknięcia szczegółów nie jest naprawiony. S6B-AUD-R03, OPT1-AUD-R01 i 4C-REAUD-R01 pozostają otwarte nieblokujące; 4B-B Deferred, problemy WPF i ograniczenia dowodowe/pomiarowe zachowane. **6A–6D zamknięte; cały etap 6 nieodebrany; 6E nierozpoczęte, oczekiwanie na osobne zlecenie bez jego analizy/przygotowania/implementacji.** Przed odbiorem zgodność źródeł reaudytu 1275/1275 i manifestów dowodów potwierdzona; bez zmiany kodu/testów, ponawiania regresji, operacji bazy roboczej i live KSeF/GUS. Jeden commit i zwykły push jawnie zlecone przez właściciela. [Raport odbioru](Stage6DAcceptance20261226.md), [rejestr otwartych ustaleń](OpenFindings.md). Wcześniejsze statusy poniżej są historią zastąpioną tą decyzją.

> **Status wykonawcy 2026-12-22 — implementacja 6D:** zaakceptowane D0–D7, D-F01–D-F20 oraz PLAN6D-R01–R04 zaimplementowane i zweryfikowane. **6D oczekuje na osobno zlecony niezależny audyt i decyzję właściciela; bez formalnego odbioru.** Końcowa regresja **6416/6416**: .NET bez dokładnego namespace `xKsef.Tests.Wpf.` 4786, GUS offline 13, React 1181, standardowy Playwright 375 (jeden pełny przebieg, retries=0), rzeczywiste React–API–SQL 61; 0 błędów/pominięć/flaky w zestawach końcowych. **+121 względem formalnego baseline 6295/6295, który pozostaje bez zmian**; dodatkowe 72 przypadki reaudytu 6C i powtórzenia poza liczeniem. Addytywny odczyt compare, świadomy częściowy Refresh i zmiana waluty z cenami; zachowane A1–A6, PLAN-R01–R05, kopie/receptury, S6C-AUD-R01, finanse i limity. M01–M03 obejmują pełne operacje do 10000 linii/100000 produktów z jawnymi ograniczeniami lokalnych pomiarów, bez SLA. 6A/6B/6C pozostają zamknięte; **6E nierozpoczęte, cały etap 6 nieodebrany**. S6B-AUD-R03 otwarte Low nieblokujące poza zakresem bez naprawy; OPT1-AUD-R01 i 4C-REAUD-R01 otwarte nieblokujące, 4B-B Deferred. WPF poza rozwojem i obowiązkową regresją, jego problemy nienaprawione. Brak zmian modelu/migracji/zależności, operacji bazy roboczej/produkcyjnej i live KSeF/GUS; własne izolowane zasoby posprzątane. Bez commita/push i niezależnego audytu w sesji implementacyjnej. **Punkt wznowienia: osobno zlecony niezależny audyt 6D.** [Raport, macierze, pomiary, ograniczenia i manifesty](../artifacts/stage6d-implementation/Stage6DImplementation20261222.md). Wcześniejsze statusy poniżej opisują historię sprzed implementacji 6D.

# 6D — przygotowanie odświeżania danych produktów i zmiany waluty

> **Akceptacja właściciela 2026-12-22:** plan D0–D7, D-F01–D-F20, macierz U/I/P/E/M, wszystkie 12 kryteriów i addytywny POST `/api/sales-invoices/product-sources/compare` zaakceptowane. Zlecono pełną implementację wyłącznie 6D z PLAN6D-R01–R04: **R01** — przed Refresh widoczne wszystkie nadpisywane wartości całej grupy, także L–K i raw/invalid; **R02** — zgodność wspólnych metadanych między porcjami compare, jawna odmowa niespójnego kompletu bez nieograniczonego retry; **R03** — rozróżnienie braku ceny, nieaktywności, niedostępności, braku praw, awarii/niekompletności i konfliktu w dialogu waluty; **R04** — konflikt niezapisanego źródła zachowuje Draft/instrukcje/kopie, z przyczyną i właściwymi działaniami, bez rebase. Implementacja zakończona i zweryfikowana wykonawczo; oczekuje na osobno zlecony niezależny audyt i decyzję właściciela, bez formalnego odbioru 6D/etapu 6. Baseline 6295/6295 bez zmian, 6E nierozpoczęte. Poniżej historyczny plan sprzed akceptacji; jego ograniczenie do analizy zastępuje niniejsze zlecenie implementacyjne.

Historyczny opis sesji przygotowania planu, przed akceptacją i zleceniem implementacji: data **2026-12-22**, status **analiza i plan do akceptacji właściciela; implementacja 6D nierozpoczęta**. Dokument powstał wyłącznie na podstawie odczytu dokumentacji, kodu i Git. Nie uruchomiono testów, buildów, aplikacji, operacji bazowych ani live KSeF/GUS. Jedyna zmiana repozytorium: niniejszy nowy dokument. 6E pozostaje nierozpoczęte, cały etap 6 nieodebrany, formalny baseline **6295/6295** bez zmian.

## 1. Zweryfikowany stan wejściowy

| Element | Ustalenie z tej sesji |
|---|---|
| HEAD i ostatni commit | `4c70b60876508f112da557c39e58d79883213732`, `Complete and formally accept Stage 6C product catalog selection`, 2026-12-22 |
| Gałąź i referencje | HEAD, `master` i lokalny `origin/master` wskazują ten sam commit |
| Rzeczywisty zdalny master | Świeży `git ls-remote --heads origin master` zwrócił ten sam hash dla `refs/heads/master`; nie poprzestano na lokalnej referencji |
| Sieć | Pierwszy odczyt z sandboxa odmówił połączenia przez lokalne proxy; ponowiony dozwolony odczyt poza ograniczeniem sieciowym zakończył się poprawnie. Nie wykonano fetch ani zmiany referencji |
| Katalog roboczy na wejściu | `git status --porcelain=v1`: pusty wynik; staging pusty, `git diff --cached --stat`: pusty wynik |
| Odbiory | Etapy 1–5 przyjęte; 6A zamknięte 2026-12-17, 6B 2026-12-20, 6C oraz S6C-AUD-R01 2026-12-22, zgodnie z rejestrami odbiorów |
| Zakres nowego zlecenia | Przygotowanie 6D rozpoczęte tym dokumentem. Implementacja 6D i cały 6E nierozpoczęte |

Baseline przyjęty z [formalnego odbioru 6C](Stage6CAcceptance20261222.md), **bez ponownego wykonania**:

| Rozłączny zestaw | Formalny wynik |
|---|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4771/4771 |
| GUS offline | 13/13 |
| React/Vitest | 1110/1110 |
| Standardowy Playwright, jeden pełny przebieg | 362/362 |
| Rzeczywiste React–API–SQL | 39/39 |
| **Razem** | **6295/6295** |

Przyjęte zestawy końcowe miały 0 błędów, pominięć i flaky. Dodatkowe 72 przypadki reaudytu 6C, historyczne próby i powtórzenia pozostają poza baseline. Ten dokument nie jest nowym audytem ani potwierdzeniem aktualnego stanu bazy roboczej. Nie sprawdzano jej migracji ani danych.

Źródła nadrzędne: [AGENTS.md](../AGENTS.md), [kontekst](XKSEF_CONTEXT.md), [analiza produktów](Stage6ProductCatalogAnalysis.md), [zaakceptowany plan etapu 6](Stage6ProductCatalogImplementationPlan.md), [rejestr etapu](Stage6Acceptance.md), [odbiór 6B](Stage6BAcceptance20261220.md), [przygotowanie 6C](Stage6CImplementationPreparation.md), [odbiór 6C](Stage6CAcceptance20261222.md). Uwzględniono także §3.2.6/§20 specyfikacji sprzedaży, raporty i gwarancje odbiorowe 6A–6C. Starsze opisy niewdrożonych mechanizmów odniesiono do kodu wejściowego, a historyczne wyniki i ograniczenia pozostawiono bez zmian.

## 2. Wiążące decyzje i granice

| Decyzja | Konsekwencja dla 6D |
|---|---|
| A1 | Tożsamość źródła po ProductId w obrębie tenanta. Zmienny opcjonalny indeks, nazwa i GTIN nie służą do ponownego dopasowania produktu |
| A2 | Zachować trzy Products.Read/Write/ChangeActiveStatus i Inherit/Allow/Deny. Refresh wymaga odczytu produktu i edycji faktury, bez wymagania Products.Write. Historia faktury pozostaje dostępna według praw dokumentu |
| A3 | Create produktu pozostaje niezależny; LinkCreated nie nadpisuje pozycji. Refresh nie zastępuje LinkCreated, nie tworzy ani nie zapisuje produktu |
| A4 | Refresh nie zmienia ilości, również null. Zasada null→1 należy do Select; zwiększenie powtórzonego produktu zachowuje własną dokładną kontrolę zakresu |
| A5 | Select nadal pełny i bez porównania/potwierdzenia. Refresh to odrębna jawna akcja z wyborem grup. Ręczna edycja oraz ręczna faktura pozostają autonomiczne |
| A6 | Porównujemy Product.Name z line.Description; opis katalogowy nie trafia do faktury ani snapshotu |
| PLAN-R01 | Nowe źródło wiąże produkt, publikację, preferencje firmy/użytkownika oraz brak tych rekordów. Zmiana nawet przy równych wartościach może unieważnić oczekującą intencję; nie podmieniać kontekstu |
| PLAN-R02 | Zachować chronione transakcje, kontrole praw do COMMIT i kolejność blokad poziomów 1–7. Nowy odczyt nie zmienia protokołu zapisów |
| PLAN-R03 | Składać grupy i konteksty Select/LinkCreated/Refresh/waluty/kopii; ostatnia częściowa intencja nie zastępuje całego pochodzenia linii |
| PLAN-R04 | Zachować autoryzację CreateSource i replay, także gdy źródłowa faktura zmieniła się lub stała niedostępna. 6D nie zmienia tworzenia produktu |
| PLAN-R05 | Pomiary 6D dotyczą nowych operacji i payloadów; końcowe przekrojowe pomiary etapu pozostają w 6E |
| PLAN6C-R01/R02 | Pełne zaznaczenie i wspólny przegląd wielu decyzji zachować w 6C; podobny wzorzec przeglądu wykorzystać dla pozycji do Refresh |
| PLAN6C-R03 | Widoczny postęp, anulowanie przed zastosowaniem, jedno atomowe zastosowanie wszystkich porcji |
| PLAN6C-R04 | Błąd Link nie usuwa zapisanego produktu; retry tylko Link. Nowe panele nie przechwytują tego procesu |
| S6B-AUD-R01/R02 | Kopie zachowują niezależny stan chwili kopiowania i osiągalne receptury, nawet po zmianie/usunięciu oryginału. Nie zmieniać receptury używanej przez inne kopie |
| S6C-AUD-R01 | Zachować kontrolę wyniku +1 w decimal(22,6) przed resolve i w reducerze, wraz z atomową odmową i zachowaniem dialogu/wyborów. Refresh i waluta nie wykonują +1 |

Nieaktywność produktu sygnalizujemy osobno. Zachowany dokument i zwykła ręczna edycja nie zależą od aktywności, aktualnej wersji ani prawa Products.Read. Nowy Select i Refresh nie mogą używać produktu nieaktywnego. Otwarcie, porównanie, zapis, zmiana preferencji i publikacja katalogu nie aktualizują danych faktury automatycznie.

Zmiana waluty jest już opisana w §10 zaakceptowanego planu: jawny dialog, ceny wyłącznie w nowej walucie, para cena/Net–Gross, pozostałe ceny puste, czyszczenie kursu i wartości rabatów kwotowych, zachowanie procentowych. Potwierdzenie oznacza świadome zastosowanie pokazanych propozycji, także zamiast dotychczasowych ręcznych cen. Ponowna ręczna edycja jest dozwolona. Nie jest to nowa decyzja biznesowa do otwarcia.

Nadrzędna zasada: użytkownik wybiera VAT. Brak interpretacji przepisów, podatkowych blokad/ostrzeżeń i klasyfikowania produktów. Zachować techniczną poprawność danych, istniejące możliwości FA(3), autoryzację i finanse.

Poza zakresem: 6E, rozwój/naprawy WPF, S6B-AUD-R03, OPT1-AUD-R01, 4C-REAUD-R01, 4B-B (nadal Deferred), autosave/lease, pełne kopiowanie dokumentu, kursy automatyczne, nowe płatności, XML/PDF/wysyłka, historia wersji całej kartoteki i aktualizacja zależności. Nie ma wdrożenia do bazy roboczej, commita ani push. Niniejsza sesja nie zmienia aplikacji, testów, kontraktów, modelu, migracji lub limitów; dalsze sekcje opisują wyłącznie przyszłe prace po osobnym zleceniu.

## 3. Analiza rzeczywistej implementacji

Odwołania poniżej wskazują istniejące pliki i symbole w commicie wejściowym; proponowane nowe elementy są oznaczone jako planowane.

### 3.1. Backend, źródła i finanse

| Obszar i dowód w kodzie | Obecne zachowanie | Wykorzystanie w 6D |
|---|---|---|
| `xKsef.Domain/Products/Product.cs`, `Infrastructure/Products/ProductRepository.cs` | Produkt z RowVersion całego agregatu, aktywnością, danymi i cenami per waluta. Edycja ceny aktualizuje korzeń; brak rekordu ceny różni się od 0. Brak fizycznego DELETE. List/get zwracają ProductDto z cennikiem, bez pełnego kontekstu efektywnych źródeł VAT | Model, mutacje i kontrola wersji bez zmian. List/get nie wystarczą jako jedyne źródło porównania VAT/podstaw i nie są efektywnym odczytem 10000 źródeł |
| `Domain/SalesInvoices/ProductSources.cs`: Snapshot, Merge, Propose | Format 1; SourceVersion osobno dla Name, Identity, Vat, Exemption, Annex15, Price. Cena zawiera Currency/HasEntry/Amount/PriceBasis/referencję. Merge wymaga wspólnego ProductId i pary Vat+Exemption. Refresh zachowuje ilość i nadpisuje tylko maskę | Ponownie użyć mapowania i formatu. Nie trzeba nowych kolumn, pełnego cennika na fakturze ani nowej wersji snapshotu |
| `Contracts/SalesInvoices/ProductSourceContracts.cs`, `Application/SalesInvoices/ProductSourceContractMapper.cs` | Resolve obsługuje Select/LinkCreated/Refresh, listę grup, PriorContexts i PriorCopySources. Kontekst wiąże tenant/aktora/dokument/wersję/walutę/publikację/preferencje; wynik ma Proposal, Selection i RequiresTaxSelection | Istniejący kontrakt resolve wystarcza do zastosowania Refresh i cen po zmianie waluty. Planowane osobne DTO informacyjnego odczytu porównawczego |
| `Infrastructure/Products/SalesInvoiceProductSources.cs`: Load/Snapshot/ResolveAsync | Jeden serwerowy resolver. Load blokuje ustawienia, publikację i uporządkowane produkty; pobiera produkty oraz potrzebne pary produkt–waluta paczkowo. Snapshot używa VatPreferenceResolver. Resolve autoryzuje Read/EditDraft/Products.Read, sprawdza wersję i Draft, odrzuca produkt nieaktywny, do 200 różnych LineId na request | Wspólne ładowanie i budowę aktualnego snapshotu wykorzystać w nowym odczycie. Compare musi móc pokazać nieaktywność i nierozstrzygnięty VAT; nie może wywoływać CheckProduct jak nowy wybór |
| Ten sam serwis: WithCopySources/Surviving/Canonicalize/PrepareAsync | Walidacja wszystkich deklaracji, osiągalność, zamrożone pochodzenie kopii, maski grup nadal używanych, ponowna kontrola wersji/kontekstów/digestów podczas zapisu. Bez nowych intencji zachowuje zapisane źródło i nie wymaga Products.Read | Zachować zabezpieczenia i kolejność. Porównanie jest informacją, nie dowodem pochodzenia do zapisu. Późniejsze ręczne wartości mogą różnić się od źródła |
| `Api/Controllers/SalesInvoicesController.cs`, `Application/SalesInvoices/ISalesInvoiceProductSources.cs` | Jest POST `product-selections/resolve`. **Nie ma** `product-sources/compare` ani odpowiedniego kontraktu/metody. Historyczne GET history/compare porównuje obrazy historii faktury, nie kartotekę | Wymagana realizacja przewidzianego w planie paczkowego odczytu; brak nie zostanie zastąpiony N+1 GET produktu ani resolverem VAT w React |
| `Domain/ReferenceData/VatPreferences.cs`: ResolveProduct | Jawny wybór → produkt → efektywne preferencje. Niedostępny konkretny VAT produktu daje nierozstrzygnięcie zamiast cichego fallbacku. None podstawy zatrzymuje dziedziczenie | Obecne zasady obowiązują w compare i Refresh. Zmiana preferencji może zmienić propozycję przy identycznym RowVersion produktu |
| `Infrastructure/Persistance/SalesInvoiceSourceLocks.cs`, ProductWriteGuard/ProductSourceWriteGuard | Weryfikacja rzeczywistej ochrony dokumentu; ustawienia VAT → publikacja → globalnie uporządkowane produkty. Guardy chronią zapisy i tenant; zasoby deklaruje się przed DML | Wykorzystać bez zmiany hierarchii; compare nie utrzymuje transakcji przez czas otwarcia panelu ani między żądaniami |
| `Application/SalesInvoices/SalesInvoiceService.cs`, Operations, repozytoria, mappery | Zapis faktury przez istniejące create/PUT/save-and-approve, RowVersion i OperationId tam, gdzie dotyczy. Źródła odtwarza serwer. Historia 2, projekcja fa3-model-v3 i sales-invoice/v4 już obejmują produkty | Nie dodawać endpointu zapisującego pojedynczą pozycję lub zbiorczego zapisu Refresh. Bez nowych formatów historii/hashowania i przepisywania dawnych danych |
| `Domain/SalesInvoices/Calculation/*`, React `calculator.ts`, `exact.ts`, `useCalculation.ts` | sales-v4/B2, cztery metody VAT dokumentu i niezależny PriceBasis. Dokładna arytmetyka; VAT PLN z podstaw netto po rabatach i kursu, a nie mnożenie handlowego VAT. Brak kursu nie usuwa poprawnych wyników handlowych | Zmieniamy wyłącznie wejścia. Przypisanie nowej ceny i PriceBasis nie wywołuje convert-price. Wyniki liczy obecny kalkulator/worker/preview |

`xKesf.Application` to rzeczywista pisownia katalogu Application; prefiksy `Domain/`, `Contracts/`, `Infrastructure/`, `Api/`, `Application/` w tabeli odpowiadają istniejącym projektom `xKsef.*` i `xKesf.Application`.

### 3.2. React i stan formularza

| Plik/symbol w `xKsef.Web/src/` | Obecne zachowanie i potrzebne rozszerzenie |
|---|---|
| `features/salesInvoices/productSources.ts` | Typ SourceSelection zna Refresh; writeDraft pomija odtwarzalne snapshoty, calculationInput usuwa instrukcje. duplicateDraftLine tworzy zamrożone niezależne receptury z OriginLineId/nowymi StepId; pruning zachowuje zależności. Wykorzystać bez zmiany semantyki |
| `features/salesInvoices/productSelection.ts` | SelectionChoice/ResolveItem/AppliedSelection dopuszczają tylko Select/LinkCreated. readSelectionResponse oczekuje pełnych grup i waluty cenowego snapshotu równej walucie kontekstu. applySelection nadpisuje komplet selectedFields i usuwa krawędź kopii dla Select. **Nie nadaje się bez zmian do Refresh** |
| `features/salesInvoices/useInvoiceProducts.tsx` | Bariera, jeden aktywny proces, kontekst sesji/tenanta, revision/version/documentKey, dzielenie do 200 i według bajtów, postęp/cancel, buforowanie do jednego apply. Rozszerzyć koordynację na Refresh i walutę; zachować obsługę Select/Link oraz jeden wspólny ProductDialog |
| `features/salesInvoices/formState.ts` | revision/savedRevision, raw/invalid, protectedEmpty/automaticEmpty/touchedFields, productOperation. Dedykowane productSelection oraz saved/consumeSavedProducts. Potrzebne osobne maskowane applyRefresh i atomowa zmiana waluty; ogólne draft/resetPrices czyści zbyt szeroki zestaw raw |
| `features/salesInvoices/SalesInvoiceForm.tsx` | editorBarrier wykonuje flushSync(stopEditing) i czeka na konwersje, następnie czytany jest current.current. Zapis czeka na produkty, zamraża pierwszy create i konsumuje wynik. Obecny dialog waluty dispatchuje ogólny draft z renderowanego `d`, usuwa ceny/rabaty kwotowe/kurs; nie pobiera cen produktów ani nie chroni potwierdzenia oczekiwaną revision/version. Zastąpić jego operację, zachowując istniejący dialog i reguły finansowe |
| `features/salesInvoices/LineGrid.tsx`, `LineDetails.tsx`, `lineGridRows.ts` | Stabilne GUID, edytory liczb z raw, tekst/VAT i szczegóły zmieniane ręcznie, osobne wirtualizowane wiersze szczegółów. Dodać status źródła i akcję porównania bez wymiany tabeli lub budowania drugiego edytora pozycji |
| `features/salesInvoices/productSelection.ts`: consumeSavedProducts | Przy późnym saved zachowuje nowsze ręczne wartości i przyjmuje kanoniczne źródła tylko dla niezmienionych wysłanych instrukcji/krawędzi. Przetestować nowe sekwencje Refresh/waluty; nie utożsamiać savedRevision z bieżącą revision |
| `platform/session/RequestContext.ts`, `platform/api/ApiClient.ts` | Generacje sesji/tenanta, AbortSignal, assertCurrent i CSRF. Wykorzystać do nowych żądań, także przejść tenant A→B→A; nie tworzyć globalnego cache produktów |

TouchedFields nie jest trwałym rejestrem ręcznych zmian: resetuje się po wczytaniu i nie obejmuje jednolicie wszystkich pól. Źródłem wykrywania rozbieżności są wartości snapshotu i pozycji, a raw/invalid uzupełniają obraz bieżącego formularza. Zgodność z baseline nie dowodzi, że użytkownik nigdy nie edytował pola; po ponownym otwarciu nie rekonstruujemy nieistniejącej historii gestów.

### 3.3. Istotna granica istniejącego resolvera

ResolveAsync dla Refresh najpierw kanonizuje **dotychczasowe** instrukcje/kopie, a dopiero później tworzy nowy krok. Zapis wyznacza natomiast maski grup przesłoniętych przez późniejsze kroki. Dlatego nie wolno obiecywać, że Refresh zawsze naprawi nieaktualny niezapisany Select/LinkCreated/Refresh albo starą recepturę kopii. Nadal potrzebna stara wersja produktu/preferencji daje ProductSourceConflict, nawet gdy część widocznych wartości jest równa.

Plan bazowy zachowuje tę ochronę: informacyjny compare może pokazać bieżący katalog, lecz odmowa resolve nie zmienia Draft ani instrukcji. Użytkownik może zapisać istniejącą sekwencję, **jeżeli jest jeszcze aktualna**, albo użyć istniejącego jawnego pełnego Select tam, gdzie chce ponownie wybrać produkt. Select nie naprawia zależnych zamrożonych kopii automatycznie. Przy niepewnym zapisie najpierw obowiązuje uzgodnienie istniejącej operacji. Sam komunikat „zapisz dokument” nie może obiecywać rozwiązania już nieaktualnego źródła.

Nie planuje się osłabienia CheckContext/CheckProduct, zmiany digestów, rebasowania wersji, usuwania potrzebnych kroków ani historii wersji produktów. Ewentualna wygodniejsza rekonstrukcja nieaktualnych niezapisanych źródeł wymagałaby osobnego dowodu i przeglądu kontraktu/zgodności; nie jest warunkiem 6D. Sekwencje bez zmiany źródła — także wielokrotna waluta i częściowy Refresh — mają działać w istniejącym protokole i otrzymać trwałe testy.

## 4. Model porównania trzech stanów

Oznaczenia: **S** — zapisany/kanoniczny snapshot danej grupy, **L** — aktualna wartość pozycji, **K** — aktualny serwerowy snapshot produktu w walucie dokumentu z efektywnymi źródłami. Dla niezapisanych operacji S jest aktualnym kanonicznym baseline formularza, nie dowolnym obiektem wysłanym przez klienta. Każda grupa może mieć inną SourceVersion. Wyniki porównania i ich czas są stanem prezentacji, poza Draft i poza persystencją.

| Relacje wartości grupy | Prezentacja i znaczenie |
|---|---|
| S=L=K | Brak różnicy danych |
| S=L, S≠K | Zmieniono dane katalogowe/efektywne źródło; pozycja zachowała poprzednią wartość |
| S≠L, S=K | Pozycja różni się od źródła, katalog dla tej grupy bez zmiany; możliwa świadoma aktualizacja grupy do K |
| S≠L, S≠K, L≠K | Zmieniły się zarówno źródło, jak i pozycja; wybór grupy jawnie zastąpi lokalną wartość |
| S≠L, S≠K, L=K | Wartości już zgodne z aktualnym katalogiem, baseline historyczny. Nie przedstawiać jako nierozwiązanego konfliktu wartości; użytkownik może świadomie przyjąć nowy baseline |
| Zmieniono tylko RowVersion/opis katalogowy/inną walutę | Brak zmiany danych tej grupy; ewentualnie informacja w szczegółach o wersji. Nie proponować nadpisania tylko z powodu tokenu |
| Nieaktywny | Niezależny status, brak możliwości Refresh/propozycji ceny; zachowane dane faktury |
| Nieodnaleziony/niedostępny w obrębie tenanta | Informacja o braku dostępnego źródła, bez ujawniania obcego produktu i bez kasowania powiązania |
| Brak Products.Read/błąd pobrania | „Nie sprawdzono”/„Brak dostępu”, nie „Brak zmian”. Nie blokuje zwykłego dokumentu |

Porównujemy osobno **wartość użytkową** i **metadane źródła**. Nowa publikacja lub wersja preferencji przy tej samej wartości nie oznacza zmiany ceny/VAT, ale nowe pochodzenie jest dostępne w szczegółach i może unieważnić oczekującą intencję PLAN-R01. Wykrywanie aktualnych zmian konfiguracji nie może opierać się wyłącznie na RowVersion produktu.

### 4.1. Pola i atomowe grupy

| Grupa UI / maska API | Projekcja S/L/K i sposób zastosowania |
|---|---|
| Nazwa / Name | Product.Name ↔ line.Description; porównanie dokładnej treści, bez opisu produktu |
| Identyfikatory i klasyfikacje / Identity | Code→ProductCode, Unit, Gtin, Pkwiu, Cn, Pkob, Gtu, Procedure. Pokazać różnice każdego pola, checkbox wybiera **całą istniejącą grupę ośmiu pól**, także lokalne zmiany jej pozostałych pól. Bez nowej maski per właściwość |
| VAT i podstawa / Vat+Exemption | Kod VAT, TaxTreatment, rzeczywiste referencje/Origin, ProductTaxCode i ProductReference; tryby ProductMode/Mode, rodzaj+tekst podstawy, ReferenceId, źródło, ProductBasis/ReferenceId/Reference. Porównać efekt na pozycji oddzielnie od deklaracji produktu i dziedziczenia. UI jeden wybór dla pary; zmiana zw→inny kod usuwa zależną podstawę istniejącym mapowaniem |
| Załącznik 15 / Annex15 | Wartość Unknown/No/Yes, bez uznawania źródła UserProposed/UserConfirmed lub dat potwierdzenia za zmianę samej wartości produktu. Szczegóły pokazują pochodzenie. Refresh używa Proposal i istniejącego audytu kwalifikacji, bez kopiowania cudzego potwierdzenia |
| Cena / Price | Currency+HasEntry+Amount+PriceBasis+CurrencyReference. L: UnitPrice+PriceBasis w walucie dokumentu. Porównanie dokładnych liczb, np. 1.0=1.000, ale null≠0; Net≠Gross również przy równej liczbie. Brak wpisu to HasEntry=false/Amount=null/Basis=null, nie zero |

Przy braku ceny źródło nie dostarcza PriceBasis: zachowana podstawa pozycji nie jest wówczas samodzielną różnicą wobec nieistniejącej podstawy katalogowej. Po zmianie waluty S.Price.Currency może celowo pozostać inną walutą; wyświetlić ją jawnie i oznaczyć nieporównywalną kwotę, bez zestawiania PLN i EUR jak tej samej liczby. Nowe K liczymy dla bieżącej/proponowanej waluty.

Null, pusty tekst znormalizowany przez backend i brak wartości referencji traktować zgodnie z rzeczywistym polem; nie stosować ogólnego truthy/falsy, String(value) lub JSON.stringify całego snapshotu jako definicji równości. Dla struktur użyć jawnych projekcji, dla decimal Exact. Nie przeliczać netto↔brutto w celu ukrycia różnicy. Historyczne nieznane referencje pozostają czytelne i nie są automatycznie zastępowane nowymi identyfikatorami.

Raw/invalid ma pierwszeństwo nad ostatnią sparsowaną liczbą L: panel pokazuje wpisany tekst i stan „nieprawidłowa wartość”, bez udawania starej ceny jako aktualnej. Nie wyprowadza z błędnego tekstu liczby 0. Po ponownym otwarciu wykrywana jest rozbieżność wartości, nie deklaracja historycznego autora ręcznej edycji. Różnice powstałe już przy LinkCreated są poprawne.

### 4.2. Odczyt i aktualność informacji

Rekomendowany UX: niewielki status przy powiązanej pozycji i wspólna akcja **Sprawdź dane produktów**. Po wczytaniu Draft z powiązaniami i prawem Products.Read uruchomić oddzielny compare, bez opóźniania wyświetlenia faktury i bez dirty/revision. Dla długiej sesji ponowić po powrocie do widocznego formularza/uzyskaniu fokusu, z ograniczeniem częstotliwości (proponowane 30 s jako parametr techniczny), oraz zawsze na jawne żądanie i przed przygotowaniem Refresh/waluty. Bez żądania per render/komórka, ciągłego pollingu ukrytej karty lub push.

Pokazać czas ostatniego pełnego sprawdzenia i stan „wynik wymaga ponownego sprawdzenia”. Odczyt nie daje obietnicy natychmiastowej detekcji zmian w innej sesji. Zmiana dokumentu/wersji/waluty/zestawu powiązań/intencji unieważnia odpowiednie wyniki; sama lokalna różnica jest wyliczana ponownie z bieżącej pozycji. Odpowiedź dla niezgodnej uchwyconej revision nie aktualizuje panelu; pozostaje możliwość jawnego sprawdzenia aktualnego stanu. Nie uruchamiać sieciowego porównania po każdym znaku ręcznej edycji.

Wspólny panel **Porównaj / odśwież dane**: lista pozycji z numerem, nazwą, indeksem i statusem, szczegóły wybranego wiersza w trzech kolumnach „Źródło na fakturze / Teraz na fakturze / Teraz w katalogu”. Domyślnie różnice, możliwość pokazania pozostałych pól grupy. Wyświetlać etykiety, walutę i netto/brutto; techniczne tokeny tylko w szczegółach źródeł. Status nie zależy wyłącznie od koloru. Obsłużyć klawiaturę, fokus powrotu po LineId, czytnik ekranu i wirtualizację dużej listy.

## 5. Wymagana realizacja backendu i kontraktu odczytu

**Wniosek z kodu: potrzebne jest rozszerzenie backendu i dodanie kontraktu HTTP compare. Nie potrzeba zmiany architektury, modelu SQL, migracji, zależności lub limitów.** Samo dopisanie React nie zapewni spójnego efektywnego VAT/podstawy ani paczkowego odczytu nieaktywnych produktów.

Planowany POST **`/api/sales-invoices/product-sources/compare`** realizuje wcześniej zaakceptowany kierunek §6/§10 planu etapu 6. Jest odczytem bez DML, zapisu faktury, tworzenia intencji, numeracji i rejestru operacji. POST służy paczce identyfikatorów; zachować NoStore, tenant/session/CSRF i ścisłą walidację DTO. Nie zmieniać semantyki istniejących endpointów.

Proponowany minimalny kontrakt, do uszczegółowienia technicznego w D0/D1:

- Request: opcjonalne InvoiceId+InvoiceVersion jako para dla zapisanego dokumentu, kod waluty oraz 1–200 unikalnych ProductId. Dla nowego Draft para null. Nie przesyłać całego Draft, raw/invalid, cenników, snapshotów uznawanych za zaufane ani grafu kopii.
- Response: komplet wyników po ProductId, bieżąca ProductVersion, status Active/Inactive/Unavailable, aktualny kanoniczny ProductSourceSnapshot dla dostępnego produktu i flagi nierozstrzygniętego VAT; wspólne metadane odczytanej publikacji i wersji preferencji (także null) oraz czas sprawdzenia. Pozycje wiąże z wynikami klient po ProductId, zachowując niezależne S i L każdej linii.
- Uprawnienia: Products.Read i SalesInvoices.Read; dla nowego, niezapisanego formularza również EditDraft. Dla podanego dokumentu sprawdzić tenant/dostęp i wersję przed zwrotem danych. Użytkowe UI 6D dotyczy Draft; compare nie daje prawa edycji. Refresh nadal używa dotychczasowego resolve z EditDraft. Bez nowych praw, bez Products.Write/ChangeActiveStatus.
- Nieodnaleziony i obcy ProductId mają ten sam status Unavailable bez danych; całkowita utrata prawa odczytu to 403 bez części katalogu. Konflikt wersji dokumentu to 409, błędna struktura/ID/waluta/rozmiar paczki to 400 zgodnie z obecnym mapowaniem. Odmowa lub błąd nie ma skutków bazowych.
- Maksimum 200 produktów i odziedziczone 4 000 000 B; domyślny limit kontrolera zachowany. Deduplikacja odczytu produktów nie oznacza scalania pozycji faktury. Odpowiedź tylko dla zadanej waluty, bez opisu katalogowego i pozostałego cennika.

W istniejącym serwisie źródeł współdzielić Load i Snapshot, bez kopiowania reguł VAT do kontrolera/React. Odczyt w chronionej transakcji biznesowej S: autoryzacja → dokument, jeśli dotyczy → ustawienia → publikacja → uporządkowane produkty, ponowna kontrola praw przed zakończeniem. Sprawdzać ochronę zgodnie z aktualnymi helperami, bez otwartej transakcji na czas decyzji użytkownika. Nie używać CheckProduct blokującego odczyt produktu nieaktywnego. Zwykłe list/get produktu zachowują swój kontrakt i niezależność od praw faktur.

Wynik compare nie jest instrukcją, tokenem autoryzacji lub zaufanym snapshotem do zapisu. Dopiero resolve wystawia Selection/ResultDigest. Przed apply klient zestawia jego kontekst ze źródłami pokazanymi do wyboru (z pominięciem nowego losowego ContextId) oraz porównuje wartości **wybranych grup**. Zmiana publikacji/preferencji/produktu między ekranem porównania a resolve wymaga ponownego pokazania danych i świadomego zastosowania; nie wolno cicho przyjąć innej propozycji. Właściwy zapis nadal weryfikuje pełny kontekst na serwerze. To zachowuje PLAN-R01 bez zmiany kontraktu resolve.

Próby zastąpienia compare istniejącym resolve nie spełniają wymagań: resolve wymaga edycji, aktywnego produktu, kanonizuje oczekujące instrukcje i może odmówić odczytu różnic. GET produktów powodowałby N+1 i brak wspólnego rozstrzygnięcia źródeł. Nowy endpoint był już przewidziany w planie 6D; jego konkretny kontrakt i realizacja wymagają przyjęcia niniejszego planu przed implementacją.

## 6. Odświeżanie pojedyncze i zbiorcze

### 6.1. Wybór i zastosowanie

1. **Otwórz porównanie.** Zakończyć edycję przez wspólną editorBarrier, poczekać na convert-price, następnie uchwycić current.current oraz kontekst. Otwarcie panelu samo nie zmienia Draft. Wartość właśnie zakończonego edytora jest zwykłą edycją użytkownika i może już zwiększyć revision.
2. **Wybierz pozycje i grupy.** Wszystkie checkboxy grup domyślnie puste. Pojedyncza akcja wskazuje jedną linię; zbiorcza pozwala przeglądać i odznaczać cały wybrany zestaw także poza bieżącym widokiem. Jawne „zaznacz grupę dla wybranych” pokazuje liczbę celów i lokalnych rozbieżności. Każda pozycja ma własną maskę. Zaznaczenie produktu nie rozciąga się na inne pozycje z tym samym ProductId.
3. **Przygotuj.** Zamrozić plan LineId→ProductId/wersja/grupy i bieżący stan. Sprawdzić prawa, tożsamość pozycji, aktywność, limity, konteksty/receptury i maski. Brak wybranych grup to brak operacji. Resolve dostaje Kind=Refresh, tę samą powiązaną tożsamość produktu, wybrane grupy, wymagane PriorContexts/PriorCopySources. Nie uruchamia Select ani nie usuwa krawędzi kopii.
4. **Rozstrzygnij.** Wykorzystać kanoniczne propozycje serwera. RequiresTaxSelection dotyczy tylko wybranego Vat+Exemption: istniejący wybór VAT, ponowny resolve i ponowny przegląd efektu tej grupy. Nie zapisywać nieznanego kodu/sentinela i nie wybierać fallbacku. Rezygnacja z grupy pozwala zachować dotychczasowy VAT.
5. **Zastosuj raz.** Zweryfikować komplet odpowiedzi, źródła, kontekst i oczekiwaną rewizję. Jedna akcja reducera zmienia wybrane pola i odpowiednie grupy snapshotu, dopisuje kroki/konteksty, zachowuje zależności kopii i usuwa tylko nadpisany raw/invalid. revision +1, savedRevision i serwerowa version bez zmian. Nie wykonuje PUT/POST faktury.
6. **Zapisz później.** Zwykły zapis faktury kanonizuje źródła i sprawdza aktualność/prawa. Po sukcesie konsumowane są wysłane instrukcje; po konflikcie Draft pozostaje, bez automatycznego ponownego resolve/zmiany grup.

Refresh zachowuje ilość (null/0/ujemną/ułamkową), rabat i jego typ, datę sprzedaży, metodę VAT dokumentu, akcyzę, opisy dodatkowe, nabywcę i pozostałe pola bez mapowania. Ręczne wartości **wybranej grupy** zostają świadomie zastąpione; pozostałe pozostają. Price z brakiem wpisu ustawia UnitPrice=null, zachowuje bieżący PriceBasis i aktualizuje cenowy baseline do HasEntry=false. Nowa cena może uczynić dotychczasowy rabat zbyt wysokim — istniejąca walidacja pokaże efekt, bez korekty rabatu.

Wybranie Name nie odświeża Identity lub Price. Wybranie Price nie odświeża VAT. Wybranie Vat+Exemption nie zmienia ceny i metody VAT. Po częściowym Refresh kolejny compare nie zgłasza ponownie przyjętej zmiany danej grupy, ale nadal pokazuje nieprzyjęte zmiany pozostałych grup. Samo odznaczenie grupy nie zmienia jej baseline. Refresh Annex15 korzysta z istniejącego Propose/audytu; pozostałe grupy zachowują stan tej kwalifikacji.

### 6.2. Porcje, atomowość i błędy

Porcje resolve zawierają maksymalnie 200 pozycji, dodatkowo dzielone według rzeczywistych bajtów UTF-8. Dla compare deduplikować ProductId; dla resolve każda linia pozostaje oddzielnym celem z własnym krokiem. Ten sam produkt ma jedną oczekiwaną wersję w planie operacji; kopie snapshotów są niezależne, bez współdzielonych mutowalnych obiektów.

Wykorzystać wzorzec PLAN6C-R03: postęp „rozstrzygnięto X/Y pozycji”, dostępny cancel, kontrola anulowania i aktualności między porcjami, oddanie sterowania przeglądarce. Wszystkie wyniki pozostają poza Draft aż do jednego apply. Błąd drugiej/ostatniej porcji, nieaktywny wybrany cel, zmieniona konfiguracja, usunięty wiersz, niepoprawna odpowiedź lub anulowanie powoduje **zero zmian całego zestawu**. Zachować panel, wybór i zgodne rozstrzygnięcia; pokazać pozycje wymagające ponownego sprawdzenia. Nie oferować milczącego „zastosuj pozostałe”. Użytkownik może jawnie wyłączyć niedostępne cele i zatwierdzić nowy plan.

Atomiczność oznacza jedno zastosowanie w lokalnym formularzu i jeden późniejszy zwykły zapis dokumentu. Nie oznacza jednej transakcji SQL przez wszystkie HTTP ani wspólnego punktu czasowego całej kartoteki. Pomiędzy porcjami źródła mogą się zmienić; zgodność wersji/kontekstów sprawdzana jest przy zastosowaniu dostępnych wyników i ponownie przy zapisie. Nie da się utrzymać blokady źródła od odczytu do kliknięcia użytkownika.

Produkt nieaktywny jest widoczny w panelu, z niedostępnym wyborem Refresh. Nie zmieniać aktywności w tym procesie. Przy utracie Products.Read usunąć bieżące dane katalogowe i wybory z panelu, zachować historyczny S i Draft. Błąd sieci/503 pozostawia stan „nie sprawdzono” i umożliwia nowe informacyjne pobranie. Dla 409 nie przepisywać ProductVersion/InvoiceVersion i nie ponawiać intencji automatycznie. 401/utrata praw dokumentu korzysta z istniejącej ochrony sesji/dokumentu.

## 7. Zmiana waluty

### 7.1. Jedna operacja obejmująca cały dokument

Wybór innego kodu otwiera istniejący dialog, ale odtąd po editorBarrier i uchwyceniu current.current. Kod na fakturze zmienia się dopiero po potwierdzeniu. Pobieranie i dialog nie zmieniają revision, źródeł, kursów ani cen. Wybranie bieżącej waluty to brak operacji.

W dialogu pokazać źródło i proponowaną cenę/typ dla każdej pozycji oraz liczbę pozycji bez propozycji. Wiersze można grupować prezentacyjnie po produkcie, lecz każdy ma własny LineId i zachowaną tożsamość. Ręcznie zmienione ceny są opisane jako zastępowane. Jedno jednoznaczne potwierdzenie **Zmień walutę i zastosuj pokazane ceny** realizuje zaakceptowane §10; nie dodajemy kolejnego pytania o nadpisanie. Nie przenosimy do dialogu waluty domyślnie pustych checkboxów Refresh.

| Przypadek | Propozycja i efekt potwierdzenia |
|---|---|
| Aktywny powiązany produkt ma cenę w nowej walucie | Resolve Refresh wyłącznie Price; zastosować Amount i PriceBasis jako parę oraz cenowy baseline/krok. Nazwa, VAT, podstawa i klasyfikacje bez odświeżenia |
| Cena katalogowa 0 | Pełnoprawna dostępna propozycja, zastosować dokładne zero i jej Net/Gross; nie traktować jak braku |
| Cena Net lub Gross | Zachować typ dostarczony przez katalog. Nie wywoływać convert-price i nie przeliczać poprzedniej ceny |
| Ręcznie zmieniona cena powiązanej pozycji | Pokazać aktualną i nową katalogową z walutami; po potwierdzeniu przyjąć pokazaną propozycję, zgodnie z wcześniej przyjętą zmianą waluty. Później użytkownik może wpisać własną cenę |
| Aktywny produkt bez ceny w nowej walucie | UnitPrice=null, dotychczasowy PriceBasis pozostaje. Brak przyjętej propozycji nie aktualizuje cenowego snapshotu i nie tworzy pozornego Refresh. Odróżnić od jawnego Refresh Price z HasEntry=false |
| Produkt nieaktywny/niedostępny | Brak propozycji, UnitPrice=null, zachowany poprzedni snapshot; bez próby resolve tego celu i bez reaktywacji |
| Pozycja ręczna bez produktu | UnitPrice=null, PriceBasis pozostaje, bez dopisywania powiązania lub snapshotu |
| Kilka linii tego samego produktu | Każda otrzymuje własny krok/propozycję tylko dla ceny, bez scalania ilości lub pozostałych wartości. Odczyt produktu można współdzielić |
| Brak Products.Read | Nadal dostępna zmiana waluty według praw faktury, bez odczytu katalogu; wszystkie ceny puste jak dla ręcznego dokumentu. Dialog jasno pokazuje brak propozycji i techniczną przyczynę |

Jeśli podczas przygotowania utracono Products.Read albo zmieniła się dostępność wcześniej oferowanego produktu, anulować dotychczasowy plan. Można przygotować nowy jawny podgląd bez tych propozycji, dopiero potem ponownie potwierdzić. Nie zmieniać potwierdzonego zestawu cen na same null po cichym błędzie sieci lub 403.

Potwierdzenie jedną akcją reducera:

1. Sprawdza dokumentKey/revision/version, starą i nową walutę, intencję, kontekst sesji i komplet przygotowanych wyników.
2. Ustawia walutę i stosuje wyłącznie pokazane cenowe propozycje; pozostałym liniom ustawia UnitPrice=null. Nie zmienia ilości, VAT, dat, metody VAT ani źródeł innych grup.
3. Usuwa exchangeRates i powiązany raw/invalid kursu. Dla Amount oraz UnitAmount zachowuje rodzaj rabatu i ustawia value=null; Percent i jego raw/invalid pozostają. Zachowuje dotychczasową techniczną obsługę CurrencyReference przy późniejszym zapisie, bez fabrykowania referencji klientem.
4. Czyści raw/invalid **cen wszystkich pozycji** i wyłącznie rabatów kwotowych, które zostały unieważnione. Dotychczasowy ogólny resetPrices czyści również procentowe raw — nowa akcja ma zachować je jako niezmienione dane, w tym błędny tekst. Ilości i inne błędy pozostają.
5. Scala tylko nowe cenowe kroki/konteksty, zachowuje kopie i pozostałe grupy; revision +1, savedRevision bez zmian, bez automatycznego zapisu.

Anulowanie/Escape/przerwanie pobierania lub odrzucenie przez guard nie zmieniają niczego względem stanu po barierze edytora. Gdy stan formularza zmienił się podczas dialogu, zachować nowszą edycję i poprosić o ponowne przygotowanie; nie używać starego renderowanego `d`. Błędy wybranych propozycji powodują odmowę całej zmiany, nie częściowe przełączenie waluty.

### 7.2. Powtórzenia, historia i finanse

PLN→EUR→USD→PLN za każdym razem pobiera/proponuje cenę tej waluty; nie przywraca automatycznie ręcznej ceny, dawnego kursu ani kwotowego rabatu. Każda potwierdzona operacja zwiększa revision raz; anulowana nie zwiększa. Nie odtwarzać historycznej ceny PLN z S jako nowej aktualnej propozycji. Cenowy baseline bez nowo przyjętej propozycji może nadal wskazywać poprzednią walutę i tak ma zostać zapisany/odczytany.

Przy niezapisanym Select/Link/kopii przekazać wymagany prefiks kontekstów i receptur. Częściowy cenowy Refresh dopisać do sekwencji, bez usuwania jej pozostałych grup lub modyfikacji zamrożonej kopii. Kolejne nadpisujące kroki cenowe można porządkować wyłącznie zgodnie z dotychczasowym protokołem i poza zamrożonym retry; plan bazowy nie wymaga takiej optymalizacji. Osiągnięcie 32 kroków daje kontrolowaną odmowę, nie podniesienie limitu. Zmiana źródeł może ujawnić ograniczenie §3.3.

Kalkulator sales-v4 reaguje na nowe wejścia istniejącym mechanizmem. Przy PLN VAT PLN wynika z reguł PLN; przy walucie obcej brak usuniętego kursu może pozostawić handlowe wyniki i brak wymaganego VAT PLN. Uzupełnienie kursu używa obecnego ręcznego edytora. Zachować B2, cztery metody, parytet .NET/React, wyniki częściowe, błędy zbyt wysokiego rabatu i granice techniczne. Bez nowych wzorów, obliczeń kursowych cen, globalnych rabatów lub automatycznego pobrania kursu.

## 8. Stan, bezpieczeństwo asynchroniczne i limity

Nowe akcje reducerowe Refresh/waluty dostają oczekiwane revision/version/documentKey, ID aktywnej intencji, waluty i cele. Callback sprawdza RequestContext po każdym await, reducer ponownie sprawdza własne warunki bez await. Przed dispatch wykonać tę samą czystą walidację planu, aby odmowa zachowała dialog i decyzje zamiast zamknąć je po nieudanym apply. Produkty aktualizować po GUID, nigdy po numerze wiersza/rowIndex.

Dla Refresh walidator odpowiedzi przyjmuje dokładnie żądaną maskę, parę Vat+Exemption i brak innych grup. Sprawdza komplet/unikalność LineId/StepId, Kind/ProductId/wersję/ContextId, formaty i typy wire oraz zachowanie nieobjętych pól. **Nie wymaga**, żeby niewybrana historyczna grupa Price miała walutę bieżącego kontekstu, ani żeby wszystkie grupy miały jedną SourceVersion. Przy wybranej Price kontroluje nową walutę. Rozszerzenie nie osłabia dotychczasowej walidacji Select/Link.

Porównanie nie jest operacją zmiany danych, ale ma własny numer żądania i nie może nadpisać nowszego wyniku. Refresh, Select, Link, waluta i źródłowe kopie korzystają z jednej koordynacji operacji formularza; nie mogą równolegle zastosować wyniku lub ścigać się z zapisem/convert-price. Zapis czeka na zakończenie albo jawne anulowanie przygotowanej operacji. Sama informacyjna awaria compare nie blokuje zapisu zachowanych danych. Nowsza ręczna edycja może unieważnić przygotowany plan; nie jest tracona.

Late saved przyjmuje version i savedRevision wysłanego obrazu. Przy nowszej revision zachowuje ręczne dane/raw/invalid i konsumuje tylko wysłane instrukcje nadal zgodne z sentDraft; nie przywraca usuniętych linii i nie nadaje starego źródła nowemu ręcznemu VAT/currency. Bez automatycznej zmiany wersji oczekujących kontekstów. Niepewne create i operacje połączone zachowują ten sam OperationId i zamrożony payload. Niepewny PUT wymaga ustalenia aktualnego stanu istniejącą ścieżką, bez ponowienia z automatycznie odczytaną wersją. Resolve/compare można pobrać ponownie jako odczyt; samo anulowanie HTTP nie dowodzi cofnięcia późniejszego zapisu faktury.

| Ograniczenie zachowane | Obsługa w nowych operacjach |
|---|---|
| Rzeczywiste linie dokumentu ≤10000 | Refresh/waluta nie dodają linii; preflight nadal kontroluje rzeczywisty dokument |
| Resolve ≤200 pozycji / 4 000 000 B | Podział po liczbie i bajtach z domknięciem potrzebnych receptur/kontekstów |
| Planowany compare ≤200 produktów / 4 000 000 B | Małe requesty po ID i jednej walucie; adaptacyjne porcje, bez pełnej kartoteki |
| Produkt 256 000 B | Bez zmiany; nie służy jako limit całego dokumentu |
| Create/PUT/save-and-approve 8 000 000 B | Pomiar writeDraft po dodaniu kroków i kopii. Nie doklejać snapshotów odtwarzalnych; nie podnosić limitu |
| Kroki ≤32/deklarację, konteksty ≤2000, receptury ≤10000 | Preflight i kontrola końcowa przed apply; pruning tylko nieosiągalnych danych. Komunikat zachowuje edycję i wybory, bez autosave lub obcinania potrzebnego źródła |
| Ilość decimal(22,6), ±9999999999999999.999999 | Brak zmiany przez Refresh/walutę; trwała regresja obu kontroli +1 z S6C-AUD-R01 |
| Cena 22/8; skale rabatu %4/Amount2/UnitAmount8 i kursu12 | ExactDecimal/string/Exact, bez JS Number i cichego zaokrąglania |

Niepodzielny request z wymaganym grafem większy niż limit kończy się czytelną odmową przed wysłaniem. Nie odcinać rodziców kopii, kontekstów lub pól ani nie zapętlać retry. Limitów transportu nie utożsamiać z gwarancją, że dowolny dokument o maksymalnych wszystkich polach zmieści się w 8 MB. S6B-AUD-R03 nadal może oznaczać HTTP 500 zamiast 413 po przekroczeniu body; 6D nie naprawia mapowania i nie omija limitów.

## 9. Decyzje właściciela i konsekwencje architektoniczne

**Nie stwierdzono nowej nierozstrzygniętej decyzji biznesowej, funkcjonalnej, istotnego UX lub bezpieczeństwa wymagającej ponownego wyboru wariantu przez właściciela.** Domyślnie pusty wybór Refresh, grupy atomowe, autonomia, nieaktywność, pełny Select i zachowanie waluty wynikają z przyjętych decyzji. Częstotliwość odczytu po focus, nazwy komponentów, rozmiar strony i sposób pokazania trzech kolumn są szczegółami wykonawczymi.

**Akceptacji wymaga niniejszy szczegółowy plan D0–D7, w tym konkretyzacja nowego odczytowego kontraktu compare z §5, a implementacja wymaga osobnego zlecenia.** To bramka przyjęcia planu, nie nowe pytanie o już przyjęte reguły biznesowe.

| Kwestia do przeglądu planu | Istniejące ustalenie i warianty | Rekomendacja, konsekwencje i wpływ |
|---|---|---|
| Realizacja brakującego compare | Plan etapu przewiduje paczkowy compare. Warianty techniczne: nowy odczyt w serwisie źródeł / N+1 GET / używanie mutacyjnie ukierunkowanego resolve jako compare | Nowy odczyt i addytywny kontrakt HTTP §5. Jeden serwerowy resolver VAT, czytelna nieaktywność i paczki. Nowe testy API/praw; bez zmiany istniejących DTO i danych. To rozszerzenie zgodne z architekturą, nie jej zmiana |
| Nieaktualne niezapisane instrukcje | PLAN-R01/R03 i zamrożone kopie wymagają kontroli wersji. Można zachować konflikt albo budować rekonstrukcję/rebase/historię produktów | Zachować konflikt §3.3; pełny Select nadal osobną świadomą akcją. Brak cichej naprawy i brak nowego zakresu historii. Ograniczenie jawne w UX/testach, bez osłabienia odbiorów 6B/6C |

Nie wymaga się migracji, nowych bibliotek, nowych uprawnień, zmiany modelu domenowego/SQL, formatów snapshotów, historii/approval, algorytmu finansowego ani limitów. Jeśli D0 lub implementacja ujawni konkretną niemożność zachowania tych założeń, przed wykonaniem takiej zmiany przedstawić problem, istniejące ustalenia, warianty, koszt zgodności/danych/bezpieczeństwa i rekomendację. Nie traktować tego warunku jako zgody na rozszerzenie zakresu lub samodzielne podjęcie nowej decyzji właściciela.

## 10. Szczegółowy plan wykonawczy D0–D7

Każdy podpakiet realizować dopiero po akceptacji planu i osobnym zleceniu implementacji 6D. Identyfikatory U/I/P/E/M odsyłają do macierzy §11. Nazwy nowych modułów są robocze, architektura i istniejące konwencje pozostają.

### D0 — kontrakty zachowań i wektory graniczne

- **Zakres/zależności:** zamknięte 6A–6C, niniejszy plan; spisać projekcje S/L/K, pięć grup UI, kontrakt compare i sekwencje bez/z zapisem.
- **Zmiany kodu:** przyszłe testy Domain/Application/kontraktów i Vitest; literalne scenariusze partial Refresh, null/0/HasEntry, PLN→EUR→PLN, niedostępnego VAT oraz nieaktualnych niezapisanych źródeł. Inwentaryzacja istniejących przypadków i ograniczeń, bez zmiany starych oczekiwań.
- **Oczekiwany efekt/ryzyko:** jednoznaczny kontrakt przed UI, bez przeniesienia pełnego applySelection na Refresh i bez obietnicy rebase. Ryzyko pomylenia wersji z wartością ograniczyć jawnymi projekcjami.
- **Testy/zakończenie:** U01–U04/U09, I03/I06; określony kontrakt nowego odczytu i odmowy, brak wymagania migracji/nowego formatu, gotowe wektory niezależne od implementacji.

### D1 — serwerowy odczyt porównawczy

- **Zakres/zależności:** D0; endpoint i implementacja §5, współdzielone ładowanie/snapshot, aktywność i efektywne źródła, tenant/prawa.
- **Zmiany kodu:** `ProductSourceContracts.cs`, `ISalesInvoiceProductSources.cs`, `SalesInvoiceProductSources.cs`, `SalesInvoicesController.cs`; addytywny compare DTO/method/action i odpowiednie testy. Istniejący resolve, zapis, modele i migracje zachowują semantykę.
- **Oczekiwany efekt/ryzyko:** spójny wynik paczki bez DML i N+1, także inactive i brak VAT. Ryzyko ujawnienia katalogu/nieuprawnionej faktury oraz rozbieżnego resolvera ograniczyć autoryzacją i współdzieleniem kodu.
- **Testy/zakończenie:** I01/I02/I04, U02/U03, M01; potwierdzona niezmienność dokumentu/RowVersion/historii/rejestru operacji oraz kontrola prawa przed zakończeniem odczytu. OpenAPI/serializacja zgodne z rzeczywistymi DTO.

### D2 — porównanie i statusy w React

- **Zakres/zależności:** D1; typowany klient i walidator compare, projekcje S/L/K, statusy, pełny panel i odświeżanie informacji po reopen/focus.
- **Zmiany kodu:** nowe moduły porównania/hook/panel w `features/salesInvoices`, rozszerzenie `SalesInvoiceForm`, `LineGrid`/`LineDetails` oraz minimalne style. Bez przeniesienia resolvera VAT do React i bez zmiany ProductDialog.
- **Oczekiwany efekt/ryzyko:** porównanie informacyjne poza Draft, brak dirty i blokady zapisu, jawne stare/niepełne wyniki. Ryzyka: traktowanie touched jako historii, błędna równość liczb, lawina żądań, focus lub renderowanie 10000 paneli.
- **Testy/zakończenie:** U01–U03/U06, P01/P06, E01/E06, M01/M02; reopen pokazuje właściwe różnice z realnego API, bez modyfikacji faktury i bez pełnej kartoteki w pamięci.

### D3 — protokół Refresh i atomowe akcje formularza

- **Zakres/zależności:** D0/D1; typy Refresh, maski, walidacja odpowiedzi, przygotowanie grafu, atomowy reducer i wspólna koordynacja.
- **Zmiany kodu:** `productSelection.ts` lub wydzielony moduł źródeł, `formState.ts`, `useInvoiceProducts.tsx`; korzystanie z `productSources.ts` do write/pruning/kopii, rozszerzenie testów cyklu życia. Zachować czytelne rozdzielenie pełnego Select i maskowanego Refresh.
- **Oczekiwany efekt/ryzyko:** częściowy apply z właściwym baseline i raw, bez usunięcia kopii, ilości lub innych danych. Ryzyka: cena starej waluty w niewybranej grupie, limit kroków, utrata OriginLineId i nowszej edycji po saved.
- **Testy/zakończenie:** U04–U10, I03/I06, P02/P05; niezmienione zamknięte gwarancje 6B/6C oraz poprawna konsumpcja nowych kroków. Odmowa preflight i reducera zachowuje stan.

### D4 — użytkowy Refresh pojedynczy i zbiorczy

- **Zakres/zależności:** D2/D3; akcje z pozycji i listy, zaznaczenia/grupy, VAT, porcje/progress/cancel, jawne błędy.
- **Zmiany kodu:** panel z D2, hook operacji, powiązania kontrolek; testy jednostkowe/E2E i fixture API. Brak dodatkowego endpointu zapisowego.
- **Oczekiwany efekt/ryzyko:** jeden lokalny apply po wszystkich wynikach, indywidualne maski i niezależne kopie tego samego produktu. Ryzyko częściowego zastosowania lub zmiany decyzji po błędzie ograniczyć buforem i zachowaniem pełnego wyboru.
- **Testy/zakończenie:** U04/U05/U08, I03–I06, P02/P03/P05, E02/E03/E06; rzeczywiste kontrolki oraz SQL dowodzą częściowego odświeżenia, zapisu i ponownego porównania bez powtórnego zgłoszenia przyjętej grupy.

### D5 — atomowa zmiana waluty z propozycjami

- **Zakres/zależności:** D1/D3/D4; dotychczasowy dialog rozszerzony o ceny i kontrolę revision, jedna akcja dla całego dokumentu.
- **Zmiany kodu:** `SalesInvoiceForm.tsx`, hook/komponent dialogu waluty, dedykowana akcja i walidacja planu w `formState.ts`, testy. Używać Refresh Price i istniejących kontekstów; nie zmieniać kalkulatora ani modeli kursów.
- **Oczekiwany efekt/ryzyko:** przypadki z §7, null zamiast braku ceny, zero zachowane, rabaty procentowe/raw zachowane, kurs wyczyszczony, anulowanie bez zmian. Ryzyka: stary render `d`, niejawne przeliczenie, utrata procentowego invalid i ciche pominięcie nieudanej propozycji.
- **Testy/zakończenie:** U05/U07/U09/U10, I05/I06, P04/P05, E04/E05; rzeczywista wielokrotna zmiana waluty, save/reopen i VAT PLN zgodne z istniejącymi wektorami.

### D6 — integracja, autoryzacja i pomiary nowych operacji

- **Zakres/zależności:** D1–D5; rzeczywiste React–API–SQL, wyścigi i pomiary 1/100/1000/10000 linii/100000 produktów.
- **Zmiany kodu:** trwałe testy w `xKsef.Tests`, `src/**/*.test.*`, `tests/e2e` i nowym odpowiednio izolowanym zestawie 6D; helpery testowe oparte na przejrzanym hoście 6C. Wyłącznie własne syntetyczne bazy z dowodem własności podczas przyszłej realizacji.
- **Oczekiwany efekt/ryzyko:** dowód działania kontrolek/persystencji i kosztów pełnego apply wielu pozycji. Ryzyka współdzielonych limiterów, guardu hosta, niereprezentatywnych próbek i niepełnego cleanup jawnie rozliczyć.
- **Testy/zakończenie:** wszystkie I/P/E/M; rzeczywisty brak zapisów po anulowaniu/błędzie oraz brak dodatkowych zmian w innych tenantach. Granice pomiarów opisane bez SLA i bez deklaracji zakończenia 6E.

### D7 — obowiązkowa regresja i raport wykonawcy 6D

- **Zakres/zależności:** D0–D6 ukończone, kod zamrożony do końcowych zestawów; pełna bramka §12 i kryteria §14.
- **Zmiany kodu:** wyłącznie konieczne poprawki ujawnionych regresji w zakresie 6D, następnie raport i manifesty; nie otwierać odziedziczonych długów i nie wykonywać niezależnego audytu we własnej sesji implementacyjnej.
- **Oczekiwany efekt/ryzyko:** kompletne rozliczenie względem 6295 z jawnością prób pośrednich. Ryzyko zawyżenia wyniku/pominięcia testów ograniczyć inwentarzem rozłącznych przypadków i pełnymi raportami runnerów.
- **Testy/zakończenie:** wszystkie wymagane zestawy, buildy, kontrole zgodności i cleanup. Status „zaimplementowany i zweryfikowany, oczekuje na osobno zlecony audyt i decyzję właściciela”; bez formalnej zmiany baseline, commita/push i uruchomienia 6E.

## 11. Macierz wymagań i testów

Identyfikatory testów oznaczają planowane zestawy zachowań, nie zadeklarowaną liczbę przyszłych przypadków. U — jednostkowe Domain/React/kontrakty, I — integracyjne API/rzeczywisty SQL, P — standardowy Playwright z kontrolowanym API, E — rzeczywisty React–API–SQL, M — pomiary. Testy mają sprawdzać efekty i niezmienniki, nie wyłącznie powtarzać mapowanie implementacji.

| Wymaganie 6D | Zakres i dowód | Testy / pakiety |
|---|---|---|
| D-F01 Trzy stany | Wszystkie relacje S/L/K; lokalna zmiana, źródło, oba, wartości już zgodne, LinkCreated z początkową różnicą, brak historii gestów po reopen | U01, P01, E01; D0/D2 |
| D-F02 Pełne mapowanie | Każde pole pięciu grup UI, osiem pól Identity, null/zero/brak ceny, Net/Gross, VAT/podstawa/None/dziedziczenie/kwalifikacja; cena starej waluty | U02/U03, I01, P01, E01; D0–D2 |
| D-F03 Wersje i świeżość | Tylko nowa wersja/opis/inny cennik bez różnicy pól; zmienione preferencje przy tej samej wersji produktu; reopen/focus/jawne sprawdzenie; 403/sieć jako nieznany stan | U03/U06, I01/I02, P01/P06, E01/E06; D1/D2 |
| D-F04 Brak automatycznej mutacji | Odczyt/GET/reopen/compare nie zmienia Draft/revision/savedRevision, SQL/RowVersion/historii/operacji; zapis zachowanych danych działa bez compare/Products.Read | U06, I01/I02, P01, E01/E06; D1/D2 |
| D-F05 Refresh jednej linii | Domyślnie brak wyboru; dokładna maska i baseline; Name pozostawia cenę, Price pozostawia VAT, local-only można świadomie zastąpić, pozostałe dane identyczne | U04/U05, I03, P02, E02; D3/D4 |
| D-F06 VAT/kwalifikacja | Atomowe Vat+Exemption, zw→inny i czyszczenie podstawy, niedostępny VAT tylko dla wybranej grupy, jawny wybór/cancel, brak kopiowania audytu Annex15 | U02/U04, I03, P02, E02; D0/D3/D4 |
| D-F07 Wiele niezależnych linii | Różne produkty i różne maski wielu linii tego samego produktu; zaznaczenia poza widokiem; przegląd celu, brak scalania ilości | U04/U08, I03, P03, E03; D3/D4 |
| D-F08 Atomowość porcji | 200/201 i wiele porcji, ostatnia błędna, zmiana produktu/preferencji między porcjami, cancel przed/w trakcie/przed apply, wybory zachowane | U08, I04, P03/P05, E03/E06; D3/D4/D6 |
| D-F09 Nieaktywność i prawa | Inactive widoczny bez Refresh, dezaktywacja po compare/resolve, Read/EditDraft/Deny i brak Write, obcy produkt/faktura, utrata praw podczas odczytu/zapisu | I02/I04, P05/P06, E06; D1/D4/D6 |
| D-F10 Kopie i sekwencje | Saved/unsaved Select→Refresh, Link→Refresh, kopia/kopia kopii→Refresh, waluta, zmiana/usunięcie oryginału i ostatniej zależności, brak mutacji receptur i obcych ID | U09, I03/I06, P02/P05, E02/E05; D3–D6 |
| D-F11 Nieaktualne niezapisane źródła | Stary produkt/kontekst w potrzebnym kroku lub kopii daje kontrolowaną odmowę; Draft zachowany. Brak rebase, cichego przepięcia i obietnicy, że zapis naprawi konflikt | U09, I06, P05, E05/E06; D0/D3/D6 |
| D-F12 Waluta i ceny | Dostępna/brak/0/Net/Gross, ręcznie zmieniona cena, inactive, ten sam produkt w wielu liniach, ręczne linie, brak Read; tylko Price baseline dla przyjętej propozycji | U07, I05, P04, E04; D5 |
| D-F13 Anulowanie/powtórna waluta | Cancel/Escape bez zmian; bieżąca waluta no-op; PLN→EUR→USD→PLN z/bez zapisu, brak przywracania dawnych ręcznych cen/kursów; stare odpowiedzi | U07/U10, I05/I06, P04/P05, E04/E05; D5/D6 |
| D-F14 Finanse | Cztery metody VAT × oba PriceBasis, zero, brak ceny, rabaty %/Amount/UnitAmount, waluty PLN/obca z/bez kursu, wyniki częściowe i VAT PLN. Literalne oczekiwania i istniejące wspólne wektory .NET/React | U05/U07, I05, P04, E04; D0/D5/D6 |
| D-F15 Raw/edytor | Ostatni tekst AG Grid przed porównaniem/Refresh/walutą/zapisem; invalid ceny równej parsowanemu baseline, zachowane invalid ilości/rabatu procentowego/innego wiersza, tylko wybrane pola czyszczone | U05, P02/P04/P06, E02/E04; D3–D6 |
| D-F16 Revision i late saved | Jeden apply +1, odmowa/odczyt bez +1; zapis revN z edycją revN+1 i usunięciem linii, kanoniczne metadane bez nadpisania wartości, kolejny PUT nie odtwarza kroków | U06/U10, I06, P05, E05; D3/D5/D6 |
| D-F17 Izolacja odpowiedzi | Sesja/tenant A→B→A/trasa/dokument/waluta/LineId/intencja/revision/version; odpowiedzi odwrotną kolejnością, po cancel, po ponownym otwarciu panelu | U06/U10, I02, P05, E06; D1–D6 |
| D-F18 Limity i R01 | Ilość max i pierwsze +1 poza zakresem z 6C nadal odrzucane na obu poziomach; 10000 linii, 32/33 kroków, 2000/2001 kontekstów, 10000/10001 receptur, granice bajtowe i niepodzielny graf | U08/U09, I04/I06, P03/P05, E03/E05, M03; D3/D6 |
| D-F19 Historia/idempotencja | Create/PUT/save-and-approve→GET/reopen, późniejszy zwykły PUT, approve/unapprove i historia bez odczytu katalogu, stare formaty/replay, niepewny wynik po COMMIT z zachowanym kluczem/payloadem | I05/I06, P05, E02/E04/E05; D3/D6/D7 |
| D-F20 Wydajność/UX | Katalog 100 tys., pełny Refresh i waluta 1/100/1000/10000 linii, jeden/wiele produktów, długie kopie; rzeczywisty postęp/cancel, wirtualizacja, klawiatura/fokus i brak N+1 | M01–M03, P03/P06, E03/E04; D2/D4–D6 |

### Minimalne rzeczywiste ścieżki E

- **E01:** zapisać powiązaną fakturę, zmienić produkt, ponownie otworzyć React, odczytać status i trzy wartości; SQL faktury bez zmiany do jawnego zapisu. Osobno zmiana tylko wersji/opisu/innej ceny i zmiana preferencji przy niezmienionym produkcie.
- **E02:** zmienić lokalnie nazwę/cenę/klasyfikację, kontrolkami wybrać wyłącznie Name albo Price, zastosować, zapisać, otworzyć ponownie; sprawdzić SQL grupowych wersji, brak zmian rabatu/ilości/dat oraz kolejne porównanie. Wariant VAT/podstawy i raw aktywnego edytora.
- **E03:** zbiorczy wybór wielu linii i co najmniej 201 celów, różne maski i ten sam produkt; rzeczywiste porcje, cancel/błąd późnej porcji bez częściowej zmiany, następnie skuteczny apply/save i kontrola SQL wszystkich celów.
- **E04:** rzeczywisty dialog waluty dla mieszanego dokumentu: cena 0/netto/brutto/brak, ręczna i nieaktywna pozycja, lokalnie zmieniona cena i rabaty trzech typów; cancel i potwierdzenie, ręczne uzupełnienie/kurs, save/reopen, wyniki .NET/React i baseline ceny.
- **E05:** nowe źródło→kopia→Refresh/waluta→ręczna edycja→zapis; kopia kopii i usunięcie oryginału, late saved, utrata odpowiedzi po rzeczywistym COMMIT, identyczny retry i brak podwójnego zastosowania. Osobno oczekiwany konflikt starego potrzebnego źródła.
- **E06:** faktyczne odmowy API/praw/tenanta, zmiana produktu po compare i po resolve, zmiana preferencji/publikacji, utrata Read, nieaktywność i zmiana sesji. Dane zachowane, obcy tenant bez odczytu/zmiany.

W E operacje użytkowe muszą używać rzeczywistych przycisków, checkboxów, komórek AG Grid i dialogu waluty. API/SQL służy do setupu, kontrolowanych zmian źródła, istniejących czynności niewystawionych w UI i niezależnego potwierdzenia persystencji. Sam fetch z konsoli albo dispatch reducera nie jest dowodem działania kontrolki. Historyczne ograniczenia współdzielonych fixture i lokalnego hosta pozostają jawne.

## 12. Plan pełnej obowiązkowej regresji

Poniższe czynności należą dopiero do przyszłej implementacji i jej weryfikacji; **nie wykonano ich w tej sesji**.

1. Zamrozić zmienione źródła i zinwentaryzować przypadki względem commita wejściowego oraz formalnego **6295/6295**. Zapisać nowe/zmienione/przemianowane/usunięte przypadki z uzasadnieniem; nie osłabiać dotychczasowych asercji. Przypadki dodatkowych audytów nie wchodzą automatycznie do wyniku.
2. Pełne .NET z `xKsef.Tests/xKsef.Tests.csproj`, dokładnie `FullyQualifiedName!~xKsef.Tests.Wpf.` i istniejącym `xKsef.Tests/GusQuota.Sql.runsettings`. Punkt odniesienia 4771, w tym dotychczasowe 13 quota SQL; nie wyłączać całego projektu ani targetu Windows. Obejmować Domain/Application/Infrastructure/API/SQL/bezpieczeństwo, stare formaty, transakcje, idempotencję, migracje i gwarancje zamkniętych audytów.
3. Oddzielnie GUS offline 13 z `xKsef.GusBir.ManualTests`, filtr klasy `GusBirLoginOnlySafetyTests`. **Nie używać** `GusBir.LoginOnly.runsettings` do tego zestawu — plik włącza próbę live. Live flagi wyłączone.
4. Pełne `npm.cmd --prefix xKsef.Web test`: security diagnostics i Vitest, punkt odniesienia 1110. Bez mieszania celowanych powtórzeń z liczbą końcową.
5. Cały standardowy Playwright przez `playwright.config.ts`, punkt odniesienia 362; jeden pełny przebieg, retries=0, bez sumowania shardingów/prób wybiórczych jako zastępstwa. Zachować trace/screenshot niepowodzeń i wykazać testy kontrolek 6D.
6. Wszystkie rzeczywiste React–API–SQL: dotychczasowe VAT 4 + katalog 13 + 6B 5 + 6C 17 = **39**, następnie nowe 6D w rozłącznym zestawie. Wykorzystać istniejące konfiguracje VAT/produktów/6B/6C i nową konfigurację 6D, bez policzenia tego samego spec w dwóch zestawach. Pełna lista przypadków z raportów, nie tylko exit code.
7. Build rozwiązania .NET i React/TypeScript/Vite, istniejące kontrole licencji i diagnostyki, sprawdzenie zgodności modelu EF ze wszystkimi 25 istniejącymi migracjami i braku niezamówionych zmian migracji/formatów. Nie generować migracji tylko dlatego, że rozszerzono HTTP. Wszystko na izolowanych zasobach; sprawdzanie modelu nie upoważnia do operacji bazy roboczej.
8. Kontrola Git i kompletności nowych trwałych testów/helperów, `git diff --check` i jawna kontrola whitespace nowych plików (samo diff nie obejmuje untracked). Raporty TRX/JSON/trace, polecenia, wersje środowiska, manifesty i ograniczenia zachować poza produkcyjnymi źródłami. Nie publikować sekretów, baz, keyringów i surowych artefaktów do Git.

Końcowy oczekiwany warunek: wszystkie dotychczasowe obowiązkowe przypadki i nowe przypadki 6D zaliczone, **0 nowych błędów/pominięć/flaky**. Nie wpisuje się dziś docelowej liczby nowych testów ani nie ustanawia nowego baseline. Zmiana kodu po zamrożeniu wymaga ponownego wykonania dotkniętych kontroli i końcowej bramki na spójnym stanie. Nie sumować powtórzeń ani asercji jako przypadków.

Przyszłe testy bazowe korzystają wyłącznie z własnych losowych syntetycznych baz, z dowodem własności przed migracją i sprawdzeniem hosta/PID/połączenia SQL, osobnym keyringiem i zablokowanymi zewnętrznymi wywołaniami. Przejrzeć istniejący helper `tests/stage6c/host` przed ponownym użyciem. Cleanup tylko własnych zasobów, również po błędzie; ścieżki/PID/nazwy weryfikować przed usunięciem. Limiterów/retry nie zwiększać w odpowiedzi na 429; raportować próbę i zwykłe odnowienie okna. WPF zachowany bez wykonań jego specyficznych testów, bez uznania problemów za naprawione.

## 13. Pomiary i ryzyka

### 13.1. Pomiary 6D

| ID | Próba i metryki | Kryterium oceny i granica dowodu |
|---|---|---|
| M01 | Katalog 100000 produktów dużego tenanta i mniejsze inne tenanty, porównanie 1/200/201/wielu produktów, dziedziczony VAT, ceny tylko zadanej waluty. HTTP UTF-8 request/response, czas, komendy EF i osobno rundy protokołu SQL/applock, liczba pobranych rekordów | Koszt zależy od paczek i żądanych źródeł, bez N+1 na linię i pobierania całego katalogu/cennika. Osobno rozliczyć blokady, autoryzację i powtórzone produkty; nie obiecywać stałej liczby wszystkich komend bez pomiaru |
| M02 | Dokument 1/100/1000/10000 linii, jeden produkt i różne produkty. Pełne porównanie, **pełny zbiorczy Refresh i zmiana waluty**, czas przygotowania/resolve/reducer/render/save/reopen, liczba DOM rows, responsywność/cancel, heap przed/po | Nie zastępować pełnego apply zmianą jednej linii. Zachowana wirtualizacja i dostępny postęp/anulowanie między porcjami. Próbka heap nie jest szczytem ani alokacjami; warunki hosta i równoległych procesów zapisane |
| M03 | Realne writeDraft i resolve z częściowymi grupami, wieloma walutami/krokami i kopią kopii, w tym niepodzielny duży graf; bajty przed/po serializacji, liczba kontekstów/receptur, czas kanonizacji | Limity §8, brak obcięcia grafu i bezpieczna odmowa. Przyjęty dokument nie dowodzi obsługi dowolnych jednocześnie maksymalnych pól. Koszty dużych odpowiedzi/alokacji 6B pozostają ostrzeżeniem, nie są zamknięte przez te próbki |

Pomiary mają obejmować powtórzenia z podaniem liczby i wyników, warunki zimnego/ciepłego odczytu, osobne czasy etapów i niepowodzenia. Nie ustanawia się arbitralnego SLA, nowej infrastruktury cache ani benchmarku produkcyjnego. To pomiary nowych ścieżek 6D; pełna przekrojowa weryfikacja całego etapu pozostaje 6E.

### 13.2. Rejestr ryzyk

| Ryzyko | Ograniczenie i dowód |
|---|---|
| Refresh użyje pełnego Select i nadpisze ręczne pola | Osobna maskowana akcja, pięć grup UI, U04/I03/E02; brak wyboru domyślnego |
| Porównanie pokaże tylko wersję lub pominie konfigurację | S/L/K według wartości, osobne metadane, wspólny Snapshot/ResolveProduct, U01–U03/I01 |
| Stan invalid zostanie zastąpiony starą sparsowaną liczbą | Projekcja raw przed porównaniem; czyszczenie tylko nadpisanych pól, U05/P02/P04 |
| Zmiana waluty zgubi nowszą edycję i procentowy rabat/raw | editorBarrier/current.current, guard wersji/revision, dedykowany reducer zamiast ogólnego resetPrices, U07/U10/E04 |
| Wiele porcji zastosuje tylko część planu | Bufor, wspólny stan źródeł, preflight przed apply i reducer, anulowanie/ostatni błąd P03/E03 |
| Nowe źródło naruszy zamrożone kopie lub retry | Istniejący graf/pruning/OriginLineId, brak modyfikacji współdzielonych receptur i zamrożonych payloadów, U09/I06/E05 |
| Użytkownik uzna compare za gwarancję aktualności do zapisu | Czas sprawdzenia, status przestarzałości, kontrola kontekstu przy resolve i przy zapisie, brak obietnicy wspólnego punktu czasowego wszystkich paczek |
| Konflikt niezapisanego źródła zostanie „naprawiony” zmianą wersji | Jawna granica §3.3, odmowa bez zmian, I06/E05; bez zmiany hashy i osłabienia ochrony |
| Cofnięcie praw ujawni nowy katalog lub zablokuje historię | Oddzielne prawa compare/Refresh/zwykłego dokumentu, czyszczenie tylko bieżących danych katalogowych, I02/E06 |
| Rozmiar/graf uniemożliwi operację mimo 10000 linii | Adaptacyjne porcje i jawne nieredukowalne limity, M03; bez automatycznego podnoszenia limitów, obcinania i autosave |
| Regresja R01 w koordynacji wspólnych operacji | Dotychczasowe trwałe przypadki +1/max i atomowej odmowy pozostają obowiązkowe, U08/P05/E05 |
| Lokalne pomiary zostaną opisane jako gotowość całego etapu | Jawne ograniczenia M01–M03, zachowanie ostrzeżeń/nieudanych prób i osobny status 6E |

Istniejące ostrzeżenia NU1510/NU1902/NU1903, duży bundle Vite, ostrzeżenia Node oraz ograniczenia dowodowe reaudytów pozostają. Niniejsza analiza nie jest nowym audytem zależności, bezpieczeństwa wszystkich zapytań ani wszystkich harmonogramów współbieżności. Otwarte Low i Deferred zachowują dotychczasowe warunki wznowienia.

## 14. Jednoznaczne kryteria zakończenia 6D

1. D-F01–D-F20 mają trwałe testy i dowody z właściwych warstw. S/L/K obejmuje wszystkie mapowane pola, prawidłowo rozróżnia null/zero/brak ceny, lokalną zmianę, źródło, nieaktywność i zmianę tylko wersji.
2. Paczkowy compare działa z rzeczywistym backendem, wspólnym resolverem i prawami. Jest informacyjny, bez zapisu/dirty i bez N+1. Reopen i dłuższa praca mają jawny model świeżości; błąd odczytu nie udaje braku zmian i nie blokuje zwykłego dokumentu.
3. Pojedynczy i zbiorczy Refresh domyślnie niczego nie zaznaczają, stosują dokładnie wybrane grupy, aktualizują wyłącznie ich baseline, zachowują ręczne pola poza maską i wszystkie niemapowane dane. Kolejny compare potwierdza częściowy efekt.
4. Porcje mają działający postęp/cancel i jedno atomowe zastosowanie; błąd lub konflikt dowolnego wybranego celu zachowuje cały Draft oraz wybory. Powtórzony ProductId nie scala linii ani ich decyzji.
5. Rzeczywisty dialog waluty realizuje całą macierz §7, cenę zero/Net/Gross/brak ceny, ręczne i nieaktywne pozycje, procentowe/kwotowe rabaty, czyszczenie kursu, anulowanie i wielokrotne zmiany. Zmienia tylko cenowe źródła przyjętych propozycji. Bez konwersji katalogowych cen kursem.
6. Raw/invalid, aktywny edytor, fokus/klawiatura, szczegóły i wirtualizacja są zweryfikowane rzeczywistymi kontrolkami, w tym ostatni wpis przed operacją i zachowanie invalid ilości/rabatu procentowego.
7. Guardy sesji/tenanta/dokumentu/revision/version/intencji odrzucają stare odpowiedzi. Late saved konsumuje tylko wysłane instrukcje bez utraty nowszej edycji. Niepewne wyniki i identyczny retry zachowują istniejącą semantykę.
8. Zamknięte gwarancje 6B kopii/receptur i S6C-AUD-R01 pozostają zachowane; sekwencje Select/Link/Refresh/waluty/kopii mają dowód. Potrzebne nieaktualne źródło nadal daje kontrolowany konflikt bez rebase.
9. Uprawnienia, izolacja, kontrola źródeł do COMMIT, limity i finanse nie są osłabione. Zwykły zachowany dokument działa bez Products.Read, aktualności i aktywności produktu; historia i stare replay nie pobierają bieżącego katalogu.
10. Save/GET/reopen i rzeczywisty SQL potwierdzają wartości/grupowe wersje, niezależność kopii oraz brak skutków po odmowie. Stare formaty i historyczne dane bez przepisywania; brak niezamówionej migracji/modelu/zależności/limitów.
11. Pełna regresja §12 na spójnym końcowym stanie, poprawne buildy i kontrole, jawny przyrost do formalnych 6295, 0 nowych niepowodzeń/pominięć/flaky. Pomiary §13 obejmują pełne nowe operacje, z ograniczeniami i bez SLA.
12. Raport wykonawcy z listą zmian, macierzą pokrycia, surowymi wynikami/manifestami, próbami pośrednimi, ograniczeniami i cleanup. Bez automatycznego odbioru 6D/etapu 6 lub zmiany baseline. Kolejny krok: osobno zlecony niezależny audyt i decyzja właściciela; 6E pozostaje poza zleceniem.

## 15. Końcowy stan tej sesji i punkt zatrzymania

Zakres zrealizowany w tej sesji: zweryfikowano stan wejściowy, przeanalizowano rzeczywisty kod i obowiązujące decyzje, przygotowano plan D0–D7, wymagania/testy/ryzyka i kryteria. Wyniki 6295/6295 są **przytoczonym formalnym baseline**, nie wynikiem nowego uruchomienia. Nie wykonano testów, buildów, bazy, live KSeF/GUS, implementacji ani niezależnego audytu.

Zweryfikowany końcowy stan Git (ponowiono także odczyt rzeczywistego zdalnego master):

```text
Gałąź: master
HEAD = master = origin/master = 4c70b60876508f112da557c39e58d79883213732
Rzeczywisty origin/master: zgodny przy świeżym odczycie w tej sesji
?? docs/Stage6DImplementationPreparation.md
Staging: pusty
Zmiany śledzonych plików: brak
Commit/push: nie wykonano
```

Kontrola dokumentu: 20 unikalnych D-F01–D-F20, wszystkie lokalne odsyłacze Markdown istnieją, brak końcowych białych znaków i uszkodzonych znaków kodowania, pojedynczy końcowy znak nowej linii. Sprawdzono także nowy nieśledzony plik przez `git diff --no-index --check`; brak błędów whitespace. Git zgłasza istniejącą politykę przyszłej konwersji LF→CRLF. Nie są to testy aplikacji ani nowy wynik regresji.

Jedynym nowym plikiem jest niniejszy plan; nie aktualizowano AGENTS.md ani historycznych rejestrów odbiorów. Ich status „6D nierozpoczęte” opisuje moment przed niniejszym zleceniem; obecnie zakończono przygotowanie planu, **implementacja nadal nierozpoczęta**. 6A/6B/6C i S6C-AUD-R01 pozostają zamknięte, 6E nierozpoczęte, etap 6 nieodebrany, baseline 6295/6295 bez zmian.

**Praca zatrzymana po przygotowaniu dokumentu. Do decyzji właściciela: akceptacja planu, w tym addytywnego odczytu compare, oraz osobne zlecenie implementacji 6D.** Nie ma dodatkowej listy nierozstrzygniętych decyzji biznesowych do ponownego zatwierdzania.
