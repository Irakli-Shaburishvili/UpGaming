CREATE TABLE Authors(
ID INT PRIMARY KEY IDENTITY,
[Name] NVARCHAR(50) NOT NULL
)

CREATE TABLE Books(
ID INT PRIMARY KEY IDENTITY,
Title NVARCHAR(100) NOT NULL,
AuthorID INT NOT NULL,
PublicationYear INT NOT NULL,

FOREIGN KEY (AuthorID) REFERENCES Authors(ID)
)

INSERT INTO Authors([Name]) VALUES('TestAuthorName')

INSERT INTO Books(Title, AuthorID, PublicationYear) VALUES('TestTitle', 1, 2015), ('TestTitle2', 1, 2008), ('TestTitle3', 1, 2012)

UPDATE Books SET PublicationYear = 2015 WHERE ID = 1

DELETE FROM Books WHERE ID = 1

SELECT b.ID AS BookID, b.Title, b.AuthorID, b.PublicationYear, a.[Name] FROM Books b 
JOIN Authors a ON b.AuthorID = a.ID
WHERE b.PublicationYear > 2010