using SistemasMultasBE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace SistemasMultasDAL
{
    public class MultaDAL
    {
        private ConexionDAL conexion = new ConexionDAL();

        public int Insertar(MultaBE m)
            => conexion.EjecutarNonQuery("SP_InsertarMulta", new List<SqlParameter>
            {
                new SqlParameter("@IdMulta",m.IdMulta),
                new SqlParameter("@Descripcion",m.Descripcion),
                new SqlParameter("@PrecioMulta",m.PrecioMulta)
            });
        public int Modificar(MultaBE m)
            => conexion.EjecutarNonQuery("SP_ModificarMulta", new List<SqlParameter>
            {
                new SqlParameter("@IdMulta",m.IdMulta),
                new SqlParameter("@Descripcion",m.Descripcion),
                new SqlParameter("@PrecioMulta",m.PrecioMulta)
            });
        public int Eliminar(int id)
            => conexion.EjecutarNonQuery("SP_EliminarMulta", new List<SqlParameter>
            {
                new SqlParameter("@IdMulta",id)
            });
        public List<MultaBE>ObtenerTodos()
        {
            var lista = new List<MultaBE>();
            using(var reader = conexion.EjecutarReader("SP_ObtenerMulta",null))
            {
                while(reader.Read())
                {
                    lista.Add(new MultaBE
                    {
                        IdMulta = reader.GetInt32(0),
                        Descripcion = reader.GetString(1),
                        PrecioMulta = reader.GetDecimal(2)
                    });
                }
            }
            return lista;
        }
    }
}