USE Multas
GO

CREATE PROCEDURE SP_EliminarMulta
	@IdMulta INT
AS
BEGIN
	DELETE FROM Multa
	WHERE IdMulta = @IdMulta;
END
