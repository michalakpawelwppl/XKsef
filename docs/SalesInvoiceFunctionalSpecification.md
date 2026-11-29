# xKsef — specyfikacja funkcjonalna faktur sprzedaży

Wersja 2.1 — 2026-11-29. Zakres: uzgodnienia funkcjonalne; przed implementacją wymagana weryfikacja FA(3), prawa i istniejącego kodu. Pierwszy obsługiwany typ: faktura podstawowa. Korekty, zaliczki i rozliczenia stanowią dalsze rozszerzenia.

Wersja 2.1 zachowuje wymagania v2.0 i włącza 24 zaakceptowane decyzje techniczne etapu 2 w rozdziale 26 (numery 2.1–2.24). Decyzje te mają pierwszeństwo w rozstrzygniętych kwestiach; pozostałe wymagania i bramki prawne pozostają w mocy. Opisują rozwiązanie docelowe, nie stan już zaimplementowanego kodu.

## 1. Formularz
- Osobna strona React, stały nagłówek, menu i dolny pasek operacji; przewijana treść.
- Dane dokumentu na górze, sprzedawca i nabywca obok siebie, pozycje na pełnej szerokości, płatności i podsumowanie obok siebie, sekcje dodatkowe zwijane.
- Typ, aktywna seria domyślna, data wystawienia i sprzedaży domyślnie dzisiejsze, waluta PLN, numer tylko do odczytu.
- Data sprzedaży: pojedyncza, okres od–do albo daty poszczególnych pozycji (warunkowa kolumna).
- Przyszła data wystawienia wyróżniona pomarańczowo; nie jest błędem. Bez przełącznika dziś/przyszłość.

## 2. Sprzedawca i nabywca
- Sprzedawca z danych tenanta, bez bezpośredniej edycji; snapshot. Po ponownym otwarciu projektu zachować snapshot, ostrzec o różnicach i umożliwić ręczne odświeżenie.
- Nabywca: wyszukiwanie aktywnych kontrahentów po NIP i nazwach, pełna lista, dodawanie z GUS i automatyczny wybór.
- Dopuszczalny nabywca jednorazowy spoza kartoteki, pobranie GUS, opcjonalny zapis do kartoteki; obsługa NIP, VAT UE, innych identyfikatorów oraz braku identyfikatora.
- Lokalna edycja danych nabywcy nie zmienia kartoteki; zachować powiązanie ContractorId i sygnalizować różnice. Dane dokumentu jako snapshot.

## 3. Kartoteka produktów i usług
- Wdrożyć przed tabelą pozycji. Izolacja tenantów, aktywacja/dezaktywacja, bez fizycznego usuwania. Bez magazynu.
- Nazwa, typ towar/usługa, opcjonalny indeks, jednostka, domyślna stawka i metoda VAT, kody klasyfikacyjne, opis, aktywność.
- Opcjonalna cena domyślna osobno dla każdej waluty (maksymalnie jedna na walutę), netto lub brutto. Brak automatycznej konwersji.
- Autouzupełnianie po nazwie, indeksie, GTIN; dialog wielokrotnego wyboru. Dopuszczalne pozycje ręczne spoza kartoteki. Snapshot danych produktu.
- Powtórzony ProductId: wybór zwiększenia ilości istniejącej pozycji, dodania nowej lub anulowania; przy wielu pasujących pozycjach wybór konkretnej. Zwiększenie ilości zachowuje parametry istniejącej pozycji.

## 4. Pozycje i obliczenia
- AG Grid Community: edycja bezpośrednia i dialog szczegółów. Kolumny: Lp., nazwa, jednostka, ilość, cena, typ ceny, metoda VAT, stawka VAT, rabat, netto, VAT, brutto, warunkowa data sprzedaży, szczegóły.
- Szczegóły: opcjonalny indeks, GTIN, PKWiU, CN, PKOB, GTU i procedury; zakres zgodny z FA(3) do weryfikacji.
- Typ wprowadzanej ceny netto/brutto i metoda liczenia VAT od netto/brutto niezależne dla każdej pozycji. Sumowanie wyników pozycji, bez globalnej metody VAT.
- Rabat pozycji: procent, kwota na jednostkę albo kwota całej pozycji; jeden typ naraz, domyślnie 0%, procent 0–100, przed VAT.
- Rabat globalny procentowy lub kwotowy netto/brutto, rozdzielany proporcjonalnie po rabatach indywidualnych; zachować oba rodzaje rabatu. Rozdział metodą największych reszt, remis według kolejności pozycji; mapowanie FA(3) do weryfikacji.
- Precyzja proponowana: ilość 6, cena jednostkowa 8, procent 4, rabat jednostkowy 8, kwoty 2, kurs wewnętrzny o wysokiej precyzji, limit eksportu do weryfikacji. Wyświetlanie dynamiczne, cena co najmniej 2 miejsca; wejście przecinek/kropka, polski format. Zweryfikować limity schematu, bazy i walut. Backend decimal i autorytatywne obliczenia, frontend arytmetyka dziesiętna bez błędów binarnych; bez przedwczesnych zaokrągleń.
- Domyślne parametry pozycji: jawny wybór > kartoteka > użytkownik w tenancie > tenant > aplikacja. Typ ceny, metoda i stawka VAT, jednostka, ilość, typ rabatu.
- Początkowo jeden pusty wiersz, fokus nazwy; dodanie przyciskiem lub Tab na ostatniej edytowalnej komórce ostatniej kompletnej pozycji. Duplikowanie z nowym GUID i niezależnie wyznaczoną kolejnością, automatyczne Lp.; trwałe identyfikatory zgodnie z 2.17. Projekty mogą być niekompletne.
- Konfigurowalne szerokości, kolejność, widoczność i przypięcie kolumn, reset; bez sortowania i filtrowania pozycji. Obowiązkowo widoczne Lp., nazwa, ilość, cena, stawka VAT i szczegóły. Ustawienia per użytkownik–tenant, wspólny mechanizm dla innych tabel.

## 5. Waluty i kursy
- Zmiana waluty atomowo po potwierdzeniu: zaproponować ceny kartotekowe w nowej walucie, brakujące uzupełnić ręcznie, potwierdzić pozycje ręczne; bez automatycznego przeliczania cen. Anulowanie bez zmian.
- Kursy NBP i ECB pobierane przez backend, cache w bazie, dopuszczalne ręczne kursy. Snapshot źródła, daty, tabeli i kursu. VAT w PLN.
- Jeden kurs domyślny lub kursy pozycji; automatyczna sugestia daty i kursu, ręczne odstępstwo z proponowaną przyczyną. Zmiana daty wymaga ponownej weryfikacji. PLN ukrywa sekcję kursów.
- Zasady podatkowe, zaokrąglenia i FA(3) do weryfikacji.

## 6. Płatności i rachunki
- Tryb prosty domyślnie, rozszerzony dla rat, wielu terminów, częściowych płatności i różnych metod. Rozdzielić planowane terminy od rzeczywistych wpłat; automatyczny status i saldo. Suma rat odpowiada pozostałej należności; zmiany faktury wymagają rewalidacji, nie zmieniają rzeczywistych wpłat.
- Metody: przelew, gotówka, karta, czek, bon, kredyt, mobilna, inna z opisem; mapowanie FA(3) do weryfikacji.
- Domyślne warunki: jawny wybór > kontrahent > użytkownik–tenant > tenant > aplikacja (przelew, 14 dni od wystawienia, rachunek waluty faktury).
- Termin: konkretna data, dni kalendarzowe od wystawienia/sprzedaży/otrzymania/innego zdarzenia lub warunek opisowy. Każda rata niezależna; przeliczać po zmianie podstawy, bez fikcyjnej daty gdy nieznana. Proponowana podstawa dla okresu sprzedaży: ostatni dzień, dla dat pozycji: najpóźniejsza. Reguły świąt i weekendów do weryfikacji.
- Kartoteka rachunków tenanta: nazwa, numer, waluta, opcjonalnie bank, SWIFT/BIC, opis, flaga rachunku własnego banku; aktywność, jeden domyślny na walutę, walidacja IBAN, snapshot. Wiele rachunków na fakturze, rachunki ręczne i faktora. Bez modułu faktoringu, księgowania, bankowości i rozrachunków w tym etapie.

## 7. Podsumowanie
- Pełne pod tabelą oraz skrócone netto/VAT/brutto na stałym dolnym pasku.
- Grupowanie według występujących stawek VAT, sumowanie pozycji po rabatach, bez ponownego liczenia VAT od sum. Tylko do odczytu.

## 8. Sekcje dodatkowe
- Adnotacje podatkowe: automatyczne sugestie, domyślne ustawienia tenanta, ręczna edycja, blokada oczywistych sprzeczności i ostrzeżenia przy niepewności.
- Wiele podmiotów dodatkowych, kartoteka/ręcznie/GUS, lokalne edycje i snapshoty, domyślne per kontrahent; odrębny przedstawiciel podatkowy.
- Powiązane dokumenty: wiele umów, zamówień, WZ z numerami i datami; ręcznie, bez powiązań per pozycja w tym etapie.
- Transakcja i transport: zakres FA(3), wiele transportów, warunki dostawy jako opcjonalny tekst, partie, przewoźnik z kartoteki lub ręcznie, snapshot; bez modułu logistycznego.
- Informacje dodatkowe: pary nazwa–wartość na fakturze lub pozycji, powiązanie po stabilnym ID pozycji, usuwanie z pozycją; domyślne tenant/kontrahent/produkt, edytowalne. Notatki wewnętrzne nigdy do KSeF ani PDF dla nabywcy.
- Obciążenia i odliczenia: wiele dodatnich kwot z uzasadnieniem, wpływ na należność, nie na VAT/rabat; możliwość zwrotu, aktualizacja harmonogramu. Ręczna obsługa teraz; automatyczne nadpłaty i dokumenty rozrachunkowe wymagają przyszłego modułu (zakres etapowania do potwierdzenia).
- Załączniki strukturalne FA(3) tylko przy spełnieniu warunków. Osobne pliki serwerowe nie są przesyłane do KSeF; izolacja tenantów, uprawnienia, typ/rozmiar i bezpieczeństwo, podział wewnętrzne/dla nabywcy, przyszła wysyłka e-mail.

## 9. Statusy i wystawianie
- DocumentStatus: Draft (projekt), Approved (zatwierdzona), Issued (wystawiona), Cancelled (anulowana).
- Niezależny nullable KsefStatus: NotRequired, Pending, Processing, Accepted, Rejected, ActionRequired; niezależne nullable InvoiceIssueMode i logiczne IsKsefRequired (2.3). Nowy Draft ma KsefStatus=null i InvoiceIssueMode=null. Status dokumentu nie przesądza o prawnej dacie wystawienia; kombinacje i przejścia zostaną określone w etapie 3.
- Draft bez numeru i wysyłki. Approved bez numeru do planowanego dnia; cofnięcie zatwierdzenia umożliwia edycję.
- Online preferowany; pozostałe tryby zgodnie z sekcją 23. System proponuje tryb, waliduje i audytuje decyzję. Automatyczny online domyślny, opcjonalny ręczny. Harmonogram per tenant, domyślnie 08:00, w planowanym dniu.
- Kolejność: planowana data, czas zatwierdzenia, ID; ręczne wystawienie może wyprzedzić kolejkę.
- Automatyczne przejście online→offline wyłącznie po analizie i ponowieniach, z opt-in tenanta (domyślnie wyłączone). Gdy wyłączone, ponawiać online w tym samym dniu; po końcu dnia ActionRequired, bez automatycznego wystawienia następnego dnia ze starą datą. Offline obowiązkowe automatyczne ponowienia rejestracji.
- Jeden przycisk Wystaw. Dziś: natychmiastowy proces. Przyszłość: jeden dialog z datą, informacją o rozpoczęciu wystawiania i nadawania numeru w tym dniu oraz warunkową informacją o próbie wysyłki do KSeF. Trzy przyciski: Anuluj (bez zmian), Wystaw z datą bieżącą (zmiana daty, przeliczenie i walidacja), Zatwierdź wystawienie z datą przyszłą (zapis Approved, bez numeru i wysyłki). Bez osobnego przycisku zatwierdzania na formularzu.
- Zapisz projekt oraz Zapisz i zamknij zapisują Draft. Wystawienie/zatwierdzenie nie wymaga wcześniejszego ręcznego zapisu.

## 10. Numeracja
- Numer nigdy nie jest ręcznie edytowany. Aktywna seria domyślna per typ, możliwość wyboru innej aktywnej; jedna seria może współdzielić licznik wielu typów. Domyślnie FV dla podstawowych/zaliczkowych/rozliczeniowych, FK dla korekt.
- Nazwa/prefiks, format i liczba cyfr, reset roczny lub brak resetu, aktywność, numer początkowy domyślnie 1 (niezmienny po pierwszym użyciu w okresie). Zmiana formatu działa na przyszłość bez resetu i duplikatów, z historią. Użytej serii nie usuwać.
- Online: rezerwacja tymczasowa, finalizacja po akceptacji KSeF; potwierdzone odrzucenie zwalnia rezerwację, nieznany wynik utrzymuje. Offline: numer nieodwracalnie użyty przy wystawieniu, ponowienia z tym samym numerem. Lokalnie bez KSeF: numer przy wystawieniu.
- Ostrzeżenie przy dacie wcześniejszej niż ostatnia prawnie wystawiona faktura serii (uwzględnić nieodwracalnie użyte numery offline), bez bezwzględnego zakazu takiej daty. Nowe istotne ostrzeżenie chronologii w automacie wymaga decyzji użytkownika według 2.14–2.15.
- Draft: swobodna zmiana serii; Approved: cofnięcie zatwierdzenia; podczas wysyłki blokada. Wyjątek dla edytowalnych lokalnych Issued opisany poniżej.

## 11. Wynik wystawienia
- Podsumowanie z numerem (jeśli nadany), datą, nabywcą, brutto i statusem dokumentu; dla Approved planowana data. Podgląd, PDF, kolejna faktura, powrót do listy; edycja gdy dozwolona.
- Sekcja KSeF wyłącznie dla faktur podlegających KSeF. Ikona adekwatna do statusu, animacja oczekiwania, jasny komunikat o ponawianiu pobrania potwierdzenia. React odpytuje własne API co 1 s podczas oczekiwania; backend odpytuje KSeF niezależnie, respektując limity. Zakończenie po wyniku końcowym lub wymaganej interwencji; zamknięcie widoku nie przerywa backendu. Nie pokazywać sukcesu przed potwierdzeniem.

## 12. Edycja i anulowanie po wystawieniu
- Issued w trybie OutsideKsef niewysłana do KSeF domyślnie tylko do odczytu. Administrator tenanta ustala domyślną zgodę na edycję i możliwość jej zmiany przez użytkownika (obie domyślnie wyłączone). Preferencja per użytkownik–tenant: dziedzicz/zezwól/nie zezwalaj; backend egzekwuje także uprawnienia.
- Po odblokowaniu edycji można zmieniać wszystkie dane, w tym datę, serię i obowiązek KSeF, poza bezpośrednią edycją numeru. Bez autosave, historia dozwolonych edycji wystawionej OutsideKsef z pełnymi snapshotami przed/po według 2.16; brak historycznej wersji każdego zapisu Draft.
- Przyciski: Zamknij, Podgląd, Anuluj fakturę, Zapisz zmiany, Zapisz i zamknij, Wystaw (gdy zaznaczono obowiązek KSeF). Późniejsza wysyłka zachowuje numer, jeśli nie nastąpiła zmiana wymagająca dokumentu zastępczego.
- Wysyłka w toku, nieznany wynik i przyjęcie KSeF blokują edycję. Potwierdzone odrzucenie: zasady sekcji 23.
- Anuluj fakturę dostępne po ponownym otwarciu Issued w trybie OutsideKsef niewysłanej do KSeF, niezależnie od ustawienia edycji. Nieodwracalne; dokument i numer pozostają, brak edycji/wysyłki/ponownego wystawienia. Potwierdzenie, data i użytkownik; bez obowiązkowej ręcznej przyczyny. Uprawnienia i brak wysyłki sprawdza backend.
- Zmiana serii: po potwierdzeniu anulować pierwotny dokument z jego pierwotnymi danymi i utworzyć nowy z aktualnymi danymi, nowym ID i powiązaniem do poprzednika; przyczyna automatyczna, stary numer pozostaje użyty. Atomowa transakcja bazy; numer nowego dokumentu według standardowych zasad.
- Zmiana daty: zachować numer, chyba że wpływa na format numeru lub okres licznika; wtedy analogiczne anulowanie i zastąpienie. Jednoczesna zmiana serii i daty anuluje tylko raz. Walidacja, potwierdzenie, chronologia, przeliczenie terminów i kursów, historia; nie anulować przy samej zmianie pola.
- **Warunek wdrożenia:** prawna dopuszczalność edycji, anulowania, zmiany daty/numeracji i późniejszej wysyłki, szczególnie gdy dokument przekazano nabywcy; offline jest nieedytowalna i nieanulowalna. Sam brak wysyłki nie dowodzi dopuszczalności. Nie wdrażać bez rozstrzygnięcia.

## 13. Walidacja
- Na bieżąco, centralna lista błędów/ostrzeżeń/informacji z przejściem do pola, rozwinięciem sekcji i wskazaniem komórki. Bez czerwonych błędów na nietkniętym pustym formularzu i bez API per klawisz.
- Draft może być niekompletny lub niepoprawny biznesowo, również z niepoprawną ilością lub rabatem; integralność, zakresy techniczne, bezpieczeństwo i kontrola wersji obowiązują. Poprawne pozycje zachowują wyniki, nieobliczalne wyniki mają null, bez częściowej sumy przedstawianej jako końcowa; CalculationComplete pozostaje (2.5–2.6). Approved wymaga walidacji możliwej w chwili zatwierdzenia z wyjątkiem przyszłego kursu z §21; wystawienie ponownej walidacji. Backend autorytatywny.
- Ostrzeżenia akceptuje się zbiorczo, bez osobnych potwierdzeń i uzasadnień. Snapshot zatwierdzenia zachowuje kody i istotne parametry, nie sam tekst komunikatu (2.15). Walidator rozróżnia informacyjne i wymagające akceptacji: nowe informacyjne nie blokują automatu, wymagające akceptacji wstrzymują go i powodują powiadomienie/interwencję (2.14). Nowa istotna chronologia numeracji wymaga decyzji; sama zmiana kartoteki przy zatwierdzonym snapshocie nie blokuje. Przyczyna ręcznego kursu pozostaje osobnym zagadnieniem do doprecyzowania.

## 14. Zapis, współbieżność i usuwanie
- Autosave Draft oraz odrębnego projektu korekty technicznej po pierwszym ręcznym zapisie, debounce proponowane 5 s, tylko gdy wystąpiły zmiany, na serwerze, nie localStorage; zapis całego dokumentu biznesowego w jednym PUT z kontrolą wersji (2.12). Błąd nie usuwa danych formularza.
- Blokada edycji między użytkownikami i kartami (lease, proponowane odnowienie 30 s, wygaśnięcie 120 s); inne sesje tylko odczyt. Utrata blokady uniemożliwia zapis, zachowuje lokalne dane. Niezależna kontrola wersji backendu.
- Fizyczne usuwanie wyłącznie Draft, z potwierdzeniem i uprawnieniem; Approved po cofnięciu, Issued/Cancelled nigdy. Blokada innej sesji uniemożliwia usunięcie. Usunąć własne dzieci i załączniki, nie kartoteki. Bez kosza i wpływu na numerację.

## 15. Podgląd
- PDF i roboczy XML również dla niezapisanego projektu, generowanie backendowe, osobne niemodalne okno, odświeżenie, druk/pobranie. Projekt z oznaczeniem „PROJEKT – FAKTURA NIEWYSTAWIONA”, bez faktycznego numeru, numeru KSeF i QR; podgląd nie zapisuje ani nie wysyła.
- Zweryfikować generator PDF dla niekompletnych projektów oraz oznaczenia podglądu niezapisanych zmian wystawionego dokumentu.

## 16. Kopiowanie
- Standardowe i zaawansowane z wyborem sekcji, z listy i widoku faktury, niezależnie od statusu źródła. Nowy niezapisany Draft, bez zmiany źródła.
- Standardowo: aktualny sprzedawca, snapshot nabywcy, pozycje/ceny/rabaty/waluta, aktywna seria, dzisiejsze daty, przeliczone terminy, rachunki, adnotacje i informacje dodatkowe; kursy ustalane ponownie, obowiązek KSeF ponownie weryfikowany.
- Nie kopiować numerów, statusów, historii ani rzeczywistych wpłat. Zaawansowane: wybór także podmiotów, dokumentów powiązanych, transportu, notatek, obciążeń/odliczeń i załączników. Domyślne zaznaczenia i zależności sekcji do doprecyzowania.

## 17. Preferencje interfejsu
- Baza danych per użytkownik–tenant, wspólny mechanizm dla modułów. Automatyczny zapis niezależny od faktury, odtworzenie na innym komputerze, reset.
- Stan sekcji, ustawienia kolumn, wysokość tabeli jeśli regulowana, rozmiary dialogów i preferencje podsumowania.

## 18. Opuszczanie formularza
- Niezapisane zmiany: Anuluj, Nie zapisuj, Zapisz i zamknij. Dotyczy nowego projektu, istniejącego projektu przed autosave i edytowanej Issued. Bez zmian wyjście bez komunikatu; błąd zapisu pozostawia formularz i dane.
- Nawigacja, zmiana tenanta, powrót do listy; zamknięcie karty/przeglądarki standardowym ostrzeżeniem przeglądarki (ograniczenia platformy).

## 19. Dalsze etapy i bramki weryfikacyjne
- Zweryfikować aktualne FA(3), przepisy, zasady KSeF, mapowanie pól i limity; szczególnie VAT per pozycja, rabaty, kursy, daty, płatności, podmioty, transport, załączniki i legalność edycji/anulowania.
- Porównać z repozytorium: model i migracje, DTO, walidatory, API, statusy, snapshoty, ContractorId, precyzja, wersjonowanie, numeracja, generator PDF, uprawnienia i izolacja tenantów. Backend fazy 1 zakończony według wcześniejszych ustaleń; nie oznacza pełnej zgodności z tym dokumentem.
- Zachować otwarte bramki techniczne/prawne wskazane w sekcjach. Etap 2 rozstrzyga 24 decyzje z §26, a zaakceptowany plan 17 etapów określa dalszą realizację, testy jednostkowe/integracyjne/E2E i osobne commity po akceptacji. Bez zmian kodu w niniejszej aktualizacji dokumentacji.
- Przyszłe korekty: wiele korekt, przed/po i automatyczne różnice, ręczne przed/po dla zewnętrznej faktury, wybór wcześniejszych korekt do rekonstrukcji, odświeżenie KSeF, projekty i podglądy PDF. Nie stanowi zakresu pierwszej implementacji.


## 20. Doprecyzowanie obliczeń i kartotek
- Przy zatwierdzaniu/wystawianiu ilość > 0, cena >= 0, wartości pozycji nieujemne; 100% rabatu dopuszczalne, zerowa faktura ostrzeżenie. Draft może zachować niepoprawne dane biznesowe, w tym ilość i rabat, o ile mieszczą się w zakresach technicznych i spełniają integralność/bezpieczeństwo (2.5). Niepoprawny rabat blokuje zatwierdzenie i wystawienie, nie zapis projektu.
- Ilość do 6, cena do 8, procent do 4 miejsc; obliczenia bez wczesnego zaokrąglania. Po rabatach zaokrąglić podstawę pozycji (netto lub brutto według metody), VAT, wyprowadzić pozostałą kwotę; dla PLN 2 miejsca, MidpointRounding.AwayFromZero. Sumować pozycje. Precyzja walut według ISO 4217 z ograniczeniami FA(3); nie zaokrąglać po cichu przy eksporcie.
- Rabat globalny rozdzielić po indywidualnych, proporcjonalnie w wybranej podstawie netto/brutto, metodą największych reszt; suma ma odpowiadać rabatowi docelowemu. Zachować metodę VAT każdej pozycji. Dokładna wykonalność przy mieszanych metodach wymaga analizy i testów. Przy rzeczywistej niemożliwości proponować najbliższą osiągalną kwotę wyłącznie do świadomej akceptacji; do tego czasu brak końcowych sum, blokada zatwierdzania/wystawiania i możliwość zapisu Draft z oznaczonymi wynikami przed rabatem globalnym (2.6–2.7). Nie zmieniać rabatu automatycznie; różnica grosza nie usprawiedliwia błędu algorytmu.
- Zmiana stawki zachowuje cenę wpisaną, jej typ, metodę VAT i parametry rabatu. Zmiana typu ceny przelicza cenę w celu zachowania wartości ekonomicznej; zmiana metody VAT zachowuje dane wejściowe i dopuszcza różnice groszowe. Rewalidować płatności, nie zmieniać wpłat.
- Centralny słownik stawek VAT z kodem FA(3), wartością, opisem, okresem obowiązywania; tenant wybiera dostępne stawki, kolejność system/tenant/użytkownik, reset. Bez własnych stawek. Snapshot. Dokładne kody i okresy do sprawdzenia.
- Centralny słownik podstaw zwolnienia plus tekst własny; domyślne tenant/produkt, pierwszeństwo jawnego wyboru, wiele podstaw, snapshot, wymagalność według prawa.
- Po ponownym otwarciu projektu sygnalizować różnice snapshotu produktu, również dezaktywację. Ręczna aktualizacja wybranych pól, pojedynczo lub zbiorczo dla wielu pozycji, domyślnie nic niezaznaczone, przeliczenie i walidacja, bez zmiany kartoteki.

## 21. Waluty, kursy i płatności — ustalenia końcowe
- Wyłącznie zasady art. 31a ust. 1–2 VAT (NBP/ECB); bez alternatywnej metody podatku dochodowego. Domyślne źródło tenant admin, NBP domyślnie, brak preferencji użytkownika; ręczny wybór zgodnie z prawem, bez automatycznej zmiany źródła.
- Data odniesienia: obowiązek podatkowy, a przy wcześniejszej fakturze data wystawienia. NBP ostatni dzień roboczy przed datą odniesienia, ECB ostatni opublikowany kurs zgodnie z art. 31a, waluty inne niż EUR przez EUR. Data obowiązku domyślnie sprzedaż, możliwa zmiana per faktura/pozycja. Użytkownik zatwierdza datę tabeli, również po zmianie dat dokumentu. Nie zmieniać jej po cichu. Dzień bez publikacji: zaproponować poprzednią właściwą tabelę; odróżnić brak publikacji od awarii.
- Wspólna tabela ExchangeRates bez TenantId, pełne zestawy NBP/ECB pobierane raz po publikacji dla wszystkich tenantów, z historią, deduplikacją, ponowieniami i pobieraniem brakujących historycznych danych na żądanie. Uwzględnić różne harmonogramy publikacji. Ręczny kurs tylko na fakturze. Snapshot źródła, tabeli, daty, wartości; dla ECB zachować oba kursy źródłowe i wysoką precyzję kursu krzyżowego.
- Przyszła faktura może zostać zatwierdzona bez jeszcze nieopublikowanego kursu, z zatwierdzoną datą tabeli. Pobranie automatyczne po publikacji, ponowienia w dniu wystawienia, ActionRequired po końcu dnia. Nie wystawiać bez wymaganego kursu.
- VAT w PLN: każdą podstawę netto po rabatach pomnożyć przez właściwy kurs bez pośredniego zaokrąglenia; sumować według stawek VAT, zaokrąglić podstawę grupy do 2 miejsc, obliczyć VAT grupy i zaokrąglić do 2 miejsc. Nie przeliczać bezpośrednio zagranicznej kwoty VAT. To odrębny algorytm od handlowego VAT pozycji. Przykład: 425,310 + 642,225 = 1067,535 -> 1067,54; VAT 23% = 245,53 PLN. Zgodność szczegółowa wymaga potwierdzenia.
- Centralny słownik Currencies (ISO 4217, kod, nazwa, symbol, minor units, aktywność), bez TenantId, bez ustawień dostępności/kolejności per tenant; PLN domyślnie.
- Opcjonalna druga waluta umowna i kurs umowny, niezależne od podatkowego; wartości netto/VAT/brutto obu walut w formularzu i PDF. Raty mogą mieć walutę podstawową lub umowną, własny termin, metodę i rachunek; suma po przeliczeniu kursem umownym odpowiada należności. Różnice kursowe później.
- Domyślny rachunek waluty płatności, następnie domyślny PLN, inaczej pusty. Brak rachunku przy przelewie ostrzeżenie. Zachować snapshot, informować o zmianie domyślnego lub dezaktywacji, ręczne odświeżenie. Warunki płatności także w kartotece kontrahenta.

## 22. Sekcje dodatkowe — ustalenia końcowe
- Jeden podmiot dodatkowy może mieć wiele ról, osobne dane roli, bez duplikatu roli; generator rozwija do struktury XML. Limit po rozwinięciu do sprawdzenia. Udziały dodatkowych nabywców opcjonalne, suma <=100%, główny nabywca dopełnia do 100%; równy podział na żądanie, bez automatycznych zmian przy dodaniu/usunięciu. Bez wpływu na kwoty.
- Domyślne role tenant i kontrahent scalane bez duplikatów. Przy zmianie nabywcy zachować ręczne i tenantowe, wymienić wyłącznie role pochodzące od poprzedniego nabywcy; zmodyfikowane traktować jako ręczne. Śledzić źródło roli.
- Adnotacje automatyczne przeliczać, ręczne zachować i sygnalizować sprzeczności, reset do automatycznych. MPP: flaga załącznika 15 na produkcie i pozycji (tak/nie/nieznane, domyślnie nieznane), snapshot, lokalna zmiana, analiza progu i warunków według prawa. Samofakturowanie: przygotować model, bez implementacji teraz.
- Dokumenty powiązane: centralny słownik typów plus własne typy tenanta, numer, opcjonalna data/opis; domyślna widoczność per typ z nadpisaniem, własne domyślnie wewnętrzne, nie ukrywać wymaganych prawnie. XML tylko dla obsługiwanych pól. Przewoźnik z istniejącej kartoteki kontrahentów lub ręczny, GUS i dodanie, snapshot. Warunki dostawy wolny tekst.
- Pliki dodawać/usuwać tylko w Draft; Approved po cofnięciu; Issued niezmienne nawet gdy edytowalne poza KSeF. Kopia zaawansowana pozwala wybrać konkretne pliki, domyślnie wyłączone, zachować widoczność i uprawnienia. Załącznik strukturalny FA(3): ręczny lub import XLSX/CSV, edytowalny, bez szablonów; sprawdzić uprawnienie i schemat. Kopia zaawansowana opcjonalna, domyślnie wyłączona, ponowna walidacja.

## 23. Tryby wystawienia, odrzucenia i kolejka — reguły nadrzędne
- InvoiceIssueMode nullable i niezależny od obu statusów, nowy Draft bez trybu (2.3). Wartości: Online, Offline24, OfflineMaintenance, OfflineFailure, TotalFailure, OutsideKsef. Rozróżniać ogłoszoną awarię/niedostępność od błędu komunikacji. Terminy robocze do potwierdzenia: offline24 następny dzień roboczy, niedostępność następny roboczy po zakończeniu, awaria 7 dni roboczych po zakończeniu, awaria całkowita bez późniejszej wysyłki. Uwzględnić zmiany terminów wskutek kolejnych zdarzeń.
- Offline wystawiona: zakaz edycji i anulowania (zastępuje wszystkie wcześniejsze odmienne ustalenia), obowiązkowa wysyłka tam gdzie wymagana. Zachować pierwotny XML i hash. Po odrzuceniu wyłącznie korekta techniczna zgodna z przepisami, nie merytoryczna; błędy merytoryczne obsługiwać fakturą korygującą po rejestracji pierwotnej. Zachować wersje XML i powiązania/hash. Szczegółowe warunki API i prawne zweryfikować.
- Potwierdzone odrzucenie online z tymczasowym numerem: DocumentStatus=Approved, KsefStatus=Rejected, zwolnienie rezerwacji i zachowanie historii/przyczyny. Dopiero „Popraw fakturę” przywraca Draft; ponowne wystawienie wymaga nowej rezerwacji. Brak automatycznego ponawiania odrzuconej treści (2.13). Nie dotyczy offline, nieodwracalnych numerów ani nieznanego wyniku.
- Nieznany wynik: KsefStatus=Processing i szczegółowy stan trwałej operacji, bez osobnego Unknown. Blokada edycji/anulowania i zwolnienia rezerwacji; automatyczne ustalanie wyniku przez status i zawartość sesji przed ponowną wysyłką. Interwencja oznacza ActionRequired bez zniesienia blokad (2.4). Duplikat nie oznacza sukcesu: zweryfikować tożsamość dokumentu. Niezależna numeracja tenantów także przy tym samym NIP; nie ujawniać cudzych danych.
- Równoległość według licznika w tenancie (2.22): wspólny licznik oznacza wspólną blokadę, niezależne liczniki mogą działać równolegle. Bez transakcyjnej blokady SQL podczas HTTP KSeF; numer zabezpiecza trwała rezerwacja. Nieznany wynik wstrzymuje dalsze przydzielanie w tym liczniku, nie w innych; zachować unikalność DB.
- Korekta techniczna: osobny projekt naprawy, pełny formularz z blokadą numeru, serii, daty wystawienia i obowiązku KSeF, ograniczyć zmiany do technicznie i prawnie dopuszczalnych. Błędy i porównanie przed/po, ręczny zapis, autosave po pierwszym zapisie, lease i kontrola wersji, możliwość odrzucenia projektu. Oryginał DocumentStatus=Issued / KsefStatus=Rejected niezmienny, jawne zatwierdzenie i ponowna wysyłka, historia XML.
- OutsideKsef: wcześniejsze reguły edycji/anulowania, ostrzeżenie o obrocie prawnym i konieczności korekty gdy dokument już przekazany. Bez dodatkowego statusu obrotu, checkboxa i obowiązkowej przyczyny ręcznej. Ostrzeżenie nie legalizuje niedopuszczalnej operacji. Późniejsza wysyłka ze starszą datą: dialog Zachowaj datę i wyślij do KSeF / Zmień datę na bieżącą i wyślij do KSeF / Anuluj. Ostrzeżenie offline24 i o przekroczonym terminie, bez blokady wyłącznie z powodu spóźnienia; rewalidacja dat, numeracji, kursów, terminów. Legalność i przypadek TotalFailure wymagają potwierdzenia.
- QR: online po akceptacji jeden kod z numerem KSeF; offline przed akceptacją przy wymaganym udostępnieniu poza KSeF OFFLINE i CERTYFIKAT; po akceptacji jeden; awaria całkowita bez QR KSeF. Rozróżnić potwierdzenie transakcji od faktury. Certyfikat typu 1 do uwierzytelniania, typu 2 do potwierdzenia wystawcy offline; token tylko w dopuszczalnym okresie. Szczegóły zweryfikować.
- Trwała kolejka DB, odporna na restart i wiele instancji, historia prób, respektowanie limitów, priorytet dynamiczny według terminu, trybu i oczekiwania, sprawiedliwość tenantów, FIFO przy remisie i zachowanie ograniczeń serii. Widok kolejki z uprawnieniami, status, próby, ostatnia/następna próba, termin, błąd, historia, bezpieczne ręczne ponowienie. Powiadomienia trwałe w aplikacji, opcjonalny e-mail; odrzucenie, nieznany wynik wymagający działania, ryzyko/przekroczenie terminu, brak kursu/poświadczeń, niewystawienie w dniu. Odbiorcy według 2.21: zatwierdzający, dodatkowi wskazani przez administratora w tenancie, po utracie dostępu zatwierdzającego administratorzy zamiast niego. Deduplikacja problemów; powiadomienie nie nadaje uprawnień. Szczegółowa konfiguracja w etapie 14.
- Automatyczne wystawienie używa aktualnych ważnych poświadczeń użytkownika zatwierdzającego dla tenanta, bez trwałego związania zatwierdzenia z tokenem/certyfikatem (2.20). Zapisać ID użytkownika i tenant, ponownie sprawdzić uprawnienia xKsef/KSeF i ważność, bez zastępowania innym użytkownikiem. Wymiana poświadczenia nie wymaga ponownego zatwierdzania. Brak dostępu: zatrzymać właściwy proces i powiadomić. Bez sekretów w kolejce/logach. Zweryfikować DPAPI CurrentUser i CredentialService po restarcie, bez interaktywnej sesji Windows, odnowienie tokenów i cofnięcie uprawnień. Nie zmieniać architektury przed analizą.
- Dialog przyszłej daty tylko dla faktur podlegających KSeF zawiera: „Aby automatyczne wystawienie faktury było możliwe, w zaplanowanym dniu Twoje poświadczenia KSeF muszą być ważne i umożliwiać wystawianie faktur. W przypadku problemów z uwierzytelnieniem system powiadomi Cię o niepowodzeniu. Nie musisz być w tym dniu zalogowany do aplikacji xKsef.” Ostatnie zdanie zależy od spełnienia wymagań technicznych usługi. Bez dodatkowego checkboxa.

## 24. VAT marża — osobny etap po fakturach standardowych
- Pełny zakres: turystyka, towary używane, dzieła sztuki, przedmioty kolekcjonerskie i antyki. Jedna procedura na fakturę, bez mieszania ze standardową lub inną marżą. Seria FV wspólna. Domyślna procedura jawna > użytkownik–tenant > tenant > standardowa.
- Zmiana procedury po potwierdzeniu zachowuje pozycje, ilości, jednostki, rabaty i końcowe brutto, przelicza podatki, terminy i adnotacje; atomowo, ostrzeżenie o zaokrągleniach. Koszty zachować jako nieaktywne po zmianie na standard, jawne przywrócenie z rewalidacją.
- Wewnętrzne koszty nabycia per pozycja lub wspólne: wiele wpisów, kwota, waluta, data nabycia, opis, opcjonalny dokument zakupu i powiązanie pozycji. Nie ujawniać kosztów/podatku marży nabywcy. Odrębne uprawnienie API, sekcja wewnętrzna zwijana, dostępna po wystawieniu.
- Wystawienie możliwe bez pełnych kosztów, późniejsze rozliczenie wewnętrzne nie zmienia faktury/XML ani daty obowiązku podatkowego. MarginSettlementStatus Incomplete/Ready/Settled, pierwsze dwa automatyczne, Settled zatwierdza użytkownik; cofnięcie zatwierdzenia, edycja i ponowne zatwierdzenie z historią podstawy, podatku, użytkownika i daty. Bez księgowania/JPK i integracji zakupów/magazynu; zamknięte okresy później.
- Kopia standardowa bez kosztów, zaawansowana opcjonalnie z kosztami (domyślnie wyłączone, uprawnienie), bez historii i rozliczenia, rewalidacja.
- Przed implementacją odrębna analiza art. 119–120, kwalifikacji kosztów, ujemnej marży, stawek, walut i obowiązku podatkowego. Nie implementować algorytmów marży w pierwszym etapie.

## 25. Bramki przed implementacją i zadanie analityczne Codexa
- Niniejszy dokument jest specyfikacją zaakceptowanych wymagań, nie certyfikatem zgodności prawnej. Decyzje 2.1–2.24 z §26 mają pierwszeństwo w rozstrzygniętych kwestiach; w pozostałym zakresie sekcje 20–24 mają pierwszeństwo nad starszymi zapisami. Szczegółowa analiza oficjalnego XSD, aktualnej ustawy i API nadal wymagana. Nie traktować wcześniejszych przybliżonych limitów jako zweryfikowanych.
- Generator FA(3) odrębny od domeny, UTF-8, invariant culture, daty ISO, walidacja oficjalnym XSD oraz niezależna walidacja podatkowa. Bez cichego skracania lub zaokrąglania. Oficjalne przykłady jako testy. Sprawdzić mapowanie wszystkich pól, limity, kody, zależności, precyzję kursów i kwot, możliwość użycia GUID jako UU_ID. Źródła: https://ksef.podatki.gov.pl/ oraz https://github.com/CIRFMF/ksef-docs ; aktualne przepisy w ISAP/ELI.
- Nadal otwarte: wykazanie zgodności algorytmów z przyjętymi regułami (mieszany VAT, VAT PLN, faktyczna wykonalność dokładnej alokacji), precyzja ECB i XML, terminy świąteczne, szczegóły ról/udziałów i MPP, bezpieczeństwo/limity/retencja/dostęp do załączników, legalność OutsideKsef i późniejszej wysyłki, granice technicznej naprawy offline, terminy/QR, przyczyna ręcznego kursu, domyślne sekcje kopiowania i zakres przyszłych rozrachunków. Zasady ostrzeżeń i odbiorcy są rozstrzygnięte w 2.14–2.15 i 2.21; szczegółowa implementacja pozostaje przyszła. Praca CredentialService bez logowania/po restarcie i procedura bezpiecznego usunięcia wyłącznie danych testowych wymagają weryfikacji. Nie zgadywać pozostałych kwestii z analiz.
- Wstępna analiza i etap 1 dokumentacji zakończone. Etap 2 kończy zapis decyzji w wersji 2.1; następny jest etap 3 z planu. Przed jego implementacją porównać model, DTO, migracje, API, React, testy, KSeF.Client 2.8.1 i CredentialService z tymi decyzjami. W niniejszej aktualizacji wyłącznie dokumentacja, bez kodu, migracji, baz, commitów i wywołań usług. Dawne zakończenie backendu projektów (ea121c8) nie oznacza gotowości do v2.1.
- Obowiązuje zaakceptowana kolejność 17 etapów z [planu implementacji](SalesInvoiceImplementationPlan.md), bez zmiany jej przez starsze analizy. Każdy etap implementacyjny z testami i osobnym commitem po akceptacji i zleceniu operacji Git. Standardowe faktury przed VAT marża (16) i korektami/zaliczkami/rozliczeniowymi (17).

## 26. Zaakceptowane decyzje techniczne etapu 2

Decyzje 2.1–2.24 zostały zaakceptowane przez użytkownika. W rozstrzygniętych kwestiach zastępują sprzeczne starsze zapisy; nie wymagają ponownego uzgadniania wariantu. Pozostają wymaganiami do implementacji, nie deklaracją działania aplikacji. Nie znoszą bramek prawnych i warunków bezpieczeństwa, w szczególności przed usunięciem danych. W tym zadaniu nie wykonuje się operacji na bazach.

<a id="decyzja-2-1"></a>

### 2.1. Migracja istniejących danych – wariant B

Dopuszczamy usunięcie dotychczasowych testowych danych własnych faktur sprzedaży, jeżeli uprości to i przyspieszy dostosowanie modelu domenowego.

Warunki:

- Usuwamy wyłącznie zweryfikowane dane testowe własnych faktur sprzedaży i zależne od nich dane.
- Dotyczy to również powiązanych testowych snapshotów, zatwierdzeń i rezerwacji numerów.
- Zachowujemy historię migracji EF Core.
- Zmiany schematu realizujemy przez nowe migracje.
- Zachowujemy użytkowników, tenantów, kontrahentów, poświadczenia, konfigurację serii numeracji, zaimportowane faktury KSeF oraz wszystkie pozostałe dane niezwiązane z testowymi fakturami sprzedaży.
- Nie usuwamy rzeczywistych dokumentów.
- Nie zwalniamy numerów rzeczywiście wystawionych faktur.
- Nie resetujemy liczników numeracji bez analizy ich powiązań.
- Przed operacją wymagane są kopia bezpieczeństwa, analiza zależności i potwierdzenie zakresu usuwanych danych.

Na obecnym etapie nie wykonuj żadnych operacji usuwania danych.

<a id="decyzja-2-2"></a>

### 2.2. Wersjonowanie kalkulatora – wariant B

- Zachowujemy istniejący mechanizm wersjonowania algorytmu obliczeniowego.
- Implementujemy nowy kalkulator zgodny z zaakceptowaną specyfikacją.
- Nie wymagamy zachowania kompatybilności obliczeniowej starego kalkulatora dla usuwanych danych testowych.
- Zapisujemy wersję algorytmu wykorzystanego do obliczenia dokumentu.
- Nie przeliczamy automatycznie historycznych wyników wystawionych faktur po zmianie algorytmu.

<a id="decyzja-2-3"></a>

### 2.3. Niezależne statusy dokumentu i KSeF – wariant A

Docelowy model logiczny:

`DocumentStatus`:

- Draft
- Approved
- Issued
- Cancelled

`KsefStatus` – nullable:

- NotRequired
- Pending
- Processing
- Accepted
- Rejected
- ActionRequired

`InvoiceIssueMode` – nullable:

- Online
- Offline24
- OfflineMaintenance
- OfflineFailure
- TotalFailure
- OutsideKsef

Dodatkowa niezależna właściwość logiczna:

- `IsKsefRequired`

Nowy projekt faktury ma status Draft, a status KSeF i tryb wystawienia mają wartość null.

W etapie 3 należy określić dozwolone kombinacje statusów, przejścia między nimi oraz momenty nadawania poszczególnych wartości.

Nazewnictwo techniczne dostosuj do istniejących konwencji projektu, zachowując uzgodnioną semantykę.

<a id="decyzja-2-4"></a>

### 2.4. Nieznany wynik wysyłki – wariant A

- Nie dodajemy osobnego statusu KSeF Unknown.
- Nieznany wynik wysyłki reprezentujemy przez Processing oraz szczegółowy stan trwałej operacji wysyłki.
- Blokujemy edycję dokumentu i zwolnienie rezerwacji numeru.
- System automatycznie podejmuje próbę ustalenia wyniku.
- Nie wysyłamy ponownie dokumentu bez wcześniejszego rozstrzygnięcia wyniku poprzedniej operacji.
- Jeżeli konieczna jest interwencja użytkownika, ustawiamy ActionRequired, zachowując odpowiednie blokady.

<a id="decyzja-2-5"></a>

### 2.5. Walidacja projektu i częściowe obliczenia – wariant B

Rozdzielamy walidację integralności i bezpieczeństwa od walidacji biznesowej.

Projekt może zawierać niekompletne lub niepoprawne dane biznesowe, w tym:

- brak wymaganych danych nabywcy,
- brak pozycji,
- niepoprawną ilość,
- niepoprawny rabat,
- brak wymaganego kursu waluty.

Błędy integralności, zakresów technicznych, izolacji tenantów, uprawnień i kontroli wersji blokują zapis.

Poprawne pozycje zachowują obliczone wartości.

Pozycje, których nie można poprawnie obliczyć, mają wartości wynikowe null.

Jeżeli nie można poprawnie obliczyć całej faktury, nie prezentujemy częściowej sumy jako końcowego podsumowania dokumentu.

Zachowujemy mechanizm `CalculationComplete`.

Zatwierdzenie i wystawienie wymagają odpowiedniej walidacji biznesowej, z uwzględnieniem wcześniej uzgodnionych wyjątków dotyczących przyszłych kursów walut.

<a id="decyzja-2-6"></a>

### 2.6. Niepoprawny rabat globalny – wariant B

- Zachowujemy wartość wprowadzoną przez użytkownika.
- Wyświetlamy wartości pozycji przed zastosowaniem rabatu globalnego, jednoznacznie je oznaczając.
- Nie prezentujemy końcowego podsumowania faktury.
- Pozwalamy zapisać projekt.
- Blokujemy zatwierdzenie i wystawienie.
- Nie ograniczamy ani nie korygujemy automatycznie rabatu.
- Analogiczne zasady obowiązują, jeżeli nie można poprawnie rozdzielić rabatu globalnego.

<a id="decyzja-2-7"></a>

### 2.7. Dokładność alokacji rabatu globalnego – wariant C

- Dążymy do uzyskania dokładnej kwoty rabatu określonej przez użytkownika.
- Zachowujemy uzgodnione reguły proporcjonalnej alokacji, obliczania VAT i zaokrąglania.
- Jeżeli dokładna alokacja jest rzeczywiście niemożliwa, proponujemy najbliższą osiągalną kwotę.
- Zmiana kwoty wymaga świadomej akceptacji użytkownika.
- Do czasu akceptacji blokujemy zatwierdzenie i wystawienie.
- Nie zmieniamy automatycznie wartości rabatu.
- Różnica jednego grosza nie może być usprawiedliwieniem niedoskonałości algorytmu.
- Przygotujemy testy przypadków granicznych, w tym mieszanych stawek i metod obliczania VAT.

<a id="decyzja-2-8"></a>

### 2.8. Kalkulator frontend i backend – wariant C

- Implementujemy kalkulator zarówno w backendzie, jak i frontendzie.
- Backend jest nadrzędnym źródłem wyników.
- Frontend zapewnia natychmiastowe obliczenia podczas edycji.
- Backend wykorzystuje C# decimal oraz istniejący mechanizm FinancialMath.
- Frontend wykorzystuje arytmetykę dziesiętną o kontrolowanej precyzji.
- Preferowana biblioteka frontendowa to decimal.js, po weryfikacji jej przydatności.
- Nie wykorzystujemy standardowego typu JavaScript number do obliczeń finansowych.
- Zachowujemy ExactDecimal w komunikacji API.
- Przygotowujemy wspólne referencyjne przypadki testowe JSON dla testów .NET i React.
- W przypadku rozbieżności wyniki backendu są nadrzędne.
- Rozbieżności traktujemy jako potencjalny błąd implementacji i odpowiednio sygnalizujemy użytkownikowi.

<a id="decyzja-2-9"></a>

### 2.9. Przechowywanie wyników obliczeń – wariant B

Zapisujemy:

- dane wejściowe,
- obliczone wartości pozycji,
- podsumowania według stawek VAT,
- końcowe sumy dokumentu,
- wersję algorytmu obliczeniowego.

Backend samodzielnie oblicza wartości przy zapisie zmienionych danych wpływających na obliczenia.

Dane wejściowe i wyniki zapisujemy w jednej transakcji.

Nie ufamy wynikom obliczeń przesłanym przez frontend.

Odczyt faktury nie powoduje automatycznego przeliczania.

Zachowujemy historyczne wyniki wystawionych faktur, z wyjątkiem wcześniej uzgodnionej, świadomej i dozwolonej edycji faktur wystawionych poza KSeF.

Niekompletne wyniki zapisujemy jako null zgodnie z decyzjami 2.5 i 2.6.

<a id="decyzja-2-10"></a>

### 2.10. Model przechowywania danych – wariant C

Zachowujemy model mieszany:

- Kolumny SQL dla danych wykorzystywanych do filtrowania, sortowania, raportowania i indeksowania.
- Tabele relacyjne dla kolekcji wymagających niezależnego przetwarzania, relacji i kontroli integralności.
- Typowany JSON dla złożonych struktur stanowiących integralną część dokumentu.

Nie przenosimy istniejących struktur JSON do tabel relacyjnych bez konkretnego uzasadnienia.

Uwzględniamy przyszłe potrzeby modułów księgowych i raportowych.

<a id="decyzja-2-11"></a>

### 2.11. Wersjonowanie struktur JSON – wariant C

- Wersjonujemy selektywnie struktury historyczne.
- Dotyczy to przede wszystkim snapshotów zatwierdzenia i wystawienia.
- Wykorzystujemy istniejące mechanizmy wersjonowania.
- W miarę możliwości rozszerzamy struktury o opcjonalne właściwości.
- Nie zmieniamy znaczenia istniejących właściwości bez odpowiedniej migracji.
- Nie modyfikujemy automatycznie historycznych snapshotów.
- Niekompatybilne zmiany danych roboczych obsługujemy przez migracje.
- Nie budujemy obecnie uniwersalnego mechanizmu obsługi wszystkich historycznych wersji JSON.

<a id="decyzja-2-12"></a>

### 2.12. Organizacja kontraktów API – wariant C

- Jeden GET pobierający cały edytowalny dokument.
- Jeden PUT zapisujący wszystkie dane biznesowe istniejącego dokumentu.
- Tworzenie dokumentu zgodnie z kontraktem API ustalonym w etapie 3.
- Atomowy zapis, walidacja, obliczenia i kontrola wersji.
- Osobne operacje przesyłania załączników plikowych.
- Osobne operacje biznesowe dotyczące zatwierdzania, cofania zatwierdzenia, wystawiania, anulowania i kopiowania.
- Historia operacji i szczegóły wysyłki pobierane na żądanie.
- Uproszczone DTO listy faktur bez pobierania pełnych pozycji i snapshotów.
- Autosave zapisuje cały dokument biznesowy.

<a id="decyzja-2-13"></a>

### 2.13. Potwierdzone odrzucenie faktury online – wariant B

Dotyczy faktury online z tymczasową rezerwacją numeru.

Po jednoznacznym potwierdzeniu odrzucenia przez KSeF:

- pozostawiamy DocumentStatus Approved,
- ustawiamy KsefStatus Rejected,
- zwalniamy tymczasową rezerwację numeru,
- zachowujemy historię wysyłki i przyczynę odrzucenia.

Użytkownik wybiera operację „Popraw fakturę”, która przywraca dokument do stanu Draft.

Ponowne wystawienie wymaga nowej rezerwacji numeru.

Nie ponawiamy automatycznie wysyłki faktury odrzuconej z powodu błędów jej treści.

Nie stosujemy tej procedury do faktur offline, faktur z nieodwołalnie nadanym numerem ani operacji o nieznanym wyniku.

<a id="decyzja-2-14"></a>

### 2.14. Nowe ostrzeżenia podczas automatycznego wystawiania – wariant C

Rozróżniamy:

- ostrzeżenia informacyjne,
- ostrzeżenia wymagające akceptacji.

Nowe ostrzeżenia informacyjne nie blokują automatycznego wystawienia.

Nowe ostrzeżenia wymagające akceptacji wstrzymują wystawienie, powodują powiadomienie i oznaczenie dokumentu jako wymagającego interwencji.

Klasyfikację jednoznacznie określa walidator.

Błędy walidacji zawsze blokują wystawienie.

Zmiana danych kontrahenta w kartotece nie powinna sama w sobie blokować wystawienia faktury wykorzystującej zatwierdzony snapshot.

Nowe istotne ostrzeżenie dotyczące chronologii numeracji wymaga decyzji użytkownika.

<a id="decyzja-2-15"></a>

### 2.15. Zapamiętywanie zaakceptowanych ostrzeżeń – wariant C

- Zapisujemy kody ostrzeżeń i ich istotne parametry biznesowe.
- Akceptacje przechowujemy w snapshocie zatwierdzenia.
- Użytkownik akceptuje ostrzeżenia zbiorczo.
- Nie wymagamy indywidualnego potwierdzania ani uzasadniania każdego ostrzeżenia.
- Zmiana istotnych okoliczności wymaga ponownej akceptacji.
- Zmiana samej treści komunikatu lub tłumaczenia nie unieważnia akceptacji.
- Nie tworzymy osobnej tabeli historii ostrzeżeń.

<a id="decyzja-2-16"></a>

### 2.16. Historia zmian dokumentu – wariant C

Stosujemy selektywną historię operacji biznesowych.

Rejestrujemy między innymi:

- utworzenie projektu,
- zatwierdzenie,
- cofnięcie zatwierdzenia,
- wystawienie,
- dozwoloną edycję wystawionej faktury,
- anulowanie,
- zmianę trybu wystawienia.

Nie tworzymy historycznej wersji przy każdym ręcznym zapisie projektu ani autosave.

Rejestrujemy użytkownika, datę, rodzaj operacji i dane potrzebne do odtworzenia jej przebiegu.

Rozróżniamy operacje automatyczne i ręczne.

Przy dozwolonej edycji wystawionej faktury poza KSeF zachowujemy pełne snapshoty przed zmianą i po zmianie.

Historia jest dostępna wyłącznie do odczytu.

Historia wysyłki do KSeF pozostaje niezależna.

<a id="decyzja-2-17"></a>

### 2.17. Identyfikatory pozycji – wariant C

- Każda pozycja posiada trwały GUID generowany już podczas dodawania w React.
- Kolejność pozycji przechowujemy niezależnie od GUID.
- Zmiana kolejności nie zmienia identyfikatora.
- Powielanie pozycji i kopiowanie faktury generują nowe identyfikatory.
- Powiązania z dodatkowymi informacjami, kosztami VAT marża i przyszłymi dokumentami wykorzystują GUID.
- Numer pozycji w XML FA(3) wynika z kolejności pozycji.
- Backend kontroluje unikalność identyfikatorów oraz przynależność istniejących pozycji do właściwego dokumentu.
- Kolejne zapisy i autosave nie zmieniają identyfikatorów.

<a id="decyzja-2-18"></a>

### 2.18. Uprawnienia do operacji – ostatecznie wariant B

UWAGA: wcześniejszy wybór wariantu C dotyczącego grup uprawnień został przez użytkownika wycofany.

Obowiązuje wariant B – niezależne uprawnienia do poszczególnych operacji.

Przewidujemy niezależne uprawnienia do:

- odczytu faktur,
- tworzenia i edycji projektów,
- usuwania projektów,
- zatwierdzania faktur,
- cofania zatwierdzenia,
- wystawiania faktur,
- edycji wystawionych faktur poza KSeF,
- anulowania faktur,
- zarządzania seriami numeracji,
- rozliczania VAT marża.

Uprawnienia obowiązują w kontekście konkretnego tenanta.

Backend zawsze weryfikuje uprawnienia.

Frontend dostosowuje dostępność operacji do uprawnień.

Uprawnienie do edycji wystawionej faktury nie zastępuje ustawień tenanta i użytkownika zezwalających na taką edycję.

Uprawnienia xKsef są niezależne od uprawnień KSeF.

Należy zweryfikować możliwość wykorzystania istniejącego TenantPermissionService.

Nie budujemy obecnie kompletnego interfejsu zarządzania uprawnieniami.

Nie wprowadzamy wcześniej rozważanego podziału na grupy uprawnień.

<a id="decyzja-2-19"></a>

### 2.19. Rozdzielenie informacji wewnętrznych – wariant B

- Oddzielne struktury danych wewnętrznych i danych przeznaczonych dla nabywcy.
- Koszty i rozliczenia VAT marża stanowią dane wewnętrzne.
- Dedykowane modele eksportowe XML KSeF i PDF.
- Jawne mapowanie wyłącznie dozwolonych właściwości.
- Nowe właściwości modelu domenowego nie trafiają automatycznie do eksportu.
- Niezależna kontrola uprawnień do informacji wewnętrznych.
- Testy bezpieczeństwa potwierdzające brak ujawniania informacji wewnętrznych.

Nie polegamy wyłącznie na filtrowaniu wspólnej kolekcji za pomocą flagi widoczności.

<a id="decyzja-2-20"></a>

### 2.20. Poświadczenia KSeF przy automatycznym wystawianiu – wariant B

- Zapamiętujemy identyfikator użytkownika zatwierdzającego fakturę.
- W momencie wystawienia wykorzystujemy jego aktualne, ważne poświadczenia dla danego tenanta.
- Nie wiążemy zatwierdzenia na stałe z konkretnym tokenem lub certyfikatem.
- Wymiana poświadczeń nie wymaga ponownego zatwierdzania faktur.
- Weryfikujemy aktualne uprawnienia użytkownika w xKsef i KSeF.
- Nie wykorzystujemy automatycznie poświadczeń innego użytkownika.
- Brak dostępu, uprawnień lub ważnych poświadczeń wstrzymuje wystawienie i powoduje powiadomienie.

Otwartą kwestią techniczną pozostaje możliwość pracy CredentialService bez interaktywnego logowania użytkownika, również po restarcie środowiska.

Nie przedstawiaj tej możliwości jako potwierdzonej.

<a id="decyzja-2-21"></a>

### 2.21. Odbiorcy powiadomień – wariant C

- Domyślnym odbiorcą jest użytkownik zatwierdzający fakturę.
- Administrator może wskazać dodatkowych odbiorców w ramach tenanta.
- Jeżeli użytkownik zatwierdzający utraci dostęp do tenanta, powiadomienia otrzymują administratorzy zamiast niego.
- Powiadomienia nie nadają dodatkowych uprawnień do dokumentów.
- Podstawowym kanałem są powiadomienia wewnątrz aplikacji.
- E-mail stanowi kanał opcjonalny.
- Ograniczamy powtarzające się powiadomienia dotyczące tego samego problemu.

Szczegółową konfigurację i implementację pozostawiamy do etapu 14.

<a id="decyzja-2-22"></a>

### 2.22. Równoległe wystawianie faktur – wariant B

- Blokada na poziomie licznika numeracji w ramach tenanta zamiast całego tenanta.
- Serie korzystające ze wspólnego licznika wykorzystują wspólną blokadę.
- Niezależne liczniki mogą być obsługiwane równolegle.
- Nie utrzymujemy blokady transakcyjnej SQL podczas komunikacji z KSeF.
- Trwała rezerwacja numeru zabezpiecza licznik.
- Nieznany wynik wysyłki blokuje dalsze przydzielanie numerów w danym liczniku, ale nie blokuje innych niezależnych liczników.
- Zachowujemy bazodanową kontrolę unikalności numerów.

Wykorzystujemy istniejący InvoiceNumberingService i repozytorium numeracji w możliwie szerokim zakresie.

<a id="decyzja-2-23"></a>

### 2.23. Idempotencja operacji biznesowych – wariant B

Stosujemy trwały OperationId dla operacji biznesowych wymagających idempotencji, w tym:

- tworzenia projektu,
- kopiowania faktury,
- zatwierdzania,
- wystawiania,
- anulowania,
- zmiany serii wymagającej utworzenia nowego dokumentu,
- automatycznego wystawiania.

Ponowienie tej samej operacji z identycznym identyfikatorem i danymi nie powoduje ponownego wykonania skutków biznesowych.

Backend zwraca wcześniejszy wynik lub informację, że operacja nadal trwa.

Użycie tego samego identyfikatora z innymi danymi powoduje odrzucenie żądania.

Mechanizm działa po restarcie aplikacji i przy wielu instancjach API.

Zachowujemy izolację tenantów i kontrolę uprawnień.

Wykorzystujemy istniejący mechanizm OperationId stosowany przy rezerwacji numerów.

Zwykły zapis istniejącego projektu nadal wykorzystuje kontrolę wersji dokumentu.

<a id="decyzja-2-24"></a>

### 2.24. Identyfikatory faktur – wariant B

- React generuje GUID faktury przy rozpoczęciu tworzenia dokumentu.
- Samo otwarcie formularza nie tworzy rekordu w bazie.
- GUID pozostaje niezmienny przez cały cykl życia dokumentu.
- Kopiowanie faktury generuje nowy GUID.
- Backend sprawdza unikalność identyfikatora, uprawnienia i izolację tenantów.
- GUID jest identyfikatorem technicznym niezależnym od numeru faktury i numeru KSeF.
- Dokumenty tworzone bezpośrednio przez backend otrzymują GUID wygenerowany przez backend.
