DROP TABLE IF EXISTS order_services;
DROP TABLE IF EXISTS orders;
DROP TABLE IF EXISTS services;
DROP TABLE IF EXISTS mechanics;
DROP TABLE IF EXISTS cars;
DROP TABLE IF EXISTS clients;

CREATE TABLE clients (
    client_id SERIAL PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    phone VARCHAR(20) NOT NULL,
    registered_at TIMESTAMP NOT NULL DEFAULT NOW(),
    is_vip BOOLEAN NOT NULL DEFAULT FALSE
);

CREATE TABLE cars (
    car_id SERIAL PRIMARY KEY,
    client_id INT NOT NULL REFERENCES clients(client_id),
    brand VARCHAR(50) NOT NULL,
    model VARCHAR(50) NOT NULL,
    plate_number VARCHAR(15) NOT NULL,
    manufacture_year INT NOT NULL
);

CREATE TABLE mechanics (
    mechanic_id SERIAL PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    hourly_rate NUMERIC(10,2) NOT NULL,
    is_active BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE services (
    service_id SERIAL PRIMARY KEY,
    service_name VARCHAR(100) NOT NULL,
    price NUMERIC(10,2) NOT NULL
);

CREATE TABLE orders (
    order_id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    car_id INT NOT NULL REFERENCES cars(car_id),
    mechanic_id INT NOT NULL REFERENCES mechanics(mechanic_id),
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    total_amount NUMERIC(10,2) NOT NULL,
    is_paid BOOLEAN NOT NULL DEFAULT FALSE
);

CREATE TABLE order_services (
    order_id UUID NOT NULL REFERENCES orders(order_id),
    service_id INT NOT NULL REFERENCES services(service_id),
    quantity INT NOT NULL DEFAULT 1,
    PRIMARY KEY (order_id, service_id)
);

CREATE UNIQUE INDEX ux_cars_plate_number ON cars (plate_number);

INSERT INTO clients (full_name, phone, registered_at, is_vip) VALUES
('Иванов Иван', '+7 900 111-11-11', '2026-01-10 10:00:00', TRUE),
('Петрова Мария', '+7 900 222-22-22', '2026-02-15 12:30:00', FALSE),
('Сидоров Алексей', '+7 900 333-33-33', '2026-03-20 09:15:00', FALSE),
('Козлова Анна', '+7 900 444-44-44', '2026-05-05 16:45:00', FALSE),
('Смирнов Дмитрий', '+7 900 555-55-55', '2026-06-12 14:20:00', TRUE);

INSERT INTO cars (client_id, brand, model, plate_number, manufacture_year) VALUES
(1, 'Toyota', 'Camry', 'A111AA77', 2018),
(1, 'Kia', 'Rio', 'B222BB77', 2020),
(2, 'Hyundai', 'Solaris', 'C333CC77', 2019),
(3, 'Lada', 'Vesta', 'E444EE77', 2021),
(5, 'BMW', 'X5', 'K555KK77', 2017);

INSERT INTO mechanics (full_name, hourly_rate, is_active) VALUES
('Орлов Сергей', 1200.00, TRUE),
('Волков Игорь', 1000.00, TRUE),
('Лебедев Павел', 1500.00, FALSE);

INSERT INTO services (service_name, price) VALUES
('Замена масла', 1500.00),
('Замена тормозных колодок', 3500.00),
('Диагностика ходовой', 2000.00),
('Шиномонтаж', 2400.00),
('Замена свечи', 450.00),
('Покраска детали', 12000.00);

INSERT INTO orders (order_id, car_id, mechanic_id, created_at, total_amount, is_paid) VALUES
('d0000000-0000-0000-0000-000000000001', 1, 1, '2026-11-02 10:00:00', 5000.00, TRUE),
('d0000000-0000-0000-0000-000000000002', 2, 2, '2026-11-05 12:30:00', 2000.00, TRUE),
('d0000000-0000-0000-0000-000000000003', 3, 1, '2026-11-10 09:15:00', 3300.00, TRUE),
('d0000000-0000-0000-0000-000000000004', 4, 2, '2026-11-15 16:00:00', 2400.00, FALSE),
('d0000000-0000-0000-0000-000000000005', 1, 1, '2026-11-20 11:00:00', 1500.00, FALSE),
('d0000000-0000-0000-0000-000000000006', 3, 2, '2026-11-25 14:20:00', 5500.00, TRUE),
('d0000000-0000-0000-0000-000000000007', 2, 1, '2026-12-01 10:30:00', 1800.00, FALSE);

INSERT INTO order_services (order_id, service_id, quantity) VALUES
('d0000000-0000-0000-0000-000000000001', 1, 1),
('d0000000-0000-0000-0000-000000000001', 2, 1),
('d0000000-0000-0000-0000-000000000002', 3, 1),
('d0000000-0000-0000-0000-000000000003', 1, 1),
('d0000000-0000-0000-0000-000000000003', 5, 4),
('d0000000-0000-0000-0000-000000000004', 4, 1),
('d0000000-0000-0000-0000-000000000005', 1, 1),
('d0000000-0000-0000-0000-000000000006', 2, 1),
('d0000000-0000-0000-0000-000000000006', 3, 1),
('d0000000-0000-0000-0000-000000000007', 5, 4);