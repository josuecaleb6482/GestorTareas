------------------------------------------------------------
-- 1) TABLA DE ESTADOS
------------------------------------------------------------
CREATE TABLE Estados (
    EstadoId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
	Activo BIT NOT NULL DEFAULT 1
);


INSERT INTO Estados (EstadoId, Nombre) VALUES
('00000000-0000-0000-0000-000000000001', 'Pendiente'),
('00000000-0000-0000-0000-000000000002', 'En progreso'),
('00000000-0000-0000-0000-000000000003', 'Completada');

------------------------------------------------------------
-- 2) TABLA PRINCIPAL (TAREAS)
-- Con GUID secuencial, concurrencia y borrado lógico
------------------------------------------------------------
CREATE TABLE Tareas (
    TareaId UNIQUEIDENTIFIER NOT NULL 
        DEFAULT NEWSEQUENTIALID()
        PRIMARY KEY,
    Titulo VARCHAR(150) NOT NULL,
    Descripcion VARCHAR(500) NULL,
    EstadoId UNIQUEIDENTIFIER NOT NULL,
    Activo BIT NOT NULL DEFAULT 1,                   
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    FechaActualizacion DATETIME2 NULL,
    RowVersion ROWVERSION NOT NULL,           

    CONSTRAINT FK_Tareas_Estados FOREIGN KEY (EstadoId)
        REFERENCES Estados (EstadoId)
);

------------------------------------------------------------
-- 3) TABLA DE AUDITORÍA / HISTÓRICO
------------------------------------------------------------
CREATE TABLE TareasHistorico (
    HistoricoId UNIQUEIDENTIFIER NOT NULL 
        DEFAULT NEWSEQUENTIALID()
        PRIMARY KEY,
    TareaId UNIQUEIDENTIFIER NOT NULL,
    Titulo VARCHAR(150) NOT NULL,
    Descripcion VARCHAR(500) NULL,
    EstadoId UNIQUEIDENTIFIER NOT NULL,
    Activo BIT NOT NULL,
    FechaCreacion DATETIME2 NOT NULL,
    FechaActualizacion DATETIME2 NULL,
    FechaRegistro DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    Usuario VARCHAR(100) NULL
);

------------------------------------------------------------
-- 4) SP: LISTAR TAREAS (solo activas)
------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_Tareas_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        TareaId,
        Titulo,
        Descripcion,
        EstadoId,
        FechaCreacion,
        FechaActualizacion,
        RowVersion
    FROM Tareas
    WHERE Activo = 1
    ORDER BY TareaId;
END;


------------------------------------------------------------
-- 5) SP: CREAR TAREA
------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_Tareas_Crear
    @TareaId UNIQUEIDENTIFIER,
    @Titulo VARCHAR(150),
    @Descripcion VARCHAR(500),
    @EstadoId UNIQUEIDENTIFIER,
    @Usuario VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Tareas (TareaId, Titulo, Descripcion, EstadoId)
    VALUES (@TareaId, @Titulo, @Descripcion, @EstadoId);

    INSERT INTO TareasHistorico (TareaId, Titulo, Descripcion, EstadoId, Activo, FechaCreacion, Usuario)
    SELECT TareaId, Titulo, Descripcion, EstadoId, Activo, FechaCreacion, @Usuario
    FROM Tareas
    WHERE TareaId = @TareaId;
END;


------------------------------------------------------------
-- 6) SP: ACTUALIZAR ESTADO 
------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_Tareas_ActualizarEstado
    @TareaId UNIQUEIDENTIFIER,
    @EstadoId UNIQUEIDENTIFIER,
    @RowVersion ROWVERSION,
    @Usuario VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO TareasHistorico (TareaId, Titulo, Descripcion, EstadoId, Activo, FechaCreacion, FechaActualizacion, Usuario)
    SELECT TareaId, Titulo, Descripcion, EstadoId, Activo, FechaCreacion, FechaActualizacion, @Usuario
    FROM Tareas
    WHERE TareaId = @TareaId;

    UPDATE Tareas
    SET EstadoId = @EstadoId,
        FechaActualizacion = SYSDATETIME()
    WHERE TareaId = @TareaId
      AND RowVersion = @RowVersion;

    IF @@ROWCOUNT = 0
        RAISERROR('La tarea fue modificada por otro proceso.', 16, 1);
END;


------------------------------------------------------------
-- 7) SP: ELIMINAR TAREA
------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_Tareas_Eliminar
    @TareaId UNIQUEIDENTIFIER,
    @Usuario VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO TareasHistorico (TareaId, Titulo, Descripcion, EstadoId, Activo, FechaCreacion, FechaActualizacion, Usuario)
    SELECT TareaId, Titulo, Descripcion, EstadoId, Activo, FechaCreacion, FechaActualizacion, @Usuario
    FROM Tareas
    WHERE TareaId = @TareaId;

    UPDATE Tareas
    SET Activo = 0,
        FechaActualizacion = SYSDATETIME()
    WHERE TareaId = @TareaId;
END;


------------------------------------------------------------
-- 8) SP: Listar Historico
------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_Tareas_Historico
    @TareaId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        HistoricoId,
        TareaId,
        Titulo,
        Descripcion,
        EstadoId,
        Activo,
        FechaCreacion,
        FechaActualizacion,
        FechaRegistro,
        Usuario
    FROM TareasHistorico
    WHERE TareaId = @TareaId
    ORDER BY FechaRegistro DESC;
END;

------------------------------------------------------------
-- 9) SP: Listar Estados
------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_Estados_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT EstadoId, Nombre
    FROM Estados
    WHERE Activo = 1
    ORDER BY Nombre;
END;

------------------------------------------------------------
-- 10) SP: Validar Existe Tarea
------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_Tareas_ExisteActiva
    @TareaId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(
        CASE 
            WHEN EXISTS(
                SELECT 1 
                FROM Tareas 
                WHERE TareaId = @TareaId 
                  AND Activo = 1
            ) 
            THEN 1 ELSE 0 
        END 
    AS BIT) AS Existe;
END;
