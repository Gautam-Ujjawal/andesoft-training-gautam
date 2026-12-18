USE LibraryDev
GO


-- 1: Author Details - Display all books written by a selected author
SELECT B.BookId,B.Title,B.ISBN,B.Price,A.AuthorName FROM BOOKS B INNER JOIN AUTHORS A ON 
B.AuthorId = A.AuthorId WHERE A.AuthorName = 'J.K. ROWLING';
GO

-- 2: Members - Display members who have never borrowed a book
SELECT M.MemberId, M.MemberName, M.Email FROM MEMBERS M LEFT JOIN LOANS L ON M.MemberId = L.MemberId
WHERE L.LoanId IS NULL;
GO

-- 3: Borrowed Books - Display books currently on loan
SELECT L.LoanId,B.Title,M.MemberName,L.LoanDate FROM LOANS L INNER JOIN BOOKS B ON L.BookId = B.BookId
INNER JOIN MEMBERS M ON L.MemberId = M.MemberId WHERE L.ReturnDate IS NULL;
GO

-- 4: Books Catalogue - Display all books with author names
SELECT B.BookId, B.Title, B.ISBN, B.Price, A.AuthorName FROM BOOKS B INNER JOIN AUTHORS A ON B.AuthorId = A.AuthorId;
GO

-- 5: Member Loan History - Display books borrowed by a member
SELECT M.MemberName, B.Title, L.LoanDate, L.ReturnDate FROM LOANS L INNER JOIN MEMBERS M ON L.MemberId = M.MemberId INNER JOIN BOOKS B ON L.BookId = B.BookId 
WHERE M.MemberId = 1;
GO

-- 6: Available Books - Display books not currently on loan
SELECT B.BookId, B.Title, B.ISBN, B.Price FROM BOOKS B WHERE NOT EXISTS (SELECT 1 FROM LOANS L WHERE L.BookId = B.BookId
AND L.ReturnDate IS NULL);
GO

-- 7: Recent Loans - Display the 5 most recent loan records
SELECT TOP 5 L.LoanId, B.Title, M.MemberName, L.LoanDate, L.ReturnDate FROM LOANS L INNER JOIN BOOKS B ON L.BookId = B.BookId INNER JOIN MEMBERS M ON L.MemberId = M.MemberId 
ORDER BY L.LoanDate DESC;
GO

-- 8: Popular Books - Display books based on borrowing frequency
SELECT B.BookId, B.Title, COUNT(L.LoanId) AS TotalLoans FROM BOOKS B INNER JOIN LOANS L ON B.BookId = L.BookId 
GROUP BY B.BookId, B.Title ORDER BY TotalLoans DESC;