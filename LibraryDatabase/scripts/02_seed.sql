USE LibraryDev

INSERT INTO AUTHORS(AuthorName)
VALUES
('J.K. ROWLING'),
('R.K. NARAYAN'),
('Chetan Bhagat'),
('Ruskin Bond'),
('George Orwell');
GO

INSERT INTO BOOKS (Title, ISBN, Price, AuthorId)
VALUES
('Harry Potter', '9780747532699', 599.00, 1),
('Malgudi Days', '9780143039655', 350.00, 2),
('Five Point Someone', '9788129104595', 299.00, 3),
('The Blue Umbrella', '9788171673407', 199.00, 4),
('Animal Farm', '9780451526342', 250.00, 5),
('The Casual Vacancy', '9780316228534', 450.00, 1),
('Swami and Friends', '9780143333687', 275.00, 2),
('2 States', '9788129115300', 320.00, 3),
('The Room on the Roof', '9788171670659', 220.00, 4),
('1984', '9780451524935', 399.00, 5);
GO

INSERT INTO MEMBERS (MemberName, Email)
VALUES
('Rahul Sharma', 'rahul@gmail.com'),
('Priya Patel', 'priya@gmail.com'),
('Amit Verma', 'amit@gmail.com'),
('Neha Singh', 'neha@gmail.com'),
('Arjun Mehta', 'arjun@gmail.com');
GO

INSERT INTO LOANS (BookId, MemberId, LoanDate, ReturnDate)
VALUES
(3, 1, '2026-12-01', NULL),
(4, 2, '2026-12-02', '2026-12-10'),
(5, 3, '2026-12-03', NULL),
(6, 4, '2026-12-04', '2026-12-12'),
(7, 5, '2026-12-05', NULL),
(8, 1, '2026-12-06', '2026-12-14'),
(9, 2, '2026-12-07', NULL),
(10, 3, '2026-12-08', '2026-12-15'),
(11, 4, '2026-12-09', NULL),
(12, 5, '2026-12-10', NULL),
(3, 2, '2026-12-11', NULL),
(5, 4, '2026-12-12', '2026-12-16');
GO



