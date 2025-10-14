USE Multas
GO

CREATE PROCEDURE SP_ModificarMotivo
	@IdMotivo INT,
	@Descripcion NVARCHAR(50),
	@Valor DECIMAL(10,2)
AS
BEGIN
	UPDATE Motivo
	SET Descripcion = @Descripcion,
		Valor = @Valor
	WHERE IdMotivo = @IdMotivo;
END
