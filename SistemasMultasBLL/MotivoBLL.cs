using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SistemasMultasBE;
using SistemasMultasDAL;

namespace SistemasMultasBLL
{
    public class MotivoBLL
    {
        private MotivoDAL dal = new MotivoDAL();

        public void Registrar(MotivoBE m)
        {
            if (m.IdMotivo <= 0)
                throw new ArgumentException("ID invalido.");
            if (string.IsNullOrWhiteSpace(m.Descripcion))
                throw new ArgumentException("No puede estar vacia.");
            dal.Insertar(m);
        }
        public void Modificar(MotivoBE m)
        {
            if (m.IdMotivo <= 0)
                throw new ArgumentException("ID INVALIDO.");
            dal.Modificar(m);
        }
        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Error.");
            dal.Eliminar(id);
        }
        public List<MotivoBE> ObtenerTodos() => dal.ObtenerTodos();
    }
}