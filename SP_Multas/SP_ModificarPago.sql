USE Multas
GO

CREATE PROCEDURE SP_ModificarPago
	@NroPago int,
	@NroVehiculo INT,
	@TipoVehiculo NVARCHAR(50),
	@IdMotivo INT,
	@IdMulta INT
AS
BEGIN
	UPDATE Pago
	SET NroVehiculo = @NroVehiculo,
		TipoVehiculo = @TipoVehiculo,
		IdMotivo = @IdMotivo,
		IdMulta = @IdMulta
	WHERE NroPago = @NroPago;
END
