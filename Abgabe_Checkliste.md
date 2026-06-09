# Abgabe-Checkliste LB2 - GreekSpot MAUI

## Makroebene
- Infoseite: `InfoPage.xaml`
- Hilfe / FAQ mit aufklappbaren Antworten: `FaqPage.xaml`
- Eingabemaske mit Validierung: `OrderPage.xaml` und `OrderPage.xaml.cs`
- Mindestens zwei validierte Steuerelemente: Vorname, Nachname, E-Mail, Telefon, Strasse/Hausnummer, PLZ, Ort, Gericht, Bestaetigung

## Detailebene
- Navigation mit mindestens vier wertbaren Seiten: Speisekarte, Bestellen, Zusammenfassung, Kontakt, Standort
- Zusatzseiten: Über uns und FAQ
- Bilder / Logo / Icon: `Resources/Images/greekspot_logo.svg`, App-Icon-Farbe angepasst
- Sinnvolle Steuerelemente:
  - Entry: Name, Telefon, Suche
  - Switch: Allergie-Beratung
  - CheckBox: Angaben bestaetigen
  - RadioButton: Im Restaurant / Take-away
  - Stepper: Anzahl Portionen
  - Picker: Kategorie und Gericht
  - DatePicker / TimePicker: Datum und Zeit
  - Slider: Trinkgeld
- Listenansicht: `CollectionView` in `MainPage.xaml`

## Genauigkeit
- Thema aus PDF umgesetzt: digitale Speisekarte fuer GreekSpot in Liebefeld
- Farbkonzept umgesetzt: Dunkelblau, Gold, Beige, Braun, Grau, Weiss
- Lieferservice umgesetzt: Strasse & Hausnummer, PLZ, Ort, Lieferhinweis, Lieferdatum und Lieferzeit
- Mockup-Annaeherung umgesetzt: dunkle Kopfzeile mit Logo, Warenkorb-Symbol, Schrittanzeige Daten & Adresse / Bestaetigung
- Mobile und Desktop: Inhalte sind scrollbar, zentriert und mit maximaler Breite begrenzt
- Storyboard-Idee umgesetzt: Speisekarte, Navigation, Info, FAQ/Kontakt, Ruecknavigation

## UX
- Navigation ist selbsterklaerend ueber Shell/Flyout
- Eingabefehler werden direkt beim Feld angezeigt
- Zusammenfassung zeigt alle Daten nach erfolgreicher Eingabe
- Abbrechen und Zurueck verhindern Datenverlust durch klare Navigation
