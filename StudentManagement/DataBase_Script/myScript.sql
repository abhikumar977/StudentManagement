USE [master]
GO
/****** Object:  Database [StudentManagement]    Script Date: 29-10-2025 14:38:09 ******/
CREATE DATABASE [StudentManagement]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'StudentManagement', FILENAME = N'C:\Users\DELL\StudentManagement.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'StudentManagement_log', FILENAME = N'C:\Users\DELL\StudentManagement_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT
GO
ALTER DATABASE [StudentManagement] SET COMPATIBILITY_LEVEL = 150
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [StudentManagement].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [StudentManagement] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [StudentManagement] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [StudentManagement] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [StudentManagement] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [StudentManagement] SET ARITHABORT OFF 
GO
ALTER DATABASE [StudentManagement] SET AUTO_CLOSE ON 
GO
ALTER DATABASE [StudentManagement] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [StudentManagement] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [StudentManagement] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [StudentManagement] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [StudentManagement] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [StudentManagement] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [StudentManagement] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [StudentManagement] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [StudentManagement] SET  ENABLE_BROKER 
GO
ALTER DATABASE [StudentManagement] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [StudentManagement] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [StudentManagement] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [StudentManagement] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [StudentManagement] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [StudentManagement] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [StudentManagement] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [StudentManagement] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [StudentManagement] SET  MULTI_USER 
GO
ALTER DATABASE [StudentManagement] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [StudentManagement] SET DB_CHAINING OFF 
GO
ALTER DATABASE [StudentManagement] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [StudentManagement] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [StudentManagement] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [StudentManagement] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [StudentManagement] SET QUERY_STORE = OFF
GO
USE [StudentManagement]
GO
/****** Object:  UserDefinedTableType [dbo].[SubjectTableType]    Script Date: 29-10-2025 14:38:10 ******/
CREATE TYPE [dbo].[SubjectTableType] AS TABLE(
	[SubjectName] [nvarchar](100) NULL
)
GO
/****** Object:  Table [dbo].[state_master]    Script Date: 29-10-2025 14:38:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[state_master](
	[StateId] [int] IDENTITY(1,1) NOT NULL,
	[StateName] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[StateId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[student_detail]    Script Date: 29-10-2025 14:38:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[student_detail](
	[DetailId] [bigint] IDENTITY(1,1) NOT NULL,
	[StudentId] [bigint] NOT NULL,
	[CreatedDate] [datetime] NULL,
	[SubjectName] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[DetailId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[student_master]    Script Date: 29-10-2025 14:38:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[student_master](
	[StudentId] [bigint] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[Age] [int] NOT NULL,
	[Address] [nvarchar](250) NULL,
	[StateId] [int] NOT NULL,
	[PhoneNumber] [nvarchar](20) NOT NULL,
	[PhotoPath] [nvarchar](250) NULL,
	[CreatedDate] [datetime] NULL,
	[UpdatedDate] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[StudentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[usermaster]    Script Date: 29-10-2025 14:38:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[usermaster](
	[UserId] [int] IDENTITY(1,1) NOT NULL,
	[UserName] [nvarchar](100) NOT NULL,
	[Password] [nvarchar](255) NOT NULL,
	[Email] [nvarchar](150) NULL,
	[CreatedDate] [datetime] NULL,
	[IsActive] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[student_detail] ADD  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[student_master] ADD  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[usermaster] ADD  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[usermaster] ADD  DEFAULT ((1)) FOR [IsActive]
GO
/****** Object:  StoredProcedure [dbo].[sp_AddStudent]    Script Date: 29-10-2025 14:38:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--==================================
--Author : Abhishek Kumar
--Created date : 28-10-2025
--EXEC  
--==================================
CREATE PROCEDURE [dbo].[sp_AddStudent]
(
    @Name NVARCHAR(100),
    @Age INT,
    @Address NVARCHAR(200),
    @StateId INT,
    @PhoneNumber NVARCHAR(15),
    @PhotoPath NVARCHAR(200),
    @SubjectList dbo.SubjectTableType READONLY -- 👈 Table-valued parameter
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StudentId INT;

    -- Step 1: Insert into student_master
    INSERT INTO student_master (Name, Age, Address, StateId, PhoneNumber, PhotoPath, CreatedDate)
    VALUES (@Name, @Age, @Address, @StateId, @PhoneNumber, @PhotoPath, GETDATE());

    SET @StudentId = SCOPE_IDENTITY();

    -- Step 2: Insert subject mappings
    INSERT INTO student_detail (StudentId, SubjectName, CreatedDate)
    SELECT @StudentId, SubjectName, GETDATE() FROM @SubjectList;

    SELECT 'Student added successfully' AS Message, @StudentId AS StudentId;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_AuthenticateUser]    Script Date: 29-10-2025 14:38:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_AuthenticateUser]
    @Username NVARCHAR(50),
    @Password NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT UserId, Username, Password 
    FROM usermaster 
    WHERE Username = @Username AND Password = @Password;
END

GO
/****** Object:  StoredProcedure [dbo].[sp_DeleteStudent]    Script Date: 29-10-2025 14:38:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--==================================
--Author : Abhishek Kumar
--Created date : 28-10-2025
--EXEC sp_DeleteStudent 1 
--==================================
CREATE PROCEDURE [dbo].[sp_DeleteStudent]
(
    @StudentId INT
)
AS
BEGIN
    DELETE FROM student_detail WHERE StudentId = @StudentId;
    DELETE FROM student_master WHERE StudentId = @StudentId;
END

GO
/****** Object:  StoredProcedure [dbo].[sp_GetStudentById]    Script Date: 29-10-2025 14:38:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--==================================
--Author : Abhishek Kumar
--Created date : 28-10-2025
--EXEC sp_GetStudentById 1 
--==================================
CREATE PROCEDURE [dbo].[sp_GetStudentById]
(
    @StudentId INT
)
AS
BEGIN
    SELECT 
        sm.StudentId,
        sm.Name,
        sm.Age,
        sm.Address,
        sm.StateId,
        s.StateName,
        sm.PhoneNumber,
        sm.PhotoPath,
        STRING_AGG(sd.SubjectName, ', ') AS Subjects,
        sm.CreatedDate,
        sm.UpdatedDate
    FROM student_master sm
    INNER JOIN state_master s ON sm.StateId = s.StateId
    LEFT JOIN student_detail sd ON sm.StudentId = sd.StudentId
    WHERE sm.StudentId = @StudentId
    GROUP BY sm.StudentId, sm.Name, sm.Age, sm.Address, sm.StateId, s.StateName, sm.PhoneNumber, sm.PhotoPath, sm.CreatedDate, sm.UpdatedDate
END

GO
/****** Object:  StoredProcedure [dbo].[sp_GetStudentList]    Script Date: 29-10-2025 14:38:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_GetStudentList]
AS
BEGIN
    SELECT 
        sm.StudentId,
        sm.Name,
        sm.Age,
        sm.Address,
        s.StateName,
        sm.PhoneNumber,
        sm.PhotoPath,
        STRING_AGG(sd.SubjectName, ', ') AS Subjects,  -- ✅ Combine subject names
        sm.CreatedDate,
        sm.UpdatedDate
    FROM student_master sm
    INNER JOIN state_master s ON sm.StateId = s.StateId
    LEFT JOIN student_detail sd ON sm.StudentId = sd.StudentId
    GROUP BY 
        sm.StudentId,
        sm.Name,
        sm.Age,
        sm.Address,
        s.StateName,
        sm.PhoneNumber,
        sm.PhotoPath,
        sm.CreatedDate,
        sm.UpdatedDate
    ORDER BY sm.StudentId DESC
END
GO
/****** Object:  StoredProcedure [dbo].[sp_UpdateStudent]    Script Date: 29-10-2025 14:38:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--==================================
--Author : Abhishek Kumar
--Created date : 28-10-2025
--EXEC  
--==================================
CREATe  PROCEDURE [dbo].[sp_UpdateStudent]
(
    @StudentId INT,
    @Name NVARCHAR(100),
    @Age INT,
    @Address NVARCHAR(200),
    @StateId INT,
    @PhoneNumber NVARCHAR(15),
    @PhotoPath NVARCHAR(200),
    @SubjectList dbo.SubjectTableType READONLY
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Step 1: Update student info
    UPDATE student_master
    SET Name = @Name,
        Age = @Age,
        Address = @Address,
        StateId = @StateId,
        PhoneNumber = @PhoneNumber,
        PhotoPath = @PhotoPath,
        UpdatedDate = GETDATE()
    WHERE StudentId = @StudentId;

    -- Step 2: Remove old subject mappings
    DELETE FROM student_detail WHERE StudentId = @StudentId;

    -- Step 3: Insert new subject mappings
    INSERT INTO student_detail (StudentId, SubjectName, CreatedDate)
    SELECT @StudentId, SubjectName, GETDATE() FROM @SubjectList;

    SELECT 'Student updated successfully' AS Message, @StudentId AS StudentId;
END
GO
USE [master]
GO
ALTER DATABASE [StudentManagement] SET  READ_WRITE 
GO
