CREATE TABLE dbo.WorkItems (
    Id uniqueidentifier NOT NULL CONSTRAINT PK_WorkItems PRIMARY KEY,
    Title nvarchar(160) NOT NULL,
    Description nvarchar(2000) NOT NULL,
    Status int NOT NULL,
    Owner nvarchar(120) NOT NULL,
    CreatedAt datetimeoffset NOT NULL,
    UpdatedAt datetimeoffset NOT NULL,
    RowVersion rowversion NOT NULL
);
CREATE INDEX IX_WorkItems_Status_CreatedAt ON dbo.WorkItems(Status, CreatedAt);
CREATE TABLE dbo.Comments (
    Id uniqueidentifier NOT NULL CONSTRAINT PK_Comments PRIMARY KEY,
    WorkItemId uniqueidentifier NOT NULL,
    Author nvarchar(120) NOT NULL,
    Body nvarchar(1000) NOT NULL,
    CreatedAt datetimeoffset NOT NULL,
    CONSTRAINT FK_Comments_WorkItems_WorkItemId FOREIGN KEY (WorkItemId) REFERENCES dbo.WorkItems(Id) ON DELETE CASCADE
);
CREATE INDEX IX_Comments_WorkItemId ON dbo.Comments(WorkItemId);
