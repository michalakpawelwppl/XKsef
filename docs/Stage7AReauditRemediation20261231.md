# Druga runda remediation 7A — 2026-12-31

**S7A-REAUD-R01 i S7A-REAUD-R02 poprawione wykonawczo. Pełna regresja 6715/6715: +9 do 6706/6706 i +208 do formalnego baseline 6507/6507, który pozostaje bez zmian.** Ustalenia wymagają osobno zleconego niezależnego reaudytu; nie zostały formalnie zamknięte. Odbiór 7A nadal wstrzymany, cały etap 7 nieodebrany, 7B–7J nierozpoczynane.

## 1. Zlecenie, rola i identyfikacja

Właściciel zlecił wyłącznie poprawę dwóch Low z [reaudytu](Stage7AReaudit20261231.md) i procedurę M7-A. To sesja wykonawcza remediation, **nie niezależny reaudyt własnej pracy**. Nie zmieniano zaakceptowanych kontraktów, migracji, zależności, polityki podatkowej, finansów, izolacji tenantów lub uprawnień. Nie wykonywano stagingu, commita ani push, operacji na bazie właściciela lub live KSeF/GUS.

Wejście: **2026-12-31T21:01:29.055Z**, HEAD **f237f7030f897c4f74f7b14de630ea918037d3da**, pusty staging. Audytowanym wejściem jest HEAD z utrwalonym katalogiem roboczym i plikami nieśledzonymi: **1339 plików**, nie czysty checkout. SHA-256 indeksu: `7C9FF9980A3C5C264D42886762E4BA04DBF7FE113EF4823BD71498A899CB9FD9`. Własne dossier: [artifacts/stage7a-reaudit-remediation-20261231](../artifacts/stage7a-reaudit-remediation-20261231/), [wejście](../artifacts/stage7a-reaudit-remediation-20261231/entry.json). Przed pracą potwierdzono sumy wskazań manifestów poprzednich wykonań; końcowo ponownie sprawdzono **10645 unikalnych historycznych obiektów**, bez rozbieżności. Raporty pierwszej implementacji, obu wcześniejszych sesji i ich failed/trace nie zostały nadpisane.

## 2. S7A-REAUD-R01 — wadliwy chunked

Przyczyną 500 był parser Kestrel zgłaszający znany błąd klienta podczas czytania body: filtr przechwytywał tylko BadHttpRequestException 413, a handler klasyfikował pozostały wyjątek jako UnexpectedError. Zmiana w **SellerProfileController.cs** dodaje wyłącznie przechwycenie **BadHttpRequestException ze StatusCode=400 wewnątrz odczytu ingressu**, przed model bindingiem i akcją. Zwraca sanitowane application/problem+json, 400, istniejący kod **InvalidRequest** i traceId. Nie ujawnia tekstu parsera, stosu ani danych.

Granica catch nie obejmuje wywołania next. IOException, OperationCanceledException, InvalidOperationException i BadHttpRequestException 500 pozostają wyjątkami; znany typ 400 po wejściu do dalszego pipeline także nie jest przejmowany. Nie zamienia to awarii serwera/COMMIT w pozornie pewną odmowę i nie zmienia globalnego handlera. **32000 B payloadu, skończony budżet framingu 416025 B, bufor najwyżej 32001 B, autoryzacja i kolejność przed CSRF pozostają bez zmian.**

Trwałe testy: **SellerProfileFramingTests.cs — 7 przypadków** granicy przechwycenia oraz **seller-profile-framing.spec.ts — 2 rzeczywiste przypadki TLS/Kestrel/API/SQL**. Dwa różne błędy: niepoprawna liczba hex w rozmiarze chunku oraz niepoprawny separator po danych. Każdy najpierw tworzy profil, porównuje cały stan wszystkich profili przed/po odmowie i oczekuje 400. UI/API nie muszą odgadywać rezultatu nieprzeprowadzonej mutacji.

Red na starym API: **0/2, obie asercje 400 otrzymały 500**, przy identycznym SQL. Raw: red3.json/log/exit i red-results. Green w końcowym pełnym realnym 7A: **30/30**, w tym te dwa przypadki. Nowy celowany .NET: **7/7**, pełny .NET **4901/4901**. Nie usunięto dawnych testów lub asercji. Stare red nie zostało zastąpione green.

## 3. S7A-REAUD-R02 — instrukcja operatora

Dodano [**Stage7AM7AOperatorRunbook.md**](Stage7AM7AOperatorRunbook.md). Obejmuje wymagania i zgodny pakiet API/UI, identyfikację efektywnej konfiguracji i rzeczywistej bazy, porównanie pełnych ID migracji, zatrzymanie writerów, backup COPY_ONLY/CHECKSUM, VERIFYONLY oraz rzeczywisty restore. Podaje dokładne polecenia EF z Infrastructure jako projektem i startup-project, jawnym connection stringiem i targetem M7-A, kontrolę 26 migracji, danych i braku backfill, hosting React przez absolutny BrowserFrontend:Path, start/smoke i działania przy awarii.

Rozróżnia lokalną konfigurację właściciela (LocalDB/xKsef i profile VS) od niepotwierdzonego bieżącego stanu jego bazy i od produkcyjnego SQL/konta usługi/ścieżek serwera/TLS. Nie zawiera sekretów ani automatycznego wskazania rzeczywistego celu. Nie obiecuje mieszanego rollout ze starymi writerami. Odtworzenie wymaga zgodnych binariów, znanego RPO i sprawdzonej kopii; Down po danych/grantach odmawia 51171 i nie jest strategią automatycznego rollbacku.

Wyjaśniono **VerifyDatabaseMigrationsAsync**: porównuje znane i zastosowane ID przed Development seeding i hosted services. Brakujące, nieznane lub nieczytelne dane historii przerywają start. Nie wykonuje update, rollbacku ani naprawy. Zgodność historii nie zastępuje kontroli ręcznych zmian schematu. Nowe API przed M7-A ma odmówić startu, po poprawnym upgrade może wystartować.

Weryfikacja wykonawcza użyła własnego programu SQL i runnerów skopiowanych do nowego dossier, z własnymi nazwami zasobów. Jest to rehearsal implementatora, nie nowy niezależny audyt:

- **25 → odmowa startu → jawne EF CLI M7-A → 26 → poprawny start API** na 7184, bez outbound, z osobnym keyringiem. Całe dane **46 istniejących tabel** i stare migracje zachowane, jedyna nowa tabela profilu pusta, model zgodny. Chroniona trasa odpowiada anonimowi 401. Runner nie odczytał liczbowego exit code procesu odmowy (null); dowód stanowią zakończenie, diagnostyka konkretnej brakującej M7-A, brak listenera i niezmieniona baza.
- **Native BACKUP/CHECKSUM + VERIFYONLY + RESTORE do drugiej własnej bazy:** pełne **47/47 tabel**, JSON/audyt/RowVersion/historia i Manage bez Read zachowane. Wszystkie fragmenty dużych FOR JSON zebrane i parsowane, bez ograniczenia do pierwszych 2033 znaków.
- **Backup przed aktualizacją i odzyskiwanie starego schematu:** nowa własna baza25 → kopia/VERIFYONLY → M7-A26 → restore kopii sprzed aktualizacji → ponowne pełne porównanie **46/46 tabel** i historii25. REPLACE dotyczyło tylko tej świeżo utworzonej, ownership-verified syntetycznej bazy. Własną kopię usunięto po próbie.
- Dokładne polecenia list --no-connect i has-pending-model-changes z instrukcji przeszły. Listowanie bez połączenia celowo nie ustala pending na bazie; jej historię ustalono osobnym SQL i migratorem.

Dowody: migration1/upgrade-result.json, check-after-full-state.json i logi startu; restore/restore-result.json i restore-full-state.json; backup-before-upgrade/result.json i check-after-refused-start.json. Procedura dla produkcji wymaga operatora i osobnej zgody na wdrożenie; nie przeprowadzono aktualizacji lub odtworzenia bazy właściciela.

## 4. Pełna regresja i wcześniejsze poprawki

| Zestaw | Formalny baseline | Wejście R2 | Wykonanie R2 |
|---|---:|---:|---:|
| .NET bez dokładnego namespace xKsef.Tests.Wpf. | 4794 | 4894 | **4901/4901** |
| GUS offline | 13 | 13 | **13/13** |
| React | 1223 | 1269 | **1269/1269** |
| Standardowy Playwright | 409 | 434 | **434/434** |
| Rzeczywiste React–API–SQL | 68 | 96 | **98/98** |
| **Razem** | **6507** | **6706** | **6715/6715** |

Końcowe zestawy: **0 failed/skipped/flaky**. Standardowy Playwright to **jeden pełny przebieg, workers=1, retries=0**, 21.24 min. .NET wykonano od początku w jednym pełnym zestawie, z GusQuota.Sql.runsettings i SQL quota. Zachowano poprawny własny **candidate/bin/Debug/net10.0-windows**; nie używano płaskiego OutDir, który poprzednio powodował trzy deterministyczne błędy OS probe. Wszystkie trzy dawne replay/kill przypadki pozostały i przeszły, bez zmiany asercji lub timeoutów.

Rzeczywiste konfiguracje: VAT 4/4, produkty 13/13, sources 5/5, 6C 17/17, 6D 29/29, 7A 30/30. Każda używała świeżej własnej bazy/hosta/keyringu i guardu PID/rzeczywistej bazy API. Nie sklejano podzbiorów powtórek. Porównanie multizbiorów nazw potwierdza zachowanie wszystkich przypadków 6706 wejścia, pierwotnych 6656 i formalnego 6507; przyrost9 to siedem .NET i dwa HTTP. Licencje, security diagnostics, TypeScript/Vite i buildy przeszły; zastane ostrzeżenia kompilatora/NuGet pozostają w logach, bez aktualizacji pakietów.

Skuteczność **S7A-AUD-R01–R05** zachowana wykonawczo: pełne 7A obejmuje kanoniczny profil 22176 B CL/chunked, progi31999/32000/32001 w różnych segmentacjach, skrajne prefiksy/budżet framingu i pierwszeństwo przed CSRF, timeouty auth/profile409, zachowanie danych i jawne retry, Missing w historii oraz powiązania błędów/fokus. Trwałe ujemne testy utrzymują unknown dla rzeczywistych awarii. Przegląd zmiany potwierdza, że nie zmienia autoryzacji, source providera, transakcji, UI lub algorytmów finansowych. To nie ponowny formalny odbiór tych ustaleń.

Raw: [regression-summary.json](../artifacts/stage7a-reaudit-remediation-20261231/regression-summary.json), dotnet/regression.trx, gus/gus.trx, react.json, standard.json i sześć real-*.json, log/exit każdego wykonania. Nowe przypadki pozostają trwałymi plikami testowymi w projektach.

## 5. Wszystkie wykonania i ograniczenia dowodowe

| Próba | Rozliczenie |
|---|---|
| Pierwszy i drugi runner red | Testy nie wystartowały: własna konfiguracja ESM bez skutecznego package type, następnie BOM w package.json. Oba log/exit zachowane; oba hosty/bazy/keyringi posprzątane |
| red3 | **0/2, dwa oczekiwane failed**: otrzymano500 zamiast400 na starym API, niezmienione profile SQL |
| target | **7/7**, nowa granica przechwycenia; dodatkowe wykonanie poza liczbą unikalnych 6715 |
| Pełne .NET/GUS/React/standard/sześć realnych | Po jednym pełnym końcowym zestawie; wyniki w §4, bez failed lub przerwanych testów i bez auto retry |
| Migracja i restore | Jeden pełny cykl startup/upgrade, osobny pełny native restore47 oraz osobny backup25/upgrade26/restore25; wszystkie dodatnie, poza licznikiem regresji |
| Historia poprzednich sesji | Nie uruchamiano ponownie prototypów. Zachowano wszystkie historyczne failed, interrupted, red, powtórzenia i ograniczenia, w tym 4891/4894, nierozstrzygnięte obserwacje transportu i pierwsze błędy runnerów poprzedniego audytu |

Nie uznaje się późniejszego sukcesu za usunięcie historycznej przyczyny. Dwa nieuruchomienia red były błędem własnej konfiguracji ESM, a red3 rzeczywistym kontrprzykładem HTTP. Przyczynę500 usunięto w konkretnej granicy czytania ingressu i sprawdzono negatywnie, że inne wyjątki nie są maskowane. Nie osłabiono dawnych przypadków dla uzyskania wyniku.

## 6. Zakres plików i niezmienność

Produkcja: **xKsef.Api/Controllers/SellerProfileController.cs** — jedyna zmiana implementacyjna R2. Dodatki: **xKsef.Tests/Integration/SellerProfileFramingTests.cs**, **xKsef.Web/tests/stage7a/seller-profile-framing.spec.ts**, **docs/Stage7AM7AOperatorRunbook.md** i niniejszy raport. Nie zmieniono istniejących testów implementacyjnych, migracji, modelu, zależności, zaakceptowanych dokumentów lub centralnych formalnych statusów. Pozostałe źródła narzędzi/wyniki są w ignorowanym dossier.

Kandydat jest celowo zmieniony w tym zakresie względem wejścia; nie deklaruje się niezmienności starej implementacji po poprawce. Potwierdzono za to niezmienność historii, wszystkich pozostałych plików wejścia i **1267 źródeł innych niż Markdown użytych w końcowej regresji**, bibliotek zestawu testów i bibliotek uruchamianego API. Późniejsze prace dotyczą dokumentacji i własnych narzędzi. HEAD, indeks i pusty staging zgodne z wejściem. Końcowy manifest zmian i pieczęć wiążą nowego kandydata z wynikami.

## 7. Odziedziczone Low, cleanup i przekazanie

**S6E-AUD-R02, S6E-REAUD-R01, S6B-AUD-R03, OPT1-AUD-R01 i 4C-REAUD-R01 pozostają otwarte Low**, bez zmiany severity lub wcześniejszych warunków. W szczególności starsze 500/413 pozostaje poza lokalną poprawką; nie zmieniono starszych kontrolerów/handlerów/limitów. Pełne 6D nie zastępuje kampanii E9 z korelacją wszystkich operacji, a pojedynczy zielony standard nie wyjaśnia dawnych timeoutów. **4B-B Deferred; WPF poza rozwojem i obowiązkową regresją.**

Cleanup potwierdza **9/9 własnych hostów/baz/keyringów**, dwie własne bazy procedury i dwie własne bazy restore, również zasoby nieuruchomionych red. Własne kopie robocze usunięto. Końcowy katalog zawiera te same **11 historycznych baz testowych**, z niezmienionymi nazwami/datami/stanie; ich zawartości nie modyfikowano. Fixture .NET zakończyły disposal. Dowody i narzędzia pozostają zachowane; bez zewnętrznej kopii, surowe artefakty ignorowane przez Git nie są dostępne w czystym klonie.

Ograniczenia: Windows/Chromium, LocalDB i lokalny runtime, bez topologii produkcyjnej, HTTP/3, pełnego RSS lub SLA. Próba runbooka nie potwierdza kont/ACL/nośnika/retencji/RPO/RTO konkretnej produkcji. Nieznany wynik po utracie całej przeglądarki nadal nie ma autosave/receipt. Nie wdrażano pełnego U06 przed 7C/7I. Nowe wyniki nie zamykają historycznych luk dowodowych lub odziedziczonych Low.

**Punkt zatrzymania: przekazanie obu poprawek i runbooka do osobno zleconego niezależnego reaudytu oraz decyzji właściciela. Ustalenia niezamknięte formalnie, odbiór 7A nadal wstrzymany, baseline 6507/6507 bez zmian. Bez stagingu/commita/push i rozpoczynania 7B–7J.**
