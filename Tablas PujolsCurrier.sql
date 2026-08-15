CREATE DATABASE CourrierPujols;
GO
USE CourrierPujols;

CREATE TABLE cliente (
ClienteId int PRIMARY KEY IDENTITY(1,1),
nombre varchar (50) not null, 
Edad int null,
Cedula varchar(25),
Direccion varchar(50) not null, 
Correo varchar (50),
telefono varchar(20) null, 
Clave varchar(35)
);

CREATE TABLE EMPLEADOS (
EmpleadoId int PRIMARY KEY IDENTITY (1,1),
Nombre VARCHAR(20) NULL,
Apellido VARCHAR(20) NULL,
Direccion VARCHAR(30) NULL,
Cedula VARCHAR(25) NULL,
Telefono VARCHAR(20) NULL,
Tipo VARCHAR(20) NULL,
Edad INT NULL,
Correo VARCHAR(30) NOT NULL,
Clave VARCHAR(20) NOT NULL,
Sucursal   VARCHAR(50) NULL
);

CREATE TABLE Sucursal (
SucursalId int PRIMARY KEY IDENTITY(1,1),
GerenteId int,
nombre varchar (50) not null, 
Direccion varchar(50) not null, 
telefono varchar(20) null, 
);

ALTER TABLE Sucursal 
ADD constraint FK_SucursalGerenteId
Foreign Key (GerenteId) REFERENCES Gerente(GerenteID)

CREATE TABLE Paquetes (
PaqueteId int primary key identity(1,1),
Peso float, 
DireccionOrigen varchar(50),
DireccionDestino varchar(50),
Descripcion varchar(80),
MensajeroId int,
Estado varchar(30)
);

ALTER TABLE Paquetes 
ADD constraint FK_MensajeroPaquetes
FOREIGN KEY (MensajeroId) REFERENCES Mensajero(MensajeroId)

CREATE TABLE Operador (
OperadorId int Primary key identity (1,1),
Nombre varchar (20),
Apellido varchar (20),
Direccion varchar (50),
cedula varchar (25),
Telefono varchar (25),
Tipo varchar (25),
Edad int,
correo varchar(50),
clave varchar (30),
SucursalId int,
FOREIGN KEY (SucursalId) REFERENCES Sucursal(SucursalId)
);

CREATE TABLE Gerente (
GerenteId int Primary key identity (1,1),
Nombre varchar (20),
Apellido varchar (20),
Direccion varchar (50),
cedula varchar (25),
Telefono varchar (25),
Tipo varchar (25),
Edad int,
correo varchar(50),
clave varchar (30),
SucursalId int,
FOREIGN KEY (SucursalId) REFERENCES Sucursal(SucursalId)
);


CREATE TABLE Factura(
FacturaId int Primary Key identity(1,1),
ClienteId int, 
Fecha datetime, 
Monto float, 
Estado varchar (30),
Concepto varchar(50),
FOREIGN KEY (ClienteId) REFERENCES cliente(ClienteId)
);

CREATE TABLE Mensajero (
MensajeroId int primary key identity (1,1),
Vehiculo varchar (50),
Nombre varchar (20),
Apellido varchar (20),
Direccion varchar (50),
cedula varchar (25),
Telefono varchar (25),
Tipo varchar (25),
Edad int,
correo varchar(50),
clave varchar (30),
SucursalId int
FOREIGN KEY (SucursalId) REFERENCES Sucursal(SucursalId)
);

CREATE TABLE RECLAMACIONES(
ReclamacionId int Primary Key identity(1,1),
ClienteId int, 
Fecha datetime,
ClienteNombre varchar(30),
PaqueteId int, 
Descripcion varchar (50),
Estado Nchar(30)
FOREIGN KEY (ClienteId) REFERENCES Cliente(ClienteId),
FOREIGN KEY (PaqueteId) REFERENCES Paquetes(PaqueteId)
);

Insert into Gerente (Nombre, Apellido, Direccion, cedula, correo, Telefono, clave, SucursalId)
Values ('juan','s','C/ Jose Fco. Subero #17', '8569842555', 'gerente1@gmail.com','829-874-5147','123456',1 )