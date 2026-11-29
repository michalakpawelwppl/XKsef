# xKsef — plan implementacji faktur sprzedaży

Aktualizacja po etapie 2: 29.11.2026. Punkt odniesienia: master, HEAD ac445325ee709f4647ae15d35c927c450622b4e0 (dokumentacja etapu 1; kod bez zmian względem 760aa4a5f099c9e1290b1e819532c1aca9594e3a).

## 1. Obowiązywanie planu

Źródłem wymagań jest [specyfikacja funkcjonalna wersja 2.1](SalesInvoiceFunctionalSpecification.md), rozszerzająca v2.0 o 24 decyzje etapu 2. Decyzje 2.1–2.24 (§26) mają pierwszeństwo w rozstrzygniętych kwestiach; w pozostałym zakresie sekcje 20–24 mają pierwszeństwo nad starszymi zapisami. Plan utrwala zaakceptowaną kolejność realizacji; nie zmienia wymagań, nie jest zgodą na zmianę architektury ani potwierdzeniem zgodności prawnej/FA(3).

Stan istniejącej implementacji opisuje [XKSEF_CONTEXT.md](XKSEF_CONTEXT.md). Zakończenie wcześniejszego backendowego etapu nie oznacza ukończenia odpowiedniego etapu v2.1. Standardowe faktury mają pierwszeństwo przed marżą, korektami, zaliczkami i rozliczeniowymi.

Statusy: **zakończony** — zakres odebrany; **następny** — do rozpoczęcia po zleceniu użytkownika; **w toku** — rozpoczęto prace w podanym zakresie; **planowany** — zakres v2.1 nieukończony, nawet jeśli istnieją fundamenty; **odroczony** — przewidziany po standardowych fakturach. Zakończenie wymaga kryteriów i wyników weryfikacji, nie samej obecności kodu.

Każdy etap dostarcza osobno weryfikowalny rezultat i testy odpowiednie do zmiany. Szczegółowe decyzje techniczne i prawne rozstrzyga się przed rozpoczęciem właściwego etapu. Otwarte kwestie blokują zależną część, nie upoważniają do zgadywania. Etap 2 zakończył zapis 24 zaakceptowanych decyzji. Nie uzgadniać ponownie wybranych wariantów; otwarte pozostają szczegóły techniczne i bramki prawne wskazane w specyfikacji.

## 2. Zaakceptowane etapy

### 1. Uporządkowanie repozytorium i dokumentacji

- **Zakres:** aktualizacja kontekstu, ten plan, przegląd specyfikacji i audytu transportu, kontrola aktualności i danych poufnych. Zachowanie istniejących plików i historii Git.
- **Zależności:** potwierdzenie gałęzi, HEAD i początkowego statusu.
- **Kryteria zakończenia / weryfikacja:** dokumentacja zgodna z kodem i aktualną specyfikacją, wszystkie 17 etapów, poprawne odsyłacze, przegląd sekretów i `git diff --check`; lista plików rekomendowanych do commita. Audyt zachowany jako materiał historyczny z pierwszeństwem specyfikacji. Dokumentacja etapu 1 zakomitowana; przesłanie do GitHub potwierdził użytkownik. W tym zadaniu brak commit/push.
- **Status:** zakończony — dokumentacja etapu 1 w commicie ac44532, bazowy przebieg 2502 testów zaliczony wcześniej.

### 2. Rozstrzygnięcie pozostałych decyzji technicznych

- **Zakres:** zapis zaakceptowanych decyzji o kalkulatorze/walidacji, modelu, identyfikatorach, snapshotach, uprawnieniach, ostrzeżeniach, poświadczeniach i procesach; przypisanie otwartych bramek do etapów. Wyjaśnienie pierwszeństwa specyfikacji 2.1 wobec starszych audytów.
- **Zależności:** etap 1, analiza kodu i lokalne materiały FA(3).
- **Kryteria zakończenia / weryfikacja:** wszystkie decyzje 2.1–2.24 zapisane w specyfikacji i przypisane etapom; 2.18 jednoznacznie wariant B. Otwarte kwestie przypisane etapom, bez udawania ich rozwiązania. Kontrola numeracji, odsyłaczy i diffu; aktualizacja wymagań wyłącznie według zaakceptowanych decyzji.
- **Status:** zakończony — po aktualizacji dokumentacji wszystkie 24 decyzje utrwalone w specyfikacji 2.1 i przypisane etapom.
- **Decyzje etapu 2:** [2.1](SalesInvoiceFunctionalSpecification.md#decyzja-2-1), [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2), [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3), [2.4](SalesInvoiceFunctionalSpecification.md#decyzja-2-4), [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.6](SalesInvoiceFunctionalSpecification.md#decyzja-2-6), [2.7](SalesInvoiceFunctionalSpecification.md#decyzja-2-7), [2.8](SalesInvoiceFunctionalSpecification.md#decyzja-2-8), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.13](SalesInvoiceFunctionalSpecification.md#decyzja-2-13), [2.14](SalesInvoiceFunctionalSpecification.md#decyzja-2-14), [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.20](SalesInvoiceFunctionalSpecification.md#decyzja-2-20), [2.21](SalesInvoiceFunctionalSpecification.md#decyzja-2-21), [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).

### 3. Dostosowanie modelu domenowego, statusów i kontraktów

- **Zakres:** niezależne DocumentStatus, nullable KsefStatus/InvoiceIssueMode i IsKsefRequired; wejścia pozycji dla metody VAT/rabatu jednostkowego, kontekst zatwierdzającego, snapshoty i rozdział danych publicznych/wewnętrznych. Przygotowanie numeracji dla numeru bez KSeF i przejść po odrzuceniu. Migracje według wariantu B (2.1), selektywna kompatybilność zachowywanych danych i snapshotów bez niejawnego przeliczania historii. Wykonanie procesów trybów w etapach 12–15.
- **Zależności:** etapy 1–2; analiza użyć enumów, DTO i zatwierdzeń.
- **Kryteria zakończenia / testy:** dozwolone/zabronione przejścia, round-trip API/SQL/snapshotów, zachowywane stare payloady według 2.1/2.11, tenanty i wersje. Brak obowiązku obsługi usuniętych danych testowych i uniwersalnego silnika wersji JSON. Nieczynne procesy nie są prezentowane jako dostępne; zachowana zgodność importu i odczytu.
- **Status:** następny do realizacji — implementacja nie rozpoczęta, istniejący model wymaga dostosowania.
- **Decyzje etapu 2:** [2.1](SalesInvoiceFunctionalSpecification.md#decyzja-2-1), [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2), [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3), [2.4](SalesInvoiceFunctionalSpecification.md#decyzja-2-4), [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.13](SalesInvoiceFunctionalSpecification.md#decyzja-2-13), [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.20](SalesInvoiceFunctionalSpecification.md#decyzja-2-20), [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).
- **Uzupełnienie odbioru i testów:** Ustalić kombinacje/przejścia nullable KsefStatus i InvoiceIssueMode oraz IsKsefRequired; nowy Draft ma oba nullable pola null. Fundamenty OperationId, pełnego GET/PUT i prostych DTO list. Walidacja GUID z React, własności i unikalności, bez zmiany ID w autosave. Niezależne uprawnienia z oceną TenantPermissionService, bez grup i pełnego UI administracji. Wariant migracji B: nowe migracje i zachowanie historii; analiza zależności/kopia/potwierdzenie zakresu przed usunięciem wyłącznie testowych własnych faktur i dzieci. Zachować pozostałe dane/realne numery, analizować liczniki. Testować integralność, tenanty, retry/restart OperationId, inny payload i zakazane przejścia; procesy wysyłki nadal później.

### 4. Kalkulator faktur v2.0 i walidacja

- **Zakres:** metoda VAT per pozycja niezależna od typu ceny, trzy typy rabatu pozycji, rabat globalny z remisem według kolejności, dokładna arytmetyka i zmiany typu ceny. Osobny VAT PLN od podstaw grup według §21, skale i reguły walut po weryfikacji ograniczeń. Rozdział integralności Draft i walidacji zatwierdzania/wystawiania; błędny rabat pozostaje w projekcie. Wersjonowanie algorytmu i wyników.
- **Zależności:** etap 3, wcześniejsze rozstrzygnięcia obliczeniowe. Czysty kalkulator testować na jawnych danych referencyjnych i kursach wejściowych; dostawcy słowników/kursów z etapów 5/8 nie blokują jego testów.
- **Kryteria zakończenia / testy:** przykłady referencyjne, mieszane metody, remisy i przestawianie pozycji, 100%/nadmierny rabat, granice decimal, waluty i VAT PLN, zero/null i Draft. Backend autorytatywny, bez ukrytych korekt; odczyt historii nie przelicza zatwierdzeń.
- **Status:** planowany — istniejący kalkulator ma znane rozbieżności.
- **Decyzje etapu 2:** [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2), [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.6](SalesInvoiceFunctionalSpecification.md#decyzja-2-6), [2.7](SalesInvoiceFunctionalSpecification.md#decyzja-2-7), [2.8](SalesInvoiceFunctionalSpecification.md#decyzja-2-8), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.14](SalesInvoiceFunctionalSpecification.md#decyzja-2-14), [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15).
- **Uzupełnienie odbioru i testów:** Zachować wersję algorytmu i FinancialMath; bez zgodności starego kalkulatora dla usuwanych testowych danych i bez przeliczania historii wystawionych. Testy: poprawne pozycje zachowują wyniki, nieobliczalne null i CalculationComplete=false, bez końcowej sumy. Błędny/nierozdzielalny rabat globalny zachować, pozycje oznaczyć jako przed nim; blokada zatwierdzania. Przy rzeczywistej niewykonalności dokładnej alokacji najbliższa kwota wymaga akceptacji. Wspólne JSON .NET/React, klasyfikacja ostrzeżeń, atomowy zapis wejścia/wyników; bez zaufania do wyników klienta.

### 5. Centralne słowniki VAT i walut

- **Zakres:** VAT z kodami FA(3), okresami i snapshotami; podstawy zwolnień, tekst własny i wiele podstaw; centralne Currencies z ISO 4217 i minor units. Dostępność/kolejność VAT i domyślność według specyfikacji, bez własnych stawek i tenantowej dostępności/kolejności walut.
- **Zależności:** etapy 3–4; weryfikacja kodów, okresów i limitów eksportu.
- **Kryteria zakończenia / testy:** kompletność danych, okresy, reset i dozwolone nadpisania, niezmienność snapshotów, integracja kalkulatora z metadanymi waluty. Testy DB/API bez zapytań zewnętrznych przy każdej operacji.
- **Status:** planowany — listy zaszyte w kodzie nie są docelowymi słownikami.
- **Decyzje etapu 2:** [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11).

### 6. Kartoteka produktów i usług

- **Zakres:** produkty/usługi per tenant, dezaktywacja bez fizycznego usuwania, klasyfikacje i Annex15, cena netto/brutto per waluta, domyślne parametry, ProductId i snapshot. Wyszukiwanie i selektor wielokrotny, porównanie zmian i ręczne odświeżanie wybranych pól. Bez magazynu i konwersji cen.
- **Zależności:** etapy 3–5.
- **Kryteria zakończenia / testy:** tenanty, jedna cena na walutę, dezaktywacja, dokładność, API/SQL/snapshoty i niezależność historii od kartoteki. Selektory gotowe do formularza; ponowny ProductId umożliwia wymagany wybór bez zmiany parametrów istniejącej pozycji.
- **Status:** planowany — brak kartoteki i ProductId.
- **Decyzje etapu 2:** [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18).

### 7. Podstawowy formularz faktury w React

- **Zakres:** osobna trasa, układ i paski operacji, daty/seria/waluta, sprzedawca, nabywca z kartoteki/GUS lub jednorazowy, snapshoty i różnice. Edytowalny AG Grid Community bez sortowania/filtrowania pozycji, szczegóły, Tab/dodawanie/duplikowanie, walidacja i podsumowania. Dokładna arytmetyka, ręczny zapis/odczyt Draft. Rozbudowane sekcje i wystawianie dochodzą później.
- **Zależności:** etapy 3–6 i istniejące sesje/API. Obecny DataTable list nie jest gotowym edytorem.
- **Kryteria zakończenia / testy:** komponenty i E2E podstawowej faktury PLN, niekompletny projekt, zachowanie danych przy błędzie, identyfikatory/aktywność, sumy zgodne z backendem, odrzucanie starych odpowiedzi tenanta. Minimalna ochrona niezapisanych zmian; pełny obieg z autosave/lease w etapie 9.
- **Status:** planowany — istnieją listy i komponenty, brak formularza.
- **Decyzje etapu 2:** [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.6](SalesInvoiceFunctionalSpecification.md#decyzja-2-6), [2.7](SalesInvoiceFunctionalSpecification.md#decyzja-2-7), [2.8](SalesInvoiceFunctionalSpecification.md#decyzja-2-8), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).
- **Uzupełnienie odbioru i testów:** React generuje GUID faktury przy otwarciu i pozycji przy dodaniu bez rekordu DB; kopie mają nowe ID. Kalkulator frontendowy z kontrolowaną arytmetyką dziesiętną, preferowane decimal.js po weryfikacji, bez number w finansach, z ExactDecimal. Testy wspólnych JSON i nadrzędności backendu, sygnalizacji rozbieżności, częściowych wyników, rabatu przed akceptacją, OperationId tworzenia i UI niezależnych uprawnień.

### 8. Kursy walutowe, rachunki i płatności

- **Zakres:** wspólny cache pełnych zestawów NBP/ECB, historia/deduplikacja, kurs dokumentu/pozycji, pochodzenie i zatwierdzanie dat tabel, precyzja ECB, ręczne odstępstwa i atomowa zmiana waluty. Kartoteka rachunków z IBAN, domyślnością per waluta i snapshotami; raty oddzielone od wpłat, saldo, warunki kontrahenta i hierarchie domyślności. Druga waluta/kurs umowny niezależne od podatkowego, także dla rat i prezentacji według §21.
- **Zależności:** etapy 4–7; przed implementacją weryfikacja art. 31a, źródeł, dat i terminów. Oczekiwanie automatycznego wystawienia na przyszły kurs podłączane w etapie 14.
- **Kryteria zakończenia / testy:** kontrolowani dostawcy NBP/ECB, brak publikacji odróżniony od awarii, kurs krzyżowy i snapshoty, anulowanie zmiany waluty bez mutacji, sumy rat i rewalidacja bez zmiany wpłat. API/DB i E2E; PDF obu walut w etapie 11.
- **Status:** planowany — istnieją pojedyncze snapshoty kursów i podstawowe dane płatności.
- **Decyzje etapu 2:** [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.14](SalesInvoiceFunctionalSpecification.md#decyzja-2-14), [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19).
- **Uzupełnienie odbioru i testów:** Testy częściowych wyników przy braku kursu i wyjątku przyszłego kursu; ostrzeżenia według kodów/parametrów. Kurs umowny niezależny od podatkowego, bez przejmowania zakazu obsługi rat z historycznego audytu.

### 9. Autosave, współbieżność, preferencje i kopiowanie

- **Zakres:** autosave Draft po pierwszym ręcznym zapisie i debounce; lease między kartami/użytkownikami plus niezależna kontrola wersji. Usuwanie wyłącznie dozwolonego Draft i dzieci; preferencje DB użytkownik–tenant wspólne dla modułów, kopiowanie standardowe/zaawansowane i ochrona nawigacji/zmiany tenanta. Rozszerzanie kopiowania przy kolejnych sekcjach.
- **Zależności:** etapy 3, 7–8; decyzje o czasach lease i domyślnych sekcjach kopii.
- **Kryteria zakończenia / testy:** utrata/wygaśnięcie lease, dwie karty, konflikt wersji, błąd zapisu, uprawnienia usunięcia, odtworzenie preferencji i reset. Kopia bez numerów/statusów/wpłat/historii, ponowne ustalenie wymaganych danych, źródło niezmienne.
- **Status:** planowany — istnieje optimistic concurrency, brak pozostałego obiegu.
- **Decyzje etapu 2:** [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).
- **Uzupełnienie odbioru i testów:** Autosave całego dokumentu z kontrolą wersji bez historii każdego zapisu. Kopia z nowymi GUID faktury/pozycji i trwałym OperationId; następne zapisy zachowują ID. Testy lease, powtórzenia kopii po restarcie, konfliktu payloadu OperationId i uprawnień.

### 10. Sekcje dodatkowe formularza

- **Zakres:** adnotacje i sugestie, wielorole podmiotów z pochodzeniem, przedstawiciel podatkowy, powiązane dokumenty, transakcja/transport, opisy/notatki wewnętrzne, dodatnie obciążenia/odliczenia. Pliki wewnętrzne/dla nabywcy i model/import załącznika strukturalnego z uprawnieniami. Rozszerzenie snapshotów, kopiowania i płatności. Samofakturowanie: przygotowanie modelu bez procesu.
- **Zależności:** etapy 3, 7–9; otwarte szczegóły ról, MPP, plików i ręcznego rozliczenia. Audyt transportu pomocniczy z pierwszeństwem aktualnej specyfikacji 2.1.
- **Kryteria zakończenia / testy:** pełna ścieżka Domain → DTO → zapis/odczyt → snapshot → UI; reguły ról, widoczności/tenantów, bezpieczeństwo plików, stabilne LineId, brak ujawniania notatek. Gotowe przypadki mapowania dla etapu 11; dane nie są jeszcze wysyłane.
- **Status:** planowany — istnieją fragmenty modelu, brak pełnego zakresu.
- **Decyzje etapu 2:** [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19).
- **Uzupełnienie odbioru i testów:** JSON bez nieuzasadnionej relacjonalizacji. Oddzielne struktury wewnętrzne/dla nabywcy, nie sama flaga widoczności. Testy snapshotów, pełnego GET/PUT, osobnych plików, dostępu wewnętrznego i braku historii autosave.

### 11. Generator XML FA(3), walidacja XSD i podgląd PDF

- **Zakres:** osobny model i mapper XML z oficjalnego schematu, UTF-8/invariant/ISO, XSD bez sieci, niezależne reguły podatkowe i kontrola utraty danych. Niezmienny artefakt finalny/hash. Roboczy XML i backendowy PDF niezapisanego/niekompletnego Draft, oznaczenia projektu/niezapisanych zmian, bez KSeF/QR Draft; obie waluty. Sprawdzenie istniejącego generatora przed decyzją o rozszerzeniu.
- **Zależności:** etapy 3–10; mapowanie pól, limitów, UU_ID i precyzji. Podgląd nie może wymagać pozorowania finalnego dokumentu.
- **Kryteria zakończenia / testy:** oficjalne przykłady i obsługiwane gałęzie XSD, granice, kultury, zero/null, brak sekretów i danych wewnętrznych. Podgląd nie zapisuje, nie numeruje, nie wysyła; testy PDF z brakami i kontrolą treści/oznaczeń.
- **Status:** planowany — istnieje PDF importowanego XML i lokalne XSD.
- **Decyzje etapu 2:** [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19).
- **Uzupełnienie odbioru i testów:** Dedykowane XML/PDF i jawna lista dozwolonych pól. Testy: nowe pole domeny nie eksportuje się automatycznie; brak danych wewnętrznych i przyszłych kosztów marży w eksporcie, brak przeliczenia/zmiany snapshotu przy odczycie. GUID pozycji mapować na ordinal XML; GUID faktury nie oznacza potwierdzonego UU_ID.

### 12. Wystawianie poza KSeF

- **Zakres:** OutsideKsef, numer bez KSeF, Issued i wynik wystawienia, odczyt dokumentów. Ustawienia/uprawnienia edycji, historia, anulowanie i atomowe zastąpienie przy zmianie serii/dat według specyfikacji. Tryb nie oznacza dowolnego zwolnienia z obowiązku KSeF.
- **Zależności:** etapy 3–11; obowiązkowa bramka prawna wystawienia, edycji/anulowania, także po przekazaniu nabywcy. Przygotować reguły późniejszej wysyłki dla etapu 13.
- **Kryteria zakończenia / testy:** numeracja/chronologia, współbieżność, uprawnienia, nieodwracalne anulowanie bez zwolnienia numeru, pojedyncze atomowe zastąpienie, rollback i zachowanie pierwotnych danych. E2E wyniku/PDF, bez wysyłki KSeF.
- **Status:** planowany — obecna finalizacja wymaga numeru KSeF.
- **Decyzje etapu 2:** [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).
- **Uzupełnienie odbioru i testów:** Idempotencja i niezależne uprawnienia nie zastępują ustawień edycji tenant/użytkownik. Selektywna historia biznesowa i pełne snapshoty przed/po dozwolonej edycji OutsideKsef. Testy zastąpienia, nowego ID/OperationId, zachowania realnych numerów i liczników. Prawo nadal do weryfikacji.

### 13. Wystawianie online w KSeF

- **Zakres:** ręcznie uruchamiany proces niezależny od widoku, trwała intencja/próba/artefakt, rezerwacja/finalizacja po akceptacji, statusy i UPO. Uzgadnianie nieznanego wyniku przez sesję i tożsamość dokumentu, odrzucenie/ponowienie; wynik i polling własnego API. Późniejsza wysyłka OutsideKsef według §23 po bramce prawnej.
- **Zależności:** etapy 3–12, poświadczenia i API KSeF.Client 2.8.1. Trwałość procesu wymagana już tutaj; etap 14 rozszerza ją o automat i kolejkę wielu tenantów.
- **Kryteria zakończenia / testy:** symulowana akceptacja/odrzucenie/duplikat/timeout, restart w każdym punkcie, utrzymanie rezerwacji przy niepewności, brak sukcesu przed potwierdzeniem. Zamknięcie UI nie przerywa uzgadniania; limity i autoryzacja niezależne. Weryfikacja z kontrolowanym KSeF tylko w odpowiednio zleconym zakresie.
- **Status:** planowany — jest fundament numeracji i transport SDK, brak wysyłki.
- **Decyzje etapu 2:** [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3), [2.4](SalesInvoiceFunctionalSpecification.md#decyzja-2-4), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.13](SalesInvoiceFunctionalSpecification.md#decyzja-2-13), [2.14](SalesInvoiceFunctionalSpecification.md#decyzja-2-14), [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23).
- **Uzupełnienie odbioru i testów:** Odrzucenie online z tymczasowym numerem: Approved/Rejected, zwolnienie rezerwacji, historia; „Popraw fakturę” → Draft i nowa rezerwacja, bez automatycznego retry treści. Nieznany wynik: Processing + trwała operacja, ewentualnie ActionRequired z blokadami; bez Unknown i ponownej wysyłki przed rozstrzygnięciem. Blokada licznika, nie tenanta; wspólny licznik współdzieli blokadę, niepewność blokuje jego dalsze numery, HTTP poza transakcją SQL. Testy restartu/wielu instancji, niezależnych liczników i OperationId.

### 14. Automatyczne wystawianie, kolejka i powiadomienia

- **Zakres:** przyszłe daty i wymagany dialog, harmonogram tenantowy, trwała kolejka DB i historia prób, lease workerów/wiele instancji, priorytety/FIFO/sprawiedliwość tenantów i ograniczenia serii. Retry/limity, koniec dnia i ActionRequired, oczekiwanie na kurs, widok kolejki, trwałe powiadomienia i opcjonalny e-mail. Użycie zatwierdzającego bez zastępowania innym użytkownikiem i bez sekretów w kolejce.
- **Zależności:** etapy 8, 11–13; zaakceptowane zasady odbiorców i ostrzeżeń (2.14–2.15, 2.21), do doprecyzowania szczegóły konfiguracji. Przed obietnicą pracy bez logowania sprawdzić konto/profil DPAPI CurrentUser, mTLS, odnowienie sesji i cofnięte uprawnienia po restarcie; bez zmiany ochrony poświadczeń bez zgody.
- **Kryteria zakończenia / testy:** restart, wiele workerów bez podwójnego wystawienia, właściwa strefa czasowa i granica dnia, brak kursu/poświadczeń, odebrane uprawnienia, retry/ręczne ponowienie. Zatwierdzanie przyszłego dokumentu bez nieopublikowanego kursu zgodnie z §21. Bez automatycznej zmiany daty; bez przejścia offline przed etapem 15 i opt-in.
- **Status:** planowany — brak kolejki i potwierdzonej pracy bez sesji użytkownika.
- **Decyzje etapu 2:** [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3), [2.4](SalesInvoiceFunctionalSpecification.md#decyzja-2-4), [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.14](SalesInvoiceFunctionalSpecification.md#decyzja-2-14), [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.20](SalesInvoiceFunctionalSpecification.md#decyzja-2-20), [2.21](SalesInvoiceFunctionalSpecification.md#decyzja-2-21), [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23).
- **Uzupełnienie odbioru i testów:** Zatwierdzenie wiąże użytkownika, nie źródło: aktualne ważne poświadczenie tego użytkownika dla tenanta, kontrola xKsef/KSeF i brak zastępowania inną osobą. Testy wymiany źródła bez reapproval, utraty praw, idempotencji workerów i ostrzeżeń informacyjnych vs wymagających akceptacji, chronologii i parametrów zaakceptowanych ostrzeżeń. Odbiorcy: zatwierdzający/dodatkowi tenantowi, po utracie dostępu administratorzy, deduplikacja bez nadania dostępu. Praca CredentialService bez logowania/po restarcie nadal niepotwierdzona.

### 15. Tryby offline i korekty techniczne

- **Zakres:** Offline24/OfflineMaintenance/OfflineFailure/TotalFailure; ogłoszone zdarzenia oddzielone od błędów komunikacji, terminy i obowiązkowe retry tam, gdzie wymagane. Numer nieodwracalny przy wystawieniu offline, pierwotny XML/hash i wersje napraw, QR/certyfikaty. Osobny projekt naprawy z ograniczeniami, autosave/lease, bez merytorycznej edycji/anulowania offline. Fallback online → offline tylko według specyfikacji i opt-in.
- **Zależności:** etapy 9, 11, 13–14; aktualna kontrola prawa/API dla zdarzeń, terminów, certyfikatów typu 1/2, QR i dopuszczalnych napraw.
- **Kryteria zakończenia / testy:** macierz tryb/status/termin, kolejne zdarzenia, kalendarz roboczy, restart/retry z tym samym numerem, niezmienność oryginału i porównanie wersji. QR przed/po akceptacji, brak KSeF QR w TotalFailure. Naprawa techniczna nie zastępuje faktury korygującej.
- **Status:** planowany — SDK daje wsparcie, brak obiegu w aplikacji.
- **Decyzje etapu 2:** [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3), [2.4](SalesInvoiceFunctionalSpecification.md#decyzja-2-4), [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23).
- **Uzupełnienie odbioru i testów:** Nie stosować odrzucenia online 2.13 do offline/nieodwracalnych numerów. Testy trwałych wyników, OperationId, blokad licznika i niezależnej historii wysyłki. Projekt naprawy z trwałymi ID pozycji, audytem i ochroną danych; granice zmian nadal wymagają kontroli prawa/API.

### 16. VAT marża

- **Zakres:** procedury §24 po standardowych fakturach, atomowa zmiana procedury, wewnętrzne koszty/uprawnienia, stany rozliczenia i historia bez zmiany wystawionego XML. Kopiowanie z uprawnieniami; bez księgowania/JPK/magazynu.
- **Zależności:** etapy standardowe 3–15; osobna analiza art. 119–120, kosztów, ujemnej marży, walut i obowiązku podatkowego.
- **Kryteria zakończenia / testy:** uzgodnione procedury bez mieszania, ochrona kosztów/podatku przed nabywcą, niepełne koszty i późniejsze rozliczenie, historia, kopiowanie, XML/PDF i regresja standardowych faktur.
- **Status:** odroczony — istnieją znaczniki kwalifikacji, kalkulator marży niezaimplementowany.
- **Decyzje etapu 2:** [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).
- **Uzupełnienie odbioru i testów:** Odrębne uprawnienie rozliczania marży i dostępu wewnętrznego. Testy braku kosztów/podatku marży w XML/PDF nabywcy, GUID powiązanych kosztów, nowej tożsamości kopii i wyników historycznych.

### 17. Faktury korygujące, zaliczkowe i rozliczeniowe

- **Zakres:** odrębnie uzgodnione rozszerzenia modelu, obliczeń, formularzy, referencji, numeracji, XML/PDF i wystawiania. Korekty przed/po, wiele korekt, źródła zewnętrzne i rekonstrukcja; zaliczki/rozliczenie bez podwójnego uwzględnienia. Enumy/referencje nie oznaczają gotowości funkcji.
- **Zależności:** etapy 3–16 według zaakceptowanej kolejności; szczegółowe specyfikacje i bramki prawne przed podetapami. Nie mieszać korekty merytorycznej z naprawą techniczną etapu 15.
- **Kryteria zakończenia / testy:** osobne zestawy domenowe, API/SQL, XSD/PDF i E2E każdego typu, łańcuchy referencji/historyczne snapshoty, rozliczenia, tenanty i regresja zwykłej faktury/marży. Doprecyzować kryteria po ustaleniu zakresu; brak deklaracji kompletności na podstawie enumu.
- **Status:** odroczony.
- **Decyzje etapu 2:** [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).
- **Uzupełnienie odbioru i testów:** Testy selektywnych wersji snapshotów, zachowania historycznych wyników i powiązań pozycji, jawnych projekcji eksportu oraz OperationId i niezależnych uprawnień.


## 3. Reguły odbioru i aktualizacji

- Zachować kolejność. Wcześniejszy eksperyment/kontrakt nie oznacza ukończenia późniejszego etapu.
- Nowe dane przechodzą pełną ścieżkę domeny, kontraktów, walidacji, zapisu/odczytu i snapshotu, gdzie dotyczy. Nie mogą ginąć w strict capture; odczyt historii nie uruchamia aktualnego kalkulatora ani odświeżania kartotek.
- Egzekwować tenanty, uprawnienia backendu, precyzję i wersje. Nie zmieniać kryptografii/architektury przy zwykłym rozszerzeniu formularza.
- Testy jednostkowe: jawne dane. Integracyjne: izolowane bazy i kontrolowane zależności. E2E: deterministyczne scenariusze. Awaria usługi nie uzasadnia zgadywania wyniku wysyłki.
- Wyniki przypisywać do etapu i rewizji; otwarte bramki i niewykonane testy wykazać w raporcie, bez zastępowania ich starszym audytem.
- Osobny commit etapu dopiero po akceptacji i wyraźnym zleceniu operacji Git. Plan nie upoważnia do automatycznych commitów/push.
- Aktualizacja z 29.11.2026 dotyczy wyłącznie dokumentacji. Etapy 1 i 2 zakończone dokumentacyjnie. Nie rozpoczęto implementacji etapów 3–17 ani nie uruchomiono w tej aktualizacji testów aplikacji, baz i usług zewnętrznych.

## 4. Mapa decyzji etapu 2

Etap 2 obejmuje zapis wszystkich decyzji. Tabela wskazuje wdrożenie; fundament nie oznacza uruchomienia późniejszego procesu. Kolejność 17 etapów bez zmian.

| Decyzja | Zakres | Etapy wdrożenia |
|---|---|---|
| [2.1](SalesInvoiceFunctionalSpecification.md#decyzja-2-1) | Migracja danych testowych (B) | 3 |
| [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2) | Wersja kalkulatora (B) | 3, 4, 11, 16, 17 |
| [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3) | Niezależne statusy (A) | 3, 12, 13, 14, 15 |
| [2.4](SalesInvoiceFunctionalSpecification.md#decyzja-2-4) | Nieznany wynik (A) | 3, 13, 14, 15 |
| [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5) | Walidacja i częściowe wyniki (B) | 3, 4, 7, 8, 10, 14, 15 |
| [2.6](SalesInvoiceFunctionalSpecification.md#decyzja-2-6) | Błędny rabat globalny (B) | 4, 7 |
| [2.7](SalesInvoiceFunctionalSpecification.md#decyzja-2-7) | Dokładna alokacja (C) | 4, 7 |
| [2.8](SalesInvoiceFunctionalSpecification.md#decyzja-2-8) | Kalkulatory backend/frontend (C) | 4, 7 |
| [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9) | Utrwalanie wyników (B) | 3, 4, 7, 8, 11, 12, 13, 14, 15, 16, 17 |
| [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10) | Model mieszany SQL/JSON (C) | 3, 5, 6, 8, 9, 10, 11, 16, 17 |
| [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11) | Selektywne wersjonowanie JSON (C) | 3, 4, 5, 6, 8, 9, 10, 11, 15, 16, 17 |
| [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12) | Kontrakty API (C) | 3, 7, 9, 10, 12, 13, 14, 15, 16, 17 |
| [2.13](SalesInvoiceFunctionalSpecification.md#decyzja-2-13) | Odrzucenie online (B) | 3, 13 |
| [2.14](SalesInvoiceFunctionalSpecification.md#decyzja-2-14) | Nowe ostrzeżenia automatu (C) | 4, 8, 13, 14 |
| [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15) | Akceptacje ostrzeżeń (C) | 3, 4, 8, 13, 14 |
| [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16) | Historia biznesowa (C) | 3, 9, 10, 12, 13, 14, 15, 16, 17 |
| [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17) | GUID pozycji (C) | 3, 6, 7, 9, 10, 11, 15, 16, 17 |
| [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18) | Niezależne uprawnienia (B) | 3, 6, 7, 9, 10, 12, 13, 14, 15, 16, 17 |
| [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19) | Informacje wewnętrzne (B) | 3, 7, 8, 10, 11, 12, 13, 15, 16, 17 |
| [2.20](SalesInvoiceFunctionalSpecification.md#decyzja-2-20) | Aktualne poświadczenia zatwierdzającego (B) | 3, 14 |
| [2.21](SalesInvoiceFunctionalSpecification.md#decyzja-2-21) | Odbiorcy powiadomień (C) | 14 |
| [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22) | Blokada licznika (B) | 3, 12, 13, 14, 15 |
| [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23) | Trwałe OperationId (B) | 3, 7, 9, 12, 13, 14, 15, 16, 17 |
| [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24) | GUID faktury (B) | 3, 7, 9, 12, 16, 17 |

## 5. Pozostałe bramki i stan bazowy

Otwarte: macierz kombinacji/przejść i kontrakt tworzenia dokumentu (3), szczegółowa procedura migracji i bezpiecznego usunięcia wyłącznie testowych danych z kopią/zależnościami/potwierdzeniem (3), dowód poprawności i wykonalności alokacji oraz przydatność decimal.js (4/7), precyzja kursów i XML (8/11), role/MPP i bezpieczeństwo/limity/retencja/dostęp do załączników (10/11), mapowanie FA(3)/UU_ID (11), prawo OutsideKsef i późniejszej wysyłki (12/13), praca CredentialService bez logowania/po restarcie i konfiguracja powiadomień (14), terminy/QR i granice napraw offline (15), analiza marży (16) i dalszych typów (17). Pozostałe kwestie z analiz, m.in. przyczyna ręcznego kursu, domyślne sekcje kopiowania, kalendarze i przyszłe rozrachunki, nadal otwarte. Akceptacja polityki nie jest dowodem wykonalności ani zgodności prawnej.

Historyczny punkt odniesienia: 1927 głównych testów .NET + 13 GUS offline + 398 React + 164 Playwright = 2502 zaliczone, 0 nieudanych; 7 live poza przebiegiem. To wcześniejszy przebieg, nie testy tej aktualizacji. Testy i osobny commit po każdym etapie implementacji nadal wymagane; w tym zadaniu brak upoważnienia do commit/push.
