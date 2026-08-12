-- SupportTickets - Base de datos y consultas
-- Motor objetivo: SQL Server

/*
Modelo propuesto:
- User: catálogo simple para autores de tickets y comentarios.
- Ticket: incidencia principal con estado, prioridad y trazabilidad básica.
- Comment: historial asociado a un ticket.

Asumí SQL Server porque el examen lo permite y es el motor más natural para la solución actual.
*/

CREATE TABLE dbo.[User] (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_User PRIMARY KEY,
    Email NVARCHAR(256) NOT NULL,
    DisplayName NVARCHAR(150) NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_User_CreatedAt DEFAULT SYSUTCDATETIME()
);

CREATE UNIQUE INDEX UX_User_Email ON dbo.[User](Email);

CREATE TABLE dbo.Ticket (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Ticket PRIMARY KEY,
    Title NVARCHAR(120) NOT NULL,
    Description NVARCHAR(2000) NOT NULL,
    Priority TINYINT NOT NULL,
    Status TINYINT NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Ticket_CreatedAt DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Ticket_UpdatedAt DEFAULT SYSUTCDATETIME(),
    CreatedById UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT FK_Ticket_User_CreatedBy FOREIGN KEY (CreatedById) REFERENCES dbo.[User](Id),
    CONSTRAINT CK_Ticket_Priority CHECK (Priority IN (0, 1, 2, 3)),
    CONSTRAINT CK_Ticket_Status CHECK (Status IN (0, 1, 2, 3))
);

CREATE INDEX IX_Ticket_Status_Priority_CreatedAt ON dbo.Ticket(Status, Priority, CreatedAt DESC);
CREATE INDEX IX_Ticket_CreatedById ON dbo.Ticket(CreatedById);

CREATE TABLE dbo.Comment (
    Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Comment PRIMARY KEY,
    TicketId UNIQUEIDENTIFIER NOT NULL,
    Text NVARCHAR(1000) NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Comment_CreatedAt DEFAULT SYSUTCDATETIME(),
    CreatedById UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT FK_Comment_Ticket FOREIGN KEY (TicketId) REFERENCES dbo.Ticket(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Comment_User_CreatedBy FOREIGN KEY (CreatedById) REFERENCES dbo.[User](Id)
);

CREATE INDEX IX_Comment_TicketId_CreatedAt ON dbo.Comment(TicketId, CreatedAt DESC);
CREATE INDEX IX_Comment_CreatedById ON dbo.Comment(CreatedById);

GO

-- 1) Listado paginado por status y priority con total de comentarios y nombre del creador
DECLARE @Status TINYINT = NULL;
DECLARE @Priority TINYINT = NULL;
DECLARE @Page INT = 1;
DECLARE @PageSize INT = 10;

WITH FilteredTickets AS (
    SELECT
        t.Id,
        t.Title,
        t.Description,
        t.Priority,
        t.Status,
        t.CreatedAt,
        t.UpdatedAt,
        u.DisplayName AS CreatedBy,
        COUNT(c.Id) AS CommentsCount,
        ROW_NUMBER() OVER (ORDER BY t.CreatedAt DESC, t.Id DESC) AS RowNumber,
        COUNT(*) OVER() AS TotalRows
    FROM dbo.Ticket t
    INNER JOIN dbo.[User] u ON u.Id = t.CreatedById
    LEFT JOIN dbo.Comment c ON c.TicketId = t.Id
    WHERE (@Status IS NULL OR t.Status = @Status)
      AND (@Priority IS NULL OR t.Priority = @Priority)
    GROUP BY
        t.Id, t.Title, t.Description, t.Priority, t.Status, t.CreatedAt, t.UpdatedAt, u.DisplayName
)
SELECT
    Id,
    Title,
    Description,
    Priority,
    Status,
    CreatedAt,
    UpdatedAt,
    CreatedBy,
    CommentsCount,
    TotalRows
FROM FilteredTickets
WHERE RowNumber BETWEEN ((@Page - 1) * @PageSize + 1) AND (@Page * @PageSize)
ORDER BY RowNumber;

-- 2) Top 5 usuarios que más tickets crearon en el último mes
SELECT TOP (5)
    u.Id,
    u.DisplayName,
    u.Email,
    COUNT(*) AS TicketsCreated
FROM dbo.Ticket t
INNER JOIN dbo.[User] u ON u.Id = t.CreatedById
WHERE t.CreatedAt >= DATEADD(MONTH, -1, SYSUTCDATETIME())
GROUP BY u.Id, u.DisplayName, u.Email
ORDER BY TicketsCreated DESC, u.DisplayName ASC;

-- 3) Buscar tickets donde q aparezca en Title o Description
DECLARE @Q NVARCHAR(200) = N'login';

SELECT
    t.Id,
    t.Title,
    t.Description,
    t.Priority,
    t.Status,
    t.CreatedAt,
    u.DisplayName AS CreatedBy
FROM dbo.Ticket t
INNER JOIN dbo.[User] u ON u.Id = t.CreatedById
WHERE t.Title LIKE N'%' + @Q + N'%'
   OR t.Description LIKE N'%' + @Q + N'%'
ORDER BY t.CreatedAt DESC;

-- 4) Tickets atrasados: creados hace más de X días y no cerrados
DECLARE @Days INT = 7;

SELECT
    t.Id,
    t.Title,
    t.Status,
    t.CreatedAt,
    u.DisplayName AS CreatedBy
FROM dbo.Ticket t
INNER JOIN dbo.[User] u ON u.Id = t.CreatedById
WHERE t.CreatedAt < DATEADD(DAY, -@Days, SYSUTCDATETIME())
  AND t.Status <> 3
ORDER BY t.CreatedAt ASC;

/*
Performance básico:
1. Índice IX_Ticket_Status_Priority_CreatedAt:
   acelera listados filtrados por estado/prioridad y ordenados por fecha.
2. Índice IX_Comment_TicketId_CreatedAt:
   acelera la carga de comentarios por ticket y su orden cronológico.

Validación:
- revisar el plan de ejecución real
- medir logical reads con SET STATISTICS IO/TIME ON
- comparar antes/después con datos de volumen similar

Antipatrón a evitar:
- SELECT * en consultas de listado
- funciones sobre columnas filtradas en WHERE, porque rompen sargabilidad
*/
