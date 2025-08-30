CREATE TABLE [dbo].[UserEvents] (
    [UserId]       INT      NOT NULL,
    [EventId]      INT      NOT NULL,
    [DateCreated]  DATETIME NOT NULL,
    [UserCreated]  INT      NOT NULL,
    [DateModified] DATETIME NULL,
    [UserModified] INT      NULL,
    [IsDeleted]    BIT      DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_UserEvents] PRIMARY KEY CLUSTERED ([UserId] ASC, [EventId] ASC),
    CONSTRAINT [FK_UserEvents_Events] FOREIGN KEY ([EventId]) REFERENCES [dbo].[Events] ([Id]),
    CONSTRAINT [FK_UserEvents_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_UserEvents_Users1] FOREIGN KEY ([UserCreated]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_UserEvents_Users2] FOREIGN KEY ([UserModified]) REFERENCES [dbo].[Users] ([Id])
);

