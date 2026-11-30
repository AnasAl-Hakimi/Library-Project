--Book Copy View
CREATE View Book_Copies_View As
SELECT        BookCopies.CopyID, BookCopies.BookID, BookCopies.Barcode, Books.Title, Books.ISBN
FROM            BookCopies INNER JOIN
                         Books ON BookCopies.BookID = Books.BookID