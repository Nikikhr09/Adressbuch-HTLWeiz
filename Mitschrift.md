# Mitschrift – Adressbuch HTL Weiz

ITP2 · 3AHIT · Niklas (Logik)

---

## 25.11.2026 – Datenbank mit SQL Server

**Ziel:** Die Personen sollen nicht nur im Arbeitsspeicher sein, sondern in einer Datenbank gespeichert werden.

**Arbeitsschritte:**
1. Tabelle `Personen` überlegt (Vorname, Nachname, E-Mail, Telefonnummer, Klasse, Interessen). Die Telefonnummer ist der Primärschlüssel.
2. SQL-Skript `CreateDatabase.sql` geschrieben, das die Tabelle anlegt.
3. Klasse `DatabaseConnection` für die Verbindung zur Datenbank erstellt und den Verbindungsstring in `appsettings.json` gespeichert.
4. `DatenbankService` mit Einfügen, Laden, Löschen und Ändern geschrieben.
5. Controller und `MainForm` so angepasst, dass sie die Datenbank benutzen.
6. Alles auf GitHub hochgeladen (Commit „Database implemtiert“).

**Probleme:**
- Auf meinem PC ist kein SQL Server installiert, deshalb konnte ich das Programm mit Datenbank nicht testen.

**Nächstes Mal:** Eine Datenbank suchen, die ohne Installation funktioniert.

---

## 02.12.2026 – Umstieg auf SQLite und neue Projektstruktur

**Ziel:** Datenbank, die ohne Server läuft, und eine saubere Aufteilung des Projekts.

**Arbeitsschritte:**
1. Statt SQL Server **SQLite** genommen. Die Daten liegen dabei in einer einzigen Datei (`adressbuch.db`), man muss nichts installieren.
2. NuGet-Paket `Microsoft.Data.Sqlite` hinzugefügt.
3. Die Lösung `Adressbuch-HTLWeiz.sln` mit drei Projekten angelegt:
   - `Data` – Klassenbibliothek mit der Logik und der Datenbank
   - `App` – Windows-Forms-Oberfläche (für Mark)
   - `Test` – xUnit-Tests
4. Die Klassen `Person` und `Adressbuch` ins Projekt `Data` verschoben und die Namespaces angepasst (`AdressbuchHTL.Data`, `AdressbuchHTL`, `AdressbuchHTL.Tests`).
5. Erste Tests geschrieben (Person hinzufügen, leerer Vorname, doppelte Telefonnummer).

**Probleme:**
- Durch den Umbau gab es sehr viele Klassen (Controller, Services, Validator, Repository, mehrere Datenbank-Klassen). Das ist für unser Projekt zu kompliziert und schwer zu erklären.

**Nächstes Mal:** Alles vereinfachen.

---

## 09.12.2026 – Vereinfachen, Tests und Aufräumen

**Ziel:** Einfacher Code, den wir selbst erklären können, und mehr Tests.

**Arbeitsschritte:**
1. Statt vieler Klassen gibt es jetzt nur noch:
   - `Person` – die Daten einer Person
   - `Adressbuch` – Liste mit allen Personen, Prüfen, Suchen, Hinzufügen, Ändern, Löschen
   - `IDatenbank` – Interface mit 4 Methoden
   - `Datenbank` – speichert in SQLite, die Tabelle wird direkt im C#-Code angelegt
2. Prüfungen eingebaut: Vor- und Nachname nicht leer, E-Mail mit @ und Punkt, Telefonnummer ohne Buchstaben und mit mindestens 6 Ziffern. Bei Fehlern kommt `throw new Exception(...)` und in der App eine MessageBox.
3. Leerzeichen am Rand werden vor dem Prüfen entfernt (`Trim`).
4. Die alten Dateien in den Ordner `Alt/` verschoben, damit nichts verloren geht.
5. Tests auf ca. 30 erweitert: Hinzufügen, ungültige E-Mails und Telefonnummern (`[Theory]`), Löschen, Aktualisieren, Suchen und 3 Tests mit einer echten Datenbank-Datei.
6. Die Datenbank-Datei liegt jetzt im Projektordner `App/` und steht in der `.gitignore`.
7. `bin`-Ordner aufgeräumt (keine Sprachordner und `.pdb`-Dateien mehr) und README geschrieben.
8. `Datenbank.cs` und `Adressbuch.cs` noch einmal vereinfacht: jede Datenbank-Methode ist für sich lesbar, die Prüfungen sind alle in einer Methode, und „Nullable“ (`Person?`) ist ausgeschaltet, weil wir das noch nicht gelernt haben.

**Probleme:**
- Am Anfang hat die App noch die alte Datenbank in „Dokumente“ benutzt, weil das Programm vor der Änderung gestartet wurde. Nach einem Neustart hat es gepasst.
- Ein paar Warnungen wegen möglichen `null`-Werten in `MainForm`. Gelöst, indem sich das Formular die angezeigte Liste merkt.

**Nächstes Mal:** Mark bindet seine Oberfläche an die Logik an (Meilenstein 2, 31.12.2026).

---

## Stand 16.12.2026 – Was das Programm jetzt kann

**Im Fenster:**
- Person **hinzufügen** (Vorname, Nachname, E-Mail, Telefonnummer, Klasse, Interessen)
- Person **ändern**: Zeile anklicken, Daten ändern, „Aktualisieren“. Die Telefonnummer ist gesperrt, weil sie der Schlüssel ist.
- Person **löschen**: Zeile markieren, „Löschen“, mit Ja bestätigen
- **Suchen**: die Tabelle filtert sich beim Tippen. Gesucht wird in Name, Klasse und Interessen, Groß/Klein ist egal.
- **Leeren**: alle Felder zurücksetzen
- Unten in der Statuszeile stehen die Anzahl der Einträge und wo die Datenbank liegt

**Im Hintergrund:**
- Alles wird sofort in der SQLite-Datei `App/adressbuch.db` gespeichert und ist nach einem Neustart noch da
- Leerzeichen am Anfang und Ende werden automatisch entfernt
- Eingaben werden geprüft. Bei Fehlern kommt eine MessageBox und nichts wird gespeichert:
  - Vor- und Nachname dürfen nicht leer sein
  - E-Mail muss wie `name@schule.at` aussehen
  - Telefonnummer: keine Buchstaben und mindestens 6 Ziffern
  - jede Telefonnummer darf es nur einmal geben

**Tests:** ca. 30 xUnit-Tests für Hinzufügen, Löschen, Aktualisieren, Suchen und das Speichern in der Datenbank.

**Was es noch nicht kann:**
- keine Anmeldung, jeder kann alles ändern
- kein Sortieren nach Spalten und kein Export (z.B. nach Excel)
- Telefonnummer ändern geht nur über Löschen und neu Anlegen
- die Daten liegen nur lokal auf einem PC, nicht auf einem Server für die ganze Schule

**Meilensteine:**
- MS1 (Niklas, 11.11.2026): erste Person eingetragen – erledigt
- MS2 (Mark, 31.12.2026): Oberfläche fertig angepasst – offen

---

## Hinweis zur Verwendung von KI

Folgende Teile wurden mit Hilfe von KI gemacht, weil sie über unseren aktuellen Stoff hinausgehen. Sie sind im Code auch mit einem Kommentar markiert:
- der SQLite-Teil in `Datenbank.cs` (Verbindung, Parameter, Reader)
- die Datenbank-Tests mit Temp-Datei in `AdressbuchTests.cs`
- der Pfad zur Datenbank in `MainForm.cs`
- die Einstellungen in den `.csproj`-Dateien für einen aufgeräumten `bin`-Ordner
