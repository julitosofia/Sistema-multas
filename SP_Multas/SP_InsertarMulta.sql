USE Multas
GO

CREATE PROCEDURE SP_InsertarMulta
	@IdMulta int,
	@Descripcion NVARCHAR(50),
	@PrecioMulta DECIMAL(10,2)
AS
BEGIN
	INSERT INTO Multa (IdMulta, Descripcion, PrecioMulta)
	VALUES (@IdMulta, @Descripcion, @PrecioMulta);
END
