CREATE TABLE [dbo].[Resources] (
    [Id]           INT           IDENTITY (1, 1) NOT NULL,
    [ModuleId]     INT           NOT NULL,
    [Name]         VARCHAR (100) NOT NULL,
    [DateCreated]  DATETIME      NOT NULL,
    [UserCreated]  INT           NOT NULL,
    [DateModified] DATETIME      NULL,
    [UserModified] INT           NULL,
    [IsDeleted]    BIT           DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK__Resource__3214EC0748FF11C1] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Resources_Users] FOREIGN KEY ([UserCreated]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_Resources_Users1] FOREIGN KEY ([UserModified]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FKResourcesModules] FOREIGN KEY ([ModuleId]) REFERENCES [dbo].[Modules] ([Id])
);

