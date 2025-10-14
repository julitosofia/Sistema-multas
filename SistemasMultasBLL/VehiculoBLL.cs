using SistemasMultasDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SistemasMultasBE;

namespace SistemasMultasBLL
{
    public class VehiculoBLL
    {
        private VehiculoDAL dal = new VehiculoDAL();

        public void Registrar(VehiculoBE v)
        {
            if (v.NroVehiculo <= 0)
                throw new ArgumentException("Error.");
            if (string.IsNullOrWhiteSpace(v.NombreConductor))
                throw new ArgumentException("Error");
            dal.Insertar(v);
        }
        public void Modificar(VehiculoBE v)
        {
            if (v.NroVehiculo <= 0)
                throw new ArgumentException("Error.");
            dal.Modificar(v);
        }
        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Error.");
            dal.Eliminar(id);
        }
        public List<VehiculoBE>ObtenerTodos()=>dal.ObtenerTodos();
        public List<VehiculoBE> ObtenerVehiculosSinPago() => dal.ObtenerVehiculosSinPago();
    }
}