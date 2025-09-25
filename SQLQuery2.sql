
---View Number of Book by Category : Get category Name from user and display number of books of mentioned category----------------
create proc ViewNumOfBook
(@Category int)
as begin 
select count(name) from Book b
Join BookCategory bc on b.Category = bc.id
where bc.id = @Category 
end

exec viewNumOfBook 1

--: Displays the total number of book and total price of book by Category only if we have 2 books in a category
create proc DisplayStatics
(@Category int)
as begin 
select count(name), sum(price) from Book b
Join BookCategory bc on b.Category = bc.id
where bc.id = @Category 
having count(b.name) >=2
end

exec DisplayStatics 2
-->=2 do that
select*from Book
select * from BookCategory

--Display the book that belong to a category .Fetch by category name in the sorted order of book nam

alter proc BooksByCategory
(@ID int)
as begin 
select bc.CategoryName, b.name from BookCategory bc
Join Book b on bc.ID = b.Category
where bc.id = @ID
order by name
end

exec BooksByCategory 1