CREATE DATABASE BD_CURI;
GO

USE BD_CURI;
GO

CREATE TABLE Categoria (
    IdCategoria INT IDENTITY(1000,1) PRIMARY KEY,
    Nombre NVARCHAR(120) NOT NULL,
    Descripcion NVARCHAR(250) NOT NULL
);
GO

CREATE TABLE Producto (
    IdProducto INT IDENTITY(1000,1) PRIMARY KEY,
    Nombre NVARCHAR(120) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL,
    IdCategoria INT NOT NULL,
    CONSTRAINT FK_Producto_Categoria
        FOREIGN KEY (IdCategoria)
        REFERENCES Categoria(IdCategoria)
);
GO

INSERT INTO Categoria (Nombre, Descripcion)
VALUES 
('Electrónica', 'Productos electrónicos y tecnológicos'),
('Ropa', 'Prendas de vestir para toda la familia'),
('Hogar', 'Artículos para el hogar');

INSERT INTO Producto (Nombre, Precio, Stock, IdCategoria)
VALUES
('Televisor 50 pulgadas', 8500.50, 10, 1000),
('Camisa manga larga', 450.00, 25, 1001),
('Licuadora', 1200.99, 15, 1002);

-- Procedimientos Almacenados
CREATE PROCEDURE sp_ListarProductosPaginado
    @page INT = 1,
    @pageSize INT = 6
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @offset INT = (@page - 1) * @pageSize;
    DECLARE @totalRegistros INT;
    
    SELECT @totalRegistros = COUNT(*) FROM Producto;
    
    SELECT 
        p.IdProducto,
        p.Nombre,
        p.Precio,
        p.Stock,
        p.IdCategoria,
        c.Nombre AS NombreCategoria,
        @totalRegistros AS TotalRegistros
    FROM Producto p
    INNER JOIN Categoria c ON p.idcategoria = c.idcategoria
    ORDER BY p.idproducto DESC
    OFFSET @offset ROWS
    FETCH NEXT @pageSize ROWS ONLY;
END
GO

-- Agregar Producto
Create Procedure sp_AgregarProducto
    @nombre nvarchar(120),
    @precio decimal(10,2),
    @stock int,
    @idcategoria int
As
Begin
    Set NoCount On;

    Begin Try
        Insert Into Producto (Nombre, Precio, Stock, IdCategoria)
        Values (@nombre, @precio, @stock, @idcategoria);

        Select 
            'OK' As Resultado,
            'Producto agregado correctamente' As Mensaje;
    End Try
    Begin Catch
        Select 
            'ERROR' As Resultado,
            Error_Message() As Mensaje;
    End Catch
End
Go

--Actualizar producto
Create Procedure sp_ActualizarProducto
    @idproducto int,
    @nombre nvarchar(120),
    @precio decimal(10,2),
    @stock int,
    @idcategoria int
As
Begin
    Set NoCount On;

    Begin Try
        Update Producto
        Set Nombre = @nombre,
            Precio = @precio,
            Stock = @stock,
            IdCategoria = @idcategoria
        Where IdProducto = @idproducto;

        If @@RowCount > 0
            Select 
                'OK' As Resultado,
                'Producto actualizado correctamente' As Mensaje;
        Else
            Select 
                'ERROR' As Resultado,
                'No se encontró el producto' As Mensaje;
    End Try
    Begin Catch
        Select 
            'ERROR' As Resultado,
            Error_Message() As Mensaje;
    End Catch
End
Go

-- Obtener Producto por id
Create Procedure sp_ObtenerProductoPorId
    @idproducto int
As
Begin
    Set NoCount On;

    Select
        p.IdProducto,
        p.Nombre,
        p.Precio,
        p.Stock,
        p.IdCategoria,
        c.Nombre As NomCat,
        c.Descripcion As DescCat
    From Producto p
    Inner Join Categoria c On p.IdCategoria = c.IdCategoria
    Where p.IdProducto = @idproducto;
End
Go

-- Eliminar Producto
Create Procedure sp_EliminarProducto
    @idproducto int
As
Begin
    Set NoCount On;

    Begin Try
        Delete From Producto
        Where IdProducto = @idproducto;

        If @@RowCount > 0
            Select 
                'OK' As Resultado,
                'Producto eliminado correctamente' As Mensaje;
        Else
            Select 
                'ERROR' As Resultado,
                'No se encontró el producto' As Mensaje;
    End Try
    Begin Catch
        Select 
            'ERROR' As Resultado,
            Error_Message() As Mensaje;
    End Catch
End
Go

-- Listar Categoria
CREATE PROCEDURE sp_ListarCategorias
AS
BEGIN
    SELECT IdCategoria, Nombre, Descripcion
    FROM Categoria
    ORDER BY Nombre;
END
GO

