USE tempdb
GO

DROP DATABASE IF EXISTS BdLibrosCatolicos
GO

CREATE DATABASE BdLibrosCatolicos
GO

USE BdLibrosCatolicos
GO

CREATE TABLE Categorias(
	Id INT IDENTITY(1,1) NOT NULL,
	Nombre VARCHAR(200) NOT NULL,
	Activo BIT DEFAULT 1 NOT NULL,
	CONSTRAINT PK_Categorias PRIMARY KEY (Id)
)
GO

CREATE TABLE Elementos(
	Id INT IDENTITY(1,1) NOT NULL,
	Nombre VARCHAR(500) NOT NULL,
	Descripcion VARCHAR(1000) NOT NULL,
	CategoriaId INT NOT NULL,
	Activo BIT DEFAULT 1 NOT NULL,
	CONSTRAINT PK_Elementos PRIMARY KEY (Id),
	CONSTRAINT FK_Elementos_Categorias FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id)
)
GO

INSERT INTO Categorias (Nombre) VALUES
('Sagrada Escritura'),
('Espiritualidad'),
('Teología'),
('Santos y Beatos'),
('Doctrina Católica')
GO

INSERT INTO Elementos (Nombre, Descripcion, CategoriaId) VALUES
('La Biblia de Jerusalén', 'Traducción católica de la Biblia ampliamente utilizada en la liturgia y el estudio bíblico, con notas exegéticas detalladas.', 1),
('La Imitación de Cristo', 'Obra clásica de espiritualidad cristiana escrita por Tomás de Kempis, considerada uno de los libros más leídos del catolicismo.', 2),
('Suma Teológica', 'Obra cumbre de Santo Tomás de Aquino que presenta de forma sistemática la teología católica y la filosofía escolástica.', 3),
('Historia de un alma', 'Autobiografía de Santa Teresa de Lisieux, también conocida como la Pequeña Flor, que narra su camino de santidad y amor a Dios.', 4),
('El Catecismo de la Iglesia Católica', 'Documento oficial de la Iglesia Católica que expone de manera completa y sistemática la doctrina de la fe católica.', 5)
GO

SELECT * FROM Categorias
GO

SELECT e.*, c.Nombre AS NombreCategoria FROM Elementos e
INNER JOIN Categorias c ON e.CategoriaId = c.Id
GO
