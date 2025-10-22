Create Table Customer
(
	CustomerID varchar (40) Primary Key Not Null,
	CustomerName varchar (100) Not Null,
	CustomerEmail varchar (100) Not Null,
	CustomerPassword varchar (30) Not Null,
	CustomerDOB date Not Null,
	CustomerPhoneNumber varchar (30)
)

Insert into Customer (CustomerID, CustomerName, CustomerEmail, CustomerPassword, CustomerDOB, CustomerPhoneNumber)
Values
('CU_0001', 'Jay Culter',     'jay1@gmail.com',   'jay123',    '1978-02-14', '198768745'),
('CU_0002', 'Chris Bumstead', 'chris1@gmail.com', 'cbum123',   '1980-09-17', '12984579'),
('CU_0003', 'Devon Larrat',   'devon1@gmail.com', 'devon123',  '1976-11-24', '14372957'),
('CU_0004', 'Lee Priest ',    'lee1@gmail.com',   'lee123',    '1975-04-4',  '19875947'),
('CU_0005', 'Ronnie Coleman', 'ronie1@gmail.com', 'ronnie123', '1966-07-23', '15638549')

Select * from Customer










Create Table Staff
(
	StaffID varchar (40) Primary Key Not Null,
	StaffName varchar (100) Not Null,
	StaffEmail varchar (100) Not Null,
	StaffPassword varchar (30) Not Null,
	StaffDOB date Not Null,
	StaffAddress varchar (100) Not Null,
	StaffPhoneNumber varchar (30) Not Null
)
Insert into Staff (StaffID, StaffName, StaffEmail, StaffPassword, StaffDOB, StaffAddress, StaffPhoneNumber)
Values
('ST_0001', 'James', 'james1@gmail.com', 'james123', '1988-02-27', 'Austin, Texas', '18374938'),
('ST_0002', 'Kevin', 'kevin1@gmail.com', 'kevin123', '1990-09-17', 'Austin, Texas', '14837459'),
('ST_0003', 'Peter', 'peter1@gmail.com', 'peter123', '1997-05-22', 'Austin, Texas', '13458379')

Insert into Staff (StaffID, StaffName, StaffEmail, StaffPassword, StaffDOB, StaffAddress, StaffPhoneNumber)
Values
('ST_0004', 'Jake', 'jake1@gmail.com', 'jake123', '1988-09-28', 'Austin, Texas', '17856978')
Select * from Staff


Create Table Movie
(
	MovieID varchar (40) Primary Key Not Null,
	MovieTitle varchar (100) Not Null,
	Genre varchar (100) Not Null,
	Duration int Not Null,
	AgeRating varchar (10),
	ReleaseDate date,
	LanguageOfMovie varchar (50),
	MovieStartDate date Not Null,
	MovieEndDate date Not Null
)

Insert into Movie (MovieID, MovieTitle, Genre, Duration, AgeRating, ReleaseDate, LanguageOfMovie, 
MovieStartDate, MovieEndDate)
Values
('MV_0001', 'Avatar',   'Science Fiction, Classic', 162, 'PG-13', '2009-12-17', 'English', '2025-01-1',  '2025-01-10'),
('MV_0002', 'Titanic',  'Romance, Melodrama',       194, 'PG-13', '1997-12-19', 'English', '2025-01-1',  '2025-01-10'),
('MV_0003', 'Carry-On', 'Action, Adventure',        119, 'PG-13', '2024-10-15', 'English', '2025-01-11', '2025-01-20'),
('MV_0004', 'Red One',  'Action, Comedy',           123, 'PG-13', '2024-12-13', 'English', '2025-01-11', '2025-01-20')

Select * from Movie


Create Table Screen
(
	ScreenID varchar (40) Primary Key Not Null,
	SeatCapacity int Not Null
)

Insert into Screen (ScreenID, SeatCapacity)
Values
('SC_001', 200),
('SC_002', 100),
('SC_003', 100)

Select * from Screen



Create Table Schedule
(
	ScheduleID varchar (40) Primary Key Not Null,
	ScheduleDate date Not Null,
	ScreenID varchar (40) Not Null,
	MovieID varchar (40) Not Null,
	StaffID varchar (40) Not Null,
	ShowDate date Not Null,
	StartTime time Not Null,
	EndTime time Not Null,
	Foreign Key (ScreenID) references Screen (ScreenID),
	Foreign Key (MovieID) references Movie (MovieID),
	Foreign Key (StaffID) references Staff (StaffID)
)

Insert into Schedule (ScheduleID, ScheduleDate, ScreenID, MovieID, StaffID, ShowDate, StartTime, EndTime)
Values
('SCH_0001', '2024-12-30', 'SC_001', 'MV_0001', 'ST_0001', '2025-01-5',  '20:00:00', '23:00:00'),
('SCH_0002', '2024-12-30', 'SC_001', 'MV_0002', 'ST_0001', '2025-01-6',  '19:00:00', '22:00:00'),
('SCH_0003', '2024-12-30', 'SC_001', 'MV_0003', 'ST_0002', '2025-01-15', '18:00:00', '20:00:00'),
('SCH_0004', '2024-12-30', 'SC_001', 'MV_0004', 'ST_0003', '2025-01-16', '18:00:00', '20:00:00')


Insert into Schedule (ScheduleID, ScheduleDate, ScreenID, MovieID, StaffID, ShowDate, StartTime, EndTime)
Values
('SCH_0005', '2024-12-30', 'SC_001', 'MV_0002', 'ST_0001', '2025-01-6', '13:00:00', '16:00:00'),
('SCH_0006', '2024-12-30', 'SC_001', 'MV_0002', 'ST_0001', '2025-01-7', '13:00:00', '16:00:00'),
('SCH_0007', '2024-12-30', 'SC_001', 'MV_0001', 'ST_0001', '2025-01-5', '14:00:00', '17:00:00')
Select * from Schedule


Select * from Schedule



Select sch.ScheduleID, sch.ScheduleDate, sch.ScreenID, sch.MovieID, m.MovieTitle AS MovieName, m.Genre, m.Duration, m.AgeRating, 
m.LanguageOfMovie AS Language, sch.StaffID, s.StaffName, sch.ShowDate, sch.StartTime, sch.EndTime
From Schedule sch, Movie m, Staff s
Where sch.MovieID = m.MovieID AND sch.StaffID = s.StaffID
Order By m.MovieTitle ASC












Create Table Booking
(
	BookingID varchar (40) Primary Key Not Null,
	CustomerID varchar (40) Not Null,
	ScheduleID varchar (40) Not Null,
	BookingDate date Not Null,
	TotalSeat int Not Null,
	TotalPrice decimal (10,2) Not Null,
	PaymentMethod varchar (20) Not Null,
	Foreign Key (CustomerID) references Customer (CustomerID),
	Foreign Key (ScheduleID) references Schedule (ScheduleID)
)


Insert into Booking (BookingID, CustomerID, ScheduleID, BookingDate, TotalSeat, TotalPrice, PaymentMethod)
Values
('BK_0001', 'CU_0001', 'SCH_0001', '2024-12-30', 2, 24.00, 'Credit Card'),
('BK_0002', 'CU_0002', 'SCH_0002', '2024-12-31', 3, 36.00, 'Credit Card'),
('BK_0003', 'CU_0003', 'SCH_0003', '2025-01-4',  1, 12.00,  'Debit Card'),
('BK_0004', 'CU_0004', 'SCH_0004', '2025-01-6',  2, 24.00,  'Debit Card'),
('BK_0005', 'CU_0005', 'SCH_0004', '2025-01-9',  2, 24.00,  'Credit Card')

Select * from Booking




Create Table SeatType
(
	SeatTypeID varchar (40) Primary Key Not Null,
	SeatType varchar (50) Not Null,
	SeatPrice decimal (10,2) Not Null
)

Insert into SeatType (SeatTypeID, SeatType, SeatPrice)
Values
('SET_001', 'Regular', 12.00),
('SET_002', 'Premium', 18.00),
('SET_003', 'VIP'    , 25.00)

Select * from SeatType





Create Table MVRow
(
	RowID varchar (40) Primary Key Not Null,
	RowName varchar (10) Not Null,
	Capacity int Not Null,
	ScreenID varchar (40) Not Null,
	Foreign Key (ScreenID) references Screen (ScreenID)
)

Insert into MVRow (RowID, RowName, Capacity, ScreenID)
Values
('R_0001', 'A', 10, 'SC_001'),
('R_0002', 'B', 10, 'SC_001'),
('R_0003', 'C', 10, 'SC_001'),
('R_0004', 'D', 10, 'SC_001')

Select * from MVRow


Create Table Seat
(
	SeatID varchar (40) Primary Key Not Null,
	SeatTypeID varchar (40) Not Null,
	RowID varchar (40) Not Null,
	ScreenID varchar (40) Not Null,
	SeatStatus varchar (20) Not Null,
	Foreign Key (SeatTypeID) references SeatType (SeatTypeID),
	Foreign Key (RowID) references MVRow (RowID),
	Foreign Key (ScreenID) references Screen (ScreenID)
)

Insert into Seat (SeatID, SeatTypeID, RowID, ScreenID, SeatStatus)
Values
('SE_0001',  'SET_001', 'R_0001', 'SC_001', 'Booked'),
('SE_0002',  'SET_001', 'R_0001', 'SC_001', 'Booked'),
('SE_0003',  'SET_001', 'R_0001', 'SC_001', 'Booked'),
('SE_0004',  'SET_001', 'R_0001', 'SC_001', 'Booked'),
('SE_0005',  'SET_001', 'R_0001', 'SC_001', 'Booked'),
('SE_0006',  'SET_001', 'R_0001', 'SC_001', 'Available'),
('SE_0007',  'SET_001', 'R_0001', 'SC_001', 'Booked'),
('SE_0008',  'SET_001', 'R_0001', 'SC_001', 'Booked'),
('SE_0009',  'SET_001', 'R_0001', 'SC_001', 'Booked'),
('SE_0010',  'SET_001', 'R_0001', 'SC_001', 'Booked'),
('SE_0011',  'SET_001', 'R_0002', 'SC_001', 'Booked'),
('SE_0012',  'SET_001', 'R_0002', 'SC_001', 'Available')

Select * from Seat





Create Table BookingSeat
(
	BookingID varchar (40) Not Null,
	SeatID varchar (40) Not Null,
	Primary Key (BookingID,SeatID),
	Foreign Key (BookingID) references Booking (BookingID),
	Foreign Key (SeatID) references Seat (SeatID)
)

Insert into BookingSeat (BookingID, SeatID)
Values
('BK_0001', 'SE_0001'),
('BK_0001', 'SE_0002'),
('BK_0002', 'SE_0003'),
('BK_0002', 'SE_0004'),
('BK_0002', 'SE_0005'),
('BK_0003', 'SE_0007'),
('BK_0004', 'SE_0008'),
('BK_0004', 'SE_0009'),
('BK_0005', 'SE_0010'),
('BK_0005', 'SE_0011')

Select * from BookingSeat




Select b.BookingID, c.CustomerID, c.CustomerName, sch.ScheduleID, sch.ScreenID, m.MovieID, m.MovieTitle AS MovieName, sch.ShowDate, 
sch.StartTime, sch.EndTime, b.TotalSeat, b.TotalPrice, b.PaymentMethod
From Booking b, Customer c, Schedule sch, Movie m 
Where b.CustomerID = c.CustomerID AND b.ScheduleID = sch.ScheduleID AND sch.MovieID = m.MovieID











Select b.BookingID, b.CustomerID, c.CustomerName, b.ScheduleID, sch.ScreenID, sch.MovieID, m.MovieTitle AS MovieName, sch.ShowDate, 
sch.StartTime, sch.EndTime, bs.SeatID, st.SeatTypeID, st.SeatType, sr.RowID, sr.RowName, b.TotalSeat, b.TotalPrice, b.PaymentMethod
From Booking b
JOIN Customer c ON b.CustomerID = c.CustomerID
JOIN Schedule sch ON b.ScheduleID = sch.ScheduleID
JOIN Movie m ON sch.MovieID = m.MovieID
JOIN BookingSeat bs ON b.BookingID = bs.BookingID
JOIN Seat s ON bs.SeatID = s.SeatID
JOIN SeatType st ON s.SeatTypeID = st.SeatTypeID
JOIN MVRow sr ON s.RowID = sr.RowID
Order By c.CustomerName

Select Count(TotalSeat) AS [Total Seats Booked]
From Booking

Select sch.MovieID, m.MovieTitle AS MovieName, COUNT(sch.ScheduleID) AS TotalSchedules
From Schedule sch, Movie m
Where sch.MovieID = m.MovieID
Group By sch.MovieID, m.MovieTitle
Order By TotalSchedules DESC



Update Seat
Set SeatStatus = 'Available'
Where SeatStatus = 'Booked'

Select * from Seat



Delete From Staff
Where StaffID = 'ST_0004'

Select * from Staff



