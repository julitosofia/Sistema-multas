using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using SistemasMultasBE;

namespace SistemasMultasDAL
{
    public class MotivoDAL
    {
        private ConexionDAL conexion = new ConexionDAL();

        public int Insertar(MotivoBE m)
            => conexion.EjecutarNonQuery("SP_InsertarMotivo", new List<SqlParameter>
            {
                new SqlParameter("@IdMotivo",m.IdMotivo),
                new SqlParameter("@Descripcion",m.Descripcion),
                new SqlParameter("@Valor",m.Valor)
            });
        public int Modificar(MotivoBE m)
            => conexion.EjecutarNonQuery("SP_ModificarMotivo", new List<SqlParameter>
            {
                new SqlParameter("@IdMotivo",m.IdMotivo),
                new SqlParameter("@Descripcion", m.Descripcion),
                new SqlParameter("@Valor",m.Valor)
            });
        public int Eliminar(int id)
            => conexion.EjecutarNonQuery("SP_EliminarMotivo", new List<SqlParameter>
            {
                new SqlParameter("@IdMotivo",id)
            });
        public List<MotivoBE>ObtenerTodos()
        {
            var lista = new List<MotivoBE>();
            using(var reader = conexion.EjecutarReader("SP_ObtenerMotivo",null))
            {
                while(reader.Read())
                {
                    lista.Add(new MotivoBE
                    {
                        IdMotivo = reader.GetInt32(0),
                        Descripcion = reader.GetString(1),
                        Valor = reader.GetDecimal(2)
                    });
                }
            }
            return lista;
        }
    }
}