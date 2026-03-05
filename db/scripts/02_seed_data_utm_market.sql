-- =================================================================================
-- Script:      02_seed_data_utm_market.sql
-- Author:      Senior Database Architect (Gemini)
-- Date:        2026-02-19
-- Description: Seeds the 'Producto' table with 250 high-rotation products 
--              for the 2025 Mexican retail market.
--              This script is idempotent and includes transactional integrity.
-- =================================================================================

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

BEGIN TRY
    -- Phase 1: Clean slate protocol
    -- To ensure idempotency, we first remove all existing data.
    -- We must delete from child tables first if they have foreign key constraints.
    -- Assuming 'DetalleVenta' is the primary consumer of 'ProductoID'
    IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
    BEGIN
        DELETE FROM [dbo].[DetalleVenta];
    END

    -- Now, truncate the main table and reset its identity counter.
    DELETE FROM [dbo].[Producto];
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 0);

    -- Phase 2: Enable Identity Insert
    -- This allows us to specify the primary key values directly.
    SET IDENTITY_INSERT [dbo].[Producto] ON;

    PRINT 'Cleanup complete. Starting data insertion...';

    -- Data will be appended here in chunks...

-- Block 1/5: Refreshments & Snacks
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (1, N'Coca-Cola Original 600ml', '7501055300019', N'Coca-Cola', 18.50, 150);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (2, N'Pepsi Black 600ml', '7501031311309', N'Pepsi', 17.50, 120);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (3, N'Sabritas Original 45g', '7501011116597', N'Sabritas', 16.00, 200);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (4, N'Gansito 50g', '7501000110484', N'Marinela', 15.00, 180);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (5, N'Agua Ciel 1L', '7501055301849', N'Ciel', 12.00, 250);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (6, N'Doritos Nacho 58g', '7500478003144', N'Sabritas', 17.00, 190);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (7, N'Jarritos Mandarina 600ml', '7503003413348', N'Jarritos', 14.00, 110);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (8, N'Leche Lala Entera 1L', '7501020502604', N'Lala', 26.50, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (9, N'Pan Bimbo Blanco Grande', '7501000112105', N'Bimbo', 48.00, 60);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (10, N'Ruffles Queso 52g', '7501011119567', N'Sabritas', 16.50, 170);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (11, N'Jugo Jumex Manzana 335ml', '7501013101019', N'Jumex', 13.50, 130);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (12, N'Chocorroles 2pz', '7501030461825', N'Marinela', 18.00, 160);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (13, N'Takis Fuego 62g', '7506173111453', N'Barcel', 16.00, 210);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (14, N'Topo Chico Agua Mineral 600ml', '7501072900015', N'Topo Chico', 15.50, 90);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (15, N'Yogurt Fresa Lala 220g', '7501020531239', N'Lala', 11.00, 100);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (16, N'Cheetos Torciditos 58g', '7501011116634', N'Sabritas', 15.50, 180);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (17, N'Coca-Cola Sin Azucar 600ml', '7501055312349', N'Coca-Cola', 18.50, 140);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (18, N'Galletas Marias 170g', '7501001110005', N'Gamesa', 14.50, 220);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (19, N'Atun Dolores en Agua 140g', '7501045400109', N'Dolores', 22.00, 95);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (20, N'Mayonesa McCormick Limon 190g', '7501003340332', N'McCormick', 25.00, 85);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (21, N'Fanta Naranja 600ml', '7501055300033', N'Fanta', 17.00, 115);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (22, N'Chips Fuego 55g', '7506173111460', N'Barcel', 16.50, 175);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (23, N'Leche Alpura Deslactosada 1L', '7501055900139', N'Alpura', 28.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (24, N'Tortillinas Tia Rosa 12pz', '7501030421041', N'Tia Rosa', 20.00, 100);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (25, N'Pasta Dental Colgate Total 12 75ml', '7509546067711', N'Colgate', 45.00, 50);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (26, N'Sprite 600ml', '7501055300026', N'Sprite', 17.00, 125);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (27, N'Cacahuates Japoneses Nishikawa 100g', '7501044300010', N'Nishikawa', 13.00, 140);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (28, N'Crema Lala Acida 200ml', '7501020520202', N'Lala', 14.00, 90);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (29, N'Pan Tostado Clasico Bimbo 210g', '7501000112167', N'Bimbo', 30.00, 75);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (30, N'Sopa Maruchan Pollo 64g', '7503002343015', N'Maruchan', 14.50, 300);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (31, N'Powerade Moras 500ml', '7501055318181', N'Powerade', 20.00, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (32, N'Pinguinos 2pz', '7501000110491', N'Marinela', 18.00, 155);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (33, N'Queso Panela Lala 200g', '7501020556201', N'Lala', 35.00, 65);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (34, N'Jabon Zest Neutro 150g', '7500435126107', N'Zest', 15.00, 110);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (35, N'Chiles La Costea Rajitas 220g', '7501017001254', N'La Costea', 12.50, 135);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (36, N'Red Bull Lata 250ml', '9002490208906', N'Red Bull', 40.00, 45);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (37, N'Tostadas Salmas 144g', '7501027100019', N'Sanissimo', 28.00, 95);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (38, N'Mantequilla Gloria con Sal 90g', '7501049410014', N'Gloria', 19.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (39, N'Pan Dulce Donas Azucar 4pz', '7501000121404', N'Bimbo', 25.00, 85);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (40, N'Desodorante Axe Chocolate 150ml', '7506306212112', N'Axe', 55.00, 40);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (41, N'Boing Guayaba 500ml', '7501022000017', N'Boing', 11.50, 150);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (42, N'Mamut 45g', '7501001121110', N'Gamesa', 12.00, 190);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (43, N'Leche Santa Clara Entera 1L', '7506192500018', N'Santa Clara', 27.50, 75);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (44, N'Pure de Tomate Herdez 210g', '7501003100011', N'Herdez', 8.50, 160);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (45, N'Shampoo Palmolive Optims 2en1 700ml', '7509546070018', N'Palmolive', 65.00, 35);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (46, N'ValleFrut Manzana 600ml', '7501013112343', N'Del Valle', 16.00, 105);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (47, N'Bubulubu 35g', '7501003611111', N'Ricolino', 9.00, 250);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (48, N'Danonino Fresa 42g', '7501059900013', N'Danone', 7.00, 180);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (49, N'Medias Noches Bimbo 8pz', '7501000112204', N'Bimbo', 38.00, 60);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (50, N'Gelatina McCormick sobre 35g', '7501003312346', N'McCormick', 6.50, 200);
-- Block 2/5: Snacks, Dairy, & Bakery
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (51, N'Agua mineral Peafiel 600ml', '7501073800010', N'Peafiel', 13.00, 140);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (52, N'Churrumais 64g', '7500478000402', N'Sabritas', 15.00, 180);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (53, N'Yogurt Griego Fage Natural 150g', '7503013456012', N'Fage', 29.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (54, N'Bimbollos Bimbo 8pz', '7501000112198', N'Bimbo', 40.00, 75);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (55, N'Toallas Sanitarias Always Ultra Finas 10pz', '7500435137202', N'Always', 35.00, 55);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (56, N'Jugo V8 Frutas y Verduras 340ml', '7501006610015', N'Campbells', 19.50, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (57, N'Carlos V Chocolate 20g', '7501005100019', N'Nestle', 10.00, 300);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (58, N'Leche Evaporada Carnation 360g', '7501007410014', N'Nestle', 23.00, 90);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (59, N'Pan de Caja Integral Bimbo 610g', '7501000112112', N'Bimbo', 52.00, 50);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (60, N'Frijoles Refritos Isadora 430g', '7501052470014', N'Isadora', 18.00, 110);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (61, N'7Up Lima Limon 600ml', '7501031310012', N'7Up', 16.50, 110);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (62, N'Paleta Payaso 45g', '7501003611128', N'Ricolino', 13.50, 200);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (63, N'Queso Oaxaca Lala 400g', '7501020556102', N'Lala', 65.00, 45);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (64, N'Tortillas de Harina Tia Rosa 10pz', '7501030421027', N'Tia Rosa', 22.00, 95);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (65, N'Rastrillo Gillette Mach3 1pz', '7500435133013', N'Gillette', 90.00, 30);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (66, N'Mirinda Naranja 600ml', '7501031310036', N'Mirinda', 16.00, 100);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (67, N'Galletas Emperador Chocolate 10pz', '7501001111118', N'Gamesa', 17.00, 150);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (68, N'Leche Condensada La Lechera 387g', '7501007410021', N'Nestle', 28.00, 85);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (69, N'Roles de Canela Bimbo 2pz', '7501000121305', N'Bimbo', 22.00, 90);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (70, N'Salsa Valentina Roja 370ml', '7501059300010', N'Valentina', 14.00, 160);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (71, N'Lipton Te Verde 600ml', '7501031330010', N'Lipton', 19.00, 85);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (72, N'Panditas Clasicos 50g', '7501003611135', N'Ricolino', 11.00, 220);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (73, N'Yakult 5pz', '7501042400018', N'Yakult', 30.00, 60);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (74, N'Mantecadas Vainilla Bimbo 6pz', '7501000121336', N'Bimbo', 26.00, 100);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (75, N'Papel Higienico Regio 4 rollos', '7501036611019', N'Regio', 25.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (76, N'Squirt Toronja 600ml', '7501072900022', N'Squirt', 16.50, 115);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (77, N'Fritos Limon y Sal 57g', '7501011116610', N'Sabritas', 14.00, 170);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (78, N'Jamon FUD de Pavo 250g', '7501040000010', N'FUD', 45.00, 55);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (79, N'Pan Tostado Doble Fibra Bimbo', '7501000112174', N'Bimbo', 32.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (80, N'Aceite Comestible 1-2-3 946ml', '7501035910013', N'1-2-3', 48.00, 40);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (81, N'Manzanita Sol 600ml', '7501031310029', N'Manzanita Sol', 16.00, 105);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (82, N'Mazapan De La Rosa 28g', '7501007000017', N'De La Rosa', 5.00, 400);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (83, N'Yomi Lala Fresa 125g', '7501020531246', N'Lala', 9.00, 120);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (84, N'Nito 62g', '7501000110507', N'Bimbo', 16.00, 130);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (85, N'Jabon de Tocador Dove Blanco 100g', '7506306200010', N'Dove', 28.00, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (86, N'Jumex Durazno Lata 335ml', '7501013101033', N'Jumex', 13.50, 125);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (87, N'Rancheritos 58g', '7501011116641', N'Sabritas', 15.50, 185);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (88, N'Queso Crema Philadelphia 190g', '7501001230017', N'Philadelphia', 38.00, 65);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (89, N'Wonder Bread Pan Blanco', '7501002410014', N'Wonder', 45.00, 55);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (90, N'Consome de Pollo Knorr Suiza 100g', '7501006620014', N'Knorr', 15.00, 150);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (91, N'Gatorade Naranja 600ml', '7501022010016', N'Gatorade', 21.00, 95);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (92, N'Galletas Crackets 186g', '7501001111125', N'Nabisco', 18.00, 140);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (93, N'Leche Alpura Clsica 1L', '7501055900108', N'Alpura', 26.00, 75);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (94, N'Pan Multigrano Bimbo 567g', '7501000112129', N'Bimbo', 55.00, 45);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (95, N'Limpiador Fabuloso Lavanda 1L', '7509546050010', N'Fabuloso', 22.00, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (96, N'Amstel Ultra 355ml', '7503020101019', N'Amstel', 25.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (97, N'Chips Jalapeo 55g', '7506173111477', N'Barcel', 16.50, 160);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (98, N'Activia Yoghurt Ciruela Pasa 225g', '7501059910012', N'Danone', 18.50, 90);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (99, N'Suavicremas 161g', '7501001111132', N'Gamesa', 19.00, 110);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (100, N'Mayonesa Hellmanns Clasica 190g', '7506306211115', N'Hellmanns', 24.00, 75);
-- Block 3/5: Bakery, Groceries, & Hygiene
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (101, N'Agua Santa Maria 1L', '7501007500012', N'Santa Maria', 13.00, 130);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (102, N'Totis Donitas Limon y Sal 110g', '7501045200010', N'Totis', 12.00, 200);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (103, N'Leche Nido Kinder 1+ 800g', '7501059300027', N'Nestle', 150.00, 30);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (104, N'Panquesitos con Gotas de Chocolate Bimbo 2pz', '7501000121312', N'Bimbo', 20.00, 100);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (105, N'Cloro Cloralex 950ml', '7501025400015', N'Cloralex', 18.00, 90);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (106, N'Michelob Ultra 355ml', '7503020101026', N'Michelob', 28.00, 65);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (107, N'Bocadin 12g', '7501002610015', N'Ricolino', 4.00, 500);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (108, N'Margarina Primavera sin Sal 190g', '7501003110010', N'Primavera', 22.00, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (109, N'Colados de Fruta Gerber Manzana 113g', '7501058610014', N'Gerber', 16.00, 90);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (110, N'Mostaza Frenchs Clasica 226g', '7501003312353', N'Frenchs', 20.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (111, N'Electrolit Suero Coco 625ml', '7501045200027', N'Electrolit', 25.00, 100);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (112, N'Chocotorro 50g', '7501000110514', N'Marinela', 15.00, 150);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (113, N'Crema Alpura Deslactosada 200ml', '7501055900115', N'Alpura', 16.00, 75);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (114, N'Galletas Saladitas 147g', '7501001111149', N'Gamesa', 15.00, 140);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (115, N'Desodorante Rexona Clinical 48g', '7506306212129', N'Rexona', 70.00, 35);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (116, N'Canada Dry Ginger Ale 600ml', '7501072900039', N'Canada Dry', 17.50, 90);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (117, N'Takis Zombies 62g', '7506173111484', N'Barcel', 17.00, 160);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (118, N'Salchicha FUD de Pavo 500g', '7501040000027', N'FUD', 60.00, 50);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (119, N'Cereal Zucaritas 260g', '7501001210019', N'Kelloggs', 45.00, 60);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (120, N'Azucar Zulka Morena 1kg', '7501022200014', N'Zulka', 35.00, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (121, N'Agua de Jamaica Genuina 1L', '7501013112350', N'Del Valle', 22.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (122, N'Kranky 50g', '7501003611142', N'Ricolino', 14.00, 170);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (123, N'Mantequilla Lala sin Sal 90g', '7501020556218', N'Lala', 20.00, 65);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (124, N'Galletas Habaneras 117g', '7501001111156', N'Nabisco', 16.00, 130);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (125, N'Toallitas Humedas Huggies 80pz', '7501049710015', N'Huggies', 40.00, 50);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (126, N'Corona Extra Cerveza 355ml', '7501064111019', N'Corona', 23.00, 100);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (127, N'Cheetos Poffs 48g', '7501011116627', N'Sabritas', 16.00, 150);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (128, N'Danette Vainilla 100g', '7501059910029', N'Danone', 12.00, 110);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (129, N'Cereal Choco Krispis 300g', '7501001210026', N'Kelloggs', 48.00, 55);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (130, N'Harina de Trigo San Blas 1kg', '7501022200021', N'San Blas', 20.00, 90);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (131, N'Victoria Cerveza 355ml', '7501064111026', N'Victoria', 22.00, 110);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (132, N'Duvalin 15g', '7501003611159', N'Ricolino', 6.00, 350);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (133, N'Leche Deslactosada Santa Clara 1L', '7506192500025', N'Santa Clara', 29.50, 60);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (134, N'Galletas de Animalitos 100g', '7501001111163', N'Gamesa', 10.00, 200);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (135, N'Jabon Escudo Antibacterial 150g', '7500435126114', N'Escudo', 18.00, 100);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (136, N'Modelo Especial Cerveza 355ml', '7501064111033', N'Modelo', 24.00, 95);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (137, N'Pop-Tarts Fresa 104g', '7501001210033', N'Kelloggs', 25.00, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (138, N'Crema para peinar Sedal 300ml', '7506306212136', N'Sedal', 42.00, 50);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (139, N'Sopa Nissin tipo Udon', '7503002343022', N'Nissin', 18.00, 120);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (140, N'Caf Nescafe Clasico 42g', '7501059300034', N'Nescafe', 25.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (141, N'Tecate Light Cerveza 355ml', '7503020101033', N'Tecate', 20.00, 120);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (142, N'Cheetos Flamin Hot 58g', '7501011116642', N'Sabritas', 17.50, 140);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (143, N'Yogurt Oikos Griego Natural 150g', '7501059910036', N'Danone', 28.00, 60);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (144, N'Tostadas Charras 300g', '7501027100026', N'Charras', 23.00, 85);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (145, N'Cotonetes Q-tips 75pz', '7501001230024', N'Q-tips', 15.00, 100);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (146, N'Indio Cerveza 355ml', '7503020101040', N'Indio', 21.00, 115);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (147, N'Hot Nuts 50g', '7501044300027', N'Barcel', 12.00, 180);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (148, N'Leche Organica Lala 1L', '7501020502611', N'Lala', 32.00, 50);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (149, N'Pan Arabe Bimbo', '7501000112136', N'Bimbo', 35.00, 60);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (150, N'Salsa Catsup Del Monte 320g', '7501003100028', N'Del Monte', 19.00, 90);
-- Block 4/5: Groceries & Hygiene
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (151, N'XX Lager Cerveza 355ml', '7503020101057', N'Dos Equis', 23.00, 105);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (152, N'Sabritones 160g', '7501011116658', N'Sabritas', 28.00, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (153, N'Media Crema Lala 250ml', '7501020520219', N'Lala', 18.00, 95);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (154, N'Galletas Ritz 114g', '7501001111170', N'Nabisco', 20.00, 110);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (155, N'Acondicionador Pantene Restauracion 400ml', '7500435137219', N'Pantene', 55.00, 45);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (156, N'Sol Cerveza 355ml', '7503020101064', N'Sol', 20.00, 125);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (157, N'Pulparindo 14g', '7501007000024', N'De La Rosa', 3.00, 600);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (158, N'Championes Herdez Enteros 186g', '7501003100035', N'Herdez', 17.00, 85);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (159, N'Caf de Grano Legal 250g', '7501022200038', N'Legal', 60.00, 40);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (160, N'Arroz Verde Valle Super Extra 907g', '7501027100033', N'Verde Valle', 28.00, 75);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (161, N'Heineken Cerveza 355ml', '7503020101071', N'Heineken', 29.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (162, N'Obleas con Cajeta Aldama 10pz', '7501045200034', N'Aldama', 30.00, 90);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (163, N'Leche Sello Rojo Entera 1L', '7501049410021', N'Sello Rojo', 25.00, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (164, N'Barritas Fresa 75g', '7501000121329', N'Marinela', 12.00, 160);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (165, N'Suavizante de Telas Downy 850ml', '7500435137226', N'Downy', 35.00, 60);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (166, N'Clamato 946ml', '7501072900046', N'Clamato', 40.00, 55);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (167, N'Runners 50g', '7506173111491', N'Barcel', 15.00, 140);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (168, N'Chorizo FUD de Cerdo 200g', '7501040000034', N'FUD', 30.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (169, N'Gelatina D''Gari Sabor Fresa 120g', '7501003611166', N'D''Gari', 15.00, 110);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (170, N'Lenteja Verde Valle 500g', '7501027100040', N'Verde Valle', 22.00, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (171, N'Monster Energy Drink 473ml', '7503006300013', N'Monster', 38.00, 60);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (172, N'Papas Toreadas 55g', '7501011116665', N'Sabritas', 17.00, 130);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (173, N'Chamito Yoghurt para beber 100g', '7501059910043', N'Danone', 8.00, 150);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (174, N'Triki-Trakes 100g', '7501000121337', N'Marinela', 18.00, 120);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (175, N'Lysol Desinfectante Spray 400g', '7501058610021', N'Lysol', 80.00, 30);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (176, N'Bohemia Pilsner Cerveza 355ml', '7503020101088', N'Bohemia', 26.00, 75);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (177, N'Pelon Pelo Rico 30g', '7501003611173', N'Lorena', 10.00, 250);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (178, N'Tofu Natural 300g', '7503013456029', N'Soyamigo', 40.00, 40);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (179, N'Atun Tuny en Aceite 140g', '7501045400116', N'Tuny', 20.00, 100);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (180, N'Pasta de Dientes BEX 75ml', '7509546067728', N'BEX', 20.00, 90);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (181, N'Agua Fresca Horchata Deliciosa 1L', '7501013112367', N'Deliciosa', 20.00, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (182, N'Galletas Oreo 114g', '7501001111187', N'Nabisco', 21.00, 130);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (183, N'Leche de Almendra Silk 946ml', '7506192500032', N'Silk', 45.00, 50);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (184, N'Bolillo 1pz', '7501000121343', N'Generico', 2.50, 300);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (185, N'Crema Corporal Nivea 200ml', '7501054710016', N'Nivea', 48.00, 60);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (186, N'Delaware Punch 600ml', '7501055300040', N'Delaware', 15.00, 90);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (187, N'Picafresa 12g', '7501003611180', N'Dulces Vero', 2.00, 700);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (188, N'Tocino FUD Ahumado 250g', '7501040000041', N'FUD', 70.00, 45);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (189, N'Salsa Botanera Bufalo Clasica 150ml', '7501003100042', N'Bufalo', 12.00, 140);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (190, N'Te Manzanilla McCormick 25 sobres', '7501003312360', N'McCormick', 30.00, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (191, N'Stella Artois Cerveza 330ml', '7503020101095', N'Stella Artois', 32.00, 65);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (192, N'Galletas Chokis 90g', '7501001111194', N'Gamesa', 19.00, 120);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (193, N'Kefir Lala Natural 240g', '7501020531253', N'Lala', 22.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (194, N'Pan Oroweat 12 granos 680g', '7501002410021', N'Oroweat', 65.00, 35);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (195, N'Tinte para Cabello Garnier Nutrisse', '7509552820017', N'Garnier', 75.00, 25);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (196, N'Del Valle Naranja 1L', '7501013112374', N'Del Valle', 24.00, 85);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (197, N'Lucas Muecas Sanda', '7501003611197', N'Lucas', 11.00, 180);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (198, N'Queso Cotija Molido 100g', '7503013456036', N'Generico', 30.00, 50);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (199, N'Aceitunas La Espaola Verdes', '7501017001261', N'La Espaola', 45.00, 40);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (200, N'Sal de Mesa La Fina 1kg', '7501022200045', N'La Fina', 15.00, 100);
-- Block 5/5: Final Mix
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (201, N'Carta Blanca Cerveza 355ml', '7503020101101', N'Carta Blanca', 19.00, 130);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (202, N'Cajeta Coronado Quemada 360g', '7501045200041', N'Coronado', 48.00, 50);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (203, N'Leche Nutrileche 1L', '7501020502628', N'Nutrileche', 22.00, 90);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (204, N'Platanitos Fritos 100g', '7501011116672', N'Generico', 20.00, 100);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (205, N'Enjuague Bucal Listerine Cool Mint 250ml', '7501001230031', N'Listerine', 38.00, 65);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (206, N'Sidral Mundet 600ml', '7501055300057', N'Mundet', 16.50, 110);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (207, N'Glorias de Linares 10pz', '7501045200058', N'De La Garza', 50.00, 40);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (208, N'Tostadas de Maiz Sanissimo 200g', '7501027100057', N'Sanissimo', 30.00, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (209, N'Vino Tinto Gato Negro Cabernet 750ml', '7501003100059', N'Gato Negro', 95.00, 20);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (210, N'Vinagre Blanco Barrilito 1L', '7501017001278', N'Barrilito', 12.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (211, N'Pascual Boing Mango 500ml', '7501022000024', N'Pascual', 11.50, 145);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (212, N'Papas Fritas con Sal 45g', '7501011116689', N'Generico', 15.00, 160);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (213, N'Leche de Soya Ades Natural 946ml', '7506192500049', N'Ades', 38.00, 55);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (214, N'Galletas Doradas 100g', '7501000121350', N'Generico', 14.00, 130);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (215, N'Paales Kleenbebe Suavelastic Etapa 4 40pz', '7501049710022', N'Kleenbebe', 150.00, 20);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (216, N'Sangria Seorial 600ml', '7501072900053', N'Seorial', 17.00, 95);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (217, N'Gomitas Mogul Aros de Frutas 120g', '7501003611203', N'Mogul', 20.00, 100);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (218, N'Queso Manchego Noche Buena 250g', '7501040000058', N'Noche Buena', 55.00, 45);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (219, N'Salsa Inglesa Crosse & Blackwell 145ml', '7501007410038', N'Crosse & Blackwell', 28.00, 60);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (220, N'Miel de Abeja Carlota 500g', '7501003312377', N'Carlota', 80.00, 30);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (221, N'Arizona Te Verde 680ml', '7503006300020', N'Arizona', 20.00, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (222, N'Chicharrones de Harina 100g', '7501011116696', N'Generico', 18.00, 110);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (223, N'Leche en Polvo Nido Fortificada 360g', '7501059300041', N'Nestle', 90.00, 35);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (224, N'Galletas Oreo Vainilla 114g', '7501001111200', N'Nabisco', 21.00, 125);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (225, N'Jabon para ropa Foca 1kg', '7501022200052', N'Foca', 30.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (226, N'Fresca Toronja 600ml', '7501055300064', N'Fresca', 16.00, 100);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (227, N'Bubu Lubu Hielo 35g', '7501003611210', N'Ricolino', 10.00, 200);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (228, N'Crema de Avellanas Nutella 350g', '7501003110027', N'Nutella', 85.00, 40);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (229, N'Pan de Muerto (Temporada)', '7501000121367', N'Generico', 25.00, 50);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (230, N'Veladora Aromatica', '7503013456043', N'Generico', 15.00, 90);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (231, N'Ron Bacardi Blanco 750ml', '7501003100066', N'Bacardi', 250.00, 15);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (232, N'Palomitas ACT II Mantequilla 99g', '7501001210040', N'ACT II', 12.00, 140);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (233, N'Leche de Coco Calahua 1L', '7501027100064', N'Calahua', 42.00, 30);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (234, N'Tostadas Regia Nortea 250g', '7501036611026', N'Regia', 20.00, 75);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (235, N'Limpiavidrios Windex 500ml', '7501058610038', N'Windex', 32.00, 50);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (236, N'Tequila Jose Cuervo Especial 750ml', '7501003100073', N'Jose Cuervo', 300.00, 12);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (237, N'Tamaroca 10g', '7501007000031', N'De La Rosa', 4.00, 400);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (238, N'Yogurt Bebible Lala Fresa 220g', '7501020531260', N'Lala', 10.00, 120);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (239, N'Salsa de Soya Kikkoman 150ml', '7501007410045', N'Kikkoman', 50.00, 35);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (240, N'Cajeta envinada Real de Potosi 350g', '7501045200065', N'Real de Potosi', 55.00, 45);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (241, N'Brandy Presidente 700ml', '7501003100080', N'Presidente', 180.00, 18);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (242, N'Papas de Camote Fritas 80g', '7501011116702', N'Generico', 25.00, 60);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (243, N'Leche Fortificada Liconsa 1L', '7501020502635', N'Liconsa', 15.00, 100);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (244, N'Pan Ezequiel 500g', '7501002410038', N'Food for Life', 85.00, 25);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (245, N'Pilas Duracell AA 4pz', '7501054710023', N'Duracell', 80.00, 40);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (246, N'Vodka Smirnoff 750ml', '7501003100097', N'Smirnoff', 220.00, 16);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (247, N'Chicles Trident Menta 12pz', '7501001230048', N'Trident', 12.00, 200);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (248, N'Sardinas en Tomate Guaymex 156g', '7501045400123', N'Guaymex', 25.00, 70);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (249, N'Granola casera 100g', '7503013456050', N'Generico', 18.00, 80);
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES (250, N'Encendedor BIC', '7501001230055', N'BIC', 10.00, 150);

    -- Phase 3: Finalize Insertion
    PRINT 'All 250 products have been inserted.';
    SET IDENTITY_INSERT [dbo].[Producto] OFF;

    -- Reseed the identity to the last value inserted plus one, ensuring new records start from 251.
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 250);

    PRINT 'Identity insert is OFF. Identity counter has been reseeded.';

END TRY
BEGIN CATCH
    -- Error handling
    IF @@TRANCOUNT > 0
    BEGIN
        ROLLBACK TRANSACTION;
    END

    -- Re-throw the error
    DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
    DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
    DECLARE @ErrorState INT = ERROR_STATE();

    RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

    PRINT 'An error occurred. Transaction has been rolled back.';
END CATCH;

IF @@TRANCOUNT > 0
BEGIN
    COMMIT TRANSACTION;
    PRINT 'Transaction committed successfully. Seeding complete.';
END
