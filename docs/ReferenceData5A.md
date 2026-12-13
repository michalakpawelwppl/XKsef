# 5A — uproszczenie technicznych katalogów (2026-12-13)

> Aktualizacja: na kolejne zlecenie właściciela wykonano zintegrowaną konfigurację VAT etapu 5, nową migrację `20261213100000` oraz publikację technicznego wydania na bazie roboczej. Wcześniejsze ograniczenia prac wyłącznie do 5A i informacje o braku publikacji opisują stan historyczny. Bieżący zakres, wyniki, rozliczenie R01–R08 i instrukcja aplikacji: [VatConfigurationStage5.md](VatConfigurationStage5.md). Etap 5 nadal wymaga pełnej regresji i niezależnego audytu przed formalnym odbiorem.

## Obowiązująca decyzja właściciela — 2026-12-13

xKsef jest programem do wystawiania i obsługi faktur, nie systemem interpretacji prawa podatkowego. Użytkownik samodzielnie wybiera VAT i odpowiada za decyzje podatkowe. W całym projekcie, także w przyszłych etapach, aplikacja nie analizuje przepisów i nie wykorzystuje ich do ograniczania wyborów, blokowania dokumentów, ostrzegania, wymuszania potwierdzeń ani zmiany danych. Nadal obowiązują techniczna poprawność danych i obliczeń, obsługiwany format FA(3), rzeczywiste możliwości funkcji i autoryzacja. Ograniczeń technicznych nie przedstawiamy jako oceny podatkowej.

Właściciel zaakceptował w całości punkty 1–10 planu uproszczenia 5A i zlecił implementację. Dotychczasowy wymóg naprawy R01–R08 przez rozwijanie macierzy prawnej anulowany. Nie obowiązuje macierz od 1.01.2026 ani jakiegokolwiek innego okresu. Wszystkie 14 kodów VAT, także 22/7/3/oo, jest dostępnych w katalogu niezależnie od dat; konfiguracja firmy jest preferencją użytkową.

| Decyzja | Obowiązujący zakres | Zastąpione założenia |
|---|---|---|
| A1 | Centralny VAT, dostępność firmy, zachowanie starego wyboru | Prawne okresy, ostrzeżenia, rozstrzygnięcia i blokady datowe |
| A2 | Jedna opcjonalna podstawa, rodzaj/treść, słownik lub tekst własny, trzy stany domyślności | Badanie prawnego okresu i uprawnienia podatnika |
| A3 | Hierarchia, kolejność i reset, bez niejawnej podmiany | Dostępność wynikająca z interpretacji prawa |
| B1 | ISO, minor units, historia, FA(3), możliwości sales-v4, dotychczasowe skale | Bez zmian |
| B2 | Snapshoty, wersje, pochodzenie, brak refresh/backfill, zgodność replay | Prawna rewalidacja snapshotów i okresy VAT |
| B3 | Techniczna projekcja A/B/C, normalizacja i limit, Draft bez pełnej podstawy | Ocena prawa do zwolnienia i kwalifikacja wyjątków podatkowych |
| B4 | Wersjonowanie, atomowość, idempotencja, integralność, historia i autoryzacja | Prawne potwierdzenia publikacji i aktywacja VAT według dat |
| L1–L3 | Zapis historyczny | Cała macierz, zakres prawny, interpreter i cztery wyniki wycofane |

W B3 zachowano wcześniejszy techniczny kontrakt reprezentacji obsługiwanego FA(3), bez skracania lub obchodzenia limitów. Nie dodaje się kwalifikatora prawnych wyjątków. Zmiana dotyczy także późniejszych etapów produktów, XML i wystawiania: silnika prawnego nie przenosi się do innego pakietu ani nie pozostawia pod wyłączoną flagą. Techniczne wymagania dokumentów pozostają.

| Pakiet | Aktualny zakres |
|---|---|
| 5A | Katalogi techniczne VAT/podstaw/walut, struktura, ISO/XSD, wersje, publikacja, niezmienność, autoryzowany odczyt i klient |
| 5B | Snapshoty i serwerowy resolver wyboru, pochodzenie, persystencja/replay; bez oceny podatkowej |
| 5C | Dostępność firmy, hierarchia wartości domyślnych, kolejność użytkownika, reset, uprawnienia i React; bez datowego filtrowania VAT |
| 5D | Integracja z kalkulatorami, techniczna gotowość i projekcja FA(3), zgodność .NET/React, regresja i odbiór etapu |

5B–5D pozostają nierozpoczęte. Algorytmy i skale bez zmian. R01/R02/R06/R07/R08 realizowane przez usunięcie funkcjonalności; R03 przez ochronę INSERT/UPDATE/DELETE; R04 przez poprawny kontrakt odmowy; R05 przez walidację uproszczonego DTO. Żadne ustalenie nie jest formalnie zamknięte przed ponownym audytem.

## Bieżąca realizacja

Stan wejściowy master, HEAD/lokalny origin/master 4aebe6bbb22bbd5c87a006d7cabf9ccdeecbd71d, 11 M/59 N, pusty staging. Zachowano kopię wejścia poza repozytorium. Dotychczasowe raporty i wyniki pozostają poniżej. Baseline formalny 5739/5745 bez zmian.

Pakiet schema 3, sequence 2, central-technical-2026-12-13: 14 VAT, 7 podstaw, 307 walut (178 aktywnych/129 historycznych). Pochodzenie obejmuje XSD, dwa ISO XML i kuratorowany plik propozycji podstaw; nie jest potwierdzeniem uprawnienia podatnika. 30 PDF potrzebnych wyłącznie wycofanej analizie usunięto z aktywnego zbioru; historyczne raporty i ich oficjalne adresy URL zachowano.

Brak uniwersalnego dowodu stanu wszystkich potencjalnych wdrożeń. Dokumentacja wskazuje wyłącznie izolowane testy, ale nie odpytywano ani nie zmieniano roboczej bazy. Dlatego pierwotna migracja 20261212100132 pozostaje niezmieniona; dodano uzupełniającą 20261213090000_SealPublishedReferenceCatalogs, z modelem docelowym zgodnym z dotychczasowym snapshotem.

Nowe triggery INSERT wymagają transakcyjnego Exclusive applock publikacji i odrzucają sekwencje nie większe od zakończonego head. Dotychczasowe triggery UPDATE/DELETE pozostają. Down odmawia osłabienia ochrony przy opublikowanej historii. Czytelnik zachowuje Shared applock i kontrolę hasha.

Wyniki rozszerzonego zakresu i faktyczne wdrożenie lokalne opisuje [raport zintegrowanej konfiguracji VAT](VatConfigurationStage5.md). Samo uproszczenie 5A nie stanowi formalnego odbioru.

## Lokalna baza robocza — migracje zastosowane 2026-12-13

Na wyraźne zlecenie właściciela zastosowano do istniejącej bazy `xKsef` na `(LocalDb)\MSSQLLocalDB` obie migracje: `20261212100132_AddCentralReferenceCatalog` i `20261213090000_SealPublishedReferenceCatalogs`. Historia wzrosła z 20 do 22 wpisów; powstało pięć tabel katalogu i osiem triggerów. Nie zmieniano plików migracji ani kontroli zgodności historii przy starcie API. Wcześniejsze informacje o niewykonanych migracjach roboczych opisują stan sprzed tego zlecenia.

Przed aktualizacją wykonano `BACKUP DATABASE ... WITH COPY_ONLY, CHECKSUM` i pomyślne `RESTORE VERIFYONLY ... WITH CHECKSUM`. Kopia: `%TEMP%/xksef-local-db-recovery-20261213/xKsef-before-5A-20261213-080751.bak`. Przejrzany skrypt obu migracji jest addytywny i nie modyfikuje tabel biznesowych. Po aktualizacji zachowano m.in. 191 faktur importowanych, 4 faktury sprzedaży, 7 pozycji sprzedaży, 6 kontrahentów, 9 tenantów i 10 członkostw. Próba logowania utworzyła standardową sesję przeglądarkową.

API w profilach Visual Studio używa środowiska Development i `ConnectionStrings:DefaultConnection` z `appsettings.Development.json`: LocalDB, baza `xKsef`, uwierzytelnianie Windows. Nie stwierdzono nadpisania tego połączenia przez User Secrets ani bieżące zmienne środowiskowe. Fabryka `AppDbContextFactory` celowo używa `offline.invalid / AppModelOnly` do generowania modelu bez uruchamiania API. To przyczyna błędu połączenia przy ręcznym `database update` bez jawnego wskazania rzeczywistego połączenia. Nie zmieniano fabryki.

Po udanej kompilacji API wykonano z katalogu repozytorium (ciąg poniżej zawiera wyłącznie lokalne uwierzytelnianie Windows):

```powershell
dotnet ef database update 20261213090000_SealPublishedReferenceCatalogs --project xKsef.Infrastructure --startup-project xKsef.Api --context AppDbContext --no-build --connection 'Server=(LocalDb)\MSSQLLocalDB;Database=xKsef;Integrated Security=true;TrustServerCertificate=true'
```

`NU1510` dotyczy jawnego `System.Security.Cryptography.Xml` dostępnego już w platformie; kompilacja API zakończyła się z jednym ostrzeżeniem i zerem błędów. Bez zmian zależności i bez globalnego wyciszania ostrzeżeń. Nie ustalano przyczyny sposobu obsługi ostrzeżenia w poprzedniej sesji Package Manager Console, której logu nie udostępniono.

Walidacja bieżącego pakietu `central-technical-2026-12-13` zakończyła się kodem 0: 14 VAT, 7 podstaw, 307 walut, SHA-256 `8825D5A38C35A2C15252BA963038C055B822D074040A98CB303E2A97B36B9E28`. Publikacja nie jest wymagana przez start API ani obecną implementację formularza sprzedaży, więc jej nie wykonywano. `ReferenceCatalogHead.PublishedSequence` pozostaje NULL; endpoint katalogu nie jest jeszcze gotowy do zwracania wydania (503 dla uprawnionego odczytu). Nie oznacza to rozpoczęcia 5B–5D ani odbioru 5A.

API uruchomiono z profilem `TEST`, z jednorazowym parametrem `--Ksef:WarmupOnStartup=false`, bez zmiany konfiguracji Visual Studio i bez połączeń live KSeF/GUS. Potwierdzono start na HTTP 5102 i HTTPS 7127 oraz HTTP 200 dla `/openapi/v1.json` i `/login`. Rzeczywiste logowanie konta developerskiego zwróciło 200. Konto `testadmin` nie ma członkostw w firmach, dlatego pełne otwarcie formularza wymaga sprawdzenia w sesji właściciela z dostępem do firmy; nie dodawano członkostw ani nie obchodzono autoryzacji.

Końcowe porównanie znanych i zastosowanych migracji: zero różnic. Porównanie liczników wszystkich dotychczasowych tabel biznesowych przed/po: zero różnic. Trasa `/app/sales-drafts/new` zwraca 200, anonimowy odczyt `/api/sales-invoices/form-options` zwraca prawidłowe 401. Nie jest to potwierdzenie załadowania formularza z uprawnieniami firmy; ten krok pozostaje do sprawdzenia przez właściciela. Po próbie zatrzymano własny proces diagnostyczny, aby zwolnić porty dla Visual Studio. Pliki kodu i zależności pozostawiono bez zmian; zaktualizowano wyłącznie dokumentację i bieżący status w AGENTS.md.

## Archiwum — wcześniejsza implementacja, raporty i decyzje zastąpione

Poniższy zapis jest historyczny. Opisane w nim pliki źródłowe i mechanizmy mogły zostać usunięte z implementacji w wyniku decyzji 2026-12-13. Audyt 5A wykazał 6 Medium (R01–R04, R07–R08) i 2 Low (R05–R06), bez Critical/High; regresja audytowa 4348/4348. Uproszczenie nie oznacza formalnego zamknięcia tych ustaleń.

# 5A — realizacja L1–L3 i dowody weryfikacji

Stan na **2026-12-12**. Właściciel formalnie zaakceptował **5A-L1 (wariant C), L2 i L3**; wiążący zapis w §29 specyfikacji. Bieżące uzupełnienie dotyczy wyłącznie 5A. **5A zaimplementowany i zweryfikowany w zaakceptowanym zakresie, gotowy do niezależnego audytu.** Nie wykonano niezależnego audytu ani formalnego odbioru 5A. Historia pierwszej realizacji i jej 4251/4251 pozostaje zachowana na końcu jako stan sprzed tych decyzji.

## Wejście i zakres przyjęty przez właściciela

Wejście zweryfikowane: master, HEAD/lokalny origin/master 4aebe6bbb22bbd5c87a006d7cabf9ccdeecbd71d, **11 M/24 N**, staging pusty, brak usunięć; pierwsza implementacja 5A i blokada LegalMatrixNotVerified. Wszystkie wcześniejsze zmiany zachowano. Baseline formalny **5739/5745**, z sześcioma określonymi błędami schowka WPF, pozostaje bez zmian.

L1: pełna weryfikacja od **2026-01-01**, ogłoszone zmiany przyszłe i wcześniejsze reguły wpływające na objęte transakcje. Ta granica oznacza kompletność przeglądu, nie datę powstania stawek ani granicę obsługi dokumentów. Zachowano wszystkie 14 kodów, ustalone dane historyczne, możliwość historycznego Draft/importu/odczytu oraz dotychczasowe snapshoty i wyniki. Nie zgadujemy początków i nie odtwarzamy całej historii od 2004.

L2: katalog standardowej sprzedaży krajowej; znaczenie i warunki WDT/eksportu/usług zagranicznych, okres i warunki oo. Marża, OSS, VAT RR, import, WNT, system kaucyjny i skład VAT mają opisane ograniczenia. Zaliczki/korekty uwzględniono jako wpływ prawa, bez obsługi nowych dokumentów. L3: cztery wyniki, bez pełnego CN/PKWiU i oceny dowodów podatkowych. Zwykłe 23/8/5 wybrane przez użytkownika nie wymagają dodatkowego potwierdzenia tylko z powodu braku klasyfikatora.

Nie rozpoczęto 5B–5D. Dostępność według ustawień firmy, integracja zapis/approve i React pozostają tym pakietom; 5A dostarcza czysty model interpretacji. Nie zmieniono algorytmów finansowych, minor units kalkulatorów, historycznych hash/replay ani zaakceptowanego formularza. WPF, 4B-B, OPT1-AUD-R01 i 4C-REAUD-R01 bez zmian. Migracje/publikacja tylko na izolowanych bazach testowych, bez roboczej bazy i live KSeF/GUS.

## Wydanie i model okresów

Wersja **central-2026-12-12-l1-l3**, schema **2**, sequence **1**. Jest to pierwsze nieodebrane wydanie katalogu; schema nie zmienia wersji istniejących faktur. Nie powstała dodatkowa migracja ponad przygotowaną wcześniej 20261212100132_AddCentralReferenceCatalog; nowe metadane mieszczą się w istniejącym JSON definicji/manifestu.

| Zbiór | Liczba |
|---|---:|
| Wpisy VAT / odrębne kody FA(3) | 23 / 14 |
| Kuratorowane podstawy zwolnienia rodzaju A | 7 |
| Waluty ISO / aktywne / wyłącznie historyczne | 307 / 178 / 129 |
| Reguły opisowe dat | 9 |
| Identyfikowalne reguły macierzy | 32 |
| źródła z utrwalonymi bajtami i oceną wpływu | 33 |
| Pozycje raportu pokrycia A01–F04 | 33 |
| Niezależne literalne przypadki prawne | 57 |

ReferencePeriod odróżnia Known (konkretna data), Open (prawnie otwarta granica), Unknown (brak ustalenia) i NotUniversal (brak jednego okresu dla kodu). Przedział jest od włącznie/do wyłącznie. Brak daty nie jest automatycznie nieskończonością; Contains przy Unknown/NotUniversal nie potwierdza daty. DTO jawnie przekazuje rodzaje granic. LegalRateValue jest null dla zw/np I/np II/oo, mimo zachowanego technicznego Value=0; dla 0 KR/WDT/EX jest rzeczywistym 0%.

Każda podstawa ma osobny VerifiedDescriptionPeriod od 2026-01-01: jest to zakres zweryfikowanego opisu, nie wymyślony początek istnienia zwolnienia. Nieznany historyczny początek Period pozostaje Unknown. Zweryfikowano cytaty i warunki art. 113 ust. 1/9, art. 43 ust. 1 pkt 18/19/26/37/38. Katalog nie musi obejmować wszystkich zwolnień; brak gotowych B/C nie blokuje odbioru. Ręczne A/B/C pozostają strukturalnie dopuszczalne w czystym kontrakcie; zapis pojedynczej podstawy i trzy stany dziedziczenia realizuje dopiero 5B/5C.

## Kontrakt interpretacji L3

| Wynik | Znaczenie w 5A | Docelowe zachowanie dokumentów, bez implementacji w 5A |
|---|---|---|
| Permissible — dopuszczalna | Reguła i dostarczone fakty dopuszczają wybór w sprawdzanym zakresie | Draft i approve dozwolone przy pozostałych kontrolach |
| Impermissible — niedopuszczalna | Zweryfikowana reguła albo kod/wartość/kwalifikacja wyklucza wybór | Draft dozwolony, approve zablokowany |
| RequiresResolution — wymaga rozstrzygnięcia | Znana reguła, ale brak konkretnych faktów lub nierozstrzygnięte przejście | Draft dozwolony, approve po rzeczywistym rozstrzygnięciu |
| OutsideVerificationScope — poza zakresem | Okres sprzed 2026 lub wyłączona procedura | Draft dozwolony, approve po świadomym potwierdzeniu tylko dla obsługiwanej procedury |

Brak obowiązkowej zweryfikowanej reguły powoduje techniczny UnverifiedLegalRule; nie jest piątym wynikiem podatkowym ani możliwością obejścia przez użytkownika. RelevantDate musi ustalić przyszły wywołujący na podstawie reguły daty; interpreter nie kopiuje automatycznie IssueDate. ConditionsEstablished jest wynikiem ustalenia przesłanek przekazanym przez przyszłego wywołującego, nie zaimplementowanym checkboxem zgody. Reguła resolution pozostaje RequiresResolution nawet po ustawieniu tego pola na true. Samo potwierdzenie nie omija niezgodności kodu/wartości, nieobsługiwanej procedury ani możliwości sales-v4.

Kontrakt sprawdzania ręcznej podstawy ocenia tylko kompletność A/B/C + treść (256 znaków); Permissible w tym kontrakcie nie dowodzi legalności treści ani gotowości XML. Podstawa słownikowa dodatkowo wymaga zgodności identyfikatora, rodzaju, treści i zweryfikowanego okresu opisu. Opcjonalny brak podstawy nie staje się automatycznie kompletną fakturą FA(3); wymagania agregacji B3 i prawa pozostają przyszłej integracji.

## Przepisy i ważne granice

- Art. 146ef: warunkowo otwarty koniec podwyższonych stawek, bez fikcyjnego końca na dzień przeglądu.
- Paliwa: 8% tylko dla ustawowo objętych towarów i warunków w przedziałach **[2026-03-31,2026-07-01)**, **[2026-08-17,2026-09-01)**, **[2026-10-03,2027-01-01)**. Przerwy nie są wypełniane domysłem. Poza nimi właściwy standard 23%; w oknie brak faktów wymaga rozstrzygnięcia, a towar nieobjęty preferencją nie traci zwykłego 23%. Poprawka 418 wskazuje CN 2710 19 42/44.
- Art. 145e: koniec szczególnego oo według daty obowiązku podatkowego 2026-12-31; od 2027 brak tej konkretnej podstawy. Nie jest to globalne skasowanie historycznego kodu oo.
- Eksport: nowelizacja 1446 od 2026-11-18 i art. 3 przejściowy; mogą być istotne wcześniejsze zaliczki i otwarte terminy deklaracji.
- Art. 41: 14b jest uchylony w aktualnym tekście; okresy i proporcja wynikają z 14c–14d. Reguły wykonania/zaliczki/szczególnych dat 14a,14e–14h nie są sprowadzane do daty faktury.
- Ogłoszone 1270/1509: różne wejścia w życie, w tym 2026-12-01 i lata 2027–2029; wpływ na katalog/warunki opisany, bez nowych procedur. Nowe 43 ust. 1 pkt 23a z 1556 nie wymusza rozszerzenia niewyczerpującego katalogu siedmiu podstaw.

## Końcowy rejestr 33 zagadnień

**21 rozwiązanych, 8 częściowo w zakresie (zweryfikowana część wskazana poniżej), 4 poza zakresem, 0 nadal blokujących w zaakceptowanym zakresie L1–L3.** Nie jest to deklaracja kompletnej kwalifikacji wszystkich transakcji ani pełnej historii przed 2026.

| Id | Klasyfikacja | Decyzja zakresowa | Zweryfikowana część / granica | Identyfikatory reguł |
|---|---|---|---|---|
| A01 | Rozwiązane i zweryfikowane | L1/L2 | Zamknięty wykaz 33 źródeł z wersjami, hashami i oceną wpływu; 29 dodatkowych aktów, rozdzielone zmiany obowiązujące/przyszłe. | ordinary-current, published-future-context |
| A02 | Rozwiązane i zweryfikowane | L1/L3 | Known/Open/Unknown/NotUniversal; nieznane i nieuniwersalne granice nie dają pozytywnego Contains. | ordinary-current |
| A03 | Rozwiązane i zweryfikowane | L3 | 32 identyfikowalne wiersze z okresami, źródłami, warunkami, wymaganymi faktami i niezależnymi przypadkami. | rate-transition |
| A04 | Rozwiązane i zweryfikowane | L3 | 14 kodów niezależnie porównanych z TStawkaPodatku; prawne 0% oddzielone od technicznego zera zw/np/oo. | ordinary-current, domestic-zero-current |
| B01 | Częściowo w zakresie | L1 | 22/7: zachowano znany koniec dawnego reżimu i nieznany początek; pełna rekonstrukcja sprzed 2026 wyłączona przez L1. | historical-numeric, prior-performance, advance-transition |
| B02 | Częściowo w zakresie | L1 | 3: poprawiono zawężenie do taksówek; obejmuje także historyczne towary rolne, źródło 2008/444. Pełna historia sprzed 2026 poza L1. | historical-numeric, prior-performance, advance-transition |
| B03 | Częściowo w zakresie | L1 | Zachowano ustalone ramy 146a/146aa/146ea; aktualny 146ef zweryfikowany odrębnie. Pełne dawne warunki fiskalne poza L1. | historical-numeric, prior-performance, advance-transition |
| B04 | Częściowo w zakresie | L1 | 5: zachowano znany początek 2011; brak fikcyjnego globalnego końca podczas preferencji produktowych. Pełna wcześniejsza historia poza L1. | historical-numeric, prior-performance, advance-transition |
| B05 | Częściowo w zakresie | L1 | Dawne reguły dat nie są rekonstruowane w całości; wpływ wcześniejszego wykonania/zaliczki na bieżącą transakcję uwzględniony. | historical-numeric, prior-performance, advance-transition |
| C01 | Rozwiązane i zweryfikowane | L1/L2/L3 | Zweryfikowane art. 19a oraz 41 ust. 14a i 14c–14h: wykonanie, okresy, zaliczki, szczególne daty, zmiana zwolnienia. 14b uchylony. | rate-transition, advance-transition, invoice-date-rule, partial-service, exemption-transition |
| C02 | Częściowo w zakresie | L1/L2/L3 | Dawna czasowa preferencja żywności poza pełnym zakresem L1; brak globalnego wyłączenia 5%, zachowany wpływ wcześniejszego wykonania/zaliczek. | ordinary-current, prior-performance, advance-transition |
| C03 | Częściowo w zakresie | L1/L2/L3 | Pełna tarcza/energia 2022 poza L1; wcześniejsze fakty istotne dla transakcji od 2026 wymagają ustalenia właściwej daty. | ordinary-current, prior-performance |
| C04 | Rozwiązane i zweryfikowane | L1/L2/L3 | Zweryfikowane wszystkie okna paliw 2026, przedłużenia, przerwy i poprawione kody CN; nie wyłączono globalnie 8/23. | fuel-standard, fuel-spring, fuel-august, fuel-autumn |
| C05 | Rozwiązane i zweryfikowane | L1/L2/L3 | Warunki preferencji kosmetycznych, nawozowych i przejściowych wyrobów medycznych odnotowane; kwalifikacja towaru/usługi poza automatyzacją L3. | domestic-preferences |
| C06 | Rozwiązane i zweryfikowane | L1/L2/L3 | Warunkowe krajowe 0% według art. 83 i rozporządzenia 2023/2670 z nowelizacjami; wygasłe epizody nie są aktualną uniwersalną preferencją. | domestic-zero-current, domestic-preferences |
| C07 | Częściowo w zakresie | L1/L2/L3 | 145e: bieżący epizod i koniec według daty obowiązku podatkowego zweryfikowane; kompletna historia poprzednich reżimów poza L1. | reverse-charge-current, reverse-charge-expired |
| C08 | Rozwiązane i zweryfikowane | L1/L2/L3 | Warunkowy otwarty koniec 146ef odróżniony od daty przeglądu; skutki ogłoszonych 1270/1446/1509/1556 ujęte. | ordinary-current, published-future-context |
| D01 | Rozwiązane i zweryfikowane | L2/L3 | Zwykły jawny wybór 23/8/5 nie wymaga dodatkowego potwierdzenia tylko z braku CN/PKWiU; konkretna niejednoznaczność ma osobny wynik. | ordinary-current, domestic-preferences |
| D02 | Rozwiązane i zweryfikowane | L2/L3 | Znaczenie WDT, art. 20/42 i wymagane fakty; brak automatycznej oceny dowodów zgodnie z L2/L3. | wdt-current |
| D03 | Rozwiązane i zweryfikowane | L2/L3 | Eksport przed/po 18.11.2026 i przejście z art. 3 nowelizacji 1446; rozstrzygnięcie dowodów pozostaje oceną transakcji. | export-before-amendment, export-after-amendment, export-transition |
| D04 | Rozwiązane i zweryfikowane | L2/L3 | np I/II: miejsce świadczenia, art. 100, wyjątki przewozu morskiego/lotniczego i ogłoszone zmiany; sam kraj nie rozstrzyga. | outside-services-current, outside-services-100-current, outside-services-future |
| D05 | Rozwiązane i zweryfikowane | L2/L3 | Prawo podatnika, wybór ryczałtu i przesłanki oo odrębne od poprawności katalogu; bez automatycznego kwalifikatora L3. | ordinary-current, taxi-current, reverse-charge-current |
| E01 | Rozwiązane i zweryfikowane | L1/L3/A2 | Art. 113 ust. 1: opis od 2026, próg 240000 i warunki/wyłączenia; zmiana przyszła 1270 odnotowana, bez kalkulacji obrotu. | exemption-pl-113-1 |
| E02 | Rozwiązane i zweryfikowane | L1/L3/A2 | Art. 113 ust. 9: rozpoczęcie działalności, proporcja i warunki przejścia 2025/2026; bez domniemanego prawa podatnika. | exemption-pl-113-9 |
| E03 | Rozwiązane i zweryfikowane | L1/L3/A2 | Art. 43 ust. 1 pkt 18: zakres opieki medycznej i podmiotu; okres zweryfikowanego opisu oddzielony od początku przepisu. | exemption-pl-43-1-18 |
| E04 | Rozwiązane i zweryfikowane | L1/L3/A2 | Art. 43 ust. 1 pkt 19: kwalifikacje zawodowe i cel świadczenia; brak automatycznej oceny kwalifikacji. | exemption-pl-43-1-19 |
| E05 | Rozwiązane i zweryfikowane | L1/L3/A2 | Art. 43 ust. 1 pkt 26: warunki podmiotowe/przedmiotowe edukacji; opis nie potwierdza uprawnienia dowolnego dostawcy. | exemption-pl-43-1-26 |
| E06 | Rozwiązane i zweryfikowane | L1/L3/A2 | Art. 43 ust. 1 pkt 37: ubezpieczenia i pośrednictwo w ustawowym zakresie; warunki konkretnej transakcji po stronie użytkownika. | exemption-pl-43-1-37 |
| E07 | Rozwiązane i zweryfikowane | L1/L3/A2 | Art. 43 ust. 1 pkt 38: kredyt/pożyczka/pośrednictwo, ustawowe wyłączenia i możliwość wyboru opodatkowania; nie każda usługa finansowa. | exemption-pl-43-1-38 |
| F01 | Poza zakresem | L2/L3 | System kaucyjny i skład VAT: wpływ przepisów odnotowany, implementacja procedur wyłączona przez L2. | published-future-context |
| F02 | Poza zakresem | L2/L3 | Marża/OSS/VAT RR/import/WNT: ograniczenia opisane, obsługa dokumentów/procedur wyłączona przez L2. | published-future-context |
| F03 | Poza zakresem | L2/L3 | Draft/save/approve, ustawienia firm i integracja formularza: 5B–5D według L3. W 5A tylko model i czysty kontrakt. | published-future-context |
| F04 | Poza zakresem | L2/L3 | Generator XML, OutsideKsef i walidacja live KSeF: przyszłe etapy, bez rozszerzenia L2/L3; zaakceptowane B3 zachowane. | published-future-context |

## Oficjalne źródła i wpływ

Kontrola źródeł na 2026-12-12, lokalne kopie w docs/analysis/reference-data-sources oraz oficjalny XSD w analysis/fa3-sources. Każdy wpis pakietu zawiera URL, wersją, datą kontroli i SHA-256 bajtów. Test sprawdza zamrożone pliki. Poniższe opisy wpływu odpowiadają SourceImpacts; nie są pełnymi cytatami aktów. Ocena dotyczy zaakceptowanych granic L1–L3, bez deklarowania konsultacji podatkowej, której nie przeprowadzono.

| źródło / URL | Wersja / istotne przepisy | Wpływ na katalog |
|---|---|---|
| [iso-current](https://www.six-group.com/dam/download/financial-information/data-center/iso-currrency/lists/list-one.xml) | SIX List One, publication 2026-09-17 | ISO currency metadata only; no expansion of calculator precision. |
| [iso-history](https://www.six-group.com/dam/download/financial-information/data-center/iso-currrency/lists/list-three.xml) | SIX List Three, publication 2026-01-01 | ISO currency metadata only; no expansion of calculator precision. |
| [fa3](https://crd.gov.pl/wzor/2025/06/25/13775/schemat.xsd) | FA(3) 1-0E, 2025-06-25 | Independent closed VAT/currency vocabulary; XSD availability is not legal qualification. |
| [vat-law](https://dziennikustaw.gov.pl/D2026000126301.pdf) | VAT consolidated text 2026/1263; historical provisions and current conditional rates | Current-law base through 2026-08-26 plus identified amendments; art. 41/43/113/146ef and conditional qualifications. |
| [du-2008-444](https://api.sejm.gov.pl/eli/acts/DU/2008/444/text.pdf) | Art. 2–3; historical 3% goods | Corrects the overly narrow taxi-only description; no complete pre-2026 reconstruction (L1). |
| [du-2022-2180](https://api.sejm.gov.pl/eli/acts/DU/2022/2180/text.pdf) | Art. 9; art. 146ea/146ef/146ej | Basis of 2023 historical metadata and conditional elevated rates from 2024; preserved history. |
| [du-2023-2670](https://api.sejm.gov.pl/eli/acts/DU/2023/2670/text.pdf) | Sections 2–11, effective 2024-01-01, with the amendments below | Conditional domestic 8%/0% families, documentation requirements; food 0% expired before full coverage. |
| [du-2024-387](https://api.sejm.gov.pl/eli/acts/DU/2024/387/text.pdf) | Effective 2024-04-01; beauty services PKWiU | Continues in 2026: conditional 8%, without classifying an individual service. |
| [du-2024-1381](https://api.sejm.gov.pl/eli/acts/DU/2024/1381/text.pdf) | Section 10a: September 2024 flood aid | Temporary 0% until 2024-12-31; not a current global 0% rule. Prior acts may matter for advances/performance. |
| [du-2024-1399](https://api.sejm.gov.pl/eli/acts/DU/2024/1399/text.pdf) | Section 10b: building materials for flood victims | Temporary conditional 0% until 2025-03-31; no extension into 2026 assumed. |
| [du-2024-1944](https://api.sejm.gov.pl/eli/acts/DU/2024/1944/text.pdf) | Section 11: extension until 2025-03-31 | Fertilizer-related preference subsequently regulated by 2025/222; no global expiry of 8%. |
| [du-2025-222](https://api.sejm.gov.pl/eli/acts/DU/2025/222/text.pdf) | Art. 1/8; 2025-02-28 and 2025-04-01 | Medical-device transitional definitions, fertilizer annex entries, reverse-charge 145e extended to 2026-12-31. |
| [du-2025-896](https://api.sejm.gov.pl/eli/acts/DU/2025/896/text.pdf) | Art. 1–3; effective 2026-01-01 | 240000 PLN threshold and 2025/2026 transitional access; no automatic turnover computation. |
| [du-2025-1253](https://api.sejm.gov.pl/eli/acts/DU/2025/1253/text.pdf) | Section 10c until 2025-12-31 | Conditional humanitarian 0%: verify prior advances if relevant; no current universal preference. |
| [du-2026-417](https://api.sejm.gov.pl/eli/acts/DU/2026/417/text.pdf) | Section 11a effective 2026-03-31 | 8% eligible motor fuels, initial end 2026-04-30; read with 418 and all extensions. |
| [du-2026-418](https://api.sejm.gov.pl/eli/acts/DU/2026/418/text.pdf) | Correction effective 2026-03-31 | Correct diesel CN references to 2710 19 42 / 2710 19 44, not obsolete 2710 19 43. |
| [du-2026-573](https://api.sejm.gov.pl/eli/acts/DU/2026/573/text.pdf) | Section 11a extension | Extends eligible fuel 8% to 2026-05-15. |
| [du-2026-642](https://api.sejm.gov.pl/eli/acts/DU/2026/642/text.pdf) | Section 11a extension | Extends eligible fuel 8% to 2026-05-31. |
| [du-2026-699](https://api.sejm.gov.pl/eli/acts/DU/2026/699/text.pdf) | Section 11a extension | Extends eligible fuel 8% to 2026-06-15. |
| [du-2026-771](https://api.sejm.gov.pl/eli/acts/DU/2026/771/text.pdf) | Section 11a extension | Extends eligible fuel 8% to 2026-06-30. |
| [du-2026-1095](https://api.sejm.gov.pl/eli/acts/DU/2026/1095/text.pdf) | Section 11b; 2026-08-17 through 2026-08-31 | Separate eligible motor-fuel 8% window; do not fill July/early August/September gaps. |
| [du-2026-1288](https://api.sejm.gov.pl/eli/acts/DU/2026/1288/text.pdf) | Section 11c; 2026-10-03 through 2026-12-31 | Separate eligible motor-fuel 8% window; entry into force differs from start of preference. |
| [du-2026-1270](https://api.sejm.gov.pl/eli/acts/DU/2026/1270/text.pdf) | Art. 1 and 9; principal changes 2027-01-01, exceptions 2026-12-01/2027/2028 | 19a/place of supply/113 changes from 2027, deposit-rate date 41(14i) from 2026-12-01; VAT warehouse/other procedures remain outside L2. |
| [du-2026-1446](https://api.sejm.gov.pl/eli/acts/DU/2026/1446/text.pdf) | Art. 1(6), 3 and 7; export changes 2026-11-18 | Export evidence and advance rules amended; transitional applicability may include earlier transactions with open filing deadlines. |
| [du-2026-1509](https://api.sejm.gov.pl/eli/acts/DU/2026/1509/text.pdf) | Art. 8; 2027-01-01, 2028-07-01 and 2029-07-01 | Future distance-selling/platform/OSS changes; no extension of calculator or procedures. Scope/code meaning and conditions remain explicit. |
| [du-2026-1556](https://api.sejm.gov.pl/eli/acts/DU/2026/1556/text.pdf) | Art. 113/133; VAT amendment 2026-12-10 | New 43(1)(23a) does not invalidate seven curated bases; no requirement to add every exemption (L2/L3/A2). |
| [du-2024-1328](https://api.sejm.gov.pl/eli/acts/DU/2024/1328/text.pdf) | Place-of-supply regulation consolidated text; sections 3–4 | International maritime/air transport exceptions: do not infer np solely from route or recipient country. Refund chapters are not VAT-rate changes. |
| [du-2024-1899](https://api.sejm.gov.pl/eli/acts/DU/2024/1899/text.pdf) | Section 6a refund limit | Refund amount/proportionality, not a change to VAT-code values or service-place rules. |
| [du-2025-484](https://api.sejm.gov.pl/eli/acts/DU/2025/484/text.pdf) | Refund provisions amendments | Refund arrangements for qualifying institutions; not a new VAT-code value or a CN classifier. |
| [du-2025-1205](https://api.sejm.gov.pl/eli/acts/DU/2025/1205/text.pdf) | Place-of-supply/refund regulation amendment | Reviewed with the consolidated regulation; refund administration does not create a new rate-code period. |
| [du-2025-1660](https://api.sejm.gov.pl/eli/acts/DU/2025/1660/text.pdf) | Sections 6b/7b refund conditions | EU COVID-task refund/evidence provisions, not a global new 0% or exemption code. |
| [du-2026-561](https://api.sejm.gov.pl/eli/acts/DU/2026/561/text.pdf) | Sections 7/7a/7b/7c refund application evidence | KSeF identifiers and refund paperwork; no change to 14 VAT codes, no live KSeF requests. |
| [du-2026-1571](https://api.sejm.gov.pl/eli/acts/DU/2026/1571/text.pdf) | Section 6a refund maximum from 2026 | Refund limit for qualifying acquisitions, not VAT-rate availability or tax-point rules. |

## Powiązanie dowodów i bramka publikacji

LegalMatrixNotVerified pozostaje obowiązkową ochroną. Wydanie ma LegalMatrixVerified=true dopiero wraz z kompletną macierzą, raportem 33 pozycji bez blokera i utrwalonym LegalVerification. Dopuszczenie sprawdza zgodność wersji, ScopeFrom, VerifiedOn oraz hashy zawartości, macierzy, pokrycia i niezależnych oczekiwań testowych. Zmiana treści przy true odrzucana jako LegalVerificationStale. Hash wiąże dowody z wydaniem; nie jest dowodem poprawności prawnej ani podpisem osoby trzeciej.

Potwierdzenie jest zamrożone w tools/reference-data/review-approval.json i w pakiecie. Generator offline je odczytuje; nie wylicza ani nie odświeża go automatycznie. Brak potwierdzenia pozostawia false. Odczyt i publikacja weryfikują spójność dowodów. Syntetyczne potwierdzenia w helperze testowym są wyłącznie do mutowanych wydań w testach mechaniki SQL; osobny test publikuje rzeczywiste wydanie bez tego helpera.

| Dowód | SHA-256 |
|---|---|
| Zawartość przeglądu (bez flagi i samego potwierdzenia) | 2FD4C04836BF86FB0D73E9E4941F7B08E163FCC90774575E90B3EF824D2BA83D |
| Macierz | 0E035A2AAD169627EB18B75A0C208E214CADB7D7A94991E9CE4CE419BC6AABB0 |
| Raport pokrycia | A6E8A21DCFC67FF1953B777955B66745820CCF989CBD0CDB54C2325BA13B9AFE |
| Niezależny fixture 57 przypadków | 7E7E7BDCB4CA6163B3996A1F53EE1B0B6B1D33ED61A5EC6A124ABE76874D879A |
| Kanoniczne pełne wydanie z potwierdzeniem | AA16556BAC2167CBA937DF4B8BEEA660C42394EAE94753A2DC254F4B8D36D5F4 |

Przygotowanie hashy wymaga jawnego pliku, aby nie użyć starszej osadzonej kopii DLL:

~~~powershell
dotnet xKsef.DevelopmentTools/bin/Debug/net10.0/xKsef.DevelopmentTools.dll --reference-review-hashes xKsef.Infrastructure/ReferenceData/Data/2026-12-12.json
dotnet xKsef.DevelopmentTools/bin/Debug/net10.0/xKsef.DevelopmentTools.dll --verify-reference-data
~~~

Verify ukończonego wydania zwraca 0 i LegalMatrixVerified=True. Flaga bez dowodów/niezweryfikowany wiersz nadal odrzucane. Zmiana danych wymaga ponownego przeglądu i oddzielnego utrwalenia dowodów, a nie samego ponowienia generatora. Publikacja roboczej bazy nadal niewykonana i niezlecona; narzędzie nie wykonuje migracji ani sieci podatkowej.

## Weryfikacja końcowa i kryteria

### Rozliczenie kryteriów 5A

| Kryterium zaakceptowanego planu | Wynik / dowód |
|---|---|
| Globalne struktury i metadane; oddzielenie aktywności, FA(3), sales-v4 | Spełnione: model/DTO/API, niezależne źródła ISO/XSD, zachowane 135 możliwości kalkulatora |
| Źródła i pełna macierz w zakresie L1–L3 | Spełnione: 33 źródła/oceny wpływu, 32 reguły, 33 rozliczenia bez blokera w obowiązującym zakresie |
| Wszystkie 14 kodów, zero prawne i techniczne, okresy | Spełnione: niezależny TStawkaPodatku oraz testy granic i kwalifikacji |
| Podstawy zwolnienia, zakres niewyczerpujący | Spełnione: siedem zweryfikowanych cytowań/wersji opisu i warunków; ręczne A/B/C w kontrakcie |
| Waluty, bieżące/historyczne ISO, minor units | Spełnione dla utrwalonych SIX: 307 kodów; brak fikcyjnych historycznych minor units/symboli/dni wycofania |
| Bramka wydania i odrzucenie zmienionej treści | Spełnione: bool sam nie wystarcza, osiem mutacji, blokujący/niezweryfikowany wiersz, stale proof przed SQL |
| Atomowość/idempotencja, konflikt, rollback/anulowanie, współbieżność | Spełnione: 14/14 SQL na izolowanych bazach, realne oczekiwanie czytelnika na blokadę |
| Publikacja rzeczywistego zweryfikowanego wydania | Spełnione: osobny test bez syntetycznego Bind; 0 błędów w końcowym przebiegu |
| Historia, niezmienność publikacji i spójny odczyt | Spełnione: triggery, retry historyczny bez cofania head, kontrola treści po odczycie |
| Migracja i zgodność modelu | Spełnione: addytywna migracja, stary dokument i RowVersion bez zmian, brak automatycznego seeda; EF bez zmian oczekujących |
| Autoryzowany odczyt i brak zdalnej publikacji | Spełnione: 1/1 API, 401/403/503 i brak write routes/DI publikatora; 11/11 klient React w pełnym zestawie |
| Kompatybilność dokumentów/kalkulatorów | Spełnione w powiązanej regresji; nie zmieniono algorytmów, skal, form-options ani formularza |
| Odtwarzalność/buildy/TypeScript/diff | Spełnione; szczegóły wyników przebiegów poniżej |
| Niezależny audyt i formalny odbiór | Niewykonane i niezlecone; pakiet nie jest formalnie zaakceptowany |

Bramka merytoryczna dotyczy ustalonego katalogu i reguł L1–L3. Nie jest pełną automatyczną kwalifikacją podatkową ani zgodą na obsługę wyłączonych procedur. Nie przeprowadzono konsultacji podatkowej ani wysyłki do KSeF; nie zadeklarowano ustalenia rzeczywistej walidacji serwera poza lokalnym XSD. Dalsza integracja reguł w 5B–5D wymaga odrębnego zlecenia po odbiorze 5A.

### Wyniki końcowych zestawów

- .NET: **3448 wszystkich / 3448 zaliczonych / 0 błędów / 0 pominiętych**, 41 s testów, 43,36 s według Times TRX. Powtórzono pełny poprzedni filtr Domain/Application/Infrastructure + ReferenceCatalog/Stage5A/Stage4C/SalesInvoice4BC/FourVatCalculation/FA(3)/migracje. W tym 32 testy katalogu, 91 macierzy prawnej, 14 SQL i 1 API; podzestawy są zawarte w sumie.
- React, pełny npm test: **795/795**, 26 plików, 0 błędów/pominięć, 2,20 s. Diagnostyczny skan sekretów frontendu: 3 pliki / 0 ustaleń. Klient referencji: 11/11.
- Playwright, cały sales-form.spec.ts: **105 wszystkich / 105 zaliczonych / 0 błędów / 0 pominiętych**, **4,2 min**, z --trace=off. Wyłączono wyłącznie zapis trace z powodu ENOSPC, bez zmiany testów, asercji, timeoutów i retry w repozytorium. Oba wcześniej wskazane przypadki przeszły.
- **Razem 4348/4348, 0 błędów, 0 pominiętych w końcowych zestawach.** Powtórzeń nie dolicza się do tej sumy.

91 nowych przypadków macierzy oraz 2 dodatkowe SQL i 4 React dają **97 nowych przypadków względem poprzedniego celowanego 4251**. Oddzielnych powtórzeń, 57 literalnych przypadków zawartych w 91, kontroli 14 kodów i podzestawów SQL/API nie dolicza się ponownie. Nie jest to pełna regresja ani zmiana formalnego baseline 5739/5745.

Dodatkowe kontrole: build rozwiązania poprawny (ostatni 6,95 s), TypeScript poprawny, build frontendu poprawny (Vite 484 ms), EF has-pending-model-changes: brak różnic. Generator offline odtworzył identyczne bajty: SHA-256 pliku 4D20A1828BA5696FC469A365EC9393CA81AE55596213A7399E6AEAF799E92ABA; to inny hash niż kanoniczne pełne wydanie. Verify z aktualnego DLL zwróciło 0 i LegalMatrixVerified=True. Kontrola filtrów Git przy core.autocrlf=true/false potwierdziła zachowanie bajtów 34 plików (33 źródła i pomocniczy wyciąg walut FA(3)); fixture ma wymuszone LF. git diff --check i kontrola nieśledzonych plików poprawne; oryginalny wyjątek whitespace tylko dla ISO List Three zachowany. Prosty skan 29 nowych plików tekstowych: 0 nagłówków kluczy prywatnych/wzorców AWS; nie jest to niezależny audyt bezpieczeństwa.

### Przebiegi pośrednie i ograniczenia

1. Domena katalogu/macierz: wcześniejsze 121/121, po dodaniu dwóch literalnych przypadków paliw **123/123**, 0 pominięć; 580 ms w ostatnim celowanym przebiegu. Nie zwiększają sumy końcowej.
2. Pierwsze szerokie .NET: **3447/3448**, 1 błąd, 0 pominięć, ok. 44 s. Rzeczywisty test publikacji wydania wykrył LegalVerificationStale. Hash przygotowano ze starszej kopii pakietu osadzonej w wcześniej zbudowanym narzędziu, sprzed dodania dwóch przypadków. Poprawiono polecenie przygotowania hashy: wymaga jawnego pliku. Ponownie przejrzano i utrwalono potwierdzenie zgodne z aktualnym pakietem; nie osłabiono bramki ani asercji. Verify przed poprawą zwróciło 2; po poprawie 0.
3. Następne .NET: **3417/3448**, 31 błędów, 0 pominięć, ok. 23 s; wszystkie błędy przy tworzeniu izolowanych baz: SQL operating system error 112, brak miejsca na dysku. Sprawdzono rzeczywiste pliki/systemowy model LocalDB i wolne miejsce (około 219 MiB). Nie usuwano istniejących baz/pliku użytkownika, nie zmieniano testów. Identyczny zestaw osobno zakończył się 3448/3448.
4. Playwright z domyślnym trace: dwa przebiegi **104/105**, po 1 błędzie, 0 pominięć (4,8 i 4,7 min). W obu browserContext.close zgłosiło ENOSPC przy zapisie artefaktu; były to różne przypadki (888: konwersja ceny, następnie 916: preview 503). Pierwszy wskazany przypadek przeszedł w następnym przebiegu. Samo rozdzielenie SQL/przeglądarki nie wystarczyło, dlatego końcowy cały zestaw uruchomiono bez zapisu trace. Nie sklasyfikowano tych niepowodzeń jako zaliczonych testów.

Znane ostrzeżenia: NU1510, CS8765/CS8602 w niezmienionych plikach przy przebudowie, xUnit2031 w manualnych GUS, duży chunk Vite, eksperymentalny strip-types Node i NO_COLOR/FORCE_COLOR. Nie wykonano pełnego .NET/WPF, odrębnego zestawu GUS offline ani pełnego Playwright projektu; zakres to zlecona regresja celowana. WPF zachowany, bez automatycznych skip i bez użycia zaakceptowanego wyjątku do zaliczania nowych błędów. Artefakty .NET poza repozytorium: %TEMP%/xksef-5a-l3-20261212. Historyczne 4251/4251 i problemy pierwszej realizacji pozostają poniżej.

### Stan końcowy i punkt wznowienia

**Zaimplementowany i zweryfikowany, gotowy do niezależnego audytu wyłącznie 5A w zakresie L1–L3.** Nie jest formalnie zaakceptowany. Nie przeprowadzono audytu w ramach tej realizacji. W obowiązkowym zakresie nie pozostał wskazany bloker prawny ani techniczny; 8 częściowych i 4 wyłączone zagadnienia mają jawne granice, nie zastępują niezweryfikowanej reguły wewnątrz zakresu.

LegalMatrixVerified=True dla konkretnego central-2026-12-12-l1-l3 z ważnymi dowodami. Mechanizmy LegalMatrixNotVerified i LegalVerificationStale zachowane i przetestowane. Nie opublikowano katalogu ani nie zastosowano migracji w roboczej bazie.

Repozytorium: master, HEAD/lokalny origin/master **4aebe6bbb22bbd5c87a006d7cabf9ccdeecbd71d**, **11 zmodyfikowanych / 59 nieśledzonych plików**, 0 staged, brak usunięć. Przyrost 35 nieśledzonych obejmuje 29 zamrożonych aktów, macierz domenową, jej testy i niezależny fixture, helper syntetycznych wydań testowych, metadane macierzy generatora i zamrożone potwierdzenie. Zachowano wszystkie 11 M/24 N z wejścia. Bez commita/push, reset/stash/checkout, roboczych migracji/publikacji i live KSeF/GUS.

Najważniejsze pliki: Domain/ReferenceData/ReferenceCatalog.cs i LegalReferenceMatrix.cs; Infrastructure/ReferenceData/SqlReferenceCatalog.cs oraz Data/2026-12-12.json; Contracts/ReferenceData i Application/ReferenceData; DevelopmentTools/ReferenceCatalogCommand.cs; tools/reference-data/build-bundle.mjs, legal-matrix.mjs i review-approval.json; Tests/Domain/ReferenceLegalMatrixTests.cs, Fixtures/reference-legal-2026.json, Integration/ReferenceCatalogSqlTests.cs i ReferenceCatalogApiTests.cs; Web/src/features/referenceData; .gitattributes. Zaktualizowano ReferenceData5A.md, specyfikację, plan, kontekst i AGENTS.md.

Dokładny następny punkt: **przegląd raportu przez właściciela i decyzja o zleceniu niezależnego audytu 5A**. 5B–5D oraz przyszłe etapy nierozpoczęte. Baseline formalny 5739/5745, WPF i odłożone ustalenia bez zmian.

## Historia pierwszej realizacji — przed akceptacją L1–L3

Poniższy zapis zachowuje ówczesne wyniki i niespełnioną bramkę; nie opisuje aktualnego wydania. Wzmianka o kodzie 3 wyłącznie jako taksówkowym została skorygowana w bieżącym raporcie i danych.

Stan na 2026-12-12. Plan 5A–5D oraz decyzje A1–B4 zaakceptowane przez właściciela; zlecono wyłącznie 5A. Implementacja mechanizmu katalogu i publikacji przygotowana, **pakiet 5A nie jest ukończony ani formalnie odebrany**: obowiązkowa pełna macierz prawna nie została zweryfikowana w całości. Nie rekomendujemy odbioru ani audytu końcowego całego 5A jako kompletnego pakietu. Część techniczna może być przedmiotem przeglądu, ale nie zastępuje bramki danych.

## Stan repozytorium i granice

Wejście: master, HEAD/lokalny origin/master `4aebe6bbb22bbd5c87a006d7cabf9ccdeecbd71d`, cztery zmodyfikowane dokumenty planistyczne (AGENTS, specyfikacja, plan, kontekst), bez zmian kodu/testów, pusty staging. Zmiany te zachowano i uaktualniono o zaakceptowanie planu oraz rzeczywisty wynik 5A. Baseline formalny **5739/5745**, z sześcioma określonymi błędami schowka WPF, 0 pominiętych, bez nowego baseline. Nie porównujemy podzbioru testów z pełnym baseline jako nowego przyrostu.

Bez 5B/5C/5D: brak snapshotów nowych danych na fakturach, zmian algorytmów, skal, możliwości sales-v4, hashy/replay, formularza, konfiguracji firm/użytkowników, produktów, generatora XML i wyjątków OutsideKsef. WPF bez zmian. 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 bez zmian. Migracje wyłącznie na izolowanych bazach testowych, bez roboczej bazy, live KSeF/GUS, commita/push i niezależnego audytu.

## Mechanizm techniczny

- Domain: typowany pakiet z manifestem, źródłami, VAT, podstawami, walutami i regułami dat. Walidacja schematu, limitów, kodów, wartości/kwalifikacji, źródeł, duplikatów, kluczy i konfliktów okresów. Kanoniczny JSON i SHA-256, niezależne od kolejności list. Nie jest kwalifikatorem podatkowym.
- Globalne tabele SQL `ReferencePublications`, `ReferenceCatalogHead`, `ReferenceVatRates`, `ReferenceExemptionBases`, `ReferenceCurrencies`, bez TenantId i relacji do faktur. Definicje w wersjonowanym, typowanym JSON poszczególnych wpisów; unikalne klucze w obrębie wydania. Brak podwójnego modelu kwot faktur i brak zmiany istniejących tabel finansowych.
- Publikacja całego wydania pod wyłącznym transakcyjnym applock, odczyt pod współdzielonym. Jeden porządek globalnych operacji; w 5A kontekst musi być niezależny i czysty, bez przyjmowania transakcji tenantowych. Integracja tej ochrony z zapisem/approve faktur należy dopiero do 5B–5D.
- Manifest i wszystkie wpisy oraz zmiana wskaźnika commitują razem. Błąd/anulowanie wycofuje całość. Identyczny pakiet jest no-op, inna treść/tożsamość tej samej wersji jest konfliktem; starsza sekwencja nie cofa aktywnego wydania. Retry historycznego wydania nie przesuwa wskaźnika. Nowe wydanie nie usuwa starych.
- Triggery zabraniają UPDATE/DELETE opublikowanych definicji i manifestów. Migracja Down odmawia usunięcia opublikowanej historii. Czytelnik składa i sprawdza hash jednego wydania; nie miesza danych z różnych publikacji. Odczyt ma stałą liczbę zapytań niezależną od liczby pozycji faktury; bez cache wymagającego synchronizacji instancji i bez HTTP/SQL per pozycja.
- `GET /api/reference-data`: zalogowany użytkownik, członkostwo firmy, SalesInvoices.Read przed i po odczycie. Brak katalogu: 503. Brak praw: 403. Nie ma endpointu publikacji/edycji, a publikator nie jest rejestrowany w DI. Dostęp systemowy do publikowania nie daje praw do dokumentów tenantów.
- React otrzymał wyłącznie typy/klienta odczytu z istniejącą ochroną kontekstu sesji/tenanta. Nie podłączono go do zaakceptowanego formularza. Flagi `Fa3Allowed`, `IsActive` i `SalesV4Supported` są odrębne; ostatnia jest wyliczana przez niezmienioną listę możliwości kalkulatora, nie pole pakietu.

## Dane i pochodzenie

Pakiet roboczy: `xKsef.Infrastructure/ReferenceData/Data/2026-12-12.json`, wersja `central-2026-12-12`, schema 1, sekwencja 1. Generator offline: `node tools/reference-data/build-bundle.mjs`. Źródła ISO i ustawy pobrano z oficjalnych adresów 2026-12-12; lokalne FA(3) jest wcześniejszym zweryfikowanym materiałem projektu. Każde źródło ma URL, identyfikator wydania, datę kontroli i SHA-256 bajtów w manifeście. Test porównuje hashe z utrwalonymi plikami.

Wąskie wpisy `.gitattributes` wyłączają normalizację końców linii dla zamrożonych źródeł i lokalnego XSD. Zachowano oryginalne końcowe tabulatory w ISO List Three (wiersz 283); tylko ten plik ma wyłączoną kontrolę whitespace, bez zmieniania jego bajtów. Dzięki temu checkout z innym `core.autocrlf` nie unieważni hashy źródeł. Pozostałe nowe pliki podlegają kontroli whitespace.

| Zbiór | Liczba / zakres | Ograniczenia |
|---|---|---|
| VAT | 23 wpisy okresowe, 14 odrębnych kodów P_12 FA(3) | Kody nie dowodzą prawidłowej kwalifikacji; okresy warunkowe nie są automatycznym dopuszczeniem |
| Podstawy zwolnienia | 7 propozycji rodzaju A: art. 113 ust. 1/9, art. 43 ust. 1 pkt 18/19/26/37/38 | Kuratorowany zbiór, nie pełen wykaz zwolnień; bez domyślnych fikcyjnych wpisów B/C i bez kwalifikacji wyjątków |
| Waluty | 307 kodów ISO, w tym 178 aktywnych i 129 wyłącznie historycznych | Historia wg List Three; nie jest to pełny rejestr każdej zmiany waluty o ponownie użytym kodzie |
| Minor units | Wszystkie bieżące według List One | List Three nie podaje historycznych minor units: null, bez kopiowania dzisiejszej precyzji |
| Symbole | null | SIX ISO nie dostarcza symboli; nie przypisano arbitralnych znaków |
| Daty walut | nieznane granice null; zachowany tekst okresu wycofania | Nie zamieniano miesiąca wycofania na domniemany dzień |
| Reguły dat | 9 opisanych przypadków | Dane referencyjne i wymagane fakty; brak automatycznego silnika kwalifikacji |

Oficjalne źródła:

- [FA(3) XSD](https://crd.gov.pl/wzor/2025/06/25/13775/schemat.xsd), [lokalne pochodzenie i hashe](analysis/fa3-sources/README.md).
- [ISO SIX List One](https://www.six-group.com/dam/download/financial-information/data-center/iso-currrency/lists/list-one.xml), publikacja 2026-09-17, oraz [List Three](https://www.six-group.com/dam/download/financial-information/data-center/iso-currrency/lists/list-three.xml), publikacja 2026-01-01. Kopie w `analysis/reference-data-sources/`.
- [Ustawa o VAT, tekst jednolity 2026/1263](https://dziennikustaw.gov.pl/D2026000126301.pdf), stan tekstu 2026-08-26. Kopia `analysis/reference-data-sources/VAT-2026-1263.pdf`.
- [MF — stawki i limity](https://podatki.gov.pl/podatki-firmowe/vat/stawki-i-limity): potwierdzenie rozdziału stawek podstawowej/obniżonych i ryczałtu taksówek; nie zastępuje historycznych aktów.
- [Rozporządzenie 2023/2670](https://eli.gov.pl/eli/DU/2023/2670/ogl) i jego nowelizacje, m.in. [2026/417](https://dziennikustaw.gov.pl/D2026000041701.pdf): materiał wykazujący konieczność dalszej weryfikacji szczególnych okresów, nie dowód ukończenia ich całej macierzy.

## Macierz VAT — potwierdzone reguły i jawne luki

Weryfikacja 2026-12-12, źródło podstawowe: ustawa 2026/1263, wskazane artykuły. Granice techniczne od włącznie/do wyłącznie. Poniższe jest pełnym wykazem kodów ujętych w roboczym katalogu, **nie pełną zweryfikowaną macierzą wszystkich przypadków wymaganych do odbioru 5A**.

| Kody / wpisy | Potwierdzony zakres | Podstawa i warunki | Stan |
|---|---|---|---|
| 23, 8, 4: 2011-01-01–2019-01-01 | Podwyższone stawki podstawowa/obniżona/ryczałt taksówek | art. 146a, zastrzeżenia art. 146f; rodzaj czynności według art. 41/114 | Ramy potwierdzone; nie jest to przegląd każdej preferencji produktowej |
| 23, 8, 4: 2019-01-01–2023-01-01 | Reżim art. 146aa przed rokiem 2023 | Warunki art. 146aa, przepisy szczególne | Ramy potwierdzone; szczególne obniżenia wymagają uzupełnienia |
| 23, 8, 4: 2023-01-01–2024-01-01 | Rok 2023 | art. 146ea | Ramy potwierdzone |
| 23, 8, 4: od 2024-01-01 | Koniec zależny od warunku ustawowego, nie fikcyjna data | art. 146ef i obwieszczenie MF | Nie potwierdzono kompletnego przeglądu warunku/obwieszczeń dla przyszłych dat |
| 22, 7, 3 historyczne | Koniec zwykłego poprzedniego reżimu 2011-01-01 | art. 41/114 i 146a; 3 dotyczy tu ryczałtu taksówek, 7 nie jest VAT RR | Pełne początki i wszystkie historyczne zastosowania nieustalone; From=null |
| 5 | Od 2011-01-01, zakres zależny od daty i klasyfikacji | art. 41 ust. 2a, załącznik 10, czasowe obniżenia | Nieukończona pełna macierz preferencji i zmian klasyfikacji |
| 0 KR | Wiele różnych preferencji, brak jednego okresu kodu | art. 83, przepisy wykonawcze, warunki transakcji | Nieukończony przegląd wszystkich właściwych rozporządzeń i okresów |
| 0 WDT | Kwalifikacja WDT i warunki dokumentacyjne | art. 42, data/obowiązek art. 20 | Wymaga faktów; sama obecność kodu nie wystarcza |
| 0 EX | Eksport i wymagane dowody | art. 41 ust. 4–11 | Wymaga faktów i oceny warunków |
| zw | Brak jednej daty/kategorii dla wszystkich zwolnień | art. 43, 113, 113a, 82 ust. 3 | Historia poszczególnych podstaw nie została w pełni ustalona |
| np I / np II | Miejsce świadczenia, szczególne usługi art. 100 ust. 1 pkt 4 | Dział V ustawy i słownictwo FA(3) | Nie jest 0% ani zwolnieniem; wymaga kwalifikacji |
| oo | Historyczne i szczególne transakcje, nie jednolita data końca | m.in. art. 145e–145j: 2023-04-01–2026-12-31 w odczytanym tekście | Nie potwierdzono kompletnej historii ani wszystkich późniejszych zmian/przepisów przejściowych |

Oddzielne osie: (1) kod dopuszczony XSD, (2) prawo do użycia w danej czynności/dacie, (3) kwalifikacja, (4) konfiguracja firmy dopiero w 5C, (5) możliwość arytmetyczna sales-v4 bez zmian. Wartość 0 w strukturze obliczeniowej zw/np/oo nie oznacza prawnej stawki 0%.

| Przypadek daty | Potwierdzona reguła ogólna | Dane konieczne / ograniczenie |
|---|---|---|
| Zwykła dostawa/usługa | art. 19a ust. 1, art. 41 ust. 14a: wykonanie istotne przy zmianie stawki | Nie zastępować automatycznie datą faktury |
| Część usługi | art. 19a ust. 2 | Ustalenie części i należnej zapłaty |
| Okres przecina zmianę | art. 19a ust. 3–4, art. 41 ust. 14c–14d | Części przed/po; ustawowa proporcja, jeśli nie można ich ustalić; brak automatycznej zmiany pozycji |
| Zaliczka przed zmianą | art. 19a ust. 8, art. 41 ust. 14f | Data i część otrzymanej zapłaty; faktura nie zastępuje dowodu otrzymania |
| Szczególne świadczenia/faktura | art. 19a ust. 5 pkt 3–4 i ust. 7, art. 41 ust. 14e | Rodzaj czynności, terminy i warunkowa późniejsza korekta |
| WDT | art. 20 ust. 1, art. 42 | Wykonanie, faktura/termin, dowody |
| Import/WNT | art. 41 ust. 14g | Odrębna data obowiązku; poza wystawianiem standardowej sprzedaży |
| Zmiana opodatkowanie/zwolnienie | art. 41 ust. 14h | Odpowiednie zastosowanie przejścia, nie bieżący kod |
| Brak daty, daty pozycji, przyszła data | Ocena dla każdej czynności i pełnych faktów | Nie wyprowadzać jednej daty z nagłówka; po VerifiedThrough nie potwierdzać automatycznie prawa |

Nie rozstrzygamy automatycznie przypadków bez danych. Null w okresie nie jest potwierdzeniem ważności w każdej dacie; opis warunków i stan bramki pozostają obowiązujące. Nie nadano nowych, domniemanych dat dla zapewnienia zielonej kontroli.

## Blokada publikacji roboczego pakietu

Manifest ma **LegalMatrixVerified=false**. Publikator odmawia przed otwarciem połączenia (`LegalMatrixNotVerified`). To techniczna realizacja wymaganej bramki, nie nowa decyzja biznesowa ani zgoda na publikację niezweryfikowanych danych. Walidacja strukturalna i kontrola hasha nie certyfikują prawa. Flagi nie wolno zmieniać tylko w celu odblokowania wydania — wymagane uzupełnienie brakujących źródeł/macierz oraz dowody przeglądu.

Testy SQL/API używają wyraźnie oznaczonego syntetycznego wydania testowego z dopuszczeniem publikacji. Nie jest to dowód prawnej poprawności pakietu produkcyjnego. Osobny test wykazuje blokadę niezweryfikowanego pakietu bez połączenia SQL.

Narzędzie DevelopmentTools:

```powershell
dotnet xKsef.DevelopmentTools/bin/Debug/net10.0/xKsef.DevelopmentTools.dll --verify-reference-data
# kod 2 oznacza nieukończoną bramkę prawną, nie awarię parsera
# Dopiero po zamknięciu bramki i osobnej zgodzie na docelową bazę:
dotnet run --project xKsef.DevelopmentTools -- --publish-reference-data --connection-file <plik> --expected-database <nazwa>
```

Polecenie nie uruchamia API, warmup KSeF ani migracji; nie wypisuje połączenia. Nie wykonano publikacji ani migracji roboczej bazy. Sekret połączenia jest dostarczany lokalnie przez operatora, poza repozytorium.

Weryfikacja bezpośrednio z uprzednio zbudowanego DLL zwróciła kod 2 oraz `LegalMatrixVerified=False`. Ponowne uruchomienie generatora offline dało identyczne bajty pakietu; kanoniczny SHA-256: `4059B1A90EFCEDC06F0787A63B3EB61B890DDE29AF78FFA8CB1754081762B34C`. Kod 2 jest zamierzonym sygnałem niespełnionej bramki, a nie zaliczeniem weryfikacji prawnej.

## Migracja, testy i kryteria odbioru

Migracja `20261212100132_AddCentralReferenceCatalog`: pięć nowych tabel, klucze/indeksy, jeden pusty wskaźnik publikacji, triggery niezmienności i odmowa Down dla opublikowanej historii. Bez seeda wydania i bez zmian tabel faktur. Test izolowanej bazy sprawdza przejście poprzednia migracja→bieżąca, zachowanie RowVersion/waluty starej faktury, brak automatycznej publikacji i zgodność modelu EF.

Testy obejmują hashe oficjalnych plików, wszystkie bieżące minor units i sumę kodów historycznych, słownictwo walut FA(3), 135 niezmienionych możliwości sales-v4, granice okresów, odrzucanie pakietów, identity/sequence conflict, retry bez cofania head, niezmienność, rollback po częściowym SQL i anulowaniu, dwa publikatory, rzeczywiste oczekiwanie czytelnika w DMV na blokadę, przyszły okres, zachowanie poprzedniego wydania, API/uprawnienia/tenant/odmowę modyfikacji i generacje kontekstu React.

| Kryterium 5A | Wynik |
|---|---|
| Globalne struktury, rozdział dostępności/FA(3)/kalkulatora | Zaimplementowane; potwierdzone testami |
| Atomowość, idempotencja, rollback, historia i spójny odczyt | Zaimplementowane; potwierdzone izolowanymi testami SQL |
| Kontrolowana publikacja bez API administratora/automatycznej sieci | Zaimplementowana; publikacja roboczego pakietu blokowana |
| ISO i zgodność słownictwa FA(3) | Zweryfikowane dla utrwalonych źródeł; nieznane dane zachowane jako null |
| Pełna zweryfikowana macierz prawa/okresów | **Niespełnione** — wskazane wyżej luki; ogólne reguły i kodowa kompletność nie zastępują tej bramki |
| Audyt/odbiór 5A | Nie wykonano; brak gotowości do końcowego odbioru kompletnego pakietu |

Dokładne wyniki przebiegów, ograniczenia środowiskowe i końcowy stan zapisano w rozdziale realizacji 5A planu. Następny krok: uzupełnienie obowiązkowej macierzy i źródeł w 5A, przegląd danych oraz celowana weryfikacja zmienionych przypadków. Nie rozpoczynać 5B–5D. Właściciel nie odbierał 5A.

## Formalny odbiór etapu 5 — decyzja właściciela 2026-12-13

Właściciel formalnie zaakceptował i zamknął cały etap 5 (5A–5D), wszystkie poprawki audytowe i poprawki reaudytów, na podstawie pozytywnego Stage5FinalReaudit20261213.md oraz regresji 5760/5760. R01/R02/R06/R07/R08 zamknięte przez wycofanie zakresu interpretacyjnego; R03/R04/R05, S5-AUD-01–04 oraz S5-REAUD-01/02 zamknięte po potwierdzonych poprawkach. Końcowy reaudyt przyjęty. Wcześniejsze rekomendacje „do poprawek” i „nieodebrany” pozostają historią, zastąpioną tą decyzją; ich dowody i ograniczenia nie są usuwane.

Nowy formalny baseline: **5760/5760**, .NET bez WPF 4539/4539, GUS offline 13/13, React 908/908, Playwright 296/296 oraz 4/4 rzeczywiste API/SQL. 0 błędów/pominięć. Poprzedni formalny 5739/5745 zawierał 249 WPF (243 zaliczone, 6 niezaliczonych); jego porównywalny zakres bez WPF to 5496/5496. Przyrost **+264**: .NET +109, React +124, Playwright +31, GUS 0. Wyłączenie WPF nie jest naprawą ani dodatkowym zaliczeniem; zachowano jego kod/testy i nierozwiązane problemy.

Stan wdrożony lokalnie: **23 zgodne zastosowane migracje**, opublikowany **central-technical-2026-12-13**, sequence 2, **14 kodów VAT, 7 podstaw zwolnienia, 307 walut**. Odbiór nie wykonuje nowych operacji bazy ani migracji. Użytkownik odpowiada za wybór VAT; brak interpretera prawa pozostaje ostateczną zasadą projektu. Zabezpieczenia techniczne FA(3), autoryzacja i algorytmy finansowe bez zmian.

4B-B pozostaje Deferred; OPT1-AUD-R01 oraz 4C-REAUD-R01 pozostają otwarte, nieblokujące, w dotychczasowych warunkach wznowienia. Zachowano późniejsze przypisanie kursów, rat, autosave/lease, rozbudowy formularza i wystawiania; bez rozszerzenia odbioru. Ograniczenia reaudytu (w tym brak trace/screenshot pierwszego timeoutu, celowany zakres i współdzielony fixture) pozostają opisane w Stage5FinalReaudit20261213.md.

**Dokładny punkt wznowienia:** etap 6 „Kartoteka produktów i usług” — oczekiwanie na osobne zlecenie analizy zgodnie z istniejącym planem; potem plan i wymagane decyzje przed implementacją. Etap 6 pozostaje nierozpoczęty. W tej sesji odbioru nie powtarza się regresji/audytu i nie wykonuje jego analizy. Szczegółowy rejestr odbioru: Stage5Acceptance20261213.md.