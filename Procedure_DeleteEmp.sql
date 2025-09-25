create proc DeleteEmp
(@ID int)
as begin
delete from EMP
where id = @ID
end