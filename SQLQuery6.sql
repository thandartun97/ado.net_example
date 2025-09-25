alter proc ViewAll
as begin
select* from EMP 
order by Name
end

exec viewall