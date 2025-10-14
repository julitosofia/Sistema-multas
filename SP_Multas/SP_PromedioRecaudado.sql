USE Multas
GO

CREATE PROCEDURE SP_PromedioRecaudado
AS
BEGIN
	SELECT AVG(PrecioMulta) AS PromedioRecaudado
	FROM Multa;
END
