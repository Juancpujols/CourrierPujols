SELECT * FROM cliente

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
FOREIGN KEY (ClienteId) REFERENCES Cliente(ClienteId)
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