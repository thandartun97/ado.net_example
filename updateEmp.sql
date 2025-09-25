create proc updateEmp
(@Name varchar(50),
@ID int
)
as begin
insert into EMP(name) values(@name)
update emp
set name = @name
where @ID = id
end
