USE Multas
GO

CREATE PROCEDURE SP_EliminarMotivo
	@IdMotivo INT
AS
BEGIN
	DELETE FROM Motivo
	WHERE IdMotivo = @IdMotivo;
END
