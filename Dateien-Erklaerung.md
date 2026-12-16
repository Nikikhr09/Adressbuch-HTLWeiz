# Was macht welche Datei?

Kurze Erklärung zu allen `.cs`-, `.db`- und `.sql`-Dateien im Projekt.

## Überblick in einem Satz

Die **App** (Oberfläche) ruft das **Adressbuch** auf, das Adressbuch prüft die Eingaben
und merkt sich die Personen in einer Liste, und die **Datenbank** speichert alles
in der Datei `adressbuch.db`, damit die Einträge nach dem Schließen noch da sind.

```
MainForm (App)  →  Adressbuch (Data)  →  Datenbank (Data)  →  adressbuch.db
   Fenster          Logik + Liste          SQL-Befehle           Datei
```

---

## Projekt `Data` (die Logik)

### `Data/Models/Person.cs`
Das ist einfach eine Person mit 6 Eigenschaften: Vorname, Nachname, Email,
Telefonnummer, Klasse und Interessen. Alle sind `string` und am Anfang `""`,
damit nie `null` drinnen steht. Die Klasse macht sonst nichts, sie hält nur die Daten.

### `Data/IDatenbank.cs`
Das ist ein **Interface**. Da steht nur drinnen, *was* eine Datenbank fürs Adressbuch
können muss, aber nicht *wie*:
- `AlleLaden()` – alle Personen holen
- `Einfuegen(person)` – neue Person speichern
- `Aendern(person)` – Person ändern
- `Loeschen(telefonnummer)` – Person löschen

Der Vorteil: Das Adressbuch kennt nur das Interface. Wenn wir später eine andere
Datenbank wollen (z.B. doch wieder SQL Server), schreiben wir nur eine neue Klasse,
die das Interface umsetzt, und am Adressbuch ändert sich nichts.

### `Data/Datenbank/Datenbank.cs`
Diese Klasse setzt das Interface `IDatenbank` um und redet mit SQLite.
- **Konstruktor:** bekommt den Pfad zur Datei und baut daraus `"Data Source=" + pfad`.
  Dann wird die Tabelle `Personen` mit `CREATE TABLE IF NOT EXISTS` angelegt.
  Das heißt: beim ersten Start wird sie erstellt, danach passiert nichts mehr.
- **`AlleLaden()`:** macht ein `SELECT`, geht mit dem `leser` Zeile für Zeile durch
  und macht aus jeder Zeile ein `Person`-Objekt, das in eine Liste kommt.
- **`Einfuegen`, `Aendern`, `Loeschen`:** jede Methode öffnet eine Verbindung und
  schickt ein `INSERT`, `UPDATE` oder `DELETE`.
- **`ParameterSetzen(befehl, person)`:** kleine Hilfsmethode, die die 6 Werte der Person
  als Parameter (`@vorname` usw.) in den Befehl schreibt. So muss man das bei
  Einfügen und Ändern nicht zweimal schreiben.

Warum Parameter und nicht einfach `"... '" + vorname + "'"`? Weil sonst z.B. ein
Name mit Apostroph (O'Brien) den SQL-Befehl kaputt macht und man über die
Eingabe fremde SQL-Befehle einschleusen könnte (SQL-Injection).

Das `using` sorgt dafür, dass die Verbindung am Ende automatisch geschlossen wird.

> Diesen Teil haben wir mit Hilfe von KI gemacht, weil wir Datenbanken in C# gerade erst lernen.

### `Data/Models/Adressbuch.cs`
Das ist das Herzstück, hier passiert die ganze Logik.
- `_personen` ist eine `List<Person>` mit allen Personen im Arbeitsspeicher.
- `_datenbank` ist vom Typ `IDatenbank?`. Wenn er `null` ist, wird nichts gespeichert.

**Zwei Konstruktoren:**
- `new Adressbuch()` → nur im Arbeitsspeicher, ohne Datenbank. Das brauchen die Tests.
- `new Adressbuch(pfad)` → erstellt eine `Datenbank` und lädt gleich alle Personen in die Liste.

**Öffentliche Methoden:**
- `Hinzufuegen(person)` – prüft die Person, schaut ob es die Telefonnummer schon gibt,
  fügt sie in die Liste ein und (wenn vorhanden) in die Datenbank.
- `Loeschen(telefonnummer)` – sucht die Person, wirft einen Fehler wenn es sie nicht gibt,
  sonst raus aus Liste und Datenbank.
- `Aktualisieren(person)` – sucht die Person über die Telefonnummer und überschreibt den Rest.
  Die Telefonnummer selbst kann man nicht ändern, weil sie der Schlüssel ist.
- `Suchen(begriff)` – ohne Begriff kommen alle zurück. Sonst wird mit `foreach` jede
  Person angeschaut und mit `ToLower().Contains(...)` in Name, Klasse und Interessen gesucht.
  Durch `ToLower` ist Groß/Kleinschreibung egal.

**Private Hilfsmethoden:**
- `Finden(telefonnummer)` – gibt die Person zurück oder `null`.
- `Pruefen(person)` – entfernt zuerst die Leerzeichen am Rand (`Trim`) und prüft dann:
  Vorname und Nachname nicht leer, E-Mail gültig, Telefonnummer gültig.
  Wenn etwas nicht passt: `throw new Exception("...")` mit einem deutschen Text.
- `EmailIstGueltig` – genau ein `@`, nicht am Anfang, keine Leerzeichen, und nach
  dem `@` kommt Text, ein Punkt und wieder Text. Absichtlich ohne Regex.
- `TelefonIstGueltig` – geht jedes Zeichen durch: Ziffern werden gezählt,
  erlaubt sind sonst nur `+ - /` und Leerzeichen. Mindestens 6 Ziffern.

Wichtig: Es wird immer **zuerst geprüft** und erst dann gespeichert. Wenn die Prüfung
einen Fehler wirft, wird nichts geändert.

---

## Projekt `App` (die Oberfläche)

### `App/Program.cs`
Der Startpunkt vom Programm. Macht nur zwei Sachen: Windows Forms einrichten
und das Hauptfenster `MainForm` öffnen.

### `App/MainForm.Designer.cs`
Diese Datei erstellt Visual Studio automatisch, wenn man im Designer Sachen
aufs Fenster zieht. Da stehen alle Steuerelemente drinnen: die Textfelder
(`txtVorname`, `txtEmail` …), die Buttons, das Suchfeld, die Tabelle `dgvPersonen`
und `lblStatus`. Außerdem wird hier verbunden, welcher Button welche Methode aufruft.
Die Datei bearbeitet man normalerweise nicht per Hand, das ist Marks Bereich.

### `App/MainForm.cs`
Hier steht, was passiert, wenn man im Fenster etwas macht.
- `_pfad` – wo die Datenbank liegt (`App/adressbuch.db`). Das Programm läuft in
  `App\bin\Debug\net10.0-windows`, deshalb gehen wir 3 Ordner nach oben. *(mit KI)*
- `_adressbuch` – das Adressbuch mit Datenbank.
- `_angezeigt` – die Personen, die gerade in der Tabelle stehen.
- `Anzeigen()` – sucht mit dem Text aus dem Suchfeld und zeigt das Ergebnis in der
  Tabelle. Zuerst `DataSource = null`, sonst aktualisiert sich die Tabelle nicht.
  Unten steht die Anzahl und der Pfad zur Datenbank.
- `EingabeLesen()` – macht aus den Textfeldern ein `Person`-Objekt.
- `FelderLeeren()` – leert alle Felder und macht die Telefonnummer wieder bearbeitbar.
- **Hinzufügen / Aktualisieren:** rufen die Methode im Adressbuch auf. Das steht in
  `try/catch`. Wenn das Adressbuch einen Fehler wirft, kommt eine MessageBox mit dem Text.
- **Löschen:** nimmt die markierte Zeile, fragt mit Ja/Nein nach und löscht dann.
- **Klick auf eine Zeile:** schreibt die Daten in die Felder und sperrt die
  Telefonnummer (`ReadOnly = true`), weil man die nicht ändern darf.
- **Suche:** bei jedem Tippen (`TextChanged`) wird neu angezeigt.

---

## Projekt `Test`

### `Test/AdressbuchTests.cs`
Hier sind die xUnit-Tests für das Adressbuch. Ganz oben gibt es zwei Hilfsmethoden
`Anna()` und `Ben()`, die immer eine fertige Testperson zurückgeben.
Die Testnamen sind immer `Methode_Situation_Ergebnis`, z.B.
`Hinzufuegen_LeererVorname_WirftFehler`.

Getestet wird:
- **Hinzufügen:** gültige Person, Leerzeichen werden entfernt, leerer Vor-/Nachname,
  ungültige E-Mails, ungültige und gültige Telefonnummern, doppelte Telefonnummer.
- **Löschen:** vorhandene Person und unbekannte Nummer.
- **Aktualisieren:** Daten ändern sich, unbekannte Person, ungültige E-Mail ändert nichts.
- **Suchen:** ohne Begriff, nach Vorname, Nachname (groß/klein egal), Klasse,
  Interesse und kein Treffer.
- **Datenbank:** 3 Tests mit einer echten Datei im Temp-Ordner. Es wird gespeichert,
  dann ein **neues** Adressbuch mit der gleichen Datei erstellt (wie ein Neustart
  vom Programm) und geschaut, ob die Daten noch da sind.

`[Fact]` ist ein normaler Test, `[Theory]` mit `[InlineData]` ist ein Test, der mit
mehreren Werten hintereinander läuft (z.B. mehrere falsche E-Mails).
Bei Fehlern prüfen wir mit `Assert.Throws<Exception>(...)`, dass wirklich ein Fehler kommt.

Bei den Datenbank-Tests bekommt jede Datei mit `Guid` einen zufälligen Namen und wird
am Ende wieder gelöscht. Vorher braucht es `SqliteConnection.ClearAllPools()`, sonst
ist die Datei unter Windows noch gesperrt. *(mit KI)*

---

## Die Datenbank-Datei

### `App/adressbuch.db`
Das ist die SQLite-Datenbank, eine ganz normale Datei. Drinnen ist die Tabelle `Personen`:

| Spalte | Typ | Bemerkung |
|---|---|---|
| Telefonnummer | TEXT | Primärschlüssel, gibt es nur einmal |
| Vorname | TEXT | |
| Nachname | TEXT | |
| Email | TEXT | |
| Klasse | TEXT | |
| Interessen | TEXT | |

Die Datei wird beim ersten Start automatisch erstellt. Sie steht in der `.gitignore`,
weil jeder seine eigenen Testdaten hat und echte Telefonnummern nicht auf GitHub sollen.
Reinschauen kann man z.B. mit „DB Browser for SQLite“ oder der VS-Code-Erweiterung „SQLite Viewer“.

---

## Ordner `Alt/` (wird nicht mehr verwendet)

Das sind die Dateien aus der ersten, zu komplizierten Version. Sie werden nicht mehr
mitkompiliert und sind nur noch zum Nachschauen da.

| Datei | Was sie früher gemacht hat |
|---|---|
| `SQL/CreateDatabase.sql` | SQL-Skript, das die Tabelle angelegt hat. Jetzt passiert das direkt im C#-Code in `Datenbank.cs`. |
| `Data/Controller/AdressbuchController.cs` | Hat zwischen Oberfläche und Datenbank vermittelt. Macht jetzt das `Adressbuch`. |
| `Data/DatabaseConnection.cs` | Hat nur die Verbindung erstellt. Ist jetzt in `Datenbank.cs`. |
| `Data/DatenbankEinrichtung.cs` | Hat die Tabelle angelegt. Ist jetzt im Konstruktor von `Datenbank`. |
| `Data/Services/PersonValidator.cs` | Hat die Eingaben geprüft. Ist jetzt `Pruefen()` im Adressbuch. |
| `Data/Services/SuchService.cs` | Hat gesucht. Ist jetzt `Suchen()` im Adressbuch. |
| `Test/*.cs` | Die alten Tests für diese Klassen. Ersetzt durch `AdressbuchTests.cs`. |

---

## Beispiel: Was passiert beim Klick auf „Hinzufügen“?

1. `btnHinzufuegen_Click` in `MainForm` wird aufgerufen.
2. `EingabeLesen()` macht aus den Textfeldern eine `Person`.
3. `_adressbuch.Hinzufuegen(person)` wird aufgerufen.
4. Im Adressbuch: `Pruefen()` entfernt Leerzeichen und prüft alles.
   Wenn z.B. die E-Mail falsch ist → `throw new Exception(...)` → zurück in der
   `MainForm` fängt `catch` den Fehler und zeigt eine MessageBox. Fertig.
5. Wenn alles passt: Gibt es die Telefonnummer schon? Wenn ja → Fehler.
6. Person kommt in die Liste `_personen`.
7. `_datenbank.Einfuegen(person)` schickt ein `INSERT` an SQLite
   und die Person steht in `adressbuch.db`.
8. Zurück in der `MainForm`: Felder leeren und `Anzeigen()` → die neue Person steht in der Tabelle.
