DELETE FROM UserBank
DELETE FROM Transactions
DELETE FROM TransactionType
DELETE FROM Wallet
DELETE FROM Notifications
DELETE FROM NotificationType
DELETE FROM Users
DELETE FROM UserRole
DELETE FROM UserStatus
DELETE FROM Bank

-- BANK

insert into Bank (bankName, bankLocation, phone) values ('COMPASS BANCA SPA', 'VIA CALDERA, 21', '+351 986064348');
insert into Bank (bankName, bankLocation, phone) values ('CITIZENS NATIONAL BANK', 'P O BOX 717', '+351 910309486');
insert into Bank (bankName, bankLocation, phone) values ('BANCO BPM SOCIETA'' PER AZIONI', 'PIAZZA FILIPPO MEDA 4', '+351 971738773');
insert into Bank (bankName, bankLocation, phone) values ('Raiffeisenbank Region Baden eGen', 'Raiffeisenplatz, 1', '+351 950699532');
insert into Bank (bankName, bankLocation, phone) values ('VR-Bank Altenburger Land eG', 'Altenburger Straße 13', '+351 966110853');
insert into Bank (bankName, bankLocation, phone) values ('CENTRAL BANK', '300 W VINE ST', '+351 941438941');
insert into Bank (bankName, bankLocation, phone) values ('BANCA DEL PIEMONTE S.P.A.', 'VIA CERNAIA, 7', '+351 903081476');
insert into Bank (bankName, bankLocation, phone) values ('Banco de Investimento Global SA, Sucursal en España', 'CL VELÁZQUEZ, 74', '+351 961860049');
insert into Bank (bankName, bankLocation, phone) values ('Raiffeisenlandesbank Oberösterreich Aktiengesellschaft', 'Europaplatz, 1a', '+351 913686358');
insert into Bank (bankName, bankLocation, phone) values ('REGIONS BANK', 'PO BOX 681', '+351 982303118');
insert into Bank (bankName, bankLocation, phone) values ('Magyar Export-Import Bank Zártkörûen Mûködõ Rt.', 'Nagymező u. 46-48.', '+351 980047491');
insert into Bank (bankName, bankLocation, phone) values ('Crédit Agricole S.A.', '12 PLACE DES ETATS UNIS', '+351 952432883');
insert into Bank (bankName, bankLocation, phone) values ('COMMUNITY NATIONAL BANK', '4811 US ROUTE 5', '+351 992804974');
insert into Bank (bankName, bankLocation, phone) values ('Raiffeisenbank HessenNord eG', 'Burgstraße 28-30', '+351 971919693');
insert into Bank (bankName, bankLocation, phone) values ('HSBC BANK', 'EAST PLAZA', '+351 914465228');
insert into Bank (bankName, bankLocation, phone) values ('Saint Raphael''s Garda Credit Union Limited', 'Saint Raphael''s House, 1-2 Fox and Geese, Naas Road,', '+351 944140108');
insert into Bank (bankName, bankLocation, phone) values ('Bank Julius Bär Deutschland AG', 'An der Welle 1', '+351 923579272');
insert into Bank (bankName, bankLocation, phone) values ('JPMORGAN CHASE', '2ND FLOOR', '+351 930794547');
insert into Bank (bankName, bankLocation, phone) values ('WELLS FARGO BANK', 'MAC N9301-041', '+351 956481065');
insert into Bank (bankName, bankLocation, phone) values ('CHEMICAL BANK', '333 E MAIN ST', '+351 901610021');

--UserStatus

insert into UserStatus (statusType) values ('Active');
insert into UserStatus (statusType) values ('Blocked');
insert into UserStatus (statusType) values ('Disabled');

--UserRole

insert into UserRole (roleType) values ('Admin');
insert into UserRole (roleType) values ('User');

--Users

insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Bunni Dobbings', 'bdobbings0@canalblog.com', '+351 913155962', '$2a$04$SEU15w7m2F4vvrLLYZ7KhOAi7wDOfy0NFHNDVqFEqIcDXn0WLDorW', 3, 2);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Rickie Deschelle', 'rdeschelle1@amazon.com', '+351 933520904', '$2a$04$COfYY6mt7ku.LTAhXcytWOBhYOryJjp7RhY/E8eWxhP/hBJdy/CWu', 2, 1);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Mead Freckelton', 'mfreckelton2@prweb.com', '+351 956833519', '$2a$04$j16UF.Qb6gqc/HKCppy5qOLrMPbn8x1jJZO/bZ/qQArbcYTdfyuM.', 1, 1);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Sioux Stickens', 'sstickens3@addtoany.com', '+351 959692675', '$2a$04$gvSOnmo0Y8cMuyvOW93A7e5zuu10evmw4qZXY9ccK9ne9nRoIm5Vi', 2, 2);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Jeannette Manston', 'jmanston4@bbb.org', '+351 921509127', '$2a$04$Xp.KnDXacQpRDIfML.mBGueT9jxjEIsJraxOpHojZOzU6kxBq..s6', 1, 1);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Dorian Trunchion', 'dtrunchion5@google.cn', '+351 962292155', '$2a$04$QvhnPgSoGGcq.3BMfc0MyOwhdYXukpaAnELIIuxeH.IGuC0WT9PkO', 3, 1);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Dave Franklin', 'dfranklin6@usgs.gov', '+351 952012193', '$2a$04$8dLV6hgZHLNMOqmFMu9aK.Aet9f3gPCekpjLnxf0Q1ZSyzkkQEeTC', 3, 1);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Rob Seymer', 'rseymer7@google.com.au', '+351 962048925', '$2a$04$AEQ4qE5waQjXKJbzMjpekeMNDd5S8YnnHU9rYFV2Bq9DL5Mc7yjVe', 2, 2);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Electra Macy', 'emacy8@yellowpages.com', '+351 994500589', '$2a$04$mw2CXGrPP2ggwRzMhMltV.ToJTHDbYbcPWLKAA5hufzgUhgXdxFjK', 2, 2);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Nate Crookes', 'ncrookes9@upenn.edu', '+351 924370763', '$2a$04$EuN/dmpynqM24m/omXaGIerDR9QaXbwyPiKmzNKxrVZahAFob/EaS', 2, 2);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Zorina Timothy', 'ztimothya@chicagotribune.com', '+351 936925534', '$2a$04$3Wg4dZ72GeCdCGTOzoRx..fQW7S3CDvEBsV3LHo9PzlzafBYcLRrC', 2, 2);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Frederigo Radmer', 'fradmerb@barnesandnoble.com', '+351 964719568', '$2a$04$c18FuOSyDYElcs3FDaICxeKfeTeBxfUZb.m/dM3qGd8tksRZLgtNK', 3, 2);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Adan Whitnall', 'awhitnallc@tamu.edu', '+351 973635034', '$2a$04$rVGauYtVLS8HNaW6pwhpZuY.cO7Al/pADGb82QZp8g6/Dt9eeQLTO', 2, 1);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Tad Dulany', 'tdulanyd@reddit.com', '+351 924769130', '$2a$04$alBp6j1p84HADkVD42F4qe9z8miwDnFuTcllsyJidXmNJqsz.Y6IO', 1, 2);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Addy Gainforth', 'againforthe@ask.com', '+351 943162774', '$2a$04$rZ0gKZhxt23StlNogRejdufAGXZJHACK4Gz3xFxMlasaA9DyGJEZ6', 2, 1);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Amerigo Bottrell', 'abottrellf@ihg.com', '+351 946348149', '$2a$04$U/YR0ugs16imL/ym877By.sgHybecz7I1te9dW2Uo0cO30keGwiDm', 1, 2);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Joya Duckers', 'jduckersg@free.fr', '+351 963071521', '$2a$04$Hbh6UelLDW5UM0BMjsiXMuNjq3y9BWyGiGh1WqtSMULgllVbfwAWC', 3, 2);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Efren Renahan', 'erenahanh@state.tx.us', '+351 952318857', '$2a$04$eXVxnmD8wC9ucKp/5.bPOO0n40V/W2zc4GBAyrxcTG.tXzTzmLxqC', 3, 1);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Wynny Boij', 'wboiji@youtube.com', '+351 967179805', '$2a$04$rJ1pbXitVhTzX3IaW5rGtOk6qSPuRVgJQGgJg.Hk7laH5UWwirdxC', 2, 1);
insert into Users (userName, email, phone, passwordHash, statusId, roleId) values ('Elisha Niles', 'enilesj@geocities.com', '+351 922551940', '$2a$04$XF1EE8TaY03MdCNFMW9SLexGzPHxdpN.5xcRfzxQ8ez8chQOhJCw6', 2, 2);

--NotificationType

insert into NotificationType (notificationType) values ('Fraud');
insert into NotificationType (notificationType) values ('Transaction');
insert into NotificationType (notificationType) values ('LowBalance');
insert into NotificationType (notificationType) values ('ExtremeBalance');

--Notifications

insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Blocked', '2025-07-04', 0, 4, 12);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Active', '2025-07-19', 0, 3, 13);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Blocked', '2025-07-05', 0, 1, 12);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Active', '2025-07-12', 0, 4, 10);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Active', '2025-07-14', 0, 1, 8);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Blocked', '2025-07-18', 0, 2, 8);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Blocked', '2025-07-12', 1, 1, 8);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Disabled', '2025-07-19', 0, 1, 5);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Active', '2025-07-09', 0, 3, 17);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Active', '2025-07-16', 0, 3, 15);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Active', '2025-07-12', 1, 1, 11);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Blocked', '2025-07-10', 1, 2, 8);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Active', '2025-07-15', 1, 2, 12);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Blocked', '2025-07-15', 0, 1, 10);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationTypeId, userid) values ('Active', '2025-07-06', 0, 4, 5);

--Wallet

insert into Wallet (balance, userId) values (314439.21, 3);
insert into Wallet (balance, userId) values (966071.87, 13);
insert into Wallet (balance, userId) values (626132.38, 15);
insert into Wallet (balance, userId) values (902380.69, 8);
insert into Wallet (balance, userId) values (929317.92, 9);
insert into Wallet (balance, userId) values (870517.16, 16);
insert into Wallet (balance, userId) values (66503.8, 13);
insert into Wallet (balance, userId) values (57086.19, 15);
insert into Wallet (balance, userId) values (57420.62, 7);
insert into Wallet (balance, userId) values (588369.15, 17);
insert into Wallet (balance, userId) values (271375.17, 12);
insert into Wallet (balance, userId) values (53391.29, 13);
insert into Wallet (balance, userId) values (12913.88, 13);
insert into Wallet (balance, userId) values (181591.6, 16);
insert into Wallet (balance, userId) values (751495.48, 16);
insert into Wallet (balance, userId) values (898917.61, 8);
insert into Wallet (balance, userId) values (533480.45, 17);
insert into Wallet (balance, userId) values (347588.1, 3);
insert into Wallet (balance, userId) values (435635.82, 9);
insert into Wallet (balance, userId) values (970106.31, 3);
insert into Wallet (balance, userId) values (509090.94, 8);
insert into Wallet (balance, userId) values (974498.79, 18);
insert into Wallet (balance, userId) values (20007.08, 8);
insert into Wallet (balance, userId) values (761852.04, 7);
insert into Wallet (balance, userId) values (589077.05, 7);
insert into Wallet (balance, userId) values (217674.74, 15);
insert into Wallet (balance, userId) values (670172.24, 2);
insert into Wallet (balance, userId) values (504304.67, 8);
insert into Wallet (balance, userId) values (84848.55, 5);
insert into Wallet (balance, userId) values (694684.0, 12);
insert into Wallet (balance, userId) values (679407.24, 10);
insert into Wallet (balance, userId) values (837416.76, 2);
insert into Wallet (balance, userId) values (254617.0, 1);
insert into Wallet (balance, userId) values (287747.94, 5);
insert into Wallet (balance, userId) values (894002.7, 6);
insert into Wallet (balance, userId) values (209344.03, 18);
insert into Wallet (balance, userId) values (836568.47, 16);
insert into Wallet (balance, userId) values (154704.13, 18);
insert into Wallet (balance, userId) values (274324.17, 4);
insert into Wallet (balance, userId) values (686592.42, 3);
insert into Wallet (balance, userId) values (247614.78, 13);
insert into Wallet (balance, userId) values (145047.65, 1);
insert into Wallet (balance, userId) values (287587.26, 14);
insert into Wallet (balance, userId) values (303037.37, 20);
insert into Wallet (balance, userId) values (882285.22, 17);
insert into Wallet (balance, userId) values (588917.81, 5);
insert into Wallet (balance, userId) values (75849.45, 14);
insert into Wallet (balance, userId) values (44428.12, 17);
insert into Wallet (balance, userId) values (36815.14, 16);
insert into Wallet (balance, userId) values (223953.2, 6);
insert into Wallet (balance, userId) values (222493.99, 5);
insert into Wallet (balance, userId) values (248011.69, 15);
insert into Wallet (balance, userId) values (766726.26, 12);
insert into Wallet (balance, userId) values (104978.6, 18);
insert into Wallet (balance, userId) values (54873.05, 17);
insert into Wallet (balance, userId) values (382470.99, 14);
insert into Wallet (balance, userId) values (880101.22, 17);
insert into Wallet (balance, userId) values (469961.97, 13);
insert into Wallet (balance, userId) values (154837.54, 15);
insert into Wallet (balance, userId) values (499499.97, 9);
insert into Wallet (balance, userId) values (99978.89, 6);
insert into Wallet (balance, userId) values (29693.22, 17);
insert into Wallet (balance, userId) values (771318.87, 20);
insert into Wallet (balance, userId) values (601221.22, 3);
insert into Wallet (balance, userId) values (714797.18, 8);
insert into Wallet (balance, userId) values (656950.36, 7);
insert into Wallet (balance, userId) values (265916.9, 5);
insert into Wallet (balance, userId) values (195245.04, 15);
insert into Wallet (balance, userId) values (900145.06, 18);
insert into Wallet (balance, userId) values (348998.31, 20);
insert into Wallet (balance, userId) values (3391.39, 8);
insert into Wallet (balance, userId) values (823486.19, 8);
insert into Wallet (balance, userId) values (824642.51, 1);
insert into Wallet (balance, userId) values (145129.87, 13);
insert into Wallet (balance, userId) values (336951.37, 2);
insert into Wallet (balance, userId) values (930329.08, 6);
insert into Wallet (balance, userId) values (220365.68, 4);
insert into Wallet (balance, userId) values (136618.47, 16);
insert into Wallet (balance, userId) values (862307.76, 20);
insert into Wallet (balance, userId) values (153198.7, 1);
insert into Wallet (balance, userId) values (710311.55, 13);
insert into Wallet (balance, userId) values (983308.41, 6);
insert into Wallet (balance, userId) values (559755.34, 12);
insert into Wallet (balance, userId) values (646313.1, 13);
insert into Wallet (balance, userId) values (87777.58, 16);
insert into Wallet (balance, userId) values (605269.89, 5);
insert into Wallet (balance, userId) values (384294.73, 19);
insert into Wallet (balance, userId) values (531642.98, 6);
insert into Wallet (balance, userId) values (65885.52, 16);
insert into Wallet (balance, userId) values (698176.28, 10);
insert into Wallet (balance, userId) values (426588.75, 6);
insert into Wallet (balance, userId) values (337410.2, 16);
insert into Wallet (balance, userId) values (969999.77, 3);
insert into Wallet (balance, userId) values (596793.38, 17);
insert into Wallet (balance, userId) values (847731.7, 15);
insert into Wallet (balance, userId) values (830341.87, 16);
insert into Wallet (balance, userId) values (359116.22, 1);
insert into Wallet (balance, userId) values (661618.82, 7);
insert into Wallet (balance, userId) values (251570.7, 18);
insert into Wallet (balance, userId) values (345546.12, 15);

--TransactionType

insert into TransactionType (transactionType) values ('Deposit');
insert into TransactionType (transactionType) values ('Withdrawal');
insert into TransactionType (transactionType) values ('Transfer');
insert into TransactionType (transactionType) values ('Payment');
insert into TransactionType (transactionType) values ('Refund');

--Transactions

insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-06', '2025-07-16', 821748.58, 41, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-17', '2025-07-02', 210115.26, 2, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-29', '2025-07-19', 705514.06, 91, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-30', '2025-07-11', 550360.62, 73, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-21', '2025-07-16', 47565.5, 47, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-11', '2025-07-04', 758565.54, 62, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-09', '2025-07-07', 1232.85, 68, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-03', '2025-07-15', 489904.1, 52, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-23', '2025-07-12', 132790.25, 34, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-11', '2025-07-02', 825038.05, 93, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-17', '2025-07-18', 619001.58, 24, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-19', '2025-07-08', 836920.28, 29, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-28', '2025-07-11', 889105.1, 22, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-07', '2025-07-11', 287493.25, 44, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-02', '2025-07-01', 350806.45, 91, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-04', '2025-07-19', 984399.0, 43, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-07', '2025-07-19', 708109.09, 6, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-11', '2025-07-04', 818827.65, 24, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-14', '2025-07-10', 669205.01, 12, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-29', '2025-07-03', 351762.04, 84, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-28', '2025-07-05', 314206.03, 74, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-23', '2025-07-17', 861729.88, 71, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-10', '2025-07-02', 384813.39, 12, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-16', '2025-07-13', 260512.19, 77, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-09', '2025-07-15', 289354.7, 2, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-11', '2025-07-16', 565645.65, 100, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-22', '2025-07-04', 33115.88, 52, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-23', '2025-07-17', 465396.95, 17, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-11', '2025-07-16', 777824.01, 11, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-01', '2025-07-10', 83839.03, 74, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-30', '2025-07-04', 764531.15, 72, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-28', '2025-07-07', 93241.75, 60, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-09', '2025-07-19', 572191.52, 85, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-05', '2025-07-05', 522493.82, 25, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-23', '2025-07-01', 207762.27, 39, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-07', '2025-07-14', 945214.68, 4, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-10', '2025-07-08', 920345.78, 13, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-12', '2025-07-04', 520592.44, 21, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-12', '2025-07-08', 211368.48, 85, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-02', '2025-07-16', 443974.2, 61, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-19', '2025-07-04', 167546.39, 63, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-16', '2025-07-10', 872246.98, 6, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-03', '2025-07-16', 934178.96, 62, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-04', '2025-07-02', 145382.8, 67, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-13', '2025-07-10', 734788.57, 25, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-13', '2025-07-10', 693356.73, 90, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-01', '2025-07-04', 688504.67, 22, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-29', '2025-07-16', 877537.58, 58, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-10', '2025-07-05', 76256.69, 73, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-10', '2025-07-10', 317778.24, 90, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-23', '2025-07-05', 111538.99, 70, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-13', '2025-07-12', 486555.19, 12, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-20', '2025-07-10', 59482.41, 17, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-22', '2025-07-04', 288375.96, 14, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-19', '2025-07-13', 198241.53, 56, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-01', '2025-07-05', 639823.48, 34, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-20', '2025-07-01', 534947.31, 26, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-09', '2025-07-14', 479563.44, 86, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-09', '2025-07-16', 32955.9, 94, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-26', '2025-07-16', 513321.06, 96, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-26', '2025-07-11', 381723.39, 71, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-16', '2025-07-12', 654099.98, 79, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-09', '2025-07-05', 282754.57, 98, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-16', '2025-07-02', 240162.77, 89, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-16', '2025-07-10', 91092.07, 48, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-19', '2025-07-13', 904615.49, 47, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-09', '2025-07-02', 105907.24, 47, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-02', '2025-07-12', 302636.59, 1, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-16', '2025-07-14', 105350.61, 57, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-24', '2025-07-14', 12109.33, 39, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-01', '2025-07-16', 431836.09, 58, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-12', '2025-07-09', 596838.92, 97, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-02', '2025-07-10', 896558.79, 75, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-05', '2025-07-16', 240770.41, 96, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-24', '2025-07-02', 216341.97, 80, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-13', '2025-07-11', 609528.79, 85, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-31', '2025-07-13', 273105.89, 10, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-29', '2025-07-06', 920578.98, 78, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-18', '2025-07-12', 819000.17, 78, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-05', '2025-07-18', 437591.98, 46, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-20', '2025-07-18', 586127.99, 64, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-10', '2025-07-02', 55786.23, 100, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-21', '2025-07-04', 854861.18, 16, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-07', '2025-07-01', 418387.79, 86, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-02', '2025-07-08', 280371.25, 46, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-07', '2025-07-11', 318581.53, 23, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-28', '2025-07-07', 889992.79, 27, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-22', '2025-07-07', 74362.18, 100, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-16', '2025-07-13', 617348.83, 37, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-19', '2025-07-14', 623882.5, 18, 5);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-21', '2025-07-17', 937872.15, 21, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-23', '2025-07-18', 466341.33, 74, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-20', '2025-07-06', 439142.89, 39, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-09', '2025-07-17', 392385.58, 43, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-06-25', '2025-07-03', 867918.8, 30, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-04', '2025-07-19', 487196.62, 89, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-23', '2025-07-08', 759734.86, 13, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-01', '2025-07-04', 309892.32, 54, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-04-22', '2025-07-16', 124524.6, 9, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionTypeId) values ('2025-05-27', '2025-07-03', 105422.31, 37, 5);

--UserBank

insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (6, 2, '2017-05-26', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (3, 4, '1999-07-28', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (10, 5, '2006-05-29', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (14, 18, '2006-02-16', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (3, 8, '2021-12-20', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (9, 14, '2006-10-01', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (17, 9, '2003-12-12', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (18, 15, '2000-12-12', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (19, 6, '2002-03-12', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (1, 1, '2003-09-24', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (9, 1, '2004-09-30', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (9, 4, '2007-05-07', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (15, 4, '2022-04-12', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (20, 20, '2013-07-21', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (9, 18, '2016-10-24', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (11, 2, '2016-11-21', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (8, 10, '2019-05-21', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (6, 13, '2023-06-19', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (5, 10, '2021-05-15', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (1, 4, '2022-05-30', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (7, 6, '2002-02-15', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (4, 3, '1999-11-15', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (17, 3, '2011-06-04', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (7, 18, '2004-11-24', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (20, 12, '2008-12-19', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (9, 2, '2023-03-01', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (6, 7, '2002-04-28', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (20, 8, '2005-08-29', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (5, 8, '2017-09-17', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (2, 15, '2011-03-15', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (8, 15, '2022-03-13', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (9, 19, '2006-11-24', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (10, 6, '2017-08-01', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (16, 20, '2011-10-26', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (17, 15, '2011-07-23', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (3, 15, '2008-04-27', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (7, 9, '2020-09-09', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (4, 17, '2012-09-07', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (19, 2, '2023-12-16', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (5, 12, '2004-11-11', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (15, 15, '2017-04-05', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (14, 6, '2006-10-31', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (17, 14, '2005-09-02', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (6, 18, '2020-09-10', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (18, 18, '2016-03-10', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (3, 7, '2023-02-24', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (4, 5, '2024-08-04', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (2, 4, '2012-11-19', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (14, 10, '2019-09-25', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (18, 1, '2006-05-12', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (14, 5, '2022-11-15', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (4, 4, '2002-06-18', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (12, 17, '2022-08-02', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (5, 20, '2013-10-01', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (18, 4, '2012-05-01', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (20, 5, '2001-01-08', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (19, 15, '2003-11-09', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (11, 14, '2005-06-26', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (9, 11, '2022-03-04', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (13, 12, '1999-07-22', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (12, 9, '2015-12-10', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (8, 5, '2021-12-08', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (2, 5, '2012-12-21', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (15, 3, '2012-10-10', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (8, 20, '2010-03-30', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (1, 14, '2020-08-29', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (17, 17, '2017-07-28', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (15, 17, '2000-07-28', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (18, 5, '2013-09-27', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (8, 18, '2024-11-05', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (16, 4, '2024-03-22', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (3, 10, '2016-10-10', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (1, 9, '2010-05-10', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (11, 11, '2003-02-21', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (20, 14, '2011-01-17', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (16, 14, '2003-02-03', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (2, 8, '2014-11-13', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (2, 19, '2000-04-11', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (12, 19, '2009-04-23', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (9, 7, '2013-04-27', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (7, 2, '2020-06-07', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (18, 3, '2025-04-17', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (3, 13, '2023-10-02', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (17, 2, '2011-09-02', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (11, 13, '2013-10-15', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (13, 7, '2025-04-17', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (18, 13, '2021-11-03', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (11, 4, '2019-03-11', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (15, 2, '2020-10-14', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (4, 11, '2022-08-30', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (11, 9, '2014-06-18', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (8, 1, '2015-08-21', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (14, 9, '2005-03-14', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (19, 19, '2006-05-20', 0);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (18, 10, '2002-09-29', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (7, 15, '2020-02-26', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (3, 5, '2014-02-09', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (12, 12, '2012-01-09', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (12, 14, '2012-07-29', 1);
insert into UserBank (userId, bankId, creationDate, IsMainAccount) values (20, 18, '2016-03-23', 0);
