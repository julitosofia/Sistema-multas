USE Multas
go

CREATE PROCEDURE SP_EliminarVehiculo
	@NroVehiculo INT
AS
BEGIN
	DELETE FROM Vehiculo
	WHERE NroVehiculo = @NroVehiculo;
END
