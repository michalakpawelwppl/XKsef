# xKsef — specyfikacja funkcjonalna faktur sprzedaży

> **Aktualny status odbiorowy — decyzja właściciela 2026-12-28:** 6A–6E oraz cały etap 6 formalnie zaakceptowane i zamknięte; **baseline 6507/6507 (+35 do 6D, +747 do etapu 5)**. [Raport formalnej akceptacji 6E i etapu 6](Stage6EAcceptance20261228.md), [pięć pozostających otwartych Low i formalne zamknięcia](OpenFindings.md). A1–A6 i PLAN-R01–R05 zachowane; bez zmiany wymagań funkcjonalnych. Wcześniejsze sprzeczne statusy poniżej są historyczne. 4B-B pozostaje Deferred, WPF poza rozwojem i obowiązkową regresją z nienaprawionymi problemami. Kolejnego etapu ani jego planu nie rozpoczęto.

> Aktualny stan: decyzja właściciela 2026-12-13 i implementacja uproszczenia 5A. Poniższe starsze statusy i wymagania prawne są historią; nadrzędny zapis na końcu dokumentu. 5A nieodebrany, bez 5B–5D.

> **5A po realizacji L1–L3 — 2026-12-12:** właściciel formalnie zaakceptował L1 (wariant C), L2 i L3; wymagania w §29 specyfikacji. Pełny zakres weryfikacji od 2026-01-01 + ogłoszone zmiany przyszłe i istotne wcześniejsze przepisy, bez pełnej rekonstrukcji historii od 2004. Zachowano wszystkie 14 kodów, dane historyczne i wcześniejsze decyzje A1–B4. Uzupełniono macierz, dane, cztery wyniki interpretacji oraz dowody powiązane z wydaniem. [Bieżący raport i kryteria](ReferenceData5A.md). **5A zaimplementowany i zweryfikowany, gotowy do niezależnego audytu; nie jest formalnie odebrany.** 5B–5D nierozpoczęte. Baseline 5739/5745, wyjątek WPF i odłożone ustalenia bez zmian. Poniższe wcześniejsze statusy są historią.


> **Etap 5 — decyzje właściciela A1–A3 i B1–B4 zaakceptowane, 2026-12-12.** Obowiązuje §28 poniżej, nadrzędny w zmienionych kwestiach wobec wcześniejszych zapisów. Maksymalnie jedna opcjonalna podstawa zwolnienia na pozycji; różne pozycje mogą mieć różne podstawy. Plan 5A–5D jest propozycją techniczną do akceptacji, bez rozpoczęcia implementacji i bez odbioru etapu 5. Formalny baseline pozostaje 5739/5745 z sześcioma zaakceptowanymi błędami schowka WPF. Aktualny punkt wznowienia: akceptacja planu, następnie osobne zlecenie 5A. Poniższe wpisy odbioru etapu 4 opisują stan historyczny.

> **Formalny odbiór 4C i zamknięcie etapu 4 — 2026-12-12.** Właściciel zaakceptował 4C, późniejsze UX oraz rozwiązane 4C-AUD-R01–R04. Baseline odbiorowy **5739/5745**, 6 błędów schowka WPF objętych wyłącznie zaakceptowanym wyjątkiem, 0 pominięć; nie jest to całkowicie zielona regresja. 4C-REAUD-R01 otwarte Low do wznowienia 4B-B (Deferred); OPT1-AUD-R01 otwarte nieblokujące. Rozwój WPF tymczasowo wstrzymany, priorytet React i backend. Następny krok: analiza nierozpoczętego etapu 5 „Centralne słowniki VAT i walut”; bez rozpoczynania go w odbiorze. Pełne rozstrzygnięcia w końcowym rozdziale SalesInvoiceImplementationPlan.md. Wcześniejsze sprzeczne statusy poniżej są historią.

> **4C — zaimplementowany i zweryfikowany, 2026-12-05:** decyzja 4C.1 (wariant A) zrealizowana jako jeden pakiet kalkulatora React i ręcznego formularza podstawowego Draft przed etapami 5–6; uzupełnienia pozostają w etapie 7. Weryfikacja 5601/5601 (4657 .NET, 13 GUS offline, 743 React, 188 Playwright), bez błędów i pominięć. Gotowy do niezależnego audytu i odbioru wizualnego, bez formalnej akceptacji. Formalny baseline 5223/5223 bez zmian. 4B-B Deferred; etapy 5–7 nierozpoczęte. Szczegóły w końcowym rozdziale planu. Starsze wskazania nierozpoczętego 4C opisują historię.

> **Formalne zamknięcie 4B-C — 2026-12-05:** właściciel formalnie zaakceptował i zamknął kompletny pakiet wraz z niezależnym audytem bez błędów blokujących. Obowiązuje `sales-v4`. Nowy formalny baseline: **5223/5223** (.NET 4646, GUS offline 13, React 400, Playwright 164), **+283** względem 4940, zero błędów i pominięć. **4BC-AUD-R01 informacyjne, rozstrzygnięte i zamknięte; 4BC-AUD-R02 Low, nieblokujące, zaakceptowane do ponownej oceny w 4C.** 4B-B pozostaje **Deferred**. **Następny punkt wznowienia: analiza 4C — kalkulator i formularz faktury sprzedaży w React; nierozpoczęta.** Wcześniejsze zapisy o oczekiwaniu na audyt/odbiór i baseline 4940 opisują historię. Szczegóły odbioru na końcu dokumentu.

> **Historyczny stan implementacji 4B-C przed odbiorem — 2026-12-05:** obowiązują decyzje właściciela 4B-C.1/4B-C.2 z 2026-12-04, opisane na końcu dokumentu. Implementacja `sales-v4` przeszła pełną regresję **5223/5223** i jest gotowa do niezależnego audytu, bez formalnego odbioru. Baseline **4940/4940**, 4B-B **Deferred**, 4C nierozpoczęty. Poniższe wcześniejsze zapisy o nierozpoczętym 4B-C są historyczne.

> **Stan po odłożeniu 4B-B — 2026-12-04 (historyczny):** decyzją właściciela rabaty globalne oraz 4B-B są **ODŁOŻONE (Deferred)**. 4B-A pozostaje formalnie zamknięty, baseline **4940/4940**, B2 i sales-v3-4ba bez zmian. Następny punkt wznowienia: **4B-C, nierozpoczęty**. Formularz React w 4C nie udostępnia rabatów globalnych. Szczegóły i archiwum analizy 4B-B na końcu dokumentu.

> **Formalne zamknięcie 4B-A — 2026-12-04:** właściciel formalnie zaakceptował i zamknął pakiet, wraz z poprawkami AUD-R01/AUD-R02 i rozstrzygniętymi ograniczeniami nieblokującymi. REAUD-M01 zamknięte po pełnej regresji **4940/4940**, bez błędów i pominięć. Nowy formalny baseline: **4940**. Obowiązuje B2 i sales-v3-4ba. Historyczny punkt wznowienia po odbiorze: 4B-B; aktualnie pakiet odłożony po etapie matematycznym, a następny jest 4B-C. Wcześniejsze statusy oczekiwania na odbiór oraz baseline 4778 opisują historię.

> **Aktualizacja wymagań 4A:** obowiązuje nadrzędna decyzja B2 opisana na końcu dokumentu: wspólna metoda VAT dokumentu, bez alokacji różnic na pozycje. 4A formalnie zaakceptowany i zamknięty 2026-12-04. Historyczny baseline odbioru 4A: 4778/4778; bieżący formalny baseline 4940/4940 i punkt wznowienia podano powyżej. Szczegóły odbioru na końcu dokumentu.

Wersja 2.2 — 2026-11-29. Zakres: uzgodnienia funkcjonalne; przed implementacją wymagana weryfikacja FA(3), prawa i istniejącego kodu. Pierwszy obsługiwany typ: faktura podstawowa. Korekty, zaliczki i rozliczenia stanowią dalsze rozszerzenia.

Wersja 2.2 zachowuje wcześniejsze wymagania i 24 decyzje etapu 2 (§26), dodając 71 zaakceptowanych decyzji etapu 3 (§27, podetapy 3.1–3.9). Nowe decyzje mają pierwszeństwo w zmienionych kwestiach, następnie decyzje etapu 2, a w pozostałym zakresie §20–24 przed starszymi zapisami. **Historyczna nota wydania 2.2:** projektowanie techniczne etapu 3 zakończono; to model docelowy, nie implementacja. Pakiet 3A przygotowuje dokumentację do akceptacji i commita; 3B–3F nie rozpoczęto. Aktualnie etapy 3/3F, OPT1, 4A i 4B-A są formalnie zamknięte; obowiązują decyzje B2 i końcowy wpis odbioru 4B-A. Otwarte bramki prawne i techniczne pozostają w mocy.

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
- Nazwa, typ towar/usługa, opcjonalny indeks, jednostka, domyślna stawka VAT, kody klasyfikacyjne, opis, aktywność. Historycznie przewidywana metoda VAT produktu nie wybiera metody dla pozycji; po B2 metoda jest wspólna dla dokumentu.
- Opcjonalna cena domyślna osobno dla każdej waluty (maksymalnie jedna na walutę), netto lub brutto. Brak automatycznej konwersji.
- Autouzupełnianie po nazwie, indeksie, GTIN; dialog wielokrotnego wyboru. Dopuszczalne pozycje ręczne spoza kartoteki. Snapshot danych produktu.
- Powtórzony ProductId: wybór zwiększenia ilości istniejącej pozycji, dodania nowej lub anulowania; przy wielu pasujących pozycjach wybór konkretnej. Zwiększenie ilości zachowuje parametry istniejącej pozycji.

## 4. Pozycje i obliczenia
- AG Grid Community: edycja bezpośrednia i dialog szczegółów. Kolumny: Lp., nazwa, jednostka, ilość, cena, typ ceny, stawka VAT, rabat, netto, VAT, brutto, warunkowa data sprzedaży, szczegóły. Metoda VAT jest wspólna dla dokumentu (B2).
- Szczegóły: opcjonalny indeks, GTIN, PKWiU, CN, PKOB, GTU i procedury; zakres zgodny z FA(3) do weryfikacji.
- Typ wprowadzanej ceny netto/brutto jest niezależny dla każdej pozycji. Jedna metoda VAT dokumentu: od netto/brutto pozycji albo od sum netto/brutto według stawek. B2 zastępuje wcześniejszy wybór metody per pozycja.
- Rabat pozycji: procent, kwota na jednostkę albo kwota całej pozycji; jeden typ naraz, domyślnie 0%, procent 0–100, przed VAT.
- **Odłożone poza aktualną wersję (decyzja 2026-12-04):** rabat globalny procentowy lub kwotowy netto/brutto, rozdzielany proporcjonalnie po rabatach indywidualnych; zachować oba rodzaje rabatu. Rozdział metodą największych reszt, remis według kolejności pozycji; mapowanie FA(3) do weryfikacji.
- Precyzja proponowana: ilość 6, cena jednostkowa 8, procent 4, rabat jednostkowy 8, kwoty 2, kurs wewnętrzny o wysokiej precyzji, limit eksportu do weryfikacji. Wyświetlanie dynamiczne, cena co najmniej 2 miejsca; wejście przecinek/kropka, polski format. Zweryfikować limity schematu, bazy i walut. Backend decimal i autorytatywne obliczenia, frontend arytmetyka dziesiętna bez błędów binarnych; bez przedwczesnych zaokrągleń.
- Domyślne parametry pozycji: jawny wybór > kartoteka > użytkownik w tenancie > tenant > aplikacja. Typ ceny, stawka VAT, jednostka, ilość, typ rabatu. Metoda VAT nie jest parametrem pozycji (B2 zastępuje wcześniejszy zapis).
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
- Grupowanie według występujących stawek VAT; metody pozycyjne sumują wyniki pozycji, metody sumacyjne obliczają VAT od sum odpowiednich podstaw według stawek. Podsumowanie jest podstawą kwoty do zapłaty. Dopuszczalne różnice VAT/netto/brutto względem sum pozycji nie są alokowane ani traktowane jako błąd lub niekompletność (B2). Tylko do odczytu.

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
- Niezależny nullable KsefStatus: NotRequired, Pending, Processing, Accepted, Rejected, ActionRequired; niezależne nullable InvoiceIssueMode i logiczne IsKsefRequired (2.3, 3.1.1–3.1.15). Nowy Draft ma KsefStatus=null i InvoiceIssueMode=null. Status dokumentu nie przesądza o prawnej dacie wystawienia; przejścia określają decyzje 3.1.
- Draft bez ostatecznego numeru i wysyłki. IsKsefRequired domyślnie z tenanta (nowy tenant true), bez aktualizacji istniejących dokumentów po zmianie ustawienia. Zatwierdzenie: Approved/Pending/null przy obowiązku KSeF lub Approved/NotRequired/null bez niego, bez finalnych numerów (3.1.1–3.1.2). Cofnięcie według 3.1.9 przywraca Draft/null/null, zachowuje historię i wycofuje oczekujące zadania.
- Online preferowany; pozostałe tryby zgodnie z sekcją 23. System proponuje tryb, waliduje i audytuje decyzję. Automatyczny online domyślny, opcjonalny ręczny. Harmonogram per tenant, domyślnie 08:00, w planowanym dniu.
- Kolejność: planowana data, czas zatwierdzenia, ID; ręczne wystawienie może wyprzedzić kolejkę.
- Automatyczne przejście online→offline wyłącznie po analizie i ponowieniach, z opt-in tenanta (domyślnie wyłączone). Gdy wyłączone, ponawiać online w tym samym dniu; po końcu dnia ActionRequired, bez automatycznego wystawienia następnego dnia ze starą datą. Offline obowiązkowe automatyczne ponowienia rejestracji.
- Jeden przycisk Wystaw. Dziś: natychmiastowy proces. Przyszłość: jeden dialog z datą, informacją o rozpoczęciu wystawiania i nadawania numeru w tym dniu oraz warunkową informacją o próbie wysyłki do KSeF. Trzy przyciski: Anuluj (bez zmian), Wystaw z datą bieżącą (zmiana daty, przeliczenie i walidacja), Zatwierdź wystawienie z datą przyszłą (zapis Approved, bez numeru i wysyłki). Bez osobnego przycisku zatwierdzania na formularzu.
- Zapisz projekt oraz Zapisz i zamknij zapisują Draft. Wystawienie/zatwierdzenie nie wymaga wcześniejszego ręcznego zapisu. Każde wystawienie przechodzi przez Approved i snapshot zatwierdzenia; natychmiastowe wymaga prawa wystawiania, bez dodatkowego prawa zatwierdzania do przyszłego wystawienia (3.1.3). Operacje połączone wymagają także praw tworzenia/edycji; nieudana walidacja przed zatwierdzeniem nie zapisuje automatycznie zmian (3.3.6).

## 10. Numeracja
- Numer nigdy nie jest ręcznie edytowany. Aktywna seria domyślna per typ, możliwość wyboru innej aktywnej; jedna seria może współdzielić licznik wielu typów. Domyślnie FV dla podstawowych/zaliczkowych/rozliczeniowych, FK dla korekt.
- Nazwa/prefiks, format i liczba cyfr, reset roczny lub brak resetu, aktywność, numer początkowy domyślnie 1 (niezmienny po pierwszym użyciu w okresie). Zmiana formatu działa na przyszłość bez resetu i duplikatów, z historią. Użytej serii nie usuwać.
- Nowa online: tymczasowa rezerwacja, podczas wysyłki Approved/Processing/Online; przyjęcie atomowo finalizuje rezerwację/numer, zapisuje numer KSeF i Issued/Accepted/Online (3.1.4). Odrzucenie zwalnia tylko tymczasową rezerwację, nieznany wynik ją utrzymuje. Offline: numer nieodwracalny przy wystawieniu, ponowienia z tym samym numerem (3.1.5). OutsideKsef/TotalFailure: numer finalny przy wystawieniu (3.1.6–3.1.7). Późniejsza wysyłka OutsideKsef nie zwalnia finalnego numeru nawet po odrzuceniu (3.1.8).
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
- Wspólny wynik walidacji domeny/Application/API zawiera stabilny kod, poziom, komunikat i parametry, wskazanie pola lub LineId oraz wymóg akceptacji (3.2.3). Kontrakt błędów HTTP określa 3.3.5; błędy biznesowe Draft mogą towarzyszyć poprawnej odpowiedzi zapisu. Uprawnienia i współbieżność są weryfikowane odrębnie.
- Na bieżąco, centralna lista błędów/ostrzeżeń/informacji z przejściem do pola, rozwinięciem sekcji i wskazaniem komórki. Bez czerwonych błędów na nietkniętym pustym formularzu i bez API per klawisz.
- Draft może być niekompletny lub niepoprawny biznesowo, również z niepoprawną ilością lub rabatem; integralność, zakresy techniczne, bezpieczeństwo i kontrola wersji obowiązują. Poprawne pozycje zachowują wyniki, nieobliczalne wyniki mają null, bez częściowej sumy przedstawianej jako końcowa; CalculationComplete pozostaje (2.5–2.6). Approved wymaga walidacji możliwej w chwili zatwierdzenia z wyjątkiem przyszłego kursu z §21; wystawienie ponownej walidacji. Backend autorytatywny.
- Ostrzeżenia akceptuje się zbiorczo, bez osobnych potwierdzeń i uzasadnień. Snapshot zatwierdzenia zachowuje kody i istotne parametry, nie sam tekst komunikatu (2.15). Walidator rozróżnia informacyjne i wymagające akceptacji: nowe informacyjne nie blokują automatu, wymagające akceptacji wstrzymują go i powodują powiadomienie/interwencję (2.14). Nowa istotna chronologia numeracji wymaga decyzji; sama zmiana kartoteki przy zatwierdzonym snapshocie nie blokuje. Przyczyna ręcznego kursu pozostaje osobnym zagadnieniem do doprecyzowania.

## 14. Zapis, współbieżność i usuwanie
- Autosave Draft oraz odrębnego projektu korekty technicznej po pierwszym ręcznym zapisie, debounce proponowane 5 s, tylko gdy wystąpiły zmiany, na serwerze, nie localStorage; zapis całego dokumentu biznesowego w jednym PUT z kontrolą wersji (2.12). Błąd nie usuwa danych formularza.
- Blokada edycji między użytkownikami i kartami (lease, proponowane odnowienie 30 s, wygaśnięcie 120 s); inne sesje tylko odczyt. Utrata blokady uniemożliwia zapis, zachowuje lokalne dane. Niezależna kontrola wersji backendu.
- Fizyczne usuwanie wyłącznie Draft, z potwierdzeniem, uprawnieniem i RowVersion; Approved po dozwolonym cofnięciu, Issued/Cancelled nigdy. Blokada innej sesji uniemożliwia usunięcie. Usunąć integralne dzieci projektu i kontrolowanie pliki, nie kartoteki/konfigurację numeracji; zachować historię biznesową i rejestr idempotencji (3.7.9). Bez kosza i wpływu na rzeczywiście wykorzystaną numerację. Powtórzenie OperationId tworzenia nie odtwarza usuniętego projektu (3.6.7).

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
- Ilość do 6, cena do 8, procent do 4 miejsc; obliczenia bez wczesnego zaokrąglania. Po rabatach zaokrąglić podstawę pozycji (netto lub brutto według metody), VAT, wyprowadzić pozostałą kwotę; dla PLN 2 miejsca, MidpointRounding.AwayFromZero. Metody pozycyjne sumują pozycje; sumacyjne zaokrąglają zsumowaną podstawę grupy i wyliczają jej VAT, bez korekt pozycji (B2). Precyzja walut według ISO 4217 z ograniczeniami FA(3); nie zaokrąglać po cichu przy eksporcie.
- **Wymaganie przyszłościowe, odłożone poza odbiór 4B-C/4C:** rabat globalny rozdzielić po indywidualnych, proporcjonalnie w wybranej podstawie netto/brutto, metodą największych reszt; suma ma odpowiadać rabatowi docelowemu. Zachować wspólną metodę VAT dokumentu oraz niezależny typ ceny pozycji (B2). Dokładna wykonalność przy mieszanych typach cen i stawkach wymaga analizy i testów. Przy rzeczywistej niemożliwości proponować najbliższą osiągalną kwotę wyłącznie do świadomej akceptacji; do tego czasu brak końcowych sum, blokada zatwierdzania/wystawiania i możliwość zapisu Draft z oznaczonymi wynikami przed rabatem globalnym (2.6–2.7). Nie zmieniać rabatu automatycznie; różnica grosza nie usprawiedliwia błędu algorytmu.
- Zmiana stawki zachowuje cenę wpisaną, jej typ, metodę VAT i parametry rabatu. Zmiana typu ceny przelicza cenę w celu zachowania wartości ekonomicznej; zmiana metody VAT zachowuje dane wejściowe i dopuszcza różnice groszowe. Rewalidować płatności, nie zmieniać wpłat.
- Centralny słownik stawek VAT z kodem FA(3), wartością, opisem, okresem obowiązywania; tenant wybiera dostępne stawki, kolejność system/tenant/użytkownik, reset. Bez własnych stawek. Snapshot. Dokładne kody i okresy do sprawdzenia.
- Centralny słownik podstaw zwolnienia plus tekst własny; maksymalnie jedna opcjonalna podstawa (rodzaj i treść) na pozycji, różne podstawy na różnych pozycjach. Wspólny model i trzy stany domyślności według §28 A2/A3; snapshot i wymagalność według B3. Nie implementujemy kolekcji podstaw na pozycji.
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
- Późniejsza wysyłka OutsideKsef zachowuje Issued i finalny numer także po odrzuceniu; InvoiceIssueMode pozostaje OutsideKsef do akceptacji, tryb docelowy jest zapisany w operacji. Dopiero akceptacja zmienia tryb; zachować pierwotny w historii. Moment zmiany IsKsefRequired wymaga nadal analizy prawnej (3.1.8).
- Offline24/OfflineMaintenance/OfflineFailure: jedna transakcja nadaje nieodwracalny numer, aktualizuje licznik, zapisuje Issued/Pending, tryb, snapshot wystawienia, pierwotny XML/hash, trwałe zadanie wysyłki i historię (3.1.5). TotalFailure jest odrębny: Issued/NotRequired/TotalFailure przy IsKsefRequired=true, finalny numer i snapshot/podstawa trybu, bez zadania wysyłki, edycji i anulowania; legalność pozostaje bramką (3.1.6).
- ActionRequired zachowuje wiele ustrukturyzowanych przyczyn i polityki wznowienia (3.1.10–3.1.11). Automat wznawia planowane wystawienie online po ustaniu wszystkich przejściowych przyczyn i rewalidacji tylko w zaplanowanym dniu; nowa akceptacja ostrzeżeń, błędy biznesowe i upływ daty wymagają decyzji. Limit dnia nie dotyczy obowiązkowej wysyłki już wystawionych offline ani uzgadniania nieznanego wyniku; uzgadnianie nie jest ponowną wysyłką.
- InvoiceIssueMode nullable i niezależny od obu statusów, nowy Draft bez trybu (2.3). Wartości: Online, Offline24, OfflineMaintenance, OfflineFailure, TotalFailure, OutsideKsef. Rozróżniać ogłoszoną awarię/niedostępność od błędu komunikacji. Terminy robocze do potwierdzenia: offline24 następny dzień roboczy, niedostępność następny roboczy po zakończeniu, awaria 7 dni roboczych po zakończeniu, awaria całkowita bez późniejszej wysyłki. Uwzględnić zmiany terminów wskutek kolejnych zdarzeń.
- Offline wystawiona: zakaz edycji i anulowania (zastępuje wszystkie wcześniejsze odmienne ustalenia), obowiązkowa wysyłka tam gdzie wymagana. Zachować pierwotny XML i hash. Po odrzuceniu wyłącznie korekta techniczna zgodna z przepisami, nie merytoryczna; błędy merytoryczne obsługiwać fakturą korygującą po rejestracji pierwotnej. Zachować wersje XML i powiązania/hash. Szczegółowe warunki API i prawne zweryfikować.
- Potwierdzone odrzucenie nowej online z tymczasowym numerem: Approved/Rejected, zwolnienie rezerwacji, historia/przyczyna. „Popraw fakturę” → Draft i ponowne wystawienie z nową rezerwacją. Uściślenie 3.1.12 wobec 2.13: bez edycji można ponowić wyłącznie rozpoznane przyczyny techniczne niewymagające zmiany danych lub odpowiednio obsłużony konflikt numeracji, po rewalidacji daty, z nową rezerwacją i nową operacją. Błędy merytoryczne/nierozpoznane wymagają Draft. Brak automatycznego retry błędnej treści; algorytm obsługi konfliktu numeracji pozostaje do ustalenia przed wdrożeniem online. Nie dotyczy offline, finalnych numerów ani niepewnego wyniku.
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
- Niniejszy dokument jest specyfikacją zaakceptowanych wymagań, nie certyfikatem zgodności prawnej. Pierwszeństwo: decyzje etapu 3 (§27) w zmienionych kwestiach, następnie decyzje etapu 2 (§26), w pozostałym zakresie §20–24 przed starszymi zapisami. Szczegółowa analiza oficjalnego XSD, aktualnej ustawy i API nadal wymagana. Nie traktować wcześniejszych przybliżonych limitów jako zweryfikowanych.
- Generator FA(3) odrębny od domeny, UTF-8, invariant culture, daty ISO, walidacja oficjalnym XSD oraz niezależna walidacja podatkowa. Bez cichego skracania lub zaokrąglania. Oficjalne przykłady jako testy. Sprawdzić mapowanie wszystkich pól, limity, kody, zależności, precyzję kursów i kwot, możliwość użycia GUID jako UU_ID. Źródła: https://ksef.podatki.gov.pl/ oraz https://github.com/CIRFMF/ksef-docs ; aktualne przepisy w ISAP/ELI.
- Nadal otwarte: wykazanie zgodności algorytmów z przyjętymi regułami (mieszany VAT, VAT PLN, faktyczna wykonalność dokładnej alokacji), precyzja ECB i XML, terminy świąteczne, szczegóły ról/udziałów i MPP, bezpieczeństwo/limity/retencja/dostęp do załączników, legalność OutsideKsef i późniejszej wysyłki, granice technicznej naprawy offline, terminy/QR, przyczyna ręcznego kursu, domyślne sekcje kopiowania i zakres przyszłych rozrachunków. Zasady ostrzeżeń i odbiorcy są rozstrzygnięte w 2.14–2.15 i 2.21; szczegółowa implementacja pozostaje przyszła. Praca CredentialService bez logowania/po restarcie i procedura bezpiecznego usunięcia wyłącznie danych testowych wymagają weryfikacji. Nie zgadywać pozostałych kwestii z analiz.
- Etapy 1 i 2 zakończone. Etap 3 w toku: projekt techniczny zakończony, pakiet 3A przygotowuje dokumentację 2.2 do akceptacji i commita. Następny po odbiorze 3A jest 3B; nie rozpoczęto 3B–3F. W odpowiednim pakiecie porównać aktualny model, kontrakty i integracje z decyzjami. Teraz wyłącznie dokumentacja, bez kodu, testów, migracji, baz, commitów i wywołań usług.
- Obowiązuje zaakceptowana kolejność 17 etapów z [planu implementacji](SalesInvoiceImplementationPlan.md), bez zmiany jej przez starsze analizy. Każdy etap implementacyjny z testami i osobnym commitem po akceptacji i zleceniu operacji Git. Standardowe faktury przed VAT marża (16) i korektami/zaliczkami/rozliczeniowymi (17).

## 26. Zaakceptowane decyzje techniczne etapu 2

Decyzje 2.1–2.24 zostały zaakceptowane przez użytkownika. Zastępują starsze zapisy z późniejszymi uściśleniami etapu 3 (§27); nie wymagają ponownego uzgadniania wariantu. Pozostają wymaganiami do implementacji, nie deklaracją działania aplikacji. Nie znoszą bramek prawnych i warunków bezpieczeństwa, w szczególności przed usunięciem danych. W tym zadaniu nie wykonuje się operacji na bazach.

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

Uściślenie 3.7.8: ewentualne usunięcie wykonuje migracja EF Core, bez odrębnego skryptu SQL. To wąski wyjątek dla zweryfikowanych testowych danych, nie zgoda na kasowanie rzeczywistej historii ani rejestru idempotencji przy zwykłym usuwaniu Draft (3.7.9).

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

Dozwolone kombinacje, przejścia i momenty nadawania wartości określają zaakceptowane decyzje 3.1.1–3.1.15. Pozostają do implementacji i weryfikacji w pakietach etapu 3.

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

> Zakres rabatów globalnych odłożony decyzją 2026-12-04; zachowana specyfikacja historyczna do ponownej oceny przy ewentualnym wznowieniu.

- Zachowujemy wartość wprowadzoną przez użytkownika.
- Wyświetlamy wartości pozycji przed zastosowaniem rabatu globalnego, jednoznacznie je oznaczając.
- Nie prezentujemy końcowego podsumowania faktury.
- Pozwalamy zapisać projekt.
- Blokujemy zatwierdzenie i wystawienie.
- Nie ograniczamy ani nie korygujemy automatycznie rabatu.
- Analogiczne zasady obowiązują, jeżeli nie można poprawnie rozdzielić rabatu globalnego.

<a id="decyzja-2-7"></a>

### 2.7. Dokładność alokacji rabatu globalnego – wariant C

> Zakres rabatów globalnych odłożony decyzją 2026-12-04; zachowana specyfikacja historyczna do ponownej oceny przy ewentualnym wznowieniu.

- Dążymy do uzyskania dokładnej kwoty rabatu określonej przez użytkownika.
- Zachowujemy uzgodnione reguły proporcjonalnej alokacji, obliczania VAT i zaokrąglania.
- Jeżeli dokładna alokacja jest rzeczywiście niemożliwa, proponujemy najbliższą osiągalną kwotę.
- Zmiana kwoty wymaga świadomej akceptacji użytkownika.
- Do czasu akceptacji blokujemy zatwierdzenie i wystawienie.
- Nie zmieniamy automatycznie wartości rabatu.
- Różnica jednego grosza nie może być usprawiedliwieniem niedoskonałości algorytmu.
- Przygotujemy testy przypadków granicznych, w tym mieszanych stawek i typów ceny dla każdej z czterech wspólnych metod VAT (B2; wcześniejszy wybór metody per pozycja zastąpiony).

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

Uściślenia 3.3: pełne GET/PUT dotyczą dokumentu biznesowego; nie wykluczają lekkich endpointów statusu/operacji (3.3.8). Odpowiedź zapisu zawiera pełny aktualny dokument, obliczenia, walidację i wersję, bez dodatkowego GET i bez nadpisywania nowszych zmian lokalnych (3.3.4).

<a id="decyzja-2-13"></a>

### 2.13. Potwierdzone odrzucenie faktury online – wariant B

Dotyczy faktury online z tymczasową rezerwacją numeru.

Po jednoznacznym potwierdzeniu odrzucenia przez KSeF:

- pozostawiamy DocumentStatus Approved,
- ustawiamy KsefStatus Rejected,
- zwalniamy tymczasową rezerwację numeru,
- zachowujemy historię wysyłki i przyczynę odrzucenia.

Użytkownik wybiera „Popraw fakturę” przywracającą Draft dla przyczyn merytorycznych i nierozpoznanych. Późniejsza decyzja 3.1.12 dopuszcza bez edycji tylko rozpoznane przyczyny techniczne lub odpowiednio obsłużony konflikt numeracji, z nową rezerwacją/operacją i rewalidacją daty.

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

Uściślenie 3.4: role z nadpisaniami Inherit/Allow/Deny nie przywracają wycofanych grup operacji. Odczyt jest warunkiem korzystania z pozostałych niezależnych uprawnień. Operacje połączone wymagają odpowiednich praw, z wyjątkiem z 3.1.3: natychmiastowe wystawienie nie wymaga dodatkowego prawa zatwierdzania do przyszłego wystawienia. Lokalne niezapisane dane można zachować tylko przy utrzymanym prawie odczytu (3.4.5).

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

## 27. Zaakceptowane decyzje projektowe etapu 3

Poniższe 71 decyzji utrwala zakończone projektowanie techniczne etapu 3. Numery 3.1.1–3.9.1 są identyfikatorami decyzji. Ich treść ma pierwszeństwo wobec sprzecznych wcześniejszych zapisów; pozostałe wymagania obowiązują nadal. Opis docelowych procesów nie oznacza ich implementacji w etapie 3: fundamenty realizują pakiety 3B–3E, odbiór 3F, a procesy należące do dalszych etapów powstają zgodnie z planem 17 etapów. Pakiet 3A obejmuje wyłącznie dokumentację i oczekuje na akceptację użytkownika oraz commit.

<a id="podetap-3-1"></a>

### 27.1. Podetap 3.1 – macierz statusów i przejść

<a id="decyzja-3-1-1"></a>

#### 3.1.1. Domyślny obowiązek KSeF

- `IsKsefRequired` jest niezależną właściwością dokumentu.
- Domyślna wartość jest konfigurowana na poziomie tenanta.
- Dla nowego tenanta domyślna wartość wynosi true.
- Użytkownik może zmienić wartość dla konkretnej faktury, z uwzględnieniem obowiązujących reguł i uprawnień.
- Zmiana ustawienia tenanta nie zmienia istniejących dokumentów.
- Projekt faktury posiada `DocumentStatus = Draft`, `KsefStatus = null`, `InvoiceIssueMode = null`.
- Projekt nie posiada ostatecznego numeru faktury ani numeru KSeF.
- Szczegółowe reguły prawne obowiązku KSeF będą weryfikowane przed implementacją wystawiania.

<a id="decyzja-3-1-2"></a>

#### 3.1.2. Zatwierdzenie projektu

Po zatwierdzeniu:

- `DocumentStatus = Approved`.
- `KsefStatus = Pending`, jeżeli faktura wymaga KSeF.
- `KsefStatus = NotRequired`, jeżeli faktura nie wymaga KSeF.
- `InvoiceIssueMode = null`.
- Dokument nie posiada jeszcze ostatecznego numeru faktury ani numeru KSeF.

Cofnięcie zatwierdzenia przywraca status projektu i odpowiednie wartości null.

<a id="decyzja-3-1-3"></a>

#### 3.1.3. Wspólny proces wystawiania

Każde wystawienie przechodzi przez etap Approved, również w przypadku natychmiastowego wystawienia faktury z formularza.

Powstaje snapshot zatwierdzenia.

Natychmiastowe wystawienie wymaga uprawnienia do wystawiania, ale nie wymaga dodatkowego, niezależnego uprawnienia do zatwierdzania faktur do przyszłego wystawienia.

Operacje połączone wymagają również uprawnień do tworzenia lub edycji, jeżeli obejmują te czynności.

<a id="decyzja-3-1-4"></a>

#### 3.1.4. Wystawianie online

Podczas wysyłki:

- `DocumentStatus = Approved`.
- `KsefStatus = Processing`.
- `InvoiceIssueMode = Online`.
- Numer jest zarezerwowany, ale nie jest jeszcze ostatecznie nadany.

Po potwierdzeniu przyjęcia:

- `DocumentStatus = Issued`.
- `KsefStatus = Accepted`.
- `InvoiceIssueMode = Online`.
- Ostateczne nadanie numeru, zapis numeru KSeF i finalizacja rezerwacji następują atomowo.

Potwierdzone odrzucenie nowej faktury online skutkuje Approved/Rejected i zwolnieniem tymczasowej rezerwacji.

Niepewny wynik nie jest odrzuceniem. Dokument pozostaje zablokowany, a system podejmuje działania wyjaśniające.

Prawna data wystawienia jest zagadnieniem niezależnym od technicznego momentu zmiany statusu.

<a id="decyzja-3-1-5"></a>

#### 3.1.5. Wystawianie offline

Dotyczy Offline24, OfflineMaintenance i OfflineFailure.

W jednej transakcji następują:

- Nieodwracalne nadanie numeru faktury.
- Aktualizacja numeracji.
- Zmiana statusu na Issued/Pending.
- Zapis właściwego trybu wystawienia.
- Zapis niezmiennego snapshotu wystawienia.
- Zapis oryginalnego XML i wymaganego skrótu.
- Utworzenie trwałego zadania późniejszej wysyłki.
- Zapis historii biznesowej.

Faktura wystawiona offline nie może być edytowana ani anulowana, również przed przesłaniem do KSeF.

Późniejsze zmiany statusu KSeF nie zmieniają DocumentStatus = Issued.

Po potwierdzonym odrzuceniu dopuszczalna jest wyłącznie kontrolowana korekta techniczna w zakresie zgodnym z wymaganiami KSeF, a nie swobodna edycja danych merytorycznych.

<a id="decyzja-3-1-6"></a>

#### 3.1.6. Awaria całkowita

Dla trybu TotalFailure:

- `DocumentStatus = Issued`.
- `KsefStatus = NotRequired`.
- `InvoiceIssueMode = TotalFailure`.
- `IsKsefRequired = true`.
- Numer faktury jest ostateczny.
- Brak numeru KSeF.
- Brak zadania późniejszego przesłania do KSeF.
- Zapisujemy snapshot wystawienia i podstawę zastosowania trybu.
- Dokument nie podlega zwykłej edycji ani anulowaniu.

Szczegóły prawne i techniczne wymagają weryfikacji przed implementacją tego trybu.

<a id="decyzja-3-1-7"></a>

#### 3.1.7. Wystawienie poza KSeF

Przejście:

Approved/NotRequired/null → Issued/NotRequired/OutsideKsef.

`IsKsefRequired = false`.

Numer zostaje ostatecznie nadany.

Edycja wystawionej faktury poza KSeF jest możliwa wyłącznie zgodnie z wcześniej zaakceptowanymi ustawieniami tenanta, preferencjami użytkownika, uprawnieniami i ostrzeżeniami prawnymi.

Edycja:

- Nie korzysta z autosave.
- Wymaga pełnej walidacji.
- Zapisuje snapshot przed zmianą i po zmianie.
- Nie zmienia danych przed świadomym zapisaniem przez użytkownika.
- Nie pozwala na ręczne nadanie numeru.

Jeżeli zmiana serii lub daty wymaga zmiany numeracji, anulujemy dotychczasowy dokument i tworzymy nowy dokument z powiązaniem poprzednik–następca, zgodnie z wcześniejszą specyfikacją.

Operacja jest atomowa.

<a id="decyzja-3-1-8"></a>

#### 3.1.8. Późniejsze przesłanie faktury wystawionej poza KSeF

- Dokument pozostaje Issued.
- Zachowuje dotychczasowy ostateczny numer.
- Dotychczasowy tryb OutsideKsef pozostaje do momentu potwierdzenia przyjęcia przez KSeF.
- Docelowy tryb jest zapisany w operacji wysyłki.
- Podczas wysyłki, niepewnego wyniku i po przyjęciu przez KSeF edycja jest zablokowana.
- Potwierdzone odrzucenie nie zwalnia wcześniej ostatecznie nadanego numeru.
- Po przyjęciu aktualizujemy tryb wystawienia i zapisujemy historię.
- Zachowujemy informację o pierwotnym trybie wystawienia.

Szczegółowy moment zmiany IsKsefRequired oraz prawna dopuszczalność poszczególnych przypadków wymagają rozstrzygnięcia przed implementacją tej funkcjonalności.

<a id="decyzja-3-1-9"></a>

#### 3.1.9. Cofnięcie zatwierdzenia

Dopuszczalne:

- Approved/Pending lub Approved/NotRequired, jeżeli proces wystawiania nie został rozpoczęty.
- Approved/Rejected poprzez operację „Popraw fakturę”.
- Approved/ActionRequired, jeżeli nie istnieje nierozstrzygnięta operacja wysyłki ani aktywna lub zablokowana rezerwacja numeru.

Niedopuszczalne dla Processing, Issued i Cancelled.

Cofnięcie zatwierdzenia:

- Przywraca Draft/null/null.
- Wycofuje odpowiednie oczekujące zadania.
- Zachowuje historię zatwierdzenia.
- Jest zabezpieczone przed równoczesnym rozpoczęciem wystawiania.

<a id="decyzja-3-1-10"></a>

#### 3.1.10. Wznowienie po ActionRequired

Automatyczne wznowienie jest możliwe w przypadku usunięcia przejściowej przyczyny, np. problemu z poświadczeniami lub braku wymaganego kursu.

Dla zaplanowanego wystawienia online automatyczne wznowienie jest ograniczone do właściwego dnia wystawienia.

Nowe ostrzeżenia wymagające akceptacji, problemy merytoryczne oraz przekroczenie planowanej daty wymagają świadomej decyzji użytkownika.

Wyjaśnianie niepewnego wyniku nie jest ponowną wysyłką.

Obowiązkowe przesyłanie już wystawionych faktur offline oraz wyjaśnianie niepewnych wyników nie podlegają ograniczeniu do pierwotnego dnia wystawienia.

<a id="decyzja-3-1-11"></a>

#### 3.1.11. Przyczyny ActionRequired

Dokument może mieć wiele jednoczesnych przyczyn wymagających działania.

Przechowujemy ustrukturyzowane informacje:

- Kod przyczyny.
- Parametry.
- Moment wykrycia.
- Moment rozwiązania.
- Informację o sposobie wznowienia.
- Historię.

Automatyczne wznowienie wymaga rozwiązania wszystkich blokujących przyczyn i ponownej walidacji.

Trwała operacja wysyłki pozostaje odrębnym obiektem.

<a id="decyzja-3-1-12"></a>

#### 3.1.12. Ponowienie po potwierdzonym odrzuceniu online

Dla nowej faktury online z wcześniej zwolnioną rezerwacją:

- Ponowienie bez edycji jest możliwe dla rozpoznanych przyczyn technicznych niewymagających zmiany danych oraz odpowiednio obsłużonych konfliktów numeracji.
- Błędy merytoryczne i nierozpoznane przyczyny wymagają operacji „Popraw fakturę” i powrotu do Draft.
- Ponowienie wymaga ponownej walidacji daty, nowej rezerwacji i nowej operacji biznesowej.
- Zachowujemy historię prób.

Mechanizm obsługi konfliktu numeracji musi zapobiegać bezcelowemu ponawianiu tego samego konfliktu. Szczegółowy algorytm zostanie ustalony przed implementacją wystawiania online.

<a id="decyzja-3-1-13"></a>

#### 3.1.13. Niezmienność Accepted

Accepted jest stanem końcowym w zakresie przyjęcia dokumentu przez KSeF.

- Brak administracyjnego cofnięcia statusu.
- Spóźniona odpowiedź nie może spowodować regresji statusu.
- Sprzeczne odpowiedzi zapisujemy jako zdarzenia techniczne wymagające wyjaśnienia.
- Pobranie UPO jest niezależne od statusu przyjęcia.
- Zmiany merytoryczne wymagają faktury korygującej.

<a id="decyzja-3-1-14"></a>

#### 3.1.14. Niezmienność Cancelled

Cancelled jest stanem końcowym.

- Nie można przywrócić, edytować, wysłać ani usunąć dokumentu.
- Numer pozostaje wykorzystany.
- Dokument może być źródłem kopii nowego projektu.
- Domyślny PDF posiada oznaczenie „FAKTURA ANULOWANA”.
- Historyczna postać dokumentu pozostaje dostępna przez historię.

<a id="decyzja-3-1-15"></a>

#### 3.1.15. Egzekwowanie macierzy statusów

- Centralna kontrola przejść w modelu domenowym.
- Brak dowolnej zmiany statusów przez publiczne settery.
- Najważniejsze niezmienniki dodatkowo zabezpieczone w SQL Server.
- Kontrola współbieżności przez RowVersion.
- Testy jednostkowe i integracyjne.
- Nie przenosimy całej logiki biznesowej do SQL Server.

<a id="podetap-3-2"></a>

### 27.2. Podetap 3.2 – model domenowy

<a id="decyzja-3-2-1"></a>

#### 3.2.1. Granice agregatu

SalesInvoice jest głównym agregatem danych biznesowych faktury.

Numeracja, rezerwacje, operacje wysyłki, historia i snapshoty są odrębnymi obiektami współpracującymi z agregatem.

Wykorzystujemy istniejące rozwiązania tam, gdzie odpowiadają nowym wymaganiom.

<a id="decyzja-3-2-2"></a>

#### 3.2.2. Kalkulator faktury

SalesInvoiceCalculator jest niezależnym, deterministycznym komponentem:

- Nie korzysta bezpośrednio z bazy danych.
- Nie wykonuje wywołań zewnętrznych.
- Przyjmuje dane wejściowe i zwraca wynik.
- Wynik posiada wersję algorytmu.
- Agregat przyjmuje wynik obliczeń.
- Dane wejściowe i wynik zapisujemy atomowo.
- Nie przeliczamy historycznych faktur podczas odczytu.

Szczegółowa implementacja kalkulatora należy do etapu 4.

<a id="decyzja-3-2-3"></a>

#### 3.2.3. Walidacja

Wspólne reguły walidacji wykorzystywane w różnych operacjach.

Wynik walidacji zawiera odpowiednio:

- Stabilny kod.
- Poziom istotności.
- Komunikat.
- Parametry.
- Identyfikator pola.
- Identyfikator pozycji faktury.
- Informację o wymaganej akceptacji ostrzeżenia.

Projekt może zawierać błędy biznesowe, ale nie może naruszać integralności danych ani bezpieczeństwa.

Zatwierdzenie wymaga pełnej walidacji z wcześniej zaakceptowanym wyjątkiem dotyczącym przyszłego kursu waluty.

Wystawienie wymaga dodatkowych kontroli właściwych dla trybu, w tym numeracji, poświadczeń i XML, kiedy odpowiednie funkcjonalności zostaną zaimplementowane.

Uprawnienia, współbieżność i dopuszczalność operacji kontrolujemy niezależnie od walidacji biznesowej.

<a id="decyzja-3-2-4"></a>

#### 3.2.4. Obiekty wewnętrzne

Stosujemy logiczne obiekty wewnątrz agregatu:

- Encje posiadające własną tożsamość.
- Value objects dla odpowiednich danych.
- Kontrola zmian przez agregat.
- Brak osobnego repozytorium dla każdego elementu.

Model domenowy nie musi odwzorowywać struktury tabel jeden do jednego.

Unikamy refaktoryzacji niewynikającej z wymagań.

<a id="decyzja-3-2-5"></a>

#### 3.2.5. Powiązania z kartotekami

Przechowujemy identyfikator źródła oraz niezależny snapshot danych faktury.

Dotyczy odpowiednio sprzedawcy, nabywcy, produktów, rachunków bankowych, przewoźników i kursów.

- Dane ręczne mogą nie posiadać identyfikatora źródła.
- Lokalna edycja danych faktury nie usuwa automatycznie powiązania.
- Dezaktywacja kartoteki nie zmienia istniejących faktur.
- Powiązania tenantowe podlegają walidacji.
- Nie stosujemy kaskadowego usuwania faktur po usunięciu danych źródłowych.

<a id="decyzja-3-2-6"></a>

#### 3.2.6. Wykrywanie zmian danych źródłowych

Przechowujemy pierwotne wartości źródłowe i wersję źródła, jeżeli jest dostępna.

Rozróżniamy:

- Lokalne zmiany danych na fakturze.
- Późniejsze zmiany danych w kartotece.

Nie aktualizujemy faktury automatycznie.

Selektywna aktualizacja zmienia również odpowiednią podstawę późniejszego porównania.

Nie wprowadzamy obowiązkowego wersjonowania wszystkich kartotek.

<a id="decyzja-3-2-7"></a>

#### 3.2.7. Daty i czas

- DateOnly dla dat biznesowych.
- DateTimeOffset dla zdarzeń technicznych.
- Zdarzenia techniczne przechowujemy w UTC.
- Biznesowa strefa czasowa: Europe/Warsaw.
- Uwzględniamy zmianę czasu.
- Wykorzystujemy TimeProvider.
- Nie uzależniamy dat biznesowych od przypadkowej konfiguracji strefy serwera ani przeglądarki.

<a id="decyzja-3-2-8"></a>

#### 3.2.8. Identyfikacja wykonawcy operacji

Zapisujemy identyfikator użytkownika oraz historyczną nazwę wyświetlaną.

Rozróżniamy:

- Wykonawcę operacji.
- Inicjatora operacji.
- Użytkownika, którego poświadczenia KSeF wykorzystano.

Operacja systemowa nie jest przypisywana fikcyjnemu użytkownikowi.

Dane wykonawcy ustala backend.

Historia pozostaje czytelna również po usunięciu konta użytkownika.

Nie zapisujemy sekretów.

<a id="decyzja-3-2-9"></a>

#### 3.2.9. Izolacja tenantów

TenantId jest obowiązkowy dla agregatów i niezależnie przechowywanych danych tenantowych, w tym odpowiednich pozycji, serii, rezerwacji, operacji, historii, snapshotów, załączników i kolejki.

TenantId jest niezmienny.

Stosujemy odpowiednie złożone klucze obce.

Nie wymagamy TenantId dla osadzonych value objects ani globalnych słowników i oficjalnych kursów walut.

Izolacja obowiązuje również dla procesów działających w tle.

<a id="decyzja-3-2-10"></a>

#### 3.2.10. Zakres etapu 3

Implementujemy fundamenty wymagane przez aktualny etap.

Nie tworzymy przedwcześnie nieużywanych encji, atrap usług i rozbudowanych mechanizmów przewidzianych dla późniejszych etapów.

Zachowujemy istniejące działające funkcjonalności.

<a id="podetap-3-3"></a>

### 27.3. Podetap 3.3 – kontrakty API i identyfikatory

<a id="decyzja-3-3-1"></a>

#### 3.3.1. Operacje API

Rozdzielamy edycję danych biznesowych od operacji zmieniających stan dokumentu.

Docelowe operacje:

- GET listy.
- GET szczegółów.
- POST utworzenia.
- PUT aktualizacji.
- DELETE projektu.
- POST zatwierdzenia.
- POST cofnięcia zatwierdzenia.
- POST wystawienia.
- POST anulowania.
- POST ponowienia.
- GET historii.

Nazwy tras dostosować do istniejących konwencji.

Implementować operacje zgodnie z zakresem poszczególnych etapów.

<a id="decyzja-3-3-2"></a>

#### 3.3.2. DTO

Wspólna struktura edytowalnych danych SalesInvoiceData oraz odrębne kontrakty dla:

- Tworzenia.
- Aktualizacji.
- Szczegółów.
- Listy.
- Operacji biznesowych.

Statusy, numeracja, obliczenia, TenantId, wykonawca, czas operacji i wersja algorytmu pozostają pod kontrolą backendu.

OperationId i wersja rekordu występują odpowiednio do rodzaju operacji.

<a id="decyzja-3-3-3"></a>

#### 3.3.3. Kontrola współbieżności

- RowVersion przekazywany jako Base64.
- Wymagany przy modyfikowaniu istniejącego dokumentu, również przy usuwaniu.
- Po zapisie zwracamy aktualną wersję.
- Konflikt wersji skutkuje HTTP 409.
- Nie nadpisujemy automatycznie nowszych danych.
- Frontend zachowuje niezapisane zmiany, jeżeli użytkownik nadal posiada wymagane uprawnienia.
- Blokada edycji jest niezależna od RowVersion.

<a id="decyzja-3-3-4"></a>

#### 3.3.4. Odpowiedź po zapisie

Zwracamy pełny aktualny dokument, wyniki obliczeń, walidację, statusy i wersję.

Nie wymagamy dodatkowego GET po każdym zapisie.

Odpowiedź autosave nie może nadpisywać zmian wprowadzonych lokalnie po rozpoczęciu zapisu.

Optymalizacje rozmiaru odpowiedzi dopiero w przypadku wykazanej potrzeby.

<a id="decyzja-3-3-5"></a>

#### 3.3.5. Obsługa błędów

Stosujemy ProblemDetails oraz stabilne kody błędów, traceId i odpowiednie wskazanie pola lub pozycji.

Znaczenie odpowiedzi:

- 400 – niepoprawne żądanie.
- 401 – brak uwierzytelnienia.
- 403 – brak uprawnień.
- 404 – dokument niedostępny w kontekście tenanta.
- 409 – konflikt wersji, statusu, blokady lub operacji.
- 422 – niedopuszczalna operacja z przyczyn biznesowych.
- 429 – ograniczenie częstotliwości własnego API.
- 500 – nieoczekiwany błąd.
- 503 – niedostępność usługi.

Błędy biznesowe projektu mogą być zwracane jako część poprawnej odpowiedzi zapisu.

Odrzucenie faktury przez KSeF jest wynikiem operacji biznesowej i nie musi automatycznie oznaczać błędu HTTP.

Nie ujawniamy sekretów ani szczegółów umożliwiających naruszenie izolacji tenantów.

<a id="decyzja-3-3-6"></a>

#### 3.3.6. Operacje połączone

Obsługujemy operacje na istniejącym dokumencie oraz połączone tworzenie lub aktualizację wraz z zatwierdzeniem albo wystawieniem.

Zapis danych, zatwierdzenie i utworzenie trwałego zadania wystawienia powinny być atomowe w odpowiednim zakresie.

Nie utrzymujemy transakcji SQL podczas komunikacji z KSeF.

Nieudana walidacja przed zatwierdzeniem nie zapisuje automatycznie zmian. Użytkownik może osobno zapisać projekt.

<a id="decyzja-3-3-7"></a>

#### 3.3.7. Synchroniczność operacji

Docelowo:

- Wystawianie online jest asynchroniczne.
- Wystawienie offline jest synchroniczne w zakresie wystawienia i asynchroniczne w zakresie późniejszej wysyłki.
- TotalFailure i OutsideKsef są synchroniczne.
- Zatwierdzenie do przyszłego wystawienia jest synchroniczne.

HTTP 202 oznacza przyjęcie operacji do realizacji, a nie potwierdzenie wystawienia.

Zwracamy odpowiednio aktualny dokument i identyfikator operacji.

Frontend może odpytywać własne API co sekundę podczas oczekiwania.

Zamknięcie przeglądarki nie przerywa procesu backendowego.

Timeout HTTP nie oznacza niepowodzenia operacji.

<a id="decyzja-3-3-8"></a>

#### 3.3.8. Odczyt statusu i operacji

Odrębne, lekkie endpointy do odczytu statusu dokumentu i operacji.

Status zawiera odpowiednio:

- Status dokumentu.
- Status KSeF.
- Tryb wystawienia.
- Numery.
- Wersję.
- Aktywne przyczyny blokujące.
- Informację o trwającej operacji.

Pełne szczegóły dokumentu pobieramy niezależnie.

<a id="decyzja-3-3-9"></a>

#### 3.3.9. Dozwolone operacje

Backend zwraca allowedActions i stabilne kody przyczyn niedostępności operacji.

Frontend wykorzystuje te dane do prezentacji przycisków i wyjaśnień, uwzględniając również lokalny stan formularza.

Backend zawsze ponownie weryfikuje dopuszczalność operacji.

Mechanizm powinien nadawać się do wykorzystania w innych modułach.

<a id="decyzja-3-3-10"></a>

#### 3.3.10. Format danych

- Enumy jako wartości tekstowe w API.
- Jawnie przypisane, stabilne wartości liczbowe w SQL.
- GUID jako string.
- RowVersion jako Base64.
- Daty i czas w formatach ISO.
- Wartości finansowe jako dokładne ciągi dziesiętne z wykorzystaniem istniejącego mechanizmu ExactDecimal.

Nie zmieniamy niepotrzebnie globalnej konfiguracji serializacji.

<a id="decyzja-3-3-11"></a>

#### 3.3.11. Lista faktur

Filtrowanie, sortowanie i stronicowanie po stronie backendu i SQL Server.

- Jawna lista obsługiwanych pól.
- Deterministyczne sortowanie.
- Podsumowania dotyczą całego przefiltrowanego zbioru, a nie pojedynczej strony.
- Mechanizm możliwy do ponownego wykorzystania.
- Zachowujemy AG Grid Community.
- Przed implementacją frontendową zweryfikować możliwości Infinite Row Model.

Szczegóły agregacji kwot różnych walut wymagają odrębnego ustalenia.

<a id="decyzja-3-3-12"></a>

#### 3.3.12. Zaznaczanie rekordów

Docelowo obsługujemy:

- Zaznaczenia obejmujące wiele stron.
- Zaznaczenie wszystkich przefiltrowanych rekordów.
- Wykluczenia pojedynczych rekordów.
- Licznik zaznaczenia.

Zmiana filtra lub tenanta resetuje zaznaczenie.

Zmiana sortowania nie resetuje zaznaczenia.

Backend weryfikuje uprawnienia dla każdego dokumentu.

<a id="decyzja-3-3-13"></a>

#### 3.3.13. Stabilny zbiór zaznaczenia

Zbiór zaznaczonych dokumentów jest utrwalany.

Nowe dokumenty spełniające filtr nie są automatycznie dodawane.

Zmiana danych dokumentu nie usuwa go automatycznie z zaznaczenia.

Preferowane utrwalenie zbioru po stronie serwera, jeżeli jest odpowiednie dla implementacji.

Przed wykonaniem operacji ponownie sprawdzamy dostępność i dopuszczalność każdego dokumentu.

<a id="decyzja-3-3-14"></a>

#### 3.3.14. Operacje zbiorcze

Każdy dokument jest przetwarzany w niezależnej transakcji.

Dopuszczamy częściowe powodzenie.

Użytkownik otrzymuje podsumowanie wyników dla dokumentów.

Implementacja operacji zbiorczych nastąpi w odpowiednim późniejszym etapie.

<a id="podetap-3-4"></a>

### 27.4. Podetap 3.4 – uprawnienia

<a id="decyzja-3-4-1"></a>

#### 3.4.1. Model uprawnień

Role z możliwością indywidualnych nadpisań na poziomie użytkownika i tenanta:

- Inherit.
- Allow.
- Deny.

Niezależne uprawnienia biznesowe zgodnie z wcześniejszymi ustaleniami.

<a id="decyzja-3-4-2"></a>

#### 3.4.2. Administrator

Administrator zachowuje uprawnienia administracyjne do zarządzania tenantem i uprawnieniami.

Jego uprawnienia biznesowe mogą być ograniczane.

Należy uwzględnić, że administrator posiadający możliwość zarządzania uprawnieniami może ponownie nadać sobie uprawnienie biznesowe.

Nie przedstawiać tego mechanizmu jako zabezpieczenia przed administratorem posiadającym pełną kontrolę nad uprawnieniami.

<a id="decyzja-3-4-3"></a>

#### 3.4.3. Niezależność uprawnień

Odczyt jest warunkiem wykonywania operacji na dokumencie.

Pozostałe uprawnienia są niezależne.

Operacje połączone wymagają wszystkich odpowiednich uprawnień.

Nie nadajemy automatycznie dodatkowych uprawnień biznesowych.

Uprawnienia aplikacji nie zastępują uprawnień KSeF.

<a id="decyzja-3-4-4"></a>

#### 3.4.4. Zakres dostępu

Użytkownik posiadający odpowiednie uprawnienie ma dostęp do wszystkich faktur danego tenanta.

Nie wprowadzamy obecnie ograniczenia do faktur utworzonych przez danego użytkownika.

<a id="decyzja-3-4-5"></a>

#### 3.4.5. Aktualność uprawnień

Backend sprawdza aktualne uprawnienia przy każdym żądaniu.

Brak uprawnienia skutkuje HTTP 403.

Frontend aktualizuje dostępność operacji na podstawie odpowiedzi.

Niezapisane dane zachowujemy wyłącznie, jeżeli użytkownik nadal posiada uprawnienie do odczytu.

Nie wprowadzamy osobnego odpytywania o uprawnienia ani SignalR tylko w tym celu.

<a id="decyzja-3-4-6"></a>

#### 3.4.6. Domyślne uprawnienia zwykłego użytkownika

Domyślnie:

- Odczyt faktur.
- Tworzenie i edycja projektów.
- Usuwanie projektów.

Pozostałe uprawnienia wymagają nadania zgodnie z modelem uprawnień.

<a id="decyzja-3-4-7"></a>

#### 3.4.7. Historia i diagnostyka

Uprawnienie do odczytu faktur obejmuje historię biznesową i biznesowe wyniki wysyłki.

Szczegółowa diagnostyka techniczna wymaga odrębnego uprawnienia, domyślnie dostępnego administratorowi.

Dane chronione są odpowiednio maskowane.

Sekrety nie mogą występować w diagnostyce.

<a id="podetap-3-5"></a>

### 27.5. Podetap 3.5 – historia i snapshoty

<a id="decyzja-3-5-1"></a>

#### 3.5.1. Format snapshotów

Pełne, niezmienne snapshoty JSON z wersją formatu.

Różnice pomiędzy wersjami obliczamy podczas odczytu.

Pozycje porównujemy według trwałych identyfikatorów GUID.

Nie przeliczamy historycznych danych.

<a id="decyzja-3-5-2"></a>

#### 3.5.2. XML, UPO i PDF

Przechowujemy:

- Oryginalny XML.
- Kolejne wymagane wersje XML.
- Wymagane skróty dla dokumentów offline.
- UPO.

PDF generujemy na żądanie na podstawie właściwej wersji dokumentu.

Nie przechowujemy domyślnie wygenerowanych PDF.

Możliwość generowania historycznych i roboczych PDF wymaga weryfikacji istniejącego generatora.

<a id="decyzja-3-5-3"></a>

#### 3.5.3. Zdarzenia i snapshoty

Zdarzenie historii jest odrębne od snapshotu.

Można współdzielić identyczny snapshot przez wiele zdarzeń.

Snapshoty powstają odpowiednio przy:

- Zatwierdzeniu.
- Wystawieniu.
- Edycji wystawionego dokumentu przed i po zmianie.
- Korekcie technicznej.

Zwykły zapis projektu i autosave nie tworzą pełnych historycznych snapshotów.

<a id="decyzja-3-5-4"></a>

#### 3.5.4. Retencja

Nie usuwamy automatycznie:

- Historii biznesowej.
- XML.
- UPO.
- Historii prób wysyłki.

Szczegółowa diagnostyka techniczna posiada konfigurowalny okres retencji, domyślnie 90 dni.

Retencja danych związana z zakończeniem działalności tenanta wymaga odrębnych ustaleń.

<a id="decyzja-3-5-5"></a>

#### 3.5.5. Niezmienność

Niezmienność historii i snapshotów egzekwujemy przez aplikację i odpowiedni model persystencji.

Nie wprowadzamy dodatkowego łańcucha kryptograficznego ani dodatkowego hashowania całej historii.

Zachowujemy skróty wymagane przez KSeF.

<a id="podetap-3-6"></a>

### 27.6. Podetap 3.6 – idempotencja

<a id="decyzja-3-6-1"></a>

#### 3.6.1. Unikalność

OperationId jest unikalny w ramach TenantId.

Unikalność egzekwuje baza danych.

<a id="decyzja-3-6-2"></a>

#### 3.6.2. Przechowywane dane

Trwale przechowujemy:

- Identyfikator operacji.
- Rodzaj operacji.
- Metadane.
- Skrót danych wejściowych.
- Stan operacji.
- Informację o wyniku lub odwołanie do wyniku.

Nie przechowujemy pełnej kopii każdego żądania i odpowiedzi.

Brak automatycznego usuwania rejestru idempotencji.

<a id="decyzja-3-6-3"></a>

#### 3.6.3. Generowanie identyfikatora

OperationId jest generowany przez inicjatora:

- React.
- WPF.
- Backend dla operacji automatycznych.

Automatyczne operacje posiadają trwały identyfikator.

Ponowienie tego samego żądania wykorzystuje ten sam identyfikator.

<a id="decyzja-3-6-4"></a>

#### 3.6.4. Rejestracja

Atomowa rejestracja operacji.

- Ten sam identyfikator i te same dane dla trwającej operacji zwracają informację o trwającej operacji.
- Dla zakończonej operacji zwracamy jej wynik.
- Ten sam identyfikator i inne dane skutkują HTTP 409.

Mechanizm musi działać przy wielu instancjach aplikacji.

Nie utrzymujemy transakcji SQL podczas wywołania KSeF.

<a id="decyzja-3-6-5"></a>

#### 3.6.5. Ponowienia

Ten sam OperationId dla:

- Ponowienia HTTP.
- Niepewnego wyniku.
- Wznowienia po restarcie.
- Automatycznych prób należących do tej samej operacji biznesowej.

Nowy OperationId dla świadomego ponowienia zakończonej operacji lub nowej operacji ze zmienionymi danymi.

Poszczególne próby posiadają odrębne AttemptId.

Nowy OperationId nie może omijać blokady nierozstrzygniętej wysyłki.

<a id="decyzja-3-6-6"></a>

#### 3.6.6. Skrót danych wejściowych

Wersjonowany, znormalizowany SHA-256.

Uwzględniamy odpowiednio:

- Rodzaj operacji.
- Identyfikator dokumentu.
- Oczekiwany RowVersion.
- Parametry biznesowe.

Nie uwzględniamy JWT ani innych sekretów.

Równoważne dane biznesowe powinny dawać ten sam skrót niezależnie od nieistotnych różnic formatowania.

Zachowujemy różnice mające znaczenie biznesowe, w tym kolejność pozycji faktury.

<a id="decyzja-3-6-7"></a>

#### 3.6.7. Odpowiedź dla powtórzonej operacji

Zwracamy utrwalony wynik pierwotnej operacji oraz odpowiednio aktualny stan i wersję dokumentu.

Powtórzenie operacji utworzenia nie może odtworzyć usuniętego później projektu.

Przed zwróceniem danych sprawdzamy aktualne uprawnienia.

<a id="podetap-3-7"></a>

### 27.7. Podetap 3.7 – persystencja i migracje

<a id="decyzja-3-7-1"></a>

#### 3.7.1. Przechowywanie danych

- Snapshoty JSON przechowujemy w SQL Server.
- XML i UPO przechowujemy w odrębnych tabelach, pobieranych na żądanie.
- Metadane załączników plikowych przechowujemy w SQL Server.
- Docelowy magazyn plików i szczegóły jego implementacji należą do późniejszego etapu.

<a id="decyzja-3-7-2"></a>

#### 3.7.2. Kompresja

XML i UPO kompresujemy bezstratnie za pomocą GZip.

Po dekompresji musimy uzyskać dokładnie pierwotne bajty.

Snapshoty JSON pozostają domyślnie nieskompresowane.

Ewentualne dalsze optymalizacje na podstawie pomiarów.

<a id="decyzja-3-7-3"></a>

#### 3.7.3. Indeksy

Tworzymy indeksy dla typowych operacji i zapytań.

Uwzględniamy TenantId jako odpowiedni element indeksów tenantowych.

Unikamy powielania istniejących indeksów.

Dalsze optymalizacje na podstawie pomiarów.

Rozważyć indeksy dotyczące dat, statusów, numerów, NIP i powiązań z kontrahentami. Ostateczny dobór wynika z rzeczywistych zapytań i modelu danych.

<a id="decyzja-3-7-4"></a>

#### 3.7.4. Organizacja migracji

Logicznie pogrupowane migracje EF Core.

Zachowujemy historię migracji.

Nie usuwamy istniejących migracji i nie tworzymy nowej migracji początkowej.

Przed usunięciem danych testowych wykonujemy analizę zależności i kopię zapasową.

Migracje najpierw testujemy na odizolowanych bazach.

<a id="decyzja-3-7-5"></a>

#### 3.7.5. Uruchamianie migracji

- Automatyczne migracje w odpowiednich środowiskach testów automatycznych.
- Ręczne migracje w środowisku deweloperskim.
- Kontrolowane migracje wdrożeniowe w środowisku testowym i produkcyjnym.
- Brak automatycznego wykonywania migracji przy uruchomieniu produkcyjnego API.
- Kopia zapasowa przed odpowiednimi zmianami.
- Zabezpieczenie przed równoczesnym wykonywaniem migracji.

Zweryfikować obecny sposób uruchamiania migracji w projekcie.

<a id="decyzja-3-7-6"></a>

#### 3.7.6. Niezgodna wersja bazy

Podczas uruchamiania API sprawdzamy historię migracji EF Core.

Wykrywamy brakujące i nieznane migracje.

Niezgodność powoduje:

- Jednoznaczny komunikat diagnostyczny.
- Przerwanie uruchamiania API.

Nie wykonujemy automatycznej migracji ani rollbacku.

Sprawdzenie historii migracji nie jest gwarancją wykrycia wszystkich ręcznych zmian struktury SQL.

<a id="decyzja-3-7-7"></a>

#### 3.7.7. Wycofanie migracji

Sposób wycofania zależy od charakteru migracji.

- Wycofanie transakcji w odpowiednich przypadkach.
- Down dla bezpiecznie odwracalnych zmian.
- Przywrócenie kopii zapasowej dla zmian nieodwracalnych.
- Zabezpieczenie nowych danych przed przywróceniem kopii.

Nie wykonujemy automatycznego rollbacku.

Testujemy możliwość wycofania migracji na odizolowanej bazie.

<a id="decyzja-3-7-8"></a>

#### 3.7.8. Usunięcie dotychczasowych danych testowych

Jeżeli będzie to konieczne, zweryfikowane testowe faktury sprzedaży i odpowiednie dane zależne usuwamy w ramach migracji EF Core.

Nie tworzymy osobnego skryptu SQL do tego celu.

Warunki:

- Jednoznaczna identyfikacja danych testowych.
- Analiza zależności.
- Kopia zapasowa.
- Test na odizolowanej bazie.
- Zachowanie pozostałych danych.

Chronimy użytkowników, tenantów, kontrahentów, poświadczenia KSeF, zaimportowane faktury, konfigurację serii i pozostałe dane aplikacji.

Nie resetujemy bez analizy liczników numeracji ani nie usuwamy danych dotyczących rzeczywiście wykorzystanych numerów.

Jeżeli nie można jednoznacznie ustalić zakresu danych testowych, nie wykonujemy automatycznego usuwania.

Samo zaakceptowanie tej decyzji nie oznacza zgody na wykonanie migracji w ramach pakietu 3A.

<a id="decyzja-3-7-9"></a>

#### 3.7.9. Usuwanie rekordów zależnych

Rozwiązanie mieszane:

- Kaskadowe usuwanie integralnych danych projektu.
- Brak kaskadowego usuwania kartotek i konfiguracji numeracji.
- Zachowanie historii biznesowej i rejestru idempotencji.
- Kontrolowane usuwanie załączników z zewnętrznego magazynu.

Backend sprawdza status, uprawnienia, blokadę edycji i wersję dokumentu.

Uwzględnić ograniczenia SQL Server dotyczące wielokrotnych ścieżek kaskadowego usuwania.

<a id="decyzja-3-7-10"></a>

#### 3.7.10. Integralność SQL

Najważniejsze niezmienniki zabezpieczamy dodatkowo w SQL Server:

- Klucze główne.
- Klucze obce uwzględniające TenantId.
- Indeksy unikalne.
- Ograniczenia CHECK.
- Odpowiednie wymagania NOT NULL.

W szczególności:

- Izolacja danych tenantów.
- Unikalność ostatecznych numerów faktur w tenancie.
- Unikalność OperationId w tenancie.
- Dopuszczalne wartości statusów.
- Brak ostatecznego numeru projektu.
- Wymagany numer wystawionej faktury.
- Wymagany numer KSeF dla Accepted.

Dokładne ograniczenia muszą uwzględniać pełną macierz statusów, trybów i możliwość zapisywania niekompletnych projektów.

Pełna walidacja i kontrola przejść pozostają w backendzie.

Nie stosujemy triggerów do realizacji logiki biznesowej.

<a id="podetap-3-8"></a>

### 27.8. Podetap 3.8 – testy

<a id="decyzja-3-8-1"></a>

#### 3.8.1. Macierz statusów

Kompletne testy:

- Dozwolonych przejść.
- Niedozwolonych przejść.
- Niedopuszczalnych kombinacji statusów i trybów.
- Integralności numeracji.
- Niezmienności dokumentów.
- Odporności na spóźnione odpowiedzi.
- Braku skutków ubocznych odrzuconych operacji.

Wykorzystujemy parametryzowane testy xUnit.

Testujemy fundamenty dostępne w danym pakiecie. Rzeczywiste mechanizmy komunikacji z KSeF będą testowane w odpowiednich późniejszych etapach.

<a id="decyzja-3-8-2"></a>

#### 3.8.2. Integracja i regresja

Przed zamknięciem etapu 3 wykonujemy:

- Pełne testy jednostkowe.
- Testy integracyjne API.
- Testy SQL Server.
- Testy izolacji tenantów.
- Testy uprawnień.
- Testy współbieżności.
- Testy idempotencji.
- Testy migracji.
- Regresję całego backendu.
- Regresję React.
- Regresję Playwright.

Migracje testujemy na pustej bazie oraz na bazie ze strukturą i reprezentatywnymi danymi poprzedniej wersji.

Testy korzystają z odizolowanych baz danych.

Nie modyfikujemy roboczej bazy xKsef.

Nie wykonujemy rzeczywistych wywołań KSeF ani GUS.

Nie usuwamy i nie osłabiamy testów wyłącznie w celu uzyskania pozytywnego wyniku.

Testy sprzeczne z nowymi, zaakceptowanymi wymaganiami można dostosować, dokumentując przyczynę.

Warunkiem odbioru etapu jest brak niepowodzeń testów automatycznych objętych zakresem.

Punkt odniesienia z etapu 1:

- 1927 testów głównego zestawu .NET.
- 13 testów bezpieczeństwa GUS offline.
- 398 testów React.
- 164 testy Playwright.
- Łącznie 2502 pozytywne wyniki.
- 7 testów live świadomie wyłączonych.

Nie przedstawiać tego historycznego wyniku jako wyniku nowych testów.

<a id="podetap-3-9"></a>

### 27.9. Podetap 3.9 – organizacja implementacji

<a id="decyzja-3-9-1"></a>

#### 3.9.1. Pakiety implementacyjne

Etap 3 dzielimy na sześć pakietów.

**3A – aktualizacja dokumentacji**

- Specyfikacja funkcjonalna v2.2.
- Plan implementacji.
- Kontekst projektu.
- Bez zmian kodu, testów i bazy danych.

**3B – model domenowy i statusy**

- Model domenowy.
- Niezależne statusy.
- Tryby wystawiania.
- Kontrola przejść.
- Niezmienniki.
- Testy domenowe.

**3C – persystencja, historia, snapshoty i migracje**

- Mapowania EF Core.
- Relacje i ograniczenia SQL.
- Historia i snapshoty.
- Migracje.
- Testy persystencji i migracji.

**3D – idempotencja i współbieżność**

- Rejestr operacji.
- Kontrola wersji.
- Atomowość.
- Mechanizmy współbieżności.
- Testy.

**3E – uprawnienia, serwisy aplikacyjne i API**

- Model uprawnień.
- Egzekwowanie uprawnień.
- Serwisy aplikacyjne.
- Kontrakty API.
- Integracja z modelem domenowym.
- Testy.

**3F – pełna regresja i odbiór**

- Pełne testy.
- Przegląd zgodności ze specyfikacją.
- Przegląd bezpieczeństwa i izolacji tenantów.
- Aktualizacja dokumentacji.
- Przygotowanie odbioru etapu 3.

Po każdym pakiecie:

- Weryfikujemy zmiany.
- Uruchamiamy odpowiednie testy, z wyjątkiem pakietu dokumentacyjnego 3A.
- Analizujemy raport.
- Wykonujemy commit po akceptacji użytkownika.

Jeżeli zależności istniejącego kodu wymagają niewielkiego przesunięcia prac między pakietami, przedstaw propozycję i uzasadnienie przed wprowadzeniem zmian.

Nie oznaczaj pakietów implementacyjnych jako zakończonych bez wykonania i odbioru prac.

## 28. Decyzje etapu 4A — 2026-12-03 (nadrzędne)

Właściciel zaakceptował podział etapu 4 na pakiety 4A–4C. **B2 zastępuje wcześniejszy wybór metody VAT per pozycja:** metoda jest wspólna dla dokumentu, cztery dotychczasowe wartości enumów pozostają bez zmian, PriceBasis pozostaje per pozycja. W metodach sumacyjnych VAT grupy wynika z sumy podstaw według stawki. Nie alokujemy różnic VAT/netto/brutto na pozycje; każda pozycja i podsumowanie zachowują własną zależność netto+VAT=brutto. Różnice sum pozycji i podsumowania są prawidłowe, nie wymagają akceptacji i nie oznaczają niekompletnych obliczeń. Kwota do zapłaty wynika z podsumowania dokumentu. Starsze zapisy o metodzie per pozycja i alokowaniu różnic są historyczne i ustępują B2.

4A: kontrakty, rabat na jednostkę, reprezentacja niekompletności i wyników przed globalnym rabatem, techniczna walidacja Draft, model EF/migracja i testy. 4B: docelowy kalkulator, dokładna alokacja i jej niewykonalność, VAT PLN, pełne wyniki częściowe i konwersja typu ceny. 4C: kalkulator React, wspólne wektory i końcowa integracja/odbiór. Dopuszczalne minimalne zmiany kalkulatora w 4A służą bezpiecznej obsłudze kontraktów; niewspierane obliczenia nie mogą prowadzić do zatwierdzenia. Istniejących obliczeń nie oznaczamy nową wersją docelowego algorytmu.

Draft zachowuje biznesowo błędną ilość/cenę i rabaty w technicznych zakresach; skale: ilość 6, cena/rabat jednostkowy 8, procent 4, kwota rabatu całej pozycji/globalnego 2. Błędne identyfikatory, relacje tenantowe, przekroczenie technicznego zakresu i precyzji nadal blokują zapis. Bez cichego zaokrąglania wejścia.

Właściciel dopuszcza utratę obecnych danych testowych, ale preferujemy prostą migrację zachowującą dane. Nie usuwamy historii migracji. Nadal chronimy historyczne zatwierdzenia, snapshoty i wersje obliczeń. Nie wykonujemy migracji ani usuwania/odtwarzania roboczej bazy; zaległe 3D/3E również poza tym zadaniem. 4A zaimplementowano i zweryfikowano, bez formalnego odbioru.

### 28.1. Kontrakty 4A i granice bieżącej implementacji

Metoda VAT pozostaje polem dokumentu: `PerLineNet=0`, `PerLineGross=1`, `ByNetTotals=2`, `ByGrossTotals=3`. `PriceBasis` pozostaje polem pozycji. Rabaty: `Percent=0`, `Amount=1` (cała pozycja), `UnitAmount=2` (jednostka). Ostatni rodzaj jest dopuszczalny tylko dla pozycji, nie dla rabatu globalnego. Transport wartości finansowych nadal wykorzystuje ExactDecimal; nie wprowadzamy liczb zmiennoprzecinkowych.

Techniczne zakresy Draft zachowują dotychczasowe moduły wartości i dopuszczają oba znaki: ilość do ±9999999999999999.999999 (6 miejsc), cena i rabat jednostkowy do ±99999999999999.99999999 (8 miejsc). Procent (4 miejsca) i rabat kwotowy całej pozycji/globalny (2 miejsca) mają moduł nie większy niż 9999999999999999.99. Nie jest to zakres biznesowo poprawnych rabatów. Nieprawidłowa precyzja, przekroczenie zakresu, nieznany enum, zduplikowany identyfikator lub obca relacja nadal blokują zapis. Nie ma cichego zaokrąglania wejścia.

Ilość niedodatnia, cena ujemna, procent spoza 0–100 lub kwota rabatu przekraczająca podstawę pozostają zapisane w Draft wraz z informacją o niekompletności/błędzie. `CalculationIssues` zawiera ścieżkę, kod i opis przyczyny. Istniejące nullable wyniki pozycji oraz sumy dokumentu reprezentują brak wyniku; rzeczywiste zero pozostaje zerem. Nie obliczamy pełnego zestawu częściowych wyników poprawnych pozycji w 4A — to zależność od 4B, nie deklaracja zakończenia §2.5 całego etapu 4.

`ResultsBeforeGlobalDiscount=true` oznacza zachowane wyniki pozycji i grup **przed** rabatem globalnym, z `CalculationComplete=false` i końcowymi netto/VAT/brutto/VAT PLN równymi null. W 4A powstają one, gdy pozostałe dane umożliwiają kompletne obliczenie bazowe PLN. Przy innych błędach lub brakach wyniki mogą pozostać null; pełna obsługa częściowa należy do 4B. Wartość żądanego rabatu jest zachowana bez korekty.

Minimalna integracja B2 rzeczywiście zmienia obliczenia grup, niezależnych pozycji i kwoty dokumentu. Nowe obliczenia mają wersję `sales-v3-4a`; nie oznacza ona wykonania algorytmu 4B. Nie przepisujemy wersji ani wyników istniejących rekordów. Odczyt historycznych snapshotów `sales-v3` zachowuje ich reguły alokacji, bez ponownego obliczania; odczyt nowej wersji dopuszcza niezależne wyniki grup sumacyjnych, zachowując tożsamości arytmetyczne i zgodność sum dokumentu z grupami.

**Przejściowa granica 4A:** rabat na jednostkę, każdy dodatni rabat globalny oraz VAT PLN dla waluty obcej otrzymują jawne kody `UnitDiscountPending4B`, `GlobalDiscountPending4B`, `VatPlnPending4B`. Draft można zapisać; zatwierdzenie i wystawienie są zablokowane. Nie uruchamiamy starej alokacji ani starego przeliczenia zagranicznego VAT jako wyniku zgodnego z nowymi regułami. Dopuszczalne różnice wynikające wyłącznie z B2 nie powodują takiej blokady. Dokładna alokacja i jej niewykonalność, docelowy VAT PLN, pełne wyniki częściowe, konwersja typu ceny i React pozostają odpowiednio w 4B/4C.

## Formalne zamknięcie pakietu 4A — 2026-12-04

Właściciel formalnie zaakceptował i zamknął 4A na podstawie raportu implementacji i pozytywnego niezależnego audytu. Ten wpis zastępuje wcześniejsze statusy oczekiwania na audyt/odbiór; wcześniejsze wyniki i decyzje pozostają historią. Decyzja B2, model i migracje pozostają bez zmian.

Nowy obowiązujący baseline: **4778/4778** — .NET **4201/4201**, GUS offline **13/13**, React **400/400**, Playwright **164/164**, zero błędów i pominięć. Przyrost **39 unikalnych przypadków** względem historycznego baseline **4739**. Audyt: Critical 0, High 0, Medium 0, Low 0 nowych; brak ustaleń blokujących. Niezależnie uruchomiono 138/138 istniejących testów, wykonano 107 asercji diagnostycznych oraz 14/14 wektorów finansowych B2; potwierdzono niezmienność 1052 plików. Powtórzeń, asercji i historycznych testów audytowych nie doliczamy do baseline.

Zachowano przejściowy sales-v3-4a i historyczną interpretację sales-v3 bez przeliczania snapshotów. Pending4B dla rabatu jednostkowego, dodatniego globalnego i waluty obcej blokuje zatwierdzanie niewspieranych obliczeń. Zachowano ograniczenie Down migracji 20261203202341_AddSalesInvoiceDraftCalculationState (ujemna ilość/cena: SQL 51091); rollback schematu nie jest uniwersalnym rollbackiem aplikacji. Audyt obejmował kod, diff, dokumentację, artefakty i izolowane LocalDB; nie był pełnym audytem podatkowym/FA(3), testem live KSeF/GUS ani benchmarkiem produkcyjnym. OPT1-AUD-R01 pozostaje otwarte, nieblokujące Low, z obowiązkiem analizy najpóźniej przy aktualizacji EF Core lub zmianie objętych zapytań. Gwarancje i ograniczenia etapu 3/C1/OPT1 pozostają bez zmian.

**Odbiór kodu nie oznacza wdrożenia.** Migracje 3D/3E oraz 4A nadal nie zostały wykonane na roboczej bazie. Nie wykonywano na niej żadnych operacji.

**Dokładny punkt wznowienia: pakiet 4B — algorytmy kalkulatora i przypadki referencyjne.** Zakres: pełna B2 przy jednej metodzie VAT dokumentu i niezależnym PriceBasis pozycji; trzy rodzaje rabatów pozycyjnych; rabaty globalne, dokładna alokacja i rozpoznawanie matematycznej niewykonalności, remisy według kolejności pozycji; pełne wyniki częściowe i obsługa błędnego rabatu globalnego; docelowy VAT PLN, precyzja i zaokrąglenia; konwersja typu ceny z zachowaniem wartości ekonomicznej; docelowe wersjonowanie oraz niezależnie wyprowadzone przypadki referencyjne i wspólne wektory JSON. Obowiązuje aktualna specyfikacja i B2, bez powrotu do metody VAT per pozycja. Projektowania ani implementacji 4B/4C nie rozpoczęto.

Zamknięcie obejmuje tylko aktualizację trzech istniejących dokumentów odbiorowych po audycie. Implementacja, testy, konfiguracje i migracje nie są dodatkowo zmieniane; regresji nie powtarzano. Manifest zaakceptowanego pakietu: 28 M / 5 N, 33 pliki. Commit: `Implement sales invoice calculation contracts and draft validation`; zwykły push origin/master, bez force push.

## Implementacja 4B-A — 2026-12-04

4B-A zaimplementowano i zweryfikowano, bez formalnego odbioru. Zaakceptowany podział: 4B-A — podstawowe obliczenia B2, rabaty pozycyjne, częściowe wyniki i wektory; 4B-B — globalne rabaty, dokładna alokacja, remisy według kolejności i niewykonalność; 4B-C — waluty/VAT PLN, konwersja typu ceny, docelowe wersjonowanie i integracja. B2 nadal oznacza jedną metodę VAT dokumentu i niezależny PriceBasis pozycji. 4B-B/4B-C/4C nierozpoczęte.

Stan początkowy: master, HEAD/lokalny origin/master/rzeczywisty master zgodne: 54ef89dd550f41a3658db6b3b15ff72a8e5f7f33; czysty katalog i staging, etap 3 i 4A formalnie zamknięte. Formalny baseline 4778 = 4201 .NET + 13 GUS offline + 400 React + 164 Playwright pozostaje punktem odniesienia do odbioru 4B-A.

Rabat procentowy obliczamy od dokładnego iloczynu ilości i ceny; UnitAmount=2 oznacza ilość razy rabat jednostkowy, Amount=1 kwotę całej pozycji. Rabaty odejmujemy przed VAT w podstawie ceny wejściowej. Zaokrąglenie podstawy do 2 miejsc AwayFromZero następuje dopiero po odpowiedniej konwersji; podstawy sumacyjne są dokładną sumą ułamków BigInteger. VAT wynika z zaokrąglonej właściwej podstawy, pozostała kwota z tożsamości netto+VAT=brutto. Nie alokujemy różnic VAT na pozycje; sumy i należność z podsumowań.

Poprawne pozycje zachowują wyniki przy błędach innych pozycji; błędne mają nullable wyniki, końcowe sumy są null, grup częściowych nie prezentujemy jako kompletnych. Zakres/utrata dokładności iloczynu lub odejmowania daje ArithmeticRange bez utraty wejścia i bez zatwierdzenia. Po korekcie błędy znikają, po zepsuciu danych stare wyniki są usuwane. Rabat 100% z reprezentowalnymi wynikami może dać kompletne zero; walidator biznesowy emituje nieblokujące ZeroInvoiceAmount. Brak wymaganego Value obiektu rabatu jest błędem struktury istniejącego nienullowalnego kontraktu (JsonRequired), a nie domyślnym zerem; nie dodano nullable modelu rabatu ani migracji.

Wersja przejściowa sales-v3-4ba obejmuje faktyczne nowe obliczenia. Snapshoty sales-v3-4a i sales-v3 zachowują interpretację, bez przepisywania lub automatycznego przeliczania. Pending4B rabatu jednostkowego usunięto; dodatni rabat globalny i waluta obca nadal są niekompletne. Zachowano oznaczone wyniki sprzed rabatu globalnego, także dla poprawnych pozycji w częściowym Draft. Pełna alokacja, niewykonalność, VAT PLN, konwersja typu ceny i docelowa wersja należą do 4B-B/4B-C; React do 4C.

Wektory: docs/analysis/sales-invoice-4ba-vectors.json, wersja formatu 1, finanse jako stringi dziesiętne, enumy liczbowe bez zmiany tożsamości. 28 literalnych wektorów zawiera R1–R5, R10, R12–R15 i B2; oczekiwania pochodzą ze zlecenia i jawnej arytmetyki, nie z kalkulatora. R12: 1.25 * 100.12345678 = 125.154320975; netto125.15; VAT Round2(125.15 * 23/100)=28.78; brutto153.93. R5: 3 * 10=30; 10% lub 3 * 1 daje podstawę27 i VAT6.21; kwota całej pozycji1 daje29 i VAT6.67. R2: Round2(.03/1.23)=.02; VAT od .02 to .00. R3: Round2(.03 * 23/123)=.01. Nie stwierdzono sprzeczności z B2.

Pełna regresja: .NET 4255/4255 (1055 Integration i 3200 pozostałych), GUS offline 13/13, React 400/400, Playwright 164/164 — 4832/4832, zero błędów i pominięć. Przyrost 54 unikalnych przypadków wobec 4778: 50 domenowych (w tym 28 JSON) i 4 SQL/API. Dwa wcześniejsze przypadki błędnego UnitAmount otrzymały wartość przekraczającą cenę, ponieważ poprawny UnitAmount jest teraz obsługiwany; asercji odmowy nie osłabiono. Nie usunięto testów. Celowane 2006/2006 oraz 4/4 parametryzacje stawek przeszły. Poza repozytorium wykonano 4 pozytywne próby zatwierdzenia/snapshotu UnitAmount (16 asercji); nie doliczono ich ani powtórzeń do baseline. Build rozwiązania i typecheck/Vite poprawne; istniejące ostrzeżenia NU1510 i xUnit2031 pozostają.

Artefakty: %TEMP%/xksef-4ba-tests/regression-verified.trx (20,65 min), gus.trx; logi %TEMP%/xksef-4ba-*.log. Hashe kodu/testów podczas pełnej regresji: %TEMP%/xksef-4ba-hashes-final.json. Pierwszą regresję przerwano w celu uzupełnienia dokładnej arytmetyki. Pozostawiony testhost blokował kopiowanie DLL; zakończono własny proces i poprawnie ponowiono build i testy. Do wyniku zaliczono końcowy pełny przebieg. Po nim poprawiono wyłącznie kodowanie dwóch komunikatów i dokumentacji, bez zmian algorytmów; po korekcie komunikatów ponowiono testy celowane. Wektory i oczekiwania nie zmieniły się.

Nie zmieniono schematu SQL, konfiguracji, C1/OPT1, numeracji, uprawnień, hashy operacji i historii. Roboczej bazy nie otwierano ani nie migrowano (3D/3E/4A nadal niewykonane). OPT1-AUD-R01 otwarte, nieblokujące Low. Bez commita/push. Następny krok: niezależny audyt 4B-A i odbiór właściciela. Ograniczenia: kontrolowany ArithmeticRange dla niereprezentowalnych dokładnych pośrednich wyników decimal; brak Value odrzucany strukturalnie; nie deklarujemy pełnych wyników częściowych obcych walut. Brak nowej nierozstrzygniętej decyzji biznesowej/architektonicznej. Nie jest to benchmark produkcyjny ani pełny audyt podatkowy.


## Poprawki po audycie 4B-A — 2026-12-04

Niezależny audyt nie zaakceptował 4B-A: 660 prób, 615 zgodnych, 45 rozbieżnych (44 nieuzasadnione ArithmeticRange — AUD-R02 Medium; 1 przedwczesne zaokrąglenie — AUD-R01 High). Zachowane kompletne artefakty wykorzystano do ponownej kontroli. Przyczyną było wymaganie decimal dla dokładnych wartości pośrednich oraz przybliżanie ułamka przed zaokrągleniem pieniędzy. Historyczny opis ograniczenia pośrednich decimal powyżej nie określa już aktualnego algorytmu.

Lokalne ułamki BigInteger zachowują dokładność mnożenia, trzech rodzajów rabatu, odejmowania, konwersji podstawy i sumowania. Podstawa pozycji/grupy oraz VAT nadal podlegają wymaganym Round2 AwayFromZero. Decimal powstaje dla zaokrąglonych kwot i dokładnego wymaganego LineDiscount, bez użycia tego decimal w dalszym obliczaniu podstawy. Zachowano kontrolę rzeczywistych przekroczeń wymaganych wyników, wyniki częściowe, null niekompletnych sum i blokadę zatwierdzenia.

Ponowiono 660/660 prób bez zmiany matematyki modelu, 0 rozbieżności, naprawiono implementacyjnie wszystkie 45 wcześniejszych przypadków. JSON: 118/118 (90 nowych). Dodano 16 przypadków rzeczywistego przekroczenia zakresu i 2 testy API/SQL/approve/replay/snapshot dla obu ustaleń. Jeden wcześniejszy test błędnej odmowy zmieniono na poprawne dokładne oczekiwania; niczego nie usunięto. Przyrost: 108 względem niezaakceptowanego 4832, 162 względem formalnego 4778; powtórzeń i prób audytowych nie doliczamy. Pełna końcowa regresja: 4940/4940 — .NET 4363/4363 (1057 Integration, 3306 pozostałych; 17,12 min), GUS offline 13/13, React 400/400, Playwright 164/164, 0 błędów i pominięć. Build rozwiązania i TypeScript/Vite poprawne. Końcowe hashe kodu/testów/wektorów zgodne; porównanie 1055 plików z audytem wykazało dokładnie 9 oczekiwanych zmian. Manifest 12 M / 3 N, staging pusty, brak usunięć. Poprawki gotowe do niezależnego audytu.

Artefakty poprawek: %TEMP%/xksef-4ba-fixes-tests/ (before-reference-report.json, reference-report.json, resolved-findings.json, vectors-report.json, targeted-verified.trx, regression-final.trx, final-verification-summary.json, frozen-hashes.json), logi %TEMP%/xksef-4ba-fixes-*.log. Szczegółowy raport algorytmu, scenariuszy, manifestu i testów: końcowy rozdział SalesInvoiceImplementationPlan.md.

JsonRequired dla Value rabatu pozostaje: Draft z wybranym rodzajem rabatu i pustą wartością nie ma obecnie reprezentacji. To kwestia do ponownej oceny przy formularzu React w 4C, a nie definitywnie zaakceptowane ograniczenie funkcjonalne.

AUD-R01/AUD-R02 oczekują niezależnej weryfikacji poprawek; nie są formalnie zamknięte, 4B-A nie jest formalnie zaakceptowany. Baseline formalny 4778, sales-v3-4ba, interpretacja historycznych snapshotów i gwarancje etapów 3/4A/C1/OPT1 bez zmian. OPT1-AUD-R01 otwarte nieblokujące. Bez zmian schematu, migracji, roboczej bazy, commita/push i rozpoczynania 4B-B/4B-C/4C.

## Formalne zamknięcie pakietu 4B-A — 2026-12-04

Właściciel projektu formalnie zaakceptował i zamknął **4B-A dnia 2026-12-04**, wraz z poprawkami AUD-R01 i AUD-R02 oraz wszystkimi rozstrzygniętymi ograniczeniami nieblokującymi. **AUD-R01 (High) i AUD-R02 (Medium) są zamknięte** po pozytywnym niezależnym audycie. Ten wpis zastępuje wcześniejsze statusy oczekiwania na audyt/odbiór; wcześniejsze daty, wyniki i decyzje pozostają historią.

Nowy formalny baseline: **4940/4940** — **.NET 4363/4363** (1057 Integration, 3306 pozostałych), **GUS offline 13/13**, **React 400/400**, **Playwright 164/164**; zero błędów i pominięć. Przyrost względem poprzedniego formalnego baseline **4778** wynosi **162 przypadki**. Dodatkowe porównania audytowe, kontrole API/SQL, celowane powtórzenie sześciu testów oraz ponowne pełne przebiegi nie zwiększają baseline.

Niezależna weryfikacja finansowa: **6217 pozytywnych porównań matematycznych**, bez rozbieżności, oraz **268 pozytywnych kontroli API/SQL**, w tym persystencja, zatwierdzenie, replay, snapshoty, RowVersion i rollback. Usunięcie obu ustaleń potwierdzono; odtworzono wszystkie 660 historycznych scenariuszy i potwierdzono poprawę wszystkich 45 wcześniejszych rozbieżności. Nie powtarzano tych dodatkowych analiz podczas domknięcia samej bramki regresyjnej.

**REAUD-M01 zamknięte.** W poprzednim ponownym audycie 4357/4363 testów .NET przeszło, a sześć przypadków WPF nie mogło odczytać systemowego schowka (CLIPBRD_E_CANT_OPEN); nie wykazano związku z implementacją finansową. W końcowej weryfikacji potwierdzono dostępność schowka przez WPF i niezależne OleGetClipboard w STA (HRESULT 0x00000000), celowane powtórzenie dokładnie tych sześciu przypadków **6/6**, a następnie pełną regresję **4940/4940**, z ponownym zaliczeniem wszystkich sześciu. Czas końcowego .NET: 17,21 min. Nie zmieniano kodu, testów, asercji, konfiguracji systemowej ani procesów użytkownika w celu uzyskania tego wyniku.

**REAUD-L01 rozstrzygnięte, nieblokujące:** świadomie zachowano oba wektory ze względu na ich odrębne znaczenie dokumentacyjne. Plik zawiera **118 wektorów obejmujących 117 unikalnych wejść**; liczba zarejestrowanych przypadków testowych nie oznacza liczby różnych scenariuszy matematycznych.

Pomiary dla **10 000 poprawnych pozycji**: **244–358 ms** oraz **171–178 MiB łącznych alokacji na obliczenie**. Łączne alokacje oznaczają sumę przydzielonej pamięci w trakcie próby, a nie jej jednoczesne zajęcie ani szczyt użycia. Są to lokalne pomiary Debug, nie gwarancja przepustowości ani SLA produkcyjnego. Alokacje BigInteger **nie blokują odbioru**; ich ponowna ocena pozostaje zadaniem przyszłych testów wydajnościowych i współbieżności.

Zachowano otwarte zagadnienia:

- **OPT1-AUD-R01:** otwarte, nieblokujące Low; ponowna analiza najpóźniej przy aktualizacji EF Core lub zmianie objętych zapytań.
- **JsonRequired / Value rabatu:** Draft z wybranym rodzajem rabatu i pustą wartością nie ma obecnie reprezentacji. Ponowna ocena przy projektowaniu formularza React w **4C**; nie uznaje się tego za definitywnie zaakceptowane ograniczenie funkcjonalne.
- **Wydajność BigInteger:** ponowna ocena alokacji i czasu podczas przyszłych testów wydajnościowych i współbieżności, bez dodatkowych optymalizacji w zamykanym pakiecie.

Zachowano sales-v3-4ba, historyczne interpretacje sales-v3/sales-v3-4a i niezmienność snapshotów. B2, skale i zakresy wejść, ExactDecimal, model SQL, izolacja tenantów, autoryzacja, idempotencja, atomowość, RowVersion, rollback, ochrona do COMMIT, numeracja i mechanizmy C1/OPT1 pozostają bez zmian. Dodatni rabat globalny oraz waluta obca nadal mają granice Pending4B; nie uznano odłożonych funkcji za zrealizowane. Odbiór kodu nie oznacza wdrożenia ani migracji roboczej bazy; roboczej bazy nie otwierano i nie zmieniano.

**Dokładny punkt wznowienia: pakiet 4B-B, nierozpoczęty.** Jego analizy, projektowania i implementacji nie rozpoczęto. 4B-C i 4C również pozostają nierozpoczęte. Rozpoczęcie dalszej pracy wymaga osobnego zlecenia.

## Odłożenie rabatów globalnych i pakietu 4B-B — decyzja właściciela 2026-12-04

**Status 4B-B: ODŁOŻONY (Deferred)** po zatrzymaniu na etapie matematycznym, przed integracją produkcyjną. Pakiet nie jest zaimplementowany, formalnie zaakceptowany ani anulowany. Nie kontynuujemy alokacji, badania wykonalności ani wyznaczania najbliższych osiągalnych rabatów. Ten wpis jest nadrzędny wobec wcześniejszych planów realizacji 4B-B i punktów wznowienia wskazujących ten pakiet.

W aktualnie realizowanej wersji użytkownik może stosować rabaty pozycyjne: procentowy, kwotowy na pozycję i kwotowy na jednostkę, zgodnie z zaakceptowanym 4B-A. Nie udostępniamy stosowania rabatów globalnych. Zachowujemy cztery metody VAT dokumentu, niezależny PriceBasis, dokładną arytmetykę i B2. Dotychczasowe wymagania rabatów globalnych są materiałem przyszłościowym, a nie warunkiem odbioru aktualnej wersji.

Pozostają encje i właściwości, DTO, kolumny SQL, persystencja, pola wynikowe, wersje algorytmów i historyczne snapshoty przygotowane dla rabatów globalnych. Nie wykonujemy migracji ani usuwania danych. Dodatni rabat globalny przekazany bezpośrednio przez API pozostaje zachowany w Draft, otrzymuje GlobalDiscountPending4B (albo istniejący kod błędu niepoprawnego rabatu), CalculationComplete=false i końcowe sumy null. Wyniki sprzed rabatu są jawnie oznaczone ResultsBeforeGlobalDiscount; nie oznaczają zastosowania rabatu. Zatwierdzenie musi być odrzucone. Nie ignorujemy żądania, nie zerujemy go automatycznie i nie przepisujemy historii. Istniejący kod Pending4B pozostaje technicznym identyfikatorem blokady; nie stanowi obietnicy realizacji w najbliższym pakiecie. Nie ma potrzeby zmiany kodu produkcyjnego.

**Archiwum 4B-B do ewentualnego ponownego rozpatrzenia:**

- 4B-B.1: zaakceptowano rabat ekonomiczny, procent od wartości dokumentu po rabatach pozycyjnych, wyzerowanie netto/VAT/brutto przy 100%, B2, największe reszty i remisy według kolejności; rozdzielenie alokacji nominalnej od efektu ekonomicznego.
- 4B-B.2: zaakceptowano jawną propozycję rabatu kwotowego także dla żądania procentowego, obie jednakowo bliskie propozycje, brak automatycznej zmiany żądania, zapis Draft, blokadę zatwierdzenia oraz kontrolę aktualności i wersji przy zastosowaniu propozycji.
- 4B-B.3: zachowujemy odniesienie wskazane przez właściciela. Odrębna treść tej decyzji nie występuje w bieżącym repozytorium ani dostępnych zleceniach; nie odtwarzano jej z domysłów. Zachowany raport matematyczny obejmuje problem jednostki/precyzji alokacji i roli największych reszt.

Zachowujemy kontrprzykłady z raportu matematycznego: dla PerLineGross, ceny brutto 0.03 i VAT 23% groszowe odjęcia od dokładnej podstawy netto 1/41 nie pozwalają wyzerować pozycji przy 100%; dla PerLineNet i cen brutto 0.01/0.04/0.04 zwiększenie nominalnego rabatu 0.03 do 0.04 zmniejsza efekt ekonomiczny 0.05 do 0.04. Nie są to defekty zaakceptowanego 4B-A. Artefakt: %TEMP%/xksef-4bb-mathematical-review-fc274c77/exact-counterexamples.json. Analizy i decyzje 4B-B.1–4B-B.3 stanowią archiwum, mogą zostać ponownie ocenione i nie są niezmiennymi wymaganiami przyszłej implementacji. Archiwalne warianty z raportu: A — dokładne proporcjonalne pomniejszenia podstaw i największe reszty dla raportowanych kwot; B — największe reszty sterujące rzeczywistymi odjęciami z dopuszczeniem alokacji podgroszowych oraz potrzebą ustalenia ich dziedziny i reprezentacji. Żaden wariant nie został wdrożony ani wybrany w tym zadaniu. Nie prowadzimy dalszych prac nad tym problemem w obecnym zakresie.

**Następny punkt wznowienia: pakiet 4B-C, nierozpoczęty.** Obejmuje waluty/VAT PLN, konwersję typu ceny, docelowe wersjonowanie oraz integrację pozostałego kalkulatora. Może być realizowany niezależnie od 4B-B: operuje na pozycjach po rabatach pozycyjnych, przy braku dodatniego rabatu globalnego; zachowuje blokadę nieobsługiwanych żądań globalnych. Usunięcie VatPlnPending4B w przyszłym 4B-C nie może usuwać GlobalDiscountPending4B. Nie wymaga solvera, propozycji ani alokatora rabatu globalnego. Analizy szczegółowej i implementacji 4B-C jeszcze nie rozpoczęto.

**4C i dalszy formularz React:** bez możliwości wprowadzania lub stosowania rabatu globalnego, bez jego propozycji i akceptacji. Zachować odczyt danych historycznych; istniejącego Draft z dodatnim rabatem globalnym nie wolno po cichu wyczyścić ani zatwierdzić. Sposób prezentacji blokady oraz ewentualnego jawnego usunięcia nieobsługiwanego żądania zostanie dopracowany w 4C; nie dodajemy edytora rabatu globalnego. Ukończenie 4B-B nie jest zależnością ani kryterium odbioru 4B-C, 4C ani podstawowego formularza; pozostają ich rzeczywiste zależności od kontraktów, pozostałych obliczeń i bezpieczeństwa. Testy alokacji/niewykonalności globalnej są odłożone, testy odrzucania nieobsługiwanych żądań pozostają obowiązkowe.

4B-A pozostaje formalnie zamknięty. Baseline **4940/4940** jest niezmieniony. OPT1-AUD-R01 pozostaje otwarte i nieblokujące. JsonRequired dla pustej wartości rabatu podlega ponownej ocenie w 4C; nie jest to definitywnie zaakceptowane ograniczenie funkcjonalne. Ponowna ocena alokacji pamięci i wydajności BigInteger pozostaje do przyszłych testów wydajnościowych i współbieżności.

## 4B-C — wiążące decyzje i realizacja (2026-12-04/05)

Właściciel zaakceptował plan całego 4B-C oraz poniższe decyzje 2026-12-04. Implementacja z 2026-12-05 nie jest formalnym odbiorem pakietu. Baseline formalny 4940/4940 pozostaje bez zmian.

**4B-C.1 (wariant A):** konwersja netto/brutto zachowuje wartości ekonomiczne. Brak dokładnej reprezentacji ceny jednostkowej nie oznacza odmowy, jeśli istnieje reprezentowalna cena zachowująca wymagane kwoty. Przy rzeczywistym braku rozwiązania zwracamy czytelny błąd bez zmiany danych; nie wdrażamy akceptowania różnicy. Dotyczy wszystkich trzech rabatów pozycyjnych, bez cichych korekt wartości ekonomicznej.

Realizacja: czysta konwersja zachowuje zaokrąglone netto/VAT/brutto każdej pozycji, podsumowania i dokumentu oraz dostępny VAT PLN. Procent rabatu pozostaje bez zmian. Rabat kwotowy jest wyrażany w nowej podstawie, z zachowaniem jego wartości netto przy kontraktowej precyzji: 2 miejsca dla Amount, 8 dla UnitAmount. Cena jest wybierana z pełnego reprezentowalnego przedziału, możliwie blisko standardowej konwersji; pojedyncza nieudana zaokrąglona próba nie dowodzi niewykonalności. Wymagany wynik LineDiscount musi mieć dokładną reprezentację decimal. Odmowa `PriceConversionNotRepresentable` nie zwraca zmienionej pozycji. Konwersja nie zmienia metody VAT, ilości ani pozostałych pozycji. Płatności są rewalidowane przez istniejący zapis; wpłaty nie są zmieniane.

**4B-C.2 (wariant A):** bieżący kalkulator obsługuje wyłącznie waluty o standardowej precyzji 2 miejsc. Pozostałe pozostają poza zakresem; nie redukujemy ich precyzji i nie rozszerzamy skali SQL. Jawna lista możliwości kalkulatora jest przecięciem dwumiejscowych walut oficjalnej listy ISO 4217 (SIX, publikacja 2026-09-17) ze słownictwem FA(3) dopuszczonym przez walidator. Lista w SalesInvoiceCurrencies nie zastępuje centralnego słownika etapu 5; brak kodu oznacza `UnsupportedCurrencyPrecision`, możliwość zapisu technicznie poprawnego Draft i blokadę zatwierdzenia. Historycznych snapshotów nie walidujemy ponownie według dzisiejszej listy walut.

**VAT PLN:** dla walut obcych dokładna podstawa netto pozycji po rabacie, wyprowadzona z jej PriceBasis, jest mnożona przez Rate/QuotedUnits. Sumujemy dokładne wartości według kodu VAT, zaokrąglamy podstawę grupy do 2 miejsc AwayFromZero i następnie VAT do 2 miejsc. Nie używamy zagranicznego zaokrąglonego VAT ani handlowego zaokrąglonego netto. Wynik grupy nie zależy od wybranej metody handlowego VAT. VAT PLN pozycji w nowej wersji dla waluty obcej jest null: wynik podatkowy należy do grupy, bez alokacji. Dla PLN zachowujemy zaakceptowane wyniki 4B-A, w tym B2.

**Częściowy Draft:** brak kursu pozostawia kwoty handlowe dokumentu i poprawnych pozycji; VAT PLN jest null, obliczenia niekompletne. Rzeczywiste przekroczenie zakresu VAT PLN również nie usuwa poprawnych kwot handlowych. W modelu SQL utrwalamy wyłącznie kompletne grupy podatkowe (kolumna VAT PLN grupy jest obowiązkowa); grupy bez wyniku VAT PLN są nieobecne w zapisanym TaxSummaries, a nie zastępowane zerami. Wyniki pozycji oraz handlowe sumy dokumentu pozostają zapisane. Po uzupełnieniu kursu zapis/przeliczenie odtwarza komplet grup. Zachowano reguły 4B-A dla błędnych pozycji i niekompletnych sum oraz blokadę dodatniego rabatu globalnego.

**Wersjonowanie:** nowe obliczenia oznaczono sales-v4. Historyczne sales-v3, sales-v3-4a i sales-v3-4ba zachowują swój kontrakt; odczyt zatwierdzeń nie uruchamia kalkulatora i nie przepisuje wyników. Nowy wariant walidacji B2 dopuszcza niezależne podsumowania, a dla walut obcych wymaga pustego VAT PLN pozycji i kompletnego VAT PLN grup/dokumentu. Nie zmieniono formatu wejścia, hashy operacji ani schematu SQL.

4B-B pozostaje Deferred. GlobalDiscountPending4B nadal blokuje zatwierdzanie; nie dodano alokatora, solvera ani propozycji rabatu globalnego. Nie rozpoczęto 4C ani dostawców słowników/kursów z etapów 5/8/14. OPT1-AUD-R01 otwarte nieblokujące; JsonRequired pustego rabatu do oceny w 4C; wydajność i współbieżność BigInteger do przyszłych testów.

## Formalny odbiór 4B-C — 2026-12-05

Właściciel formalnie zaakceptował i zamknął cały 4B-C wraz z niezależnym audytem bez błędów blokujących. Obowiązuje sales-v4. Nowy formalny baseline **5223/5223**: .NET **4646/4646**, GUS offline **13/13**, React **400/400**, Playwright **164/164**, zero błędów i pominięć; **+283** względem 4940. Niezależne **100 160 asercji kontrolnych** nie zwiększa baseline. Wyniki audytu: 6000 przypadków finansowych, 3600 ocen wykonalności, 960 przypadków dużych LineDiscount, 512 pełnych przeglądów małych przestrzeni, 112 granicznych kombinacji, 118/118 wektorów 4B-A (117 unikalnych wejść), kontrole walut, HTTP, snapshotów i modelu EF bez rozbieżności względem rozstrzygniętych wymagań. Szczegółowy trwały zapis odbioru i manifest 25 plików: końcowy rozdział planu implementacji.

**4BC-AUD-R01: informacyjne, rozstrzygnięte i zamknięte.** Konwersja chroni kwoty po rabacie i obecną regułę 8 miejsc rabatu jednostkowego; właściciel nie wymaga osobnego zachowania porównywalnej ceny przed rabatem i kwoty rabatu całej pozycji. Obecna implementacja pozostaje bez zmian.

**4BC-AUD-R02: Low, nieblokujące, zaakceptowane do ponownej oceny w 4C.** W 4C należy ocenić dostępność częściowych handlowych podsumowań VAT przy braku kursu. Obecnie TaxSummaries agregatu/DTO zawiera tylko grupy z kompletnym VAT PLN, a poprawne handlowe sumy nagłówka i pozycje pozostają dostępne. **Frontend nie może odtwarzać podsumowań B2 przez sumowanie zaokrąglonych pozycji.**

Zachowane pomiary konwersji 10 000 pozycji: lokalny rozgrzany Debug 609–615 ms, około 403 MiB **łącznych alokacji**; zimny proces 1166 ms, 416,64 MiB łącznych alokacji i około 64,44 MiB **szczytowego working set procesu** (około 19,96 MiB sterty po próbie). Alokacje nie są jednoczesnym zajęciem pamięci. To nie jest produkcyjne SLA ani test współbieżności.

4B-B pozostaje **Deferred**; nie projektujemy rabatów globalnych. Otwarte pozostają **OPT1-AUD-R01**, **JsonRequired do oceny w 4C**, **4BC-AUD-R02 do oceny w 4C** i **przyszłe testy wydajności oraz współbieżności BigInteger**. Przy zamknięciu potwierdzono zgodność 1061 plików z audytem; zmieniono tylko trzy dokumenty formalnego odbioru, bez powtarzania regresji, zmian zaakceptowanego kodu/testów i migracji SQL.

**Następny punkt wznowienia: analiza pakietu 4C — kalkulator i formularz faktury sprzedaży w React. Analiza i implementacja 4C pozostają nierozpoczęte.**

## 4C — wiążące ustalenia realizacyjne (2026-12-05)

Decyzja właściciela 4C.1, wariant A, dopuszcza ręczny formularz podstawowego Draft przed centralnymi słownikami i produktami. Wyjątek dotyczy kolejności, nie zmienia zaakceptowanych reguł finansowych ani zakresów etapów 5–7. B2, cztery metody VAT dokumentu, niezależny PriceBasis i sales-v4 pozostają obowiązujące. Brak rabatów globalnych w UI/kalkulatorze React; 4B-B Deferred.

Wybrany rabat pozycyjny może mieć jawne value:null: właściwość nadal musi istnieć w JSON, rodzaj jest zachowany w Draft, wynik tej pozycji jest nieobliczalny, pozostałe poprawne wyniki pozostają, a zatwierdzenie jest zablokowane. Brak całego obiektu rabatu nadal oznacza brak rabatu; nie jest tym samym co wybrany rabat z pustą wartością. Nie zamieniamy brakującej lub nieprawidłowej wartości na zero. Nieprawidłowy tekst pozostaje w stanie edycji i blokuje zapis technicznie niepoprawnego wejścia; do niezapisującego podglądu trafia projekcja z jawnym brakiem wartości, bez utraty tekstu i bez zmiany zapisanego dokumentu.

4BC-AUD-R02: formularz otrzymuje handlowe podsumowania VAT z niezapisującego podglądu istniejącego kalkulatora, także bez kursu, z nullable VAT PLN. CalculationComplete pozostaje odrębne od dostępności kwot handlowych. Nie rekonstruujemy B2 z zaokrąglonych pozycji. Utrwalone grupy i historyczne snapshoty zachowują dotychczasowy kontrakt; odczyt historycznego zatwierdzenia nie uruchamia kalkulatora bieżącej wersji. Oba zagadnienia są rozwiązane implementacyjnie w 4C i podlegają jego niezależnemu audytowi.

Kalkulator React opiera się na dokładnych ułamkach BigInt, bez decimal.js i binarnego Number w finansach. Przechowuje wejście ExactDecimal jako ciągi, ma limity wejścia i reprezentowalności oraz Web Worker dla większych dokumentów. Wyniki backendu są nadrzędne, rozbieżności jawne, a wejście użytkownika nie jest cicho nadpisywane. Konwersja przez istniejący endpoint stosuje atomowo cenę, podstawę i rabat tylko dla nadal aktualnej rewizji, z zachowaniem rozstrzygniętego 4BC-AUD-R01.

Zachowujemy pełne dane nieedytowanych sekcji, wpłaty, snapshoty, granularne prawa, tenanty, CSRF, RowVersion i OperationId. Wygaśnięcie sesji/utrata praw usuwa niedostępne dane mimo ochrony niezapisanych zmian. Formularz nie udostępnia zastępczego wystawiania przez samo zatwierdzenie. Granice późniejszych etapów, OPT1-AUD-R01 oraz przyszłe testy wydajności i współbieżności BigInteger pozostają bez zmian. Pomiary przeglądarki nie są deklaracją produkcyjnego SLA. Status odbioru 4C, wyniki i instrukcja uruchomienia znajdują się w końcowym rozdziale planu implementacji; formalny baseline nadal 5223/5223.

**Weryfikacja implementacji 4C:** 5601/5601 (.NET 4657, GUS offline 13, React 743, Playwright 188), zero błędów i pominięć; +378 względem formalnego baseline. Baseline formalny nadal 5223/5223. Pakiet gotowy do niezależnego audytu i odbioru wizualnego, bez formalnej akceptacji. Pełne wyniki, ograniczenia, przebiegi pośrednie, manifest i instrukcja uruchomienia w końcowym rozdziale planu. 4B-B Deferred; OPT1-AUD-R01 i przyszła ocena BigInteger otwarte; etapy 5–7 nierozpoczęte.

## Odbiór praktyczny 4C — trzecia partia zmian, 2026-12-05

Decyzją właściciela zrezygnowano z osobnego widoku listy projektów. Draft jest prezentowany na wspólnej liście Faktury sprzedaży jako „Projekt”; jest to etykieta interfejsu, bez nadawania ani utrwalania numeru. Stara trasa /app/sales-drafts przekierowuje do /app/invoices/sales. Trasy tworzenia i edycji oraz endpointy Draft pozostają dostępne. Dwuklik projektu otwiera formularz z aktualną autoryzacją i AllowedActions; dwuklik importowanej faktury nadal otwiera PDF.

Integracja pozostaje w React: istniejący pełny wynik faktur dla okresu plus wszystkie strony listy Draft i szczegóły dokumentów pobierane z maksymalnie czterema równoległymi odczytami. Dopiero kompletny zestaw jest przekazywany do wspólnego filtrowania, sortowania i liczników tabeli. Zmiana liczby wyników, duplikaty stron lub błąd szczegółów nie prowadzą do prezentacji częściowej listy. Nie dodano endpointu, kontraktu HTTP ani schematu SQL. Koszt dodatkowych odczytów rośnie z liczbą projektów; nie jest to potwierdzenie wydajności dla dowolnej skali ani transakcyjny snapshot wielu żądań.

Dla Draft filtr daty wystawienia dotyczy daty planowanej; projekt bez daty pozostaje widoczny przy tym rodzaju filtra. Przy filtrze przyjęcia do KSeF projekty są wykluczone, ponieważ nie mają takiej daty. Domyślny zakres 30 dni pozostaje bez zmian. Kwoty pochodzą z zapisanych wyników kalkulatora, bez odtwarzania B2 przez sumowanie pozycji; null pozostaje brakiem wyniku. Niekompletność i wyniki przed rabatem globalnym są oznaczane w opisie wiersza i informacji listy. Projekty nigdy nie zwiększają podsumowania wystawionej sprzedaży, również po filtrowaniu tabeli.

Oba przyciski zapisu przekierowują po sukcesie do wspólnej listy. Zachowywany jest kontekst filtrów dat, wyszukiwanie i stan tabeli (w pamięci klienta, z rozdzieleniem generacji sesji/tenanta). Jeżeli odpowiedź potwierdza starszą wysłaną rewizję, a użytkownik wprowadził w międzyczasie nowsze niezapisane zmiany, formularz pozostaje otwarty, aby ich nie utracić. Błąd zapisu nie przekierowuje.

Tylko wiersze automatycznie dodane przez Tab otrzymują nietrwały znacznik pustej pozycji. Opuszczenie dowolnej ich komórki usuwa nadal pusty wiersz po obsłużeniu zdarzeń edycji AG Grid. Wartości domyślne nie chronią przed usunięciem; rzeczywisty wpis, także zero lub nieprawidłowa liczba, chroni pozycję. Wiersze ręcznie dodane i wcześniej zapisane nie podlegają temu mechanizmowi. Zachowane są identyfikatory pozostałych pozycji, czyszczenie stanu walidacji i naturalne przeniesienie fokusu bez ponownego dodawania w tym samym zdarzeniu.

Jawna odmowa uprawnienia SalesInvoices.Read nie jest traktowana jako utrata członkostwa w tenancie; lista pokazuje wówczas tylko dostępne faktury importowane. Pozostałe odmowy 403 i wygaśnięcie sesji zachowują dotychczasową obsługę. Bez zmian zasad finansowych, numeracji, procesów wystawiania i roboczej bazy. Baseline formalny 5223/5223 pozostaje bez zmian; 4C nadal przed formalnym odbiorem i niezależnym audytem. Zachowano 4B-B Deferred, OPT1-AUD-R01, ustalenia JsonRequired oraz przyszłą ocenę wydajności i współbieżności BigInteger.
Weryfikacja końcowa tej partii: React 762/762 (23 pliki testowe), Playwright 207/207 (7,3 min), zero błędów i pominięć. TypeScript/Vite poprawne; dist odświeżony. Zachowano znane ostrzeżenie o dużym pakiecie JavaScript. Testy integracji klienta obejmują wielostronicowy odczyt, ochronę przed powtarzającymi się stronami i uprawnienia; Playwright obejmuje wspólną listę, podsumowania, oba zapisy, zachowanie filtrów/sortowania oraz usuwanie pozycji i fokus. Backend i kontrakty HTTP nie zmieniły się w tej partii, dlatego nie powtarzano regresji .NET/GUS offline. GUS w testach przeglądarkowych korzystał wyłącznie z atrap. Bez migracji, operacji na roboczej bazie, commita i push. Wyników tych nie przeliczono na nowy formalny baseline.

## Formalne zamknięcie etapu 4 — 2026-12-12

> **Formalny odbiór 4C i zamknięcie etapu 4 — 2026-12-12.** Właściciel zaakceptował 4C, późniejsze UX oraz rozwiązane 4C-AUD-R01–R04. Baseline odbiorowy **5739/5745**, 6 błędów schowka WPF objętych wyłącznie zaakceptowanym wyjątkiem, 0 pominięć; nie jest to całkowicie zielona regresja. 4C-REAUD-R01 otwarte Low do wznowienia 4B-B (Deferred); OPT1-AUD-R01 otwarte nieblokujące. Rozwój WPF tymczasowo wstrzymany, priorytet React i backend. Następny krok: analiza nierozpoczętego etapu 5 „Centralne słowniki VAT i walut”; bez rozpoczynania go w odbiorze. Pełne rozstrzygnięcia w końcowym rozdziale SalesInvoiceImplementationPlan.md. Wcześniejsze sprzeczne statusy poniżej są historią.

Poprzedni formalny baseline 5223/5223; przyrost wszystkich przypadków 522. Przed poprawkami audytowymi pełna regresja 5660/5660. Obecnie .NET 4673/4679, GUS offline 13/13, React 784/784, Playwright 269/269; razem 5739/5745, 6 błędów, 0 pominięć. Izolowane WPF 6/6 nie zastępuje pełnego wyniku; dokładna przyczyna nawrotowej blokady schowka pozostaje nieustalona. Kod/testy WPF zachowano, bez automatycznych wykluczeń. Nowe Low dotyczy wyłącznie błędnej diagnozy niepoprawnego zachowanego rabatu globalnego, bez różnicy kwot i bez obejścia zatwierdzania; reprodukcja, wpływ, zalecenie i przyszłe testy zapisane w końcowym rozdziale planu. Wyniki obu audytów, ograniczenia i pełny zakres przyjętych zmian UX również w tym rozdziale; historyczne rozstrzygnięcia finansowe pozostają bez zmian.

2079/2079 zgodnych wyników finansowych, 66/66 konwersji, 375 zamrożonych wektorów w 18 grupach, 45 nowych scenariuszy Playwright; ponowny audyt potwierdził R01–R04, 16 rozbieżności diagnostycznych Low i nie wykazał nowych problemów blokujących. Buildy/TypeScript/git diff --check poprawne. Nie ustanawia się wyniku 5745/5745. Nie implementowano 4B-B ani Low, nie rozwijano WPF, nie zastosowano migracji roboczej bazy i nie wywoływano live GUS/KSeF.

Historyczny punkt wznowienia przy odbiorze etapu 4: analiza etapu 5 — VAT z kodami FA(3), okresami i snapshotami, podstawy zwolnień i tekst własny, centralne Currencies z ISO 4217 i minor units, dostępność/kolejność VAT i domyślność. Późniejsze decyzje §28 zastępują wcześniejsze założenie wielu podstaw na pozycji i aktualizują punkt wznowienia. Przyszłe testy wydajności/współbieżności BigInteger i OPT1-AUD-R01 pozostają otwarte. Sam odbiór etapu 4 nie rozpoczynał etapu 5.

## 28. Historia decyzji etapu 5 — częściowo zastąpione 2026-12-13 (2026-12-12)

<a id="stage5-owner-decisions"></a>

**Status:** wszystkie grupy A1, A2, A3, B1, B2, B3 i B4 zaakceptowane. To wymagania, nie deklaracja implementacji. Szczegóły techniczne i podział 5A–5D w [planie](SalesInvoiceImplementationPlan.md#stage5-detailed-plan) są propozycją wykonawcy oczekującą na akceptację. W kwestiach etapu 5 niniejsze późniejsze decyzje mają pierwszeństwo; pozostałe decyzje etapów 2–4, B2 i sales-v4 pozostają w mocy.

### A1. Dostępność VAT i okresy

- Centralny słownik VAT, bez własnych stawek firmowych. Nowy wybór zależy od obowiązywania stawki i konfiguracji firmy.
- Wyłączenie stawki przez firmę jest preferencją, nie zmianą prawa. Istniejąca pozycja zachowuje stawkę i może być edytowana, zapisana i zatwierdzona, jeśli jej zastosowanie pozostaje prawnie poprawne. Po zmianie wartości niedostępnej stawki nie można wybrać ponownie jako nowego wyboru.
- Zmiana daty nie zmienia automatycznie stawki. Potencjalna niezgodność prawna wymaga ostrzeżenia i rozstrzygnięcia przed zatwierdzeniem; nie rozstrzygamy automatycznie niejednoznacznych przypadków podatkowych.
- Przygotować zweryfikowaną macierz okresów i reguł właściwej daty podatkowej, z oficjalnymi źródłami. Pełny zakres od 1.01.2026 i ogłoszone zmiany przyszłe według zaakceptowanych 5A-L1–L3 (§29); wcześniejsze reguły, jeśli wpływają na ten zakres. Bez pełnej rekonstrukcji od 2004 r. Nie utożsamiać daty wystawienia, daty sprzedaży i obowiązku podatkowego. Historia dokumentów bez zmian.

### A2. Pojedyncza opcjonalna podstawa zwolnienia

- Na pojedynczej pozycji najwyżej jedna opcjonalna podstawa: rodzaj odpowiadający P_19A/B/C i treść. Różne pozycje mogą mieć różne podstawy. Nie tworzymy kolekcji podstaw na pozycji.
- Treść ze słownika centralnego lub ręczna. Rodzaj wymaga treści i odwrotnie. Słownik zawiera rodzaj, treść, opis, okres obowiązywania i informacje o dostępności.
- Brak podstawy dopuszczalny w Draft, produktach i ustawieniach domyślnych. Wspólny model wartości dla tych miejsc; pełna kartoteka produktów dopiero w etapie 6.
- Ustawienia domyślne rozróżniają: Dziedzicz, Świadomie bez podstawy, Konkretna podstawa. Świadomy brak zatrzymuje dziedziczenie. Faktura utrwala rozstrzygniętą wartość i pochodzenie, nie odczytuje ich ponownie z bieżących preferencji.
- Zmiana zw na inną stawkę usuwa podstawę z pozycji. Ponowny wybór zw stosuje aktualne reguły domyślności. Duplikowanie pozycji zachowuje jej podstawę.
- UX spójny z zaakceptowanym formularzem 4C: bez przebudowy układu, utraty stabilnych identyfikatorów, obsługi szczegółów, edycji i ochrony nowszych rewizji.

### A3. Domyślność, kolejność i reset

- Hierarchia wartości: jawny wybór na fakturze → produkt → użytkownik w firmie → firma → system. Dostępność i kolejność nie są źródłem domyślnego wyboru.
- Niedostępna stawka produktu wymaga jawnego wyboru, bez automatycznego zastąpienia. Niedostępna ogólna preferencja użytkownika/firmy powoduje przejście do następnego poziomu. Brak dostępnej wartości domyślnej wymaga jawnego wyboru. Istniejące pozycje według A1.
- Kolejność systemowa → firmowa → indywidualna wpływa wyłącznie na prezentację. Użytkownik nie włączy stawki wyłączonej przez firmę.
- Reset usuwa nadpisanie i przywraca dziedziczenie, nie kopiuje bieżącej konfiguracji nadrzędnej.
- Firma dziedzicząca zestaw systemowy dziedziczy nowe dostępne stawki. Własny zestaw wymaga jawnego włączenia nowej stawki. Nowe dostępne stawki dopisywane na końcu indywidualnej kolejności.
- Nie zmieniamy automatycznie wartości domyślnych. Rozstrzygamy je przy tworzeniu nowych pozycji; nie aktualizujemy istniejących faktur. Przygotować wspólny model i punkt integracji produktów, bez kartoteki etapu 6.

### B1. Waluty i precyzja

- Jeden globalny słownik ISO 4217: kod, nazwa, symbol, minor units, aktywność, okres obowiązywania, jeśli znany, i zgodność z FA(3).
- Aktywność, dopuszczalność przez FA(3) i obsługa przez konkretną wersję kalkulatora są odrębne. Flaga administracyjna nie zmienia możliwości kalkulatora.
- Sales-v4 nadal tylko dla walut dwumiejscowych. Nowy wybór wyłącznie spośród aktywnych, dopuszczonych przez FA(3), wspieranych walut. PLN domyślnie i na początku listy; pozostałe według kodu ISO. Bez indywidualnej dostępności/kolejności firmy lub użytkownika.
- Zachować waluty historyczne i ich odczyt. Skale bez zmian: kwoty 2, ceny do 8, ilości do 6, procent rabatu do 4, kursy do 12. Bez rozszerzenia minor units i bez zmiany zaakceptowanych algorytmów.

### B2. Snapshoty i migracje

- Faktura zawiera niezależny snapshot, nie tylko FK. VAT: kod, wartość, kwalifikacja podatkowa, opis, okres, identyfikator i wersja źródła. Podstawa: rodzaj, treść, identyfikator i wersja źródła, pochodzenie. Waluta: kod, nazwa, symbol, minor units, wersja źródła. Ręczna podstawa nie wymaga fikcyjnego identyfikatora słownika.
- Snapshot powstaje już przy przypisaniu wartości w Draft. Zmienia się wyłącznie przy świadomej zmianie odpowiedniej wartości. Ilość, cena, rabat, niezwiązane pola, ponowne otwarcie lub aktualizacja słownika nie odświeżają metadanych ani dziedziczenia.
- Snapshot nie zastępuje walidacji prawnej/technicznej. Migracje addytywne, zachowanie danych; bez domniemanego uzupełniania metadanych historycznych. Zachować stare wersje kalkulatora, snapshotów, idempotencję i replay.
- Nie usuwać fizycznie opublikowanych wpisów podczas zwykłej aktualizacji, bez kaskad na dokumenty. Migracje roboczej bazy wymagają osobnej akceptacji.

### B3. Reprezentacja FA(3) i gotowość dokumentu

- Różne podstawy, także różnych rodzajów, łączymy w jednym polu P_19A/B/C. Deduplikacja identycznych podstaw; separator średnik. Priorytet pola A → B → C spośród rodzajów rzeczywiście obecnych na fakturze. Oryginalny rodzaj i treść każdej pozycji pozostają bez zmian.
- Zbiorcza treść maksymalnie 256 znaków po normalizacji zgodnej z XSD. Kontrola podczas edycji, bez automatycznego skracania. Brak podstawy lub przekroczenie limitu zbiorczego nie blokuje zapisu Draft.
- Zatwierdzenie dokumentu przeznaczonego do KSeF blokowane przy braku wymaganej podstawy lub poprawnej reprezentacji FA(3). P_19N nie służy do obchodzenia braku podstawy przy sprzedaży zwolnionej. DodatkowyOpis nie jest potwierdzonym obejściem pól ani limitów.
- Obsługa szczególnych wyjątków prawnych wystawiania poza KSeF dopiero w etapie 12; teraz bez dodatkowego mechanizmu ich kwalifikacji. Nie dodajemy przez to nowego trybu wystawiania ani ogólnego obejścia obecnych bramek zatwierdzania.
- Generator XML pozostaje w etapie 11; etap 5 dostarcza reguły gotowości i reprezentowalności, a nie generator.

Podstawa wcześniejszej analizy: lokalny [XSD](analysis/fa3-sources/schemat.xsd) i [pochodzenie źródeł](analysis/fa3-sources/README.md), [broszura MF z sierpnia 2026, s. 57–58](https://ksef.podatki.gov.pl/media/nuclnu0w/broszura-informacyjna-dotyczaca-struktury-logicznej-fa-3.pdf#page=57), [podręcznik MF cz. II z sierpnia 2026, s. 44](https://ksef.podatki.gov.pl/media/rronoxyt/podrecznik-ksef-20-cz-ii-wystawianie-i-otrzymywanie-faktur-w-ksef-06082026.pdf#page=44). XSD wymaga P_19=1 i jednego niepustego P_19A/B/C albo P_19N=1; typ tekstu xsd:token, 1–256 znaków. MF dopuszcza łączny opis różnych rodzajów w jednym polu. Strukturalne przejście zw + P_19N nie oznacza poprawności semantycznej.

Prawo analizowano oddzielnie: art. 106e ust. 1 pkt 19 i art. 106o [ustawy o VAT](https://eli.gov.pl/api/acts/DU/2026/1263/text/I/D20261263.pdf), §3 [rozporządzenia o wystawianiu faktur](https://eli.gov.pl/api/acts/DU/2021/1979/text.html) ze zmianami [1938/2024](https://eli.gov.pl/api/acts/DU/2024/1938/text.html) i [1742/2025](https://eli.gov.pl/api/acts/DU/2025/1742/text/I/D20251742.pdf). Wyjątki prawne nie są automatycznym zwolnieniem z wymogów struktury. Nie potwierdzono rzeczywistej walidacji KSeF wysyłką; publiczny [opis kontroli](https://raw.githubusercontent.com/CIRFMF/ksef-api/main/faktury/weryfikacja-faktury.md) nie dowodzi braku dodatkowych kontroli. Wyniki analizy nie są certyfikatem zgodności podatkowej. W 5A źródła i daty zostaną ponownie zweryfikowane dla publikowanego pakietu.

### B4. Publikacja i administracja

- Administracja systemowa oddzielona od tenantowej; prawa systemowe nie dają automatycznego dostępu do danych firm. Jeden wspólny katalog dla wszystkich firm; konfiguracje przechowują wyłącznie właściwe im ustawienia.
- Aktualizacje w kontrolowanych pakietach z wersją aplikacji, wersjonowane, atomowe i idempotentne. Każdy pakiet ma oficjalne źródła i daty weryfikacji kodów VAT, okresów, podstaw, ISO 4217 i FA(3).
- Bez panelu administratora globalnego i bez automatycznej synchronizacji zewnętrznej w etapie 5. Panel VAT firmy i preferencji użytkownika należy do etapu 5. Model umożliwia przyszły panel systemowy bez zasadniczej przebudowy.
- Przyszłe okresy obowiązują według dat, bez cyklicznej aktywacji wpisów. Kalkulator otrzymuje spójny zestaw danych, bez zapytań SQL/HTTP per pozycja. Bez dodatkowej infrastruktury bez wykazanej potrzeby.

### Granice i stan realizacji

Etap 4 i 4C formalnie zamknięte 2026-12-12. Baseline 5739/5745: .NET 4673/4679, GUS offline 13/13, React 784/784, Playwright 269/269; 6 zaakceptowanych błędów schowka WPF, 0 pominiętych. Wyjątek nie obejmuje nowych regresji. WPF wstrzymany, kod/testy zachowane. 4B-B Deferred; OPT1-AUD-R01 i 4C-REAUD-R01 nadal otwarte nieblokujące. Bez implementacji etapu 5, migracji, regresji, commita/push i live KSeF/GUS w zadaniu dokumentacyjnym.

## 29. Historyczne 5A-L1, 5A-L2 i 5A-L3 — wycofane 2026-12-13 (2026-12-12)

Właściciel zaakceptował wszystkie trzy decyzje i zlecił uzupełnienie wyłącznie 5A. Ten zapis zastępuje wcześniejszą nieokreśloną szerokość pełnej historii, nie zmienia decyzji A1–B4 w pozostałym zakresie. Pakiety 5B–5D nie zostały rozpoczęte.

**5A-L1, wariant C:** pełna weryfikacja od 1.01.2026 i ogłoszone zmiany przyszłe. Wcześniejsze przepisy uwzględnia się, jeżeli wpływają na transakcje tego okresu. Nie wymaga się odtworzenia całej historii od 2004 r. Wszystkie 14 kodów, poprawne informacje historyczne, import/odczyt/przegląd, snapshoty i wyniki obliczeń pozostają zachowane; bez domniemanego backfill. Granica jest granicą kompletności weryfikacji, nie datą ustanowienia stawek ani granicą przechowywania dokumentów. Historyczny Draft dopuszczalny; brak automatycznego potwierdzenia niezweryfikowanego okresu. Zakres może zostać później rozszerzony.

**5A-L2:** standardowa sprzedaż krajowa — pełna weryfikacja katalogu i reguł w tym okresie. Eksport/WDT/usługi poza Polską — znaczenie kodów i warunki; odwrotne obciążenie — także okresy. Marża, OSS, VAT RR, import, WNT, system kaucyjny i skład VAT — udokumentowane ograniczenia, bez implementacji procedur. Zaliczki/korekty — uwzględnić wpływ prawa na katalog, bez obsługi dokumentów. Brak implementacji wyłączonej procedury nie blokuje odbioru 5A. Nie rozszerzać kalkulatorów ani możliwości dokumentów.

**5A-L3:** automat sprawdza kod FA(3), zgodność wartości/kwalifikacji, zweryfikowane okresy, strukturalną kompletność podstawy i okres jej słownikowej wersji. Dostępność według firmy i integracja z dokumentem dopiero we właściwych 5B–5D. Bez pełnego klasyfikatora CN/PKWiU, automatycznej oceny prawa do zwolnienia i wszystkich dowodów WDT/eksportu. Jawny wybór jest decyzją podatkową użytkownika; brak klasyfikatora nie wymusza dodatkowego potwierdzenia każdej zwykłej faktury 23/8/5. Konkretna wykryta niejednoznaczność wymaga rozstrzygnięcia.

| Wynik | Znaczenie i docelowe zachowanie |
|---|---|
| Dopuszczalna | Reguły i dane potwierdzają wynik w sprawdzanym zakresie; Draft i zatwierdzenie dozwolone przy spełnieniu innych bramek. Nie jest pełną certyfikacją podatkową. |
| Niedopuszczalna | Zweryfikowana reguła wyklucza zastosowanie; Draft dozwolony, zatwierdzenie zablokowane. |
| Wymaga rozstrzygnięcia | Reguła zweryfikowana, brak faktów konkretnej transakcji; Draft dozwolony, zatwierdzenie po rzeczywistym rozstrzygnięciu. |
| Poza zakresem weryfikacji | Okres/procedura poza pełną weryfikacją; Draft dozwolony, zatwierdzenie po świadomym potwierdzeniu wyłącznie dla obsługiwanej procedury. |

Potwierdzenie nie omija znanej niezgodności, możliwości kalkulatora, nieobsługiwanej procedury, FA(3) ani innych blokad. Niezweryfikowana obowiązkowa reguła jest błędem/bramką publikacji, nie pozorną niejednoznacznością użytkownika. W 5A tylko model i kontrakt interpretacji, bez integracji Draft/save/approve/React i praw 5B–5D.

Publikowane podstawy: weryfikacja poprawności cytowania, wersji opisu i warunków w zaakceptowanym zakresie; nie wymagamy kompletnego wykazu wszystkich zwolnień ani gotowych propozycji B/C. Własny tekst A/B/C pozostaje przewidziany. Nie utożsamiać daty początku pełnej weryfikacji z datą ustanowienia podstawy.

Publikacja wymaga dowodów związanych z wersją i treścią wydania: zakres, źródła i wersje prawa, data przeglądu, wiersze macierzy, raport 33 zagadnień, niezależne oczekiwania testowe oraz hashe powiązania. Sam bool lub hash nie dowodzi poprawności prawa. Zmiana treści ma unieważniać poprzednie potwierdzenie. Nadal obowiązuje LegalMatrixNotVerified; bramka spełniona dopiero po weryfikacji wszystkich obowiązkowych elementów zakresu.


## 30. Nadrzędna zasada i uproszczenie etapu 5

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
## Etap 5 — zintegrowana konfiguracja VAT (2026-12-13)

Na nowe zlecenie właściciela wykonano pełny użytkowy przepływ ustawień firmy/użytkownika i integracji formularza; wcześniejszy podział 5A–5D pozostaje wewnętrzny. Ekran VAT/Ustawienia VAT: `/app/settings/vat`. Zrealizowano trwałe ustawienia, kolejność i domyślność, dziedziczenie/reset, centralne katalogi, serwerowe snapshoty i zachowanie historii. Nie implementowano produktów ani mechanizmów interpretacji prawa.

Do lokalnej roboczej xKsef po zweryfikowanej kopii zastosowano nową migrację `20261213100000_AddVatPreferencesAndReferenceSnapshots` (23 zgodne migracje) i opublikowano `central-technical-2026-12-13` (14 VAT, 7 podstaw, 307 walut). Danych biznesowych i dwóch zastosowanych migracji 5A nie zmieniano. Gotowy stan nie wymaga od właściciela SQL, EF ani publikacji.

Celowane .NET 176/176, React 73/73, rzeczywiste Playwright React–API–SQL 4/4 i wcześniejsze szczegóły pozycji 17/17. TypeScript/build poprawne. Szczegóły, rozliczenie R01–R08, manifest, wyniki i instrukcja ręcznej weryfikacji w [VatConfigurationStage5.md](VatConfigurationStage5.md).

Etap 5 nie jest formalnie odebrany; pełna regresja i niezależny audyt nadal wymagane. Baseline 5739/5745 bez zmian. Bez WPF, rabatu globalnego, live KSeF/GUS, commita/push i następnych pakietów.

## Akceptacja funkcjonalna i UX etapu 5 — 2026-12-13

Właściciel zaakceptował funkcjonalność i interfejs etapu 5, z jedną korektą nawigacji. Zrealizowano koło zębate **Ustawienia** z tooltipem, rozwijające listę kategorii; obecnie **VAT** kieruje do `/app/settings/vat`. Osobna pozycja VAT/Ustawienia VAT z menu głównego została usunięta. Zachowano uprawnienia, natywną obsługę klawiatury i dostępność; listę kategorii można prosto rozszerzyć.

Raport pełnej regresji i dokładne rozliczenie testów: [Stage5Regression20261213.md](Stage5Regression20261213.md). Niezależnego audytu nie wykonano — zostanie zlecony osobno po wynikach. To akceptacja funkcjonalna i UX, bez formalnego zamknięcia etapu 5 ani rozpoczęcia etapu 6. Baseline 5739/5745 oraz wcześniej zaakceptowane ograniczenie sześciu testów WPF związanych ze schowkiem pozostają punktem odniesienia; pełna regresja nadal obejmuje WPF. Bez commita/push.

Pełna regresja: .NET **4757/4763**, GUS offline **13/13**, React **813/813**, Playwright **276/276 + 4/4** (rzeczywiste React–API–SQL). Razem **5863/5869**, przyrost **+124** względem formalnego baseline **5739/5745**, który pozostaje bez zmian. Sześć niepowodzeń to dokładnie zaakceptowane przypadki schowka WPF; pozostałe **243/243** testów WPF przeszły. Brak pominiętych testów i nowych niepowodzeń poza tym ograniczeniem. Model EF zgodny, **23/23** migracje bez różnic, kompilacja .NET/TypeScript/Vite i `git diff --check` poprawne. [Pełny raport, zmienione pliki i inwentarz testów](Stage5Regression20261213.md). Własne API testowe i syntetyczna baza zostały posprzątane; istniejący preview 4173 pozostawiono bez zmian.

## Formalny odbiór etapu 5 — decyzja właściciela 2026-12-13

Właściciel formalnie zaakceptował i zamknął cały etap 5 (5A–5D), wszystkie poprawki audytowe i poprawki reaudytów, na podstawie pozytywnego Stage5FinalReaudit20261213.md oraz regresji 5760/5760. R01/R02/R06/R07/R08 zamknięte przez wycofanie zakresu interpretacyjnego; R03/R04/R05, S5-AUD-01–04 oraz S5-REAUD-01/02 zamknięte po potwierdzonych poprawkach. Końcowy reaudyt przyjęty. Wcześniejsze rekomendacje „do poprawek” i „nieodebrany” pozostają historią, zastąpioną tą decyzją; ich dowody i ograniczenia nie są usuwane.

Nowy formalny baseline: **5760/5760**, .NET bez WPF 4539/4539, GUS offline 13/13, React 908/908, Playwright 296/296 oraz 4/4 rzeczywiste API/SQL. 0 błędów/pominięć. Poprzedni formalny 5739/5745 zawierał 249 WPF (243 zaliczone, 6 niezaliczonych); jego porównywalny zakres bez WPF to 5496/5496. Przyrost **+264**: .NET +109, React +124, Playwright +31, GUS 0. Wyłączenie WPF nie jest naprawą ani dodatkowym zaliczeniem; zachowano jego kod/testy i nierozwiązane problemy.

Stan wdrożony lokalnie: **23 zgodne zastosowane migracje**, opublikowany **central-technical-2026-12-13**, sequence 2, **14 kodów VAT, 7 podstaw zwolnienia, 307 walut**. Odbiór nie wykonuje nowych operacji bazy ani migracji. Użytkownik odpowiada za wybór VAT; brak interpretera prawa pozostaje ostateczną zasadą projektu. Zabezpieczenia techniczne FA(3), autoryzacja i algorytmy finansowe bez zmian.

4B-B pozostaje Deferred; OPT1-AUD-R01 oraz 4C-REAUD-R01 pozostają otwarte, nieblokujące, w dotychczasowych warunkach wznowienia. Zachowano późniejsze przypisanie kursów, rat, autosave/lease, rozbudowy formularza i wystawiania; bez rozszerzenia odbioru. Ograniczenia reaudytu (w tym brak trace/screenshot pierwszego timeoutu, celowany zakres i współdzielony fixture) pozostają opisane w Stage5FinalReaudit20261213.md.

**Dokładny punkt wznowienia:** etap 6 „Kartoteka produktów i usług” — oczekiwanie na osobne zlecenie analizy zgodnie z istniejącym planem; potem plan i wymagane decyzje przed implementacją. Etap 6 pozostaje nierozpoczęty. W tej sesji odbioru nie powtarza się regresji/audytu i nie wykonuje jego analizy. Szczegółowy rejestr odbioru: Stage5Acceptance20261213.md.