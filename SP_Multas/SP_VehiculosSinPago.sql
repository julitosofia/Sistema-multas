USE Multas
GO

CREATE PROCEDURE SP_VehiculosSinPago
AS
BEGIN
	SELECT v.NroVehiculo, v.NombreConductor, v.TipoVehiculo, v.Patente
	FROM Vehiculo v
	WHERE v.NroVehiculo NOT IN (
		SELECT DISTINCT NroVehiculo FROM Pago WHERE NroVehiculo IS NOT NULL
	);
END
