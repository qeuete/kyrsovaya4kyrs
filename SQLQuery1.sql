CREATE DATABASE TehnicalShop;
GO

USE TehnicalShop;
GO

SELECT * FROM UserAddresses;

CREATE TABLE Roles (
    IdRole INT IDENTITY(1,1) PRIMARY KEY,
    NameRole VARCHAR(50) 
);
GO

CREATE TABLE Users (
    IdUser INT PRIMARY KEY IDENTITY(1,1),
    Surname VARCHAR(200) NOT NULL,
    Name VARCHAR(200) NOT NULL,
    MiddleName VARCHAR(200),
    Email VARCHAR(150) NOT NULL UNIQUE,
    PasswordHash VARCHAR(500) NOT NULL,
    RoleId INT NOT NULL FOREIGN KEY REFERENCES Roles(IdRole) ON DELETE CASCADE,
	ResetToken VARCHAR(100), 
    ResetTokenExpiry DATETIME
);
GO

CREATE TABLE UserAddresses (
    IdAddress INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser) ON DELETE CASCADE,
    City VARCHAR(100) NOT NULL,
    Street VARCHAR(100) NOT NULL,
    House VARCHAR(20) NOT NULL,
	Apartament VARCHAR(20),
    CourierComment VARCHAR(500),
    Deleted BIT NOT NULL DEFAULT 0
);

CREATE TABLE Category (
    IdCategory INT IDENTITY(1,1) PRIMARY KEY,
    NameCategory VARCHAR(50) NOT NULL
);
GO

CREATE TABLE Products (
    IdProduct INT IDENTITY(1,1) PRIMARY KEY,
	CategoryId INT NOT NULL FOREIGN KEY REFERENCES Category(IdCategory) ON DELETE CASCADE,
    Name VARCHAR(150) NOT NULL,
	ProductUrl VARCHAR(255),
	IsMain bit,
    Brand VARCHAR(100),
    Price DECIMAL(10,2) NOT NULL,
	IsFavorite BIT NOT NULL DEFAULT 0,
    CartQuantity INT NOT NULL DEFAULT 0,
    Description NVARCHAR(MAX),
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE Laptops (
    IdLaptop INT IDENTITY(1,1) PRIMARY KEY,
	GPU VARCHAR(100) NOT NULL,
	CPU VARCHAR (100) NOT NULL,
	RAM INT  NOT NULL,
	Storage VARCHAR(100) NOT NULL, --SSD
	Os VARCHAR (100) NOT NULL,
    ScreenSize VARCHAR (100) NOT NULL,
	Length DECIMAL(10,2) NOT NULL,
	Width DECIMAL(10,2) NOT NULL,
	Height DECIMAL(10,2) NOT NULL,
	Weight DECIMAL(10,2) NOT NULL,
	ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(IdProduct) ON DELETE CASCADE
);
GO

CREATE TABLE Computers (
    IdComputer INT IDENTITY(1,1) PRIMARY KEY,
	GPU VARCHAR(100) NOT NULL,
	CPU VARCHAR (100) NOT NULL,
	RAM INT NOT NULL,
	Storage VARCHAR(100) NOT NULL, --SSD
	Motherboard VARCHAR(100) NOT NULL,
	Os VARCHAR (100) NOT NULL,
	Length DECIMAL(10,2) NOT NULL,
	Width DECIMAL(10,2) NOT NULL,
	Height DECIMAL(10,2) NOT NULL,
	ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(IdProduct) ON DELETE CASCADE
);
GO

CREATE TABLE Phones (
    IdPhone INT IDENTITY(1,1) PRIMARY KEY,
	ScreenSize VARCHAR (100) NOT NULL,
	ScreenType VARCHAR(100) NOT NULL,
	Os VARCHAR (100) NOT NULL,
	OsVersion VARCHAR (100) NOT NULL,
	Storage VARCHAR(100) NOT NULL, --память
	Length DECIMAL(10,2) NOT NULL,
	Width DECIMAL(10,2) NOT NULL,
	Height DECIMAL(10,2) NOT NULL,
	Weight DECIMAL(10,2) NOT NULL,	
	ChargingInterface VARCHAR(100) NOT NULL,
	ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(IdProduct) ON DELETE CASCADE
);
GO

CREATE TABLE TVs (
    IdTV INT IDENTITY(1,1) PRIMARY KEY,
	ScreenSize DECIMAL(10,2) NOT NULL,
	ScreenType VARCHAR(100) NOT NULL,
	ScreenResolution VARCHAR(100) NOT NULL,
	SmartTv VARCHAR(100) NOT NULL,
	Ports INT NOT NULL,
	ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(IdProduct) ON DELETE CASCADE
	);
GO

CREATE TABLE AudioDevices  (
    IdAudioDevice INT IDENTITY(1,1) PRIMARY KEY,
	AudioType VARCHAR(100) NOT NULL,
	Power INT NOT NULL,
	Connectivity VARCHAR(100) NOT NULL,
	ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(IdProduct) ON DELETE CASCADE
	);
GO

CREATE TABLE Tablets (
    IdTable INT IDENTITY(1,1) PRIMARY KEY,
	ScreenSize DECIMAL(10,2) NOT NULL,
	ScreenType VARCHAR(100) NOT NULL,
	Os VARCHAR (100) NOT NULL,
	OsVersion VARCHAR (100) NOT NULL,
	Storage VARCHAR(100) NOT NULL, --память
	Length DECIMAL(10,2) NOT NULL,
	Width DECIMAL(10,2) NOT NULL,
	Height DECIMAL(10,2) NOT NULL,
	Weight DECIMAL(10,2) NOT NULL,	
	ChargingInterface VARCHAR(100) NOT NULL,
	ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(IdProduct) ON DELETE CASCADE
);
GO

CREATE TABLE Orders (
    IdOrder INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT FOREIGN KEY REFERENCES Users(IdUser) ON DELETE CASCADE,
    Date DATETIME NOT NULL,
    TotalSum DECIMAL(10, 2) NOT NULL
);
GO

CREATE TABLE CartItem (
    IdCartItem INT IDENTITY(1,1) PRIMARY KEY,
    Quantity int NOT NULL,
    UserId INT FOREIGN KEY REFERENCES Users(IdUser) ON DELETE CASCADE,
    ProductId INT FOREIGN KEY REFERENCES Products(IdProduct) ON DELETE CASCADE,
	Price DECIMAL (10,2) NOT NULL
);
GO

CREATE TABLE FavoriteItem (
    IdFavoriteItem INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT FOREIGN KEY REFERENCES Users(IdUser) ON DELETE CASCADE,
    ProductId INT FOREIGN KEY REFERENCES Products(IdProduct) ON DELETE CASCADE,
    Price DECIMAL (10,2) NOT NULL
);
GO

CREATE TABLE OrderItem (
    IdOrderItem INT IDENTITY(1,1) PRIMARY KEY,
    Quantity INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    OrderId INT FOREIGN KEY REFERENCES Orders(IdOrder) ON DELETE CASCADE,
    Product_ID INT FOREIGN KEY REFERENCES Products(IdProduct) ON DELETE CASCADE
);
GO

CREATE TABLE Articles (
    IdArticle INT IDENTITY(1,1) PRIMARY KEY,
	UserId INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
    Title NVARCHAR(200) NOT NULL,       
    ImageUrl NVARCHAR(500) NULL,         
    Content NVARCHAR(MAX) NOT NULL,    
);
GO

CREATE TABLE SalesReports (
    IdReport INT IDENTITY(1,1) PRIMARY KEY,
	UserId INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
    ReportDate DATETIME DEFAULT GETDATE(),                        -- дата создания отчета
    PeriodStart DATE NOT NULL,                                    -- начало анализируемого периода
    PeriodEnd DATE NOT NULL,                                      -- конец анализируемого периода
    TotalOrders INT NOT NULL,                                     -- общее количество заказов
    TotalRevenue DECIMAL(18,2) NOT NULL,                          -- общая выручка
    TotalProductsSold INT NOT NULL,                               -- продано товаров
    TopSellingProducts NVARCHAR(MAX),                              -- список топ товаров (можно JSON)
);
GO

CREATE TABLE Reviews (
    IdReview INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL FOREIGN KEY REFERENCES Users(IdUser),
    ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(IdProduct),
    Rating INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Comment VARCHAR(1000),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);


INSERT INTO Roles (NameRole) VALUES
('Админ'),
('Аналитик'),
('Пользователь');
GO

INSERT INTO Users (Surname, Name, MiddleName, Email, PasswordHash, RoleId)
VALUES 
('Иванов', 'Иван', 'Иванович', 'admin@gmail.com', 'admin', 1), 
('Петров', 'Петр', 'Петрович', 'marketolog@gmail.com', 'marketolog', 2), 
('Антонов', 'Антон', 'Антонович', 'customer@gmail.com', 'customer', 3);
GO


-- Изменяем email пользователя с IdUser = 1
UPDATE Users
SET RoleId = '1'
WHERE IdUser = 1;


INSERT INTO Category (NameCategory) 
VALUES
('Ноутбуки'),
('Персональные компьютеры'),
('Смартфоны'),
('Телевизоры'),
('Аудио'),
('Планшеты');

INSERT INTO Products (CategoryId, Name, ProductUrl, IsMain, Brand, Price, Description)
VALUES
(1, 'Ноутбук HUAWEI MateBook D 16 2024 MCLF-X', 'https://c.dns-shop.ru/thumb/st4/fit/500/500/58f825ba5f813dcf67a3ad2140d9f796/eeba668aa1d7db1b31d2760e3c1c7da731bb55dd8325ecc934494e1b919c9b22.jpg.webp', 1, 'HUAWEI', 54999, 'Ноутбук HUAWEI MateBook D 16 2024 MCLG-X с диагональю 16" выполнен в сером корпусе. IPS-матрица лежит в основе экрана. Картинка в разрешении 1920x1200 сохраняет правильную цветопередачу, что важно при работе с графикой. Экран уменьшает нагрузку на зрение благодаря DC-затемнению и защите от синего свечения. Видеокарта Intel UHD Graphics обрабатывает и выводит на дисплей графическое изображение. Она рассчитана на запуск офисных и мультимедийных задач. Предустановленная Windows 11 Home Single Language не позволяет выбирать язык интерфейса.
HUAWEI MateBook D 16 2024 MCLG-X стабильно работает при высокой нагрузке и в режиме многозадачности. В этом заслуга процессора Intel Core i5-13420H с 4 энергоэффективными и 4 производительными ядрами. Он позволяет системе распределять нагрузку между 12 потоками, улучшая продуктивность работы. LPDDR4x-память объемом 16 ГБ помогает процессору без задержек обрабатывать информацию и делать вычисления. Она обладает сниженным энергопотреблением, что разгружает систему охлаждения.'),
(2, 'ПК ARDOR GAMING RAGE H345', 'https://c.dns-shop.ru/thumb/st1/fit/wm/0/0/63b19bdc71a25f6e9968522cd2c9934e/fe5d2ae5780e2f217b6d25d95d30fde03362dd57d444d877cece32d18e968d26.jpg.webp', 1, 'ARDOR', 79999, 'ПК ARDOR GAMING RAGE H345 собран в корпусе черного цвета с обширным прозрачным окном в боковой стенке. Этот рассчитанный на запуск видеоигр системный блок получает производительные компоненты: ЦПУ Intel Core i5-13400F, 2 модуля ОЗУ Team Group T-Force Delta RGB общей емкостью 16 ГБ. Для обработки сложного графических данных в видеоиграх сборка располагает дискретным видеопроцессором MSI GeForce RTX 4060 VENTUS 2X BLACK.
Системный блок ARDOR GAMING RAGE H345 оснащен SSD-накопителем на 1 ТБ для системных файлов и личных данных. Твердотельный накопитель обеспечит долговременное хранение софта, документов и мультимедиа. Задачу снабжения всех потребителей сборки постоянным током решает блок питания DEEPCOOL PK650D с мощностью на выходе 650 Вт.'),
(3, 'Смартфон Apple iPhone 16 Pro Max 256 ГБ', 'https://c.dns-shop.ru/thumb/st1/fit/0/0/c3de564c0e04fed31474de65a27dce43/9286da569d27aabbc02281390acc90a90d1e3a3ae90d90f58510810c9e6870b3.jpg.webp', 1, 'Apple', 131199, 'iPhone 16 Pro Max создан вместе с Apple Intelligence, персональной интеллектуальной системой, которая помогает вам писать, выражать себя и выполнять задачи без усилий. Благодаря новаторской защите конфиденциальности вы можете быть уверены, что никто другой не сможет получить доступ к вашим данным — даже Apple. Apple Intelligence разработан для защиты вашей конфиденциальности на каждом этапе . Он интегрирован в ядро ​​iPhone посредством обработки на устройстве. Поэтому он знает о вашей личной информации, не собирая ее.'),
(4, '55" (140 см) Телевизор Xiaomi TV A Pro 55 2025', 'https://c.dns-shop.ru/thumb/st1/fit/500/500/0ba0a5d3c7a4b55d59416bcb8339cb1c/5289e41b41daa2df0f0ce674a494ea63294c9ce2e61b20086738edd9779ac7d7.jpg.webp', 1, 'Xiaomi', 36999, 'LED-телевизор Xiaomi TV A Pro 55 2025 оснащен 55-дюймовым экраном с технологией квантовых точек QLED и разрешением 4K UltraHD. С любого положения на нем передается детализированная картинка. Расширенное цветовое пространство DCI-P3 и точная калибровка гарантируют натуральные глубокие оттенки во всех областях экрана. Технология MEMC устраняет разрывы кадров при воспроизведении динамичного видео с движущимися объектами. Акустическая система мощностью 20 Вт совместно с технологиями DTS Virtual:X и Dolby Audio формирует чистое звучание с пространственным эффектом.
Платформа Smart TV на ОС Android предоставляет возможность просмотра контента с потоковых сервисов Окко, Rutube, Кинопоиск, Иви. Для беспроводного соединения с интернетом есть встроенный модуль Wi-Fi. Технологии Chromecast и Miracast предусматривают воспроизведение файлов с мобильных устройств. Для простого взаимодействия с телевизором Xiaomi TV A Pro 55 2025 и поиска контента голосом реализован помощник Google Assistant.'),
(5, 'Беспроводные/проводные наушники Marshall Major V', 'https://c.dns-shop.ru/thumb/st1/fit/500/500/051071e828019c4a99fc793a40482388/7dde57929a7052a80ee0cb23bea558c3e2fefe222cb4e3c3b38015d9e9585f6f.jpg.webp', 1, 'Marshall', 13999, 'Встречайте Major V, культовые наушники от от легендарного бренда Marshall. Они обеспечивают отличное качество звука и комфорт во время прослушивания музыки. Наушники имеют удобную конструкцию, позволяющую носить их на длительные периоды времени без дискомфорта. Еще больше беспроводного воспроизведения 100+ часов. Major V можно зарядить с помощью функции быстрой зарядки , так что вы сразу же вернетесь к сеансу. Перспективная технология Bluetooth LE Audio, беспроводная зарядка, функциональная м-кнопка помогут Вам оставаться с любимой музыкой всегда на связи.'),
(6, 'Планшет Samsung Galaxy Tab A9+ 5G 128 ГБ', 'https://c.dns-shop.ru/thumb/st1/fit/500/500/e2950007b0115c7cbf1b52f7e493172a/962ec3bdd7023bee5ef3210ace60abb98029f1259e81876a499277cd6a015d00.jpg.webp', 1, 'Samsung', 17999, 'Планшет Samsung Galaxy Tab A9+ 5G 128 ГБ работает под управлением операционной системы Android 13. Быстродействие решения задач обеспечивается благодаря 8-ядерному процессору Qualcomm Snapdragon 695 и 8 ГБ оперативной памяти. На экране диагональю 11" с технологией PLS и разрешением 1920x1200 пикселей передается детализированное изображение.
Планшет Samsung Galaxy Tab A9+ 5G выполнен в металлическом корпусе. Соединение с Интернетом возможно за счет стандарта 5G и технологии Wi-Fi. Для съемки предлагаются тыловая камера 8 Мп и фронтальная с разрешением 5 Мп. Акустическая система с 4 динамиками создает чистое и насыщенное звучание. Автономная работа планшета основана на аккумуляторе емкостью 7040 мА*ч с технологией ускоренной зарядки Adaptive Fast Charging.');

INSERT INTO Laptops (GPU, CPU, RAM, Storage, Os, ScreenSize, Length, Width, Height, Weight, ProductId)
VALUES
('Intel UHD Graphics', 'Intel Core i5-13420H', 16, '512 ГБ', 'Windows 11', '1920x1200', 356.7, 248.7, 17, 1.72, 1);

INSERT INTO Computers (ProductId, GPU, CPU, RAM, Storage, Motherboard, Os, Length, Width, Height)
VALUES
(2, 'MSI GeForce RTX 4060 VENTUS', 'Intel Core i5-13400F', 16, '1 ТБ', 'LGA 1700', 'Без ОС', 456, 230, 471);

INSERT INTO Phones (ProductId, ScreenSize, ScreenType, Os, OsVersion, Storage, Length, Width, Height, Weight, ChargingInterface)
VALUES
(3, '2868x1320', 'OLED', 'iOS', 'iOS 18', '256 ГБ', 77.6, 163, 8.2, 227, 'USB Type-C');


INSERT INTO TVs (ProductId, ScreenSize, ScreenType, ScreenResolution, SmartTv, Ports)
VALUES
(4, 140.0, 'QLED', '4K UltraHD, 3840x2160', 'Есть', 3);

INSERT INTO AudioDevices (ProductId, AudioType, Power, Connectivity)
VALUES
(5, 'Наушники', 20, 'Bluetooth 5.3');

INSERT INTO Tablets (ProductId, ScreenSize, ScreenType, Os, OsVersion, Storage, Length, Width, Height, Weight, ChargingInterface)
VALUES
(6, '1920x1200', 'PLS', ' Android','Android 13.x', '128 ГБ', 257.1, 168.7, 6.9, 0.676, 'USB Type-C');

select * from products
