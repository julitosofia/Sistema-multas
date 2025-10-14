using SistemasMultasBE;
using SistemasMultasDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SistemasMultasBLL
{
    public class PagoBLL
    {
        private PagoDAL dal = new PagoDAL();

        public void Registrar(PagoBE p)
        {
            dal.Insertar(p);
        }
        public void Modificar(PagoBE p)
        {
            dal.Modificar(p);
        }
        public void Eliminar(int id)
        {
            dal.Eliminar(id);
        }
        public List<PagoBE> ObtenerTodos() => dal.ObtenerTodos();
        public decimal ObtenerTotalRecaudado() => dal.ObtenerTotalRecaudado();
        public int ObtenerCantidadVehiculosQuePagaron() => dal.ObtenerCantidadVehiculosQuePagaron();
        public decimal ObtenerPromedioRecaudado() => dal.ObtenerPromedioRecaudado();
    }
}