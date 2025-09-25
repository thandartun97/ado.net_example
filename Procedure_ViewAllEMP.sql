create proc ViewAll
as begin
select Name, DeptID, SSN from EMP 
order by Name
end