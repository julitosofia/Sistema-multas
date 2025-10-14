USE Multas
go

CREATE PROCEDURE SP_TotalRecaudado
AS
BEGIN
	SELECT SUM(PrecioMulta) AS TotalRecaudado
	FROM Multa;
END
