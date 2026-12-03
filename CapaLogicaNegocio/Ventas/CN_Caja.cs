using System;
using System.Data;
using CapaAccesoDatos.Ventas;
using CapaComun;

namespace CapaLogicaNegocio.Ventas
{
    /// <summary>Apertura y cierre de caja, y los datos que se ven mientras esta abierta.</summary>
    public class CN_Caja
    {
        private readonly CD_Caja datos = new CD_Caja();

        // Coordina la operación Abierta y procesa los parámetros recibidos para los componentes de la aplicación.
        public DataRow Abierta()
        {
            return datos.Abierta();
        }

        // Coordina la operación Abrir y procesa los parámetros recibidos para los componentes de la aplicación.
        public int Abrir(decimal montoInicial)
        {
            if (montoInicial < 0)
            {
                throw new InvalidOperationException(Idioma.Texto("Msg_MontoInvalido"));
            }
            if (datos.Abierta() != null)
            {
                throw new InvalidOperationException(Idioma.Texto("Msg_CajaYaAbierta"));
            }
            try
            {
                return datos.Abrir(montoInicial, UserCache.IdUsuario);
            }
            catch (System.Data.SqlClient.SqlException)
            {
                // Dos personas abrieron a la vez: el indice unico de la base deja pasar solo a una.
                throw new InvalidOperationException(Idioma.Texto("Msg_CajaYaAbierta"));
            }
        }

        /// <summary>Efectivo que deberia haber en la caja: monto inicial + lo cobrado en efectivo.</summary>
        public decimal EfectivoEsperado(int idCaja, decimal montoInicial)
        {
            return montoInicial + datos.CobradoEnEfectivo(idCaja);
        }

        // Coordina la operación Cerrar y procesa los parámetros recibidos para los componentes de la aplicación.
        public void Cerrar(int idCaja, decimal montoContado, string observaciones)
        {
            if (montoContado < 0)
            {
                throw new InvalidOperationException(Idioma.Texto("Msg_MontoInvalido"));
            }
            datos.Cerrar(idCaja, montoContado, observaciones, UserCache.IdUsuario);
        }

        // Coordina la operación CobrosPorFormaPago y procesa los parámetros recibidos para los componentes de la aplicación.
        public DataTable CobrosPorFormaPago(int idCaja)
        {
            return datos.CobrosPorFormaPago(idCaja);
        }

        // Coordina la operación TotalCobrado y procesa los parámetros recibidos para los componentes de la aplicación.
        public decimal TotalCobrado(int idCaja)
        {
            return datos.TotalCobrado(idCaja);
        }

        // Coordina la operación CuentasPorMesa y procesa los parámetros recibidos para los componentes de la aplicación.
        public DataTable CuentasPorMesa()
        {
            return datos.CuentasPorMesa();
        }

        // Coordina la operación PedidosSinCobrar y procesa los parámetros recibidos para los componentes de la aplicación.
        public int PedidosSinCobrar()
        {
            return datos.PedidosSinCobrar();
        }

        // Obtiene la información necesaria mediante la capa de acceso a datos y la prepara para el componente que la consume.
        public DataTable Historial()
        {
            return datos.Historial();
        }
    }
}
