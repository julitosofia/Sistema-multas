USE Multas
GO

CREATE PROCEDURE SP_InsertarVehiculo
	@NroVehiculo INT,
	@NombreConductor NVARCHAR(50),
	@TipoVehiculo NVARCHAR(50),
	@Patente INT
AS
BEGIN
	INSERT INTO Vehiculo(NroVehiculo, NombreConductor, TipoVehiculo, Patente)
	VALUES (@NroVehiculo, @NombreConductor, @TipoVehiculo, @Patente);
end
