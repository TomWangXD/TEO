


USE [TEO]
GO

/****** Object:  Table [dbo].[TEOUserVisibilityExceptions]    Script Date: 1/7/2025 1:39:38 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TEOUserVisibilityExceptions]') AND type in (N'U'))
DROP TABLE [dbo].[TEOUserVisibilityExceptions]
GO

/****** Object:  Table [dbo].[TEOUserVisibilityExceptions]    Script Date: 1/7/2025 1:39:38 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[TEOUserVisibilityExceptions](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserAccount] nvarchar(75) NOT NULL,
	[SiteCode] nvarchar(10) NOT NULL	
 CONSTRAINT [PK_TEOUserVisibilityExceptions] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

