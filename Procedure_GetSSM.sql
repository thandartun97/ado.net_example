create proc getSSN
(@ID int)
as begin
select SSN from EMP 
where ID = @ID
end