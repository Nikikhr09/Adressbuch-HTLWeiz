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
Diese Klasse setzt das Interface `IDatenbank` um und speichert alles in einer SQLite-Datei.
Bei SQLite braucht man keinen Server, die ganze Datenbank ist nur eine Datei.

Jede Methode funktioniert nach dem gleichen Muster:
1. Verbindung öffnen (`using` + `Open()`)
2. SQL-Befehl schreiben
3. die `@`-Platzhalter mit `Parameters.AddWithValue` befüllen
4. ausführen (`ExecuteNonQuery()` bzw. `ExecuteReader()` beim Lesen)

- **Konstruktor:** bekommt den Pfad und legt die Tabelle `Personen` an, aber nur
  wenn es sie noch nicht gibt (`CREATE TABLE IF NOT EXISTS`).
- **`AlleLaden()`:** `SELECT * FROM Personen`. Mit `while (leser.Read())` wird Zeile
  für Zeile gelesen und mit `leser["Vorname"]` usw. eine Person gebaut.
- **`Einfuegen()`:** `INSERT`, **`Aendern()`:** `UPDATE`, **`Loeschen()`:** `DELETE`.

Warum `@vorname` und nicht einfach `"... '" + vorname + "'"`? Weil sonst z.B. ein
Name mit Apostroph (O'Brien) den Befehl kaputt macht und man über die Eingabe
fremde SQL-Befehle einschleusen könnte (SQL-Injection).

`using` sorgt dafür, dass die Verbindung am Ende automatisch geschlossen wird.

> Diesen Teil haben wir mit Hilfe von KI gemacht, weil wir Datenbanken in C# gerade erst lernen.

### `Data/Models/Adressbuch.cs`
Hier ist die ganze Logik. Es gibt zwei Felder:
- `_personen` – eine `List<Person>` mit allen Personen
- `_datenbank` – die Datenbank, oder `null` wenn ohne Datenbank gearbeitet wird

**Zwei Konstruktoren:**
- `new Adressbuch()` → nur im Arbeitsspeicher. Das brauchen die Tests.
- `new Adressbuch(pfad)` → erstellt die Datenbank und lädt gleich alle Personen.

**Methoden:**
- `Hinzufuegen(person)` – prüfen, schauen ob es die Telefonnummer schon gibt,
  dann in die Liste und (wenn vorhanden) in die Datenbank.
- `Loeschen(telefonnummer)` – Person suchen, Fehler wenn es sie nicht gibt,
  sonst aus Liste und Datenbank entfernen.
- `Aktualisieren(person)` – prüfen, alte Person über die Telefonnummer suchen
  und die anderen 5 Werte überschreiben. Die Telefonnummer bleibt gleich.
- `Suchen(begriff)` – Vorname, Nachname, Klasse und Interessen werden zu einem Text
  zusammengehängt. Mit `ToLower().Contains()` wird geschaut, ob der Begriff darin
  vorkommt. Ist der Begriff leer, passt jede Person.
- `Finden(telefonnummer)` – geht mit `foreach` die Liste durch und gibt die Person
  zurück, oder `null` wenn es sie nicht gibt.
- `Pruefen(person)` – entfernt Leerzeichen am Rand (`Trim`) und prüft dann:
  - Vorname und Nachname nicht leer
  - E-Mail hat ein `@` (nicht am Anfang), einen Punkt und keine Leerzeichen
  - Telefonnummer hat keine Buchstaben und mindestens 6 Ziffern

  Wenn etwas nicht passt: `throw new Exception("...")`.

Wichtig: Es wird immer **zuerst geprüft** und erst dann gespeichert.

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
