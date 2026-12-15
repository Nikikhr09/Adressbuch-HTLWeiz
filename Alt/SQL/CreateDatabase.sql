-- Das Programm legt die Datenbank (Datei adressbuch.db) und die Tabelle beim Start selbst an.
-- Dieses Skript ist nur zum Nachschauen oder manuellen Anlegen gedacht (z.B. in DB Browser for SQLite).

CREATE TABLE IF NOT EXISTS Personen
(
    Vorname TEXT NOT NULL,
    Nachname TEXT NOT NULL,
    Email TEXT NOT NULL DEFAULT '',
    Telefonnummer TEXT NOT NULL PRIMARY KEY,
    Interessen TEXT,
    Klasse TEXT
);
