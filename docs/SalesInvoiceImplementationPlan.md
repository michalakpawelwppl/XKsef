# xKsef — plan implementacji faktur sprzedaży

Aktualizacja etapu 3, pakiet 3D: 30.11.2026. Gałąź master, HEAD bazowy 8f75ffb00a996a0c6be3a1718e8673d178bcd001 (zaakceptowany i zakomitowany 3C). Specyfikacja 2.2 pozostaje bez zmian. Pakiet 3D po poprawkach audytu P1–P3, oczekuje odbioru; bez commita/push. Pakiet 3E nie został rozpoczęty.

## 1. Obowiązywanie planu

Źródłem wymagań jest [specyfikacja funkcjonalna wersja 2.2](SalesInvoiceFunctionalSpecification.md): zachowuje wymagania v2.0, 24 decyzje etapu 2 (§26) i dodaje 71 decyzji projektowych etapu 3 (§27). W zmienionych kwestiach pierwszeństwo mają decyzje etapu 3, następnie etapu 2, a w pozostałym zakresie sekcje 20–24 przed starszymi zapisami. Plan utrwala zaakceptowaną kolejność realizacji; nie zmienia wymagań, nie jest zgodą na zmianę architektury ani potwierdzeniem zgodności prawnej/FA(3).

Stan istniejącej implementacji opisuje [XKSEF_CONTEXT.md](XKSEF_CONTEXT.md). Zakończenie wcześniejszego backendowego etapu nie oznacza ukończenia odpowiedniego etapu v2.2. Standardowe faktury mają pierwszeństwo przed marżą, korektami, zaliczkami i rozliczeniowymi.

Statusy: **zakończony** — zakres odebrany; **następny** — do rozpoczęcia po zleceniu użytkownika; **w toku** — rozpoczęto prace w podanym zakresie; **planowany** — zakres v2.2 nieukończony, nawet jeśli istnieją fundamenty; **odroczony** — przewidziany po standardowych fakturach. Zakończenie wymaga kryteriów i wyników weryfikacji, nie samej obecności kodu.

Każdy etap dostarcza osobno weryfikowalny rezultat i testy odpowiednie do zmiany. Szczegółowe decyzje techniczne i prawne rozstrzyga się przed rozpoczęciem właściwego etapu. Otwarte kwestie blokują zależną część, nie upoważniają do zgadywania. Etap 2 zakończył zapis 24 zaakceptowanych decyzji (commit 7f37443). Projektowanie techniczne etapu 3 zakończono: 71 decyzji w podetapach 3.1–3.9. Etap 3 jest w toku: 3A zakomitowany w f8eb161, 3B zakomitowany w b5ac97e, 3C zaakceptowany w 8f75ffb, 3D po poprawkach audytu, oczekuje odbioru, 3E–3F nierozpoczęte. Nie uzgadniać ponownie wybranych wariantów; otwarte pozostają szczegóły techniczne i bramki prawne wskazane w specyfikacji.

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
- **Status:** zakończony — wszystkie 24 decyzje utrwalone w specyfikacji 2.1 i przypisane etapom w commicie 7f37443; nadal obowiązują z uzupełnieniami wersji 2.2.
- **Decyzje etapu 2:** [2.1](SalesInvoiceFunctionalSpecification.md#decyzja-2-1), [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2), [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3), [2.4](SalesInvoiceFunctionalSpecification.md#decyzja-2-4), [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.6](SalesInvoiceFunctionalSpecification.md#decyzja-2-6), [2.7](SalesInvoiceFunctionalSpecification.md#decyzja-2-7), [2.8](SalesInvoiceFunctionalSpecification.md#decyzja-2-8), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.13](SalesInvoiceFunctionalSpecification.md#decyzja-2-13), [2.14](SalesInvoiceFunctionalSpecification.md#decyzja-2-14), [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.20](SalesInvoiceFunctionalSpecification.md#decyzja-2-20), [2.21](SalesInvoiceFunctionalSpecification.md#decyzja-2-21), [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).

### 3. Dostosowanie modelu domenowego, statusów i kontraktów

- **Zakres:** niezależne DocumentStatus, nullable KsefStatus/InvoiceIssueMode i IsKsefRequired; wejścia pozycji dla metody VAT/rabatu jednostkowego, kontekst zatwierdzającego, snapshoty i rozdział danych publicznych/wewnętrznych. Przygotowanie numeracji dla numeru bez KSeF i przejść po odrzuceniu. Migracje według wariantu B (2.1), selektywna kompatybilność zachowywanych danych i snapshotów bez niejawnego przeliczania historii. Wykonanie procesów trybów w etapach 12–15.
- **Zależności:** etapy 1–2; analiza użyć enumów, DTO i zatwierdzeń.
- **Kryteria zakończenia / testy:** dozwolone/zabronione przejścia, round-trip API/SQL/snapshotów, zachowywane stare payloady według 2.1/2.11, tenanty i wersje. Brak obowiązku obsługi usuniętych danych testowych i uniwersalnego silnika wersji JSON. Nieczynne procesy nie są prezentowane jako dostępne; zachowana zgodność importu i odczytu.
- **Status:** w toku — projektowanie techniczne zakończone; 3A zakomitowany w f8eb161. Pakiet 3B zakomitowany w b5ac97e. Pakiet 3C zaakceptowany i zakomitowany w 8f75ffb; operator potwierdził wykonanie kontrolowanej migracji roboczej i działanie API/React. Pakiet 3D po poprawkach audytu P1–P3, oczekuje odbioru, 3E–3F nierozpoczęte. Nowa migracja 3D pozostaje niewykonana na bazie roboczej.
- **Decyzje etapu 2:** [2.1](SalesInvoiceFunctionalSpecification.md#decyzja-2-1), [2.2](SalesInvoiceFunctionalSpecification.md#decyzja-2-2), [2.3](SalesInvoiceFunctionalSpecification.md#decyzja-2-3), [2.4](SalesInvoiceFunctionalSpecification.md#decyzja-2-4), [2.5](SalesInvoiceFunctionalSpecification.md#decyzja-2-5), [2.9](SalesInvoiceFunctionalSpecification.md#decyzja-2-9), [2.10](SalesInvoiceFunctionalSpecification.md#decyzja-2-10), [2.11](SalesInvoiceFunctionalSpecification.md#decyzja-2-11), [2.12](SalesInvoiceFunctionalSpecification.md#decyzja-2-12), [2.13](SalesInvoiceFunctionalSpecification.md#decyzja-2-13), [2.15](SalesInvoiceFunctionalSpecification.md#decyzja-2-15), [2.16](SalesInvoiceFunctionalSpecification.md#decyzja-2-16), [2.17](SalesInvoiceFunctionalSpecification.md#decyzja-2-17), [2.18](SalesInvoiceFunctionalSpecification.md#decyzja-2-18), [2.19](SalesInvoiceFunctionalSpecification.md#decyzja-2-19), [2.20](SalesInvoiceFunctionalSpecification.md#decyzja-2-20), [2.22](SalesInvoiceFunctionalSpecification.md#decyzja-2-22), [2.23](SalesInvoiceFunctionalSpecification.md#decyzja-2-23), [2.24](SalesInvoiceFunctionalSpecification.md#decyzja-2-24).
- **Uzupełnienie odbioru i testów:** Wdrożyć kombinacje/przejścia nullable KsefStatus i InvoiceIssueMode oraz IsKsefRequired według decyzji 3.1.1–3.1.15; nowy Draft ma oba nullable pola null. Fundamenty OperationId, pełnego GET/PUT i prostych DTO list. Walidacja GUID z React, własności i unikalności, bez zmiany ID w autosave. Niezależne uprawnienia z oceną TenantPermissionService, rolami i nadpisaniami Inherit/Allow/Deny według 3.4; bez wcześniejszych grup operacji i bez pełnego UI administracji. Wariant migracji B: nowe migracje i zachowanie historii; analiza zależności/kopia/potwierdzenie zakresu przed usunięciem wyłącznie testowych własnych faktur i dzieci. Ewentualne usunięcie przez migrację EF Core (3.7.8), bez odrębnego skryptu SQL; w 3A żadnych operacji danych. Zachować pozostałe dane/realne numery, analizować liczniki. Testować integralność, tenanty, retry/restart OperationId, inny payload i zakazane przejścia; procesy wysyłki nadal później.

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
- **Zależności:** etapy 3, 7–9; otwarte szczegóły ról, MPP, plików i ręcznego rozliczenia. Audyt transportu pomocniczy z pierwszeństwem aktualnej specyfikacji 2.2.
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
- **Status:** planowany — fundament finalizacji bez numeru KSeF istnieje od 3B/3C; brak docelowego procesu wystawienia.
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
- Aktualizacja z 30.11.2026 obejmuje implementację 3D. Pakiety 3A–3C zaakceptowane; migrację roboczą 3C i działanie API/React potwierdził operator. W 3D nie wykonywano operacji na roboczych bazach ani wywołań usług zewnętrznych; 3E–3F i etapy 4–17 nie zostały rozpoczęte.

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

Macierz statusów/przejść i docelowe kontrakty zostały uzgodnione w podetapach 3.1 i 3.3. W 3B zaimplementowano domenowe fundamenty macierzy i minimalne kontrakty; docelowe procesy, pełne API i weryfikacja po migracji pozostają przyszłe, bez ponownego uzgadniania zaakceptowanych decyzji. Polityka migracji 3C i kontrolowany proces operatora są opisane w §9; nie wdrożono automatycznego usuwania danych. Otwarte: dowód poprawności i wykonalności alokacji oraz przydatność decimal.js (4/7), precyzja kursów i XML (8/11), role/MPP i bezpieczeństwo/limity/retencja/dostęp do załączników (10/11), mapowanie FA(3)/UU_ID oraz możliwość generowania roboczych i historycznych PDF (11), prawna dopuszczalność edycji/anulowania OutsideKsef i późniejszej wysyłki, w tym moment zmiany IsKsefRequired (12/13), automatyczne wystawianie bez użytkownika, dostępność CredentialService/DPAPI CurrentUser i certyfikatów po restarcie, bezpieczeństwo/model uruchamiania usług i konfiguracja powiadomień (14), obsługa niepewnego wyniku oraz weryfikacja zachowania API KSeF/SDK (13–15), terminy/QR i szczegółowe granice napraw offline (15), analiza marży (16) i dalszych typów (17). Pozostałe kwestie z analiz, m.in. przyczyna ręcznego kursu, domyślne sekcje kopiowania, kalendarze i przyszłe rozrachunki, nadal otwarte. Akceptacja polityki nie jest dowodem wykonalności ani zgodności prawnej.

Historyczny punkt odniesienia: 1927 głównych testów .NET + 13 GUS offline + 398 React + 164 Playwright = 2502 zaliczone, 0 nieudanych; 7 live poza przebiegiem. To wcześniejszy przebieg, nie testy tej aktualizacji. Testy i osobny commit po każdym etapie implementacji nadal wymagane; w tym zadaniu brak upoważnienia do commit/push.

## 6. Pakiety realizacyjne etapu 3

Wspólna podstawa: [decyzja 3.9.1](SalesInvoiceFunctionalSpecification.md#decyzja-3-9-1). Podetapy 3.1–3.9 oznaczają obszary zakończonego projektowania; pakiety 3A–3F oznaczają kolejność wykonania. Nie są dodatkowymi etapami głównego planu.

| Pakiet | Zakres | Zależności | Kryteria zakończenia i weryfikacja | Status |
|---|---|---|---|---|
| 3A — dokumentacja | Specyfikacja 2.2, wszystkie 71 decyzji, plan i kontekst; usunięcie sprzecznych zapisów | Zakończone etapy 1–2 i zaakceptowane projektowanie etapu 3 | Kontrola kompletności i dokumentów; bez testów aplikacji | Zakończony; commit f8eb161 |
| 3B — model domenowy i statusy | Model, niezależne statusy i przejścia, kontrakty, testy; zaakceptowane mapowania EF, konieczne zmiany repozytoriów/numeracji i zachowanie zatwierdzeń | Odbiór 3A; zaakceptowane przesunięcie zakresu 3C → 3B | Parametryzowane testy macierzy, przejść i odmów bez mutacji, numeracji, historii zatwierdzeń, tenantów, terminalnych stanów i spóźnionych wyników; metadane EF bez połączenia; kompilacja rozwiązania. Bez migracji i rzeczywistego wystawiania | Zakończony; commit b5ac97e |
| 3C — persystencja, historia, snapshoty i migracje | Dwie nowe migracje i bieżący snapshot EF; jawna polityka danych z preflight, zachowanie historii zatwierdzeń, historia biznesowa, niezmienne snapshoty i kontrola startu | Odebrany 3B; zaakceptowana polityka migracji istniejących tenantów i jednoznacznych Draft/Approved | Izolowane migracje nowej i poprzedniej bazy, blokada niejednoznaczności bez częściowych zmian, round-trip, FK/CHECK, trwała historia, bezpieczny Down, 101 odroczonych testów i regresja zmienionych modułów | Zakończony; commit 8f75ffb; migracja 3C potwierdzona przez operatora |
| 3D — idempotencja i współbieżność | Trwały rejestr, znormalizowany SHA-256, replay, istniejący RowVersion i atomowość; blokady dokumentu/licznika oraz integracja operacji aplikacyjnych i numeracji | Odebrane 3B–3C; istniejące rezerwacje i historia | Izolowane testy rzeczywistej współbieżności, osobnego procesu, nowych instancji, payloadu, praw, rollbacku, numeracji i zachowania usuniętego projektu | Przygotowany do odbioru; migracja robocza niewykonana |
| 3E — uprawnienia, serwisy aplikacyjne i API | Role i niezależne uprawnienia z nadpisaniami; egzekwowanie, serwisy, kontrakty API i integracja z domeną w zakresie etapu 3 | Odebrane 3B–3D; aktualne mechanizmy tenantów/sesji | Testy API/SQL: tenanty, bieżące prawa, read jako warunek, operacje połączone i wyjątek natychmiastowego wystawiania, Base64 RowVersion, ExactDecimal, ProblemDetails, allowedActions oraz atomowość dostępnych operacji. Przyszłe endpointy i UI dopiero z właściwymi procesami | Nierozpoczęty |
| 3F — pełna regresja i odbiór | Pełne testy, zgodność ze specyfikacją, bezpieczeństwo i tenanty, aktualizacja dokumentacji, przygotowanie odbioru | Odebrane 3B–3E | Pełna właściwa regresja .NET, API/SQL, migracji, React i Playwright według 3.8.2; izolowane środowiska, bez KSeF/GUS i roboczych baz; zero niepowodzeń, jawne wyłączenia/ostrzeżenia, raport i akceptacja etapu | Nierozpoczęty |

Po każdym pakiecie: weryfikacja, odpowiednie testy (wyjątek: dokumentacyjny 3A), raport i commit dopiero po akceptacji użytkownika. Nie wykonywać automatycznie commita/push. Konieczne niewielkie przesunięcia między pakietami wynikające z zależności kodu należy najpierw przedstawić z uzasadnieniem. Implementacyjnego pakietu nie oznaczać jako zakończonego bez wykonania i odbioru prac.

Etap 3 buduje wyłącznie potrzebne obecnie fundamenty. Nie tworzyć nieużywanych encji, endpointów ani atrap przyszłych procesów. Pełny kalkulator/walidacja pozostają w etapie 4, słowniki/kartoteki w 5–6, UI w 7–10, XML/XSD/PDF w 11, wystawianie w 12–15, marża w 16 i dalsze typy w 17. Lease formularza pozostaje w 9; fundament RowVersion w 3D. Projekt list serwerowych, Infinite Row Model, selekcja między stronami, zamrożone zestawy i batch z 3.3.11–3.3.14 nie stanowią zlecenia implementacji ich UI ani zadań zbiorczych w etapie 3.

## 7. Mapa decyzji projektowych etapu 3

Wszystkie poniższe decyzje zapisano dokumentacyjnie w 3A. Tabela rozdziela fundamenty etapu 3 od wykonania późniejszych funkcji; obowiązuje pełna treść specyfikacji, nie sam skrót.

| Podetap i identyfikatory | Liczba | Fundamenty etapu 3 | Dalsza realizacja i weryfikacja |
|---|---:|---|---|
| [3.1 — statusy i przejścia](SalesInvoiceFunctionalSpecification.md#podetap-3-1), 3.1.1–3.1.15 | 15 | 3B: macierz, niezmienniki i mapowania SQL; 3C: migracje/historia; 3D: atomowość; 3E: dostępne operacje | 12–15: wystawianie, późniejsza wysyłka, ponowienia, ActionRequired i uzgadnianie wyniku; 11: PDF anulowania |
| [3.2 — agregat i reguły](SalesInvoiceFunctionalSpecification.md#podetap-3-2), 3.2.1–3.2.10 | 10 | 3B–3E: granice agregatu, snapshotów, tenantów, aktorów i czasu, niezbędne kontrakty walidacji | 4: czysty kalkulator i wspólna walidacja; 5–10: źródła kartotek, jawne odświeżanie i formularz; 12–15: procesy |
| [3.3 — API i DTO](SalesInvoiceFunctionalSpecification.md#podetap-3-3), 3.3.1–3.3.14 | 14 | 3B: podstawowe kontrakty; 3D: wersje/atomowość; 3E: dostępne API, błędy, prawa i serializacja | 7/9: formularz, autosave i listy serwerowe z weryfikacją Infinite Row Model; 12–15: endpointy wystawiania i monitorowania; 14: trwała selekcja i niezależne operacje batch |
| [3.4 — uprawnienia](SalesInvoiceFunctionalSpecification.md#podetap-3-4), 3.4.1–3.4.7 | 7 | 3C: potrzebna persystencja; 3E: role/overrides, bieżące prawa i testy tenantów | 7–10: reakcja UI na 403 i utrzymanie danych zgodnie z prawami; 12–17: właściwe uprawnienia procesów i diagnostyki |
| [3.5 — historia i artefakty](SalesInvoiceFunctionalSpecification.md#podetap-3-5), 3.5.1–3.5.5 | 5 | 3B–3C: wersjonowane niezmienne snapshoty i selektywna historia; brak przeliczania historycznego | 10: pliki; 11: oryginały XML, hash, UPO i PDF na żądanie; 12–15: historia wystawiania/napraw; retencja diagnostyki zgodnie ze specyfikacją |
| [3.6 — idempotencja](SalesInvoiceFunctionalSpecification.md#podetap-3-6), 3.6.1–3.6.7 | 7 | 3C–3E: TenantId/OperationId, trwałość, hash, kontrola wersji i replay z bieżącymi prawami | 7/9: inicjowanie operacji w UI i kopiowanie; 12–15: trwałe operacje/AttemptId, uzgadnianie nieznanego wyniku |
| [3.7 — SQL i migracje](SalesInvoiceFunctionalSpecification.md#podetap-3-7), 3.7.1–3.7.10 | 10 | 3B: niezbędne mapowania, FK, indeksy i CHECK; 3C–3D: migracje i dane, historia, start/rollback i kontrolowane usuwanie Draft | 10/11: docelowy magazyn plików, artefakty i Gzip XML/UPO bez zmiany bajtów; 12–15: niezmienniki numeracji procesów; pomiary wydajności |
| [3.8 — testy](SalesInvoiceFunctionalSpecification.md#podetap-3-8), 3.8.1–3.8.2 | 2 | Testy właściwe w 3B–3E, pełna regresja i odbiór w 3F; wyłącznie izolowane środowiska | Rozszerzanie testów wraz z procesami 4–17; historyczna baza nie dowodzi zgodności nowego modelu |
| [3.9 — pakiety i odbiór](SalesInvoiceFunctionalSpecification.md#podetap-3-9), 3.9.1 | 1 | 3A–3F według §6 tego planu; bez rozpoczęcia 3B w pakiecie 3A | Zachowanie 17 etapów, raport/testy i akceptacja każdego pakietu |
| **Łącznie** | **71** | **Projektowanie zakończone; 3A–3C zaakceptowane; 3D po poprawkach audytu, oczekuje odbioru; 3E–3F nierozpoczęte** | **Standardowe faktury przed etapami 16–17** |

## 8. Historyczny raport 3B i zaakceptowane przesunięcie zakresu

Użytkownik zaakceptował przeniesienie z 3C do 3B niezbędnych mapowań EF (właściwości, relacje, indeksy i CHECK), zmian istniejących repozytoriów i numeracji oraz minimalnych zmian zatwierdzeń. Minimalne dostosowania DTO, kontraktów i serwisów zachowują spójność kompilacji. Nie jest to rozpoczęcie pozostałych prac 3C–3F ani zmiana wymagań specyfikacji 2.2.

Wykonano: niezależne enumy i prywatne settery, centralną macierz, tworzenie Draft, kopiowanie domyślnego obowiązku KSeF z aktywnego tenanta, zatwierdzenie/cofnięcie z zachowaniem wpisów, online start/wynik/niepewność, lokalne wystawienie domenowe, późniejszą rejestrację, ActionRequired z wieloma przyczynami i kontrolą wznowienia, kontrolowane ponowienia techniczne oraz blokady Accepted/Cancelled/offline. Pierwotny tryb i finalny numer nie giną przy późniejszej rejestracji. Zwykła edycja OutsideKsef wymaga jawnie zweryfikowanych warunków; zmiana wymagająca nowego numeru jest odrzucana i pozostaje przyszłą operacją poprzednik–następca etapu 12. To fundamenty domenowe, bez nowych endpointów wystawiania i bez symulowania usług KSeF.

Numeracja: przyczynę niepewności waliduje się przed zmianą faktury i rezerwacji (test braku częściowej mutacji przy błędnym wejściu). Rezerwacja wiąże bieżące zatwierdzenie i operację ze stanem Processing; wynik weryfikuje najpierw dowód, następnie zmienia fakturę i rezerwację w istniejącej transakcji. Brak dowodu/niepewność nie zwalnia numeru. Zwolniona rezerwacja nie blokuje cofnięcia zatwierdzenia; aktywna, zablokowana lub finalna nadal blokuje. Finalizacja lokalna bez numeru KSeF ma odrębny znacznik trybu i nie zwalnia finalnego numeru. Dotychczasowa blokada tenanta pozostała; docelowa blokada licznika i pełny rejestr idempotencji należą do dalszych pakietów.

Zatwierdzenia: kolekcja przechowuje historię, CurrentApprovalId wskazuje bieżące zatwierdzenie; usunięto unikalność jednego zatwierdzenia dokumentu, zachowano unikalność rewizji i tenantowe powiązania. Istniejących snapshotów nie przepisano. Metadane nowych snapshotów uzupełniono opcjonalnym IsKsefRequired, aby zachować obowiązek z chwili zatwierdzenia; dawna nieobecność tego pola nie jest reinterpretowana.

### Weryfikacja 3B

Końcowa weryfikacja 3B: Domain/Application 2018 zaliczonych, 0 nieudanych, 0 pominiętych (694 ms runnera w końcowym przebiegu); metadane EF/konwertery/SQL bez połączenia 11/0/0 (1 s); zależne testy KsefCredentialPreferenceTests i KsefTokenContextTests 45/0/0 (1 s), wyłącznie prywatny SQLite Mode=Memory oraz mocki transportu i ochrony klucza. Łącznie 2074 zaliczone. Nie używano roboczej bazy CredentialService ani rzeczywistych poświadczeń. Końcowa kompilacja całego rozwiązania powiodła się (2 min 8,18 s); 0 błędów, 5 ostrzeżeń w niezmienionych plikach: NU1510 w Infrastructure i CredentialService, CS8765 w KsefAuthenticationXmlValidator, CS8602 w KsefInvoiceXsltTransformer i xUnit2031 w GusBirLoginOnlySafetyTests. Bezpieczne grupy: wszystkie Domain i Application (dane/mocks, bez sieci i SQL), wybrane testy metadanych EF/konwerterów i generowania SQL z nieotwartym połączeniem. Testy SQL/integracyjne oraz migracyjne w Infrastructure odroczono do 3C — wymagają nowej migracji i zaktualizowanego historycznego snapshotu. Nie są raportowane jako zaliczone. Nie uruchamiano React/Playwright ani pełnej regresji 3F.

Zmiany istniejących testów wynikają ze zmiany wymagań: wspólny Status zastąpiono DocumentStatus; dawne Processing/Rejected nie są statusami dokumentu (test negatywny nadal obejmuje nieznane wartości enumu), finalizacja online daje Issued/Accepted, cofnięcie i ponowne zatwierdzenie zachowuje snapshoty, zwolniona rezerwacja pozwala cofnąć zatwierdzenie po pobraniu aktualnej wersji. Testy metadanych sprzedaży/numeracji jawnie oczekują różnicy modelu i snapshotu, ponieważ migracja jest zakazana w 3B; w 3C przywrócić kontrolę braku różnic po migracji. Dwa testowe implementatory ITenantService uzupełniono wyłącznie o odczyt nowego ustawienia, bez zmiany testowanej obsługi poświadczeń.

### Warunek uruchomienia i zadania 3C — stan na zakończenie 3B

**Historyczny warunek 3B: nie uruchamiać tej wersji na dotychczasowej bazie przed ukończeniem 3C.** Aktualny wynik 3C i nadal wymagana migracja roboczej bazy są opisane w §9. Historyczne migracje i snapshot EF pozostają niezmienione. Nie dodano migracji, nie wykonywano operacji na roboczych bazach ani resetu liczników.

3C musi przygotować nowe migracje: jawne przekształcenie starej kolumny Status w niezależne dane bez rzutowania liczb enumów; ustalenie IsKsefRequired i ustawienia istniejących tenantów; wskazanie aktywnych zatwierdzeń; nowe pola operacji/trybów/przyczyn; zmienione FK, indeksy historii i CHECK numeracji. Dane historyczne i snapshoty analizować przed backfillem, zachować realne numery/liczniki. Osobno wdrożyć docelową historię biznesową i snapshoty. Testować nową bazę oraz reprezentatywną poprzednią wersję, trwałość zatwierdzeń, round-trip i atomowość/wyścigi w izolowanym SQL Server. Żadne z tych zadań nie zostało wykonane w 3B.

### Polecenia kontrolne i odroczenia 3B

    dotnet build xKsef.slnx --no-restore --nologo -m:1 -nr:false -v:minimal

    dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --nologo --filter "FullyQualifiedName~xKsef.Tests.Domain|FullyQualifiedName~xKsef.Tests.Application" --logger "console;verbosity=minimal"

    dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --nologo --filter "(FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoice&FullyQualifiedName!~SalesInvoiceSnapshotModelTests&FullyQualifiedName!~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)|FullyQualifiedName~xKsef.Tests.Infrastructure.InvoiceNumberingModelTests" --logger "console;verbosity=minimal"

    dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --nologo --filter "FullyQualifiedName~xKsef.Tests.Infrastructure.KsefCredentialPreferenceTests|FullyQualifiedName~xKsef.Tests.Infrastructure.KsefTokenContextTests" --logger "console;verbosity=minimal"

Discovery (bez wykonania testów): dotnet test z --no-build --no-restore --list-tests i filtrem poniżej wykazało 101 odroczonych przypadków. To nie są pominięcia runnera ani pozytywne wyniki. Inne grupy poza zakresem 3B również nie były uruchamiane.

    (FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.SalesInvoice|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.InvoiceNumber|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.FourVat|FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoiceSnapshotModelTests|FullyQualifiedName~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)

Odroczenie obejmuje m.in. integracje zatwierdzania/cofania z historią, numerację/finalizację, tenanty, zapis/odczyt i współbieżność sprzedaży oraz dwa testy migracyjne SnapshotMigrationRejectsExistingApprovalDataWithoutDeletingOrConvertingIt i SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults. Fixtures używają izolowanego LocalDB, ale odtwarzają stary schemat migracjami, więc nie odpowiadają jeszcze mapowaniom 3B. Nie obchodzono tego przez EnsureCreated ani pomijanie ograniczeń. Brak migracji i brak aktualizacji snapshotu są świadomym zakresem 3B, nie gotowością wdrożeniową.

## 9. Realizacja 3C: persystencja, historia i bezpieczna migracja

Uzupełnienie z 30.11.2026: 3C zaakceptowany i zakomitowany w 8f75ffb. Operator potwierdził późniejsze wykonanie backupu z CHECKSUM i weryfikacją, odtworzenia do osobnej bazy, preflight obu baz, próby migracji, kontroli integralności/liczby rekordów/numeracji, zastosowania obu migracji do roboczej bazy oraz sprawdzenia API i React. Pomocnicza baza migracyjna została przez niego usunięta. Poniższy opis niewykonanych operacji odnosi się do historycznego zadania implementacyjnego 3C. W zadaniu 3D nie weryfikowano tej informacji połączeniem z roboczą bazą.

Stan: przygotowany do odbioru użytkownika, bez commita/push. Baza kodu: b5ac97e15800514787f02544c81343d5801e2f00, master. Specyfikacja 2.2 bez zmian. Pakiety 3D–3F nierozpoczęte, etap 3 nieukończony. Roboczych baz xKsef i CredentialService nie otwierano ani nie modyfikowano. Nie tworzono ich kopii. Migracje wykonano wyłącznie na zweryfikowanych, losowo nazwanych bazach LocalDB testów.

### 9.1. Nowe migracje i schemat

1. `20261129194143_AlignSalesInvoiceState`: jako pierwsza operacja kontrola wstępna starego schematu, następnie jawny backfill statusów, ustawień KSeF i CurrentApprovalId; nowe pola operacji, relacje tenantowe, indeksy i CHECK przygotowane w 3B. Finalny numer nie wymaga już bezwarunkowo numeru KSeF. ActionReasons inicjalizowane pustą tablicą JSON. Żadnych resetów liczników ani zwalniania rezerwacji.
2. `20261129194904_AddSalesInvoiceBusinessHistory`: SalesInvoiceIdentities jako trwała tożsamość dokumentu, SalesInvoiceBusinessEvents i SalesInvoiceHistorySnapshots; historyczne zatwierdzenia i rezerwacje powiązane z tożsamością. Zatwierdzenie ma dodatkowe nullable LiveTenantId/LiveSalesInvoiceId (SET NULL po usunięciu projektu), lecz zachowuje niezmienne historyczne TenantId/SalesInvoiceId. Backfill tworzy wyłącznie techniczne tożsamości i powiązania, bez fikcyjnych zdarzeń lub nowych snapshotów historycznych.

Aktualny AppDbContextModelSnapshot odzwierciedla model; stare migracje i ich pliki Designer pozostają nietknięte. Testy metadanych ponownie wymagają HasPendingModelChanges=false. Złożone FK tenantowe chronią także powiązania zdarzeń ze snapshotami. Lista historii jest stronicowaną projekcją bez JSON; snapshot pobierany na żądanie z dodatkową kontrolą tożsamości payloadu. Indeks listy: tenant, dokument, czas i ID; unikalność zdarzenia: tenant, dokument, revision, rodzaj. Zachowane indeksy numerów i rezerwacji oraz CHECK stanów, numerów, aktorów, JSON i tożsamości snapshotu. Brak triggerów, nowego rejestru idempotencji i nowego blokowania liczników.

### 9.2. Zaakceptowana polityka migracji danych

Jest to jawna polityka migracji zaakceptowana przez użytkownika, **nie potwierdzenie prawnego obowiązku KSeF**. Istniejący tenant otrzymuje DefaultIsKsefRequired=true. Dokument otrzymuje IsKsefRequired=true tylko w poniższych jednoznacznych przypadkach; informacja przeciwna powoduje przerwanie.

| Stary stan i dowody | DocumentStatus | KsefStatus | InvoiceIssueMode | CurrentApprovalId |
|---|---|---|---|---|
| Draft (0), bez zatwierdzeń, numerów i jakiejkolwiek rezerwacji | Draft | null | null | null |
| Approved (1), dokładnie jedno zatwierdzenie zgodne z Revision, brak numerów/rezerwacji i przeciwnej informacji o obowiązku KSeF | Approved | Pending | null | ID zachowanego zatwierdzenia |
| Pozostałe statusy, rozpoczęty/niejednoznaczny proces lub sprzeczne dane | **Przerwanie przed DDL/backfillem** | — | — | — |

Kontrola SalesInvoiceLegacyPreflightV1 identyfikuje TenantId, InvoiceId, LegacyStatus i kod przyczyny. Kody: UnsupportedLegacyStatus, NumberingRequiresReconciliation, IssuanceHistoryRequiresReconciliation, DraftHasApproval, ApprovedRequiresOneApproval, ApprovalRevisionMismatch, ContraryKsefRequirementEvidence. Dotyczy również zwolnionej rezerwacji: ślad wcześniejszej operacji wymaga uzgodnienia, a nie odgadnięcia trybu. Migracja zgłasza SQL 51031, liczbę problemów i do 8 rekordów; narzędzie odczytowe pokazuje pełną listę. Nie loguje JSON, numerów biznesowych, poświadczeń ani connection stringów.

Preflight jest pierwszą operacją Up, w transakcji migracji, z TABLOCKX/HOLDLOCK na starych SalesInvoices. Wymagane jest dodatkowo okno bez zapisujących instancji. Nie pomijać transakcji ani kontroli; wynik wcześniejszego raportu odczytowego nie zastępuje kontroli w migracji. Testy sprawdzają brak nowych kolumn/tabel, niezmienną historię migracji, stare statusy, JSON, numery, stan rezerwacji i licznik po odrzuceniu.

Nie usuwa się danych, także prawdopodobnych danych testowych. Nie wybiera się domyślnego trybu wystawienia, nie usuwa numerów KSeF, nie zwalnia numerów ani nie resetuje liczników. Historyczne JSON zatwierdzeń zachowują oryginalne bajty i wersje; żaden kalkulator ich nie przelicza. Użytkownicy, tenanty, kartoteki, importowane faktury, serie i poświadczenia nie są celem przekształcenia. Aktualizacja nagłówka może zmienić RowVersion: stare formularze/klienci muszą zostać zamknięte.

### 9.3. Historia i snapshoty

Agregat emituje fakty dla istniejących operacji: utworzenia, zatwierdzenia/cofnięcia, lokalnej finalizacji, potwierdzenia wystawienia, edycji OutsideKsef, anulowania i odpowiedniej zmiany trybu. Rodzaj korekty technicznej jest przewidziany w modelu, ale niewdrożony proces nie emituje zdarzeń. Zwykły zapis Draft nie tworzy pełnego snapshotu ani zdarzenia edycji. Nowe fakty są dopisywane przez AppDbContext w tym samym SaveChanges/transakcji co zmiana dokumentu i rezerwacji. Odrzucona operacja nie pozostawia udanego zdarzenia; test obejmuje także wyjątek po zapisie w istniejącej transakcji repozytorium.

Zdarzenie przechowuje czas UTC, revision, wykonawcę i jego historyczną nazwę, rozróżnienie system/użytkownik, inicjatora, nullable OperationId i powiązane obrazy before/after. Nazwa domyślnie pochodzi z UserName; przy braku konta jawny fallback do identyfikatora z flagą NameIsIdentifier. Brak FK do konta, więc historia pozostaje czytelna po jego usunięciu. System wymaga jawnego kontekstu backendowego, nie fikcyjnego konta. Trwała tożsamość dokumentu pozwala zachować historię i zatwierdzenia po fizycznym usunięciu Draft. Usunięcie innych stanów lub dokumentu z aktywną operacją jest blokowane; nie dodano endpointu usuwania.

Snapshot JSON v1 zawiera pełny istniejący SalesInvoiceDraft, stabilne GUID pozycji, zapisane wyniki/wersję kalkulatora, statusy, tryby, numery i kontekst operacji. Liczby dziesiętne są dokładnymi tekstami, bez konwersji przez double. AcceptedWarnings jest nullable: model nie wdrożył jeszcze utrwalania akceptacji ostrzeżeń, nie tworzymy pozornych danych. Odczyt jest ścisły (wersja, wymagane pola, nieznane pola, tożsamość i liczby); błędny JSON nie jest zastępowany domyślnym stanem. Zachowano osobny reader dawnych formatów zatwierdzeń. Snapshoty są niezmienne, nieskompresowane i mogą być współdzielone przy identycznym JSON. Brak łańcucha kryptograficznego. Niezmienność egzekwuje model i SaveChanges; nie jest to zabezpieczenie przed administratorem wykonującym surowy SQL.

SalesInvoiceSnapshotComparison porównuje obrazy przy odczycie, bez przeliczeń; pozycje wiąże po GUID i rozróżnia dodanie, usunięcie, przestawienie i edycję danych/wyników. Brak interfejsu React. Wewnętrzny snapshot nie jest kontraktem XML/PDF.

XML/UPO/GZip **nie zaimplementowano w 3C**: mapa decyzji §7 przypisuje konkretne magazyny artefaktów i kompresję do etapów 10/11, w szczególności XML/UPO do 11. Zachowano tę granicę zgodnie z §9 zlecenia 3C. Nie zmieniono przechowywania importowanych XML. Przyszłe testy mają potwierdzić odtworzenie identycznych bajtów i wymagane hashe.

### 9.4. Kontrola uruchamiania

API przed dev seeding i uruchomieniem hostowanych usług wywołuje VerifyDatabaseMigrationsAsync. Porównuje znane i zastosowane ID migracji; brakujące, nieznane lub nieczytelne dane historii przerywają start z diagnostyką, bez automatycznej migracji/rollbacku. Nie wykrywa to wszystkich ręcznych zmian schematu SQL. Migracje testowe wykonuje fixture, deweloperskie i produkcyjne — osobny kontrolowany proces operatora. Nie uruchamiano API przeciwko roboczej bazie.

### 9.5. Weryfikacja 3C

Końcowy przebieg: 2044 testów jednostkowych/modelowych (2033 Domain/Application, 11 metadanych EF), 101 wcześniej odroczonych przypadków i 26 nowych SQL; wszystkie zaliczone, zero niepowodzeń i pominięć runnera. Łącznie 2171. Czas końcowych przebiegów według TRX: unit/model 4,23 s; SQL (101 + 26 łącznie) 52,84 s. Filtr 101 przypadków z §8 pozostał bez zmian; nie zmniejszono zakresu. Nowe 26 obejmuje 15 testów migracyjnych/startowych i 11 testów historii/finalizacji. Wszystkie SQL wykonane na zweryfikowanych bazach LocalDB xKsef_Tests_<GUID>, z mockami transportu i danych. Sandbox nie umożliwiał startu LocalDB; wykonanie poza nim zachowało te same izolowane fixtures, bez użycia roboczej bazy.

Naprawiono wykryte w trakcie weryfikacji błędy składania SQL preflight i guardów Down. Istniejące testy dostosowano do rzeczywistego modelu: zgodny snapshot EF, odczyt dawnych kolumn bez nowych właściwości, najnowsze ID migracji, realne zatwierdzenie zamiast surowej zmiany statusu oraz wersja wiersza po rezerwacji. Sprzątanie fixture usuwa wyłącznie dane własnych tenantów w zweryfikowanej bazie testowej, w kolejności uwzględniającej zachowywaną historię; nie czyści finalnych numerów przez obejście CHECK. Nie osłabiono ograniczeń produkcyjnych ani nie oznaczono nieudanych przebiegów jako udanych.

Końcowa kompilacja całego xKsef.slnx: powodzenie, 0 błędów, 2 ostrzeżenia NU1510, 56,61 s. Wcześniejszy przebieg (2 min 45,52 s) raportował łącznie 5 dotychczasowych ostrzeżeń: dodatkowo CS8765, CS8602 i xUnit2031 w niezmienionych obszarach. Runner zgłasza także brak VSTEST_ARTIFACTS_DIRECTORY i użycie prywatnego katalogu tymczasowego; nie zmieniano pakietów. Frontendu, Playwright, live GUS/KSeF i pełnej regresji 3F nie uruchamiano. Nie traktować tych wyników jako potwierdzenia prawnego/FA(3), wydajności produkcyjnej ani gotowości całego etapu 3.

Polecenia (logi/TRX poza repozytorium, w katalogu tymczasowym użytkownika):

```powershell
dotnet build xKsef.slnx --no-restore --nologo -m:1 -nr:false -v:minimal
# SQL: filtr 101 przypadków z §8 połączony przez | z dwoma filtrami poniżej:
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --filter '(FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.SalesInvoice|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.InvoiceNumber|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.FourVat|FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoiceSnapshotModelTests|FullyQualifiedName~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoicePersistenceMigrationTests|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoiceBusinessHistoryTests'
# Unit/model: wszystkie Domain i Application oraz metadane EF bez dwóch grup migracyjnych:
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --filter '(FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoice&FullyQualifiedName!~SalesInvoiceSnapshotModelTests&FullyQualifiedName!~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)|FullyQualifiedName~xKsef.Tests.Infrastructure.InvoiceNumberingModelTests|FullyQualifiedName~xKsef.Tests.Domain|FullyQualifiedName~xKsef.Tests.Application'
```

### 9.6. Instrukcja przyszłej migracji roboczej — NIE wykonana w tym zadaniu

1. Oddzielnie uzgodnić okno wdrożenia, uprawnienia operatora i cel. Zatrzymać API, workerów oraz inne procesy zapisujące. Zamknąć klientów z nieaktualnym RowVersion. Zweryfikować serwer, nazwę bazy i aktualną historię migracji; procedura zakłada wersję 20261128162009_AddSalesInvoiceSettlement. Przy starszej/nieznanej wersji zatrzymać się i przeanalizować wcześniejsze migracje, zwłaszcza ich istniejące guardy zatwierdzeń.
2. Operator wykonuje pełną kopię zapasową właściwej bazy i weryfikuje możliwość jej odtworzenia w oddzielnym środowisku. Zachować bezpiecznie raport bazowy liczby rekordów, migracji, numerów/liczników i oryginalnych snapshotów. To wymaganie przyszłej operacji; w tym zadaniu nie wykonano backupu roboczej bazy.
3. W odrębnej sesji operator ustawia XKSEF_MIGRATION_CONNECTION ze wskazaniem konkretnego serwera/bazy (preferowane uwierzytelnienie Windows). Nie umieszczać sekretów w repozytorium, logach ani historii poleceń. Narzędzie nie ładuje connection stringu aplikacji ani nie wybiera bazy domyślnie. Odczytowa kontrola sprawdza zgodność argumentów z connection stringiem i DB_NAME(); nie wykonuje migracji ani domyślnej ścieżki generatora certyfikatu DevelopmentTools:

```powershell
dotnet run --project xKsef.DevelopmentTools --no-build -- --sales-invoice-preflight '<serwer>' '<baza>'
```

Kod 0: bez wykrytych problemów; 1: lista identyfikatorów/statusów/przyczyn do ręcznego uzgodnienia; 2: niezgodny cel, schemat lub błąd połączenia/odczytu. Nie usuwać problematycznych dokumentów automatycznie. Pełny raport zawiera tylko identyfikatory i powody, lecz nadal powinien być dostępny jedynie operatorowi.

4. Na odtworzonej kopii powtórzyć preflight, przetestować aktualizację i porównać zachowanie danych. Wygenerować i przejrzeć skrypt migracji; nie usuwać guardów ani transakcji. Poniższe komendy są instrukcją przyszłego operatora, **nie zostały uruchomione na roboczej bazie**. Jawne --connection jest konieczne, ponieważ fabryka design-time Infrastructure ma zastępczy adres offline.invalid:

```powershell
dotnet ef migrations script 20261128162009_AddSalesInvoiceSettlement 20261129194904_AddSalesInvoiceBusinessHistory --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build --output '<plik-do-przeglądu.sql>'
dotnet ef database update 20261129194904_AddSalesInvoiceBusinessHistory --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build --connection "$env:XKSEF_MIGRATION_CONNECTION"
```

Nie wykonywać ręcznego SQL czyszczącego dane. Up nie zawiera usuwania dokumentów lub resetów; zmienia schemat i uzupełnia jednoznaczne dane. Błąd 51031 przerywa przed zmianą schematu i danych. Nie uruchamiać ponownie bez zrozumienia przyczyny; nie odgadywać trybu ani obowiązku na podstawie samej nazwy danych testowych.

5. Po sukcesie sprawdzić dokładne ID migracji, brak missing/unknown, zgodność schematu i integralność relacji, porównać raport bazowy, niezmienność JSON, numerów i liczników. Dopiero wtedy uruchomić wersję API z odpowiadającym modelem; kontrola startu jest dodatkowym zabezpieczeniem. Zasady seeding deweloperskiego wymagają kontroli przed użyciem na środowisku roboczym.
6. W razie błędu nie uruchamiać automatycznego Down ani nie usuwać wpisów historii EF. Zweryfikować rollback transakcji i historię migracji; zachować diagnostykę bez sekretów. Migracje są osobnymi transakcyjnymi krokami: jeżeli pierwszy zakończył się sukcesem, a drugi nie, pierwszy może pozostać zastosowany. API nadal odmówi startu. Usunąć przyczynę w kontrolowanym procesie lub użyć zweryfikowanej kopii, zabezpieczając dane powstałe po backupie.

Down drugiej migracji odmawia przy istniejących zdarzeniach/snapshotach (51033), aby nie usuwać dowodów biznesowych. Down pierwszej odmawia danych, których stary schemat nie reprezentuje (51032), w tym nowych statusów/operacji, IsKsefRequired=false, odmiennego ustawienia tenanta lub wielokrotnych zatwierdzeń. Test pustej bazy potwierdza Up → Down do poprzedniej wersji → Up; nie dowodzi pełnej odwracalności bazy z nowymi danymi. Przy nieodwracalnych zmianach wymagane jest kontrolowane odtworzenie backupu z analizą danych po jego wykonaniu, a nie wymuszanie Down. Nie wdrożono automatycznego rollbacku.

### 9.7. Punkt rozpoczęcia 3D i pozostałe ograniczenia — zapis historyczny

Aktualizacja: zlecony następnie pakiet 3D opisuje §10; poniższy zapis określał granice na zakończenie 3C.

Po odbiorze 3C można osobno zlecić 3D: trwały rejestr operacji/idempotencji, normalizacja i hash payloadu, replay z bieżącymi prawami, scenariusze restartu/wielu instancji, pełna współbieżność. Nie dodano tych funkcji w 3C. Uprawnienia i kompletne API należą do 3E, pełna regresja do 3F. Retencja historii przy przyszłym usuwaniu całego tenanta, prawne reguły wystawiania oraz szczegóły przyszłych formatów/artefaktów wymagają weryfikacji przed odpowiednim procesem. Akceptacja polityki true w migracji nie zamyka bramek prawnych.

## 10. Realizacja 3D: rejestr operacji, idempotencja i współbieżność

Baza prac: master, 8f75ffb00a996a0c6be3a1718e8673d178bcd001, początkowo czysty git status. 3A–3C zaakceptowane. Migracja 3C do roboczej bazy została potwierdzona przez operatora (szczegóły uzupełnienia §9); nie przeprowadzano jej ponownie. 3D po poprawkach audytu, oczekuje odbioru, 3E nie rozpoczęto. Bez commita/push, bez operacji na roboczych bazach xKsef i xKsefCredentials, bez odczytywania lub usuwania istniejących baz testowych, bez KSeF/GUS.

### 10.1. Zaimplementowany rejestr i normalizacja

SalesInvoiceOperation przechowuje TenantId + OperationId jako złożony PK, rodzaj Create/Approve/Unapprove/OnlineIssuance, techniczne InvoiceId, inicjatora i jego historyczną nazwę, status InProgress/Succeeded/Failed, czasy UTC, HashVersion, binary(32) SHA-256 oraz zwięzły wynik. Wynik obejmuje kod, referencję do trwałej tożsamości dokumentu/rezerwacji, revision, binary(8) wersję, statusy i numery właściwe dla operacji. Własny RowVersion chroni aktualizację rejestru. Bez pełnych requestów/response'ów, JWT, poświadczeń i automatycznej retencji. Zakończony wynik oraz tożsamość i hash są niezmienne; SaveChanges blokuje ich modyfikację i usuwanie wpisów.

InvoiceId oznacza także cel nieudanej próby utworzenia, zanim istnieje dokument. Nullable ResultInvoiceId jest zweryfikowanym FK (TenantId, InvoiceId) do SalesInvoiceIdentities, nie do usuwalnego projektu. Rezerwacja ma własny tenantowy FK; TenantId ma FK do Tenants. CHECK pilnują rodzaju, statusu/czasów i kompletności wyniku, a także zakresów ResultKsefStatus oraz ResultIssueMode (null lub 0–5). Indeksy odpowiadają odczytowi klucza, dokumentu i powiązań. Rejestr pozostaje po usunięciu Draft.

SalesInvoiceOperationHash stosuje kontrakt sales-invoice/v1 i SHA-256: rodzaj, GUID dokumentu, oczekiwany RowVersion oraz jawne parametry biznesowe. Wejściem są dane domenowe, nie arbitralny HTTP request. Normalizacja v1 korzysta z jawnej, zamrożonej projekcji SalesInvoiceOperationV1, bez domenowego Normalize(), automatycznego podnoszenia ModelVersion i serializacji bieżącego modelu. Waluta jest przycinana i zamieniana na wielkie litery zgodnie z walidacją; null pozostaje null. Zmieniony ModelVersion, błędne/null kolekcje i wartości domyślne nie są maskowane. Właściwości obiektów JSON sortowane ordinalnie, tablice pozostają w kolejności biznesowej. Liczby decimal i BigInteger są kanonizowane dokładnie, bez double, z usunięciem nieistotnej skali/wykładnika; tekst nie jest zgadywany jako liczba ani automatycznie przycinany. Null i różne dane pozostają rozróżnialne. Duplikaty nazw pól odrzucane. Globalna konfiguracja serializacji nie została zmieniona. Przyszła zmiana kontraktu hash wymaga nowej wersji i zachowania semantyki v1; obecny kod nie przepisuje dawnych hashy.

### 10.2. Wykonanie, replay i atomowość

ISalesInvoiceOperations/SalesInvoiceOperations integruje koordynator z istniejącymi przypadkami tworzenia, zatwierdzania i cofania zatwierdzenia. Używa istniejącego SalesInvoiceService i repozytorium; nie powiela walidatorów ani kalkulatora. Tworzenie przyjmuje ustalony GUID dokumentu w warstwie Application. Aktualizacja istniejącego Draft nadal korzysta z RowVersion, bez rejestru każdego zapisu. Rejestr jest też wymagany przez istniejący InvoiceNumberingService przy rezerwacji online; nie ma produkcyjnej ścieżki rezerwacji z pominięciem koordynatora.

SQL sp_getapplock z właścicielem Transaction serializuje parę tenant–OperationId. Przy aktywnej niezatwierdzonej transakcji po ograniczonym oczekiwaniu zwracana jest informacja InProgress, bez brudnego odczytu i bez ponownego wykonania. Pełne porównanie payloadu jest możliwe po zatwierdzeniu wpisu; w trakcie niezakończonej transakcji nie deklarujemy zgodności jego hashy. Po uzyskaniu klucza sprawdzany jest utrwalony hash/wersja/rodzaj/dokument: inny payload powoduje OperationKeyReused, ten sam zwraca oryginalny wynik i bieżący dokument. Replay nie wymaga zgodności dawnego RowVersion z bieżącym: nie wykonuje skutków; nowa operacja sprawdza aktualną wersję i reguły domeny. Nie przywraca usuniętego Draft, a nowy klucz nie pozwala ponownie wykorzystać jego zachowanej tożsamości.

Wspólna SalesInvoiceWriteLocks uzyskuje transakcyjny applock dokumentu, następnie UPDLOCK/ROWLOCK nagłówka przed jakimkolwiek DML dzieci. Dotyczy także zwykłego zapisu Draft (przed przesunięciem ordinali), cofnięcia, numeracji i bezpośredniego SaveChanges/usunięcia agregatu; SaveChanges obejmuje blokadami także zmienione dzieci. Przy braku zewnętrznej transakcji zapis agregatu otwiera własną. Brak HOLDLOCK na nieistniejącym nagłówku pozwala uniknąć blokady zakresu niezależnych nowych dokumentów. Hierarchię i dowody po audycie opisuje §10.7. RowVersion pozostaje ostateczną kontrolą, również wobec dotychczasowych ścieżek edycji. Istniejące repozytoria dołączają do transakcji koordynatora, jeśli jest aktywna; samodzielnie nadal tworzą i zatwierdzają własną. Dokument, dzieci, historia i wynik lokalnej operacji zatwierdzane są wspólnie. Zdarzenia historii istniejących operacji otrzymują OperationId z jawnego kontekstu backendowego.

Savepoint poprzedza lokalne skutki. Rozpoznana odmowa biznesowa cofa skutki do savepointu i utrwala wyłącznie bezpieczny kod Failed (np. InvoiceConflict/ValidationFailed/InvoiceUnavailable), bez pełnej odpowiedzi walidacyjnej. Zakończona odmowa jest replayowana; świadoma poprawiona operacja wymaga nowego klucza. Nieoczekiwany błąd lub konflikt techniczny cofa całą transakcję, więc retry tego samego klucza nie dubluje zatwierdzonych efektów. Połączenie przerwane po commit rozstrzyga się przez retry i odczyt rejestru. Brak blokad procesu jako gwarancji poprawności. Delegate koordynatora obejmuje wyłącznie lokalne dane: nie wolno wykonywać w nim HTTP KSeF/GUS ani innych zewnętrznych efektów.

### 10.3. Numeracja i operacje trwające

Rezerwacja zachowuje ten sam biznesowy OperationId w rejestrze i InvoiceNumberReservations. Zapis początku online i rezerwacji jest atomowy; operacja pozostaje InProgress. MarkUncertain zachowuje trwałą rezerwację i blokady. Potwierdzona finalizacja/zwolnienie uzupełnia wynik operacji w tej samej lokalnej transakcji co dokument i historia, po uzyskaniu aktualnego RowVersion. Numer KSeF nie jest zgadywany. Istniejące źródło wyniku jest wyłącznie lokalnym kontraktem; rzeczywiste wysyłanie i uzgadnianie wyniku są nadal w etapach 13–15.

Blokada alokacji ma klucz tenant–seria–okres, odpowiadający rzeczywistemu licznikowi (okres 0 dla braku resetu). Różne typy korzystające z tej samej serii dzielą licznik. Nierozstrzygnięta rezerwacja Blocked wstrzymuje dalszą alokację tego licznika, ale nie niezależnych liczników. Cofnięcie zatwierdzenia i operacje numeracji wspólnie blokują nagłówek dokumentu. Odczyt konfiguracji serii utrzymuje blokadę współdzieloną; zmiana administracyjna uzyskuje wyłączną przed sprawdzeniem HasCounters, aby pierwsza rezerwacja nie ścigała się ze zmianą resetu/dezaktywacją. Nie zmieniano formatu, resetów ani wartości istniejących liczników.

Dla rezerwacji sprzed rejestru 3D migracja nie wymyśla hashy, inicjatorów ani historii. Próba użycia takiego OperationId jako nowej operacji jest blokowana kodem LegacyReservationKeyRequiresReconciliation. Istniejąca rezerwacja/numer pozostają zachowane, a jej wiarygodne rozstrzygnięcie nadal działa. Uzgodnienie takich kluczy wymaga analizy konkretnych danych, nie automatycznego usuwania lub rekonstrukcji fikcyjnego requestu.

### 10.4. Prawa i granice 3E / dalszych etapów

Przed odczytem klucza oraz po oczekiwaniu na blokadę wykonywana jest aktualna autoryzacja. Replay ponownie sprawdza prawa przed zwróceniem danych. Fasada Application sprawdza aktywne członkostwo tenanta; zatwierdzanie, cofanie i numeracja korzystają z obecnego TenantPermissionService. Zakres tenantowy jest częścią wszystkich odczytów i blokad. Brak dostępu jest odrzucany przed lookupem operacji. Obecny model pozwala członkom czytać/tworzyć projekty; niezależne uprawnienia i nadpisania Inherit/Allow/Deny pozostają w 3E.

**Nie zmieniono istniejących DTO i tras HTTP.** Obecne endpointy tworzenia/zatwierdzania nadal nie przyjmują OperationId; nie przedstawiać ich jako już idempotentnych. Gotowe i przetestowane komendy Application wymagają podłączenia do docelowych kontraktów i odpowiedzi HTTP w 3E (409 konflikt, informacja o trwaniu, original/current, prawa). Nie dodano endpointów usuwania, kopiowania ani wystawiania. Kopiowanie, anulowanie, zmiana serii z dokumentem zastępczym, kolejka i automaty pozostają we właściwych późniejszych etapach. OperationId identyfikuje operację biznesową; AttemptId dla prób zewnętrznych nie został zastąpiony tym identyfikatorem ani przedwcześnie wdrożony.

Nie tworzono lease formularza, nowego systemu uprawnień, generatorów, rzeczywistego wystawiania, kolejki ani mechanizmu automatycznej rekoncyliacji niepewnego wyniku. Nie zapewniono produkcyjnych pomiarów wydajności ani kompletnej retencji po zamknięciu tenanta. Zakończenie 3D nie oznacza ukończenia etapu 3.

### 10.5. Migracja i wdrożenie

Nowa migracja: 20261130064905_AddSalesInvoiceOperations, z odpowiadającym Designer i aktualnym AppDbContextModelSnapshot. Historyczne migracje 3C i wcześniejsze pozostają bez zmian. Up dodaje pusty rejestr, FK/CHECK/indeksy, bez przekształcania istniejących numerów i bez fikcyjnych operacji. Down dozwolony wyłącznie dla pustego rejestru; przy danych przerywa błędem 51034, aby nie zniszczyć idempotencji i historii wyniku.

Migracja robocza 3D **nie została wykonana**. Według operatora obecna baza kończy się na 20261129194904_AddSalesInvoiceBusinessHistory. Nowy build wymaga nowej migracji; kontrola API odmówi startu do czasu kontrolowanego wdrożenia. Przyszły operator weryfikuje cel i historię, zatrzymuje piszące procesy, wykonuje i weryfikuje backup, testuje na odtworzonej kopii oraz przegląda skrypt. Polecenia wyłącznie jako instrukcja, nie wykonane na roboczej bazie:

```powershell
dotnet ef migrations script 20261129194904_AddSalesInvoiceBusinessHistory 20261130064905_AddSalesInvoiceOperations --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build --output '<plik-do-przeglądu.sql>'
dotnet ef database update 20261130064905_AddSalesInvoiceOperations --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build --connection "$env:XKSEF_MIGRATION_CONNECTION"
```

Po wdrożeniu sprawdzić historię migracji, integralność FK/CHECK, zachowanie wcześniejszych danych/numerów/liczników oraz start odpowiadającej wersji API. Przy błędzie nie usuwać wpisów rejestru/historii EF; Down nie jest ogólnym rollbackiem bazy zawierającej operacje. Wymagany kontrolowany restore z zabezpieczeniem danych powstałych po backupie.

### 10.6. Weryfikacja i odbiór

Historyczny wynik pierwotnej implementacji, przed audytem P1–P3: 2048 Domain/Application (w tym 15 nowych testów hasha/modelu operacji) + 11 metadanych EF = 2059 jednostkowych/modelowych; SQL: 101 wcześniejszych przypadków z 3B + 26 z 3C + 19 nowych 3D (16 scenariuszy operacji/numeracji i 3 migracji/SQL) = 146. Łącznie 2205 zaliczonych, 0 nieudanych i 0 pominiętych runnera. Czas końcowych przebiegów TRX: unit/model 4,13 s, SQL 68,07 s. Zestaw 101 przypadków nie został zmniejszony. EF has-pending-model-changes potwierdził brak różnic. Końcowy build całego rozwiązania: 0 błędów, 2 dotychczasowe NU1510, 2,54 s (przyrostowy); poprzedni przebieg po przebudowie zmienionych plików również przeszedł. Testy obejmują realny SQL Server LocalDB, współbieżne zadania z niezależnymi DbContext/instancjami koordynatora, replay w nowym procesie systemowym po zatrzymaniu pierwotnego hosta API, utratę członkostwa/roli, usunięcie Draft, różne/same klucze, atomowość, MARS, numerację i migrację z 3C. Nowy xKsef.Tests.OperationReplayProbe jest wyłącznie wykonywalnym narzędziem testu procesu, budowanym przez ProjectReference z ReferenceOutputAssembly=false; nie rejestruje usług aplikacyjnych i nie ładuje konfiguracji roboczej. Akceptuje jedynie nazwę bazy xKsef_Tests_<GUID> na stałym LocalDB, sprawdza DB_NAME/IsLocalDB, nie wykonuje CREATE/DROP/migracji i nie korzysta z usług zewnętrznych.

Fixtures tworzą świeże bazy o losowych nazwach i weryfikują cel przed mutacją. Usuwają wyłącznie bazy utworzone w tym przebiegu; nie enumerują ani nie usuwają wcześniej istniejących baz testowych. Sprzątanie własnych tenantów w bazie fixture uwzględnia FK rejestru. Pakiety NuGet nie zostały zmienione; nowy projekt pomocniczy przywrócono z lokalnego cache z wyłączonym audytem sieciowym. Frontend/Playwright i pełna regresja pozostają w 3F. 3E można rozpocząć dopiero po odbiorze 3D i osobnym zleceniu.

W toku weryfikacji naprawiono deadlock równoległych zatwierdzeń i odczyt kompleksowej konfiguracji serii przez FromSql; blokadę serii pobiera teraz projekcja skalarna, a konfigurację zwykłe EF. Zachowano ukrywanie niedostępnego dokumentu przez KeyNotFoundException. Istniejący test numeracji używa teraz odrębnych kluczy dla celowo zmienionych błędnych żądań: terminalne odmowy są trwale replayowane, więc nie wolno nadawać ich kluczowi nowego znaczenia. Test 3C guardu Down działa na wersji schematu 3C (późniejsze migracje mają osobne kroki Down). Zaktualizowano asercję najnowszej migracji, fixture cleanup, testową jednostkę pracy z wstrzykiwaną awarią oraz fake repozytorium o nowe metody blokady/rozstrzygnięcia. Nie usunięto asercji bezpieczeństwa ani testów.

Ostrzeżenia obserwowane podczas wcześniejszych przebiegów: istniejące CS8765 i CS8602 w integracji/wizualizacji KSeF, CA1416 dla DPAPI w CredentialService i xUnit2031 w manualnych testach GUS. Nowe ostrzeżenia xUnit2031 w dodanych testach poprawiono. Dwa przejściowe MSB3026 wynikały z nałożenia kontroli EF na kopiowanie assembly podczas builda; kopie ponowiono, a finalny build po zakończeniu kontroli nie ma tych ostrzeżeń. Runner zgłasza brak VSTEST_ARTIFACTS_DIRECTORY i prywatny katalog tymczasowy; nie aktualizowano SDK/pakietów. Niepowodzenia pośrednich przebiegów zostały zdiagnozowane i poprawione; wyżej podano wyłącznie faktyczny końcowy wynik. git diff --check: powodzenie; nowe pliki bez trailing whitespace; przegląd dodanych linii/nowych plików nie wykrył literalnych sekretów ani kluczy prywatnych.

Wykonane polecenia końcowe (logi/TRX w prywatnym $env:TEMP/xksef-3d-tests, poza repozytorium):

```powershell
dotnet build xKsef.slnx --no-restore --nologo -m:1 -nr:false -v:minimal
dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --filter '(FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoice&FullyQualifiedName!~SalesInvoiceSnapshotModelTests&FullyQualifiedName!~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)|FullyQualifiedName~xKsef.Tests.Infrastructure.InvoiceNumberingModelTests|FullyQualifiedName~xKsef.Tests.Domain|FullyQualifiedName~xKsef.Tests.Application' --logger 'trx;LogFileName=3d-unit.trx' --results-directory "$env:TEMP/xksef-3d-tests"
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --filter '(FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.SalesInvoice|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.InvoiceNumber|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.FourVat|FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoiceSnapshotModelTests|FullyQualifiedName~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoicePersistenceMigrationTests|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoiceBusinessHistoryTests|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoiceOperationMigrationTests' --logger 'trx;LogFileName=3d-sql.trx' --results-directory "$env:TEMP/xksef-3d-tests"
```

### 10.7. Poprawki po audycie technicznym P1–P3 — 30.11.2026

Pierwotna implementacja uzyskała rekomendację C i nie została odebrana. Poniższy opis zastępuje wcześniejsze twierdzenia o gotowości, normalizacji domenowej i kompletności testów awarii. Zachowano specyfikację 2.2 oraz granice 3E; nie zmieniono roboczych baz. Poprawiono wyłącznie nową, jeszcze niewdrożoną migrację 3D, jej Designer i aktualny snapshot.

#### Hierarchia blokad P1

Obowiązuje kolejność: (1) applock tenant–OperationId, jeżeli ścieżka rozpoczyna operację rejestrowaną; (2) applock tenant–InvoiceId; (3) UPDLOCK/ROWLOCK nagłówka; (4) współdzielona konfiguracja serii, jeśli potrzebna; (5) applock tenant–seria–okres licznika; (6) modyfikacje licznika/rezerwacji i agregatu/dzieci; (7) historia/snapshoty i wynik operacji przed wspólnym COMMIT. Nie wszystkie ścieżki potrzebują wszystkich poziomów. Blokada U nagłówka jest utrzymywana przed pierwszym zapisem dzieci; kolejność fizycznych INSERT/UPDATE/DELETE ustalana przez EF nie pozwala innemu piszącemu wejść pomiędzy te kroki. Zwykłe odczyty READ COMMITTED nie przechowują blokad S między poleceniami jako dodatkowego poziomu hierarchii. Ograniczenia FK/unikalności pozostają aktywne.

| Ścieżka | Kolejność i persystencja |
|---|---|
| Create | Opcjonalny klucz operacji → dokument → próba blokady nagłówka → tożsamość, agregat, dzieci, historia → wynik; brak HOLDLOCK zakresu pustego nagłówka, a tożsamość chronią applock i klucze SQL |
| Zwykły zapis Draft / przeliczenie | Dokument → nagłówek U → przesunięcie ordinali Participants → Lines → zapis agregatu; kontrola RowVersion i rollback obejmują także staging |
| Usunięcie Draft | SaveChanges rozpoczyna/dołącza transakcję → dokument → nagłówek U → odpięcie zachowywanych zatwierdzeń i usunięcie agregatu/dzieci; tożsamość i historia pozostają; stale RowVersion odrzuca usunięcie |
| Approve / Unapprove | Opcjonalny klucz operacji → dokument → nagłówek U → sprawdzenie wersji/rezerwacji → zatwierdzenie lub cofnięcie, snapshot i historia → wynik w tej samej transakcji |
| Reserve online | Klucz operacji → dokument/nagłówek → S/HOLDLOCK serii → licznik → odczyty rezerwacji, aktualizacja licznika i utworzenie rezerwacji → dokument/historia/rejestr |
| MarkUncertain / Resolve | Dokument/nagłówek → odczyt rezerwacji → licznik → dokument/rezerwacja/historia → uzupełnienie wyniku operacji; brak nowego applock OperationId po blokadzie dokumentu |
| Administracja serii | Istniejący tenant U dla przestrzeni nazw/defaultów → X/HOLDLOCK serii przed HasCounters → odczyt liczników → konfiguracja/historia/defaulty; nie pozyskuje dokumentu ani applock licznika |
| Replay | Applock klucza → odczyt wersji/hash/wyniku → aktualny odczyt dokumentu i uprawnień; bez wykonywania skutków i bez konwersji blokady rejestru na zapis |

SalesInvoiceWriteLocks jest wspólnym punktem wejścia. AppDbContext.SaveChanges obejmuje ochroną także bezpośrednie usunięcie oraz zmienione dzieci; przy własnej transakcji blokuje dokumenty w porządku TenantId/InvoiceId. Repozytoria blokują dokument przed wcześniejszym DML stagingu lub odczytami numeracji; ponowne pozyskanie posiadanej blokady jest transakcyjnie reentrantne. Aktualne operacje biznesowe dotyczą jednego dokumentu. Ewentualna przyszła operacja wielu dokumentów musi uzyskać wszystkie ich blokady w tym porządku przed przejściem do serii/licznika. Administracyjna blokada tenanta nie została rozszerzona na zapisy faktur ani numerowanie. Nie ma automatycznego retry po deadlocku.

SQL 1205, 1222 i timeout polecenia są w koordynatorze traktowane jako konflikt techniczny, nie trwała odmowa biznesowa. Transakcja jest wycofywana, a ten sam klucz może zostać ponowiony. Serwis numeracji analogicznie wyłącza ConcurrencyConflict z trwałych Failed. Timeout applock dokumentu zwraca InvoiceOperationInProgress, licznika — ConcurrencyConflict. SqlClient potrafi zgłosić anulowanie sp_getapplock jako SqlException; przy anulowanym tokenie helper przekłada je na OperationCanceledException. Docelowe mapowanie odpowiedzi HTTP pozostaje w 3E.

#### Normalizacja P2 i wersjonowanie P3

SalesInvoiceOperationV1 jawnie wymienia pola Draft i wszystkich zagnieżdżonych struktur, w tym płatności, rozliczeń, kwalifikacji, stron, uczestników, pozycji i kursów. Nie używa domenowego Normalize(), konstrukcji domyślnego modelu, atrybutów/konwerterów JSON ani automatycznej serializacji typu domenowego. Zmiana modelu nie dodaje pola do kontraktu v1. Rodzaje Approve/Unapprove mają jawne Revision; OnlineIssuance — ApprovalId oraz Retry(Cause, DateRevalidated, NumberConflictResolved). Wspólna otoczka zawiera wersję algorytmu, rodzaj, InvoiceId oraz oczekiwane osiem bajtów RowVersion w Base64. TenantId/OperationId określają klucz rejestru; inicjator jest metadanymi objętymi aktualną autoryzacją, nie polem payloadu.

ModelVersion zachowuje surową wartość: 0 nie staje się 2. Null, pusty tekst, pusta kolekcja, brak/domyślny GUID i kolejność elementów pozostają rozróżnione. Currency jest jedynym przycinanym/uppercased tekstem zgodnie z walidacją; null nie jest zastępowany pustym stringiem. Niekompletne struktury, także Participants=null, otrzymują hash bez wywołania Normalize; istniejąca walidacja Application może zapisać kontrolowaną odmowę Failed. Korekta danych z tym samym kluczem zwraca OperationKeyReused, a nie replay poprzedniej odmowy; identyczne błędne dane mogą być replayowane. Nie poluzowano walidacji biznesowej. Decimal/BigInteger zapisuje się dokładnie bez double; skala nie zmienia wartości numerycznej. Klucze obiektów są sortowane ordinalnie, tablice zachowują kolejność. Jawne JsonElement ma własną kanonizację i odrzuca powtórzone klucze; dowolne nowe obiekty CLR nie są automatycznie serializowane do v1.

Compute rozdziela implementacje po literalnej nazwie wersji. Nowy wpis używa aktualnej Version; replay najpierw odczytuje HashVersion wpisu i przekazuje ją do dispatchera. ComputeV1 używa własnego literalnego identyfikatora, nie przyszłej aktualnej wersji. Nieobsługiwana wersja daje UnsupportedHashVersion bez wykonania działania i zmiany wyniku. Dodanie kolejnej wersji wymaga osobnej projekcji/algorytmu i gałęzi dispatchera, zmiany aktualnej Version oraz zachowania całej implementacji i wektorów v1. Nie dodano fikcyjnej v2 ani migracji błędnych hashy: 3D nie było wdrożone.

SalesInvoiceOperationHashTests zawiera pięć literalnych SHA-256: Approve, Unapprove, OnlineIssuance oraz dwa Draft (w tym dokładny BigInteger większy od decimal i ceny/ilości o różnej precyzji). Oczekiwane skróty przygotowano niezależnie przez Node crypto na jawnie określonym, posortowanym JSON; test nie oblicza oczekiwań przez badaną implementację. Wektory, jawna projekcja i odrzucenie obiektu CLR z dodatkowym polem chronią kontrakt przed niezamierzonym rozszerzeniem/serializacją modelu. Nie testowano nieistniejącej produkcyjnej wersji v2; sprawdzono jawny wybór v1 i odmowę nieznanej wersji, również przy istniejącym wpisie SQL.

#### Testy awarii, współbieżności i migracji

SalesInvoiceOperationAuditTests wykorzystuje niezależne DbContext, kontrolowane zatrzymanie stagingu zwykłego Draft i konkurencyjne approve/delete/save. Sprawdza też, że zablokowany dokument nie zatrzymuje tworzenia i aktualizacji innych dokumentów tego samego tenanta. Testy numeracji zachowują równoległość niezależnych liczników, wyścig pierwszej alokacji z resetem serii i rezerwacji z cofnięciem zatwierdzenia. Dodatkowo wykonywane są prawdziwe timeouty applock dokumentu i licznika, anulowanie oczekiwania, SQL LOCK_TIMEOUT=300 (1222) na nagłówku oraz celowo wywołany rzeczywisty deadlock z SQL 1205. Ten ostatni wprowadza odwrócony raw SQL wyłącznie w teście: sprawdza obsługę błędu, nie usprawiedliwia odwróconej kolejności w aplikacji.

Rozszerzony OperationReplayProbe jest osobnym procesem systemowym. Test zabija go przez Process.Kill po zapisie dokumentu/historii wewnątrz niezatwierdzonej lokalnej transakcji, a potem ponawia ten sam klucz. Drugi wariant zabija proces po skutecznym COMMIT przed dostarczeniem odpowiedzi; retry czyta zapisany wynik. Po obu wariantach pozostają jeden dokument, jedno zdarzenie utworzenia i spójny zakończony rejestr. To rzeczywiste przerwanie procesu, bez graceful shutdown. Osobne interceptory symulują IOException przed COMMIT i po faktycznym COMMIT; oba warianty rozstrzyga retry. Nie są one dowodem rzeczywistego zerwania sieci w dokładnym momencie COMMIT ani awarii SQL Server/hosta. Istniejące testy savepointu i MARS pozostają zachowane.

Nowe CHECK dopuszczają ResultKsefStatus=null/0–5 i ResultIssueMode=null/0–5. Testy SQL odrzucają ujemne/nadmierne wartości, błędny Kind, Status, Revision, DocumentStatus, niespójne CompletedAt i ResultInvoiceId, duplikaty oraz obce FK; null pozostaje poprawne. Migracja 3C→3D zachowuje Active/Finalized/Released/Blocked, HoldsNumber, numery, RowVersion, historię i stan licznika (7→8 bez resetu). Down 3D działa przy pustym rejestrze i odmawia przy niepustym (51034). Po Down pustego 3D próba Down 3C z istniejącą historią kończy się 51033, zachowując historię i wersję 3C; poszczególne kroki migracji EF mają własne granice transakcji.

Lokalne komendy Create/Approve/Unapprove nie utrwalają odrębnego początku InProgress: rejestr i efekty commitują razem, awaria przed COMMIT wycofuje całość. Nie wprowadzono workera odzyskiwania lokalnych zadań. OnlineIssuance celowo pozostaje InProgress do wiarygodnego rozstrzygnięcia; domyślne źródło dowodu pozostaje niedostępne, więc może trwać bezterminowo. Wiek rezerwacji nie zwalnia numeru. Zewnętrzny KSeF i jego rekoncyliacja należą do etapów 13–15; HTTP/niezależne uprawnienia do 3E, pełna regresja/UI do 3F. Nie deklarujemy testu produkcyjnej wydajności, zgodności prawnej lub gotowości nowej aplikacji na bazie bez migracji 3D.

#### Końcowa weryfikacja poprawek

| Grupa | Zaliczone | Błędy | Pominięte | Czas TRX |
|---|---:|---:|---:|---:|
| Domain/Application | 2072 | 0 | 0 | łącznie z metadanymi poniżej |
| Metadane EF | 11 | 0 | 0 | unit/model razem: 6,47 s |
| SQL: dotychczasowe 3B/3C + całość 3D | 166 | 0 | 0 | 125,92 s |
| Łącznie | 2249 | 0 | 0 | +44 względem 2205 przed audytem |

Nowe przypadki po audycie: 24 unit/model i 20 SQL (w tym rozszerzenie migracyjnej teorii z 1 do 4 stanów). W SQL zachowano wszystkie wcześniejsze 101+26 przypadków. Końcowy build rozwiązania: 0 błędów, 75,94 s, 5 istniejących ostrzeżeń: 2×NU1510, CS8765, CS8602, xUnit2031. Kontrola model–snapshot: No changes have been made to the model since the last migration. git diff --check: powodzenie. Nowe pliki również sprawdzono pod kątem końcowych białych znaków i konfliktów. TRX w prywatnym katalogu tymczasowym poza repozytorium. Ostrzeżenie runnera o VSTEST_ARTIFACTS_DIRECTORY i zastąpieniu własnych plików wynikowych nie wymagało aktualizacji pakietów.

Pierwszy przebieg SQL poprawek: 158/164, 6 błędów nowych testów. Dwa wykryły SqlException podczas anulowania applock (naprawiono tłumaczenie anulowania). Jeden miał nieskuteczny interceptor diagnostyki deadlocka, zastąpiony sprawdzeniem zachowanego rzeczywistego SqlException 1205 jako przyczyny konfliktu. Trzy błędnie oczekiwały zdarzenia historii każdego zapisu Draft; domena takiego zdarzenia nie generuje. Nowe testy sprawdzają zamiast tego zachowanie jednego zdarzenia utworzenia, wzrost Revision, zapis treści i brak konkurencyjnych skutków. Żadnej dotychczasowej asercji bezpieczeństwa nie usunięto. Pośrednie błędy kompilacji podczas pisania testów/helpera poprawiono przed końcowym przebiegiem. Następnie cała grupa jednostkowa/modelowa i SQL została ponownie uruchomiona i przeszła.

Wykonane polecenia (te same filtry bazowe co pierwotny 3D, obejmujące także nowe przypadki):

```powershell
dotnet build xKsef.slnx --no-restore --nologo -m:1 -nr:false -v:quiet
dotnet ef migrations has-pending-model-changes --project xKsef.Infrastructure --startup-project xKsef.Infrastructure --no-build
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --filter '(FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoice&FullyQualifiedName!~SalesInvoiceSnapshotModelTests&FullyQualifiedName!~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)|FullyQualifiedName~xKsef.Tests.Infrastructure.InvoiceNumberingModelTests|FullyQualifiedName~xKsef.Tests.Domain|FullyQualifiedName~xKsef.Tests.Application' --logger 'trx;LogFileName=3d-fixes-unit.trx' --results-directory "$env:TEMP/xksef-3d-tests"
dotnet test xKsef.Tests/xKsef.Tests.csproj --no-build --no-restore --filter '(FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.SalesInvoice|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.InvoiceNumber|FullyQualifiedName~xKsef.Tests.Integration.BrowserAuthenticationTests.FourVat|FullyQualifiedName~xKsef.Tests.Infrastructure.SalesInvoiceSnapshotModelTests|FullyQualifiedName~SettlementMigrationPreservesExistingApprovalJsonAndAuditWithoutBackfillingResults)|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoicePersistenceMigrationTests|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoiceBusinessHistoryTests|FullyQualifiedName~xKsef.Tests.Integration.SalesInvoiceOperationMigrationTests' --logger 'trx;LogFileName=3d-fixes-sql.trx' --results-directory "$env:TEMP/xksef-3d-tests"
```

Dodatkowo wykonano git diff --check, kontrolę HEAD/status/diff oraz statyczny przegląd bezpieczeństwa fixtures i nowych plików. Testy SQL tworzyły i usuwały tylko własne świeże, zweryfikowane bazy xKsef_Tests_<GUID>. Nie uruchamiano aplikacji na roboczej bazie, migracji roboczych, zewnętrznych integracji, frontendu/Playwright ani pakietu 3E. Brak commit/push. Rekomendacja techniczna: 3D gotowy do ponownego odbioru w określonym zakresie, z zachowanymi wyżej opisanymi ograniczeniami; decyzja odbioru należy do użytkownika.

Pliki zmienione w korekcie względem zastanego, nieodebranego 3D (22, w tym 3 dodatkowe nowe pliki):

- docs/XKSEF_CONTEXT.md
- docs/SalesInvoiceImplementationPlan.md
- xKesf.Application/InvoiceNumbering/InvoiceNumberingService.cs
- xKesf.Application/SalesInvoices/Operations/ISalesInvoiceOperationExecutor.cs
- xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationHash.cs
- xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperationV1.cs (nowy)
- xKesf.Application/SalesInvoices/Operations/SalesInvoiceOperations.cs
- xKsef.Infrastructure/Persistance/AppDbContext.cs
- xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceRepository.cs
- xKsef.Infrastructure/Persistance/Repositories/InvoiceNumberingRepository.cs
- xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceOperationExecutor.cs
- xKsef.Infrastructure/Persistance/SalesInvoiceWriteLocks.cs (nowy)
- xKsef.Infrastructure/Persistance/SqlTransactionLocks.cs
- xKsef.Infrastructure/Persistance/Configuration/SalesInvoiceOperationConfiguration.cs
- xKsef.Infrastructure/Migrations/20261130064905_AddSalesInvoiceOperations.cs
- xKsef.Infrastructure/Migrations/20261130064905_AddSalesInvoiceOperations.Designer.cs
- xKsef.Infrastructure/Migrations/AppDbContextModelSnapshot.cs
- xKsef.Tests/Application/SalesInvoiceOperationHashTests.cs
- xKsef.Tests/Integration/SalesInvoiceOperationTests.cs
- xKsef.Tests/Integration/SalesInvoiceOperationNumberingTests.cs
- xKsef.Tests/Integration/SalesInvoiceOperationAuditTests.cs (nowy)
- xKsef.Tests.OperationReplayProbe/Program.cs
