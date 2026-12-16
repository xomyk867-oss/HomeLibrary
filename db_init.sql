DROP TABLE IF EXISTS loans, books, readers, shelves, genres, authors CASCADE;

CREATE TABLE authors (
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(200) NOT NULL,
    country VARCHAR(100)
);

CREATE TABLE genres (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

CREATE TABLE shelves (
    id SERIAL PRIMARY KEY,
    room VARCHAR(100),
    cabinet VARCHAR(50),
    shelf_number INT
);

CREATE TABLE books (
    id SERIAL PRIMARY KEY,
    title VARCHAR(250) NOT NULL,
    author_id INT REFERENCES authors(id),
    genre_id INT REFERENCES genres(id),
    shelf_id INT REFERENCES shelves(id),
    publisher VARCHAR(150),
    publish_year INT,
    pages INT,
    is_read BOOLEAN DEFAULT FALSE
);

CREATE TABLE readers (
    id SERIAL PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    phone VARCHAR(30)
);

CREATE TABLE loans (
    id SERIAL PRIMARY KEY,
    book_id INT REFERENCES books(id),
    reader_id INT REFERENCES readers(id),
    issue_date DATE NOT NULL,
    due_date DATE NOT NULL,
    return_date DATE
);

INSERT INTO authors (full_name, country) VALUES
('Михаил Булгаков', 'Россия'),
('Лев Толстой', 'Россия'),
('Фёдор Достоевский', 'Россия'),
('Александр Пушкин', 'Россия'),
('Антон Чехов', 'Россия'),
('Николай Гоголь', 'Россия'),
('Михаил Лермонтов', 'Россия');

INSERT INTO genres (name) VALUES
('Классика'),
('Роман'),
('Поэзия'),
('Драматургия'),
('Сатира');

INSERT INTO shelves (room, cabinet, shelf_number) VALUES
('Гостиная', 1, 1),
('Гостиная', 1, 2),
('Кабинет', 2, 1);

INSERT INTO books (title, author_id, genre_id, shelf_id, publisher, publish_year, pages, is_read) VALUES
('Мастер и Маргарита', 1, 1, 1, 'АСТ', 2018, 480, TRUE),
('Война и мир', 2, 2, 1, 'Эксмо', 2019, 1225, FALSE),
('Преступление и наказание', 3, 2, 2, 'Азбука', 2020, 672, TRUE),
('Евгений Онегин', 4, 3, 2, 'АСТ', 2017, 320, TRUE),
('Вишнёвый сад', 5, 4, 3, 'Эксмо', 2021, 192, FALSE),
('Мёртвые души', 6, 5, 3, 'Азбука', 2016, 352, TRUE),
('Герой нашего времени', 7, 1, 1, 'АСТ', 2022, 288, FALSE);

INSERT INTO readers (name, phone) VALUES
('Иванов Алексей', '+7-900-111-22-33'),
('Петрова Мария', '+7-900-222-33-44'),
('Сидоров Дмитрий', '+7-900-333-44-55');