using SistemasMultasBE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace SistemasMultasDAL
{
    public class PagoDAL
    {
        private ConexionDAL conexion = new ConexionDAL();

        public int Insertar(PagoBE p)
            => conexion.EjecutarNonQuery("SP_InsertarPago", new List<SqlParameter>
            {
                new SqlParameter("@NroPago",p.NroPago),
                new SqlParameter("@NroVehiculo",p.Vehiculo.NroVehiculo),
                new SqlParameter("@TipoVehiculo",p.TipoVehiculo),
                new SqlParameter("@IdMotivo",p.Motivo.IdMotivo),
                new SqlParameter("@IdMulta",p.Multa.IdMulta)
            });
        public int Modificar(PagoBE p)
            => conexion.EjecutarNonQuery("SP_ModificarPago", new List<SqlParameter>
            {
                new SqlParameter("@NroPago",p.NroPago),
                new SqlParameter("@NroVehiculo",p.Vehiculo.NroVehiculo),
                new SqlParameter("@TipoVehiculo",p.TipoVehiculo),
                new SqlParameter("@IdMotivo",p.Motivo.IdMotivo),
                new SqlParameter("@IdMulta",p.Multa.IdMulta)
            });
        public int Eliminar(int id)
            => conexion.EjecutarNonQuery("SP_EliminarPago", new List<SqlParameter>
            {
                new SqlParameter("@NroPago",id)
            });
        public List<PagoBE>ObtenerTodos()
        {
            var lista = new List<PagoBE>();
            using(var reader = conexion.EjecutarReader("SP_ObtenerPago",null))
            {
                while(reader.Read())
                {
                    lista.Add(new PagoBE
                    {
                        NroPago = reader.GetInt32(0),
                        Vehiculo = new VehiculoBE { NroVehiculo = reader.GetInt32(1) },
                        TipoVehiculo = reader.GetString(2),
                        Motivo = new MotivoBE { IdMotivo = reader.GetInt32(3) },
                        Multa = new MultaBE { IdMulta = reader.GetInt32(4) },
                    });
                }
            }
            return lista;
        }

        public decimal ObtenerTotalRecaudado()
        {
            var resultado = conexion.EjecutarScalar("SP_TotalRecaudado", null);
            return resultado != null ? Convert.ToDecimal(resultado) : 0;
        }

        public int ObtenerCantidadVehiculosQuePagaron()
        {
            var resultado = conexion.EjecutarScalar("SP_CantidadVehiculosQuePagaron",null);
            return resultado != null ?  Convert.ToInt32(resultado) : 0;
        }
        public decimal ObtenerPromedioRecaudado()
        {
            var resultado = conexion.EjecutarScalar("SP_PromedioRecaudado", null);
            return resultado != null ? Convert.ToInt32(resultado) : 0;
        }

    }
}