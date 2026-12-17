DROP TABLE IF EXISTS loans, books, readers, shelves, genres, authors CASCADE;

CREATE TABLE authors (
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    country VARCHAR(50)
);

CREATE TABLE genres (
    id SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE shelves (
    id SERIAL PRIMARY KEY,
    room VARCHAR(50) NOT NULL,
    cabinet INT NOT NULL,
    shelf_number INT NOT NULL
);

CREATE TABLE books (
    id SERIAL PRIMARY KEY,
    title VARCHAR(150) NOT NULL,
    author_id INT REFERENCES authors(id) ON DELETE SET NULL,
    genre_id INT REFERENCES genres(id) ON DELETE SET NULL,
    shelf_id INT REFERENCES shelves(id) ON DELETE SET NULL,
    publisher VARCHAR(80),
    publish_year INT CHECK (publish_year > 1800 AND publish_year <= 2026),
    pages INT CHECK (pages > 0),
    is_read BOOLEAN DEFAULT FALSE
);

CREATE TABLE readers (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    phone VARCHAR(20) CHECK (phone ~ '^\+?[0-9\s\-]+$')
);

CREATE TABLE loans (
    id SERIAL PRIMARY KEY,
    book_id INT REFERENCES books(id) ON DELETE CASCADE,
    reader_id INT REFERENCES readers(id) ON DELETE CASCADE,
    issue_date DATE NOT NULL,
    due_date DATE NOT NULL CHECK (due_date >= issue_date),
    return_date DATE CHECK (return_date >= issue_date)
);

INSERT INTO authors (full_name, country) VALUES
('Булгаков М.А.', 'Россия'),
('Достоевский Ф.М.', 'Россия'),
('Оруэлл Дж.', 'Великобритания'),
('Стругацкие А. и Б.', 'СССР'),
('Кинг С.', 'США'),
('Сапковский А.', 'Польша');

INSERT INTO genres (name) VALUES
('Классика'),
('Фантастика'),
('Фэнтези'),
('Ужасы');

INSERT INTO shelves (room, cabinet, shelf_number) VALUES
('Зал', 1, 1),
('Зал', 1, 3),
('Спальня', 2, 2);

INSERT INTO books (title, author_id, genre_id, shelf_id, publisher, publish_year, pages, is_read) VALUES
('Мастер и Маргарита', 1, 1, 1, 'АСТ', 2018, 480, TRUE),
('Собачье сердце', 1, 1, 1, 'Эксмо', 2019, 320, TRUE),
('Идиот', 2, 1, 1, 'Азбука', 2015, 640, FALSE),
('1984', 3, 2, 2, 'АСТ', 2021, 318, TRUE),
('Пикник на обочине', 4, 2, 2, 'АСТ', 2020, 256, TRUE),
('Оно', 5, 4, 3, 'АСТ', 2017, 1248, FALSE),
('Последнее желание', 6, 3, 3, 'АСТ', 2020, 320, TRUE);

INSERT INTO readers (name, phone) VALUES
('Дмитрий (одногруппник)', '89214561122'),
('Елена Петровна', '89117893344'),
('Максим', '89523331209');

INSERT INTO loans (book_id, reader_id, issue_date, due_date, return_date) VALUES
(1, 1, '2026-10-12', '2026-10-26', '2026-10-25'),
(5, 2, '2026-11-15', '2026-12-01', NULL),
(7, 3, '2026-11-28', '2026-12-12', NULL);
