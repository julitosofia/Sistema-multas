USE Multas
GO

CREATE PROCEDURE SP_ObtenerVehiculo
AS
BEGIN
	SELECT NroVehiculo, NombreConductor, TipoVehiculo, Patente
	FROM Vehiculo
	ORDER BY NombreConductor;
END
