USE Multas
GO

CREATE PROCEDURE SP_ModificarVehiculo
	@NroVehiculo INT,
	@NombreConductor NVARCHAR(50),
	@TipoVehiculo NVARCHAR(50),
	@Patente INT
AS
BEGIN
	UPDATE Vehiculo
	SET NombreConductor = @NombreConductor,
		TipoVehiculo = @TipoVehiculo,
		Patente = @Patente
	WHERE NroVehiculo = @NroVehiculo;
END
