USE [LibraryManagementDB]
GO

--Create
Create Procedure [dbo].[SP_Book_Create]
@BookID int,
@Title Nvarchar(200),
@ISBN Varchar(20),
@Category tinyInt,
@AuthorName Nvarchar(100),
@PublicationYear DateTime,
@Publisher Nvarchar(150),
@Description Nvarchar(500),
@ImagePath Nvarchar(250)

AS 
BEGIN

INSERT INTO Books(BookID,Title,ISBN,Category,AuthorName,PublicationYear,Publisher,Description,ImagePath)
VALUES          (@BookID,@Title,@ISBN,@Category,@AuthorName,@PublicationYear,@Publisher,@Description,@ImagePath)


SELECT SCOPE_IDENTITY();

END
GO
-----------------------------------------------------------------
--Delete
Create Procedure [dbo].[SP_Book_Delete]
@BookID int
AS
BEGIN

DELETE FROM Books WHERE BookID = @BookID;

END
GO
--------------------------------------------------------------

--GetAll
CREATE Procedure [dbo].[SP_Book_GetAll]
AS
BEGIN

SELECT * FROM Books ;

END
GO
----------------------------------------------------

--GetByID
Create Procedure [dbo].[SP_Book_GetByID]
@BookID int
AS
BEGIN

SELECT * FROM Books WHERE BookID = @BookID;

END
GO
------------------------------------------------

--GetByTitle
Create Procedure [dbo].[SP_Book_GetByTitle]
@Title int
AS
BEGIN

SELECT * FROM Books WHERE Title = @Title;

END
GO

---------------------------------------------


--Update
Create Procedure [dbo].[SP_Book_Update]
@BookID int,
@Title Nvarchar(200),
@ISBN Varchar(20),
@Category tinyInt,
@AuthorName Nvarchar(100),
@PublicationYear DateTime,
@Publisher Nvarchar(150),
@Description Nvarchar(500),
@ImagePath Nvarchar(250)
AS 

BEGIN

UPDATE Books 

SET 
	Title = @Title,
	ISBN = @ISBN,
	Category = @Category,
	AuthorName = @AuthorName,
	PublicationYear = @PublicationYear,
	Publisher = @Publisher,
	Description = @Description,
	ImagePath = @ImagePath


	WHERE BookID = @BookID;
END
GO

---------------------------------------------------------













