CREATE TABLE [dbo].[EventVendors] (
    [EventId]      INT      NOT NULL,
    [VendorId]     INT      NOT NULL,
    [DateCreated]  DATETIME CONSTRAINT [DF_EventVendors_DateCreated] DEFAULT (getdate()) NOT NULL,
    [UserCreated]  INT      NOT NULL,
    [DateModified] DATETIME NULL,
    [UserModified] INT      NULL,
    [IsDeleted]    BIT      DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_EventVendors] PRIMARY KEY CLUSTERED ([EventId] ASC, [VendorId] ASC),
    CONSTRAINT [FK_EventVendors_Events] FOREIGN KEY ([EventId]) REFERENCES [dbo].[Events] ([Id]),
    CONSTRAINT [FK_EventVendors_Users] FOREIGN KEY ([UserCreated]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_EventVendors_Users1] FOREIGN KEY ([UserModified]) REFERENCES [dbo].[Users] ([Id]),
    CONSTRAINT [FK_EventVendors_Vendors] FOREIGN KEY ([VendorId]) REFERENCES [dbo].[Vendors] ([Id])
);

