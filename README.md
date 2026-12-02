# PapaBobs
## Create Database file to:
```
  C:\Users\user\source\repos\PapaBobs\PapaBobs.Web\App_Data\PapaBobsDb.mdf
```
## Create Database Table: Orders
``` sql
CREATE TABLE [dbo].[Orders] (
    [OrderId]      UNIQUEIDENTIFIER DEFAULT (newid()) NOT NULL,
    [Size]         INT              NOT NULL,
    [Crust]        INT              NOT NULL,
    [Sausage]      BIT              DEFAULT ((0)) NOT NULL,
    [Pepperoni]    BIT              DEFAULT ((0)) NOT NULL,
    [Onions]       BIT              DEFAULT ((0)) NOT NULL,
    [GreenPeppers] BIT              DEFAULT ((0)) NOT NULL,
    [PaymentType]  INT              DEFAULT ((0)) NOT NULL,
    [TotalCost]    SMALLMONEY       DEFAULT ((0)) NOT NULL,
    [Name]         NVARCHAR (50)    NOT NULL,
    [Address]      NVARCHAR (250)   NOT NULL,
    [Zip]          NVARCHAR (50)    NOT NULL,
    [Phone]        NVARCHAR (50)    NOT NULL,
    [Completed]    BIT              DEFAULT ((0)) NOT NULL,
    PRIMARY KEY CLUSTERED ([OrderId] ASC)
);
```

## Update the database location in Web.config and other affected areas
