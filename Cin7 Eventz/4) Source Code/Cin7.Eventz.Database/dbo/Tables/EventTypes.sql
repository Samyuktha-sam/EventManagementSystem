CREATE TABLE [dbo].[EventTypes] (
    [Id]           INT           IDENTITY (1, 1) NOT NULL,
    [Name]         VARCHAR (100) NOT NULL,
    [Description]  VARCHAR (MAX) NULL,
    [DateCreated]  DATETIME      CONSTRAINT [DF_EventTypes_DateCreated] DEFAULT (getdate()) NOT NULL,
    [UserCreated]  INT           NOT NULL,
    [DateModified] DATETIME      NULL,
    [UserModified] INT           NULL,
    [IsDeleted]    BIT           DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_EventTypes] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_EventTypes_Users] FOREIGN KEY ([UserCreated]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_EventTypes_Users1] FOREIGN KEY ([UserModified]) REFERENCES [dbo].[Users] ([Id])
);

