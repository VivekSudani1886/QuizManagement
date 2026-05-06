Create or alter proc PR_QuizCount
as
begin
	select count(*) as QuizCount
	from MST_QUIZ
end

Create or alter proc PR_QuestionCount
as
begin
	select count(*) as QuestionCount
	from MST_QUESTION
end

Create or alter proc PR_QuizLevelCount
as
begin
	select count(*) as QuizLevelCount
	from MST_QUESTIONLEVEL
end

Create or alter proc PR_QuizWiseQuestionCount
as
begin
	select count(*) as QuizWiseQuestionCount
	from MST_QUIZWISEQUESTIONS
end

Create or alter proc Pr_Dashbord
as
begin
	select
	
	(select count(*)  from MST_QUIZ ) as QuizCount,
	(select count(*)  from MST_QUESTION ) as QuestionCount,
	(select count(*)  from MST_QUIZWISEQUESTIONS ) as QuizWiseQuestionCount,
	(select count(*)  from MST_QUESTIONLEVEL ) as QuestionLevelCount,
	(select count(*)  from MST_USER ) as UserCountCount
end

create or alter proc Pr_LevelCount
as
begin
	select
	(select count(*) from MST_QUESTION
	join MST_QUESTIONLEVEL
	on MST_QUESTION.QUESTIONLEVELID = MST_QUESTIONLEVEL.QUESTIONLEVELID
	where QUESTIONLEVEL = 'Easy') AS EasyCount,

	(select count(*) from MST_QUESTION
	join MST_QUESTIONLEVEL
	on MST_QUESTION.QUESTIONLEVELID = MST_QUESTIONLEVEL.QUESTIONLEVELID
	where QUESTIONLEVEL = 'Medium') AS MediumCount,

	
	(select count(*) from MST_QUESTION
	join MST_QUESTIONLEVEL
	on MST_QUESTION.QUESTIONLEVELID = MST_QUESTIONLEVEL.QUESTIONLEVELID
	where QUESTIONLEVEL = 'Hard') AS HardCount
end

Create or alter proc PR_EasyQuestionList
as
begin
	select QUESTIONTEXT as EasyQuestionList from MST_QUESTION
	join MST_QUESTIONLEVEL
	on MST_QUESTION.QUESTIONLEVELID = MST_QUESTIONLEVEL.QUESTIONLEVELID
	where QUESTIONLEVEL = 'Easy'
end

Create or alter proc PR_MediumQuestionList
as
begin
	select QUESTIONTEXT as EasyQuestionList from MST_QUESTION
	join MST_QUESTIONLEVEL
	on MST_QUESTION.QUESTIONLEVELID = MST_QUESTIONLEVEL.QUESTIONLEVELID
	where QUESTIONLEVEL = 'Medium'
end

Create or alter proc PR_HardQuestionList
as
begin
	select QUESTIONTEXT as EasyQuestionList from MST_QUESTION
	join MST_QUESTIONLEVEL
	on MST_QUESTION.QUESTIONLEVELID = MST_QUESTIONLEVEL.QUESTIONLEVELID
	where QUESTIONLEVEL = 'Hard'
end

Create or alter proc PR_MST_QuestionLevel_Name_Count
as
begin
	select  MST_QUESTIONLEVEL.QUESTIONLEVEL,COUNT(*)   as Question_Level_Count from MST_QUESTION
	join MST_QUESTIONLEVEL
	on MST_QUESTION.QUESTIONLEVELID = MST_QUESTIONLEVEL.QUESTIONLEVELID
	group by QUESTIONLEVEL
end




select * from MST_QUIZWISEQUESTIONS
select * from MST_QUESTION
select * from  MST_QUESTIONLEVEL
