# 4B.6E — audyt warunków transakcji i transportu FA(3)

Data audytu: 28.11.2026. Repozytorium: xKsef, gałąź `master`, HEAD `760aa4a5f099c9e1290b1e819532c1aca9594e3a`.

## 1. Wynik i granice ustaleń

**Nie ma obecnie pełnej ścieżki obsługi żadnego elementu `Fa/WarunkiTransakcji` w agregacie faktury sprzedaży.** Brakuje właściwości domenowych, kontraktów, mapowania, walidacji tej sekcji oraz jej reprezentacji w zatwierdzonym snapshocie. Istnieją przydatne typy adresów, identyfikatorów i kwalifikacji, infrastruktura zapisu JSON oraz mechanizm niezmiennego snapshotu. Nie są one dowodem obsługi konkretnych pól transportu.

Istnieje również szablon wizualizacji tej sekcji w `xKsef.Infrastructure/Visualization/styl.xsl:2113`. Odczytuje już dostarczony XML FA(3); nie stanowi modelu edycji, mappera agregatu ani generatora XML. Tej części nie należy implementować ponownie bez sprawdzenia potrzeb przyszłego generatora.

Audyt objął **52 ścieżki elementów**, łącznie z kontenerem, rozwinięciem `TPodmiot2` i czterema użyciami `TAdres`. Krotności poniżej dotyczą pojedynczego rodzica, a nie całej faktury. Zależności `choice` i opcjonalnych sekwencji są opisane osobno — samo `minOccurs="1"` wewnątrz alternatywy nie oznacza bezwarunkowego obowiązku wystąpienia pola.

Rozróżnienia stosowane w raporcie:

- **XSD** — potwierdzone typy, kolejność, krotności, alternatywy i ograniczenia schematu.
- **MF** — znaczenie biznesowe i uzupełnienia z broszury; nie utożsamiamy ich z ograniczeniami egzekwowanymi przez XSD.
- **Kod** — stan faktycznej implementacji w podanym HEAD.
- **Projekt / rekomendacja / decyzja** — propozycje przyszłych zmian, a nie istniejąca implementacja lub zatwierdzone dodatkowe reguły biznesowe.

Nie zmieniono kodu, migracji, testów, konfiguracji ani danych. Nie uruchamiano aplikacji, migracji ani komunikacji z KSeF. Jedynym nowym plikiem jest ten raport. Podane przez zlecającego wyniki `1927 Passed, 0 Failed, 15 Skipped` są wynikiem poprzedniej weryfikacji, nie nowym uruchomieniem testów podczas audytu.

## 2. Źródła i rozstrzyganie wymagań

### 2.1. Materiały źródłowe

| Źródło lokalne | Wykorzystana część / pochodzenie |
|---|---|
| `docs/analysis/fa3-sources/schemat.xsd:3441` | Cały `WarunkiTransakcji`, do końca elementu poprzedzającego `Fa/Zamowienie`; [oficjalny XSD CRD](https://crd.gov.pl/wzor/2025/06/25/13775/schemat.xsd), FA(3), wzór 13775, wersja 1-0E. |
| Ten sam XSD, `TPodmiot2` od linii 1558, `TNrVatUE` od 1291 | Rozwinięcie identyfikacji przewoźnika; ponadto `TAdres`, `TDataU`, `TDataCzas`, `TIlosci`, `TGLN`, słowniki i typy tekstowe w tym pliku. |
| `docs/analysis/fa3-sources/StrukturyDanych_v10-0E.xsd` | Import schematu; powiązanie zależnych typów `etd`. |
| `docs/analysis/fa3-sources/ElementarneTypyDanych_v10-0E.xsd` | Bazowe daty, czas, NIP, identyfikator podatkowy, stała `TWybor1`. |
| `docs/analysis/fa3-sources/KodyKrajow_v10-0E.xsd` | Zamknięty słownik `etd:TKodKraju`. Nie zastępować aktualnym słownikiem z zewnętrznego serwisu. |
| `docs/analysis/fa3-sources/broszura-fa3.pdf` | [Broszura MF, sierpień 2026](https://ksef.podatki.gov.pl/media/nuclnu0w/broszura-informacyjna-dotyczaca-struktury-logicznej-fa-3.pdf), strony drukowane 120–134, tabele 59–68, przykład 28; zasady formatów na stronach 4–6. |
| `docs/analysis/FA3_ELEMENT_MAPPING.md:864` | Dotychczasowa mapa elementów; pomoc do kontroli kompletności, nie dowód zaimplementowania wskazanych tam proponowanych właściwości. |
| `docs/analysis/fa3-sources/README.md` | Pochodzenie i identyfikacja zachowanych plików źródłowych. |
| `docs/XKSEF_CONTEXT.md` | Kontekst architektoniczny; aktualny stan zweryfikowano w kodzie, zamiast przyjmować historyczny opis za implementację. |

### 2.2. Uzupełnienia MF istotne dla projektu

Poniższe ustalenia pochodzą z broszury, w odróżnieniu od tabeli ograniczeń XSD:

- Strony 120–125: warunki transakcji i transport są dobrowolne; po wybraniu transportu obowiązuje minimalny zestaw rodzaju transportu i ładunku.
- Strony 122–123: kurs umowny opisuje przeliczenie uzgodnionej ceny na PLN; nie zastępuje kursu podatkowego. `WalutaUmowna` nie może być PLN, mimo że XSD dopuszcza PLN w ogólnym słowniku walut.
- Strony 124–125: dla umów i zamówień sprzed 1990 r. MF wskazuje możliwość użycia `DodatkowyOpis`.
- Strony 128–130: przykłady czasu używają `Z`; tabela przewoźnika wymienia nazwę bez oznaczenia fakultatywności. Samo to nie rozstrzyga wszystkich przypadków strefy czasowej ani nie zmienia opcjonalnej sekwencji nazwy w XSD.
- Strona 122: numery partii mogą mieć znaczenie dla obowiązków dotyczących opłaty od napojów. Dobrowolność sekcji w FA(3) nie zastępuje analizy obowiązków poza tą strukturą.

Nie znaleziono sprzeczności krotności między XSD a opisem sekcji. Rozbieżność zakresu waluty umownej jest uzupełnieniem semantycznym MF, a nazwa przewoźnika i reprezentacja czasu wymagają jawnej polityki aplikacji; patrz decyzje D3, D4 i D5.

## 3. Kompletny katalog XSD

### 3.1. Notacja i wspólne ograniczenia

Wszystkie ścieżki mają przestrzeń nazw `http://crd.gov.pl/wzor/2025/06/25/13775/`. Skróty w tabelach są dokładnymi prefiksami ścieżek:

- `W` = `/Faktura/Fa/WarunkiTransakcji`.
- `T` = `/Faktura/Fa/WarunkiTransakcji/Transport`.
- `I` = `/Faktura/Fa/WarunkiTransakcji/Transport/Przewoznik/DaneIdentyfikacyjne`.
- `A` = `/Faktura/Fa/WarunkiTransakcji/Transport/Przewoznik/AdresPrzewoznika`.

`tns` oznacza typy głównego schematu FA(3), `etd` — jego zależności. Typy anonimowe nie mają nazwy XSD; nie nadano im fikcyjnych nazw.

| Typ XSD | Dokładny zakres / format |
|---|---|
| `tns:TZnakowy` | `xs:token`, długość 1–256 po normalizacji whitespace właściwej dla token. |
| `tns:TZnakowy50` | `xs:token`, długość 1–50. |
| `tns:TZnakowy512` | `xs:token`, długość 1–512. |
| `tns:TGLN` | `xs:token`, długość 1–13. **Brak** wzorca cyfr, wymogu dokładnie 13 znaków i sumy kontrolnej w XSD. |
| `tns:TDataU` | Bazowy `etd:TData` / `xs:date`, zapis RRRR-MM-DD; przedział domknięty **1990-01-01 – 2050-01-01**. Nie stosować tu dolnej granicy dat faktury/płatności. |
| `tns:TDataCzas` | Bazowy `etd:TDataCzas` / `xs:dateTime`, whitespace collapse; od **2021-10-01T00:00:00Z** do **2050-01-01T23:59:59Z** włącznie. Brak dodatkowego wzorca wymuszającego literalne `Z`, brak ograniczenia liczby cyfr ułamka sekund. Uwzględnić semantykę porównania dat XSD przy braku strefy. |
| `tns:TIlosci` | `xs:decimal`, `totalDigits=22`, `fractionDigits=6`, wzorzec `-?([1-9]\d{0,15}|0)(\.\d{1,6})?`. Maks. 16 cyfr części całkowitej i 6 ułamkowej; XSD dopuszcza znak minus i zero. Nie jest to typ kwoty pieniężnej o dwóch miejscach ani kursu o 12 miejscach. |
| `tns:TKodWaluty` | Zamknięta lista kodów z tego XSD, nie dowolne trzy litery. Dodatkowe ograniczenie MF dla `WalutaUmowna`: bez PLN. |
| `tns:TRodzajTransportu` | `xs:integer`, dokładnie **1, 2, 3, 4, 5, 7, 8**; brak 6. |
| `tns:TLadunek` | `xs:integer`, dokładnie **1–20**. |
| `etd:TWybor1` | `xs:byte`, jedyna wartość **1**. Nie dopuszcza 0, 2 ani `false`. |
| `etd:TNrNIP` | `xs:string`, wzorzec `[1-9]((\d[1-9])|([1-9]\d))\d{7}`; 10 cyfr z dodatkowymi ograniczeniami pozycji. XSD nie sprawdza sumy kontrolnej. |
| `tns:TKodyKrajowUE` | `xs:normalizedString`, dokładnie `AT BE BG CY CZ DK EE FI FR DE EL HR HU IE IT LV LT LU MT NL PL PT RO SK SI ES SE XI`. Nie zamieniać EL na GR. |
| `tns:TNrVatUE` | `xs:string`, wzorzec `(\d|[A-Z]|\+|\*){1,12}`. Numer bez prefiksu przechowywanego osobno w `KodUE`; dopuszczalne także `+` i `*`. |
| `etd:TNrIdentyfikacjiPodatkowej` | `xs:string`, whitespace replace, długość 1–50. `NrID` ma anonimową restrykcję tego typu bez dodatkowych facetów. |
| `etd:TKodKraju` | `xs:normalizedString`, zamknięta enumeracja 254 wartości z `KodyKrajow_v10-0E.xsd`; sam wzorzec `[A-Z]{2}` nie wystarcza. |
| `tns:TPodmiot2` | Kompleks: dokładnie jeden wariant identyfikacji, a następnie opcjonalna sekwencja zawierająca nazwę. Rozwinięcie w tabeli 3.4. |
| `tns:TAdres` | Kompleks: kraj i pierwsza linia wymagane, druga linia i GLN opcjonalne. Rozwinięcie w tabeli 3.5. |

Znaczenia kodów transportu: `1` morski, `2` kolejowy, `3` drogowy, `4` lotniczy, `5` przesyłka pocztowa, `7` stałe instalacje przesyłowe, `8` żegluga śródlądowa. Inny transport jest osobną gałęzią, nie kodem 6.

Znaczenia kodów ładunku: `1` bańka, `2` beczka, `3` butla, `4` karton, `5` kanister, `6` klatka, `7` kontener, `8` kosz/koszyk, `9` łubianka, `10` opakowanie zbiorcze, `11` paczka, `12` pakiet, `13` paleta, `14` pojemnik, `15` pojemnik do ładunków masowych stałych, `16` pojemnik do ładunków masowych w postaci płynnej, `17` pudełko, `18` puszka, `19` skrzynia, `20` worek. Ładunek inny lub mieszany ma osobną gałąź.

### 3.2. Warunki transakcji — 11 ścieżek

| Ścieżka | Typ | Krotność i zależność | Znaczenie / dodatkowe ograniczenie |
|---|---|---|---|
| `W` | anonimowy complex / sequence | 0..1 | Dobrowolny kontener. W XSD dopuszczalny także pusty. |
| `W/Umowy` | anonimowy complex / sequence | 0..100 | Osobne uporządkowane wpisy umów. Sekwencja wewnętrzna 0..1; oba pola opcjonalne. |
| `W/Umowy/DataUmowy` | `tns:TDataU` | 0..1 | Data umowy; nie wymaga numeru. |
| `W/Umowy/NrUmowy` | `tns:TZnakowy` | 0..1 | Numer umowy; nie wymaga daty. |
| `W/Zamowienia` | anonimowy complex / sequence | 0..100 | Osobne wpisy zamówień; nie `Fa/Zamowienie`. Oba pola opcjonalne. |
| `W/Zamowienia/DataZamowienia` | `tns:TDataU` | 0..1 | Data zamówienia; nie wymaga numeru. |
| `W/Zamowienia/NrZamowienia` | `tns:TZnakowy` | 0..1 | Numer zamówienia; nie wymaga daty. |
| `W/NrPartiiTowaru` | `tns:TZnakowy` | 0..1000 | Numery partii na poziomie dokumentu. Brak powiązania z numerem wiersza w tej strukturze. |
| `W/WarunkiDostawy` | `tns:TZnakowy` | 0..1 | Uzgodnione warunki Incoterms. Brak zamkniętego słownika, osobnego roku edycji czy miejsca w XSD. |
| `W/KursUmowny` | `tns:TIlosci` | 1..1 w opcjonalnej sekwencji 0..1 | Występuje **razem** z walutą umowną. Informacja umowna, nie kurs obliczenia VAT. |
| `W/WalutaUmowna` | `tns:TKodWaluty` | 1..1 w tej samej sekwencji | Brak samodzielnego wystąpienia. Reguła MF wyklucza PLN. |

### 3.3. Transport i znacznik pośrednika — 17 ścieżek

| Ścieżka | Typ | Krotność i zależność | Znaczenie / dodatkowe ograniczenie |
|---|---|---|---|
| `T` | anonimowy complex / sequence | 0..20 w `W` | Jeden wpis opisuje jeden wybór rodzaju transportu i jeden wybór ładunku. |
| `T/RodzajTransportu` | `tns:TRodzajTransportu` | 1..1 w pierwszej gałęzi choice | Wyklucza `TransportInny` wraz z opisem. |
| `T/TransportInny` | `etd:TWybor1` | 1..1 w drugiej gałęzi choice | Wartość 1; wymaga `OpisInnegoTransportu`. |
| `T/OpisInnegoTransportu` | `tns:TZnakowy50` | 1..1 w drugiej gałęzi | Nie może wystąpić samodzielnie ani obok `RodzajTransportu`. |
| `T/Przewoznik` | anonimowy complex / sequence | 0..1 | Jeżeli podany, wymaga identyfikacji oraz adresu. |
| `T/NrZleceniaTransportu` | `tns:TZnakowy` | 0..1 | Numer zlecenia, odrębny od zamówienia towaru i numeru faktury. |
| `T/OpisLadunku` | `tns:TLadunek` | 1..1 w pierwszej gałęzi drugiego choice | Kod rodzaju ładunku/opakowania; mimo nazwy nie jest swobodnym tekstem. |
| `T/LadunekInny` | `etd:TWybor1` | 1..1 w drugiej gałęzi | Wartość 1, wymaga opisu; także dla ładunku mieszanego. |
| `T/OpisInnegoLadunku` | `tns:TZnakowy50` | 1..1 w drugiej gałęzi | Wyklucza `OpisLadunku`; nie może wystąpić bez znacznika. |
| `T/JednostkaOpakowania` | `tns:TZnakowy` | 0..1 | Dodatkowy opis opakowania zbiorczego, nie jednostka miary pozycji faktury. |
| `T/DataGodzRozpTransportu` | `tns:TDataCzas` | 0..1 | Początek transportu; nie wymusza końca ani adresu. |
| `T/DataGodzZakTransportu` | `tns:TDataCzas` | 0..1 | Koniec transportu; nie wymusza początku ani adresu. |
| `T/WysylkaZ` | `tns:TAdres` | 0..1 | Adres rozpoczęcia wysyłki; jeżeli obecny, musi spełniać `TAdres`. |
| `T/WysylkaPrzez` | `tns:TAdres` | 0..20 **na wpis transportu** | Uporządkowane miejsca pośrednie; nie jedna połączona linia tekstu. |
| `T/WysylkaDo` | `tns:TAdres` | 0..1 | Cel zleconego transportu; nie musi być adresem nabywcy. |
| `W/PodmiotPosredniczacy` | `etd:TWybor1` | 0..1 | Wartość 1 dla dostawy przez podmiot z art. 22 ust. 2d; transakcja łańcuchowa inna niż uproszczona trójstronna z art. 135 ust. 1 pkt 4. Nie jest to identyfikacja przewoźnika ani rola dodatkowego uczestnika. |
| `T/Przewoznik/DaneIdentyfikacyjne` | `tns:TPodmiot2` | 1..1, gdy jest przewoźnik | Rozwinięcie identyfikacji poniżej. |

### 3.4. Identyfikacja przewoźnika — 7 ścieżek

Dokładnie jeden z wariantów: **NIP** albo **KodUE + NrVatUE** albo **opcjonalny KodKraju + NrID** albo **BrakID=1**. Nazwa jest poza tym choice, w osobnej opcjonalnej sekwencji. Kraj identyfikatora oraz kraj adresu są odrębnymi danymi.

| Ścieżka | Typ | Krotność i zależność | Znaczenie / ograniczenie |
|---|---|---|---|
| `I/NIP` | `etd:TNrNIP` | 1..1 tylko w wariancie NIP | Polski identyfikator, bez prefiksu PL w tym elemencie. |
| `I/KodUE` | `tns:TKodyKrajowUE` | 1..1 w wariancie UE | Obowiązkowo razem z numerem VAT UE. |
| `I/NrVatUE` | `tns:TNrVatUE` | 1..1 w wariancie UE | Obowiązkowo razem z prefiksem UE. |
| `I/KodKraju` | `etd:TKodKraju` | 0..1 tylko w wariancie innego ID | Kraj nadania innego identyfikatora. |
| `I/NrID` | anonimowy simple / restrykcja `etd:TNrIdentyfikacjiPodatkowej` | 1..1 w wariancie innego ID | Maks. 50 znaków; nie zastępować NIP-em nabywcy. |
| `I/BrakID` | `etd:TWybor1` | 1..1 w wariancie bez ID | Wyłącznie 1; obejmuje też niewykazanie identyfikatora na fakturze. |
| `I/Nazwa` | `tns:TZnakowy512` | **0..1 efektywnie**: element 1..1 w sekwencji 0..1 | Imię i nazwisko albo nazwa. Nie przenosić automatycznie obowiązku nazwy nabywcy z aplikacji do przewoźnika. Nie traktować opisu wyjątków nabywcy z adnotacji wspólnego typu jako osobnej reguły przewoźnika. |

### 3.5. Adresy — 17 ścieżek

Każde z czterech zastosowań `TAdres` przechowuje własną wartość. Krotność dzieci jest liczona dopiero po wystąpieniu odpowiedniego adresu.

| Ścieżka | Typ | Krotność | Znaczenie / ograniczenie |
|---|---|---|---|
| `A` | `tns:TAdres` | 1..1 w przewoźniku | Adres przewoźnika. |
| `A/KodKraju` | `etd:TKodKraju` | 1..1 | Kraj adresu przewoźnika. |
| `A/AdresL1` | `tns:TZnakowy512` | 1..1 | Pierwsza linia adresu przewoźnika. |
| `A/AdresL2` | `tns:TZnakowy512` | 0..1 | Druga linia adresu przewoźnika. |
| `A/GLN` | `tns:TGLN` | 0..1 | Lokalizacja przewoźnika; nie jego ID podatkowe. |
| `T/WysylkaZ/KodKraju` | `etd:TKodKraju` | 1..1 | Kraj rozpoczęcia wysyłki. |
| `T/WysylkaZ/AdresL1` | `tns:TZnakowy512` | 1..1 | Pierwsza linia miejsca rozpoczęcia. |
| `T/WysylkaZ/AdresL2` | `tns:TZnakowy512` | 0..1 | Druga linia miejsca rozpoczęcia. |
| `T/WysylkaZ/GLN` | `tns:TGLN` | 0..1 | GLN miejsca rozpoczęcia. |
| `T/WysylkaPrzez/KodKraju` | `etd:TKodKraju` | 1..1 na adres | Kraj miejsca pośredniego. |
| `T/WysylkaPrzez/AdresL1` | `tns:TZnakowy512` | 1..1 na adres | Pierwsza linia miejsca pośredniego. |
| `T/WysylkaPrzez/AdresL2` | `tns:TZnakowy512` | 0..1 na adres | Druga linia miejsca pośredniego. |
| `T/WysylkaPrzez/GLN` | `tns:TGLN` | 0..1 na adres | GLN miejsca pośredniego. |
| `T/WysylkaDo/KodKraju` | `etd:TKodKraju` | 1..1 | Kraj miejsca docelowego. |
| `T/WysylkaDo/AdresL1` | `tns:TZnakowy512` | 1..1 | Pierwsza linia miejsca docelowego. |
| `T/WysylkaDo/AdresL2` | `tns:TZnakowy512` | 0..1 | Druga linia miejsca docelowego. |
| `T/WysylkaDo/GLN` | `tns:TGLN` | 0..1 | GLN miejsca docelowego. |

### 3.6. Zależności, których nie wolno dopowiadać

Kolejność XML: umowy → zamówienia → partie → warunki dostawy → para kurs/waluta → transporty → znacznik pośrednika. W transporcie: rodzaj → przewoźnik → numer zlecenia → ładunek i jednostka → daty → adres początkowy → adresy pośrednie → adres docelowy. Kolejność list należy zachować także w JSON i snapshocie.

XSD nie wprowadza zależności wymagającej przewoźnika, obu dat, obu krańcowych adresów czy numeru zlecenia dla każdego transportu. Nie wprowadza też unikalności numerów umów, zamówień, partii, GLN ani adresów pośrednich; nie wymusza dat umowy przed sprzedażą, chronologii transportu czy zgodności adresu docelowego z nabywcą.

W tej sekcji nie ma pól numeru rejestracyjnego, VIN, kierowcy, dokumentu CMR, osobnego potwierdzenia odbioru, daty dostawy na każdym przystanku ani listy pojazdów. Wielość rodzajów transportu reprezentują wpisy `Transport`, a nie dopisana kolekcja pojazdów. `Fa/Adnotacje/NoweSrodkiTransportu` opisuje inne zagadnienie: sprzedaż nowych środków transportu. Nie należy rozszerzać tego audytu na tamtą strukturę ani uznawać obecnej kwalifikacji `HasNewMeansOfTransport` za obsługę logistyki.

## 4. Dowody w aktualnym kodzie

| Ref. | Plik i punkt implementacji | Potwierdzony stan |
|---|---|---|
| K1 | `XKsef.Domain/SalesInvoices/SalesInvoiceTypes.cs:15`, `SalesInvoicePartyData:17`, `ExchangeRateData:60`, `SalesInvoiceDetailsData:84`, `SalesInvoiceDraft:102` | Adresy, strony i podatkowe kursy istnieją. Details zawiera płatności, rachunki, rozliczenie i opisy; nie zawiera warunków transakcji. Draft nie ma osobnych umów, zamówień, partii ani transportów. |
| K2 | `XKsef.Domain/SalesInvoices/SalesInvoiceFa3Types.cs:6`, `:20`, `:50`, `:132` | Istnieją `QualificationValue` Unknown/No/Yes, `QualificationDecisionData`, kwalifikacja transakcji trójstronnej, `WarehouseDocumentNumbers`. Nie ma kwalifikacji podmiotu pośredniczącego z tej sekcji. Numery WZ nie są numerami partii. |
| K3 | `XKsef.Domain/SalesInvoices/SalesInvoice.cs:110`, `:155`, `ToDraft:167`, `SalesInvoiceDetails.Replace:280`, `Snapshot:281` | Zapis danych Draft i odtworzenie do Draft istnieją; obecne kopiowanie kolekcji nie obejmuje przyszłych zagnieżdżonych list transportu. |
| K4 | `xKsef.Contracts/SalesInvoices/SalesInvoiceContracts.cs:37`, `SalesInvoiceDetailsDto:103`; `xKesf.Application/SalesInvoices/SalesInvoiceContractMapper.cs:9`, `:21`, `:31`, `:51` | Adres DTO istnieje; konwersja wejście/wyjście mapuje aktualne Details, bez analizowanej sekcji. Samo dodanie pól w Domain nie wystarczy. |
| K5 | `XKsef.Domain/SalesInvoices/SalesInvoiceValidator.cs:10`; `xKesf.Application/SalesInvoices/SalesInvoiceIssuanceValidator.cs:18`, `:32`, lokalne `Party:43` | Walidacje Draft i zatwierdzania istnieją, ale nie przechodzą po warunkach transakcji. Walidator strony wymaga nazwy i ma reguły sprzedawcy/nabywcy; nie używać go w całości do przewoźnika. |
| K6 | `xKesf.Application/SalesInvoices/SalesInvoiceService.cs:89`, lokalny odczyt kontrahenta `:119`, `ValidateIdentifier:155` | Kartoteka kontrahenta jest sprawdzana w tenantcie podczas przygotowywania danych. Nie ma przygotowania przewoźnika; nie można uznać jego ewentualnego SourceContractorId za automatycznie chroniony bez podłączenia tej ścieżki. |
| K7 | `xKsef.Infrastructure/Persistance/Configuration/SalesInvoiceConfiguration.cs:11`, `SalesInvoiceDetailsConfiguration:187`, `:191`; `xKsef.Infrastructure/Persistance/Repositories/SalesInvoiceRepository.cs:10`, `:61` | Details.Data ma konwerter JSON i ValueComparer. Klucz Details to TenantId + SalesInvoiceId. Odczyt jest filtrowany tenantem, zapis kontroluje RowVersion; agregat ma też Revision jako concurrency token (`SalesInvoiceConfiguration.cs:77`). |
| K8 | `xKesf.Application/SalesInvoices/Snapshots/ApprovedSalesInvoiceData.cs:38`, `:104`, `:150` | Niezależne typy zatwierdzonego adresu i Details istnieją. Brak właściwości warunków transakcji. |
| K9 | `xKesf.Application/SalesInvoices/Snapshots/SalesInvoiceSnapshotCapture.cs:21`, `Input:24`, `Capture:42`; `SalesInvoiceSnapshotJson.cs:12` | Input jest kopiowany z ToDraft do osobnego kontraktu snapshotu. Nieznane właściwości są odrzucane. Dodanie członka Domain bez odpowiednika Approved spowoduje kontrolowany błąd, zamiast automatycznie utrwalić nowe pole. |
| K10 | `xKesf.Application/SalesInvoices/Snapshots/SalesInvoiceSnapshotDisclosure.cs:10`, `:39`, `:78` | Disclosure uwzględnia Details i rekurencyjnie usuwa pola techniczne/audytowe. Nowa sekcja wymaga sprawdzenia projekcji, szczególnie identyfikatorów kartotek i kwalifikacji. To nie gotowy XML. |
| K11 | `xKesf.Application/SalesInvoices/Snapshots/SalesInvoiceApprovalSnapshotWriter.cs:9`, `ApprovedSalesInvoiceComparison.Matches:33`; `SalesInvoiceSnapshotValidation.cs:12` | Zapis sprawdza kompletność i zatwierdzony wynik, porównanie używa utrwalonych wejść i wyników. Istnieją specjalne przypadki historycznego braku kolekcji rachunków faktora i wpłat. Nie ma analogicznego problemu warunków transakcji, bo jeszcze ich nie ma. |
| K12 | `xKsef.Api/Controllers/SalesInvoicesController.cs:35`, `:40`, `:48`, `:54` | Obecne operacje edycji, walidacji, zatwierdzania i cofania należy zachować. Nie jest potrzebny oddzielny endpoint transportowy. |
| K13 | `xKsef.Infrastructure/Visualization/styl.xsl:1`, `:2113`, `:2205`, `:2283`, `:2487`; `KsefInvoiceXsltTransformer.cs:10` | Istnieje wizualizacja XML we właściwej przestrzeni FA(3), również kursu i transportu. Nie tworzy danych w agregacie ani snapshocie. Nie przesądzono tu pełnej poprawności wizualizacji wszystkich wariantów. |

### 4.1. Mapa elementów na obecną aplikację

Poniższe grupy są rozłącznym przypisaniem wszystkich 52 ścieżek z rozdziału 3. Zapis „brak” oznacza brak ścieżki dla danego pola, nawet jeżeli aplikacja przechowuje inny, podobny semantycznie tekst.

| Elementy z tabel XSD | Istniejące dane do ponownego użycia | API / zapis i odczyt / walidacja / snapshot | Status i brakująca implementacja |
|---|---|---|---|
| `W`, `Umowy`, oboje dzieci Umowy, `Zamowienia`, oboje dzieci Zamowienia, `NrPartiiTowaru`, `WarunkiDostawy` — 9 ścieżek | Details jako kontener JSON (K1, K7). AdditionalDescriptions może zachować tekst historycznej daty, ale nie jest typowanym modelem umowy. | Brak / brak / brak / brak. | **Nieobsługiwane.** Nowe opcjonalne warunki, kolekcje, daty i numery oraz mappery w obie strony. Nie kopiować WZ do partii ani Notes do Incoterms. |
| `KursUmowny`, `WalutaUmowna` — 2 | Technika decimal/ExactDecimal/SnapshotDecimal i słownik walut; `ExchangeRateData` ma inne znaczenie podatkowe (K1). | Brak / brak / brak / brak. | **Nieobsługiwane.** Odrębna informacyjna para danych, bez wywoływania kalkulatora VAT. |
| `T`, `RodzajTransportu`, `OpisInnegoTransportu`, `NrZleceniaTransportu`, `OpisLadunku`, `OpisInnegoLadunku`, `JednostkaOpakowania`, obie daty transportu — 9 | Brak modelu odpowiadających danych. Istnieje wyłącznie odczyt w wizualizacji K13. | Brak / brak / brak / brak. | **Nieobsługiwane** w fakturze sprzedaży; **częściowo** na poziomie prezentacji dostarczonego XML. Dodać listę transportów, wybory, dane opcjonalne i ich walidację. |
| `TransportInny`, `LadunekInny` — 2 | Brak osobnych danych; stałą 1 można wyprowadzić jednoznacznie z wybranej gałęzi. | Brak aktualnego mapowania. | **Niewymagające osobnej implementacji jako edytowalne pola.** Przyszły mapper musi emitować stałą 1 dla „inny”; dane gałęzi i jej opis nadal wymagają implementacji. Nie przechowywać równoległych booli sprzecznych z wybraną gałęzią. |
| `Przewoznik`, `DaneIdentyfikacyjne`, wszystkie 7 dzieci identyfikacji — 9 | `SalesInvoicePartyData`: Name, IdentifierKind, Identifier, IdentifierCountryCode, SourceContractorId; odpowiedniki DTO i Approved (K1, K4, K8). | Brak ścieżki przewoźnika we wszystkich warstwach. | **Nieobsługiwane**, gotowy jedynie komponent danych strony. Dodać osobne wystąpienie przewoźnika, kontekstową walidację ID i regułę nazwy. `InternalId` nie ma odpowiednika w `TPodmiot2`. `BrakID=1` wyprowadzać z jawnego TaxIdentifierKind.None, nie z pustego numeru. |
| `AdresPrzewoznika` i 4 dzieci; `WysylkaZ`, `WysylkaPrzez`, `WysylkaDo` i ich 12 dzieci — 20 | `InvoiceAddress` / `InvoiceAddressDto` / `ApprovedInvoiceAddress`: CountryCode, Line1, Line2, Gln (K1, K4, K8). | Brak właściwości tych adresów; istnieją tylko adresy innych stron. | **Nieobsługiwane**, gotowy komponent adresu. Dodać oddzielne wartości i listę adresów pośrednich; wspólnie walidować TAdres. Nie wiązać odczytu snapshotu z aktualną kartoteką. |
| `PodmiotPosredniczacy` — 1 | Mechanizm QualificationDecisionData i jego audyt, ale nie istniejąca kwalifikacja TriangularTransaction (K2). | Brak / brak / brak / brak. | **Nieobsługiwane.** Nowa kwalifikacja właściwa dla tej sekcji; XML 1 tylko dla Yes, brak przy No/nieujawnieniu. Unknown nie zmieniać automatycznie na No. |

Żaden z tych elementów nie jest **obsługiwany w pełni** w ścieżce tworzenia faktury sprzedaży. Status częściowej wizualizacji nie oznacza częściowego utrwalenia danych biznesowych. Brak możliwości przekazania sekcji przez DTO nie jest naprawiany samym istnieniem kolumny JSON; dodatkowe pola żądania nie tworzą typowanych danych tej sekcji.

### 4.2. Istniejące testy i granice ich dowodu

Nie znaleziono testów domenowych, aplikacyjnych ani integracyjnych obsługi `WarunkiTransakcji`, przewoźnika czy trasy w fakturze sprzedaży. Istnieją następujące testy infrastruktury do rozszerzenia:

| Plik / test | Co już sprawdza; czego nie dowodzi |
|---|---|
| `xKsef.Tests/Integration/SalesInvoiceTests.cs:39` — `SalesInvoiceSqlAndApiRoundTripPreservesInputsIdsDetailsAndRecalculatesMethods` | Zapis i odczyt obecnych danych oraz metod VAT; brak pól nowej sekcji. |
| Ten sam plik `:72` — `SalesInvoiceMissingFieldsCanBeSavedWithoutInventingZeroTotals` | Projekt może być niekompletny; przyszłe pola nie mogą tego zmienić. |
| Ten sam plik `:103`, `:181`, `:197`, `:213` — testy tenantów, nieaktualnych wersji, konfliktu SQL i spójnego odczytu | Istniejąca ochrona; trzeba objąć nią nowy payload. |
| `xKsef.Tests/Application/SalesInvoiceSnapshotTests.cs:57` — `FullSnapshotRoundTripPreservesCurrentModelOrderPrecisionAuditAndSalesV3` | Obecne dane i kolejność; nazwa historyczna testu nie oznacza wprowadzenia formatu snapshotu v3. |
| Ten sam plik `:98`, `:111` — `ReadDoesNotDependOnChangedDraftPartyOrCalculatorAndDoesNotRecalculate`, `MissingOptionalPropertiesRemainUnknownAndDoNotRequireAnotherFormat` | Wzorce niezmienności i historycznej nieobecności pola. |
| Ten sam plik `:228` — `HistoricalBankAccountJsonRemainsReadableAndComparableWithoutInventingMissingValues`; `:290` — `SnapshotInputContractsCoverEveryCurrentDomainInputProperty` | Porównanie starszego JSON i kontrola pokrycia Domain przez kontrakt snapshotu. |
| `xKsef.Tests/Integration/SalesInvoiceSnapshotTests.cs:17` — `SalesInvoiceSnapshotExtendedExemptInvoiceKeepsAllBasesAndIgnoresLaterContractorAndTenantChanges` | Niezależność istniejących snapshotów od kartotek; nie obejmuje jeszcze przewoźnika ani adresów transportu. |
| `xKsef.Tests/Integration/SalesInvoicePaymentTests.cs`, `SalesInvoiceSettlementTests.cs`, `SalesInvoiceApprovalTests.cs`, `SalesInvoiceUnapprovalTests.cs`, `InvoiceNumberingTests.cs` | Regresje zakończonych etapów; nowe warunki muszą zachować ich zachowanie. |

## 5. Proponowany minimalny model — projekt, bez implementacji

### 5.1. Umiejscowienie i typy

Rekomendowane jest **jedno** opcjonalne `SalesInvoiceDetailsData.TransactionTerms : InvoiceTransactionTermsData?`, analogicznie w Details DTO i Approved Details. Umiejscowienie w Details jest decyzją organizacji danych aplikacji, nie odzwierciedleniem rodzica `Platnosc` w XML: przyszłe mapowanie kieruje je do **Fa/WarunkiTransakcji**, obok Platnosc i Rozliczenie.

| Proponowany typ / właściwość C# | Typ / wymagalność w Draft | Mapowanie i zasady |
|---|---|---|
| `InvoiceTransactionTermsData.Contracts` | `IReadOnlyList<InvoiceContractReference>`, domyślnie pusta w nowym obiekcie | `Umowy`, maks. 100; zachowana kolejność. |
| `InvoiceContractReference.Date`, `.Number` | `DateOnly?`, `string?` | DataUmowy / NrUmowy; oba niezależnie opcjonalne także w XSD. |
| `InvoiceTransactionTermsData.Orders` | `IReadOnlyList<InvoiceOrderReference>`, pusta | `Zamowienia`, maks. 100. Typ odrębny od korekt/zaliczek. |
| `InvoiceOrderReference.Date`, `.Number` | `DateOnly?`, `string?` | DataZamowienia / NrZamowienia. |
| `InvoiceTransactionTermsData.BatchNumbers` | `IReadOnlyList<string>`, pusta | NrPartiiTowaru, maks. 1000. Nie tworzy modułu magazynowego. |
| `InvoiceTransactionTermsData.DeliveryTerms` | `string?` | WarunkiDostawy; swobodny tekst zgodny z T256, bez wymuszonego katalogu Incoterms. |
| `InvoiceTransactionTermsData.ContractualExchangeRate` | `InvoiceContractualExchangeRateData?` | Brak całej pary jest dozwolony. |
| `InvoiceContractualExchangeRateData.Rate`, `.Currency` | `decimal?`, `string?` | KursUmowny / WalutaUmowna; w Draft częściowa para dozwolona, przy zatwierdzaniu oba pola. W API użyć istniejącego ExactDecimal, w Approved — SnapshotDecimal. Maks. 6 miejsc, bez automatycznego zaokrąglenia użytkownikowi do 2. |
| `InvoiceTransactionTermsData.Transports` | `IReadOnlyList<InvoiceTransportData>`, pusta | Transport, maks. 20; brak nowej relacji z pozycjami faktury. |
| `InvoiceTransactionTermsData.Intermediary` | `QualificationDecisionData?`, domyślnie null | PodmiotPosredniczacy. Ponowne użycie mechanizmu Unknown/No/Yes i audytu, bez nowego systemu kwalifikacji. Nowe pole wymaga podłączenia do Stamp; klient nie może nadać audytu potwierdzenia. |
| `InvoiceTransportData.Kind` | `InvoiceTransportKindData?` | Wybór rodzaju transportu. |
| `InvoiceTransportKindData.Code`, `.OtherDescription` | `InvoiceTransportKindCode?`, `string?` | Dokładnie jeden wariant przy zatwierdzaniu: kod albo opis innego transportu. Wariant opisowy implikuje TransportInny=1. Draft może pozostać niekompletny. |
| `InvoiceTransportKindCode` | enum o wartościach 1,2,3,4,5,7,8 | Nazwy np. Sea, Rail, Road, Air, Postal, FixedInstallations, InlandWaterway. Brak wartości Other=6. |
| `InvoiceTransportData.Carrier` | `SalesInvoicePartyData?` jako oddzielna wartość strony | Użyć aktualnych Name, IdentifierKind, Identifier, IdentifierCountryCode i Address; nie tworzyć kopii tych samych pól w równoległym CarrierAddress. Adres tej strony mapuje się do AdresPrzewoznika. Patrz ograniczenia poniżej. |
| `InvoiceTransportData.OrderNumber` | `string?` | NrZleceniaTransportu. |
| `InvoiceTransportData.Load` | `InvoiceTransportLoadData?` | Drugi, niezależny wybór. |
| `InvoiceTransportLoadData.Code`, `.OtherDescription` | `InvoiceTransportLoadCode?`, `string?` | Kod 1–20 albo opis innego/mieszanego ładunku; drugi wariant implikuje LadunekInny=1. |
| `InvoiceTransportLoadCode` | enum 1–20 zgodnie z tabelą 3.1 | Nazwy symboliczne odpowiadają słownikowi XSD, bez dopisywania kodu Other do XML. |
| `InvoiceTransportData.PackagingUnit` | `string?` | JednostkaOpakowania; brak związku z Unit pozycji. |
| `InvoiceTransportData.StartedAt`, `.EndedAt` | `InvoiceTransportTimestamp?` | Odpowiednie DataGodz…; propozycja wartości przechowującej zatwierdzony zapis `xs:dateTime`, bez utraty precyzji lub strefy. Wybór ostateczny po D4. |
| `InvoiceTransportTimestamp.Value` | `string` w obiekcie, walidacja składni/facetów | Pełny zapis XSD; nie parsować zależnie od kultury ani nie nadawać domyślnie lokalnej strefy. Możliwa walidacja w pamięci przez system typów XSD, bez sieci i bez generowania faktury. |
| `InvoiceTransportData.ShipFrom`, `.ShipTo` | `InvoiceAddress?` | WysylkaZ / WysylkaDo; osobne wartości dokumentu. |
| `InvoiceTransportData.Via` | `IReadOnlyList<InvoiceAddress>`, pusta | WysylkaPrzez, maks. 20 na transport, kolejność ma znaczenie. |

Dla wymaganych elementów struktury „po podaniu sekcji” C# nadal dopuszcza null w Draft. Pełna kompletność jest sprawdzana na żądanie i przy zatwierdzaniu. Nie wolno zapisać sprzecznych, nieserializowalnych wyborów lub wartości spoza jawnego słownika tylko dlatego, że dokument jest projektem.

**Przewoźnik a ponowne użycie strony:** aktualna strona zawiera też EORI, kontakty, adres korespondencyjny, kwalifikacje podatnika i dane specyficzne dla sprzedawcy/nabywcy, których `Przewoznik` nie eksportuje. Należy zdefiniować dozwoloną projekcję i kontekstową walidację; nie wolno obiecać odwzorowania tych nadmiarowych danych w tej sekcji XML. Opcjonalny SourceContractorId ma być wyłącznie pochodzeniem danych, a nie odwołaniem odczytywanym podczas wystawienia. Alternatywę węższego typu opisuje D2. Nie należy włączać przewoźnika do kolekcji dodatkowych uczestników tylko po to, aby ominąć ten problem.

### 5.2. Zapis SQL / JSON i koszt migracji

Minimalny wariant wykorzystuje istniejącą kolumnę `SalesInvoiceDetails.Data` z konwerterem i ValueComparer (K7). Listy są osadzone w JSON, bez nowych tabel, kluczy i FK; porządek wynika z tablic. **Przy tym projekcie migracja schematu EF Core nie powinna być potrzebna.** Jest to wniosek z obecnego mapowania, do potwierdzenia kontrolą modelu w etapie implementacji, a nie przyzwolenie na wykonanie migracji teraz.

Nie dodawać indeksów numerów umów, przewoźników czy partii bez wymagania wyszukiwania. Wymagania liczebności i wyborów w JSON egzekwuje Domain; nie ma obecnie SQL constraints dla jego każdego pola. Granice tenanta i współbieżność nadal zabezpiecza faktura nadrzędna, jej klucze złożone, Revision i RowVersion. Jeżeli zostanie wprowadzony SourceContractorId przewoźnika, dodatkowy tenantowy odczyt kartoteki w PrepareAsync jest konieczny — osadzenie ID w JSON samo go nie zabezpiecza.

Trzeba rozszerzyć głębokie kopiowanie / zamrażanie w Replace, Snapshot i normalizacji. `IReadOnlyList<T>` wskazujący na mutowalną listę nie daje niezmienności. Ochrona musi objąć Contracts, Orders, BatchNumbers, Transports, Via oraz ewentualne kolekcje strony przewoźnika.

### 5.3. Pełna ścieżka API i snapshotu

`SalesInvoiceDetailsDto.TransactionTerms → SalesInvoiceContractMapper.ToDomain → SalesInvoiceDraft.Details.TransactionTerms → agregat / Freeze → Details.Data JSON → repozytorium → ToDraft → mapper odczytu → ApprovedSalesInvoiceDetails.TransactionTerms → Capture / Disclosure → JSON zatwierdzenia`.

Nie dodawać endpointu transportowego ani niezależnego zapisu fragmentu, który omijałby Revision/RowVersion i zakaz edycji Approved. Wykorzystać obecne endpointy tworzenia i aktualizacji Draft, validate-issuance oraz approve. Publiczne DTO nie mogą przyjmować wiarygodnych metadanych audytu kwalifikacji od klienta.

Snapshot otrzymuje własne typy `ApprovedInvoiceTransactionTerms`, `ApprovedInvoiceTransport`, referencji i wyborów, niezależne od DTO API. Ponownie wykorzystuje ApprovedInvoiceAddress i kontrolowaną projekcję istniejącego ApprovedInvoiceParty. Dane umowne nie są nową częścią Calculations: nie przelicza się przez nie VAT, płatności ani rozliczenia. W Input przechowywane są dokładne dane i audyt; Disclosure zawiera tylko dane przeznaczone do ujawnienia. Należy sprawdzić, że kwalifikacja Yes mapuje się na docelowe 1, a techniczne ID kartotek nie stają się danymi XML przez ogólną projekcję Details.

### 5.4. Starszy JSON i niezmienność

1. Nowa właściwość w Domain, DTO i Approved ma domyślnie **null**, bez tworzenia pustego obiektu podczas odczytu. Historyczny brak pola oznacza brak utrwalenia sekcji, a nie ustalone No dla pośrednictwa.
2. W Approved wszystkie nowo dodane pola, w tym kolekcje, mogą pozostawać nullable przy odczycie nieobecnych właściwości. Nowy writer zapisuje komplet danych wybranej sekcji; czytnik nie dopisuje brakujących wartości biznesowych.
3. Nie zmieniać istniejących bajtów snapshotu ani audytu. Nie wprowadzać formatu v3, numeru nowego formatu, SHA-256 ani przebudowy istniejących metadanych modelu/kalkulatora.
4. Walidator nowych zatwierdzeń kontroluje obecny Draft. Czytnik sprawdza integralność tego, co faktycznie jest utrwalone, ale nie wymusza globalnie obecności nowej dobrowolnej sekcji w starym dokumencie. Brak nie wymaga automatycznego ponownego zatwierdzenia.
5. Przy null w obu reprezentacjach dotychczasowe Matches powinno zachować zgodność bez specjalnej normalizacji do pustego obiektu. Test musi wykazać także przypadek przeciwny: dopisanie rzeczywistych warunków do faktury nie może zostać ukryte przez normalizację historycznego null.
6. Zmiana kartoteki przewoźnika lub adresów po zatwierdzeniu nie może odświeżać snapshotu. Odczyt nie uruchamia żadnego kalkulatora ani ponownej kwalifikacji. Edycja wymaga istniejącego dozwolonego cofnięcia zatwierdzenia; reguły kolizji z rezerwacją numeru pozostają bez zmian.

## 6. Walidacja do zaprojektowania

| Warstwa | Obowiązkowe uzupełnienie wynikające z zakresu |
|---|---|
| Zapis Draft | Walidacja znanych kodów, formatów podanych wartości, dopuszczalnych długości i liczebności, poprawności tekstu XML, prawidłowej precyzji decimal, niepustych elementów list adresów. Brak całej sekcji dozwolony. Kompletność przewoźnika, transportu i pary kurs/waluta może oczekiwać do zatwierdzenia. Nie wymagać obu dat umowy/zamówienia. |
| Pełna walidacja / approve | Gdy sekcja transportu wybrana: dokładnie jeden poprawny rodzaj i jeden poprawny ładunek. Gdy wybrany przewoźnik: jeden wariant identyfikacji i kompletny TAdres. Gdy podana para kursowa: obie wartości oraz reguły semantyczne MF. Walidować wszystkie wpisy, nie tylko pierwszy, i zwracać ścieżki z indeksami oraz stabilne kody błędów. |
| Kwalifikacja pośrednika | Yes dotyczy wskazanej dostawy łańcuchowej, nie uproszczonej trójstronnej; sprawdzić sprzeczność z istniejącą kwalifikacją TriangularTransaction. Nie wnioskować z adresów, narodowości przewoźnika ani samych wielu transportów. Zakres obowiązkowego rozstrzygnięcia Unknown wymaga D6. |
| Snapshot writer / reader | Writer nie może zgubić nowego pola na strict Copy. Reader nie modyfikuje historii i nie oblicza ponownie wartości; nowe dane obecne w snapshocie muszą przejść kontrolę struktury. Brak sekcji historycznej jest dozwolony. |
| Dane kartotekowe | Jeżeli użytkownik wybiera kontrahenta: tenantowy odczyt i kopia danych do faktury; bez zaufania do obcego SourceContractorId oraz bez odczytu kartotek przy odtwarzaniu zatwierdzenia. |

Nie wymuszać sztywnego Incoterms, cyfrowego GLN z sumą kontrolną ani numeru umowy razem z datą jako rzekomej reguły XSD. Nie zaokrąglać kursu umownego do groszy. Nie utożsamiać dat transportu z datą sprzedaży. Nie zmieniać istniejącej blokady szczególnej procedury sprzedaży nowych środków transportu przy okazji dodania informacji logistycznej.

## 7. Decyzje przed implementacją

Pierwsze cztery wiersze poniżej wymagają rozstrzygnięcia sposobu reprezentacji lub polityki aplikacji. Pozostałe pozwalają uniknąć rozszerzenia zakresu i dodatkowych blokad, których XSD nie ustanawia. Rekomendacje nie są przyjętymi decyzjami.

| ID / kwestia | Warianty i konsekwencje | Rekomendacja |
|---|---|---|
| **D1. Puste wpisy umów/zamówień i pusty kontener** | A: dopuszczać także do zatwierdzenia zgodnie z XSD, ewentualnie ostrzegać. B: wymagać przynajmniej jednej wartości we wpisie — dodatkowa reguła produktu. C: automatycznie usuwać puste wpisy — zmienia dane i kolejność bez potwierdzenia. | A, z ostrzeżeniem; zachować niekompletny Draft. Nie narzucać jednocześnie daty i numeru. Nie usuwać po cichu. |
| **D2. Przewoźnik: ponowne użycie strony i źródło danych** | A: istniejący SalesInvoicePartyData jako osobna wartość z ograniczoną projekcją Carrier, ręczne dane i opcjonalna kartoteka. B: wąski nowy typ identyfikacji przewoźnika, ponownie używający InvoiceAddress i istniejących enumów — lepiej ogranicza nadmiarowe pola, ale powtarza część kontraktu identyfikacji. C: wymagane FK do nabywcy/kontrahenta — ogranicza dopuszczalne dane i tworzy zależność od kartoteki. | A jako najmniejsza zmiana, pod warunkiem jawnej projekcji i kontekstowego walidatora. Jeżeli API ma gwarantować brak pól nieeksportowanych, wybrać B. Przewoźnik niezależny od nabywcy, SourceContractorId niewymagany. |
| **D3. Nazwa i identyfikator przewoźnika** | A: Name opcjonalne według XSD; odpowiedni wariant ID i adres wymagane po wybraniu przewoźnika. B: Name obowiązkowe jako reguła aplikacji inspirowana opisem MF, mimo opcjonalnej sekwencji. Osobno: obecna kontrola sumy NIP aplikacji jest mocniejsza niż XSD; przejęcie jej do przewoźnika trzeba jawnie uzasadnić. | A dla zgodności strukturalnej, ostrzeżenie przy braku nazwy; potwierdzić oczekiwania biznesowe przed włączeniem silniejszej walidacji. Nie stosować wprost lokalnej funkcji Party z issuance validatora. |
| **D4. Czas: strefa i dokładność** | A: zachować zwalidowany zapis xs:dateTime (także offset i ułamki); brak strefy nie jest automatycznie czasem Polski. B: API wymaga offsetu, normalizuje do UTC i ogranicza precyzję DateTimeOffset — prostsze, lecz węższe od XSD; wymaga jawnej akceptacji ograniczenia i braku cichej utraty cyfr. | A dla pełnego zakresu, z zachowaniem zatwierdzonej wartości. Jeśli potrzebny prostszy interfejs B, wymagać offsetu już na wejściu i odrzucać nieobsługiwaną precyzję zamiast ją ucinać. Przykłady MF z Z nie stanowią samodzielnego dowodu zakazu innych zapisów XSD. |
| **D5. Semantyka kursu umownego** | MF wyklucza PLN jako WalutaUmowna, a opis dotyczy kwot faktury w PLN. XSD nie blokuje kursu 0/ujemnego ani użycia sekcji przy innej walucie dokumentu. A: walidacja semantyczna kontekstu PLN i dodatniego kursu. B: ograniczyć twarde błędy do XSD + jawnego zakazu PLN w walucie umownej, resztę ostrzegać. | Potwierdzić A jako regułę biznesową. W żadnym wariancie nie wykorzystywać tej pary do ponownego przeliczenia VAT, salda czy Rozliczenia. |
| **D6. Podmiot pośredniczący i Unknown** | A: dobrowolne ujawnienie, brak sekcji/Unknown nie wymaga rozstrzygnięcia dla każdej faktury; Yes wymaga świadomego potwierdzenia i spójności z TriangularTransaction. B: obowiązkowa decyzja Yes/No na każdej fakturze — dodatkowy obowiązek produktu. | A. Zachować Unknown/null i audyt; nie proponować Yes wyłącznie na podstawie transportu. Zakres ponownego potwierdzenia po zmianie kwalifikacji powinien używać istniejącego mechanizmu audytu. |
| **D7. Chronologia i duplikaty** | A: ostrzeżenie o końcu przed początkiem, dacie umowy późniejszej od sprzedaży lub powtórzonych numerach. B: twardy błąd — dodatkowa reguła, może wykluczyć prawidłowe opisy i wpisy. XSD nie wymusza takich zależności. | Ostrzeżenia dla porównywalnych dat, bez automatycznych korekt; brak globalnej unikalności numerów. Ewentualny twardy zakaz odwróconego czasu wymaga akceptacji. |
| **D8. Adresy i podpowiedzi kartotekowe** | A: ręczne wartości faktury, opcjonalnie kopiowane z kartoteki przy edycji. B: żywe odwołania odświeżane przy odczycie. | A; B narusza ustaloną niezmienność. Nie ustawiać automatycznie WysylkaDo z adresu nabywcy bez potwierdzenia użytkownika. Wszystkie zatwierdzone wartości i ich kolejność do snapshotu. |
| **D9. Dobrowolność i wiele transportów** | A: pełne listy w granicach XSD, bez obowiązku transportu dla każdej dostawy. B: pojedyncze pola lub narzucenie transportu dla WDT/eksportu — ograniczenie produktu, którego ten XSD nie ustanawia. | A. Maks. 20 wpisów, po jednym wyborze rodzaju i ładunku na wpis; brak dodatkowej listy pojazdów w tym etapie. |

Nie jest potrzebna decyzja o dodaniu osobnego systemu zamówień, umów, magazynu czy zarządzania transportem: FA(3) wymaga tu wartości dokumentu i prostych referencji, a nie takich modułów. Ich integracja może być późniejszą podpowiedzią danych, bez wpływu na historyczny snapshot.

## 8. Plan testów przyszłej implementacji

To plan, nie deklaracja wykonanych testów nowej funkcji.

| Grupa | Przypadki obowiązkowe |
|---|---|
| Brak / niekompletność | Brak całej sekcji; pusty obiekt; niekompletny Draft z wybranym transportem, przewoźnikiem lub parą kursową; osobno poprawna pełna walidacja i odmowa zatwierdzenia brakujących obowiązkowych elementów. Puste umowy według D1. |
| Umowy i zamówienia | Sam numer, sama data, oba pola; 0/1/100 oraz 101 wpisów osobno dla obu list; granice dat 1990-01-01 i 2050-01-01 oraz dzień poza zakresem; tekst 1/256/257; zachowanie kolejności i powtórzeń. |
| Partie i dostawa | 1000/1001 partii, niedozwolony pusty token, Unicode i znaki XML; Incoterms w formie kodu i opisu słownego; brak sztucznej unikalności i związku z WZ. |
| Kurs umowny | Brak pary, para kompletna, brak każdego składnika; 6/7 miejsc, zakres 16+6 cyfr, dokładny decimal; nieznana waluta, PLN jako WalutaUmowna, dokument PLN i nie-PLN oraz zero/ujemny kurs według D5. Zapis nie zmienia kwot VAT, płatności i rozliczenia. |
| Rodzaj transportu | Każdy dozwolony kod 1,2,3,4,5,7,8; 0/6/9 odrzucone; gałąź „inny” z 1–50 znakami; 51 znaków; brak opisu; jednoczesny kod i opis innego transportu. |
| Ładunek | Wszystkie kody 1–20, 0/21 odrzucone; inny/mieszany z opisem; brak opisu i kolizja obu gałęzi; opakowanie 256/257 znaków. Transport minimalny: sam rodzaj i ładunek, bez przewoźnika, dat i adresów. |
| Liczba transportów | 0/1/20/21; różne rodzaje i różni przewoźnicy; zachowanie kolejności po zapisie/odczycie/snapshocie. Nie wymuszać jednego rodzaju dla całej faktury. |
| Przewoźnik | NIP, prefiks + VAT UE, inne ID z krajem i bez kraju, BrakID; brak identyfikacji nie może automatycznie stać się BrakID; InternalId odrzucone. Numery UE z +/* i maks. 12 znakami; inne ID maks. 50; wszystkie granice nazwy 512/513 i wariant bez nazwy według D3. |
| Adresy | Cztery zastosowania tego samego zestawu testów: wymagane kraj/linia 1 po podaniu adresu, linia 2/GLN opcjonalne, długość 512/513 i GLN 13/14, kraj spoza słownika. Bez narzucenia 13 cyfr lub checksum GLN. Niezależność kraju ID od kraju adresu. |
| Trasa | Brak adresów; tylko początek / tylko cel / tylko punkty pośrednie; 20/21 punktów na jeden transport; duplikaty i kolejność; dwie trasy z osobnymi limitami; różny adres nabywcy i celu dozwolony. |
| Czas | Same początki/końce dozwolone; obie granice TDataCzas i wartości poza; Z, offset, ułamek sekund oraz brak strefy zgodnie z D4; niezależność kultury i strefy hosta; brak cichego obcięcia precyzji; odwrócone daty według D7. |
| Pośrednik | Null/Unknown/No/Yes; audyt tworzony na serwerze; próba podszycia się pod ConfirmedBy; brak automatycznego Yes z trasy; sprzeczność z uproszczoną transakcją trójstronną; brak narzuconego No dla starszego JSON. |
| API / SQL | Create → GET i update → GET ze wszystkimi listami i decimal; usuwanie opcjonalnej sekcji; Revision i RowVersion; obcy tenant przy GET/update/approve i SourceContractorId przewoźnika; brak edycji Approved; konflikt równoczesnej edycji i zatwierdzenia; spójny odczyt nagłówka i JSON. |
| Snapshot | Round-trip wszystkich pól, readonly kolekcje, niezależność od późniejszej mutacji list i kartotek; strict capture obejmuje każdy nowy członek Domain. Input zachowuje audyt; Disclosure nie ujawnia ID kartotek. |
| Historyczny JSON | Odczyt rzeczywistego starszego payloadu bez nowego pola; null pozostaje null; brak reapproval tylko z powodu opcjonalnej nieobecności. Matches zgodne przy braku danych po obu stronach i niezgodne po rzeczywistym dopisaniu/zmianie warunków. Bajty i audyt starego rekordu pozostają nietknięte. |
| Brak przeliczenia historii | Odczyt snapshotu z wynikiem historycznym bez kalkulatora i bez odczytu kartotek; nie dopisywać VAT ani kursu z aktualnych danych. Regresja numeracji i bezpieczeństwa cofania zatwierdzenia. |
| Granica XSD | W przyszłym etapie mapowania testy obu choice, identyfikacji, kolejności i typów na lokalnym XmlSchemaSet bez sieci. Nie implementować teraz generatora, by wykonać ten audyt. |

Nowe testy integracyjne powinny korzystać z obecnego izolowanego mechanizmu baz testowych. Nie używać bazy aplikacji `xKsef` do czyszczenia danych lub testów destructive. Po implementacji: pełna kompilacja, testy Domain/Application/Infrastructure/API i regresje VAT, zatwierdzeń, numeracji, płatności oraz Rozliczenia; kontrola braku niezamierzonej migracji i `git diff --check`.

## 9. Rekomendowana kolejność wdrożenia

Każdy etap implementacyjny ma dostarczać pełną ścieżkę **Domain → DTO/API → walidacja → Details.Data JSON → Draft/odczyt → snapshot → testy**. Nie zostawiać nowych pól Domain bez kontraktu Approved ze względu na strict capture.

| Etap | Zakres i zależności | Główne pliki / testy | Złożoność i ryzyko |
|---|---|---|---|
| **E1. Rdzeń i referencje** | Po D1/D8: opcjonalne TransactionTerms; umowy, zamówienia, partie, warunki dostawy. Wspólne Freeze/Copy i historyczny null. | SalesInvoiceTypes.cs, nowy SalesInvoiceTransactionTermsTypes.cs, SalesInvoice.cs, Contracts, mapper, wspólny walidator, ApprovedSalesInvoiceData.cs; nowe testy Domain, round-trip i historyczny snapshot. | Mała/średnia. Główne ryzyko: utożsamienie referencji z Fa/Zamowienie lub zgubienie nowych pól w strict copy. |
| **E2. Dane umowne i pośrednictwo** | Po E1 oraz D5/D6: para kursowa i kwalifikacja z audytem, kontekst PLN i spójność z kwalifikacją trójstronną. | Te same ścieżki, Stamp kwalifikacji i walidacja przy approve; testy dokładności i zerowego wpływu na VAT/Rozliczenie. | Średnia. Ryzyko: użycie kursu umownego jako podatkowego lub zmiana Unknown w No. |
| **E3. Transport, ładunek, przewoźnik** | Po E1 i D2/D3: listy transportów, oba choice, numer zlecenia, opakowanie, kopia przewoźnika i adres. Transport minimalny jest już kompletny bez E4. | Nowe typy transportu i walidator, DTO, mapper, PrepareAsync dla kartoteki, Freeze, Approved i Disclosure; testy kodów, tenantów, zatwierdzenia i niezmienności. | Średnia. Ryzyko: zbyt silny walidator nabywcy, eksport pól przewoźnika niemających odpowiednika i obcy SourceContractorId. |
| **E4. Trasa i czas** | Po E3 oraz D4/D7: oddzielne adresy początek/przez/cel i oba czasy. | InvoiceAddress ponownie użyty, DTO/Approved, walidacja typu i kolejności list, JSON; testy zakresów czasu, strefy, precyzji i niezależności kartotek. | Średnia. Ryzyko: utrata precyzji, przypisanie strefy hosta, odświeżanie adresów ze słownika. |
| **E5. Domknięcie zakresu** | Po E1–E4: kontrola pokrycia wszystkich 52 ścieżek, pełne testy regresji i porównania historycznych snapshotów. Bez generatora ani wysyłki. | Rozszerzenie SnapshotInputContractsCoverEveryCurrentDomainInputProperty, testy integracyjne i dokumentacja decyzji. | Mała/średnia. Ryzyko: pozorna kompletność modelu bez mapowania/API/snapshotu. |

Najpierw rekomendowane jest **E1**, po akceptacji polityki pustych referencji. Przed E3 trzeba rozstrzygnąć model przewoźnika i obowiązek nazwy; przed E4 — reprezentację czasu. Wszystkie nowe zatwierdzone dane muszą pozostać wartościami dokumentu, niezależnymi od aktualnych kartotek.

## 10. Kontrola wykonania audytu

Sprawdzono HEAD, gałąź i początkowo czysty katalog roboczy. Odczytano rzeczywiste źródła klas i testów, główny XSD wraz z zależnymi typami oraz odpowiednią część broszury MF. Drzewo WarunkiTransakcji rozwinięto także programowo z lokalnego XSD, włącznie z nazwanymi typami kompleksowymi; tabele zawierają 52 odpowiadające mu ścieżki. Nie oparto stwierdzenia implementacji na wcześniejszych nazwach proponowanych w dokumentacji.

Nie wykonano kompilacji ani testów aplikacji, ponieważ zakres jest dokumentacyjny i nie zmienia kodu. Kontrola końcowa obejmuje kompletność ścieżek raportu, `git diff --check` oraz upewnienie się, że jedyną zmianą jest ten plik. Nie wykonano commita ani push.
