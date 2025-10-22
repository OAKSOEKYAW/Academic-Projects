CREATE TABLE Administrator
(
	AdministratorID varchar(30) Not Null Primary Key,
	AdministratorName varchar(30) Not Null,
	AdministratorPassword varchar(30) Not Null,
	AdministratorPhone varchar(30) Not Null,
	AdministratorAddress varchar(255) Not Null,
	AdministratorEmail varchar(50) Not Null
);

Select * from Administrator

CREATE TABLE FitnessActivityTB
(
	FitnessActivityID varchar(30) Not Null Primary Key,
	FitnessActivityName varchar(30) Not Null,
	MetricOne varchar(30) Not Null,
	MetricTwo varchar(30) Not Null,
	MetricThree varchar(30) Not Null
);

Select * from FitnessActivityTB

CREATE TABLE AppUserTB
(
	AppUserID varchar(30) Not Null Primary Key,
	AppUserName varchar(30) Not Null,
	AppUserPassword varchar(30) Not Null,
	AppUserPhone varchar(30) Not Null,
	AppUserEmail varchar(50) Not Null,
);

CREATE TABLE TrackTB
(
	TrackID varchar(30) Not Null Primary Key,
	AppUserID varchar(30) Not Null,
	FitnessActivityID varchar(30) Not Null,
	UserActivityName varchar(50) Not Null,
	Goal int Not Null,
	TotalCalorieBurn int,
	TrackStatus varchar(30),
	TrackDate varchar(30) Not Null,
	Foreign Key(AppUserID) REFERENCES AppUserTB(AppUserID),
	Foreign Key(FitnessActivityID) REFERENCES FitnessActivityTB(FitnessActivityID),
);