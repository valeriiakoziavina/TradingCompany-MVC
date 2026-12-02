/*
    Перестворення бази TradingCompany: 5 таблиць замість 8.
    Видаляються: OrderItems, Products, Roles.
    Users: RoleId -> Role (0 = Клієнт, 1 = Менеджер доставки) + Login, PasswordHash, PasswordSalt.

    УВАГА: скрипт видаляє всі таблиці разом з даними і заповнює кожну 20 записами.

    Паролі вже захешовані так само, як у BL (PBKDF2-SHA512, 210 000 ітерацій, сіль = Guid):
      менеджери доставки: manager1 ... manager5    пароль: 123456
      клієнти:            customer1 ... customer15 пароль: 123456
*/
USE projectTradingCompany;
GO

DROP TABLE IF EXISTS dbo.Shipments;
DROP TABLE IF EXISTS dbo.OrderItems;
DROP TABLE IF EXISTS dbo.Waybills;
DROP TABLE IF EXISTS dbo.Orders;
DROP TABLE IF EXISTS dbo.Products;
DROP TABLE IF EXISTS dbo.ShipmentStatuses;
DROP TABLE IF EXISTS dbo.Users;
DROP TABLE IF EXISTS dbo.Roles;
DROP TABLE IF EXISTS dbo.__EFMigrationsHistory;
GO

CREATE TABLE dbo.Users
(
    Id           int IDENTITY(1, 1) NOT NULL,
    Login        nvarchar(50)       NOT NULL,
    PasswordHash varbinary(64)      NOT NULL,
    PasswordSalt uniqueidentifier   NOT NULL,
    Role         int                NOT NULL CONSTRAINT DF_Users_Role DEFAULT (0),
    FullName     nvarchar(100)      NOT NULL,
    PhoneNumber  nvarchar(20)       NOT NULL,
    Email        nvarchar(100)      NOT NULL,

    CONSTRAINT PK_Users PRIMARY KEY (Id),
    CONSTRAINT UQ_Users_Login UNIQUE (Login),
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CK_Users_Role CHECK (Role IN (0, 1))
);

CREATE TABLE dbo.Orders
(
    Id          int IDENTITY(1, 1) NOT NULL,
    OrderNumber nvarchar(50)       NOT NULL,
    CustomerId  int                NOT NULL,
    OrderDate   datetime2          NOT NULL,
    TotalAmount decimal(18, 2)     NOT NULL,

    CONSTRAINT PK_Orders PRIMARY KEY (Id),
    CONSTRAINT UQ_Orders_OrderNumber UNIQUE (OrderNumber),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (CustomerId) REFERENCES dbo.Users (Id) ON DELETE CASCADE
);

CREATE TABLE dbo.Waybills
(
    Id              int IDENTITY(1, 1) NOT NULL,
    WaybillNumber   nvarchar(50)       NOT NULL,
    OrderId         int                NOT NULL,
    CustomerId      int                NOT NULL,
    PaymentType     nvarchar(50)       NOT NULL,
    DeliveryMethod  nvarchar(100)      NOT NULL,
    City            nvarchar(100)      NOT NULL,
    DeliveryAddress nvarchar(200)      NOT NULL,
    CreatedAt       datetime2          NOT NULL,

    CONSTRAINT PK_Waybills PRIMARY KEY (Id),
    CONSTRAINT UQ_Waybills_WaybillNumber UNIQUE (WaybillNumber),
    CONSTRAINT UQ_Waybills_OrderId UNIQUE (OrderId),
    CONSTRAINT FK_Waybills_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders (Id),
    CONSTRAINT FK_Waybills_Users FOREIGN KEY (CustomerId) REFERENCES dbo.Users (Id)
);

CREATE TABLE dbo.ShipmentStatuses
(
    Id   int IDENTITY(1, 1) NOT NULL,
    Name nvarchar(50)       NOT NULL,

    CONSTRAINT PK_ShipmentStatuses PRIMARY KEY (Id),
    CONSTRAINT UQ_ShipmentStatuses_Name UNIQUE (Name)
);

CREATE TABLE dbo.Shipments
(
    Id           int IDENTITY(1, 1) NOT NULL,
    WaybillId    int                NOT NULL,
    ManagerId    int                NOT NULL,
    StatusId     int                NOT NULL,
    DispatchedAt datetime2          NULL,
    Notes        nvarchar(500)      NULL,

    CONSTRAINT PK_Shipments PRIMARY KEY (Id),
    CONSTRAINT FK_Shipments_Waybills FOREIGN KEY (WaybillId) REFERENCES dbo.Waybills (Id) ON DELETE CASCADE,
    CONSTRAINT FK_Shipments_Users FOREIGN KEY (ManagerId) REFERENCES dbo.Users (Id),
    CONSTRAINT FK_Shipments_ShipmentStatuses FOREIGN KEY (StatusId) REFERENCES dbo.ShipmentStatuses (Id)
);
GO


-- ===================== ДАНІ =====================

SET IDENTITY_INSERT dbo.Users ON;
INSERT INTO dbo.Users (Id, Login, PasswordHash, PasswordSalt, Role, FullName, PhoneNumber, Email) VALUES
    (1, N'manager1', 0x5F91A90168DA8EB37A5CB870913242808AFA3091AD553CF2873D912705880F31, '77b335f5-0f74-443d-9ad1-dff3e84bc14b', 1, N'Олена Коваленко', N'+380501037311', N'manager1@tradingcompany.ua'),
    (2, N'manager2', 0x01B446E9926CDB0A11F266927ADAC0B1B2A80273B3A293D6D38A809D532FD1AD, '70841484-82ae-4ff7-a51c-f7ab859aa4a0', 1, N'Андрій Мельник', N'+380501074622', N'manager2@tradingcompany.ua'),
    (3, N'manager3', 0xDA89C9D4D0B023CE1407431B190D1348D0E5A17A8C0558D09CBB172A1EA7A8AA, '5527aafc-0de8-4a64-86a9-bdf79f73e42e', 1, N'Ірина Бондаренко', N'+380501111933', N'manager3@tradingcompany.ua'),
    (4, N'manager4', 0x4FBF6889F035A9F88157AFAA1D180C18435F6ECA74F08103EEE67DBAADBA467F, 'ef4f7c2a-2732-4892-9ec8-6c24bb718d96', 1, N'Сергій Ткаченко', N'+380501149244', N'manager4@tradingcompany.ua'),
    (5, N'manager5', 0x34D8176EA25376975A8CC012564C87472632B7F95F1D28E0216DE70E6356506F, 'f0edb8e8-700d-4167-9c71-cea7aede8e30', 1, N'Наталія Кравченко', N'+380501186555', N'manager5@tradingcompany.ua'),
    (6, N'customer1', 0x37AAD8587A44E3A9B77E16643391B795A87B98F7799D92D10828DFC5D8951855, '5ba0d7b7-cf02-4634-9acd-7f310bc5e5e7', 0, N'Іван Петренко', N'+380501223866', N'customer1@tradingcompany.ua'),
    (7, N'customer2', 0x42E8E2646EA392D67A403E54417F220C469C58A8A1877883BE23D27D420F628B, 'd44e6f32-5169-4102-89ff-043f2c346ec0', 0, N'Марія Шевченко', N'+380501261177', N'customer2@tradingcompany.ua'),
    (8, N'customer3', 0x33DC2B3DA460AB11B5402614207FF4A507AD751EC9B881CC044D248897924579, 'da7fa4e9-bb95-4d85-8439-b0dccc6289fb', 0, N'Олександр Бойко', N'+380501298488', N'customer3@tradingcompany.ua'),
    (9, N'customer4', 0x7803036D259D31AF8D669E1EF4DFEB64B242C3BB34984A5D97687E738B9DFB9F, '8728124a-c899-4035-ba6a-521658c6c33e', 0, N'Анна Савченко', N'+380501335799', N'customer4@tradingcompany.ua'),
    (10, N'customer5', 0x50894ECE1304C86DAB11C353CF9F16C072C01F3A8A23E4E7C6C174688A615B8B, '4a9be7b5-e989-4744-99aa-47234ab1f91e', 0, N'Дмитро Поліщук', N'+380501373110', N'customer5@tradingcompany.ua'),
    (11, N'customer6', 0xC08E727A785543E180ADA4F9FA48F2D40692E08A9B95BBEE50ECEAABBB84FDD8, '428722e6-2fed-4db2-94a3-2fdfef130b84', 0, N'Катерина Руденко', N'+380501410421', N'customer6@tradingcompany.ua'),
    (12, N'customer7', 0xCEC54483A294153B006DA002E82982F95C9E71CCF9BEC890D4FF272BB2C4CC09, '0421495e-8d54-47d8-a33e-9b3a27c7a84a', 0, N'Максим Мороз', N'+380501447732', N'customer7@tradingcompany.ua'),
    (13, N'customer8', 0x7B5150DC93E7508CBED7DC67487281AD4399867F842CDD082BE2BA0C87308F16, '6e10b62a-0ea5-4131-8b7b-72564bece920', 0, N'Юлія Лисенко', N'+380501485043', N'customer8@tradingcompany.ua'),
    (14, N'customer9', 0xAA87D35947CCDBB3BABF6F9CE1B449FBC72714B03B4512D8B3118D605F232782, '2da7545c-2490-4001-b827-f92bf249bc46', 0, N'Тарас Гончаренко', N'+380501522354', N'customer9@tradingcompany.ua'),
    (15, N'customer10', 0xE52CE378AE5FC3A378D0B88055C9E1CAB6BDBB1C239589B4446E6551C5E89123, '7f5bab16-12ea-40eb-a6b1-1004bf3701c0', 0, N'Оксана Мартинюк', N'+380501559665', N'customer10@tradingcompany.ua'),
    (16, N'customer11', 0x641FE2C25D032D9E85C3F2A5F4AB5D93671D4BEB967048C4C7294E6A48EBCCD1, '38dc4b6e-ed27-4133-bed4-c26a243f893d', 0, N'Володимир Кузьменко', N'+380501596976', N'customer11@tradingcompany.ua'),
    (17, N'customer12', 0x8473F06D10AAB53FEAC3A9446011F93424BA6CD92946F7B0327762E2DB618B5E, 'ebba321f-7c04-4164-b41d-d5b5714f0365', 0, N'Софія Павленко', N'+380501634287', N'customer12@tradingcompany.ua'),
    (18, N'customer13', 0x5C1EC9A16FC8EACA8287271E6E7039A654F7AEBD1ABF567EF086D6F29BB4F2AD, '31bedc62-30ee-4170-ba58-13d47be8964a', 0, N'Богдан Олійник', N'+380501671598', N'customer13@tradingcompany.ua'),
    (19, N'customer14', 0xEA78D0C9A15A2BDD9C4E8A1BBC15F0AA74F2F46B50431A6A9F5497CAF966407D, '179e3336-db66-4149-9561-fddf422bd672', 0, N'Вікторія Левченко', N'+380501708909', N'customer14@tradingcompany.ua'),
    (20, N'customer15', 0xBF38FE3DCA18546F09E66B1D36C21B9CF33F503A8B004C8F3EDE52C5046E4ED6, '8b6f888d-26aa-499f-a642-e26b285b0d5b', 0, N'Назар Харченко', N'+380501746220', N'customer15@tradingcompany.ua');
SET IDENTITY_INSERT dbo.Users OFF;
GO

SET IDENTITY_INSERT dbo.ShipmentStatuses ON;
INSERT INTO dbo.ShipmentStatuses (Id, Name) VALUES
    (1, N'Очікує відправлення'),
    (2, N'Відправлено'),
    (3, N'У дорозі'),
    (4, N'Прибуло у відділення'),
    (5, N'Доставлено'),
    (6, N'Отримано клієнтом'),
    (7, N'Передано кур''єру'),
    (8, N'На сортувальному складі'),
    (9, N'Затримується'),
    (10, N'Повернення відправнику'),
    (11, N'Повернено на склад'),
    (12, N'Скасовано'),
    (13, N'Очікує оплати'),
    (14, N'Оплачено'),
    (15, N'Пошкоджено під час доставки'),
    (16, N'Втрачено'),
    (17, N'Переадресовано'),
    (18, N'Зберігання у відділенні'),
    (19, N'Відмова від отримання'),
    (20, N'Повторна доставка');
SET IDENTITY_INSERT dbo.ShipmentStatuses OFF;
GO

SET IDENTITY_INSERT dbo.Orders ON;
INSERT INTO dbo.Orders (Id, OrderNumber, CustomerId, OrderDate, TotalAmount) VALUES
    (1, N'ORD-2026-001', 6, '2026-09-02T17:45:00', 11487.67),
    (2, N'ORD-2026-002', 7, '2026-09-03T11:45:00', 15876.61),
    (3, N'ORD-2026-003', 8, '2026-09-05T10:45:00', 7828.84),
    (4, N'ORD-2026-004', 9, '2026-09-07T17:00:00', 15027.51),
    (5, N'ORD-2026-005', 10, '2026-09-10T16:15:00', 15710.12),
    (6, N'ORD-2026-006', 11, '2026-09-11T09:00:00', 5038.63),
    (7, N'ORD-2026-007', 12, '2026-09-13T18:00:00', 19530.37),
    (8, N'ORD-2026-008', 13, '2026-09-16T16:15:00', 13146.41),
    (9, N'ORD-2026-009', 14, '2026-09-18T16:00:00', 16679.38),
    (10, N'ORD-2026-010', 15, '2026-09-20T13:45:00', 24942.23),
    (11, N'ORD-2026-011', 16, '2026-09-21T13:30:00', 19034.45),
    (12, N'ORD-2026-012', 17, '2026-09-24T09:00:00', 14231.46),
    (13, N'ORD-2026-013', 18, '2026-09-25T15:00:00', 21218.29),
    (14, N'ORD-2026-014', 19, '2026-09-28T10:00:00', 21236.19),
    (15, N'ORD-2026-015', 20, '2026-09-29T12:15:00', 23201.59),
    (16, N'ORD-2026-016', 6, '2026-10-01T16:45:00', 24515.85),
    (17, N'ORD-2026-017', 7, '2026-10-04T15:00:00', 14307.86),
    (18, N'ORD-2026-018', 8, '2026-10-05T13:30:00', 2498.10),
    (19, N'ORD-2026-019', 9, '2026-10-08T09:45:00', 19035.70),
    (20, N'ORD-2026-020', 10, '2026-10-09T11:15:00', 17777.95);
SET IDENTITY_INSERT dbo.Orders OFF;
GO

SET IDENTITY_INSERT dbo.Waybills ON;
INSERT INTO dbo.Waybills (Id, WaybillNumber, OrderId, CustomerId, PaymentType, DeliveryMethod, City, DeliveryAddress, CreatedAt) VALUES
    (1, N'WB-2026-001', 1, 6, N'Банківська картка', N'Самовивіз', N'Київ', N'вул. Хрещатик, 22', '2026-09-02T19:45:00'),
    (2, N'WB-2026-002', 2, 7, N'Безготівковий розрахунок', N'Укрпошта', N'Львів', N'просп. Свободи, 14', '2026-09-03T14:45:00'),
    (3, N'WB-2026-003', 3, 8, N'Накладений платіж', N'Нова пошта', N'Одеса', N'вул. Дерибасівська, 7', '2026-09-06T02:45:00'),
    (4, N'WB-2026-004', 4, 9, N'Готівка', N'Кур''єр', N'Харків', N'вул. Сумська, 45', '2026-09-08T20:00:00'),
    (5, N'WB-2026-005', 5, 10, N'Банківська картка', N'Самовивіз', N'Дніпро', N'просп. Яворницького, 63', '2026-09-11T09:15:00'),
    (6, N'WB-2026-006', 6, 11, N'Безготівковий розрахунок', N'Укрпошта', N'Запоріжжя', N'просп. Соборний, 120', '2026-09-11T16:00:00'),
    (7, N'WB-2026-007', 7, 12, N'Накладений платіж', N'Нова пошта', N'Вінниця', N'вул. Соборна, 30', '2026-09-14T17:00:00'),
    (8, N'WB-2026-008', 8, 13, N'Готівка', N'Кур''єр', N'Полтава', N'вул. Європейська, 9', '2026-09-17T11:15:00'),
    (9, N'WB-2026-009', 9, 14, N'Банківська картка', N'Самовивіз', N'Чернігів', N'вул. Магістратська, 3', '2026-09-19T00:00:00'),
    (10, N'WB-2026-010', 10, 15, N'Безготівковий розрахунок', N'Укрпошта', N'Житомир', N'вул. Київська, 51', '2026-09-21T05:45:00'),
    (11, N'WB-2026-011', 11, 16, N'Накладений платіж', N'Нова пошта', N'Івано-Франківськ', N'вул. Незалежності, 18', '2026-09-22T07:30:00'),
    (12, N'WB-2026-012', 12, 17, N'Готівка', N'Кур''єр', N'Тернопіль', N'вул. Руська, 26', '2026-09-24T17:00:00'),
    (13, N'WB-2026-013', 13, 18, N'Банківська картка', N'Самовивіз', N'Луцьк', N'вул. Лесі Українки, 40', '2026-09-26T16:00:00'),
    (14, N'WB-2026-014', 14, 19, N'Безготівковий розрахунок', N'Укрпошта', N'Рівне', N'вул. Соборна, 77', '2026-09-29T12:00:00'),
    (15, N'WB-2026-015', 15, 20, N'Накладений платіж', N'Нова пошта', N'Ужгород', N'пл. Театральна, 5', '2026-09-29T18:15:00'),
    (16, N'WB-2026-016', 16, 6, N'Готівка', N'Кур''єр', N'Чернівці', N'вул. Кобилянської, 12', '2026-10-02T07:45:00'),
    (17, N'WB-2026-017', 17, 7, N'Банківська картка', N'Самовивіз', N'Черкаси', N'бульв. Шевченка, 208', '2026-10-05T13:00:00'),
    (18, N'WB-2026-018', 18, 8, N'Безготівковий розрахунок', N'Укрпошта', N'Суми', N'вул. Петропавлівська, 66', '2026-10-06T03:30:00'),
    (19, N'WB-2026-019', 19, 9, N'Накладений платіж', N'Нова пошта', N'Хмельницький', N'вул. Проскурівська, 33', '2026-10-08T14:45:00'),
    (20, N'WB-2026-020', 20, 10, N'Готівка', N'Кур''єр', N'Кропивницький', N'вул. Велика Перспективна, 41', '2026-10-10T01:15:00');
SET IDENTITY_INSERT dbo.Waybills OFF;
GO

SET IDENTITY_INSERT dbo.Shipments ON;
INSERT INTO dbo.Shipments (Id, WaybillId, ManagerId, StatusId, DispatchedAt, Notes) VALUES
    (1, 1, 1, 1, NULL, NULL),
    (2, 2, 2, 1, NULL, N'Крихкий вантаж'),
    (3, 3, 3, 1, NULL, N'Подзвонити перед доставкою'),
    (4, 4, 4, 1, NULL, NULL),
    (5, 5, 5, 1, NULL, N'Доставка після 18:00'),
    (6, 6, 1, 1, NULL, NULL),
    (7, 7, 2, 1, NULL, N'Упакувати в плівку'),
    (8, 8, 3, 1, NULL, NULL),
    (9, 9, 4, 2, '2026-09-19T16:00:00', NULL),
    (10, 10, 5, 2, '2026-09-21T14:45:00', N'Вантаж застраховано'),
    (11, 11, 1, 2, '2026-09-22T10:30:00', NULL),
    (12, 12, 2, 2, '2026-09-25T04:00:00', N'Передати особисто'),
    (13, 13, 3, 3, '2026-09-27T13:00:00', NULL),
    (14, 14, 4, 4, '2026-09-30T00:00:00', NULL),
    (15, 15, 5, 5, '2026-09-29T21:15:00', NULL),
    (16, 16, 1, 6, '2026-10-02T16:45:00', N'Клієнт отримав без зауважень'),
    (17, 17, 2, 7, '2026-10-05T21:00:00', NULL),
    (18, 18, 3, 9, '2026-10-06T18:30:00', N'Затримка через погоду'),
    (19, 19, 4, 5, '2026-10-09T12:45:00', NULL),
    (20, 20, 5, 6, '2026-10-11T00:15:00', NULL);
SET IDENTITY_INSERT dbo.Shipments OFF;
GO

-- Перевірка: у кожній таблиці має бути 20 рядків
SELECT 'Users' AS TableName, COUNT(*) AS Rows FROM dbo.Users
UNION ALL SELECT 'Orders', COUNT(*) FROM dbo.Orders
UNION ALL SELECT 'Waybills', COUNT(*) FROM dbo.Waybills
UNION ALL SELECT 'ShipmentStatuses', COUNT(*) FROM dbo.ShipmentStatuses
UNION ALL SELECT 'Shipments', COUNT(*) FROM dbo.Shipments;
GO
