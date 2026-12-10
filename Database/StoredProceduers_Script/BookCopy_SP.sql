Use LibraryManagementDB;
Go

-------------------------------------------------------

--Create
Alter Procedure [dbo].[SP_BookCopy_Create]

@BookID Int,
@Barcode Varchar(50),
@BookStatus tinyInt
AS 
BEGIN

INSERT INTO BookCopies( BookID, Barcode, BookStatus)
              VALUES  ( @BookID, @Barcode, @BookStatus)


SELECT SCOPE_IDENTITY();

END
GO

-------------------------------------------------------

--BookCopies_View
Create Procedure [dbo].[SP_BookCopies_View]
AS
Begin
Select * From Book_Copies_View;
End
GO
--------------------------------------------------------

--Delete
Create Procedure [dbo].[SP_BookCopy_Delete]
@CopyID int
AS
BEGIN

DELETE FROM BookCopies WHERE CopyID = @CopyID;

END
GO

--------------------------------------------------------

--GetAll
Create Procedure [dbo].[SP_BookCopy_GetAll]
AS
BEGIN

SELECT * FROM BookCopies ;

END
GO
----------------------------------------------------
--GetByBarcode

Create Procedure [dbo].[SP_BookCopy_GetByBarcode]
@Barcode Varchar(50)
As
Begin
  Select * From BookCopies Where Barcode = @Barcode;
End
GO

-------------------------------------------------------

--GetByID
Create Procedure [dbo].[SP_BookCopy_GetByID]
@CopyID int
AS
BEGIN

SELECT * FROM BookCopies WHERE CopyID = @CopyID;

END
GO

--------------------------------------------------------

--Update
Alter Procedure [dbo].[SP_BookCopy_Update]
@CopyID int,
@BookID Int,
@Barcode Varchar(50),
@BookStatus tinyInt
AS 

BEGIN

UPDATE BookCopies 

SET 
	BookID  =	 @BookID,
	Barcode =	 @Barcode,
	BookStatus = @BookStatus 


	WHERE CopyID = @CopyID;
END
GO
-----------------------------------------------------








