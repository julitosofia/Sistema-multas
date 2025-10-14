USE Multas
GO

CREATE PROCEDURE SP_EliminarPago
	@NroPago INT
AS
BEGIN
	DELETE FROM Pago
	WHERE NroPago = @NroPago;
END
