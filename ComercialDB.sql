IF DB_ID('ComercialDB') IS NULL
    CREATE DATABASE ComercialDB;
GO
USE ComercialDB;
GO

CREATE TABLE Categorias (
    IdCategoria     INT IDENTITY(1,1) PRIMARY KEY,
    NombreCategoria VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Productos (
    IdProducto     INT IDENTITY(1,1) PRIMARY KEY,
    NombreProducto VARCHAR(100) NOT NULL UNIQUE,
    Descripcion    VARCHAR(MAX) NULL,
    Precio         DECIMAL(10,2) NOT NULL CHECK (Precio >= 0),
    Stock          INT NOT NULL DEFAULT 0 CHECK (Stock >= 0),
    IdCategoria    INT NOT NULL,
    CONSTRAINT FK_Productos_Categorias FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria)
);

CREATE TABLE Clientes (
    IdCliente     INT IDENTITY(1,1) PRIMARY KEY,
    NombreCliente VARCHAR(100) NOT NULL,
    DUI           VARCHAR(10) NOT NULL UNIQUE,
    Telefono      VARCHAR(15) NULL,
    Direccion     VARCHAR(200) NULL
);

CREATE TABLE Ventas (
    IdVenta    INT IDENTITY(1,1) PRIMARY KEY,
    FechaVenta DATETIME NOT NULL DEFAULT GETDATE(),
    IdCliente  INT NOT NULL,
    Total      DECIMAL(12,2) NOT NULL DEFAULT 0,
    CONSTRAINT FK_Ventas_Clientes FOREIGN KEY (IdCliente) REFERENCES Clientes(IdCliente)
);

CREATE TABLE Detalle_Venta (
    IdDetalle      INT IDENTITY(1,1) PRIMARY KEY,
    IdVenta        INT NOT NULL,
    IdProducto     INT NOT NULL,
    Cantidad       INT NOT NULL CHECK (Cantidad > 0),
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    Subtotal       DECIMAL(12,2) NOT NULL,
    CONSTRAINT FK_Detalle_Ventas    FOREIGN KEY (IdVenta)    REFERENCES Ventas(IdVenta) ON DELETE CASCADE,
    CONSTRAINT FK_Detalle_Productos FOREIGN KEY (IdProducto) REFERENCES Productos(IdProducto)
);
GO

INSERT INTO Categorias (NombreCategoria) VALUES
('Teléfonos Móviles'), ('Computadoras Portátiles'), ('Accesorios'), ('Baterías Externas');

INSERT INTO Productos (NombreProducto, Descripcion, Precio, Stock, IdCategoria) VALUES
('iPhone 16',         'Smartphone Apple',         1200.00, 10, 1),
('Samsung Galaxy S24','Smartphone Samsung',        900.00,  8, 1),
('Asus Zenbook 14',   'Laptop ultradelgada',      1100.00,  5, 2),
('Mouse inalámbrico', 'Mouse óptico USB',           15.00, 40, 3),
('Power Bank 20000',  'Batería externa 20000mAh',   30.00,  3, 4);

INSERT INTO Clientes (NombreCliente, DUI, Telefono, Direccion) VALUES
('Ana Martínez', '01234567-8', '7000-1111', 'San Salvador'),
('Carlos López', '98765432-1', '7000-2222', 'Santa Tecla');
GO
