-- Loan Stored Procedures
USE LibraryManagementDB;

--Create
Create Procedure SP_Loan_Create
@CustomerID int,
@CopyID int,
@UserID int,
@BorrowDate DateTime2,
@DueDate DateTime2,
@LoanFee Decimal(10,2)
AS 
BEGIN

INSERT INTO Loans (CustomerID,CopyID,UserID,BorrowDate,DueDate,LoanFee)
VALUES (@CustomerID,@CopyID,@UserID,@BorrowDate,@DueDate,@LoanFee)


SELECT SCOPE_IDENTITY();

END


--Update
Create Procedure SP_Loan_Update
@LoanID int,
@CustomerID int,
@CopyID int,
@UserID int,
@BorrowDate DateTime2,
@ReturnDate DateTime2,
@DueDate DateTime2,
@LoanFee Decimal(10,2)
AS 
BEGIN

UPDATE Loans 
SET CustomerID=@CustomerID,
	CopyID=@CopyID,
	UserID=@UserID,
	BorrowDate=@BorrowDate,
	ReturnDate=@ReturnDate,
	DueDate=@DueDate,
	LoanFee=@LoanFee
	WHERE LoanID=@LoanID;
END


--Delete
CREATE Procedure SP_Loan_Delete
@LoanID int
AS
BEGIN

DELETE FROM Loans WHERE LoanID=@LoanID;

END

--GetByID
CREATE Procedure SP_Loan_GetByID
@LoanID int
AS
BEGIN

SELECT * FROM Loans WHERE LoanID=@LoanID;

END

--GetAll
CREATE Procedure SP_Loan_GetALL
AS
BEGIN

SELECT * FROM Loans ;

END