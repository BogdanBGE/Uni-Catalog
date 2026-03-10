-- Crearea bazei de date (dacă nu există deja)
CREATE DATABASE IF NOT EXISTS Catalog;
USE Catalog;

-- Crearea tabelului Student
CREATE TABLE IF NOT EXISTS Student (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nume VARCHAR(100) NOT NULL,
    prenume VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    grupa VARCHAR(20) NOT NULL
);

-- Crearea tabelului Disciplina
CREATE TABLE IF NOT EXISTS Disciplina (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nume VARCHAR(150) NOT NULL,
    acronim VARCHAR(20) NOT NULL,
    tip_evaluare VARCHAR(10) NOT NULL
);

-- Crearea tabelului Nota
CREATE TABLE IF NOT EXISTS Nota (
    id INT AUTO_INCREMENT PRIMARY KEY,
    student_id INT NOT NULL,
    disciplina_id INT NOT NULL,
    nota INT NOT NULL CHECK (nota >= 1 AND nota <= 10),
    data_notarii DATETIME NOT NULL,
    
    -- Constrângeri pentru cheile externe (Foreign Keys)
    -- Dacă un student sau o disciplină este ștearsă, se vor șterge automat și notele asociate (CASCADE)
    FOREIGN KEY (student_id) REFERENCES Student(id) ON DELETE CASCADE,
    FOREIGN KEY (disciplina_id) REFERENCES Disciplina(id) ON DELETE CASCADE
);

-- Opțional: Inserarea câtorva date de test (mock data) pentru verificare rapidă
/*
INSERT INTO Student (nume, prenume, email, grupa) VALUES 
('Popescu', 'Ion', 'ion.popescu@student.unitbv.ro', '10LF381'),
('Ionescu', 'Maria', 'maria.ionescu@student.unitbv.ro', '10LF382');

INSERT INTO Disciplina (nume, acronim, tip_evaluare) VALUES 
('Programare Orientata pe Obiecte', 'POO', 'E'),
('Baze de Date', 'BD', 'C');
*/