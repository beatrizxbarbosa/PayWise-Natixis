--CREATE DATABASE PayWise

DROP TABLE IF EXISTS UserBank
DROP TABLE IF EXISTS Transactions
DROP TABLE IF EXISTS TransactionType
DROP TABLE IF EXISTS Wallet
DROP TABLE IF EXISTS Notifications
DROP TABLE IF EXISTS NotificationType
DROP TABLE IF EXISTS Users
DROP TABLE IF EXISTS UserRole
DROP TABLE IF EXISTS UserStatus
DROP TABLE IF EXISTS Bank

CREATE TABLE Bank (
	bankId int IDENTITY(1,1) PRIMARY KEY,
	bankName varchar(150) NOT NULL,
	bankLocation varchar(150),
	phone varchar(100)
)

CREATE TABLE UserStatus (
	statusId int IDENTITY(1,1) PRIMARY KEY,
	statusType varchar(30),
	constraint ck_statusType check (statusType IN ('Active', 'Blocked', 'Disabled'))
)

CREATE TABLE Users (
    userId int IDENTITY(1,1) PRIMARY KEY,
    userName varchar(50) NOT NULL,
    email varchar(150) UNIQUE NOT NULL,
    phone varchar(100) NULL, 
    passwordHash varchar(150) NOT NULL,
    userRole INT NOT NULL DEFAULT 0 
        CONSTRAINT CK_Users_UserRole CHECK (userRole IN (0, 1)),
    userStatus INT NOT NULL DEFAULT 0
        CONSTRAINT CK_Users_UserStatus CHECK (userStatus IN (0, 1, 2))
);

CREATE UNIQUE INDEX IX_Users_Phone_NotNull
ON Users (phone)
WHERE phone IS NOT NULL;

CREATE TABLE NotificationType (
	notificationTypeId int IDENTITY(1,1) PRIMARY KEY,
	notificationType varchar(30) NOT NULL,
	constraint ck_notificationType check (notificationType IN ('Fraud','Transaction','LowBalance', 'ExtremeBalance'))
)

CREATE TABLE Notifications (
	notificationId int IDENTITY(1,1) PRIMARY KEY,
	notificationMessage varchar(30) NOT NULL,
	notificationDate date NOT NULL,
	notificationStatus bit NOT NULL,
	notificationTypeId int Foreign Key (notificationTypeId) references NotificationType(notificationTypeId),
	userId int Foreign Key (userId) references Users(userId)
)

CREATE TABLE Wallet (
	walletId int IDENTITY(1,1) PRIMARY KEY,
	balance decimal(10,2) NOT NULL,
	userId int Foreign Key (userId) references Users(userId)
)

CREATE TABLE TransactionType (
	transactionTypeId int IDENTITY(1,1) PRIMARY KEY,
	transactionType varchar(30),
	constraint ck_transactionType check (transactionType IN ('Deposit', 'Withdrawal', 'Transfer', 'Payment', 'Refund'))
)

CREATE TABLE Transactions (
	transactionId int IDENTITY(1,1) PRIMARY KEY,
	transactionDate date NOT NULL,
	paymentDate date NOT NULL,
	amount decimal(10,2) NOT NULL,
	walletId int Foreign Key (walletId) references Wallet(walletId),
	transactionTypeId int Foreign Key (transactionTypeId) references TransactionType(transactionTypeId)
)

CREATE TABLE UserBank (
	userId int Foreign Key (userId) references Users(userId),
	bankId int Foreign Key (bankId) references Bank(bankId),
	creationDate date,
	isMainAccount bit,
	constraint pk_UserBank PRIMARY KEY (userId, bankId)
)
