# Adressbuch HTL Weiz

Unser Adressbuch-Projekt in ITP2.

Schüler, Lehrer und wichtige Personen der Schule tragen Vorname, Nachname,
E-Mail, Telefonnummer, Klasse und Interessen ein. So lernen sich Schüler über
Klassengrenzen hinweg kennen und können sich leichter bei Fragen oder
Nachhilfe helfen.

## Aufbau

| Ordner | Inhalt |
|---|---|
| `Data/` | Library: `Person`, `Adressbuch` (Logik, Eingaben prüfen, Suche) und `Datenbank` (SQLite) |
| `App/` | Windows-Forms-Programm mit der Oberfläche |
| `Test/` | xUnit-Tests für die Library |
| `Alt/` | alte Dateien der komplizierten Version, werden nicht mehr verwendet |

Das Interface `IDatenbank` legt fest, was die Datenbank können muss
(Laden, Einfügen, Ändern, Löschen). Das `Adressbuch` arbeitet nur mit diesem
Interface. Ohne Datenbank läuft es nur im Arbeitsspeicher, das nutzen die Tests.

## Starten

```
dotnet run --project App
```

## Speicherort der Datenbank

Die Einträge werden in der SQLite-Datei `App/adressbuch.db` im Projektordner
gespeichert. Die Datei und die Tabelle `Personen` werden beim ersten Start
automatisch angelegt. Die Telefonnummer ist bei jeder Person anders und dient
als Schlüssel (Primary Key). Der Pfad steht auch unten im Programmfenster.
Die Datei steht in der `.gitignore` und wird nicht auf GitHub hochgeladen.

## Tests

```
dotnet test Test
```

## Namenskonvention

| Was | Schreibweise | Beispiel |
|---|---|---|
| Klassen, Methoden, Properties | PascalCase | `Person`, `Hinzufuegen` |
| Parameter, lokale Variablen | camelCase | `telefonnummer` |
| Private Felder | `_camelCase` | `_personen` |
| Testmethoden | `Methode_Situation_Ergebnis` | `Hinzufuegen_LeererVorname_WirftFehler` |

Deutsche Namen ohne Umlaute (`Hinzufuegen`, `Loeschen`, `Pruefen`).

## Meilensteine

| Nr. | Ziel | Termin | Verantwortlich |
|---|---|---|---|
| 1 | Erste Person ist im Adressbuch eingetragen | 11.11.2026 | Niklas |
| 2 | Grafische Oberfläche fertig angepasst | 31.12.2026 | Mark |
