USE Multas
GO

CREATE PROCEDURE SP_ModificarMulta
	@IdMulta INT,
	@Descripcion NVARCHAR(50),
	@PrecioMulta DECIMAL(10,2)
AS
BEGIN
	UPDATE Multa
	SET Descripcion = @Descripcion,
		PrecioMulta = @PrecioMulta
	WHERE IdMulta = @IdMulta;
END
