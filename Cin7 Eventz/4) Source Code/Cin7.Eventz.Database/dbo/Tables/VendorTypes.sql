CREATE TABLE [dbo].[VendorTypes] (
    [Id]           INT           IDENTITY (1, 1) NOT NULL,
    [Name]         VARCHAR (100) NOT NULL,
    [DateCreated]  DATETIME      CONSTRAINT [DF__VendorTyp__DateC__5441852A] DEFAULT (getdate()) NOT NULL,
    [UserCreated]  INT           NOT NULL,
    [DateModified] DATETIME      NULL,
    [UserModified] INT           NULL,
    [IsDeleted]    BIT           DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK__VendorTy__54DFA28CEB89220A] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_VendorTypes_Users1] FOREIGN KEY ([UserCreated]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_VendorTypes_Users2] FOREIGN KEY ([UserModified]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [UQ__VendorTy__BCFF44389E894BF1] UNIQUE NONCLUSTERED ([Name] ASC)
);

