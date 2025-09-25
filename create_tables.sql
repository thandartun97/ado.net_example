create table Department(
ID int primary key identity,
Name varchar(50) 
)

create table EMP(
ID int primary key identity ,
Name varchar(50) ,
DeptID int references Department(ID),
SSN int
)