-- Fine Stored Procedures
USE LibraryManagementDB;

--Create
Create Procedure SP_Fine_Create
@LoanID int,
@Amount decimal(10,2),
@Reason nvarchar(100),
@FineStatus tinyint,
@PayDate DateTime2,
@UserID int
AS 
BEGIN

INSERT INTO Fines(LoanID,Amount,Reason,FineStatus,PayDate,PaidUserID,CreatedAt)
VALUES (@LoanID,@Amount,@Reason,@FineStatus,@PayDate,@UserID,SYSDATETIME())


SELECT SCOPE_IDENTITY();

END


--Update
Create Procedure SP_Fine_Update
@FineID int,
@LoanID int,
@Amount decimal(10,2),
@Reason nvarchar(100),
@FineStatus tinyint,
@PayDate DateTime2,
@UserID int
AS 
BEGIN

UPDATE Fines 
SET LoanID=@LoanID,
	Amount=@Amount,
	Reason=@Reason,
	FineStatus=@FineStatus,
	PayDate=@PayDate,
	PaidUserID=@UserID
	WHERE FineID=@FineID;
END


--Delete
CREATE Procedure SP_Fine_Delete
@FineID int
AS
BEGIN

DELETE FROM Fines WHERE FineID=@FineID;

END

--GetByID
CREATE Procedure SP_Fine_GetByID
@FineID int
AS
BEGIN

SELECT * FROM Fines WHERE FineID=@FineID;

END

--GetAll
CREATE Procedure SP_Fine_GetALL
AS
BEGIN

SELECT * FROM Fines ;

END