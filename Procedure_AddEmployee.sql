Create proc AddEmployee(
@Name varchar(20),
@SSN int,
@DeptID int,
@ID int output
)
as
begin 
if exists(select* from Department where ID = @DeptID)
if not exists (select *from emp where SSN = @SSN)
begin
insert into EMP(name, SSN, DeptID)
values(@Name, @SSN, @DeptID)
set @ID = @@IDENTITY
end
end