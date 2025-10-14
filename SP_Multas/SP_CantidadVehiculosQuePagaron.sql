USE Multas
GO

CREATE PROCEDURE SP_CantidadVehiculosQuePagaron
AS
BEGIN
	SELECT COUNT(DISTINCT NroVehiculo) AS CantidadPagadores
	FROM Pago
	WHERE NroVehiculo IS NOT NULL;
END
