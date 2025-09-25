create proc ViewByID
(@ID int)
as begin
select *from EMP
where id = @ID
end