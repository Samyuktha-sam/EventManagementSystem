CREATE TABLE [dbo].[Modules] (
    [Id]           INT           IDENTITY (1, 1) NOT NULL,
    [Name]         VARCHAR (100) NOT NULL,
    [DateCreated]  DATETIME      NOT NULL,
    [UserCreated]  INT           NOT NULL,
    [DateModified] DATETIME      NULL,
    [UserModified] INT           NULL,
    [IsDeleted]    BIT           DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK__Modules__3214EC0749CE60B7] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Modules_Users] FOREIGN KEY ([UserCreated]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_Modules_Users1] FOREIGN KEY ([UserModified]) REFERENCES [dbo].[Users] ([Id])
);

