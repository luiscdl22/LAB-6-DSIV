create database Libreria;

--CREACION DE LA TABLA
create table Libros(
Id int primary key identity (1,1),
Titulo varchar (100) not null,
Autor varchar(50) not null,
GeneroLiterario VARCHAR (20) check (GeneroLiterario in ('Novelas', 'Terror', 'Fantasia', 'Historia', 'Poemas')),
CantidadDisponible int not null default 0);

--INSERTAR VALORES EN LA TABLA
INSERT INTO Libros (Titulo, Autor, GeneroLiterario, CantidadDisponible) 
VALUES ('Cien años de soledad', 'Gabriel Garcia Marquez', 'Novelas', 5);

INSERT INTO Libros (Titulo, Autor, GeneroLiterario, CantidadDisponible) 
VALUES ('El resplandor', 'Stephen King', 'Terror', 3);

INSERT INTO Libros (Titulo, Autor, GeneroLiterario, CantidadDisponible) 
VALUES ('El Senor de los Anillos', 'J.R.R. Tolkien', 'Fantasia', 8);

INSERT INTO Libros (Titulo, Autor, GeneroLiterario, CantidadDisponible) 
VALUES ('Sapiens', 'Yuval Noah Harari', 'Historia', 4);

INSERT INTO Libros (Titulo, Autor, GeneroLiterario, CantidadDisponible) 
VALUES ('Veinte poemas de amor', 'Pablo Neruda', 'Poemas', 6);

--Verificar que se ingresaron los datos
SELECT * FROM Libros;