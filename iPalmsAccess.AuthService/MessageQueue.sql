-- MessageQueue table creation script for iPalmsAccess AuthService
-- This table replaces RabbitMQ for Windows-native deployment

USE [PMSUAT]
GO

-- Check if MessageQueue table exists, if not create it
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='MessageQueue' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[MessageQueue](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [MessageType] [nvarchar](100) NOT NULL,
        [Payload] [nvarchar](max) NOT NULL,
        [Status] [nvarchar](20) NOT NULL DEFAULT 'Pending',
        [Priority] [int] NOT NULL DEFAULT 0,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT GETUTCDATE(),
        [ProcessedAt] [datetime2](7) NULL,
        [RetryCount] [int] NOT NULL DEFAULT 0,
        [MaxRetries] [int] NOT NULL DEFAULT 3,
        [ErrorMessage] [nvarchar](max) NULL,
        [CorrelationId] [nvarchar](100) NULL,
        [Source] [nvarchar](100) NOT NULL,
        [Destination] [nvarchar](100) NULL,
        [ExpiresAt] [datetime2](7) NULL,
        [Headers] [nvarchar](max) NULL,
        CONSTRAINT [PK_MessageQueue] PRIMARY KEY CLUSTERED ([Id] ASC)
    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
    
    PRINT 'MessageQueue table created successfully'
END
ELSE
BEGIN
    PRINT 'MessageQueue table already exists'
END
GO

-- Create indexes for better performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_MessageQueue_Status_Priority')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_MessageQueue_Status_Priority] ON [dbo].[MessageQueue]
    (
        [Status] ASC,
        [Priority] DESC
    )
    INCLUDE ([MessageType], [CreatedAt])
    
    PRINT 'Index IX_MessageQueue_Status_Priority created successfully'
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_MessageQueue_CreatedAt')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_MessageQueue_CreatedAt] ON [dbo].[MessageQueue]
    (
        [CreatedAt] ASC
    )
    
    PRINT 'Index IX_MessageQueue_CreatedAt created successfully'
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_MessageQueue_CorrelationId')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_MessageQueue_CorrelationId] ON [dbo].[MessageQueue]
    (
        [CorrelationId] ASC
    )
    WHERE [CorrelationId] IS NOT NULL
    
    PRINT 'Index IX_MessageQueue_CorrelationId created successfully'
END
GO

-- Create stored procedure for message cleanup
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_CleanupMessageQueue')
BEGIN
    DROP PROCEDURE [dbo].[sp_CleanupMessageQueue]
END
GO

CREATE PROCEDURE [dbo].[sp_CleanupMessageQueue]
    @RetentionDays INT = 30
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @CutoffDate DATETIME2 = DATEADD(DAY, -@RetentionDays, GETUTCDATE())
    DECLARE @DeletedCount INT
    
    -- Delete processed messages older than retention period
    DELETE FROM [dbo].[MessageQueue]
    WHERE [Status] IN ('Processed', 'Failed', 'Expired')
        AND [CreatedAt] < @CutoffDate
    
    SET @DeletedCount = @@ROWCOUNT
    
    -- Delete expired messages
    DELETE FROM [dbo].[MessageQueue]
    WHERE [ExpiresAt] IS NOT NULL
        AND [ExpiresAt] < GETUTCDATE()
    
    SET @DeletedCount = @DeletedCount + @@ROWCOUNT
    
    PRINT CONCAT('Cleaned up ', @DeletedCount, ' messages from MessageQueue')
END
GO

-- Create stored procedure for message processing
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetNextMessage')
BEGIN
    DROP PROCEDURE [dbo].[sp_GetNextMessage]
END
GO

CREATE PROCEDURE [dbo].[sp_GetNextMessage]
    @MessageTypes NVARCHAR(500) = NULL -- Comma-separated list of message types
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @MessageId INT
    DECLARE @SQL NVARCHAR(MAX)
    
    -- Build dynamic SQL based on message types filter
    SET @SQL = '
    SELECT TOP 1 @MessageId = Id
    FROM [dbo].[MessageQueue] WITH (UPDLOCK, READPAST)
    WHERE [Status] = ''Pending''
        AND ([ExpiresAt] IS NULL OR [ExpiresAt] > GETUTCDATE())
        AND [RetryCount] < [MaxRetries]'
    
    IF @MessageTypes IS NOT NULL AND @MessageTypes != ''
    BEGIN
        SET @SQL = @SQL + '
        AND [MessageType] IN (SELECT value FROM STRING_SPLIT(@MessageTypes, '',''))'
    END
    
    SET @SQL = @SQL + '
    ORDER BY [Priority] DESC, [CreatedAt] ASC'
    
    -- Execute dynamic SQL to get next message ID
    EXEC sp_executesql @SQL, N'@MessageId INT OUTPUT, @MessageTypes NVARCHAR(500)', 
                       @MessageId OUTPUT, @MessageTypes
    
    IF @MessageId IS NOT NULL
    BEGIN
        -- Update status to Processing
        UPDATE [dbo].[MessageQueue]
        SET [Status] = 'Processing',
            [ProcessedAt] = GETUTCDATE()
        WHERE [Id] = @MessageId
        
        -- Return the message
        SELECT [Id], [MessageType], [Payload], [Status], [Priority], [CreatedAt], 
               [ProcessedAt], [RetryCount], [MaxRetries], [ErrorMessage], 
               [CorrelationId], [Source], [Destination], [ExpiresAt], [Headers]
        FROM [dbo].[MessageQueue]
        WHERE [Id] = @MessageId
    END
END
GO

-- Grant permissions (adjust as needed for your security model)
GRANT SELECT, INSERT, UPDATE, DELETE ON [dbo].[MessageQueue] TO [public]
GRANT EXECUTE ON [dbo].[sp_CleanupMessageQueue] TO [public]
GRANT EXECUTE ON [dbo].[sp_GetNextMessage] TO [public]
GO

PRINT 'MessageQueue database objects created successfully'
PRINT 'Remember to:'
PRINT '1. Adjust database name if not using PMSUAT'
PRINT '2. Configure appropriate security permissions'
PRINT '3. Schedule sp_CleanupMessageQueue to run periodically'
PRINT '4. Monitor message queue performance and adjust indexes as needed'