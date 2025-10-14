USE Multas
GO

CREATE PROCEDURE SP_InsertarPago
	@NroPago INT,
	@NroVehiculo INT,
	@TipoVehiculo NVARCHAR(50),
	@IdMotivo INT,
	@IdMulta INT
AS
BEGIN
	INSERT INTO Pago(NroPago, NroVehiculo, TipoVehiculo, IdMotivo, IdMulta)
	VALUES (@NroPago, @NroVehiculo, @TipoVehiculo, @IdMotivo, @IdMulta);
END
