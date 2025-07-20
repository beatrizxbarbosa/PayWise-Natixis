--CREATE DATABASE PayWise

DROP TABLE IF EXISTS UserBank
DROP TABLE IF EXISTS Transactions
DROP TABLE IF EXISTS Wallet
DROP TABLE IF EXISTS Notifications
DROP TABLE IF EXISTS Users
DROP TABLE IF EXISTS Bank

CREATE TABLE Bank (
	bankId int IDENTITY(1,1) PRIMARY KEY,
	bankName varchar(150) NOT NULL,
	bankLocation varchar(150),
	phone varchar(100)
)

CREATE TABLE Users (
    userId int IDENTITY(1,1) PRIMARY KEY,
    userName varchar(50) NOT NULL,
	firstName varchar(100) NOT NULL,
	lastName varchar(100) NOT NULL,
	dateOfBirth date NOT NULL,
	nif varchar(9) NULL,
    email varchar(150) UNIQUE NOT NULL,
    phone varchar(100) NULL, 
    passwordHash varchar(150) NOT NULL,
    userRole INT NOT NULL DEFAULT 1
        CONSTRAINT CK_Users_UserRole CHECK (userRole IN (0, 1)),
    userStatus INT NOT NULL DEFAULT 0
        CONSTRAINT CK_Users_UserStatus CHECK (userStatus IN (0, 1, 2)),
	CONSTRAINT CK_Users_Nif_NotEmpty CHECK (nif IS NULL OR LTRIM(RTRIM(nif)) <> '')
);

CREATE UNIQUE INDEX IX_Users_Phone_NotNull
ON Users (phone)
WHERE phone IS NOT NULL;

CREATE UNIQUE INDEX IX_Users_Nif_NotNull
ON Users (nif)
WHERE nif IS NOT NULL;

CREATE TABLE Notifications (
	notificationId int IDENTITY(1,1) PRIMARY KEY,
	notificationMessage varchar(30) NOT NULL,
	notificationDate date NOT NULL,
	notificationStatus bit NOT NULL,
	notificationType int NOT NULL
        CONSTRAINT CK_Notifications_NotificationType CHECK (notificationType IN (0, 1, 2, 3)),
	userId int Foreign Key (userId) references Users(userId)
)

CREATE TABLE Wallet (
	walletId int IDENTITY(1,1) PRIMARY KEY,
	balance decimal(10,2) NOT NULL,
	userId int Foreign Key (userId) references Users(userId)
)

-- System wallet (for Deposits, Payments, and Refunds)
SET IDENTITY_INSERT Wallet ON;

INSERT INTO Wallet (walletId, userId, balance) 
VALUES (-1, NULL, 0);

SET IDENTITY_INSERT Wallet OFF;

CREATE TABLE Transactions (
    transactionId int IDENTITY(1,1) PRIMARY KEY,
    transactionDate date NOT NULL,
    amount decimal(10,2) NOT NULL,
    transactionType int NOT NULL
        CONSTRAINT CK_Transactions_TransactionType CHECK (transactionType IN (0, 1, 2, 3, 4)),
    senderWalletId int NOT NULL Foreign Key references Wallet(walletId),
    recipientWalletId int NULL Foreign Key references Wallet(walletId)
);

CREATE TABLE UserBank (
	userId int Foreign Key (userId) references Users(userId),
	bankId int Foreign Key (bankId) references Bank(bankId),
	creationDate date,
	isMainAccount bit,
	CONSTRAINT pk_UserBank PRIMARY KEY (userId, bankId)
)
