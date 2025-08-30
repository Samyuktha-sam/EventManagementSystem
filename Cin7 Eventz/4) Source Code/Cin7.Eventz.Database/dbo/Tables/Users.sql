CREATE TABLE [dbo].[Users] (
    [Id]           INT           IDENTITY (1, 1) NOT NULL,
    [FirstName]    VARCHAR (50)  NOT NULL,
    [LastName]     VARCHAR (50)  NOT NULL,
    [Email]        VARCHAR (100) NOT NULL,
    [Password]     VARCHAR (50)  NOT NULL,
    [GroupId]      INT           NOT NULL,
    [DateCreated]  DATETIME      NOT NULL,
    [UserCreated]  INT           NOT NULL,
    [DateModified] DATETIME      NULL,
    [UserModified] INT           NULL,
    [IsDeleted]    BIT           DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK__Users__3214EC07DCA778C4] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Users_Users] FOREIGN KEY ([UserCreated]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_Users_Users1] FOREIGN KEY ([UserModified]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FkUsersUserGroups] FOREIGN KEY ([GroupId]) REFERENCES [dbo].[UserGroups] ([Id]),
    CONSTRAINT [UQ__Users__A9D105346DAF8C3A] UNIQUE NONCLUSTERED ([Email] ASC)
);

