USE Multas
GO

CREATE PROCEDURE SP_ObtenerPago
AS
BEGIN
	SELECT c.NroPago,
		   b.NroVehiculo AS Vehiculo,
		   c.TipoVehiculo,
		   e.IdMotivo AS Motivo,
		   a.IdMulta AS Multa
	FROM Pago c
	INNER JOIN Vehiculo b ON c.NroVehiculo = b.NroVehiculo
	INNER JOIN Motivo e ON c.IdMotivo = e.IdMotivo
	INNER JOIN Multa a ON c.IdMulta = a.IdMulta
	ORDER BY c.TipoVehiculo DESC;
END
