select * from MST_QUESTION
truncate table mst_question

select * from MST_USER
truncate table MST_USER

select * from MST_QUIZ
truncate table MST_QUIZ

select * from MST_QUIZWISEQUESTIONS
truncate table MST_QUIZWISEQUESTIONS

select * from MST_QUESTIONLEVEL
truncate table MST_QUESTIONLEVEL

DROP TABLE MST_QUESTION
DROP TABLE MST_QUIZWISEQUESTIONS
DROP TABLE MST_QUESTIONLEVEL
DROP TABLE MST_USER
DROP TABLE MST_QUIZ


-- Insert into MST_USER
-- Insert into MST_USER
INSERT INTO MST_USER (USERNAME, PASSWORD, EMAIL, MOBILE, ISACTIVE, ISADMIN, MODIFIED)
VALUES 
('VivekSudani', 'Vivek@123', 'VivekSudani@gamil,com', '9876543210', 1, 1, GETDATE()),
('JohnDoe', 'Pass@123', 'john.doe@example.com', '1234567890', 1, 1, GETDATE()),
('JaneSmith', 'Jane@456', 'jane.smith@example.com', '0987654321', 1, 0, GETDATE()),
('AliceBrown', 'Alice@789', 'alice.brown@example.com', '1112223333', 1, 0, GETDATE()),
('BobWhite', 'Bob@101', 'bob.white@example.com', '2223334444', 1, 0, GETDATE()),
('CharlieBlack', 'Charlie@202', 'charlie.black@example.com', '3334445555', 1, 0, GETDATE()),
('DavidGreen', 'David@303', 'david.green@example.com', '4445556666', 1, 0, GETDATE()),
('EmmaBlue', 'Emma@404', 'emma.blue@example.com', '5556667777', 1, 0, GETDATE()),
('FrankRed', 'Frank@505', 'frank.red@example.com', '6667778888', 1, 0, GETDATE()),
('GracePink', 'Grace@606', 'grace.pink@example.com', '7778889999', 1, 0, GETDATE()),
('HankGray', 'Hank@707', 'hank.gray@example.com', '8889990000', 1, 0, GETDATE());

-- Insert into MST_QUESTIONLEVEL
INSERT INTO MST_QUESTIONLEVEL (QUESTIONLEVEL, USERID, MODIFIED)
VALUES 
('Easy', 1, GETDATE()),
('Medium', 2, GETDATE()),
('Hard', 3, GETDATE())


-- Insert into MST_QUIZ
INSERT INTO MST_QUIZ (QUIZNAME, TOTALQUESTIONS, QUIZDATE, USERID, MODIFIED)
VALUES 
('General Knowledge', 5, '2025-03-01 10:00:00', 1, GETDATE()),
('Science Quiz', 3, '2025-03-02 14:00:00', 2, GETDATE()),
('Math Quiz', 7, '2025-03-03 16:00:00', 3, GETDATE()),
('History Quiz', 6, '2025-03-04 18:00:00', 4, GETDATE()),
('Geography Quiz', 8, '2025-03-05 20:00:00', 5, GETDATE()),
('Sports Quiz', 4, '2025-03-06 10:00:00', 6, GETDATE()),
('Music Quiz', 5, '2025-03-07 12:00:00', 7, GETDATE()),
('Art Quiz', 6, '2025-03-08 14:00:00', 8, GETDATE()),
('Technology Quiz', 7, '2025-03-09 16:00:00', 9, GETDATE()),
('Literature Quiz', 5, '2025-03-10 18:00:00', 10, GETDATE());

-- Insert into MST_QUESTION
INSERT INTO MST_QUESTION (QUESTIONTEXT, QUESTIONLEVELID, OPTIONA, OPTIONB, OPTIONC, OPTIOND, CORRECTOPTION, QUESTIONMARKS, USERID, MODIFIED)
VALUES 
('What is the capital of France?', 1, 'Paris', 'London', 'Berlin', 'Madrid', 'A', 5, 1, GETDATE()),
('Which planet is known as the Red Planet?', 2, 'Venus', 'Mars', 'Jupiter', 'Saturn', 'B', 5, 1, GETDATE()),
('What is the chemical symbol for water?', 3, 'H2O', 'O2', 'CO2', 'H2', 'A', 5, 2, GETDATE()),
('Who wrote "Hamlet"?', 1, 'Shakespeare', 'Dickens', 'Hemingway', 'Austen', 'A', 5, 3, GETDATE()),
('What is the square root of 64?', 2, '6', '7', '8', '9', 'C', 5, 4, GETDATE()),
('Which is the largest ocean?', 3, 'Atlantic', 'Pacific', 'Indian', 'Arctic', 'B', 5, 5, GETDATE()),
('Who painted the Mona Lisa?', 1, 'Van Gogh', 'Picasso', 'Da Vinci', 'Rembrandt', 'C', 5, 6, GETDATE()),
('What is the powerhouse of the cell?',2, 'Nucleus', 'Ribosome', 'Mitochondria', 'Golgi', 'C', 5, 7, GETDATE()),
('Who discovered gravity?', 3, 'Newton', 'Einstein', 'Galileo', 'Curie', 'A', 5, 8, GETDATE()),
('What year did WW2 end?', 2, '1943', '1945', '1950', '1939', 'B', 5, 9, GETDATE());

-- Insert into MST_QUIZWISEQUESTIONS
INSERT INTO MST_QUIZWISEQUESTIONS (QUIZID, QUESTIONID, USERID, MODIFIED)
VALUES 
(1, 1, 1, GETDATE()),
(1, 2, 1, GETDATE()),
(2, 3, 2, GETDATE()),
(2, 4, 3, GETDATE()),
(3, 5, 4, GETDATE()),
(3, 6, 5, GETDATE()),
(4, 7, 6, GETDATE()),
(4, 8, 7, GETDATE()),
(5, 9, 8, GETDATE()),
(5, 10, 9, GETDATE());


ALTER TABLE MST_QUESTION DROP CONSTRAINT FK_Question_QuestionLevel;


