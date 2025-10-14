USE Multas
GO

CREATE PROCEDURE SP_InsertarMotivo
	@IdMotivo INT,
	@Descripcion NVARCHAR(50),
	@Valor DECIMAL(10,2)
AS
BEGIN
	INSERT INTO Motivo(IdMotivo, Descripcion, Valor)
	VALUES (@IdMotivo, @Descripcion, @Valor);
END
