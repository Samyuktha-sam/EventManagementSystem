CREATE TABLE [dbo].[UserGroupModules] (
    [UserGroupId]  INT      NOT NULL,
    [ModuleId]     INT      NOT NULL,
    [DateCreated]  DATETIME NOT NULL,
    [UserCreated]  INT      NOT NULL,
    [DateModified] DATETIME NULL,
    [UserModified] INT      NULL,
    [IsDeleted]    BIT      DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_UserGroupModules] PRIMARY KEY CLUSTERED ([UserGroupId] ASC, [ModuleId] ASC),
    CONSTRAINT [FK_UserGroupModules_Modules] FOREIGN KEY ([ModuleId]) REFERENCES [dbo].[Modules] ([Id]),
    CONSTRAINT [FK_UserGroupModules_UserGroups] FOREIGN KEY ([UserGroupId]) REFERENCES [dbo].[UserGroups] ([Id]),
    CONSTRAINT [FK_UserGroupModules_Users] FOREIGN KEY ([UserCreated]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_UserGroupModules_Users1] FOREIGN KEY ([UserModified]) REFERENCES [dbo].[Users] ([Id])
);

