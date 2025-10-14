using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SistemasMultasBE
{
    public class PagoBE
    {
        public int NroPago { get; set; }
        public VehiculoBE Vehiculo {  get; set; }
        public string TipoVehiculo { get; set; }
        public MotivoBE Motivo { get; set; }
        public MultaBE Multa { get; set; }
    }
}