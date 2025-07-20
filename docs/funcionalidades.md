Lista de Métodos do Projeto

Este documento detalha todos os métodos públicos do projeto, organizados por camada de responsabilidade: API (Controllers), Lógica de Negócio (Services) e Acesso a Dados (Repositories).
Camada de API (Controllers)

Esta camada é responsável por expor os endpoints da API, receber requisições HTTP e retornar respostas.
AuthController

    Register(UserDto request): Regista um novo utilizador no sistema.

    Login(UserDto request): Autentica um utilizador existente e retorna um token de acesso (JWT).

    AuthenticatedOnlyEndpoint(): Endpoint de teste para verificar se um utilizador está autenticado.

    AdminOnlyEndpoint(): Endpoint de teste para verificar se um utilizador autenticado tem o perfil de "Admin".

BankController

    GetBanks(): Retorna uma lista de todos os bancos disponíveis no sistema.

    GetBank(int id): Retorna os detalhes de um banco específico pelo seu ID.

    PutBank(int id, Bank bank): Atualiza os dados de um banco existente.

    PostBank(Bank bank): Cria um novo banco.

    DeleteBank(int id): Remove um banco do sistema.

NotificationController

    GetNotifications(): Retorna uma lista de todas as notificações.

    GetNotification(int id): Retorna os detalhes de uma notificação específica pelo seu ID.

    PutNotification(int id, Notification notification): Atualiza os dados de uma notificação existente.

    PostNotification(Notification notification): Cria uma nova notificação.

    DeleteNotification(int id): Remove uma notificação do sistema.

TransactionController

    GetTransactions(): Retorna uma lista de todas as transações.

    GetTransaction(int id): Retorna os detalhes de uma transação específica pelo seu ID.

    PostTransaction(CreateTransactionDto createDto): Cria uma nova transação (ex: pagamento, depósito).

    PutTransaction(int id, UpdateTransactionDto updateDto): Atualiza os dados de uma transação existente.

    DeleteTransaction(int id): Remove uma transação do sistema.

UserBankController

    GetUserBankAccounts(): Retorna todas as contas bancárias vinculadas ao perfil do utilizador autenticado.

    LinkBankAccount(CreateUserBankDto userBankDto): Vincula uma nova conta bancária ao perfil do utilizador autenticado.

    SetMainBankAccount(int bankId): Define uma conta bancária vinculada como a principal do utilizador.

    UnlinkBankAccount(int bankId): Remove o vínculo entre o utilizador e uma conta bancária.

UserController

    GetUserProfile(): Retorna os detalhes do perfil do utilizador autenticado.

    UpdateUserProfile(UpdateUserDto dto): Atualiza as informações do perfil do utilizador autenticado.

    SetUserStatus(UserStatusUpdateDto dto): Define o status (ativo, inativo, etc.) do utilizador autenticado.

    ChangePassword(ChangePasswordDto dto): Altera a palavra-passe do utilizador autenticado.

WalletController

    GetWallets(): Retorna uma lista de todas as carteiras do sistema.

    GetWallet(int id): Retorna os detalhes de uma carteira específica pelo seu ID.

    PostWallet(CreateWalletDto createDto): Cria uma nova carteira.

    PutWallet(int id, UpdateWalletDto updateDto): Atualiza os dados de uma carteira existente.

    DeleteWallet(int id): Remove uma carteira do sistema.

    GetMyWallet(): Retorna os detalhes da carteira do utilizador autenticado.

    AddFundsToMyWallet(AddFundsDto fundsDto): Adiciona fundos à carteira do utilizador autenticado.

    WithdrawFundsFromMyWallet(WithdrawDto withdrawDto): Saca fundos da carteira do utilizador autenticado.

Camada de Lógica de Negócio (Services)

Esta camada contém as regras de negócio e orquestra as operações entre os repositórios.
AuthService

    LoginAsync(UserDto request): Valida as credenciais do utilizador e gera um token JWT.

    RegisterAsync(UserDto request): Cria um novo utilizador, garantindo que o email não está duplicado, e gera o hash da palavra-passe.

BankService

    GetBankByIdAsync(int bankId): Obtém um banco pelo ID.

    GetAllBanksAsync(): Obtém todos os bancos.

    CreateBankAsync(CreateBankDto bankDto): Cria um novo banco, validando se já não existe um com o mesmo nome.

    UpdateBankAsync(int bankId, UpdateBankDto bankDto): Atualiza os dados de um banco.

    DeleteBankAsync(int bankId): Remove um banco.

NotificationService

    GetNotificationByIdAsync(int notificationId): Obtém uma notificação pelo ID.

    GetNotificationsByUserIdAsync(int userId): Obtém todas as notificações de um utilizador específico.

    CreateNotificationAsync(CreateNotificationDto notificationDto): Cria uma nova notificação com valores padrão (data atual, status "não lida").

    MarkNotificationAsReadAsync(int notificationId): Marca uma notificação como lida.

    DeleteNotificationAsync(int notificationId): Remove uma notificação.

TransactionService

    GetAllTransactionsAsync(): Obtém todas as transações e mapeia-as para DTOs.

    GetTransactionByIdAsync(int id): Obtém uma transação pelo ID e mapeia-a para DTO.

    CreateTransactionAsync(CreateTransactionDto createDto): Cria uma transação, valida o saldo da carteira e deduz o valor.

    UpdateTransactionAsync(int id, UpdateTransactionDto updateDto): Atualiza os dados de uma transação.

    DeleteTransactionAsync(int id): Remove uma transação.

UserBankService

    GetUserBankAccountsAsync(int userId): Obtém as contas bancárias de um utilizador.

    LinkBankAccountAsync(int userId, CreateUserBankDto userBankDto): Cria o vínculo entre um utilizador e um banco, evitando duplicados.

    SetMainBankAccountAsync(int userId, int bankId): Define uma conta como principal, garantindo que apenas uma seja principal por vez.

    UnlinkBankAccountAsync(int userId, int bankId): Remove o vínculo entre um utilizador e um banco.

UserService

    GetUserProfileAsync(): Obtém os dados do perfil do utilizador atual.

    UpdateUserProfileAsync(UpdateUserDto dto): Atualiza os dados do perfil do utilizador atual.

    SetUserStatusAsync(UserStatusUpdateDto dto): Altera o status do utilizador atual.

    ChangePasswordAsync(ChangePasswordDto dto): Altera a palavra-passe do utilizador atual após verificar a palavra-passe antiga.

WalletService

    GetAllWalletsAsync(): Obtém todas as carteiras.

    GetWalletByIdAsync(int id): Obtém uma carteira pelo ID.

    CreateWalletAsync(CreateWalletDto createDto): Cria uma nova carteira.

    UpdateWalletAsync(int id, UpdateWalletDto updateDto): Atualiza o saldo de uma carteira.

    DeleteWalletAsync(int id): Remove uma carteira.

    GetWallet(int userId): Obtém a carteira de um utilizador específico.

    AddFundsToWallet(int userId, AddFundsDto fundsDto): Adiciona fundos a uma carteira e regista a transação de depósito.

    WithdrawFundsFromWallet(int userId, WithdrawDto withdrawDto): Saca fundos de uma carteira, valida o saldo e regista a transação de saque.

Camada de Acesso a Dados (Repositories)

Esta camada é responsável pela comunicação direta com a base de dados.
BankRepository

    GetByIdAsync(int bankId): Busca um banco pela chave primária.

    GetAllAsync(): Busca todos os bancos.

    AddAsync(Bank bank): Marca um novo banco para ser inserido na base de dados.

    Update(Bank bank): Marca um banco como modificado.

    Delete(Bank bank): Marca um banco para ser removido.

NotificationRepository

    GetByIdAsync(int notificationId): Busca uma notificação pela chave primária.

    GetAllAsync(): Busca todas as notificações.

    GetByUserIdAsync(int userId): Busca todas as notificações de um utilizador.

    AddAsync(Notification notification): Marca uma nova notificação para ser inserida.

    Update(Notification notification): Marca uma notificação como modificada.

    Delete(Notification notification): Marca uma notificação para ser removida.

TransactionRepository

    GetAllAsync(): Busca todas as transações.

    GetByIdAsync(int id): Busca uma transação pela chave primária.

    AddAsync(Transaction transaction): Marca uma nova transação para ser inserida.

    Update(Transaction transaction): Marca uma transação como modificada.

    Delete(Transaction transaction): Marca uma transação para ser removida.

    SaveChangesAsync(): Salva todas as alterações pendentes na base de dados.

UserBankRepository

    GetBankAccountsByUserIdAsync(int userId): Busca todos os bancos vinculados a um utilizador.

    GetLinkAsync(int userId, int bankId): Busca o registo de vínculo específico entre um utilizador e um banco.

    GetMainBankAccountAsync(int userId): Busca o registo de vínculo da conta principal de um utilizador.

    AddLinkAsync(UserBank userBank): Marca um novo vínculo para ser inserido.

    Unlink(UserBank userBank): Marca um vínculo para ser removido.

    ExistsUserBankAsync(int userId, int bankId): Verifica se um vínculo entre um utilizador e um banco já existe.

    SaveChangesAsync(): Salva todas as alterações pendentes na base de dados.

UserRepository

    GetByEmailAsync(string email): Busca um utilizador pelo seu email.

    GetByIdAsync(int id): Busca um utilizador pela sua chave primária.

    Update(User user): Marca um utilizador como modificado.

    SaveChangesAsync(): Salva todas as alterações pendentes na base de dados.

WalletRepository

    GetAllAsync(): Busca todas as carteiras, incluindo os dados do utilizador relacionado.

    GetByIdAsync(int id): Busca uma carteira pela chave primária, incluindo os dados do utilizador.

    AddAsync(Wallet wallet): Marca uma nova carteira para ser inserida.

    Update(Wallet wallet): Marca uma carteira como modificada.

    Delete(Wallet wallet): Marca uma carteira para ser removida.

    ExistsAsync(int id): Verifica se uma carteira existe.

    SaveChangesAsync(): Salva todas as alterações pendentes na base de dados.