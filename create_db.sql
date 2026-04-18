CREATE SCHEMA test_schema;

SET SEARCH_PATH TO test;

CREATE TABLE table_users(
    id SERIAL PRIMARY KEY,
    name TEXT NOT NULL,
    is_driver BOOLEAN DEFAULT FALSE
);

CREATE TABLE table_categories(
    id SERIAL PRIMARY KEY,
    name TEXT NOT NULL
);


CREATE TABLE table_products(
    id SERIAL PRIMARY KEY,
    item_name TEXT NOT NUll,
    quantity TEXT,
    price NUMERIC DEFAULT 0 CHECK (price >= 0),
    is_purchased BOOLEAN DEFAULT FALSE,
    user_id INTEGER NULL,
    category_id INTEGER NULL,
    FOREIGN KEY (user_id) REFERENCES table_users(id) ON DELETE NULL,
    FOREIGN KEY (category_id) REFERENCES table_categories(id) ON DELETE NULL
)



CREATE SCHEMA blog_shema;

SET SEARCH_PATH TO blog_shema;

CREATE TABLE table_authors(
    id SERIAL PRIMARY KEY,
    name TEXT NOT NULL,
    bio TEXT
);


CREATE TABLE table_posts(
    id SERIAL PRIMARY KEY,
    title TEXT NOT NULL,
    content TEXT,
    author_id INTEGER REFERENCES table_authors(id)
);