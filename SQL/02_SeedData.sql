-- Sales Tracker Seed Data
-- Sample data for testing

-- =============================================
-- USERS (Admin user - password: Admin123!)
-- Password hash generated using BCrypt
-- =============================================
INSERT INTO Users (Username, PasswordHash, Email, FirstName, LastName, IsActive, SalespersonId) VALUES 
    ('admin', '$2a$11$FbPBR7tZPopbHPv9sq2O4.jSFyzC/OxnUmKaI2j6Q4SRs1B6oechi', 'admin@salestracker.com', 'System', 'Administrator', 1, NULL);

-- =============================================
-- PRODUCT STYLES (4 styles)
-- =============================================
INSERT INTO ProductStyles (StyleName) VALUES 
    ('Mountain'),
    ('Trek'),
    ('Road'),
    ('Performance');

-- =============================================
-- MANUFACTURERS (10 manufacturers)
-- =============================================
INSERT INTO Manufacturers (ManufacturerName) VALUES 
    ('Trek Bikes'),
    ('Specialized'),
    ('Giant'),
    ('Cannondale'),
    ('Scott'),
    ('Santa Cruz'),
    ('Cervelo'),
    ('Pinarello'),
    ('BMC'),
    ('Canyon');

-- =============================================
-- PRODUCTS (20 products - bikes)
-- =============================================
INSERT INTO Products (Name, ManufacturerId, StyleId, PurchasePrice, SalePrice, QtyOnHand, CommissionPercentage) VALUES 
    ('Fuel EX 8', 1, 1, 2500.00, 3999.99, 15, 5.00),
    ('Domane SL 5', 1, 3, 2000.00, 3299.99, 20, 5.00),
    ('Stumpjumper Expert', 2, 1, 3000.00, 4799.99, 10, 5.50),
    ('Tarmac SL7', 2, 4, 5000.00, 7999.99, 8, 6.00),
    ('Trance X 29', 3, 1, 2200.00, 3499.99, 18, 5.00),
    ('Defy Advanced 2', 3, 3, 1800.00, 2899.99, 22, 4.50),
    ('Scalpel Carbon 3', 4, 4, 3500.00, 5599.99, 12, 5.50),
    ('Synapse Carbon', 4, 3, 2100.00, 3399.99, 16, 5.00),
    ('Spark RC 900', 5, 4, 4000.00, 6399.99, 6, 6.00),
    ('Addict RC 30', 5, 3, 2800.00, 4499.99, 14, 5.50),
    ('Hightower C R', 6, 1, 3200.00, 5099.99, 9, 5.50),
    ('Bronson C S', 6, 1, 2900.00, 4599.99, 11, 5.00),
    ('S5 Disc', 7, 4, 6000.00, 9599.99, 5, 6.50),
    ('Caledonia 5', 7, 3, 2400.00, 3799.99, 13, 5.00),
    ('Dogma F', 8, 4, 8000.00, 12799.99, 4, 7.00),
    ('Paris Disc', 8, 3, 3000.00, 4799.99, 10, 5.50),
    ('Roadmachine 01', 9, 3, 3500.00, 5599.99, 8, 5.50),
    ('Teammachine SLR', 9, 4, 5500.00, 8799.99, 6, 6.00),
    ('Aeroad CF SLX', 10, 4, 4500.00, 7199.99, 7, 6.00),
    ('Grail CF SL', 10, 2, 2600.00, 4199.99, 15, 5.00);

-- =============================================
-- SALESPERSONS (8 salespersons - first 2 are managers)
-- =============================================
DECLARE @ManagerId1 INT, @ManagerId2 INT;

INSERT INTO Salespersons (FirstName, LastName, StartDate, TerminationDate, ManagerId) 
VALUES ('John', 'Smith', '2018-01-15', NULL, NULL);
SET @ManagerId1 = SCOPE_IDENTITY();

INSERT INTO Salespersons (FirstName, LastName, StartDate, TerminationDate, ManagerId) 
VALUES ('Sarah', 'Johnson', '2018-06-01', NULL, NULL);
SET @ManagerId2 = SCOPE_IDENTITY();

INSERT INTO Salespersons (FirstName, LastName, StartDate, TerminationDate, ManagerId) VALUES 
    ('Michael', 'Davis', '2020-02-01', NULL, @ManagerId1),
    ('Emily', 'Miller', '2020-05-15', NULL, @ManagerId1),
    ('David', 'Wilson', '2020-07-22', NULL, @ManagerId1),
    ('Jessica', 'Moore', '2020-09-10', NULL, @ManagerId2),
    ('Christopher', 'Taylor', '2021-01-05', NULL, @ManagerId2),
    ('Amanda', 'Anderson', '2021-03-18', '2024-12-31', @ManagerId2);

-- =============================================
-- SALESPERSON ADDRESSES (1-2 per salesperson)
-- =============================================
INSERT INTO SalespersonAddresses (SalespersonId, StreetAddress1, StreetAddress2, City, State, Zip, Country, IsPrimary) VALUES 
    (1, '123 Main St', 'Suite 100', 'New York', 'NY', '10001', 'USA', 1),
    (1, '456 Park Ave', NULL, 'New York', 'NY', '10022', 'USA', 0),
    (2, '789 Oak Blvd', NULL, 'Los Angeles', 'CA', '90001', 'USA', 1),
    (3, '321 Pine Rd', 'Apt 5B', 'Chicago', 'IL', '60601', 'USA', 1),
    (3, '654 Elm St', NULL, 'Chicago', 'IL', '60602', 'USA', 0),
    (4, '987 Maple Dr', NULL, 'Houston', 'TX', '77001', 'USA', 1),
    (5, '147 Cedar Ln', NULL, 'Phoenix', 'AZ', '85001', 'USA', 1),
    (6, '258 Birch Way', 'Unit 12', 'Philadelphia', 'PA', '19101', 'USA', 1),
    (6, '369 Spruce Ct', NULL, 'Philadelphia', 'PA', '19102', 'USA', 0),
    (7, '741 Willow Ave', NULL, 'San Antonio', 'TX', '78201', 'USA', 1),
    (8, '852 Aspen Blvd', NULL, 'San Diego', 'CA', '92101', 'USA', 1);

-- =============================================
-- SALESPERSON PHONES (1-2 per salesperson) - E.164 format
-- =============================================
INSERT INTO SalespersonPhones (SalespersonId, PhoneNumber, Extension, IsPrimary) VALUES 
    (1, '+12125550101', '101', 1),
    (1, '+12125550102', NULL, 0),
    (2, '+13105550201', '201', 1),
    (3, '+13125550301', NULL, 1),
    (3, '+13125550302', '302', 0),
    (4, '+17135550401', NULL, 1),
    (5, '+16025550501', '501', 1),
    (6, '+12155550601', NULL, 1),
    (6, '+12155550602', NULL, 0),
    (7, '+12105550701', '701', 1),
    (8, '+16195550801', NULL, 1);

-- =============================================
-- SALESPERSON USERS (1 per salesperson - password: Welcome123!)
-- Password hash generated using BCrypt
-- =============================================
INSERT INTO Users (Username, PasswordHash, Email, FirstName, LastName, IsActive, SalespersonId) VALUES 
    ('john.smith', '$2a$11$4N5UmzT16QeH2bbhs9IdE.oghHtj492DJwJ7OmscntlR7j96sV7ay', 'john.smith@salestracker.local', 'John', 'Smith', 1, 1),
    ('sarah.johnson', '$2a$11$4N5UmzT16QeH2bbhs9IdE.oghHtj492DJwJ7OmscntlR7j96sV7ay', 'sarah.johnson@salestracker.local', 'Sarah', 'Johnson', 1, 2),
    ('michael.davis', '$2a$11$4N5UmzT16QeH2bbhs9IdE.oghHtj492DJwJ7OmscntlR7j96sV7ay', 'michael.davis@salestracker.local', 'Michael', 'Davis', 1, 3),
    ('emily.miller', '$2a$11$4N5UmzT16QeH2bbhs9IdE.oghHtj492DJwJ7OmscntlR7j96sV7ay', 'emily.miller@salestracker.local', 'Emily', 'Miller', 1, 4),
    ('david.wilson', '$2a$11$4N5UmzT16QeH2bbhs9IdE.oghHtj492DJwJ7OmscntlR7j96sV7ay', 'david.wilson@salestracker.local', 'David', 'Wilson', 1, 5),
    ('jessica.moore', '$2a$11$4N5UmzT16QeH2bbhs9IdE.oghHtj492DJwJ7OmscntlR7j96sV7ay', 'jessica.moore@salestracker.local', 'Jessica', 'Moore', 1, 6),
    ('christopher.taylor', '$2a$11$4N5UmzT16QeH2bbhs9IdE.oghHtj492DJwJ7OmscntlR7j96sV7ay', 'christopher.taylor@salestracker.local', 'Christopher', 'Taylor', 1, 7),
    ('amanda.anderson', '$2a$11$4N5UmzT16QeH2bbhs9IdE.oghHtj492DJwJ7OmscntlR7j96sV7ay', 'amanda.anderson@salestracker.local', 'Amanda', 'Anderson', 0, 8);

-- =============================================
-- CUSTOMERS (20 customers)
-- =============================================
INSERT INTO Customers (FirstName, LastName, StartDate) VALUES 
    ('William', 'Anderson', '2020-05-15'),
    ('Elizabeth', 'Martinez', '2020-08-20'),
    ('James', 'Taylor', '2020-11-10'),
    ('Patricia', 'Thomas', '2021-02-05'),
    ('Richard', 'Hernandez', '2021-04-18'),
    ('Linda', 'Moore', '2021-06-30'),
    ('Charles', 'Jackson', '2021-09-12'),
    ('Barbara', 'Lee', '2021-11-25'),
    ('Joseph', 'Perez', '2022-01-08'),
    ('Susan', 'Thompson', '2022-03-22'),
    ('Thomas', 'White', '2022-05-14'),
    ('Margaret', 'Harris', '2022-07-28'),
    ('Christopher', 'Sanchez', '2022-09-10'),
    ('Nancy', 'Clark', '2022-11-20'),
    ('Daniel', 'Ramirez', '2023-01-15'),
    ('Karen', 'Lewis', '2023-03-28'),
    ('Paul', 'Robinson', '2023-05-10'),
    ('Betty', 'Walker', '2023-07-22'),
    ('Mark', 'Young', '2023-09-05'),
    ('Helen', 'Allen', '2023-11-18');

-- =============================================
-- CUSTOMER ADDRESSES (1-2 per customer)
-- =============================================
INSERT INTO CustomerAddresses (CustomerId, StreetAddress1, StreetAddress2, City, State, Zip, Country, IsPrimary) VALUES 
    (1, '100 Business Blvd', 'Suite 500', 'Seattle', 'WA', '98101', 'USA', 1),
    (1, '200 Commerce Way', NULL, 'Seattle', 'WA', '98102', 'USA', 0),
    (2, '300 Corporate Dr', NULL, 'Denver', 'CO', '80201', 'USA', 1),
    (3, '400 Enterprise St', 'Floor 10', 'Boston', 'MA', '02101', 'USA', 1),
    (3, '500 Industry Ln', NULL, 'Boston', 'MA', '02102', 'USA', 0),
    (4, '600 Trade Ave', NULL, 'Atlanta', 'GA', '30301', 'USA', 1),
    (5, '700 Market Blvd', 'Unit 25', 'Miami', 'FL', '33101', 'USA', 1),
    (6, '800 Exchange Rd', NULL, 'Portland', 'OR', '97201', 'USA', 1),
    (6, '900 Finance Way', NULL, 'Portland', 'OR', '97202', 'USA', 0),
    (7, '1000 Capital St', NULL, 'Nashville', 'TN', '37201', 'USA', 1),
    (8, '1100 Venture Dr', 'Suite 300', 'Minneapolis', 'MN', '55401', 'USA', 1),
    (9, '1200 Growth Ave', NULL, 'Detroit', 'MI', '48201', 'USA', 1),
    (10, '1300 Success Blvd', NULL, 'Cleveland', 'OH', '44101', 'USA', 1),
    (10, '1400 Progress Ln', 'Apt 7', 'Cleveland', 'OH', '44102', 'USA', 0),
    (11, '1500 Innovation Way', NULL, 'Pittsburgh', 'PA', '15201', 'USA', 1),
    (12, '1600 Technology Dr', NULL, 'Baltimore', 'MD', '21201', 'USA', 1),
    (13, '1700 Digital St', 'Floor 5', 'Milwaukee', 'WI', '53201', 'USA', 1),
    (14, '1800 Network Ave', NULL, 'Kansas City', 'MO', '64101', 'USA', 1),
    (14, '1900 Connect Blvd', NULL, 'Kansas City', 'MO', '64102', 'USA', 0),
    (15, '2000 Cloud Rd', NULL, 'Salt Lake City', 'UT', '84101', 'USA', 1),
    (16, '2100 Data Ln', 'Suite 150', 'Raleigh', 'NC', '27601', 'USA', 1),
    (17, '2200 Cyber Way', NULL, 'Richmond', 'VA', '23219', 'USA', 1),
    (18, '2300 Virtual Dr', NULL, 'Louisville', 'KY', '40201', 'USA', 1),
    (18, '2400 Stream Ave', 'Unit 8', 'Louisville', 'KY', '40202', 'USA', 0),
    (19, '2500 Platform Blvd', NULL, 'Oklahoma City', 'OK', '73101', 'USA', 1),
    (20, '2600 Solution St', NULL, 'Hartford', 'CT', '06101', 'USA', 1);

-- =============================================
-- CUSTOMER PHONES (1-2 per customer) - E.164 format
-- =============================================
INSERT INTO CustomerPhones (CustomerId, PhoneNumber, Extension, IsPrimary) VALUES 
    (1, '+12065551001', '100', 1),
    (1, '+12065551002', NULL, 0),
    (2, '+13035552001', NULL, 1),
    (3, '+16175553001', '300', 1),
    (3, '+16175553002', NULL, 0),
    (4, '+14045554001', NULL, 1),
    (5, '+13055555001', '500', 1),
    (6, '+15035556001', NULL, 1),
    (6, '+15035556002', '602', 0),
    (7, '+16155557001', NULL, 1),
    (8, '+16125558001', '800', 1),
    (9, '+13135559001', NULL, 1),
    (10, '+12165551010', NULL, 1),
    (10, '+12165551011', '1011', 0),
    (11, '+14125551101', NULL, 1),
    (12, '+14105551201', '1200', 1),
    (13, '+14145551301', NULL, 1),
    (14, '+18165551401', NULL, 1),
    (14, '+18165551402', '1402', 0),
    (15, '+18015551501', NULL, 1),
    (16, '+19195551601', '1600', 1),
    (17, '+18045551701', NULL, 1),
    (18, '+15025551801', NULL, 1),
    (18, '+15025551802', '1802', 0),
    (19, '+14055551901', NULL, 1),
    (20, '+18605552001', '2000', 1);

-- =============================================
-- DISCOUNTS (10 discounts)
-- =============================================
INSERT INTO Discounts (ProductId, BeginDate, EndDate, DiscountPercentage) VALUES 
    (1, '2025-11-20', '2025-11-30', 15.00),
    (3, '2025-12-01', '2025-12-31', 10.00),
    (5, '2025-11-25', '2025-12-25', 20.00),
    (7, '2026-01-01', '2026-01-15', 12.50),
    (9, '2025-12-15', '2026-01-05', 5.00),
    (11, '2026-01-10', '2026-01-31', 8.00),
    (13, '2026-02-01', '2026-02-14', 25.00),
    (15, '2026-02-15', '2026-02-28', 10.00),
    (17, '2026-03-01', '2026-03-15', 15.00),
    (19, '2026-03-10', '2026-03-31', 7.50);

-- =============================================
-- DISPLAY COUNTS
-- =============================================
SELECT 'Users' AS TableName, COUNT(*) AS RecordCount FROM Users
UNION ALL SELECT 'ProductStyles', COUNT(*) FROM ProductStyles
UNION ALL SELECT 'Manufacturers', COUNT(*) FROM Manufacturers
UNION ALL SELECT 'Products', COUNT(*) FROM Products
UNION ALL SELECT 'Salespersons', COUNT(*) FROM Salespersons
UNION ALL SELECT 'SalespersonAddresses', COUNT(*) FROM SalespersonAddresses
UNION ALL SELECT 'SalespersonPhones', COUNT(*) FROM SalespersonPhones
UNION ALL SELECT 'Customers', COUNT(*) FROM Customers
UNION ALL SELECT 'CustomerAddresses', COUNT(*) FROM CustomerAddresses
UNION ALL SELECT 'CustomerPhones', COUNT(*) FROM CustomerPhones
UNION ALL SELECT 'Discounts', COUNT(*) FROM Discounts;
