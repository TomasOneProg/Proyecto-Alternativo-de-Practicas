namespace CapaVistaUsuario
{
    /// <summary>Traducciones de la ayuda en linea (mismos temas y en el mismo orden que CV_Ayuda.cs).</summary>
    public static partial class CV_Ayuda
    {
        // Implementa la funcionalidad T que comparten los formularios de la aplicación.
        private static TemaAyuda T(string titulo, params string[] parrafos)
        {
            return new TemaAyuda { Titulo = titulo, Texto = string.Join("\r\n\r\n", parrafos) };
        }

        private static readonly TemaAyuda[] TemasEn =
        {
            T("Getting started",
                "When the system opens you see the sign-in screen: type your user name and password and press Sign in.",
                "The main menu shows only what your role can use. A module shown with disabled buttons is read-only: you can see the information but not change it.",
                "Roles: Manager (the whole system), Owner (users, audit log, statistics), Cashier (orders and cash register), Head chef (menu, recipes and preparation) and Floor manager (orders and menu lookup).",
                "Required fields left empty are marked in red when you save. Each screen has a search box that filters the grid as you type."),
            T("Signing in and out",
                "Sign-in: type user and password. After three failed attempts the user is locked and must ask the administrator to unlock it.",
                "Only one open session per user is allowed. If there is another one, the system tells you on which computer it is.",
                "Forgot your password? On the sign-in screen choose “Forgot your password?”, type your user name and the system emails you a temporary password. When you sign in with it you are asked to choose a new one.",
                "To leave: Maintenance > Users > Sign out (back to the sign-in screen) or Exit."),
            T("Changing password and language",
                "Password: Maintenance > Users > Change password. Enter the current password, the new one and repeat it.",
                "Language: in the Language menu choose español, English or português. The system remembers your choice for next time."),
            T("Users, roles and permissions",
                "Managed by the Owner and the Manager.",
                "New user: Maintenance > Users > Register user (personal data, user, password and role).\r\nDeactivate, reactivate, edit and reset password: User maintenance. Nobody can deactivate themselves or the last Manager.\r\nRoles and permissions: choose a role, tick the permissions and press Save permissions (the Manager's cannot be changed).\r\nAssign role: choose the user and the role and press Save role."),
            T("Purchasing: suppliers, products and stock",
                "Only the Manager can change Purchasing.",
                "To add a record press Add, fill in the fields and press Save. To edit, pick the record in the grid, press Edit, change the data and press Save changes. Delete deactivates the record (history is kept). Cancel discards what you are editing.",
                "Suppliers: the tax ID must be valid and unique, and the email must contain @.\r\nProducts: the same product cannot be repeated. If you give an initial quantity the first batch is created.\r\nStock: each entry is a batch with expiry date, minimum and maximum stock. When Stock opens you are warned about batches below the minimum. “View history” shows every movement (receipts, order consumption and adjustments)."),
            T("Orders and payment",
                "New order: press Add, type the customer, choose the channel (Dining room, Bar or Delivery; in the dining room also the table) and add the dishes with their quantity. When saving, a summary is shown for confirmation. The system deducts the recipe ingredients; if stock is missing it says what is missing and does not save the order.",
                "Edit: changes data and items (ingredients are readjusted). Cancel order: only while Pending; returns the ingredients to stock. Delete: removes the order.",
                "Collect: requires an open cash register (see Cash register). A paid or cancelled order cannot be collected again.\r\nTicket: prints the order receipt. It is not an invoice: the system does not issue invoices."),
            T("Menu and recipes",
                "Menu: add, edit and remove dishes. “Available / Unavailable” hides a dish without deleting it (it cannot be ordered meanwhile). “Update prices” applies a percentage (between -90 and 300) to the whole menu or to one category.",
                "Recipe: from Menu choose the dish and press Recipe to load ingredients and quantities; mark the main ingredient. “Finish recipe” asks you to confirm the summary.",
                "Find recipe (Sales > Find recipe): filter by ingredient, region, category, popularity, season, event type, price and time, and see how many dishes can be prepared with current stock."),
            T("Preparation",
                "The kitchen screen: lists Pending and In progress orders with their items and instructions.",
                "Choose a pending order and press Start preparation; when it is done press Mark as ready. Cancel preparation returns the ingredients to stock."),
            T("Cash register",
                "Open register: enter the opening amount and press Open register. Only one register can be open and nothing can be collected without it.",
                "While open you see the summary by payment method and the accounts by table.",
                "Close register: count the cash, enter it (with notes if needed) and press Close register. The system shows expected cash, counted cash and the difference, and asks for confirmation. The register history is on the same screen."),
            T("Statistics and audit log",
                "Statistics: choose from and to, how to group (day, week or month) and press Query. It shows sales by period and best-selling dishes.",
                "Audit log (Administration > Audit log): record of everything each user does (date, time, user, activity and details). It can be filtered with the search box."),
            T("Backup",
                "Administration > Backup (Manager). The system suggests a name with date and time and a folder; choose the location and confirm. A .bak file of the database is created and its path is shown.",
                "Restoring is not done from the application: use the SQL Server tools."),
            T("Frequent messages",
                "“Unknown user” / “Wrong password”: check user and password.\r\n“Computer locked”: the computer is locked for 10 minutes when tampering with users is detected; wait or tell the Manager.\r\n“Session already open”: the user is on another computer; close it or wait 15 minutes of inactivity.\r\n“You must open the cash register”: open it (Sales > Cash register) before collecting.\r\n“Not enough stock”: the message says which ingredient is missing; add stock or change the order.\r\n“Not authorised”: your role lacks that permission; ask the Manager.")
        };

        private static readonly TemaAyuda[] TemasPt =
        {
            T("Primeiros passos",
                "Ao abrir o sistema aparece a tela de acesso: digite seu usuário e sua senha e pressione Entrar.",
                "O menu principal mostra apenas o que o seu papel pode usar. Um módulo com os botões desabilitados é somente de consulta: é possível ver a informação, mas não alterá-la.",
                "Papéis: Gerente (todo o sistema), Proprietário (usuários, auditoria, estatísticas), Caixa (pedidos e caixa), Chefe de cozinha (cardápio, receitas e preparo) e Chefe de salão (pedidos e consulta do cardápio).",
                "Os campos obrigatórios vazios são marcados em vermelho ao salvar. Cada tela tem uma busca que filtra a grade enquanto você digita."),
            T("Entrar e sair",
                "Acesso: digite usuário e senha. Após três tentativas erradas o usuário é bloqueado e deve pedir ao administrador o desbloqueio.",
                "Só é permitida uma sessão aberta por usuário. Se houver outra, o sistema informa em qual terminal está.",
                "Esqueceu a senha? Na tela de acesso escolha “Esqueceu a senha?”, digite seu usuário e o sistema envia uma senha temporária ao seu email. Ao entrar com ela, o sistema pede uma nova.",
                "Para sair: Manutenção > Usuários > Encerrar sessão (volta à tela de acesso) ou Sair."),
            T("Alterar senha e idioma",
                "Senha: Manutenção > Usuários > Alterar senha. Informe a senha atual, a nova e repita a nova.",
                "Idioma: no menu Idioma escolha español, English ou português. O sistema lembra sua escolha para o próximo acesso."),
            T("Usuários, papéis e permissões",
                "São administrados pelo Proprietário e pelo Gerente.",
                "Cadastro: Manutenção > Usuários > Registrar usuário (dados da pessoa, usuário, senha e papel).\r\nBaixa e reativação, alteração e redefinição de senha: Manutenção de usuários. Ninguém pode dar baixa em si mesmo nem no último Gerente.\r\nPapéis e permissões: escolha um papel, marque as permissões e pressione Salvar permissões (as do Gerente não são alteradas).\r\nAtribuir papel: escolha o usuário e o papel e pressione Salvar papel."),
            T("Compras: fornecedores, produtos e estoque",
                "Somente o Gerente altera Compras.",
                "Para adicionar um registro pressione Adicionar, preencha os campos e pressione Salvar. Para alterar, escolha o registro na grade, pressione Alterar, mude os dados e pressione Salvar alterações. Excluir dá baixa no registro (o histórico é mantido). Cancelar descarta o que está sendo editado.",
                "Fornecedores: o CNPJ deve ser válido e não repetido, e o email deve ter @.\r\nProdutos: o mesmo produto não pode ser repetido. Se informar a quantidade inicial, o primeiro lote é criado.\r\nEstoque: cada entrada é um lote com validade, estoque mínimo e máximo. Ao abrir Estoque, os lotes abaixo do mínimo são avisados. “Ver histórico” mostra todas as movimentações (entradas, saídas por pedido e ajustes)."),
            T("Pedidos e cobrança",
                "Novo pedido: pressione Adicionar, digite o cliente, escolha o canal (Salão, Balcão ou Delivery; no salão também a mesa) e adicione os pratos com a quantidade. Ao salvar é mostrado um resumo para confirmar. O sistema desconta os insumos da receita; se faltar estoque, informa o que falta e não salva o pedido.",
                "Alterar: muda os dados e os itens (os insumos são reajustados). Cancelar pedido: somente se estiver Pendente; devolve os insumos ao estoque. Excluir: remove o pedido.",
                "Cobrar: exige um caixa aberto (ver Caixa). Um pedido cobrado ou cancelado não é cobrado novamente.\r\nTicket: imprime o comprovante do pedido. Não é nota fiscal: o sistema não emite notas fiscais."),
            T("Cardápio e receitas",
                "Cardápio: cadastro, alteração e baixa de pratos. “Disponível / Indisponível” oculta um prato sem apagá-lo (não pode ser pedido enquanto isso). “Atualizar preços” aplica um percentual (entre -90 e 300) a todo o cardápio ou a uma categoria.",
                "Receita: no Cardápio escolha o prato e pressione Receita para carregar ingredientes e quantidades; marque o ingrediente principal. “Finalizar receita” pede a confirmação do resumo.",
                "Buscar receita (Vendas > Buscar receita): filtre por ingrediente, região, categoria, popularidade, temporada, tipo de evento, preço e tempo, e veja quantos pratos podem ser preparados com o estoque atual."),
            T("Preparo",
                "É a tela da cozinha: lista os pedidos Pendentes e Em andamento com seus itens e instruções.",
                "Escolha um pedido pendente e pressione Iniciar preparo; quando estiver pronto, pressione Marcar como pronto. Cancelar preparo devolve os insumos ao estoque."),
            T("Caixa",
                "Abrir caixa: informe o valor inicial e pressione Abrir caixa. Só pode haver um caixa aberto e não se cobra sem ele.",
                "Com o caixa aberto vê-se o resumo por forma de pagamento e as contas por mesa.",
                "Fechar caixa: conte o dinheiro, informe o valor (e observações se necessário) e pressione Fechar caixa. O sistema mostra o dinheiro esperado, o contado e a diferença, e pede confirmação. O histórico de caixas fica na mesma tela."),
            T("Estatísticas e auditoria",
                "Estatísticas: escolha de e até, como agrupar (dia, semana ou mês) e pressione Consultar. Mostra as vendas por período e os pratos mais vendidos.",
                "Auditoria (Administração > Auditoria): registro de tudo o que cada usuário faz (data, hora, usuário, atividade e detalhe). Pode ser filtrado com a busca."),
            T("Cópia de segurança",
                "Administração > Cópia de segurança (Gerente). O sistema sugere um nome com data e hora e uma pasta; escolha o local e confirme. É gerado um arquivo .bak do banco de dados e o caminho é informado.",
                "A restauração não é feita pela aplicação: use as ferramentas do SQL Server."),
            T("Mensagens frequentes",
                "“Usuário inexistente” / “Senha incorreta”: verifique usuário e senha.\r\n“Terminal bloqueado”: o terminal é bloqueado por 10 minutos quando se detecta alteração dos usuários; aguarde ou avise o Gerente.\r\n“Sessão já aberta”: o usuário está em outro terminal; encerre-a ou aguarde 15 minutos sem atividade.\r\n“Abra o caixa”: abra o caixa (Vendas > Caixa) antes de cobrar.\r\n“Estoque insuficiente”: a mensagem indica qual insumo falta; carregue estoque ou altere o pedido.\r\n“Não autorizado”: seu papel não tem essa permissão; consulte o Gerente.")
        };
    }
}
