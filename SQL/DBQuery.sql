create database Machines;

create table ATM(
ATM_ID varchar(4) not null,
Forecast_Date date primary key,
Predicted decimal(10,2)not null,
Load decimal(10,2) not null
);

ALTER TABLE dbo.ATM 
DROP CONSTRAINT PK__ATM__BC43011BF473CDD4;

ALTER TABLE dbo.ATM 
ADD CONSTRAINT PK_ATM PRIMARY KEY (ATM_ID, Forecast_Date);
