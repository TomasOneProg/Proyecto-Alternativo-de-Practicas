using System;
using System.Collections.Generic;
using System.Linq;

namespace CapaComun
{
    /*
     Valores fijos que se guardan en la base (estados, formas de pago, roles...). En la base quedan
     siempre en español; aca solo se define como se MUESTRAN en cada idioma.

     PARA AGREGAR UN VALOR NUEVO: sume una linea V("valor guardado", "ingles", "portugues").
     Solo se traducen en las columnas y listas que contienen estos valores, nunca en datos
     cargados por el usuario (nombres de productos, clientes, etc.).
    */
    public static partial class Idioma
    {
        private const string PrefijoValor = "Val_";

        /// <summary>Texto a mostrar para un valor guardado; si no es un valor fijo, se devuelve igual.</summary>
        public static string Valor(string guardado)
        {
            return guardado != null && Existe(PrefijoValor + guardado) ? Texto(PrefijoValor + guardado) : guardado;
        }

        /// <summary>Valores guardados cuya traduccion contiene lo escrito (para los buscadores).</summary>
        public static IEnumerable<string> ValoresQueContienen(string escrito)
        {
            return Claves(Espanol)
                .Where(c => c.StartsWith(PrefijoValor, StringComparison.Ordinal)
                    && Texto(c).IndexOf(escrito, StringComparison.CurrentCultureIgnoreCase) >= 0)
                .Select(c => c.Substring(PrefijoValor.Length));
        }

        private static void V(string guardado, string en, string pt, string es = null)
        {
            F(PrefijoValor + guardado, es ?? guardado, en, pt);
        }

        // La llama el constructor estatico, despues de las demas frases.
        private static void RegistrarValores()
        {
            // Estado de los pedidos
            V("Pendiente", "Pending", "Pendente");
            V("En curso", "In progress", "Em andamento");
            V("Listo", "Ready", "Pronto");
            V("Cobrado", "Paid", "Cobrado");
            V("Cancelado", "Cancelled", "Cancelado");

            // Forma de pago y canal de venta
            V("Efectivo", "Cash", "Dinheiro");
            V("Tarjeta", "Card", "Cartão");
            V("Transferencia", "Bank transfer", "Transferência");
            V("Salon", "Dine-in", "Salão", "Salón");
            V("Barra", "Bar", "Balcão");
            V("Delivery", "Delivery", "Delivery");

            // Usuarios, recetas y movimientos de stock
            V("Activo", "Active", "Ativo");
            V("Baja", "Deactivated", "Baixa");
            V("Bloqueado", "Locked", "Bloqueado");
            V("(sin rol)", "(no role)", "(sem papel)");
            V("(sin mesa)", "(no table)", "(sem mesa)");
            V("Principal", "Main", "Principal");
            V("Secundario", "Secondary", "Secundário");
            V("Ingreso", "Receipt", "Entrada");
            V("Egreso", "Consumption", "Saída");
            V("Ajuste", "Adjustment", "Ajuste");
            V("Devolucion", "Return", "Devolução", "Devolución");

            // Unidades de medida
            V("unidad", "unit", "unidade");
            V("porciones", "portions", "porções");
            V("pack", "pack", "pacote");
            V("bulto", "bundle", "volume");
            V("pedazos", "pieces", "pedaços");

            // Roles
            V("Gerente", "Manager", "Gerente");
            V("Propietario", "Owner", "Proprietário");
            V("Cajero", "Cashier", "Operador de caixa");
            V("Jefe de Cocina", "Head chef", "Chefe de cozinha");
            V("Jefe de Salon", "Floor manager", "Chefe de salão", "Jefe de Salón");

            // Permisos
            V("Alta de Usuarios", "Create users", "Cadastro de usuários");
            V("Baja de Usuarios", "Deactivate users", "Baixa de usuários");
            V("Modificacion de Usuarios", "Edit users", "Alteração de usuários", "Modificación de usuarios");
            V("Administracion del Sistema", "System administration", "Administração do sistema", "Administración del sistema");
            V("Cambios de Password", "Password changes", "Alterações de senha");
            V("Proveedores", "Suppliers", "Fornecedores");
            V("Productos", "Products", "Produtos");
            V("Stock", "Stock", "Estoque");
            V("Menu", "Menu", "Cardápio", "Menú");
            V("Pedidos", "Orders", "Pedidos");
            V("Bitacora", "Audit log", "Auditoria", "Bitácora");
            V("Personal", "Staff", "Pessoal");
            V("Ubicaciones", "Locations", "Localizações");
            V("Estadisticas", "Statistics", "Estatísticas", "Estadísticas");
            V("Elaboracion", "Preparation", "Preparo", "Elaboración");
            V("Caja", "Cash register", "Caixa");
        }
    }
}
