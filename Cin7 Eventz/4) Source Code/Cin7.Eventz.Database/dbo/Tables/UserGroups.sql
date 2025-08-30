CREATE TABLE [dbo].[UserGroups] (
    [Id]           INT          IDENTITY (1, 1) NOT NULL,
    [TypeId]       INT          NOT NULL,
    [Name]         VARCHAR (50) NOT NULL,
    [DateCreated]  DATETIME     NOT NULL,
    [UserCreated]  INT          NOT NULL,
    [DateModified] DATETIME     NULL,
    [UserModified] INT          NULL,
    [IsDeleted]    BIT          DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK__UserGrou__3214EC07482DB536] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_UserGroups_Users] FOREIGN KEY ([UserModified]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_UserGroups_Users1] FOREIGN KEY ([UserCreated]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FkUserGroupsUserTypes] FOREIGN KEY ([TypeId]) REFERENCES [dbo].[UserTypes] ([Id])
);

