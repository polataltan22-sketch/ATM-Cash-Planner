create database Machines;

create table ATM(
ATM_ID varchar(4) not null,
Forecast_Date date primary key,
Predicted decimal(10,2)not null,
Load decimal(10,2) not null
);