using System.Collections.Generic;

namespace CapaComun
{
    /*
     Frases de la interfaz: una linea por frase, con los tres idiomas juntos.

     PARA AGREGAR UN TEXTO NUEVO: sume una linea F("Clave", "español", "english", "português").
       - Si el texto esta escrito en el diseñador, no hace falta nada mas: se traduce solo.
       - Si se asigna desde el codigo, use Idioma.Texto("Clave").
       - El encabezado de una columna de grilla usa la clave "Col_<NombreDeLaColumna>".
     La prueba PU-IDI (Pruebas) falla si queda un texto del diseñador sin registrar.
    */
    public static partial class Idioma
    {
        static Idioma()
        {
            // ---- Encabezados de las grillas (por nombre de columna de la base)
            F("Col_IdEvento", "Nº de evento", "Event no.", "Nº do evento");
            F("Col_IdUsuario", "Nº de usuario", "User ID", "Nº do usuário");
            F("Col_IdPersona", "Nº de persona", "Person ID", "Nº da pessoa");
            F("Col_IdGrupo", "Nº de rol", "Role ID", "Nº do papel");
            F("Col_IdProveedor", "Nº proveedor", "Supplier ID", "Nº fornecedor");
            F("Col_IdProducto", "Nº producto", "Product ID", "Nº produto");
            F("Col_IdStock", "Nº stock", "Stock ID", "Nº estoque");
            F("Col_IdMenu", "Nº platillo", "Dish ID", "Nº prato");
            F("Col_IdPedido", "Nº pedido", "Order no.", "Nº pedido");
            F("Col_IdCaja", "Nº caja", "Register no.", "Nº caixa");
            F("Col_IdCargo", "Nº cargo", "Position ID", "Nº cargo");
            F("Col_IdLocalidad", "Nº localidad", "Town ID", "Nº localidade");
            F("Col_idLocalidad", "Nº localidad", "Town ID", "Nº localidade");
            F("Col_IdTDoc", "Tipo de doc.", "ID type", "Tipo de doc.");
            F("Col_IdPartido", "Nº partido", "District ID", "Nº distrito");
            F("Col_idPartido", "Nº partido", "District ID", "Nº distrito");
            F("Col_IdProvincia", "Nº provincia", "Province ID", "Nº província");
            F("Col_CP", "CP", "Postal code", "CEP");
            F("Col_Localidades", "Localidades", "Towns", "Localidades");
            F("Col_Partido", "Partido", "District", "Distrito");
            F("Col_Provincia", "Provincia", "Province", "Província");
            F("Col_Grupo", "Rol", "Role", "Papel");
            F("Col_Rol", "Rol", "Role", "Papel");
            F("Col_Usuario", "Usuario", "User", "Usuário");
            F("Col_Empleado", "Empleado", "Employee", "Funcionário");
            F("Col_Detalle", "Detalle", "Details", "Detalhe");
            F("Col_Evento", "Evento", "Event", "Evento");
            F("Col_Origen", "Origen", "Source", "Origem");
            F("Col_Fecha", "Fecha", "Date", "Data");
            F("Col_Hora", "Hora", "Time", "Hora");
            F("Col_Capacidad", "Unidades que se pueden preparar", "Servings available", "Porções possíveis");
            F("Col_Categoria", "Categoría", "Category", "Categoria");
            F("Col_Disponible", "Disponible", "Available", "Disponível");
            F("Col_Activo", "Activo", "Active", "Ativo");
            F("Col_Nombre", "Nombre", "Name", "Nome");
            F("Col_Nombres", "Nombres", "First name", "Nomes");
            F("Col_Apellido", "Apellido", "Last name", "Sobrenome");
            F("Col_Descripcion", "Descripción", "Description", "Descrição");
            F("Col_Ingredientes", "Ingredientes", "Ingredients", "Ingredientes");
            F("Col_Ingrediente", "Ingrediente", "Ingredient", "Ingrediente");
            F("Col_Popularidad", "Popularidad", "Popularity", "Popularidade");
            F("Col_Precio", "Precio", "Price", "Preço");
            F("Col_Region", "Región", "Region", "Região");
            F("Col_Temporada", "Temporada", "Season", "Temporada");
            F("Col_Tiempo", "Tiempo (min)", "Time (min)", "Tempo (min)");
            F("Col_TiempoPreparacion", "Tiempo (min)", "Time (min)", "Tempo (min)");
            F("Col_TipoEvento", "Tipo de evento", "Event type", "Tipo de evento");
            F("Col_Abrio", "Abrió", "Opened by", "Abriu");
            F("Col_Cerro", "Cerró", "Closed by", "Fechou");
            F("Col_Apertura", "Apertura", "Opened", "Abertura");
            F("Col_Cierre", "Cierre", "Closed", "Fechamento");
            F("Col_Diferencia", "Diferencia", "Difference", "Diferença");
            F("Col_Mesa", "Mesa", "Table", "Mesa");
            F("Col_MontoContado", "Monto contado", "Counted amount", "Valor contado");
            F("Col_MontoInicial", "Monto inicial", "Opening amount", "Valor inicial");
            F("Col_TotalCobrado", "Total cobrado", "Total collected", "Total recebido");
            F("Col_Total", "Total", "Total", "Total");
            F("Col_Subtotal", "Subtotal", "Subtotal", "Subtotal");
            F("Col_Observaciones", "Observaciones", "Notes", "Observações");
            F("Col_Pedidos", "Pedidos", "Orders", "Pedidos");
            F("Col_Pedido", "Pedido", "Order", "Pedido");
            F("Col_Cliente", "Cliente", "Customer", "Cliente");
            F("Col_NombreCliente", "Cliente", "Customer", "Cliente");
            F("Col_Estado", "Estado", "Status", "Estado");
            F("Col_Instrucciones", "Instrucciones", "Instructions", "Instruções");
            F("Col_InstruccionesEspeciales", "Instrucciones", "Instructions", "Instruções");
            F("Col_Platillo", "Platillo", "Dish", "Prato");
            F("Col_Cantidad", "Cantidad", "Quantity", "Quantidade");
            F("Col_CantidadInicial", "Cantidad inicial", "Initial quantity", "Quantidade inicial");
            F("Col_Importe", "Importe", "Amount", "Valor");
            F("Col_Periodo", "Período", "Period", "Período");
            F("Col_PrecioTotal", "Precio total", "Total price", "Preço total");
            F("Col_PrecioUnitario", "Precio unit.", "Unit price", "Preço unit.");
            F("Col_Unidades", "Unidades", "Units", "Unidades");
            F("Col_Canal", "Canal", "Channel", "Canal");
            F("Col_FormaPago", "Forma de pago", "Payment method", "Forma de pagamento");
            F("Col_CambiaCada", "Cambia cada (días)", "Changes every (days)", "Troca a cada (dias)");
            F("Col_DebeCambiarPassword", "Clave temporal", "Temporary password", "Senha temporária");
            F("Col_FechaAlta", "Fecha de alta", "Created on", "Data de cadastro");
            F("Col_FechaBaja", "Fecha de baja", "Deactivated on", "Data de baixa");
            F("Col_Lote", "Lote", "Batch", "Lote");
            F("Col_NumeroLote", "Número de lote", "Batch number", "Número do lote");
            F("Col_Producto", "Producto", "Product", "Produto");
            F("Col_Resultante", "Resultante", "Resulting stock", "Resultante");
            F("Col_Tipo", "Tipo", "Type", "Tipo");
            F("Col_Medida", "Medida", "Unit", "Medida");
            F("Col_Marca", "Marca", "Brand", "Marca");
            F("Col_Calle", "Calle", "Street", "Rua");
            F("Col_Correo", "Correo", "Email", "Email");
            F("Col_CuitCuil", "CUIT / CUIL", "Tax ID", "CPF / CNPJ");
            F("Col_CUIT", "CUIT", "Tax ID", "CNPJ");
            F("Col_Dto", "Depto.", "Apt.", "Apto.");
            F("Col_FechaNacimiento", "Fecha de nacimiento", "Date of birth", "Data de nascimento");
            F("Col_Nro", "Nro.", "No.", "Nº");
            F("Col_NroDoc", "Nro. doc.", "ID number", "Nº doc.");
            F("Col_Piso", "Piso", "Floor", "Andar");
            F("Col_Telefono", "Teléfono", "Phone", "Telefone");
            F("Col_CertificadoAfip", "Certificado AFIP", "Tax certificate", "Certificado fiscal");
            F("Col_Direccion", "Dirección", "Address", "Endereço");
            F("Col_Email", "Email", "Email", "Email");
            F("Col_RazonSocial", "Razón social", "Business name", "Razão social");
            F("Col_StockDisponible", "Stock disp.", "Available stock", "Estoque disp.");
            F("Col_StockMaximo", "Stock máximo", "Maximum stock", "Estoque máximo");
            F("Col_StockMinimo", "Stock mínimo", "Minimum stock", "Estoque mínimo");
            F("Col_FechaVencimiento", "Vencimiento", "Expiry date", "Validade");

            // ---- Textos escritos en el diseñador de los formularios
            F("Ui_Atras", "Atras", "Back", "Voltar");
            F("Ui_Exterminar", "Exterminar", "Delete", "Excluir");
            F("Ui_Aniquilar", "Aniquilar", "Remove", "Remover");
            F("Ui_Cambiar", "Cambiar", "Change", "Alterar");
            F("Ui_GuardarCambios", "Guardar Cambios", "Save changes", "Salvar alterações");
            F("Ui_AbmLocalidad", "ABMLocalidad", "Town maintenance", "Cadastro de localidades");
            F("Ui_AbmPartido", "ABMPartido", "District maintenance", "Cadastro de distritos");
            F("Ui_AbmProvincia", "ABMProvincia", "Province maintenance", "Cadastro de províncias");
            F("Ui_ModificarLocalidad", "¿Modificar localidad existente?", "Edit an existing town?", "Alterar localidade existente?");
            F("Ui_ModificarPartido", "¿Modificar Partido existente?", "Edit an existing district?", "Alterar distrito existente?");
            F("Ui_ModificarProvincia", "¿Modificar provincia existente?", "Edit an existing province?", "Alterar província existente?");
            F("Ui_InsertarLocalidad", "Inserte el nombre de la localidad", "Enter the town name", "Informe o nome da localidade");
            F("Ui_InsertarPartidoDe", "Inserte el partido al que pertenece", "Enter the district it belongs to", "Informe o distrito ao qual pertence");
            F("Ui_InsertarPartido", "Inserte el nombre del partido", "Enter the district name", "Informe o nome do distrito");
            F("Ui_InsertarProvinciaDe", "Inserte la provincia a la que pertenece", "Enter the province it belongs to", "Informe a província à qual pertence");
            F("Ui_InsertarProvincia", "Inserte el nombre de la provincia", "Enter the province name", "Informe o nome da província");
            F("Ui_NroIdentificacion", "Numero de identificacion:", "Identification number:", "Número de identificação:");
            F("Ui_IdProvinciaLabel", "Identificacion de la provincia:", "Province ID:", "Identificação da província:");
            F("Ui_NombreLocalidad", "Nombre de la localidad", "Town name", "Nome da localidade");
            F("Ui_SeleccionePartido", "Seleccione el partido", "Select the district", "Selecione o distrito");
            F("Ui_SeleccioneProvincia", "Seleccione la provincia", "Select the province", "Selecione a província");
            F("Ui_Actualizar", "Actualizar", "Refresh", "Atualizar");
            F("Ui_PassActual", "Ingrese contraseña actual:", "Current password:", "Senha atual:");
            F("Ui_PassNueva", "Ingrese nueva  contraseña:", "New password:", "Nova senha:");
            F("Ui_PassRepetir", "Repita nueva  contraseña:", "Repeat new password:", "Repita a nova senha:");
            F("Ui_UsuarioMayus", "USUARIO:", "USER:", "USUÁRIO:");
            F("Ui_PhUsuario", "USUARIO", "USERNAME", "USUÁRIO");
            F("Ui_PhPassword", "PASSWORD", "PASSWORD ", "SENHA");
            F("Ui_Ingresar", "INGRESAR", "SIGN IN", "ENTRAR");
            F("Ui_IngresoSistema", "Ingreso al sistema", "System sign-in", "Acesso ao sistema");
            F("Ui_AbmPersonal", "Alta Baja y Modificacion de Personal", "Staff maintenance", "Cadastro de pessoal");
            F("Ui_AbmUsuarios", "Alta Baja y Modificacion de Usuarios", "User maintenance", "Cadastro de usuários");
            F("Ui_IdentificacionPersona", "Identificacion Persona Nº {0}", "Person record no. {0}", "Identificação da pessoa nº {0}");
            F("Ui_Depart", "Depart", "Apt.", "Apto.");
            F("Ui_Piso", "Piso", "Floor", "Andar");
            F("Ui_Nro", "Nro", "No.", "Nº");
            F("Ui_NroDoc", "Nro Doc", "ID number", "Nº doc.");
            F("Ui_TipoDoc", "Tipo Doc", "ID type", "Tipo doc.");
            F("Ui_Provincia", "Provincia", "Province", "Província");
            F("Ui_Persona", "Persona", "Person", "Pessoa");
            F("Ui_TelefonoSinTilde", "Telefono", "Phone", "Telefone");
            F("Ui_Sistema", "Sistema", "System", "Sistema");
            F("Ui_BitacoraSinTilde", "Bitacora", "Audit log", "Auditoria");
            F("Ui_GestionUsuarios", "Gestión de Usuarios", "User management", "Gestão de usuários");

            F("Ui_VerDetalleCompleto", "Ver detalle completo", "View full detail", "Ver detalhe completo");
            F("Ui_DetalleRegistro", "Detalle del registro", "Record detail", "Detalhe do registro");
            F("Ui_StockLote", "Stock (lote)", "Stock (batch)", "Estoque (lote)");

            // ---- Mensajes
            F("Msg_CompletarCampos", "Debe completar todos los campos", "You must fill in all fields", "Preencha todos os campos");
            F("Msg_UsuarioInexistente", "Usuario inexistente", "Unknown user", "Usuário inexistente");
            F("Msg_UsuarioBloqueado", "El usuario {0} se encuentra BLOQUEADO.\n \n Comuniquese con el ADMINISTRADOR del sistema.",
                "User {0} is LOCKED.\n \n Contact the system ADMINISTRATOR.", "O usuário {0} está BLOQUEADO.\n \n Fale com o ADMINISTRADOR do sistema.");
            F("Msg_PasswordErronea", "Contraseña Erronea", "Wrong password", "Senha incorreta");
            F("Msg_IntentosExcedidos", "Intentos excedido, El usuario se encuentra bloqueado", "Too many attempts. The user is locked", "Tentativas excedidas. O usuário está bloqueado");
            F("Msg_ConfirmCerrarSistema", "Esta seguro de CERRAR el sistema?", "Are you sure you want to CLOSE the system?", "Deseja realmente FECHAR o sistema?");
            F("Titulo_FinalizarSistema", "FINALIZAR SISTEMA", "EXIT SYSTEM", "ENCERRAR SISTEMA");
            F("Msg_CambioPassExitoso",
                "Cambio de contraseña exitoso!! \nEL SISTEMA SE CERRARA, VUELVA A INGRESAR CON LA NUEVA CONTRASEÑA. \n \nMantenga la nueva contraseña en privado \ny no se la entregue a nadie.",
                "Password changed! \nTHE SYSTEM WILL CLOSE. SIGN IN AGAIN WITH THE NEW PASSWORD. \n \nKeep the new password private \nand do not share it with anyone.",
                "Senha alterada! \nO SISTEMA SERÁ FECHADO. ENTRE NOVAMENTE COM A NOVA SENHA. \n \nMantenha a nova senha em sigilo \ne não a entregue a ninguém.");
            F("Titulo_CambioExitoso", "CAMBIO EXITOSO", "CHANGE SUCCESSFUL", "ALTERAÇÃO CONCLUÍDA");
            F("Titulo_ErrorCambio", "ERROR EN CAMBIO", "CHANGE FAILED", "ERRO NA ALTERAÇÃO");
            F("Msg_ConfirmEliminarPersona", "¿Está seguro de ELIMINAR definitivamente a la persona?", "Are you sure you want to permanently DELETE this person?", "Deseja EXCLUIR definitivamente a pessoa?");
            F("Titulo_EliminarPersona", "ELIMINAR PERSONA", "DELETE PERSON", "EXCLUIR PESSOA");
            F("Msg_StockNegativo", "El stock minimo y maximo no pueden ser negativos.", "Minimum and maximum stock cannot be negative.", "O estoque mínimo e máximo não podem ser negativos.");
            F("Msg_StockMaxMenor", "El stock maximo no puede ser menor que el minimo.", "Maximum stock cannot be lower than the minimum.", "O estoque máximo não pode ser menor que o mínimo.");
            F("Msg_PassNoCoinciden", "Las nuevas contraseñas ingresadas no coinciden.", "The new passwords do not match.", "As novas senhas não coincidem.");
            F("Msg_PassIncorrecta", "La contraseña ingresada es incorrecta.", "The password entered is incorrect.", "A senha informada está incorreta.");
            F("Msg_CorreoSinConfigurar", "El envio de correo no esta configurado.", "Email sending is not configured.", "O envio de email não está configurado.");
            F("Msg_SinIdPersona", "No se pudo obtener el IdPersona generado.", "The new person ID could not be obtained.", "Não foi possível obter o ID da pessoa.");
            F("Msg_PersonaConUsuario", "Esta persona ya tiene un usuario de acceso en el sistema.", "This person already has a system user.", "Esta pessoa já possui um usuário no sistema.");
            F("Msg_SinIdUsuario", "No se pudo obtener el IdUsuario generado.", "The new user ID could not be obtained.", "Não foi possível obter o ID do usuário.");
            F("Msg_PedidoSinPlatillos", "El pedido debe tener al menos un platillo.", "The order must have at least one dish.", "O pedido deve ter pelo menos um prato.");
            F("Msg_CantidadPlatillo", "La cantidad de cada platillo debe ser mayor a 0.", "Each dish quantity must be greater than 0.", "A quantidade de cada prato deve ser maior que 0.");
            F("Msg_PedidoNoExiste", "El pedido {0} no existe.", "Order {0} does not exist.", "O pedido {0} não existe.");

            RegistrarValores();
        }

        private static void F(string clave, string es, string en, string pt)
        {
            recursos[Espanol].Add(clave, es);
            recursos[Ingles].Add(clave, en);
            recursos[Portugues].Add(clave, pt);
        }
    }
}
