using SistemasMultasDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SistemasMultasBE;

namespace SistemasMultasBLL
{
    public class MultaBLL
    {
        private MultaDAL dal = new MultaDAL();

        public void Registrar(MultaBE m)
        {
            if (m.IdMulta <= 0)
                throw new ArgumentException("Error.");
            if (string.IsNullOrWhiteSpace(m.Descripcion))
                throw new ArgumentException("No puede estar vacio.");
            dal.Insertar(m);
        }
        public void Modificar(MultaBE m)
        {
            if (m.IdMulta <= 0)
                throw new ArgumentException("Error");
            dal.Modificar(m);   
        }
        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Error.");
            dal.Eliminar(id);
        }
        public List<MultaBE> ObtenerTodos() => dal.ObtenerTodos();
    }
}