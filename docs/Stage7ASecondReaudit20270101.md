# Drugi niezależny reaudyt 7A — 2027-01-01

**Wynik częściowo pozytywny. S7A-REAUD-R02 (runbook M7-A): usunięcie przyczyny potwierdzone. S7A-REAUD-R01 (wadliwy chunked): poprawa częściowa, nadal otwarte Low — nowy wariant parsera wciąż daje 500 UnexpectedError. Skuteczność poprawek S7A-AUD-R01–R05 zachowana. Pełna obowiązkowa regresja: 6715/6715, bez błędów, pominięć, flaky lub automatycznych powtórek w tych zestawach. Własne dodatkowe próby ujawniły rzeczywistą niezgodność, oddzielną od zielonej regresji.**

**Rekomenduję nadal wstrzymać formalną akceptację całego 7A do rozliczenia pozostałego wariantu S7A-REAUD-R01: naprawy i osobnej weryfikacji albo jawnej decyzji właściciela o przyjęciu tego konkretnego ryzyka.** S7A-REAUD-R02 i wcześniejsze S7A-AUD-R01–R05 rekomenduję do formalnego zamknięcia przez właściciela. Nie przypisuję nowemu wariantowi wcześniejszej akceptacji pięciu odziedziczonych Low. Formalny baseline pozostaje **6507/6507**; 7A i etap 7 nadal nieodebrane, 7B–7J nierozpoczęte. Raport nie jest formalną akceptacją ani zgodą na wdrożenie.

## 1. Rola, zakres i podstawa

Praca wyłącznie w roli niezależnego audytora, w odrębnej sesji od implementacji i obu rund remediation. Nie zmieniano kodu implementacyjnego, istniejących testów, kontraktów, migracji, zależności ani centralnych rejestrów statusu. Własne narzędzia i dodatkowe testy zapisano w [osobnym dossier](../artifacts/stage7a-second-reaudit-20270101/); jedynym nowym dokumentem repozytorium jest niniejszy raport. Nie wykonywano stagingu, commita lub push ani operacji na bazie właściciela, produkcji i live KSeF/GUS.

Przejrzano [pierwszy reaudyt](Stage7AReaudit20261231.md), [drugą rundę remediation](Stage7AReauditRemediation20261231.md), [runbook M7-A](Stage7AM7AOperatorRunbook.md), [implementację](Stage7AImplementation20261231.md), [przygotowanie](Stage7AImplementationPreparation.md), [pierwotny audyt](Stage7AIndependentAudit20261231.md) i [pierwsze poprawki](Stage7ARemediation20261231.md). Wiążącą podstawą pozostają zaakceptowane [kontrakty 7.0](Stage7ContractDecisions20261229.md), [plan](Stage7SalesInvoiceFormImplementationPlan.md), aktualna analiza i [odbiór 7.0](Stage7PlanAcceptance20261229.md), wraz z audytem/reaudytem planu. Osiem zaakceptowanych dokumentów zachowuje dokładnie zaakceptowane bajty.

Metoda: identyfikacja i zamrożenie kandydata, weryfikacja historycznych manifestów, analiza starego/nowego kodu i red/green, niezależne buildy, pełna regresja, własny program granicy wyjątków, rzeczywiste próby TLS/HTTP/1 i HTTP/2 oraz własny rehearsal aktualizacji i native backup/restore. Wszystkie zapisy SQL dotyczyły wyłącznie nowych własnych baz syntetycznych LocalDB. Hosty miały osobne keyringi i blokadę zewnętrznego HTTP. To niezależna weryfikacja wykonania w tym środowisku, nie certyfikacja zewnętrznej organizacji lub produkcji.

## 2. Identyfikacja kandydata i integralność

| Element | Potwierdzony stan |
|---|---|
| Utrwalenie wejścia | **2027-01-01T06:25:49.068Z** |
| HEAD / gałąź | **f237f7030f897c4f74f7b14de630ea918037d3da**, master |
| Lokalny origin/master | Taka sama referencja; bez nowego odczytu zdalnego serwera |
| Staging | Pusty na wejściu i po pracy |
| SHA-256 indeksu | `7C9FF9980A3C5C264D42886762E4BA04DBF7FE113EF4823BD71498A899CB9FD9` |
| Przedmiot audytu | **1343 pliki** HEAD wraz z utrwalonym katalogiem roboczym i plikami nieśledzonymi |
| Archiwum własne | **1343/1343** zgodnych wpisów; SHA-256 `29390F1B91EA438872185D09DD598E34E173EFD287DA822D5870334761057783` |
| Zgodność z końcowym kandydatem drugiej rundy | **1343/1343**, bez różnic |
| Niezmienność źródeł użytych w regresji R2 | **1267/1267** plików innych niż Markdown |
| Chronione wcześniejsze obiekty dowodowe | **11679/11679** unikalnych obiektów wskazanych historycznymi manifestami i pieczęciami, bez rozbieżności |
| Zaakceptowane dokumenty / wcześniejsze migracje | **8/8** dokumentów i **50/50** plików 25 wcześniejszych migracji |
| Biblioteki produkcyjne | **5/5** własnych buildów bajtowo identycznych z kandydatem i uruchamianym API |
| Zestaw .NET / GUS | Własny xKsef.Tests.dll identyczny z R2; świeży build GUS identyczny z wykonywanym zestawem offline |

Kandydatem nie jest sam czysty checkout HEAD. Różnica względem wejścia drugiej rundy remediation to dokładnie **jedna zmiana** w SellerProfileController.cs i **cztery dodatki**: dwa pliki testowe, runbook i raport R2; bez usunięć. Nie zmieniono dawnych asercji lub timeoutów. Audyt potwierdza deklarowany zakres, zamiast przypisywać tej rundzie cały roboczy diff 7A względem HEAD.

Dowody: [wejście i stan Git](../artifacts/stage7a-second-reaudit-20270101/candidate-entry.json), [archiwum](../artifacts/stage7a-second-reaudit-20270101/archive-verification.json), [kontrola po regresji](../artifacts/stage7a-second-reaudit-20270101/integrity-after-regression.json), końcowa kontrola i pieczęć w dossier. Sumy potwierdzają integralność lokalnych bajtów; nie zastępują semantycznego przeglądu asercji ani zewnętrznej archiwizacji. Historycznych failed, przerwanych prób i trace nie zastąpiono nowymi wynikami.

## 3. S7A-REAUD-R01 — wadliwa transmisja chunked

**Low, poprawa częściowa; pozostaje otwarte i nie jest rekomendowane do zamknięcia.** Dwa pierwotne wektory zostały poprawione, ale rzeczywisty Kestrel ma także inną ścieżkę zgłoszenia błędu rozmiaru chunku, nieuwzględnioną przez remediation. Szczegóły i powtarzalność w §3.3.

Przyczyną pierwotnych dwóch odpowiedzi 500 było zgłoszenie przez parser Kestrel BadHttpRequestException ze statusem 400 podczas czytania body, a następnie klasyfikacja tego wyjątku przez [handler profilu](../xKsef.Api/ExceptionHandlers/SellerProfileExceptionHandler.cs) jako UnexpectedError. Nowy catch w [filtrze body](../xKsef.Api/Controllers/SellerProfileController.cs) obejmuje konkretnie znany status **400 w fazie odczytu ingressu**, przed model bindingiem i akcją. Dla tej ścieżki zwraca sanitowane **400 application/problem+json, code=InvalidRequest i traceId**. Wywołanie dalszego pipeline’u znajduje się poza tym zakresem.

Odczyt i analiza kodu oraz **17/17 własnych obserwacji** potwierdzają granicę: statusy 400/413 są obsługiwane przy ingressie; 401/403/404/408/500, IOException, OperationCanceledException i InvalidOperationException zachowują oryginalny wyjątek. Także BadHttpRequestException 400/413 zgłoszone przez dalszy pipeline nie są przechwytywane przez filtr ingressu. Nie zamienia to awarii serwera lub utraty wyniku po COMMIT w pozornie pewną odmowę. Zachowane trwałe testy handlera nadal wymagają 500/UnexpectedError dla nieznanych kodów i syntetycznej utraty odpowiedzi po COMMIT. Nie wstrzykiwano rzeczywistej awarii dysku produkcyjnego.

Limit całego envelope pozostaje **32000 B UTF-8**. Bufor i odczyt są ograniczone do pierwszego nadmiarowego bajtu **32001 B**, pojedynczy read do 4096 B. Skończony budżet zakodowanego body HTTP/1 wynosi **416025 B = 13 × 32001 + 12**. Nie zwiększono dopuszczalnej ilości danych profilu. Autoryzacja nadal poprzedza filtr, a filtr poprzedza CSRF mogący odczytać form data. CSRF nie został pominięty. Pozostałe kontrolery i ich limity są bez zmian.

### 3.1. Własne niezależne próby HTTP

Własne przypadki korzystają z odrębnego hosta/bazy/keyringu. Surowe ramki HTTP/1 wysyła TLS socket; odpowiedź problemowa jest parsowana niezależnie, także gdy serwer koduje ją chunked. HTTP/2 wymaga rzeczywiście wynegocjowanego ALPN h2. Nie utożsamia się TestServer bez Content-Length z Kestrel chunked.

| Własny przypadek | Wynik |
|---|---|
| SA01 × 5: nieprawidłowy hex, ujemny rozmiar, 9 cyfr rozmiaru, błędny separator, poprawny kompletny JSON zakończony wadliwym kolejnym chunkiem | **4/5 zgodnych:** cztery warianty dają400 InvalidRequest z problem+json i traceId; **100000000 daje500 UnexpectedError**. Wszystkie kontrolowane stany SQL po odmowie identyczne |
| Kontrola po SA01 | Profile z audytem/tokenami, faktury/Party/granty i liczniki biznesowe bez zmian także po 500. Późniejszy jawny poprawny zapis działa w czterech dodatnich wariantach; w failed nineDigits ta asercja nie została osiągnięta |
| SA02 × 4: Content-Length i chunked po 1/17/4096 B | W każdej transmisji **31999/32000/32001 → 200/200/413**; Unicode i surowy tekst zachowane, niewysłane EORI zachowane, po 413 cały kontrolowany stan identyczny |
| SA03: jednobajtowe chunki z ośmiocyfrowym prefiksem | **32000 → 200**, **32001 → 413**; skrajny poprawny framing nie zmienia limitu logicznego |
| SA03: nadmierne rozszerzenie chunku | **413**, skończony limit transportu i brak DML |
| SA04: brak sesji / obcy tenant / brak lub zły CSRF / brak Manage | Odpowiednio **401/403/400/400/403**, bez niepożądanej zmiany danych |
| SA04: nadmierne chunked form data bez CSRF | **413 przed CSRF**, bez DML |
| SA05: rzeczywisty HTTP/2 | **31999/32000/32001 → 200/200/413**, dane bez zmian po odmowie |

SA01–SA05 stanowią **11 passed / 1 failed** na 12 dodatkowych rejestracji zgodności nowej trasy. SA06 jest osobną charakterystyką odziedziczonego długu (§8). Cały pierwszy dodatkowy zestaw: **12 passed / 1 failed / 0 skipped / 0 flaky**, retries=0. Nie jest częścią 6715 i nie stanowi 13/13. Dodatnia asercja SA06 nie oznacza, że odziedziczone500 spełnia kontrakt 413.

Dowody: [własny zestaw HTTP](../artifacts/stage7a-second-reaudit-20270101/independent.spec.ts), [wynik i załączniki](../artifacts/stage7a-second-reaudit-20270101/independent.json), [program granicy wyjątków](../artifacts/stage7a-second-reaudit-20270101/boundary-src/Program.cs), [17 obserwacji](../artifacts/stage7a-second-reaudit-20270101/boundary-result.json).

### 3.2. Red/green i jakość nowych testów

Integralne red3 z drugiej rundy zawiera **0/2 zgodnych, dwa oczekiwane failed**: asercje oczekiwały 400, utrwalone surowe odpowiedzi mają **500 UnexpectedError**. Obie próby porównują stan SQL po wcześniejszym utworzeniu profilu. Zachowano JSON, screenshoty i trace. Pierwsze red/red2 nie uruchomiły testów z powodu konfiguracji ESM/BOM; nie liczy się ich jako kontrprzykładu aplikacji.

Nowe trwałe testy to **siedem .NET** granicy wyjątków i **dwa rzeczywiste TLS/Kestrel/API/SQL** w seller-profile-framing.spec.ts. Są addytywne, nie usuwają wcześniejszych rejestracji, sprawdzają brak uruchomienia dalszego pipeline’u albo niezmienny pełny stan profili. Jednostkowe testy ujemne zachowują tożsamość wyjątków. Obie nowe próby HTTP przeszły w samodzielnie wykonanym pełnym 7A **30/30**.

Dwie nowe trwałe próby HTTP bezpośrednio asertują status 400 i SQL, a nie wszystkie pola problemu. Kod InvalidRequest jest sprawdzany w nowych testach .NET; własne cztery dodatnie SA01 dodatkowo weryfikują go na rzeczywistym HTTP wraz z MIME, traceId i sanitacją. Starego API nie uruchamiano ponownie: zweryfikowano integralność red, przyczynę w starym/nowym kodzie oraz green pierwotnych wektorów. **Luka jakości pokrycia:** nowe testy wykluczają ogólne IOException jako błędy wejścia, ale nie odtwarzają parserowego IOException powodowanego przepełnieniem rozmiaru chunku. Dlatego 6715/6715 nie dowodzi kompletnego rozliczenia S7A-REAUD-R01.

### 3.3. Nowy kontrprzykład w obrębie S7A-REAUD-R01

Na poprawnie uwierzytelnionym, uprawnionym PUT z ważnym CSRF wysłano nagłówek Transfer-Encoding:chunked i wyłącznie prefiks **100000000\r\n**. Odpowiedź: **HTTP500, application/problem+json, code=UnexpectedError**. Brak zapisu potwierdzono porównaniem pełnych rekordów profili, faktur/Party/grantów i liczników przed/po. To błąd klasyfikacji wejścia przed akcją, nie dowód niepewnego COMMIT lub obejścia limitu.

Pierwsze wykonanie było na zwykłym izolowanym hoście, bez dodatkowego obserwatora wyjątków. Na drugiej świeżej bazie/hoście pasywny FirstChanceException observer potwierdził **System.OverflowException**, a następnie **System.IO.IOException("Bad chunk size data.")** z **Http1ChunkedEncodingMessageBody.CalculateChunkSize → ParseChunkedPrefix → PumpAsync → ReadAsyncInternal → FileBufferingReadStream → SellerProfileBodyLimitAttribute**. To rzeczywista ścieżka zainstalowanego Kestrel 10.0.16, nie zasymulowane IOException i nie awaria dysku. Obserwator wyłącznie loguje, nie przechwytuje wyjątków, nie zmienia odpowiedzi ani badanego DLL.

| Prefiks na drugim świeżym hoście | Obserwacja |
|---|---|
| Z | **400 InvalidRequest** |
| 000000001 / 000000000 | Każdy **400 InvalidRequest** |
| ffffffff / 100000000 / 80000000 / fffffffff | Każdy **500 UnexpectedError**; cały stan profili bez zmian |

Druga próba SD01 ma dodatni wynik asercji charakterystyki **1/1**, ponieważ jej celem było potwierdzenie istniejącego 500 i zapis diagnostyki. **Nie jest pozytywną zgodnością kontraktową:** siedem żądań dało cztery 500 i trzy 400. Razem z pierwszym SA01 to **pięć rzeczywistych niezgodnych odpowiedzi 500**; wyniku 12/13 nie zastępuje się późniejszym 1/1.

Rozmiary ffffffff/80000000 przekraczają obsługiwany zakres parsera, a100000000 także długość zwykłego prefiksu tego Kestrel. Wymagają kontrolowanego błędu wejścia; samo wystąpienie wewnętrznego IOException nie uzasadnia500/unknown dla rozpoznanego wadliwego rozmiaru. Nie rozszerzam obowiązku przyjęcia na dowolny narzut protokołu lub wielogigabajtowy chunk. Dla rzeczywistego nadmiaru payloadu nadal obowiązuje413, co przechodzi w SA02/03/05.

**Ocena i zalecenie:** pozostawić **S7A-REAUD-R01 jako otwarte Low, poprawione częściowo**, rozszerzając dowód o parserowe przepełnienie. Nie tworzę drugiego numeru dla tego samego skutku niekompletnej obsługi ingressu. Nie wykazano utraty danych, eskalacji praw, odsłonięcia surowego wyjątku klientowi lub obejścia32000B, dlatego brak podstaw do Medium. Potrzebne osobno zlecone rozliczenie rozpoznanych błędów parsera i trwały rzeczywisty test tego wariantu, z zachowaniem unknown dla rzeczywistych awarii I/O/COMMIT. **Nie zalecam globalnego mapowania każdego IOException na 400.** Implementacji nie poprawiano.

Dowody: [wyodrębnione odpowiedzi i typy wyjątków](../artifacts/stage7a-second-reaudit-20270101/remaining-r01-evidence.json), failed SA01 w [pierwszym własnym JSON](../artifacts/stage7a-second-reaudit-20270101/independent.json), [odrębna diagnostyka](../artifacts/stage7a-second-reaudit-20270101/diagnostic.json), [pasywny obserwator](../artifacts/stage7a-second-reaudit-20270101/exception-hook/StartupHook.cs), [surowa ścieżka wyjątków](../artifacts/stage7a-second-reaudit-20270101/diagnostic-first-chance.jsonl), zachowany screenshot i kontekst failed w independent-results.

## 4. S7A-REAUD-R02 — procedura operatorska M7-A

**Low, brak instrukcji usunięty; kompletność, zgodność z rozwiązaniem i wykonalność runbooka potwierdzone w opisanym rehearsal. Rekomendowane formalne zamknięcie przez właściciela.**

| Obszar | Ocena niezależna |
|---|---|
| Identyfikacja bazy | Jawne serwer/DB_NAME/IsLocalDB/status i pełne ID migracji; lokalny LocalDB/xKsef opisany jako wskazówka konfiguracji, nie potwierdzony stan rzeczywistej bazy. Uwzględniono env/User Secrets/profile/hosting i warunki STOP |
| Polecenia | Zgodne nazwy Infrastructure, Api, Web i xKesf.Application. Fabryka projektowa wskazuje offline.invalid/AppModelOnly; update ma jawny connection i target. Niezależnie wykonano list --no-connect, has-pending-model-changes, script i database update |
| Preflight API | Weryfikacja historii przed seeding i hosted services; nie wykonuje migracji. Wyjaśniono granice sprawdzania samych ID |
| Kopia i odtwarzanie | COPY_ONLY/CHECKSUM, VERIFYONLY, FILELISTONLY, rzeczywista próba restore przed update, nowe cele/pliki i MOVE dla każdego pliku. Zabezpieczono przed przypadkowym REPLACE i pomyleniem ścieżki klienta ze ścieżką serwera |
| Dane i zgodność | Brak backfill, pełna historia 25→26, JSON/audyt/RowVersion/granty; odczyt wszystkich fragmentów FOR JSON zamiast ExecuteScalar pierwszego fragmentu |
| Uruchomienie | Zgodne binaria/UI, absolutny BrowserFrontend:Path, rzeczywiste lokalne porty 7127/5102, osobne Production i Development/seeding, kontrolowany smoke i wyłączone stare writery |
| Awarie | Brak automatycznego retry nieznanego wyniku, brak kasowania profili/grantów lub edycji historii. Used Down odmawia 51171; restore/roll-forward ze zgodnym pakietem i uzgodnionym RPO |
| Instalacja docelowa | Rozróżniono konta API/DBA, SQL TLS/certyfikaty, ACL/retencję/nośnik kopii, keyring/sekrety/TDE i mapowania loginów. Rzeczywiste wdrożenie wymaga potwierdzenia tych parametrów przez operatora |

### 4.1. Własny rehearsal

Nowy [program audytora](../artifacts/stage7a-second-reaudit-20270101/migration-src/Program.cs) tworzył tylko własne xKsef_Tests_GUID, weryfikował LocalDB i utrwalał dowody własności. Nie używano aktualnej bazy właściciela jako źródła, celu, kopii lub próbki danych. Wszystkie odczyty tabel zbierały kompletne fragmenty FOR JSON przez reader, walidowały JSON i porządkowały rekordy po PK.

1. **Istniejąca syntetyczna referencja 7.0:** dokładnie 25 migracji, dwa tenanty jednego TaxEntity, użytkownik/role, historyczny Seller z kontaktem/EORI i fakturą, katalogi referencyjne. Zapisano kompletne dane wszystkich **46 tabel**, także tabel pustych, oraz osobno pełną historię. Próba nie oznacza, że każda tabela miała niepuste rekordy; inne ścieżki sprawdza pełna regresja.
2. **Kopia przed update:** native BACKUP COPY_ONLY/CHECKSUM, VERIFYONLY i FILELISTONLY; zapisano rozmiar i SHA-256. Przed aktualizacją rzeczywiście odtworzono kopię do nowej bazy z osobnymi plikami. **46/46 tabel + 25 pełnych wierszy historii** identyczne; restore bez INIT/REPLACE i bez nadpisywania źródła.
3. **Odmowa startu nowego API przed M7-A:** proces zakończył się kodem **-532462766**, wskazał konkretną brakującą M7-A, nie otworzył listenera i nie wykonał automatycznej migracji. Pełny stan referencji pozostał identyczny. Bezpośredni obserwator ProcessStartInfo usunął wcześniejsze ograniczenie null exit code runnera.
4. **Jawne polecenia z runbooka:** wygenerowano i przejrzano SQL 25→M7-A, następnie użyto jednej ścieżki zastosowania, EF CLI z connection własnej bazy. SQL tworzy wyłącznie TenantSellerProfiles z PK/FK Restrict, CHECK JSON/audytu i rowversion oraz dodaje wpis historii. Poprzednie dane **46/46** bez zmian; profilów zero, model zgodny.
5. **Historia i start po aktualizacji:** dokładnie **26 znanych ID**; wszystkie wcześniejsze **25 pełnych wierszy, łącznie z ProductVersion, identyczne**. Nowy wpis: 20261230115702_AddTenantSellerProfiles, ProductVersion 10.0.13. API wystartował z tym celem, anonimowy odczyt chronionej trasy dał **401**. Po starcie ponownie sprawdzono dane.
6. **Odzyskiwanie starego schematu po wykonanym upgrade:** kopię sprzed migracji odtworzono do kolejnej nowej bazy, **bez REPLACE**, i porównano całe **46/46 tabel i historię 25**. To rzeczywista próba odtworzenia poprzedniego schematu, nie Down i nie sam VERIFYONLY.
7. **Kopia 7A z używanymi danymi:** utworzono profile obu tenantów z długimi wartościami Unicode i grant Manage przy Deny Read. Backup/VERIFYONLY/restore do trzeciej nowej bazy zachował **47/47 tabel**, pełne JSON, audyt, RowVersion, historyczną fakturę, granty i historię26. Następny Down źródła odmówił **51171** i pozostawił cały stan identyczny.

Łącznie: **jeden pełny cykl 25→odmowa→26→start, dwie kopie native, trzy rzeczywiste restore oraz jedna oczekiwana odmowa użytego Down**. Źródło i trzy cele były nowymi własnymi bazami; wszystkie usunięto. Kontrole te pozostają poza licznikiem regresji.

Dowody: [przygotowanie](../artifacts/stage7a-second-reaudit-20270101/migration1/prepare-result.json), [odmowa startu](../artifacts/stage7a-second-reaudit-20270101/migration1/refused-start-result.json), [upgrade](../artifacts/stage7a-second-reaudit-20270101/migration1/upgrade-result.json), [pełna historia](../artifacts/stage7a-second-reaudit-20270101/migration1/exact-history-result.json), [restore przed update](../artifacts/stage7a-second-reaudit-20270101/migration1/before-upgrade-rehearsal-result.json), [restore starej kopii po update](../artifacts/stage7a-second-reaudit-20270101/migration1/restore-old-after-upgrade-result.json), [restore 7A](../artifacts/stage7a-second-reaudit-20270101/migration1/restore-new-with-profiles-result.json), [Down](../artifacts/stage7a-second-reaudit-20270101/migration1/down-result.json). Pełne stany, SQL, sumy kopii i logi znajdują się obok.

### 4.2. Przydatność lokalna i produkcyjna

Runbook jest **spójną, wykonalną instrukcją do przygotowania osobno zatwierdzonej operacji**, przy spełnieniu jego warunków wejściowych. Poprawnie rozdziela lokalną konfigurację właściciela i produkcję; nie każe uruchamiać harnessu lub developerskich sekretów na bazie użytkownika i nie zaleca wdrożenia ze starymi writerami. Nie stwierdzono brakującego ogólnego kroku bezpieczeństwa wymagającego nowego Low.

Lokalny rehearsal **nie certyfikuje** konkretnego hostingu produkcyjnego, kont SQL, ACL, certyfikatów, dodatkowych plików/TDE, retencji, kopii poza hostem, RPO/RTO, przywracania logów, konfiguracji starego zainstalowanego pakietu ani jego odczytu po przełączeniu usługi. Nie wykonywano rzeczywistego przełączenia właściciela, Production lub odtworzenia jego keyringu. To jawne warunki operatora, których runbook wymaga przed wdrożeniem, a nie pominięte wyniki lokalnego testu. Niezgodny stan lokalnej bazy, np. 23 migracje, nadal wymaga osobnego rozliczenia wcześniejszych aktualizacji.

## 5. Skuteczność S7A-AUD-R01–R05

| Ustalenie / historyczna klasa | Wynik drugiego reaudytu |
|---|---|
| **S7A-AUD-R01 — Medium** | Ścisłe 32000 B, skończony framing i kolejność przed CSRF zachowane. Pełny realny test kanonicznego 22176 B CL/chunked, wszystkie trwałe granice i własne SA02/03/05 dodatnie. Nowa obsługa malformed nie podnosi limitu |
| **S7A-AUD-R02 — Low** | Rzeczywisty authorization timeout w pełnym 7A nadal **409 SellerProfileLockUnavailable**, cały rekord bez zmian. Trwałe ujemne próby unknown i separacji starszych tras zachowane; R2 nie zmienia handlera/transakcji |
| **S7A-AUD-R03 — Low** | Rzeczywisty timeout profilu ma komunikat chwilowej niedostępności, zachowuje lokalną edycję i pozwala na świadome ponowienie po zwolnieniu locka. Odróżnienie VersionConflict/AlreadyExists/unknown w React i standardzie zachowane |
| **S7A-AUD-R04 — Low** | Pełny rzeczywisty przypadek istniejącego historycznego Draft z Missing zachowuje Party i wersję i pokazuje informację bez zapisu/rebind. Standard obejmuje także Approved; nie utożsamia się mocka Approved z nowym SQL tego wariantu |
| **S7A-AUD-R05 — Low** | Powiązanie błędu z aktualnym polem, aria-invalid/describedby, link i fokus klawiatury oraz zachowanie lokalnych danych/SQL przechodzą w realnym 7A. Standard i React zachowują wielopolowe mapowania oraz fokus po API |

Wszystkie pięć poprawek jest nadal skutecznych w zbadanym zakresie i pozostaje rekomendowane do formalnego zamknięcia. Nie zmieniono ich historycznej severity. Pełna regresja sprawdza starsze funkcje i granice autoryzacji; w R2 zmienił się wyłącznie lokalny catch wejścia w kontrolerze. Nie wykazano nowego pogorszenia providera, transakcji, UI, finansów, izolacji tenantów lub starszych operacji. Ochrona nowego przyjęcia Seller z U06 nadal należy do 7C/7I; dodatni wynik 7A jej nie zastępuje.

## 6. Pełna obowiązkowa regresja

| Zestaw | Formalny baseline | Pierwotne 7A | Pierwsze poprawki | R2 / obecny kandydat | Drugi niezależny reaudyt |
|---|---:|---:|---:|---:|---:|
| .NET bez dokładnego namespace xKsef.Tests.Wpf. | 4794 | 4879 | 4894 | 4901 | **4901/4901** |
| GUS offline | 13 | 13 | 13 | 13 | **13/13** |
| React | 1223 | 1262 | 1269 | 1269 | **1269/1269** |
| Standardowy Playwright | 409 | 426 | 434 | 434 | **434/434** |
| Rzeczywiste React–API–SQL | 68 | 76 | 96 | 98 | **98/98** |
| **Razem** | **6507** | **6656** | **6706** | **6715** | **6715/6715** |

**+0 do aktualnego kandydata 6715, +9 do 6706, +59 do 6656 i +208 do formalnego 6507, który pozostaje bez zmian.** Dodatkowe własne próby nie zostały automatycznie doliczone.

Standardowy Playwright: **jeden pełny przebieg**, workers=1, retries=0, **21.30 min**, po jednym wyniku na przypadek. .NET: jeden pełny zestaw, prawidłowy własny katalog candidate/bin/Debug/net10.0-windows i obowiązujące GusQuota.Sql.runsettings; SQL quota włączona. Nie powtórzono błędu płaskiego OutDir. Zachowano dawne replay/kill i ich timeouty. GUS to wyłącznie zestaw bezpieczeństwa offline.

Sześć kompletnych rzeczywistych konfiguracji: **VAT 4/4, produkty 13/13, sources 5/5, 6C 17/17, 6D 29/29, 7A 30/30**. Każda otrzymała nowy własny host/bazę/keyring i sprawdzenie PID/rzeczywistego celu SQL. Przeszły przekroje 100000 produktów, dokumentów do 10000 linii, równoległych zapisów i replay. Bez sklejenia podzbiorów powtórek.

Porównano **multizbiory nazw przypadków**, a nie same sumy: zachowano wszystkie przypadki **6715, 6706, 6656 i 6507**, w ich zestawach, bez braków. R2 dodaje dokładnie siedem .NET i dwa rzeczywiste HTTP. W końcowych zestawach nie ma failed/skipped/flaky/aborted ani automatycznego retry. Buildy API/.NET/React, TypeScript/Vite, licencje i diagnostyka bezpieczeństwa uruchamiana przez npm test przeszły. Zastane ostrzeżenia NuGet/nullable zachowano w logach; nie aktualizowano zależności ani nie prowadzono nowego pełnego audytu pakietów.

Dowody: [statystyki i inwentarze przypadków](../artifacts/stage7a-second-reaudit-20270101/regression-summary.json), dotnet/regression.trx, gus/gus.trx, react.json, standard.json i real-{vat,products,sources,stage6c,stage6d,stage7a}.json oraz odpowiadające logi/exit w dossier. Równoległe uruchomienie niezależnych runnerów nie jest pomiarem SLA lub porównaniem wydajności produkcyjnej.

## 7. Dodatkowe wykonania, niepowodzenia i powtórzenia

| Wykonanie bieżącej sesji | Rozliczenie |
|---|---|
| Pierwszy freeze | Sandbox odmówił Node spawn Git: EPERM. Przed zapisaniem entry i przed testami aplikacji. Ten sam odczyt wykonany z właściwym uprawnieniem; zapis w tooling-attempts.json i dzienniku sesji |
| Buildy własnego narzędzia operatora | Dwa dodatnie buildy. Przed przygotowaniem bazy samokontrola skorygowała długość syntetycznych Notes do istniejącego limitu; wariantu zbyt długiego nie uruchomiono |
| Pełne zestawy §6 | Po jednym kompletnym wykonaniu każdego, **6715/6715**, bez nieudanego lub przerwanego wykonania testów tej sesji |
| Własne HTTP | **12 passed / 1 failed**, w tym 11/12 nowej trasy i 1 charakterystyka długu. Failed SA01 jest rzeczywistym500, nie błędem runnera. Bez retry, pominięć lub powtórzonego pełnego zestawu |
| Odrębne SD01 na świeżym hoście | **1/1 asercji charakterystyki**, siedem żądań: cztery 500 i trzy 400; powtórzenie niezgodnego prefiksu i pasywna identyfikacja przyczyny. Nie jest7/7 zgodności i nie zastępuje failed |
| Własna granica wyjątków | **17/17 obserwacji**, osobny program poza liczbą zarejestrowanych przypadków obowiązkowej regresji |
| Runbook | Jeden pełny cykl upgrade/start, dwie kopie i trzy restore; poprawne. Niezerowy exit odmowy starego schematu i SQL51171 to oczekiwane wyniki negatywne, nie błędy testów |
| Dodatkowy świeży build GUS | Dodatni; identyczna biblioteka, bez dopisania kolejnych 13 wykonań do sumy |

Łącznie własne dodatkowe wykonania przeglądarkowe: **14 = 13 passed + 1 failed**, bez pominięć i automatycznych powtórek. Odrębne 17 obserwacji granicy wyjątków i próby operatorskie nie są kolejnymi rejestracjami tej sumy. Dwa nowe hosty HTTP posłużyły odrębnym etapom: próbie normatywnej i diagnostyce przyczyny. Nie powtarzano całego zestawu w celu zastąpienia failed sukcesem.

### 7.1. Zachowana historia R2

**red/red2:** brak startu testów wskutek ESM/BOM. **red3:** 0/2 zgodnych, dwa rzeczywiste 500 zamiast 400. **Target .NET:** 7/7 dodatkowo, nakłada się na pełny zestaw. **Końcowa regresja wykonawcy:** 6715/6715, sześć pełnych konfiguracji realnych. Wykonawczy rehearsal i dodatkowy backup25/upgrade26/restore25 pozostają jego odrębnymi dowodami. Nie reinterpretowano ich jako prób tej sesji. JSON/log/exit i trace pozostają integralne.

### 7.2. Wcześniejsza historia, której dodatni wynik nie unieważnia

- Pierwszy reaudyt: **20 własnych wykonań przeglądarkowych = 14 passed + 6 failed**, w tym cztery rzeczywiste 500 malformed, jedno zbyt silne oczekiwanie zawsze400 przy CL+TE i jedna nierozstrzygnięta obserwacja braku odpowiedzi helpera TLS. Późniejsze 2/2 IC01 nie zamienia tych wykonań w 20/20.
- Jego migracje: pierwszy błąd kompilacji własnego narzędzia; próba1 zatrzymana przez keyring, próba2 przez traktowanie ostrzeżenia EF jako błędu, próba3 z niepełnym FOR JSON, próba4 przerwana w przygotowaniu i dopiero próba5 z pełnym 46/46. Pierwszy restore zakończył się błędem deserializacji przed backup; końcowy pełny restore47 zachowany osobno.
- Pierwsza remediation: **4891/4894** w płaskim OutDir, potem pełny 4894/4894. Przyczyna trzech failed była odrębnie ustalona w pierwszym reaudycie: wyliczona nieistniejąca ścieżka probe, bez zmiany asercji i timeoutów. Zachowano red pięciu ustaleń, dodatkowy red body/CSRF, błąd TypeScript narzędzia i wszystkie powtórzenia.
- Implementacja/pierwotny audyt: zachowane pakietowe failed, celowe red, dwa przerwane standardy, pełne .NET **4763/4878 i 4875/4879**, standard **421/426** przed pełnym426, realne **6C16/17 i 7A7/8** przed pełnymi17/17 i8/8. Pierwotne własne audytowe 6/16 z sześcioma niewykonanymi oraz10/16, niezgodne ingressy i ograniczenia pierwszego restore nie zostały zamienione na sukces.

Historia jest rozliczeniem integralnych wcześniejszych artefaktów i raportów, nie deklaracją ponownego wykonania wszystkich dawnych prototypów. Pełną listę wcześniejszych prób i ich ograniczeń zachowują wskazane raporty oraz historical-attempts.json poprzedniego dossier. Nie uznaje się późniejszego sukcesu za samodzielny dowód usunięcia nieustalonej historycznej przyczyny.

## 8. Odziedziczone Low i nowe ustalenia

**Nowy potwierdzony wariant istniejącego S7A-REAUD-R01: parserowe przepełnienie i IOException →500, §3.3.** Nierozwiązane technicznie w zakresie 7A po tym reaudycie: **0 Critical / 0 High / 0 Medium / 1 Low (R01, poprawa częściowa)**. R02 i pierwotne pięć ustaleń rekomendowane do zamknięcia; ich formalny status pozostaje do decyzji właściciela. Nie dodano odrębnego numeru Low dublującego R01 i nie podniesiono severity. Nie wykazano nowego pogorszenia pięciu odziedziczonych Low; pozostają:

| Ustalenie | Stan i granica dowodu |
|---|---|
| **S6E-AUD-R02** | **Low, otwarte.** Pełne 6D sprawdza równoczesne zapisy po 10000 linii i replay. R2 nie zmienia transakcji/SQL. Nie powtarzano całej kampanii E9 z korelacją XE/OS i nie wypełniono dawnych luk dwóch operacji/czterech dokumentów |
| **S6E-REAUD-R01** | **Low, otwarte.** Jeden pełny standard bez zmian deadline/retry; nie wyjaśnia dawnych opóźnień i timeoutów |
| **S6B-AUD-R03** | **Low, otwarte.** Własne SA06: Products256001 B, create8000001 B, resolve/compare po 4000001 B nadal dają **500 zamiast413**, kontrolowany stan i liczniki bez zmian. Są to **0/4 odpowiedzi zgodnych z normatywnym 413**, choć asercje charakterystyki przeszły. Dawne odrzucanie poprawnego dużego chunked produktu nie jest uznane za naprawione; nie powtarzano tego wariantu w SA06 |
| **OPT1-AUD-R01** | **Low, otwarte.** EF, objęte SQL i regex guardu bez zmiany w R2. Brak nowej deklaracji pełnego parsera lub ochrony przed dowolnym DBA SQL; warunek powrotu przy zmianie EF/zapytań zachowany |
| **4C-REAUD-R01** | **Low, otwarte.** Finanse/rabaty bez zmiany; nie powtarzano wszystkich 16 dawnych różnic diagnostycznych. Warunek powrotu z 4B-B pozostaje |

**4B-B Deferred; WPF poza rozwojem i obowiązkową regresją, problemy zachowane.** Historyczne402/409, E9 26/38 oraz luki dowodowe wcześniejszych etapów pozostają. Nowe wyniki nie rozszerzają wcześniejszej akceptacji ryzyka ani nie zamykają tych pięciu ustaleń.

## 9. Sprzątanie i niezmienność po audycie

Potwierdzono cleanup **8/8 własnych hostów harnessu wraz z bazami i keyringami** (sześć regresyjnych, własny HTTP i osobna diagnostyka), odrębnych procesów startu M7-A i jego keyringu oraz **4/4 własnych baz procedury** (źródło i trzy cele restore). Własne robocze pliki kopii usunięto; sumy, logi, pełne stany i źródła narzędzi zachowano. Fixture .NET zakończyły disposal. Końcowy katalog zawiera te same **11 historycznych baz testowych**, z tymi samymi nazwami/datami/stanie; ich zawartości nie modyfikowano i nie badano ponownie.

Przed zamknięciem dowodów ponownie zweryfikowano wszystkie **1343/1343 plików kandydata**, historyczne **11679/11679** obiektów, biblioteki, HEAD i indeks oraz pusty staging. Jedyny przyrost poza ignorowanym dossier to niniejszy raport. Nie dokonano niezależnego reaudytu własnej implementacji: aplikację zastano po drugiej rundzie remediation i pozostawiono niezmienioną.

Dowody: [cleanup](../artifacts/stage7a-second-reaudit-20270101/owned-cleanup.json), [kontrola końcowa](../artifacts/stage7a-second-reaudit-20270101/candidate-final-verification.json), final-evidence-manifest.json i second-reaudit-seal.json w dossier. Narzędzia należy odtwarzać w nowych katalogach i na nowych własnych bazach; nie nadpisywać zakończonych katalogów dowodowych.

## 10. Ryzyka rezydualne i decyzja

Środowisko: Windows, Chromium, LocalDB, target .NET 10 / runtime 10.0.16, SDK 11.0.101, Node 22.15.0. Brak produkcyjnego reverse proxy, HTTP/3, wielowęzłowego rollout, całościowego RSS, pełnego testu obciążenia i SLA. Nie prowadzono nowego audytu kryptografii, CredentialService, prawa, live integracji lub całego łańcucha zależności. Zastane ostrzeżenia buildów pozostają jawne w logach.

Profil nadal nie ma autosave/receipt gwarantującego odzyskanie edycji po utracie całej przeglądarki; niepewny wynik nie staje się pewnym rollbackiem. Pełna ochrona przyjmowania/odświeżania Seller, provenance i U06 nie jest odebrana w 7A i pozostaje zakresem 7C/7I. Runbook nie stanowi upoważnienia do aktualizacji bazy użytkownika lub produkcji.

Surowe dowody pozostają **lokalne, ignorowane przez Git; zewnętrznej kopii nie wykonano**. Czysty klon ich nie zawiera. Próby kopii syntetycznych nie oznaczają wykonania kopii danych właściciela lub niezależnego przechowania dossier.

**Rekomendacja końcowa: nadal wstrzymać formalną akceptację całego 7A, dopóki właściciel nie rozliczy pozostałego wariantu S7A-REAUD-R01.** Usunięcie luki wraz z osobną niezależną weryfikacją albo jawna akceptacja tego konkretnego Low wymaga decyzji właściciela. Dodatnia regresja 6715/6715 nie unieważnia rzeczywistych 500 we własnych próbach. **S7A-REAUD-R02 i S7A-AUD-R01–R05 rekomendowane do formalnego zamknięcia**, pięć odziedziczonych Low pozostaje otwartych. **Formalny baseline 6507/6507 bez zmian. Raport nie dokonuje formalnej akceptacji. 7A i cały etap 7 pozostają nieodebrane; 7B–7J nierozpoczęte. Po przekazaniu oczekiwanie na właściciela.**
