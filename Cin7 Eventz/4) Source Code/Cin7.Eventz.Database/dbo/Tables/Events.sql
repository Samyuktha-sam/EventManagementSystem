CREATE TABLE [dbo].[Events] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [TypeId]        INT            NOT NULL,
    [Venue]         VARCHAR (255)  NOT NULL,
    [Name]          VARCHAR (255)  NOT NULL,
    [Agenda]        NVARCHAR (MAX) NULL,
    [Description]   VARCHAR (255)  NULL,
    [StartDateTime] DATETIME       NOT NULL,
    [EndDateTime]   DATETIME       NOT NULL,
    [IsPublic]      BIT            CONSTRAINT [DF__Events__IsPublic__3B75D760] DEFAULT ((1)) NOT NULL,
    [Status]        VARCHAR (10)   NOT NULL,
    [DateCreated]   DATETIME       CONSTRAINT [DF_Events_DateCreated] DEFAULT (getdate()) NOT NULL,
    [UserCreated]   INT            NOT NULL,
    [DateModified]  DATETIME       NULL,
    [UserModified]  INT            NULL,
    [IsDeleted]     BIT            DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_Events] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Events_EventTypes] FOREIGN KEY ([TypeId]) REFERENCES [dbo].[EventTypes] ([Id]),
    CONSTRAINT [FK_Events_Users] FOREIGN KEY ([UserCreated]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_Events_Users1] FOREIGN KEY ([UserModified]) REFERENCES [dbo].[Users] ([Id])
);

