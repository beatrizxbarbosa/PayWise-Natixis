DELETE FROM UserBank
DELETE FROM Transactions
DELETE FROM Wallet
DELETE FROM Notifications
DELETE FROM Users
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

--Users

INSERT INTO Users (firstName, lastName, dateOfBirth, nif, userName, email, phone, passwordHash, userRole, userStatus) 
VALUES 
('Bunni', 'Dobbings', '1995-05-20', '233154987', 'Bunni Dobbings', 'bdobbings0@canalblog.com', '+351 913155962', '$2a$04$SEU15w7m2F4vvrLLYZ7KhOAi7wDOfy0NFHNDVqFEqIcDXn0WLDorW', 0, 1),
('Rickie', 'Deschelle', '1988-11-03', '241587369', 'Rickie Deschelle', 'rdeschelle1@amazon.com', '+351 933520904', '$2a$04$COfYY6mt7ku.LTAhXcytWOBhYOryJjp7RhY/E8eWxhP/hBJdy/CWu', 1, 0),
('Mead', 'Freckelton', '2001-02-14', '258741369', 'Mead Freckelton', 'mfreckelton2@prweb.com', '+351 956833519', '$2a$04$j16UF.Qb6gqc/HKCppy5qOLrMPbn8x1jJZO/bZ/qQArbcYTdfyuM.', 0, 0),
('Sioux', 'Stickens', '1999-07-30', '263547891', 'Sioux Stickens', 'sstickens3@addtoany.com', '+351 959692675', '$2a$04$gvSOnmo0Y8cMuyvOW93A7e5zuu10evmw4qZXY9ccK9ne9nRoIm5Vi', 1, 1),
('Jeannette', 'Manston', '1992-09-12', '271852369', 'Jeannette Manston', 'jmanston4@bbb.org', '+351 921509127', '$2a$04$Xp.KnDXacQpRDIfML.mBGueT9jxjEIsJraxOpHojZOzU6kxBq..s6', 0, 0),
('Dorian', 'Trunchion', '1985-04-25', '283654719', 'Dorian Trunchion', 'dtrunchion5@google.cn', '+351 962292155', '$2a$04$QvhnPgSoGGcq.3BMfc0MyOwhdYXukpaAnELIIuxeH.IGuC0WT9PkO', 1, 1),
('Dave', 'Franklin', '1990-01-15', '294563178', 'Dave Franklin', 'dfranklin6@usgs.gov', '+351 952012193', '$2a$04$8dLV6hgZHLNMOqmFMu9aK.Aet9f3gPCekpjLnxf0Q1ZSyzkkQEeTC', 1, 1),
('Rob', 'Seymer', '2003-06-08', '215478963', 'Rob Seymer', 'rseymer7@google.com.au', '+351 962048925', '$2a$04$AEQ4qE5waQjXKJbzMjpekeMNDd5S8YnnHU9rYFV2Bq9DL5Mc7yjVe', 0, 0),
('Electra', 'Macy', '1998-08-19', '228963147', 'Electra Macy', 'emacy8@yellowpages.com', '+351 994500589', '$2a$04$mw2CXGrPP2ggwRzMhMltV.ToJTHDbYbcPWLKAA5hufzgUhgXdxFjK', 0, 1),
('Nate', 'Crookes', '1991-12-01', '239874561', 'Nate Crookes', 'ncrookes9@upenn.edu', '+351 924370763', '$2a$04$EuN/dmpynqM24m/omXaGIerDR9QaXbwyPiKmzNKxrVZahAFob/EaS', 1, 2),
('Zorina', 'Timothy', '1996-03-22', '247852369', 'Zorina Timothy', 'ztimothya@chicagotribune.com', '+351 936925534', '$2a$04$3Wg4dZ72GeCdCGTOzoRx..fQW7S3CDvEBsV3LHo9PzlzafBYcLRrC', 0, 0),
('Frederigo', 'Radmer', '1987-10-11', '256314789', 'Frederigo Radmer', 'fradmerb@barnesandnoble.com', '+351 964719568', '$2a$04$c18FuOSyDYElcs3FDaICxeKfeTeBxfUZb.m/dM3qGd8tksRZLgtNK', 1, 1),
('Adan', 'Whitnall', '1993-05-05', '264789123', 'Adan Whitnall', 'awhitnallc@tamu.edu', '+351 973635034', '$2a$04$rVGauYtVLS8HNaW6pwhpZuY.cO7Al/pADGb82QZp8g6/Dt9eeQLTO', 1, 1),
('Tad', 'Dulany', '2000-08-17', '275896321', 'Tad Dulany', 'tdulanyd@reddit.com', '+351 924769130', '$2a$04$alBp6j1p84HADkVD42F4qe9z8miwDnFuTcllsyJidXmNJqsz.Y6IO', 1, 0),
('Addy', 'Gainforth', '1997-04-02', '286953214', 'Addy Gainforth', 'againforthe@ask.com', '+351 943162774', '$2a$04$rZ0gKZhxt23StlNogRejdufAGXZJHACK4Gz3xFxMlasaA9DyGJEZ6', 1, 1),
('Amerigo', 'Bottrell', '1989-06-28', '297145836', 'Amerigo Bottrell', 'abottrellf@ihg.com', '+351 946348149', '$2a$04$U/YR0ugs16imL/ym877By.sgHybecz7I1te9dW2Uo0cO30keGwiDm', 1, 0),
('Joya', 'Duckers', '2002-11-13', '218369745', 'Joya Duckers', 'jduckersg@free.fr', '+351 963071521', '$2a$04$Hbh6UelLDW5UM0BMjsiXMuNjq3y9BWyGiGh1WqtSMULgllVbfwAWC', 0, 2),
('Efren', 'Renahan', '1994-07-07', '229478513', 'Efren Renahan', 'erenahanh@state.tx.us', '+351 952318857', '$2a$04$eXVxnmD8wC9ucKp/5.bPOO0n40V/W2zc4GBAyrxcTG.tXzTzmLxqC', 0, 1),
('Wynny', 'Boij', '1999-10-31', '231589647', 'Wynny Boij', 'wboiji@youtube.com', '+351 967179805', '$2a$04$rJ1pbXitVhTzX3IaW5rGtOk6qSPuRVgJQGgJg.Hk7laH5UWwirdxC', 0, 1),
('Elisha', 'Niles', '1986-12-24', '242691758', 'Elisha Niles', 'enilesj@geocities.com', '+351 922551940', '$2a$04$XF1EE8TaY03MdCNFMW9SLexGzPHxdpN.5xcRfzxQ8ez8chQOhJCw6', 1, 2);


--Notifications

insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Blocked', '2025-07-04', 0, 0, 12);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Active', '2025-07-19', 0, 3, 13);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Blocked', '2025-07-05', 0, 1, 12);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Active', '2025-07-12', 0, 0, 10);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Active', '2025-07-14', 0, 1, 8);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Blocked', '2025-07-18', 0, 2, 8);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Blocked', '2025-07-12', 1, 1, 8);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Disabled', '2025-07-19', 0, 1, 5);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Active', '2025-07-09', 0, 3, 17);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Active', '2025-07-16', 0, 3, 15);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Active', '2025-07-12', 1, 1, 11);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Blocked', '2025-07-10', 1, 2, 8);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Active', '2025-07-15', 1, 2, 12);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Blocked', '2025-07-15', 0, 1, 10);
insert into Notifications (notificationMessage, notificationDate, notificationStatus, notificationType, userId) values ('Active', '2025-07-06', 0, 0, 5);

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

--Transactions

insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-10', '2025-07-10', -85.50, 41, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-02', '2025-07-02', -150.00, 2, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-15', '2025-07-15', 75.20, 91, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-11', '2025-07-11', -49.90, 73, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -25.00, 47, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-04', '2025-07-04', 500.00, 62, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-07', '2025-07-07', 150.00, 68, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-15', '2025-07-15', -200.75, 52, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-12', '2025-07-12', -120.00, 34, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-02', '2025-07-02', -75.00, 93, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -90.50, 24, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-08', '2025-07-08', 45.00, 29, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-11', '2025-07-11', -300.00, 22, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-11', '2025-07-11', 1000.00, 44, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-01', '2025-07-01', -19.99, 91, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -99.90, 43, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -250.00, 6, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-04', '2025-07-04', -50.00, 24, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-10', '2025-07-10', 2000.00, 12, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-03', '2025-07-03', -180.00, 84, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-05', '2025-07-05', -45.60, 74, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -80.00, 71, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-02', '2025-07-02', 350.00, 12, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-13', '2025-07-13', 30.00, 77, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-15', '2025-07-15', -280.00, 2, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -55.50, 100, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-04', '2025-07-04', 15.50, 52, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', 60.00, 17, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', 88.00, 11, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-10', '2025-07-10', 12.99, 74, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-04', '2025-07-04', 750.00, 72, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-07', '2025-07-07', 95.00, 60, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -570.00, 85, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-05', '2025-07-05', 52.00, 25, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-01', '2025-07-01', -200.00, 39, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-14', '2025-07-14', -945.80, 4, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-08', '2025-07-08', -920.00, 13, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-04', '2025-07-04', 520.50, 21, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-08', '2025-07-08', -210.40, 85, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -44.90, 61, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-04', '2025-07-04', -160.00, 63, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-10', '2025-07-10', 870.00, 6, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -930.00, 62, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-02', '2025-07-02', 145.30, 67, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-10', '2025-07-10', -730.50, 25, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-10', '2025-07-10', 69.90, 90, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-04', '2025-07-04', -68.80, 22, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -870.00, 58, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-05', '2025-07-05', -76.25, 73, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-10', '2025-07-10', 31.70, 90, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-05', '2025-07-05', 110.00, 70, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-12', '2025-07-12', -480.00, 12, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-10', '2025-07-10', 60.00, 17, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-04', '2025-07-04', -280.90, 14, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-13', '2025-07-13', 198.24, 56, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-05', '2025-07-05', 640.00, 34, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-01', '2025-07-01', 530.00, 26, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-14', '2025-07-14', 480.00, 86, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', 33.00, 94, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', 510.00, 96, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-11', '2025-07-11', -38.17, 71, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-12', '2025-07-12', -650.00, 79, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-05', '2025-07-05', 280.50, 98, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-02', '2025-07-02', 240.00, 89, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-10', '2025-07-10', -91.00, 48, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-13', '2025-07-13', -900.00, 47, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-02', '2025-07-02', 10.59, 47, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-12', '2025-07-12', 300.00, 1, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-14', '2025-07-14', -105.35, 57, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-14', '2025-07-14', -12.10, 39, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', 430.00, 58, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-09', '2025-07-09', -59.68, 97, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-10', '2025-07-10', -890.00, 75, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -24.70, 96, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-02', '2025-07-02', -216.34, 80, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-11', '2025-07-11', 600.00, 85, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-13', '2025-07-13', -270.00, 10, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-06', '2025-07-06', 92.05, 78, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-12', '2025-07-12', 81.90, 78, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -43.75, 46, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -580.00, 64, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-02', '2025-07-02', -55.78, 100, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-04', '2025-07-04', 85.48, 16, 4);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-01', '2025-07-01', -410.00, 86, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-08', '2025-07-08', -280.37, 46, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-11', '2025-07-11', 318.50, 23, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-07', '2025-07-07', -89.99, 27, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-07', '2025-07-07', -74.36, 100, 3);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-13', '2025-07-13', -617.34, 37, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-14', '2025-07-14', 620.00, 18, 0);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -930.00, 21, 1);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-16', '2025-07-16', -460.33, 74, 2);
insert into Transactions (transactionDate, paymentDate, amount, walletId, transactionType) values ('2025-07-06', '2025-07-06', -439.14, 39, 1)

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
