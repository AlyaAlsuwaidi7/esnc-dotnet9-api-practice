CREATE DATABASE CityCatalog;

USE CityCatalog;
GO

CREATE TABLE City (
Id int identity(1,1)PRIMARY KEY,
Name varchar(100),
Country varchar(100),
Population int,
IsCapital bit
);