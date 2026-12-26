# Formalny odbiór 6D — decyzja właściciela 2026-12-26

Właściciel z datą **2026-12-26 formalnie akceptuje i zamyka etap 6D** na podstawie implementacji, audytu, poprawek i [niezależnego reaudytu 2026-12-23](Stage6DIndependentReaudit20261223.md). **S6D-AUD-R01 i S6D-AUD-R02 zostają formalnie zamknięte.** Właściciel jawnie akceptuje pozostawienie **S6D-REAUD-R01 Low, obserwacja REM-O01, jako otwartego problemu nieblokującego odbioru**. Nie uznaje go za naprawiony.

**Nowy formalny baseline: 6472/6472, +177 względem 6295/6295.** 6A–6D są formalnie zamknięte; **6E pozostaje nierozpoczęte, cały etap 6 nieodebrany**. Ten dokument zapisuje rzeczywistą datę decyzji właściciela, nie cofa jej do daty reaudytu.

## 1. Zweryfikowana podstawa i zgodność repozytorium

Przed zmianami dokumentacji potwierdzono zgodność **1275/1275** plików stanu objętego reaudytorem, bez dodatkowych lub brakujących nieignorowanych plików. Kod aplikacji, istniejące testy, konfiguracje, kontrakty, model, migracje i zależności nie różnią się od tego stanu. Dlatego zgodnie ze zleceniem właściciela **nie ponawiano pełnej regresji**, buildów, audytu ani operacji bazowych.

| Manifest / zbiór | Wynik kontroli na wejściu odbioru |
|---|---:|
| Źródła i dokumentacja reaudytu | 1275/1275 |
| Dowody niezależnego reaudytu | 426/426 |
| Historyczne dowody implementacji | 3764/3764 |
| Historyczne dowody pierwszego audytu | 421/421 |
| Historyczne dowody poprawek | 435/435 |

Dowód: [weryfikacja wejściowa](../artifacts/stage6d-acceptance-20261226/entry-verification.json). HEAD, lokalny origin/master i rzeczywisty zdalny master na wejściu wskazywały **`4c70b60876508f112da557c39e58d79883213732`**, gałąź master, staging pusty. Zastane niezacommitowane pliki stanowią dokładnie zweryfikowany pakiet 6D i jego raporty; nie stwierdzono obcych zmian. [Stan Git na wejściu](../artifacts/stage6d-acceptance-20261226/git-entry.txt), [kontrola zdalna](../artifacts/stage6d-acceptance-20261226/remote-before.json).

Odczyt sieciowy w sandboxie odmówił połączenia przez lokalne proxy; dozwolony odczyt poza tym ograniczeniem potwierdził zgodność. Nie wykonywano fetch, merge, rebase ani zmiany historii w celu uzyskania zgodności.

## 2. Historia weryfikacji i formalne zamknięcie ustaleń

| Pakiet / ocena | Wynik i znaczenie | Dowód |
|---|---|---|
| Implementacja 6D, 2026-12-22 | 6416/6416; +121 do ówczesnego formalnego 6295; bez automatycznego odbioru | [Raport wykonawcy](../artifacts/stage6d-implementation/Stage6DImplementation20261222.md) |
| Pierwszy niezależny audyt | 6416/6416; dodatkowe **78/81**, dwa ustalenia R01 Medium i R02 Low | [Audyt](Stage6DIndependentAudit20261222.md) |
| Poprawki, 2026-12-23 | 6472/6472; +56 do implementacji; wykonawcze red/green, REM-O01 zachowane jako nierozstrzygnięte | [Raport poprawek](Stage6DRemediation20261223.md) |
| Niezależny reaudyt, 2026-12-23 | 6472/6472; powtórzone pierwotne próby **81/81**, nowe **22/25**; R01/R02 skutecznie poprawione, nowe nieblokujące Low S6D-REAUD-R01 | [Reaudyt i ograniczenia](Stage6DIndependentReaudit20261223.md) |
| Decyzja właściciela, 2026-12-26 | **6D zaakceptowane i zamknięte, R01/R02 formalnie zamknięte**, Low S6D-REAUD-R01 otwarte i zaakceptowane jako nieblokujące | Niniejszy raport |

| Identyfikator | Klasyfikacja historyczna | Formalna decyzja 2026-12-26 |
|---|---|---|
| **S6D-AUD-R01** | Medium, wcześniej blokujące; utrata ręcznie wpisanej nazwy | **Zamknięte po potwierdzonej poprawce**. Usunięto publikowanie zmiany formularza w input capture przed wartością edytora; touchLine jest idempotentne. Niezależne red/green odtworzyło pustkę/starą nazwę przed poprawką i zachowanie wpisu po niej, bez fallbacku nazwy |
| **S6D-AUD-R02** | Low; zmiana niewybranych grup snapshotu przez niespójną odpowiedź | **Zamknięte po potwierdzonej poprawce**. Lokalny zamrożony baseline żądania, kontrola wire i niezależna kontrola apply zachowują niewybrane grupy z wersjami i pochodzeniem; formularz, zapis, GET i SQL potwierdzone |
| **S6D-REAUD-R01 / REM-O01** | Low, nieblokujące; utrata aktywacji przycisku szczegółów | **Otwarte, nienaprawione; właściciel akceptuje nieblokujący charakter**. Pełny opis i dowody zachowano w [rejestrze otwartych ustaleń](OpenFindings.md) |

Historycznych raportów, ich rekomendacji i manifestów nie przepisano. Wcześniejsze „nieodebrane” i „do poprawek” opisują historię zastąpioną aktualną decyzją formalną, a nie usunięte dowody.

## 3. Przyjęty zakres 6D

Przyjęto **D0–D7, D-F01–D-F20, PLAN6D-R01–R04 i dwanaście kryteriów zakończenia** [zaakceptowanego planu](Stage6DImplementationPreparation.md), w zweryfikowanym zakresie i wraz z opisanymi ograniczeniami. Obejmuje to odczytowy paczkowy compare, model S/L/K i świeżość wyniku, jawny częściowy Refresh, atomowe grupy i porcje, postęp/cancel, dialog zmiany waluty z cenami w nowej walucie, istniejący zapis/GET/SQL oraz pomiary pełnych operacji do 10000 linii/100000 produktów.

Zachowano A1–A6, PLAN-R01–R05, niezależne create/LinkCreated i pełny Select, ręczną autonomię faktury, zamrożone kopie/receptury i zamknięte S6C-AUD-R01. Wybór VAT pozostaje decyzją użytkownika, bez interpretacji prawa. PLAN6D-R01 — pełny widoczny efekt grupy, R02 — spójność porcji, R03 — rozróżnienie stanów cen/dostępu, R04 — jawna odmowa konfliktu niezapisanego źródła bez rebase pozostają wiążące.

Odbiór przyjmuje dowody aktywnego edytora, raw/invalid, persystencji, finansów i limitów, **z jawnym wyjątkiem nieblokującej utraty kliknięcia S6D-REAUD-R01**. Nie jest deklaracją braku wszystkich problemów interakcji ani formalnym odbiorem całego etapu 6.

## 4. Nowy formalny baseline i oddzielne próby audytowe

| Rozłączny zestaw | Poprzedni formalny 6C | Implementacja 6D | Nowy formalny 6D | Przyrost do 6C |
|---|---:|---:|---:|---:|
| .NET bez dokładnego namespace `xKsef.Tests.Wpf.` | 4771 | 4786 | **4786** | +15 |
| GUS offline | 13 | 13 | **13** | 0 |
| React/Vitest | 1110 | 1181 | **1223** | +113 |
| Standardowy Playwright | 362 | 375 | **383** | +21 |
| Rzeczywiste React–API–SQL | 39 | 61 | **67** | +28 |
| **Razem** | **6295/6295** | **6416/6416** | **6472/6472** | **+177** |

Przyrost poprawek względem implementacji to **+56 = React +42, standardowy UI +8, real +6**. Standardowy Playwright ma jeden pełny przebieg, retries=0; wszystkie końcowe zestawy obowiązkowe mają zero błędów, pominięć i flaky. Real: VAT 4 + 6A 13 + 6B 5 + 6C 17 + 6D 28 = 67. Wyłączenie dotyczy dokładnie namespace `xKsef.Tests.Wpf.`, nie całego projektu Windows ani testów współdzielonych. Osobne 13 GUS offline nie jest dublowaniem 13 quota SQL wewnątrz .NET.

| Zbiór poza baseline | Formalnie przyjęta ewidencja |
|---|---|
| Pierwotne 81 prób audytowych powtórzonych w reaudycie | **81/81**, zachowane znaczenie scenariuszy |
| Nowe próby reaudytowe | **22 zgodne / 25 wykonanych**; trzy niezgodne wykonania dotyczą jednego otwartego Low S6D-REAUD-R01 |
| Inne powtórzenia, red/green i historyczne próby | Zachowane osobno, bez doliczania; pierwotny audyt miał 78/81, nie 81/81 |

**Dodatkowych prób nie włączono do 6472. Nie przepisano 22/25 na wynik całkowicie zielony.** Zgodność potwierdza [inwentarz 6472 wykonań](../artifacts/stage6d-reaudit/official-cases.json) i [wielozbiorowe porównanie baseline oraz wyników dodatkowych](../artifacts/stage6d-reaudit/results-summary.json). Wszystkie 6295 wcześniejszych formalnych rejestracji zachowano, bez usuwania i deduplikowania parametryzacji.

## 5. Otwarte ustalenia i zachowane ograniczenia

Aktualny [rejestr otwartych ustaleń](OpenFindings.md) zachowuje:

- **S6D-REAUD-R01 / REM-O01 — Low, nieblokujące, otwarte, nienaprawione**, akceptacja właściciela 2026-12-26.
- **S6B-AUD-R03 — Low, nieblokujące, otwarte**, HTTP 500 zamiast 413 po przekroczeniu body, poza zakresem poprawek 6B/6D.
- **OPT1-AUD-R01 — Low, nieblokujące, otwarte**, z dotychczasowym warunkiem ponownej analizy przy aktualizacji EF Core lub zmianie objętych zapytań.
- **4C-REAUD-R01 — Low, nieblokujące, otwarte**, diagnostyka niepoprawnego historycznego rabatu globalnego, do wznowienia odłożonego 4B-B.

**4B-B pozostaje Deferred**. Przyszła ocena wydajności/współbieżności BigInteger, ograniczenia R05, ostrzeżenia kompilacji/zależności, lokalny charakter pomiarów oraz brak SLA pozostają. WPF pozostaje definitywnie poza rozwojem i obowiązkową regresją; jego nierozwiązanych problemów nie uznano za naprawione.

REM-O01 odtworzono naturalnie przy CPU4 oraz kontrolowanym preview; nazwa i dane są zachowane, retry otwiera panel. Wymiana elementu pomiędzy zdarzeniami wskaźnika wyjaśnia utratę aktywacji. Dokładne przypisanie konkretnego historycznego renderu do jednej odpowiedzi preview pozostaje hipotezą; nie zmierzono częstości produkcyjnej. Dodatnie ponowienia nie zamykają ustalenia. Właściciel przyjmuje te ograniczenia i pozostawienie Low, nie zapewnienie całkowicie bezbłędnej interakcji.

Nie zmieniono przy odbiorze kodu aplikacji ani istniejących testów, kontraktów, modelu, 25 migracji, zależności, finansów, ochrony poświadczeń i limitów. Zachowano 10000 linii, resolve/compare 200 celów/4000000 B, create/PUT/save-and-approve 8000000 B, 32 kroki, 2000 kontekstów i 10000 receptur. Nie uruchamiano usług, bazy roboczej/produkcyjnej ani live KSeF/GUS. Nie wykonano migracji i wdrożenia.

## 6. Dokumentacja, publikacja i końcowa weryfikacja

W sesji odbioru zaktualizowano wyłącznie dokumentację: AGENTS.md, XKSEF_CONTEXT.md, Stage6Acceptance.md, Stage6ProductCatalogImplementationPlan.md, Stage6ProductCatalogAnalysis.md i Stage6DImplementationPreparation.md; dodano niniejszy raport oraz OpenFindings.md. Historyczne raporty implementacji, audytu, poprawek i reaudytu pozostają niezmienione. Manifesty historyczne zachowują pierwotne hashe; różnice bieżących dokumentów odbiorowych rozlicza [kontrola zakresu odbioru](../artifacts/stage6d-acceptance-20261226/precommit-verification.json).

Właściciel jawnie zlecił jeden commit całego zweryfikowanego pakietu 6D i dokumentacji odbiorowej, z dokładnym komunikatem:

```text
Complete and formally accept Stage 6D product catalog refresh and currency change
```

Zlecona publikacja to zwykły push do origin/master, bez force. Rzeczywisty hash, wynik push oraz porównanie HEAD, lokalnego origin/master i świeżego odczytu rzeczywistego origin/master zapisuje [końcowy dowód repozytorium](../artifacts/stage6d-acceptance-20261226/repository-final.json) i podsumowanie przekazane właścicielowi. Hash nie jest wpisywany samoodwołująco do treści własnego commita.

Surowe artefakty i manifesty pozostają lokalnie w ignorowanym artifacts/, zgodnie z istniejącą konwencją projektu; ten commit nie dodaje ich masowo do Git. Odtworzenie wszystkich lokalnych dowodów na innym komputerze wymaga ich osobnego zachowania/przekazania. Dokumenty raportów i kod pakietu są publikowane w commicie. Nie usuwano historycznych dowodów ani cudzych zasobów. Odbiór nie tworzył nowych hostów, baz i keyringów; potwierdzenia cleanup reaudytu zachowano.

## 7. Jednoznaczny punkt wznowienia

**6A, 6B, 6C i 6D formalnie zamknięte. Cały etap 6 pozostaje nieodebrany. 6E nierozpoczęte — oczekiwanie na osobne zlecenie właściciela.** W sesji formalnego zamknięcia nie analizowano, nie przygotowywano ani nie implementowano 6E. Przyjęcie Low nie zleca jego naprawy w tej sesji.
