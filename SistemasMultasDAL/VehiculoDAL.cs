using SistemasMultasBE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace SistemasMultasDAL
{
    public class VehiculoDAL
    {
        private ConexionDAL conexion = new ConexionDAL();

        public int Insertar(VehiculoBE v)
            => conexion.EjecutarNonQuery("SP_InsertarVehiculo", new List<SqlParameter>
            {
                new SqlParameter("@NroVehiculo", v.NroVehiculo),
                new SqlParameter("@NombreConductor",v.NombreConductor),
                new SqlParameter("@TipoVehiculo",v.TipoVehiculo),
                new SqlParameter("@Patente",v.Patente)
            });
        public int Modificar(VehiculoBE v)
            => conexion.EjecutarNonQuery("SP_ModificarVehiculo", new List<SqlParameter>
            {
                new SqlParameter("@NroVehiculo", v.NroVehiculo),
                new SqlParameter("@NombreConductor",v.NombreConductor),
                new SqlParameter("@TipoVehiculo",v.TipoVehiculo),
                new SqlParameter("@Patente",v.Patente)
            });

        public int Eliminar(int id)
            => conexion.EjecutarNonQuery("SP_EliminarVehiculo", new List<SqlParameter>
            {
                new SqlParameter("NroVehiculo",id)
            });
        public List<VehiculoBE>ObtenerTodos()
        {
            var lista = new List<VehiculoBE>();
            using(var reader = conexion.EjecutarReader("SP_ObtenerVehiculo",null))
            {
                while(reader.Read())
                {
                    lista.Add(new VehiculoBE
                    {
                        NroVehiculo = reader.GetInt32(0),
                        NombreConductor = reader.GetString(1),
                        TipoVehiculo = reader.GetString(2),
                        Patente = reader.GetInt32(3)
                    });
                }
            }
            return lista;
        }

        public List<VehiculoBE> ObtenerVehiculosSinPago()
        {
            var lista = new List<VehiculoBE>();
            using(var reader = conexion.EjecutarReader("SP_VehiculosSinPago",null))
            {
                while(reader.Read())
                {
                    lista.Add(new VehiculoBE
                    {
                        NroVehiculo = reader.GetInt32(0),
                        NombreConductor = reader.GetString(1),
                        TipoVehiculo = reader.GetString(2),
                        Patente = reader.GetInt32(3)
                    });
                }
            }
            return lista;
        }
    }
}