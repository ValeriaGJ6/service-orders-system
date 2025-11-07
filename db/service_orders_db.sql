-- ==========================================
-- DATABASE: Service Orders Management System
-- NAME: service_orders_db
-- CREATED BY: Valeria Guerrero
-- CREATION DATE: 2025-11-07
-- ==========================================

-- Drop the database if it exists
DROP DATABASE IF EXISTS service_orders_db;

-- Create the database
CREATE DATABASE service_orders_db WITH 
	--OWNER = <current_user>
    ENCODING = 'UTF8'
    CONNECTION LIMIT = -1;

DROP TABLE IF EXISTS service_orders CASCADE;
DROP TABLE IF EXISTS technicians CASCADE;
DROP TABLE IF EXISTS clients CASCADE;
DROP TABLE IF EXISTS users CASCADE;

-- USERS
CREATE TABLE users (
    id INT GENERATED ALWAYS AS IDENTITY (START WITH 1 INCREMENT BY 1) PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    full_name VARCHAR(100) NOT NULL,
    is_active BOOLEAN DEFAULT TRUE
);

INSERT INTO users (username, password_hash, full_name, is_active)
VALUES ('admin', '$2a$11$cC5.gTHxzMWXvtq94Oj73e4CTsmrNn4cOVOMB.T4KuGU3LuhQ5yky', 'Administrator', true);

-- CLIENTS
CREATE TABLE clients (
    id INT GENERATED ALWAYS AS IDENTITY (START WITH 1 INCREMENT BY 1) PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    document_number VARCHAR(50) UNIQUE NOT NULL,
    address VARCHAR(200) NOT NULL,
    phone VARCHAR(30) NOT NULL
);

INSERT INTO clients (full_name, document_number, address, phone) VALUES
('Juan López', '12345678', 'Calle 45 #10-22, Bogotá', '3001112233'),
('Sofía Fernández', '87654321', 'Carrera 12 #80-15, Medellín', '3102223344'),
('Andrés Castillo', '45678912', 'Avenida 3 #25-60, Cali', '3123334455'),
('Valentina Ortiz', '78912345', 'Calle 100 #15-30, Barranquilla', '3134445566'),
('Camilo García', '23456789', 'Carrera 7 #45-90, Bucaramanga', '3145556677');


-- TECHNICIANS
CREATE TABLE technicians (
    id INT GENERATED ALWAYS AS IDENTITY (START WITH 1 INCREMENT BY 1) PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    phone VARCHAR(30) NOT NULL,
    specialty VARCHAR(50) NOT NULL
);

INSERT INTO technicians (full_name, phone, specialty) VALUES
('Carlos Pérez', '3001234567', 'Electricista'),
('María Gómez', '3119876543', 'Plomería'),
('Luis Rodríguez', '3204567890', 'Carpintería'),
('Ana Martínez', '3102223344', 'Pintura'),
('Jorge Ramírez', '3009988776', 'Mecánica'),
('Lucía Torres', '3124455667', 'Refrigeración'),
('Andrés Morales', '3145566778', 'Gas y Calefacción'),
('Paola Díaz', '3156677889', 'Electricista'),
('Felipe Rojas', '3167788990', 'Cerrajería'),
('Camila Herrera', '3178899001', 'Jardinería');


-- SERVICE ORDERS
CREATE TABLE service_orders (
    id INT GENERATED ALWAYS AS IDENTITY (START WITH 1 INCREMENT BY 1) PRIMARY KEY,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT NOW() NOT NULL,
    status INT NOT NULL, -- 1=Pending, 2=InProgress, 3=Completed
    description TEXT,
    technician_id INT NOT NULL,
    client_id INT NOT NULL,
    CONSTRAINT fk_service_orders_technician FOREIGN KEY (technician_id) REFERENCES technicians (id) ON DELETE RESTRICT,
    CONSTRAINT fk_service_orders_client FOREIGN KEY (client_id) REFERENCES clients (id) ON DELETE RESTRICT
);

INSERT INTO service_orders (created_at, status, description, technician_id, client_id) VALUES
('2025-11-05 09:30:00', 1, 'Instalación de luces LED en la sala principal.', 1, 1),
('2025-11-04 14:00:00', 2, 'Reparación de tubería rota en el baño.', 2, 2),
('2025-11-03 10:45:00', 3, 'Mantenimiento de aire acondicionado.', 6, 3);

-- INDEXES for common filters and joins
CREATE INDEX idx_service_orders_status ON service_orders (status);
CREATE INDEX idx_service_orders_created_at ON service_orders (created_at);
CREATE INDEX idx_service_orders_technician_id ON service_orders (technician_id);
CREATE INDEX idx_service_orders_client_id ON service_orders (client_id);
