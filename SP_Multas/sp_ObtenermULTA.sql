USE Multas
GO

CREATE PROCEDURE SP_ObtenerMulta
AS
BEGIN
	SELECT IdMulta, Descripcion, PrecioMulta
	FROM Multa
	ORDER BY Descripcion;
END
