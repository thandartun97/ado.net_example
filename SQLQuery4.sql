Create table BookCategory(
Id int primary key identity,
CategoryName varchar(20)
)

Create table Book(
Id int primary key identity,
Name Varchar(50),
Category int references BookCategory(Id),
Price int
)

insert into BookCategory values('Programming')
go
insert into BookCategory values('Cloud Computing')
go
insert into BookCategory values('Machine Learning')

select*from BookCategory