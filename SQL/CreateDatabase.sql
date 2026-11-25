CREATE DATABASE AdressbuchDB;
GO

USE AdressbuchDB;
GO

CREATE TABLE Personen
(
    Vorname VARCHAR(50) NOT NULL,
    Nachname VARCHAR(50) NOT NULL,

    Telefonnummer VARCHAR(20)
    PRIMARY KEY,

    Interessen VARCHAR(255),

    Klasse VARCHAR(20)
);