USE Multas
GO

CREATE PROCEDURE SP_ObtenerMultas
AS
BEGIN
	SELECT IdMotivo, Descripcion, Valor
	FROM Motivo
	ORDER BY Descripcion;
END
