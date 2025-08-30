CREATE TABLE [dbo].[Vendors] (
    [Id]            INT           IDENTITY (1, 1) NOT NULL,
    [TypeId]        INT           NOT NULL,
    [Name]          VARCHAR (100) NOT NULL,
    [Email]         VARCHAR (100) NOT NULL,
    [ContactNumber] VARCHAR (50)  NOT NULL,
    [DateCreated]   DATETIME      CONSTRAINT [DF__Vendors__DateCre__571DF1D5] DEFAULT (getdate()) NOT NULL,
    [UserCreated]   INT           NOT NULL,
    [DateModified]  DATETIME      NULL,
    [UserModified]  INT           NULL,
    [IsDeleted]     BIT           DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK__Vendors__FC8618D393FECD4A] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Vendors_Users] FOREIGN KEY ([UserModified]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_Vendors_Users1] FOREIGN KEY ([UserCreated]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_Vendors_VendorTypes] FOREIGN KEY ([TypeId]) REFERENCES [dbo].[VendorTypes] ([Id])
);

