USE Multas
GO

CREATE TABLE Pago (
	NroPago INT PRIMARY KEY NOT NULL,
	NroVehiculo INT,
	TipoVehiculo INT,
	IdMotivo INT,
	IdMulta INT
	FOREIGN KEY (NroVehiculo) REFERENCES Vehiculo(NroVehiculo),
	FOREIGN KEY (IdMotivo) REFERENCES Motivo(IdMotivo),
	FOREIGN KEY (IdMulta) REFERENCES Multa(IdMulta)
);
