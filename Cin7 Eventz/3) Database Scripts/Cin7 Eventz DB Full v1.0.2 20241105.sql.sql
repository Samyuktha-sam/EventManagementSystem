USE [EventManagementSystem]
GO
/****** Object:  StoredProcedure [dbo].[VendorTypeSave]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[VendorTypeSave]
GO
/****** Object:  StoredProcedure [dbo].[VendorTypeGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[VendorTypeGetById]
GO
/****** Object:  StoredProcedure [dbo].[VendorSearch]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[VendorSearch]
GO
/****** Object:  StoredProcedure [dbo].[VendorSave]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[VendorSave]
GO
/****** Object:  StoredProcedure [dbo].[VendorGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[VendorGetById]
GO
/****** Object:  StoredProcedure [dbo].[VendorGetAll]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[VendorGetAll]
GO
/****** Object:  StoredProcedure [dbo].[UserTypeSave]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[UserTypeSave]
GO
/****** Object:  StoredProcedure [dbo].[UserTypeGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[UserTypeGetById]
GO
/****** Object:  StoredProcedure [dbo].[UserSearch]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[UserSearch]
GO
/****** Object:  StoredProcedure [dbo].[UserSave]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[UserSave]
GO
/****** Object:  StoredProcedure [dbo].[UserGroupSave]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[UserGroupSave]
GO
/****** Object:  StoredProcedure [dbo].[UserGroupModuleSave]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[UserGroupModuleSave]
GO
/****** Object:  StoredProcedure [dbo].[UserGroupModuleGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[UserGroupModuleGetById]
GO
/****** Object:  StoredProcedure [dbo].[UserGroupGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[UserGroupGetById]
GO
/****** Object:  StoredProcedure [dbo].[UserGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[UserGetById]
GO
/****** Object:  StoredProcedure [dbo].[UserGetAll]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[UserGetAll]
GO
/****** Object:  StoredProcedure [dbo].[UserEventSave]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[UserEventSave]
GO
/****** Object:  StoredProcedure [dbo].[UserEventGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[UserEventGetById]
GO
/****** Object:  StoredProcedure [dbo].[UserCount]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[UserCount]
GO
/****** Object:  StoredProcedure [dbo].[ResourceSave]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[ResourceSave]
GO
/****** Object:  StoredProcedure [dbo].[ResourceGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[ResourceGetById]
GO
/****** Object:  StoredProcedure [dbo].[ModuleSave]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[ModuleSave]
GO
/****** Object:  StoredProcedure [dbo].[ModuleGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[ModuleGetById]
GO
/****** Object:  StoredProcedure [dbo].[EventVendorSave]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[EventVendorSave]
GO
/****** Object:  StoredProcedure [dbo].[EventVendorGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[EventVendorGetById]
GO
/****** Object:  StoredProcedure [dbo].[EventTypeSave]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[EventTypeSave]
GO
/****** Object:  StoredProcedure [dbo].[EventTypeGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[EventTypeGetById]
GO
/****** Object:  StoredProcedure [dbo].[EventSearch]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[EventSearch]
GO
/****** Object:  StoredProcedure [dbo].[EventSave]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[EventSave]
GO
/****** Object:  StoredProcedure [dbo].[EventGetByID]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[EventGetByID]
GO
/****** Object:  StoredProcedure [dbo].[EventGetAll]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[EventGetAll]
GO
/****** Object:  StoredProcedure [dbo].[Delete]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP PROCEDURE IF EXISTS [dbo].[Delete]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VendorTypes]') AND type in (N'U'))
ALTER TABLE [dbo].[VendorTypes] DROP CONSTRAINT IF EXISTS [FK_VendorTypes_Users2]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VendorTypes]') AND type in (N'U'))
ALTER TABLE [dbo].[VendorTypes] DROP CONSTRAINT IF EXISTS [FK_VendorTypes_Users1]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Vendors]') AND type in (N'U'))
ALTER TABLE [dbo].[Vendors] DROP CONSTRAINT IF EXISTS [FK_Vendors_VendorTypes]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Vendors]') AND type in (N'U'))
ALTER TABLE [dbo].[Vendors] DROP CONSTRAINT IF EXISTS [FK_Vendors_Users1]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Vendors]') AND type in (N'U'))
ALTER TABLE [dbo].[Vendors] DROP CONSTRAINT IF EXISTS [FK_Vendors_Users]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
ALTER TABLE [dbo].[Users] DROP CONSTRAINT IF EXISTS [FkUsersUserGroups]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
ALTER TABLE [dbo].[Users] DROP CONSTRAINT IF EXISTS [FK_Users_Users1]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
ALTER TABLE [dbo].[Users] DROP CONSTRAINT IF EXISTS [FK_Users_Users]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserGroups]') AND type in (N'U'))
ALTER TABLE [dbo].[UserGroups] DROP CONSTRAINT IF EXISTS [FkUserGroupsUserTypes]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserGroups]') AND type in (N'U'))
ALTER TABLE [dbo].[UserGroups] DROP CONSTRAINT IF EXISTS [FK_UserGroups_Users1]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserGroups]') AND type in (N'U'))
ALTER TABLE [dbo].[UserGroups] DROP CONSTRAINT IF EXISTS [FK_UserGroups_Users]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserGroupModules]') AND type in (N'U'))
ALTER TABLE [dbo].[UserGroupModules] DROP CONSTRAINT IF EXISTS [FK_UserGroupModules_Users1]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserGroupModules]') AND type in (N'U'))
ALTER TABLE [dbo].[UserGroupModules] DROP CONSTRAINT IF EXISTS [FK_UserGroupModules_Users]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserGroupModules]') AND type in (N'U'))
ALTER TABLE [dbo].[UserGroupModules] DROP CONSTRAINT IF EXISTS [FK_UserGroupModules_UserGroups]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserGroupModules]') AND type in (N'U'))
ALTER TABLE [dbo].[UserGroupModules] DROP CONSTRAINT IF EXISTS [FK_UserGroupModules_Modules]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserEvents]') AND type in (N'U'))
ALTER TABLE [dbo].[UserEvents] DROP CONSTRAINT IF EXISTS [FK_UserEvents_Users2]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserEvents]') AND type in (N'U'))
ALTER TABLE [dbo].[UserEvents] DROP CONSTRAINT IF EXISTS [FK_UserEvents_Users1]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserEvents]') AND type in (N'U'))
ALTER TABLE [dbo].[UserEvents] DROP CONSTRAINT IF EXISTS [FK_UserEvents_Users]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserEvents]') AND type in (N'U'))
ALTER TABLE [dbo].[UserEvents] DROP CONSTRAINT IF EXISTS [FK_UserEvents_Events]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Resources]') AND type in (N'U'))
ALTER TABLE [dbo].[Resources] DROP CONSTRAINT IF EXISTS [FKResourcesModules]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Resources]') AND type in (N'U'))
ALTER TABLE [dbo].[Resources] DROP CONSTRAINT IF EXISTS [FK_Resources_Users1]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Resources]') AND type in (N'U'))
ALTER TABLE [dbo].[Resources] DROP CONSTRAINT IF EXISTS [FK_Resources_Users]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Modules]') AND type in (N'U'))
ALTER TABLE [dbo].[Modules] DROP CONSTRAINT IF EXISTS [FK_Modules_Users1]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Modules]') AND type in (N'U'))
ALTER TABLE [dbo].[Modules] DROP CONSTRAINT IF EXISTS [FK_Modules_Users]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EventVendors]') AND type in (N'U'))
ALTER TABLE [dbo].[EventVendors] DROP CONSTRAINT IF EXISTS [FK_EventVendors_Vendors]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EventVendors]') AND type in (N'U'))
ALTER TABLE [dbo].[EventVendors] DROP CONSTRAINT IF EXISTS [FK_EventVendors_Users1]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EventVendors]') AND type in (N'U'))
ALTER TABLE [dbo].[EventVendors] DROP CONSTRAINT IF EXISTS [FK_EventVendors_Users]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EventVendors]') AND type in (N'U'))
ALTER TABLE [dbo].[EventVendors] DROP CONSTRAINT IF EXISTS [FK_EventVendors_Events]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EventTypes]') AND type in (N'U'))
ALTER TABLE [dbo].[EventTypes] DROP CONSTRAINT IF EXISTS [FK_EventTypes_Users1]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EventTypes]') AND type in (N'U'))
ALTER TABLE [dbo].[EventTypes] DROP CONSTRAINT IF EXISTS [FK_EventTypes_Users]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Events]') AND type in (N'U'))
ALTER TABLE [dbo].[Events] DROP CONSTRAINT IF EXISTS [FK_Events_Users1]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Events]') AND type in (N'U'))
ALTER TABLE [dbo].[Events] DROP CONSTRAINT IF EXISTS [FK_Events_Users]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Events]') AND type in (N'U'))
ALTER TABLE [dbo].[Events] DROP CONSTRAINT IF EXISTS [FK_Events_EventTypes]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VendorTypes]') AND type in (N'U'))
ALTER TABLE [dbo].[VendorTypes] DROP CONSTRAINT IF EXISTS [DF__VendorTyp__IsDel__2CF2ADDF]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VendorTypes]') AND type in (N'U'))
ALTER TABLE [dbo].[VendorTypes] DROP CONSTRAINT IF EXISTS [DF__VendorTyp__DateC__5441852A]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Vendors]') AND type in (N'U'))
ALTER TABLE [dbo].[Vendors] DROP CONSTRAINT IF EXISTS [DF__Vendors__IsDelet__2BFE89A6]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Vendors]') AND type in (N'U'))
ALTER TABLE [dbo].[Vendors] DROP CONSTRAINT IF EXISTS [DF__Vendors__DateCre__571DF1D5]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserTypes]') AND type in (N'U'))
ALTER TABLE [dbo].[UserTypes] DROP CONSTRAINT IF EXISTS [DF__UserTypes__IsDel__2B0A656D]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
ALTER TABLE [dbo].[Users] DROP CONSTRAINT IF EXISTS [DF__Users__IsDeleted__2A164134]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserGroups]') AND type in (N'U'))
ALTER TABLE [dbo].[UserGroups] DROP CONSTRAINT IF EXISTS [DF__UserGroup__IsDel__29221CFB]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserGroupModules]') AND type in (N'U'))
ALTER TABLE [dbo].[UserGroupModules] DROP CONSTRAINT IF EXISTS [DF__UserGroup__IsDel__282DF8C2]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserEvents]') AND type in (N'U'))
ALTER TABLE [dbo].[UserEvents] DROP CONSTRAINT IF EXISTS [DF__UserEvent__IsDel__2739D489]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Resources]') AND type in (N'U'))
ALTER TABLE [dbo].[Resources] DROP CONSTRAINT IF EXISTS [DF__Resources__IsDel__2645B050]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Modules]') AND type in (N'U'))
ALTER TABLE [dbo].[Modules] DROP CONSTRAINT IF EXISTS [DF__Modules__IsDelet__25518C17]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EventVendors]') AND type in (N'U'))
ALTER TABLE [dbo].[EventVendors] DROP CONSTRAINT IF EXISTS [DF__EventVend__IsDel__245D67DE]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EventVendors]') AND type in (N'U'))
ALTER TABLE [dbo].[EventVendors] DROP CONSTRAINT IF EXISTS [DF_EventVendors_DateCreated]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EventTypes]') AND type in (N'U'))
ALTER TABLE [dbo].[EventTypes] DROP CONSTRAINT IF EXISTS [DF__EventType__IsDel__236943A5]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EventTypes]') AND type in (N'U'))
ALTER TABLE [dbo].[EventTypes] DROP CONSTRAINT IF EXISTS [DF_EventTypes_DateCreated]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Events]') AND type in (N'U'))
ALTER TABLE [dbo].[Events] DROP CONSTRAINT IF EXISTS [DF__Events__IsDelete__22751F6C]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Events]') AND type in (N'U'))
ALTER TABLE [dbo].[Events] DROP CONSTRAINT IF EXISTS [DF_Events_DateCreated]
GO
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Events]') AND type in (N'U'))
ALTER TABLE [dbo].[Events] DROP CONSTRAINT IF EXISTS [DF__Events__IsPublic__3B75D760]
GO
/****** Object:  Index [UQ__VendorTy__BCFF44389E894BF1]    Script Date: 11/6/2024 12:26:07 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VendorTypes]') AND type in (N'U'))
ALTER TABLE [dbo].[VendorTypes] DROP CONSTRAINT IF EXISTS [UQ__VendorTy__BCFF44389E894BF1]
GO
/****** Object:  Index [UQ__Users__A9D105346DAF8C3A]    Script Date: 11/6/2024 12:26:07 PM ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
ALTER TABLE [dbo].[Users] DROP CONSTRAINT IF EXISTS [UQ__Users__A9D105346DAF8C3A]
GO
/****** Object:  Table [dbo].[VendorTypes]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP TABLE IF EXISTS [dbo].[VendorTypes]
GO
/****** Object:  Table [dbo].[Vendors]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP TABLE IF EXISTS [dbo].[Vendors]
GO
/****** Object:  Table [dbo].[UserTypes]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP TABLE IF EXISTS [dbo].[UserTypes]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP TABLE IF EXISTS [dbo].[Users]
GO
/****** Object:  Table [dbo].[UserGroups]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP TABLE IF EXISTS [dbo].[UserGroups]
GO
/****** Object:  Table [dbo].[UserGroupModules]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP TABLE IF EXISTS [dbo].[UserGroupModules]
GO
/****** Object:  Table [dbo].[UserEvents]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP TABLE IF EXISTS [dbo].[UserEvents]
GO
/****** Object:  Table [dbo].[Resources]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP TABLE IF EXISTS [dbo].[Resources]
GO
/****** Object:  Table [dbo].[Modules]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP TABLE IF EXISTS [dbo].[Modules]
GO
/****** Object:  Table [dbo].[EventVendors]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP TABLE IF EXISTS [dbo].[EventVendors]
GO
/****** Object:  Table [dbo].[EventTypes]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP TABLE IF EXISTS [dbo].[EventTypes]
GO
/****** Object:  Table [dbo].[Events]    Script Date: 11/6/2024 12:26:07 PM ******/
DROP TABLE IF EXISTS [dbo].[Events]
GO
/****** Object:  Table [dbo].[Events]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Events](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TypeId] [int] NOT NULL,
	[Venue] [varchar](255) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[Agenda] [nvarchar](max) NULL,
	[Description] [varchar](255) NULL,
	[StartDateTime] [datetime] NOT NULL,
	[EndDateTime] [datetime] NOT NULL,
	[IsPublic] [bit] NOT NULL,
	[Status] [varchar](10) NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[UserCreated] [int] NOT NULL,
	[DateModified] [datetime] NULL,
	[UserModified] [int] NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK_Events] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[EventTypes]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EventTypes](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](100) NOT NULL,
	[Description] [varchar](max) NULL,
	[DateCreated] [datetime] NOT NULL,
	[UserCreated] [int] NOT NULL,
	[DateModified] [datetime] NULL,
	[UserModified] [int] NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK_EventTypes] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[EventVendors]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EventVendors](
	[EventId] [int] NOT NULL,
	[VendorId] [int] NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[UserCreated] [int] NOT NULL,
	[DateModified] [datetime] NULL,
	[UserModified] [int] NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK_EventVendors] PRIMARY KEY CLUSTERED 
(
	[EventId] ASC,
	[VendorId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Modules]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Modules](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](100) NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[UserCreated] [int] NOT NULL,
	[DateModified] [datetime] NULL,
	[UserModified] [int] NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK__Modules__3214EC0749CE60B7] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Resources]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Resources](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ModuleId] [int] NOT NULL,
	[Name] [varchar](100) NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[UserCreated] [int] NOT NULL,
	[DateModified] [datetime] NULL,
	[UserModified] [int] NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK__Resource__3214EC0748FF11C1] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UserEvents]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserEvents](
	[UserId] [int] NOT NULL,
	[EventId] [int] NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[UserCreated] [int] NOT NULL,
	[DateModified] [datetime] NULL,
	[UserModified] [int] NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK_UserEvents] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[EventId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UserGroupModules]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserGroupModules](
	[UserGroupId] [int] NOT NULL,
	[ModuleId] [int] NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[UserCreated] [int] NOT NULL,
	[DateModified] [datetime] NULL,
	[UserModified] [int] NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK_UserGroupModules] PRIMARY KEY CLUSTERED 
(
	[UserGroupId] ASC,
	[ModuleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UserGroups]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserGroups](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TypeId] [int] NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[UserCreated] [int] NOT NULL,
	[DateModified] [datetime] NULL,
	[UserModified] [int] NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK__UserGrou__3214EC07482DB536] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[FirstName] [varchar](50) NOT NULL,
	[LastName] [varchar](50) NOT NULL,
	[Email] [varchar](100) NOT NULL,
	[Password] [varchar](50) NOT NULL,
	[GroupId] [int] NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[UserCreated] [int] NOT NULL,
	[DateModified] [datetime] NULL,
	[UserModified] [int] NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK__Users__3214EC07DCA778C4] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UserTypes]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserTypes](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[UserCreated] [int] NOT NULL,
	[DateModified] [datetime] NULL,
	[UserModified] [int] NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK__UserType__3214EC0733EC2EF7] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Vendors]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Vendors](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TypeId] [int] NOT NULL,
	[Name] [varchar](100) NOT NULL,
	[Email] [varchar](100) NOT NULL,
	[ContactNumber] [varchar](50) NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[UserCreated] [int] NOT NULL,
	[DateModified] [datetime] NULL,
	[UserModified] [int] NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK__Vendors__FC8618D393FECD4A] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[VendorTypes]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[VendorTypes](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](100) NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[UserCreated] [int] NOT NULL,
	[DateModified] [datetime] NULL,
	[UserModified] [int] NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK__VendorTy__54DFA28CEB89220A] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Events] ON 
GO
INSERT [dbo].[Events] ([Id], [TypeId], [Venue], [Name], [Agenda], [Description], [StartDateTime], [EndDateTime], [IsPublic], [Status], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (6, 7, N'Conference Room B', N'IT Professionals Networking', N'Opening speech, Networking session, Closing', N'Networking event for IT professionals', CAST(N'2024-12-05T18:00:00.000' AS DateTime), CAST(N'2024-12-05T21:00:00.000' AS DateTime), 1, N'Active', CAST(N'2024-10-15T16:18:10.360' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Events] ([Id], [TypeId], [Venue], [Name], [Agenda], [Description], [StartDateTime], [EndDateTime], [IsPublic], [Status], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (9, 3, N'Tech Conference Center', N'Tech Innovations Conference', N'Introduction, Keynotes, Networking', N'A conference on latest tech innovations', CAST(N'2024-12-01T09:00:00.000' AS DateTime), CAST(N'2024-12-01T17:00:00.000' AS DateTime), 1, N'Active', CAST(N'2024-10-22T09:36:20.953' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Events] ([Id], [TypeId], [Venue], [Name], [Agenda], [Description], [StartDateTime], [EndDateTime], [IsPublic], [Status], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (11, 5, N'Leadership Auditorium', N'Business Leadership Seminar', N'Opening remarks, Keynote presentations, Q&A', N'Seminar on business leadership strategies', CAST(N'2024-12-10T09:30:00.000' AS DateTime), CAST(N'2024-12-10T15:30:00.000' AS DateTime), 1, N'Active', CAST(N'2024-10-22T09:36:20.953' AS DateTime), 3, NULL, NULL, 0)
GO
INSERT [dbo].[Events] ([Id], [TypeId], [Venue], [Name], [Agenda], [Description], [StartDateTime], [EndDateTime], [IsPublic], [Status], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (12, 6, N'Virtual', N'Cloud Computing Webinar', N'Introduction, Demo, Q&A', N'A webinar about cloud technologies', CAST(N'2024-11-20T11:00:00.000' AS DateTime), CAST(N'2024-11-20T12:30:00.000' AS DateTime), 1, N'Active', CAST(N'2024-10-22T09:36:20.953' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Events] ([Id], [TypeId], [Venue], [Name], [Agenda], [Description], [StartDateTime], [EndDateTime], [IsPublic], [Status], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (13, 7, N'Conference Room B', N'IT Professionals Networking', N'Opening speech, Networking session, Closing', N'Networking event for IT professionals', CAST(N'2024-12-05T18:00:00.000' AS DateTime), CAST(N'2024-12-05T21:00:00.000' AS DateTime), 1, N'Active', CAST(N'2024-10-22T09:36:20.953' AS DateTime), 1, NULL, NULL, 0)
GO
SET IDENTITY_INSERT [dbo].[Events] OFF
GO
SET IDENTITY_INSERT [dbo].[EventTypes] ON 
GO
INSERT [dbo].[EventTypes] ([Id], [Name], [Description], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (3, N'Conference', N'Annual tech conference', CAST(N'2024-10-15T16:09:52.150' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[EventTypes] ([Id], [Name], [Description], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (4, N'Workshop', N'Hands-on software development workshop', CAST(N'2024-10-15T16:09:52.150' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[EventTypes] ([Id], [Name], [Description], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (5, N'Seminar', N'Business and leadership seminar', CAST(N'2024-10-15T16:09:52.150' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[EventTypes] ([Id], [Name], [Description], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (6, N'Webinar', N'Online session on cloud technologies', CAST(N'2024-10-15T16:09:52.150' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[EventTypes] ([Id], [Name], [Description], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (7, N'Networking Event', N'Networking for IT professionals', CAST(N'2024-10-15T16:09:52.150' AS DateTime), 1, NULL, NULL, 0)
GO
SET IDENTITY_INSERT [dbo].[EventTypes] OFF
GO
INSERT [dbo].[EventVendors] ([EventId], [VendorId], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (6, 3, CAST(N'2024-10-22T09:44:08.103' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[EventVendors] ([EventId], [VendorId], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (9, 1, CAST(N'2024-10-22T09:44:08.103' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[EventVendors] ([EventId], [VendorId], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (11, 2, CAST(N'2024-10-22T09:44:08.103' AS DateTime), 1, NULL, NULL, 0)
GO
SET IDENTITY_INSERT [dbo].[Modules] ON 
GO
INSERT [dbo].[Modules] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (1, N'User Management', CAST(N'2024-10-21T16:51:54.960' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Modules] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (2, N'Event Management', CAST(N'2024-10-21T16:51:54.960' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Modules] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (3, N'Vendor Management', CAST(N'2024-10-21T16:51:54.960' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Modules] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (4, N'User Management', CAST(N'2024-10-22T09:44:15.937' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Modules] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (5, N'Event Management', CAST(N'2024-10-22T09:44:15.937' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Modules] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (6, N'Vendor Management', CAST(N'2024-10-22T09:44:15.937' AS DateTime), 1, NULL, NULL, 0)
GO
SET IDENTITY_INSERT [dbo].[Modules] OFF
GO
SET IDENTITY_INSERT [dbo].[Resources] ON 
GO
INSERT [dbo].[Resources] ([Id], [ModuleId], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (1, 1, N'Add user', CAST(N'2024-10-22T09:44:20.057' AS DateTime), 1, NULL, NULL, 1)
GO
INSERT [dbo].[Resources] ([Id], [ModuleId], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (2, 2, N'Add event', CAST(N'2024-10-22T09:44:20.057' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Resources] ([Id], [ModuleId], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (3, 2, N'Delete event', CAST(N'2024-10-22T09:44:20.057' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Resources] ([Id], [ModuleId], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (4, 1, N'View Events', CAST(N'2024-10-22T09:44:20.057' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Resources] ([Id], [ModuleId], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (5, 1, N'Get users', CAST(N'2024-10-22T09:44:20.057' AS DateTime), 1, NULL, NULL, 0)
GO
SET IDENTITY_INSERT [dbo].[Resources] OFF
GO
INSERT [dbo].[UserEvents] ([UserId], [EventId], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (1, 6, CAST(N'2024-10-22T09:39:03.820' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[UserEvents] ([UserId], [EventId], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (4, 6, CAST(N'2024-10-22T09:39:03.820' AS DateTime), 1, NULL, NULL, 0)
GO
SET IDENTITY_INSERT [dbo].[UserGroups] ON 
GO
INSERT [dbo].[UserGroups] ([Id], [TypeId], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (1, 1, N'Engineering', CAST(N'2024-10-10T10:30:00.000' AS DateTime), 1, CAST(N'2024-10-10T10:30:00.000' AS DateTime), 1, 0)
GO
INSERT [dbo].[UserGroups] ([Id], [TypeId], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (2, 3, N'Interns', CAST(N'2024-10-14T14:07:00.000' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[UserGroups] ([Id], [TypeId], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (4, 5, N'HR', CAST(N'2024-10-22T09:42:20.997' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[UserGroups] ([Id], [TypeId], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (5, 6, N'QA', CAST(N'2024-10-22T09:42:20.997' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[UserGroups] ([Id], [TypeId], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (6, 4, N'Support', CAST(N'2024-10-22T09:42:20.997' AS DateTime), 1, NULL, NULL, 0)
GO
SET IDENTITY_INSERT [dbo].[UserGroups] OFF
GO
SET IDENTITY_INSERT [dbo].[Users] ON 
GO
INSERT [dbo].[Users] ([Id], [FirstName], [LastName], [Email], [Password], [GroupId], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (1, N'Tharinda', N'Kushalya', N'tharinda.amarasena@cin7.com', N'1234', 1, CAST(N'2024-10-10T10:30:00.000' AS DateTime), 1, CAST(N'2024-10-10T10:30:00.000' AS DateTime), 1, 0)
GO
INSERT [dbo].[Users] ([Id], [FirstName], [LastName], [Email], [Password], [GroupId], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (3, N'Samyuktha', N'Vimalanathan', N'samyuktha.vimalanathan@cin7.com', N'1234', 2, CAST(N'2024-10-10T14:13:00.000' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Users] ([Id], [FirstName], [LastName], [Email], [Password], [GroupId], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (4, N'Pooja', N'Malagala', N'pooja.malagala@cin7.com', N'9876', 2, CAST(N'2024-10-14T13:05:00.000' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Users] ([Id], [FirstName], [LastName], [Email], [Password], [GroupId], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (5, N'Saru', N'John', N'Saranga@gmail.com', N'123password', 1, CAST(N'2024-11-05T10:10:06.297' AS DateTime), 1, NULL, NULL, 0)
GO
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
SET IDENTITY_INSERT [dbo].[UserTypes] ON 
GO
INSERT [dbo].[UserTypes] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (1, N'SuperAdmin', CAST(N'2024-10-02T13:00:00.000' AS DateTime), 1, CAST(N'2024-10-10T10:30:00.000' AS DateTime), 1, 0)
GO
INSERT [dbo].[UserTypes] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (3, N'Organizer', CAST(N'2024-10-14T14:05:00.000' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[UserTypes] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (4, N'Admin', CAST(N'2024-10-22T09:41:04.657' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[UserTypes] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (5, N'Moderator', CAST(N'2024-10-22T09:41:04.657' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[UserTypes] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (6, N'Guest', CAST(N'2024-10-22T09:41:04.657' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[UserTypes] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (7, N'User', CAST(N'2024-10-22T09:41:04.657' AS DateTime), 1, NULL, NULL, 0)
GO
SET IDENTITY_INSERT [dbo].[UserTypes] OFF
GO
SET IDENTITY_INSERT [dbo].[Vendors] ON 
GO
INSERT [dbo].[Vendors] ([Id], [TypeId], [Name], [Email], [ContactNumber], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (1, 4, N'ABC Supply Co.', N'contact@abc.com', N'555-123-4567', CAST(N'2024-10-22T09:40:22.320' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Vendors] ([Id], [TypeId], [Name], [Email], [ContactNumber], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (2, 1, N'XYZ', N'info@xyz.com', N'555-987-6543', CAST(N'2024-10-22T09:40:22.320' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Vendors] ([Id], [TypeId], [Name], [Email], [ContactNumber], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (3, 4, N'Best Electronics Inc.', N'sales@bestelectronics.com', N'555-321-6543', CAST(N'2024-10-22T09:40:22.320' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[Vendors] ([Id], [TypeId], [Name], [Email], [ContactNumber], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (4, 2, N'refresh', N'help@refresh.com', N'555-456-9876', CAST(N'2024-10-22T09:40:22.320' AS DateTime), 1, NULL, NULL, 0)
GO
SET IDENTITY_INSERT [dbo].[Vendors] OFF
GO
SET IDENTITY_INSERT [dbo].[VendorTypes] ON 
GO
INSERT [dbo].[VendorTypes] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (1, N'Food', CAST(N'2024-10-15T10:00:00.000' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[VendorTypes] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (2, N'Sounds', CAST(N'2024-10-15T10:00:00.000' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[VendorTypes] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (4, N'Refreshments', CAST(N'2024-10-16T09:00:00.000' AS DateTime), 1, NULL, NULL, 0)
GO
INSERT [dbo].[VendorTypes] ([Id], [Name], [DateCreated], [UserCreated], [DateModified], [UserModified], [IsDeleted]) VALUES (5, N'Lights', CAST(N'2024-10-22T09:39:36.860' AS DateTime), 1, CAST(N'2024-10-22T09:39:36.860' AS DateTime), 1, 0)
GO
SET IDENTITY_INSERT [dbo].[VendorTypes] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Users__A9D105346DAF8C3A]    Script Date: 11/6/2024 12:26:07 PM ******/
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [UQ__Users__A9D105346DAF8C3A] UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__VendorTy__BCFF44389E894BF1]    Script Date: 11/6/2024 12:26:07 PM ******/
ALTER TABLE [dbo].[VendorTypes] ADD  CONSTRAINT [UQ__VendorTy__BCFF44389E894BF1] UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Events] ADD  CONSTRAINT [DF__Events__IsPublic__3B75D760]  DEFAULT ((1)) FOR [IsPublic]
GO
ALTER TABLE [dbo].[Events] ADD  CONSTRAINT [DF_Events_DateCreated]  DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[Events] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[EventTypes] ADD  CONSTRAINT [DF_EventTypes_DateCreated]  DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[EventTypes] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[EventVendors] ADD  CONSTRAINT [DF_EventVendors_DateCreated]  DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[EventVendors] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[Modules] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[Resources] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[UserEvents] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[UserGroupModules] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[UserGroups] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[UserTypes] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[Vendors] ADD  CONSTRAINT [DF__Vendors__DateCre__571DF1D5]  DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[Vendors] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[VendorTypes] ADD  CONSTRAINT [DF__VendorTyp__DateC__5441852A]  DEFAULT (getdate()) FOR [DateCreated]
GO
ALTER TABLE [dbo].[VendorTypes] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[Events]  WITH CHECK ADD  CONSTRAINT [FK_Events_EventTypes] FOREIGN KEY([TypeId])
REFERENCES [dbo].[EventTypes] ([Id])
GO
ALTER TABLE [dbo].[Events] CHECK CONSTRAINT [FK_Events_EventTypes]
GO
ALTER TABLE [dbo].[Events]  WITH CHECK ADD  CONSTRAINT [FK_Events_Users] FOREIGN KEY([UserCreated])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[Events] CHECK CONSTRAINT [FK_Events_Users]
GO
ALTER TABLE [dbo].[Events]  WITH CHECK ADD  CONSTRAINT [FK_Events_Users1] FOREIGN KEY([UserModified])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[Events] CHECK CONSTRAINT [FK_Events_Users1]
GO
ALTER TABLE [dbo].[EventTypes]  WITH CHECK ADD  CONSTRAINT [FK_EventTypes_Users] FOREIGN KEY([UserCreated])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[EventTypes] CHECK CONSTRAINT [FK_EventTypes_Users]
GO
ALTER TABLE [dbo].[EventTypes]  WITH CHECK ADD  CONSTRAINT [FK_EventTypes_Users1] FOREIGN KEY([UserModified])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[EventTypes] CHECK CONSTRAINT [FK_EventTypes_Users1]
GO
ALTER TABLE [dbo].[EventVendors]  WITH CHECK ADD  CONSTRAINT [FK_EventVendors_Events] FOREIGN KEY([EventId])
REFERENCES [dbo].[Events] ([Id])
GO
ALTER TABLE [dbo].[EventVendors] CHECK CONSTRAINT [FK_EventVendors_Events]
GO
ALTER TABLE [dbo].[EventVendors]  WITH CHECK ADD  CONSTRAINT [FK_EventVendors_Users] FOREIGN KEY([UserCreated])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[EventVendors] CHECK CONSTRAINT [FK_EventVendors_Users]
GO
ALTER TABLE [dbo].[EventVendors]  WITH CHECK ADD  CONSTRAINT [FK_EventVendors_Users1] FOREIGN KEY([UserModified])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[EventVendors] CHECK CONSTRAINT [FK_EventVendors_Users1]
GO
ALTER TABLE [dbo].[EventVendors]  WITH CHECK ADD  CONSTRAINT [FK_EventVendors_Vendors] FOREIGN KEY([VendorId])
REFERENCES [dbo].[Vendors] ([Id])
GO
ALTER TABLE [dbo].[EventVendors] CHECK CONSTRAINT [FK_EventVendors_Vendors]
GO
ALTER TABLE [dbo].[Modules]  WITH CHECK ADD  CONSTRAINT [FK_Modules_Users] FOREIGN KEY([UserCreated])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[Modules] CHECK CONSTRAINT [FK_Modules_Users]
GO
ALTER TABLE [dbo].[Modules]  WITH CHECK ADD  CONSTRAINT [FK_Modules_Users1] FOREIGN KEY([UserModified])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[Modules] CHECK CONSTRAINT [FK_Modules_Users1]
GO
ALTER TABLE [dbo].[Resources]  WITH CHECK ADD  CONSTRAINT [FK_Resources_Users] FOREIGN KEY([UserCreated])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[Resources] CHECK CONSTRAINT [FK_Resources_Users]
GO
ALTER TABLE [dbo].[Resources]  WITH CHECK ADD  CONSTRAINT [FK_Resources_Users1] FOREIGN KEY([UserModified])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[Resources] CHECK CONSTRAINT [FK_Resources_Users1]
GO
ALTER TABLE [dbo].[Resources]  WITH CHECK ADD  CONSTRAINT [FKResourcesModules] FOREIGN KEY([ModuleId])
REFERENCES [dbo].[Modules] ([Id])
GO
ALTER TABLE [dbo].[Resources] CHECK CONSTRAINT [FKResourcesModules]
GO
ALTER TABLE [dbo].[UserEvents]  WITH CHECK ADD  CONSTRAINT [FK_UserEvents_Events] FOREIGN KEY([EventId])
REFERENCES [dbo].[Events] ([Id])
GO
ALTER TABLE [dbo].[UserEvents] CHECK CONSTRAINT [FK_UserEvents_Events]
GO
ALTER TABLE [dbo].[UserEvents]  WITH CHECK ADD  CONSTRAINT [FK_UserEvents_Users] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[UserEvents] CHECK CONSTRAINT [FK_UserEvents_Users]
GO
ALTER TABLE [dbo].[UserEvents]  WITH CHECK ADD  CONSTRAINT [FK_UserEvents_Users1] FOREIGN KEY([UserCreated])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[UserEvents] CHECK CONSTRAINT [FK_UserEvents_Users1]
GO
ALTER TABLE [dbo].[UserEvents]  WITH CHECK ADD  CONSTRAINT [FK_UserEvents_Users2] FOREIGN KEY([UserModified])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[UserEvents] CHECK CONSTRAINT [FK_UserEvents_Users2]
GO
ALTER TABLE [dbo].[UserGroupModules]  WITH CHECK ADD  CONSTRAINT [FK_UserGroupModules_Modules] FOREIGN KEY([ModuleId])
REFERENCES [dbo].[Modules] ([Id])
GO
ALTER TABLE [dbo].[UserGroupModules] CHECK CONSTRAINT [FK_UserGroupModules_Modules]
GO
ALTER TABLE [dbo].[UserGroupModules]  WITH CHECK ADD  CONSTRAINT [FK_UserGroupModules_UserGroups] FOREIGN KEY([UserGroupId])
REFERENCES [dbo].[UserGroups] ([Id])
GO
ALTER TABLE [dbo].[UserGroupModules] CHECK CONSTRAINT [FK_UserGroupModules_UserGroups]
GO
ALTER TABLE [dbo].[UserGroupModules]  WITH CHECK ADD  CONSTRAINT [FK_UserGroupModules_Users] FOREIGN KEY([UserCreated])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[UserGroupModules] CHECK CONSTRAINT [FK_UserGroupModules_Users]
GO
ALTER TABLE [dbo].[UserGroupModules]  WITH CHECK ADD  CONSTRAINT [FK_UserGroupModules_Users1] FOREIGN KEY([UserModified])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[UserGroupModules] CHECK CONSTRAINT [FK_UserGroupModules_Users1]
GO
ALTER TABLE [dbo].[UserGroups]  WITH CHECK ADD  CONSTRAINT [FK_UserGroups_Users] FOREIGN KEY([UserModified])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[UserGroups] CHECK CONSTRAINT [FK_UserGroups_Users]
GO
ALTER TABLE [dbo].[UserGroups]  WITH CHECK ADD  CONSTRAINT [FK_UserGroups_Users1] FOREIGN KEY([UserCreated])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[UserGroups] CHECK CONSTRAINT [FK_UserGroups_Users1]
GO
ALTER TABLE [dbo].[UserGroups]  WITH CHECK ADD  CONSTRAINT [FkUserGroupsUserTypes] FOREIGN KEY([TypeId])
REFERENCES [dbo].[UserTypes] ([Id])
GO
ALTER TABLE [dbo].[UserGroups] CHECK CONSTRAINT [FkUserGroupsUserTypes]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [FK_Users_Users] FOREIGN KEY([UserCreated])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [FK_Users_Users]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [FK_Users_Users1] FOREIGN KEY([UserModified])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [FK_Users_Users1]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [FkUsersUserGroups] FOREIGN KEY([GroupId])
REFERENCES [dbo].[UserGroups] ([Id])
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [FkUsersUserGroups]
GO
ALTER TABLE [dbo].[Vendors]  WITH CHECK ADD  CONSTRAINT [FK_Vendors_Users] FOREIGN KEY([UserModified])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[Vendors] CHECK CONSTRAINT [FK_Vendors_Users]
GO
ALTER TABLE [dbo].[Vendors]  WITH CHECK ADD  CONSTRAINT [FK_Vendors_Users1] FOREIGN KEY([UserCreated])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[Vendors] CHECK CONSTRAINT [FK_Vendors_Users1]
GO
ALTER TABLE [dbo].[Vendors]  WITH CHECK ADD  CONSTRAINT [FK_Vendors_VendorTypes] FOREIGN KEY([TypeId])
REFERENCES [dbo].[VendorTypes] ([Id])
GO
ALTER TABLE [dbo].[Vendors] CHECK CONSTRAINT [FK_Vendors_VendorTypes]
GO
ALTER TABLE [dbo].[VendorTypes]  WITH CHECK ADD  CONSTRAINT [FK_VendorTypes_Users1] FOREIGN KEY([UserCreated])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[VendorTypes] CHECK CONSTRAINT [FK_VendorTypes_Users1]
GO
ALTER TABLE [dbo].[VendorTypes]  WITH CHECK ADD  CONSTRAINT [FK_VendorTypes_Users2] FOREIGN KEY([UserModified])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[VendorTypes] CHECK CONSTRAINT [FK_VendorTypes_Users2]
GO
/****** Object:  StoredProcedure [dbo].[Delete]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Samyuktha Vimalanathan
-- Create date:		10/31/2024
-- Execute date:	11/06/2024
-- Description:		Dynamic deletion of a record by Id from a specified table
-- =============================================

CREATE PROCEDURE [dbo].[Delete]
    @TableName NVARCHAR(100),
    @Id INT
AS
BEGIN
    DECLARE @SQL NVARCHAR(100)= FORMATMESSAGE(N'UPDATE [%s] SET IsDeleted = 1 WHERE Id = @IdParam', @TableName);

    EXEC sp_executesql @SQL, N'@IdParam INT', @IdParam = @Id;
END;
GO
/****** Object:  StoredProcedure [dbo].[EventGetAll]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[EventGetAll]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT	Id, TypeId, Venue, Name, Agenda, Description, StartDateTime, EndDateTime, IsPublic, Status, DateCreated, UserCreated, DateModified, UserModified
    FROM	Events 
	WHERE   IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[EventGetByID]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieve event details from Events table corresponding to the Id
-- =============================================
CREATE PROCEDURE [dbo].[EventGetByID]
	@Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT	Id, TypeId, Venue, Name, Agenda, Description, StartDateTime, EndDateTime, IsPublic, Status, DateCreated, UserCreated, DateModified, UserModified
    FROM	Events
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[EventSave]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing Event details corresponding to the Id if the Id is provided, or inserts a new event if the Id is not provided.
-- =============================================
CREATE PROCEDURE [dbo].[EventSave]
    @Id				INT,
    @TypeId			INT,
    @Venue			VARCHAR(255),
    @Name			VARCHAR(255),
    @Agenda			NVARCHAR(MAX) = NULL,
    @Description	VARCHAR(255) = NULL,
    @StartDateTime	DATETIME,
    @EndDateTime	DATETIME,
    @IsPublic		BIT,
    @Status			VARCHAR(50),
    @UserCreated	INT,
    @UserModified	INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF (@Id > 0)
    BEGIN
        UPDATE	Events
        SET		TypeId = @TypeId, Venue = @Venue, Name = @Name, Agenda = @Agenda, Description = @Description, StartDateTime = @StartDateTime, EndDateTime = @EndDateTime, 
				IsPublic = @IsPublic, Status = @Status, DateModified = GETDATE(), UserModified = @UserModified
        WHERE	Id = @Id
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	Events (TypeId, Venue, Name, Agenda, Description, StartDateTime, EndDateTime, IsPublic, Status, DateCreated, UserCreated)
        VALUES	(@TypeId, @Venue, @Name, @Agenda, @Description, @StartDateTime, @EndDateTime, @IsPublic, @Status, GETDATE(), @UserCreated);

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[EventSearch]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[EventSearch]      
   @Name	VARCHAR(255)            
AS
BEGIN
    SET NOCOUNT ON;

    SELECT	Id, TypeId, Venue, [Name], Agenda, [Description], StartDateTime, EndDateTime, IsPublic, [Status], DateCreated, UserCreated, DateModified, UserModified,[IsDeleted]
    FROM	Events
    WHERE	[Name] LIKE '%' + @Name + '%' 
			AND [IsDeleted] = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[EventTypeGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieve event type from EventTypes table corresponding to the Id.
-- =============================================
CREATE PROCEDURE [dbo].[EventTypeGetById]
	@Id INT
AS
BEGIN
    SELECT	Id, Name, Description, DateCreated, UserCreated, DateModified, UserModified
    FROM	EventTypes
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[EventTypeSave]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Save new event type details in the EventTypes table and Update event type details corresponding to the Id.
-- =============================================
CREATE PROCEDURE [dbo].[EventTypeSave]
    @Id				INT,
    @Name			VARCHAR(100),
    @Description	VARCHAR(MAX),
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@Id > 0)
    BEGIN
        UPDATE	EventTypes
        SET		Name = @Name, Description = @Description
        WHERE	Id = @Id
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	EventTypes (Name, Description, UserCreated, DateCreated, UserModified, DateModified)
        VALUES	(@Name, @Description, @UserCreated, GETDATE(), @UserModified, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[EventVendorGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieve vendor who is registered with event from EventVendors table corresponding to the EventId and VendorId.
-- =============================================
CREATE PROCEDURE [dbo].[EventVendorGetById]
    @EventId	INT,
    @VendorId	INT
AS
BEGIN
    SELECT	EventId, VendorId, DateCreated, UserCreated, DateModified, UserModified
    FROM	EventVendors
    WHERE	EventId = @EventId 
			AND VendorId = @VendorId
			AND IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[EventVendorSave]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Save new event and vendor in the EventVendors table and Update event and vendor details corresponding to the EventId and VenderId.
-- =============================================
CREATE PROCEDURE [dbo].[EventVendorSave]
    @EventId		INT,
    @VendorId		INT,
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@EventId > 0 AND @VendorId > 0)
    BEGIN
        UPDATE	EventVendors
        SET		UserModified = @UserModified, DateModified = @DateModified 
		WHERE	EventId =@EventId 
				AND VendorId = @VendorId
				AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	EventVendors (EventId, VendorId, UserCreated, DateCreated, UserModified, DateModified)
        VALUES	(@EventId, @VendorId, @UserCreated, GETDATE(), @UserModified, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[ModuleGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves details of a specific module from the Modules table based on the provided Id.
-- =============================================
CREATE PROCEDURE [dbo].[ModuleGetById]
    @Id INT
AS
BEGIN
    SELECT	Id, Name, DateCreated, UserCreated, DateModified, UserModified
    FROM	Modules
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[ModuleSave]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Pooja Malagala
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing Module details corresponding to the Id if the Id is provided, or inserts a new Resource if the Id is not provided.
-- =============================================
CREATE PROCEDURE [dbo].[ModuleSave]
	@Id				INT = 0,
    @Name			VARCHAR(100),
    @UserCreated	INT,
    @UserModified	INT = NULL
AS
BEGIN
	IF (@Id > 0)
	BEGIN
		UPDATE	Modules
        SET		Name = @Name, DateModified = GETDATE(), UserModified = @UserModified
        WHERE	Id = @Id
		        AND IsDeleted = 0;
	END
	ELSE
	BEGIN
		INSERT 
		INTO	Modules(Name,DateCreated, UserCreated)
		VALUES	(@Name, GETDATE(), @UserCreated);

		SELECT SCOPE_IDENTITY() AS NewModuleId;
		END
END;
GO
/****** Object:  StoredProcedure [dbo].[ResourceGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves details of a specific resource from the Resources table based on the provided Id.
-- =============================================
CREATE PROCEDURE [dbo].[ResourceGetById]
    @Id INT
AS
BEGIN
    SELECT	Id, Name, ModuleId, DateCreated, UserCreated, DateModified, UserModified
    FROM	Resources
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[ResourceSave]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing Resource details corresponding to the Id if the Id is provided, or inserts a new Resource if the Id is not provided.
-- =============================================
CREATE PROCEDURE [dbo].[ResourceSave]
    @Id				INT,
    @Name			VARCHAR(100),
    @ModuleId		INT,
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@Id > 0)
    BEGIN
        UPDATE	Resources
        SET		Name = @Name, @UserModified = @UserModified, @DateModified = GETDATE()
        WHERE	Id = @Id
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	Resources (Name,  UserCreated, DateCreated)
        VALUES	(@Name,  @UserCreated, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[UserCount]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Count total number of users
-- =============================================
CREATE PROCEDURE [dbo].[UserCount]
AS
BEGIN
    SELECT COUNT(Id) AS TotalUsers FROM Users;
END
GO
/****** Object:  StoredProcedure [dbo].[UserEventGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves details of a specific user-event relationship based on the provided UserId and EventId.
-- =============================================
CREATE PROCEDURE [dbo].[UserEventGetById]
    @UserId		INT,
    @EventId	INT
AS
BEGIN
    SELECT	UserId, EventId, DateCreated, UserCreated, DateModified, UserModified
    FROM	UserEvents
    WHERE	UserId = @UserId 
			AND EventId = @EventId
			AND IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[UserEventSave]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing user-event record if both UserId and EventId are provided, or inserts a new user-event record if they are not provided.
-- =============================================
CREATE PROCEDURE [dbo].[UserEventSave]
    @UserId			INT,
    @EventId		INT,
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@UserId > 0 AND @EventId > 0)
    BEGIN
        UPDATE	UserEvents
        SET		UserModified = @UserModified, DateModified = @DateModified            
        WHERE	UserId = @UserId 
				AND EventId = @EventId
				AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	UserEvents (UserId, EventId, UserCreated, DateCreated)
        VALUES	(@UserId, @EventId, @UserCreated, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[UserGetAll]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves all user records from the Users table.
-- =============================================
CREATE PROCEDURE [dbo].[UserGetAll]
AS
BEGIN
    SELECT		Id, FirstName, LastName, Email, GroupId, DateCreated, UserCreated, DateModified, UserModified
    FROM		Users
	WHERE       IsDeleted = 0
    ORDER BY	LastName, FirstName;
END;
GO
/****** Object:  StoredProcedure [dbo].[UserGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves details of a specific user from the Users table based on the provided Id.
-- =============================================
CREATE PROCEDURE [dbo].[UserGetById]
    @Id INT
AS
BEGIN
    SELECT	Id, FirstName, LastName, Email, Password, GroupId, DateCreated, UserCreated, DateModified, UserModified
    FROM	Users
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[UserGroupGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves details of a specific user group from the UserGroups table based on the provided Id.
-- =============================================
CREATE PROCEDURE [dbo].[UserGroupGetById]
    @Id INT
AS
BEGIN
    SELECT	Id, Name, TypeId, DateCreated, UserCreated, DateModified, UserModified
    FROM	UserGroups
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[UserGroupModuleGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves details of a specific user group module from the UserGroupModules table based on the provided UserGroupId and ModuleId.
-- =============================================
CREATE PROCEDURE [dbo].[UserGroupModuleGetById]
    @UserGroupId	INT,
    @ModuleId		INT
AS
BEGIN
    SELECT	UserGroupId, ModuleId, DateCreated, UserCreated, DateModified, UserModified
    FROM	UserGroupModules
    WHERE	UserGroupId = @UserGroupId 
			AND ModuleId = @ModuleId;
END;
GO
/****** Object:  StoredProcedure [dbo].[UserGroupModuleSave]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing record in the UserGroupModules table if both UserGroupId and ModuleId are provided; otherwise, it inserts a new record and returns the newly created ID.
-- =============================================
CREATE PROCEDURE [dbo].[UserGroupModuleSave]
    @UserGroupId	INT,
    @ModuleId		INT,
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@UserGroupId > 0 AND @ModuleId > 0)
    BEGIN
        UPDATE	UserGroupModules
        SET		UserModified = @UserModified, DateModified = @DateModified 
        WHERE	UserGroupId = @UserGroupId 
		        AND ModuleId = @ModuleId
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	UserGroupModules (UserCreated, DateCreated, UserModified, DateModified)
        VALUES	(@UserCreated, GETDATE(), @UserModified, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[UserGroupSave]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing UserGroup details corresponding to the Id if the Id is provided, or inserts a new UserGroup if the Id is not provided.
-- =============================================
CREATE PROCEDURE [dbo].[UserGroupSave]
    @Id				INT,
    @Name			VARCHAR(100),
    @TypeId			INT,
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@Id > 0)
    BEGIN
        UPDATE	UserGroups
        SET		Name = @Name, @TypeId = @TypeId, UserCreated = @UserCreated, DateCreated = @DateCreated, @DateModified = GETDATE(), UserModified = @UserModified   
        WHERE	Id = @Id
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	UserGroups (Name, TypeId, UserCreated, DateCreated)
        VALUES	(@Name, @TypeId, @UserCreated, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[UserSave]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing user details corresponding to the Id if the Id is provided, or inserts a new user if the Id is not provided.
-- =============================================
CREATE PROCEDURE [dbo].[UserSave]
    @Id				INT,
    @FirstName		VARCHAR(100),
    @LastName		VARCHAR(100),
    @Email			VARCHAR(255),
    @Password		VARCHAR(255),
    @GroupId		INT,
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@Id > 0)
    BEGIN
        UPDATE	Users
        SET		FirstName = @FirstName, LastName = @LastName, Email = @Email, Password = @Password, GroupId = @GroupId, UserModified = @UserModified, @DateModified = GETDATE()  
        WHERE	Id = @Id
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT INTO Users (FirstName,LastName,Email, Password, GroupId, UserCreated, DateCreated)
        VALUES (@FirstName, @LastName, @Email, @Password, @GroupId, @UserCreated, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[UserSearch]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Tharinda Kaushalya
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/15/2024
-- Description:		Retrieve all the user details according to searching terms.
-- =============================================
CREATE PROCEDURE [dbo].[UserSearch]
	@Name	VARCHAR(100)   
AS
BEGIN
    SELECT	U.Id, U.FirstName, U.LastName, U.Email, U.Password, UG.Name AS UserGroup, U.DateCreated, U.UserCreated, U.DateModified, U.UserModified
    FROM	Users U
			INNER JOIN UserGroups UG ON U.GroupId = UG.Id
			
    WHERE	(U.FirstName LIKE '%' + @Name + '%'  
			OR U.LastName LIKE '%' + @Name + '%')
			AND U.IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[UserTypeGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves details of a user type from the UserTypes table based on the provided Id. It returns the Id, Name, and audit information
-- =============================================
CREATE PROCEDURE [dbo].[UserTypeGetById]
	@Id INT
AS
BEGIN
    SELECT	Id, Name, DateCreated, UserCreated, DateModified, UserModified
    FROM	UserTypes
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[UserTypeSave]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing User type corresponding to the Id if the Id is provided, or inserts a new event if the Id is not provided.
-- =============================================
CREATE PROCEDURE [dbo].[UserTypeSave]
    @Id				INT,
    @Name			VARCHAR(100),
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@Id > 0)
    BEGIN
        UPDATE	UserTypes
        SET		Name = @Name, DateModified = GETDATE(), UserModified = @UserModified
        WHERE	Id = @Id
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	UserTypes (Name,	UserCreated, DateCreated)
        VALUES	(@Name, @UserCreated, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
GO
/****** Object:  StoredProcedure [dbo].[VendorGetAll]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves all records from the Vendors table.
-- =============================================
 CREATE PROCEDURE [dbo].[VendorGetAll]
AS
BEGIN
    SELECT	Id, Name, TypeId, Email, ContactNumber, DateCreated, UserCreated, DateModified, UserModified
    FROM	Vendors
	WHERE   IsDeleted = 0
	        AND IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[VendorGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieve Vendor details from Vendors table corresponding to the Id
-- =============================================
CREATE PROCEDURE [dbo].[VendorGetById]
    @Id INT
AS
BEGIN
    SELECT	Id, TypeId, Name, Email, ContactNumber, DateCreated, UserCreated, DateModified, UserModified
    FROM	Vendors
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[VendorSave]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing vendor record in the Vendors table if the Id is provided; otherwise, it inserts a new vendor record and returns the newly created vendor ID.
-- =============================================
CREATE PROCEDURE [dbo].[VendorSave]
	@Id				INT,
    @TypeId			INT,
    @Name			VARCHAR(100),
    @Email			VARCHAR(100),
    @ContactNumber	VARCHAR(50),
    @UserCreated	VARCHAR(50),
    @UserModified	VARCHAR(50) = NULL
AS
BEGIN
	IF @Id > 0
		BEGIN
			UPDATE	Vendors
			SET		TypeId = @TypeId, Name = @Name, Email = @Email, ContactNumber = @ContactNumber, DateModified = GETDATE(), UserModified = @UserModified
			WHERE	Id = @Id
			        AND IsDeleted = 0;
		END
	ELSE
		BEGIN
			INSERT 
			INTO	Vendors(TypeId, Name, Email, ContactNumber, DateCreated, UserCreated)
			VALUES	(@TypeId, @Name, @ContactNumber, @Email, GETDATE(), @UserCreated);

			SELECT SCOPE_IDENTITY() AS NewVendorId;
		END
END;
GO
/****** Object:  StoredProcedure [dbo].[VendorSearch]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves a list of vendors by searching for partial matches on the vendor's Name and VendorTypeName.
-- =============================================
CREATE PROCEDURE [dbo].[VendorSearch] 
    @Name VARCHAR(100),      
    @Type VARCHAR(100)       
AS
BEGIN
    SELECT	V.Id, V.TypeId, Vt.Name AS VendorTypeName, V.Name AS VendorName, V.Email, V.ContactNumber, V.DateCreated, V.UserCreated, V.DateModified, V.UserModified,V.IsDeleted
    FROM	Vendors V
			INNER JOIN VendorTypes Vt ON V.TypeId = Vt.Id
    WHERE	(V.Name LIKE '%' + @Name + '%'  
			AND Vt.Name LIKE '%' + @Type + '%')
			AND V.IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[VendorTypeGetById]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Retrieves the vendor type's details for the specified Id.
-- =============================================
CREATE PROCEDURE [dbo].[VendorTypeGetById]
    @Id INT
AS
BEGIN
    SELECT	Id, Name, DateCreated, UserCreated, DateModified, UserModified
    FROM	VendorTypes
    WHERE	Id = @Id
	        AND IsDeleted = 0;
END;
GO
/****** Object:  StoredProcedure [dbo].[VendorTypeSave]    Script Date: 11/6/2024 12:26:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Samyuktha.V
-- Create date:		09/30/2024
-- Execute:			Tharinda Kaushalya
-- Execute date:	10/07/2024
-- Description:		Updates an existing vendor type if the Id is provided, or inserts a new vendor type if the Id is not provided.
-- =============================================
CREATE PROCEDURE [dbo].[VendorTypeSave]
    @Id				INT,
    @Name			VARCHAR(100),
    @UserCreated	INT,
    @DateCreated	DATETIME,
    @UserModified	INT,
    @DateModified	DATETIME
AS
BEGIN
    IF (@Id > 0)
    BEGIN
        UPDATE	VendorTypes
        SET		Name = @Name, DateModified = GETDATE(), UserModified = @UserModified
        WHERE	Id = @Id
		        AND IsDeleted = 0;
    END
    ELSE
    BEGIN
        INSERT 
		INTO	VendorTypes (Name, UserCreated, DateCreated)
        VALUES	(@Name, @UserCreated, GETDATE());

        SELECT SCOPE_IDENTITY() AS NewId;
    END
END;
GO
