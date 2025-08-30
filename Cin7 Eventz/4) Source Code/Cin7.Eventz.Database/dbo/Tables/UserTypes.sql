CREATE TABLE [dbo].[UserTypes] (
    [Id]           INT          IDENTITY (1, 1) NOT NULL,
    [Name]         VARCHAR (50) NOT NULL,
    [DateCreated]  DATETIME     NOT NULL,
    [UserCreated]  INT          NOT NULL,
    [DateModified] DATETIME     NULL,
    [UserModified] INT          NULL,
    [IsDeleted]    BIT          DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK__UserType__3214EC0733EC2EF7] PRIMARY KEY CLUSTERED ([Id] ASC)
);

