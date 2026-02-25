--Tablas:

-- =========================
-- TABLA: AFP
-- =========================
CREATE TABLE AFP (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL UNIQUE,
    PorcentajeAporte DECIMAL(5,2) NOT NULL,
    Estado BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);


-- =========================
-- TABLA: Departamento
-- =========================
CREATE TABLE Departamento (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL UNIQUE,
    Descripcion VARCHAR(250),
    Estado BIT NOT NULL DEFAULT 1
);


-- =========================
-- TABLA: Cargo
-- =========================
CREATE TABLE Cargo (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL UNIQUE,
    Descripcion VARCHAR(250),
    NivelJerarquico INT NOT NULL,
    Estado BIT NOT NULL DEFAULT 1
);


-- =========================
-- TABLA: Rol
-- =========================
CREATE TABLE Rol (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL UNIQUE,
    Descripcion VARCHAR(200)
);


-- =========================
-- TABLA: Empleado
-- =========================
CREATE TABLE Empleado (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Dni VARCHAR(15) NOT NULL UNIQUE,
    Nombres VARCHAR(150) NOT NULL,
    Apellidos VARCHAR(150) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    FechaIngreso DATE NOT NULL,
    Sueldo DECIMAL(10,2) NOT NULL,
    DepartamentoId INT NOT NULL,
    AFPId INT NOT NULL,
    CargoId INT NOT NULL,
    Estado BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,

    CONSTRAINT FK_Empleado_Departamento 
        FOREIGN KEY (DepartamentoId) REFERENCES Departamento(Id),

    CONSTRAINT FK_Empleado_AFP 
        FOREIGN KEY (AFPId) REFERENCES AFP(Id),

    CONSTRAINT FK_Empleado_Cargo 
        FOREIGN KEY (CargoId) REFERENCES Cargo(Id)
);


-- =========================
-- TABLA: Usuario
-- =========================
CREATE TABLE Usuario (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    EmpleadoId INT  UNIQUE,
    RolId INT NOT NULL,
    Estado BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,

    CONSTRAINT FK_Usuario_Empleado
        FOREIGN KEY (EmpleadoId) REFERENCES Empleado(Id),

    CONSTRAINT FK_Usuario_Rol
        FOREIGN KEY (RolId) REFERENCES Rol(Id)
);
ALTER TABLE Usuario
ALTER COLUMN EmpleadoId INT NULL;

ALTER TABLE Usuario
ADD Correo VARCHAR(100) NOT NULL;


-- =========================
-- TABLA: Evaluacion
-- =========================
CREATE TABLE Evaluacion (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId INT NOT NULL,
    EvaluadorId INT NOT NULL,
    Puntaje DECIMAL(5,2) NOT NULL,
    Comentarios VARCHAR(500),
    FechaEvaluacion DATE NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Evaluacion_Empleado
        FOREIGN KEY (EmpleadoId) REFERENCES Empleado(Id),

    CONSTRAINT FK_Evaluacion_Evaluador
        FOREIGN KEY (EvaluadorId) REFERENCES Empleado(Id)
);


-- =========================
-- TABLA: HistorialLaboral
-- =========================
CREATE TABLE HistorialLaboral (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId INT NOT NULL,
    CargoId INT NOT NULL,
    DepartamentoId INT NOT NULL,
    FechaInicio DATE NOT NULL,
    FechaFin DATE NULL,

    CONSTRAINT FK_Historial_Empleado
        FOREIGN KEY (EmpleadoId) REFERENCES Empleado(Id),

    CONSTRAINT FK_Historial_Cargo
        FOREIGN KEY (CargoId) REFERENCES Cargo(Id),

    CONSTRAINT FK_Historial_Departamento
        FOREIGN KEY (DepartamentoId) REFERENCES Departamento(Id)
);




--INSERTS:

INSERT INTO AFP (Nombre, PorcentajeAporte, Estado)
VALUES 
('Integra', 10.00, 1),
('Prima', 10.00, 1),
('Habitat', 10.00, 1),
('Profuturo', 10.00, 1);

INSERT INTO Departamento (Nombre, Descripcion, Estado)
VALUES
('Recursos Humanos', 'Gestión del talento humano', 1),
('Finanzas', 'Gestión contable y financiera', 1),
('Sistemas', 'Desarrollo y soporte tecnológico', 1),
('Marketing', 'Estrategias comerciales y publicidad', 1),
('Operaciones', 'Gestión operativa de la empresa', 1);


INSERT INTO Cargo (Nombre, Descripcion, NivelJerarquico, Estado)
VALUES
('Practicante', 'Ejerce sus practicas bajo convenio de practicas', 4, 1),
('Analista', 'Analiza procesos y datos', 4, 1),
('Jefe de Área', 'Supervisa un departamento', 3, 1),
('Gerente', 'Gestiona múltiples áreas', 2, 1),
('Director', 'Máximo responsable del área', 1, 1);

INSERT INTO Rol (Nombre, Descripcion)
VALUES
('Administrador', 'Acceso total al sistema'),
('RRHH', 'Gestión de empleados y planilla'),
('Jefe', 'Supervisión de su equipo'),
('Empleado', 'Acceso básico al sistema');



--Stored Procedure:

USE DBEmpleados;
GO

-- Eliminar el SP si existe
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_RegistrarUsuario')
    DROP PROCEDURE sp_RegistrarUsuario;
GO

CREATE PROCEDURE sp_RegistrarUsuario
    @Username VARCHAR(100),
    @PasswordHash VARCHAR(255),
    @Correo VARCHAR(100),
    @Dni VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @EmpleadoId INT = NULL;
    DECLARE @RolId INT = 4; 
    DECLARE @Estado BIT = 1;
    DECLARE @FechaActual DATETIME = GETDATE();
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Validar que el correo electrónico no exista
        IF EXISTS (SELECT 1 FROM Usuario WHERE Correo = @Correo)
        BEGIN
            RAISERROR('El correo electrónico ya está registrado', 16, 1);
            RETURN;
        END
        
        -- Validar que el username no exista
        IF EXISTS (SELECT 1 FROM Usuario WHERE Username = @Username)
        BEGIN
            RAISERROR('El nombre de usuario ya está en uso', 16, 1);
            RETURN;
        END
        
        -- Buscar empleado por DNI
        SELECT @EmpleadoId = Id 
        FROM Empleado 
        WHERE Dni = @Dni AND Estado = 1;
        
        
        -- Si se encuentra un empleado, validar que no tenga ya un usuario
        IF @EmpleadoId IS NOT NULL AND EXISTS (SELECT 1 FROM Usuario WHERE EmpleadoId = @EmpleadoId)
        BEGIN
            RAISERROR('Este empleado ya tiene un usuario asignado', 16, 1);
            RETURN;
        END
        
        -- Validar que el rol existe 
        IF NOT EXISTS (SELECT 1 FROM Rol WHERE Id = @RolId)
        BEGIN
            RAISERROR('El rol especificado no existe', 16, 1);
            RETURN;
        END
        
        -- Insertar el nuevo usuario
        INSERT INTO Usuario (Username, PasswordHash, Correo, EmpleadoId, RolId, Estado, CreatedAt, UpdatedAt)
        VALUES (@Username, @PasswordHash, @Correo, @EmpleadoId, @RolId, @Estado, @FechaActual, @FechaActual);
        
        --  Obtener el ID del usuario insertado
        DECLARE @UsuarioId INT = SCOPE_IDENTITY();
        
        -- Retornar el usuario creado con sus relaciones
        SELECT 
            u.Id,
            u.Username,
            u.PasswordHash,
            u.Correo,
            u.EmpleadoId,
            u.RolId,
            u.Estado,
            u.CreatedAt,
            u.UpdatedAt,
            -- Datos del rol (siempre existe)
            r.Id AS Rol_Id,
            r.Nombre AS Rol_Nombre,
            r.Descripcion AS Rol_Descripcion,
            -- Datos del empleado (pueden ser NULL si no se encontró)
            e.Id AS Empleado_Id,
            e.Dni AS Empleado_Dni,
            e.Nombres AS Empleado_Nombres,
            e.Apellidos AS Empleado_Apellidos,
            e.FechaNacimiento AS Empleado_FechaNacimiento,
            e.FechaIngreso AS Empleado_FechaIngreso,
            e.Sueldo AS Empleado_Sueldo,
            e.DepartamentoId AS Empleado_DepartamentoId,
            e.AFPId AS Empleado_AFPId,
            e.CargoId AS Empleado_CargoId,
            e.Estado AS Empleado_Estado,
            e.CreatedAt AS Empleado_CreatedAt,
            e.UpdatedAt AS Empleado_UpdatedAt,
            -- Datos del departamento (pueden ser NULL)
            d.Id AS Departamento_Id,
            d.Nombre AS Departamento_Nombre,
            d.Descripcion AS Departamento_Descripcion,
            d.Estado AS Departamento_Estado,
            -- Datos del cargo (pueden ser NULL)
            c.Id AS Cargo_Id,
            c.Nombre AS Cargo_Nombre,
            c.Descripcion AS Cargo_Descripcion,
            c.Estado AS Cargo_Estado
        FROM Usuario u
        INNER JOIN Rol r ON u.RolId = r.Id
        LEFT JOIN Empleado e ON u.EmpleadoId = e.Id
        LEFT JOIN Departamento d ON e.DepartamentoId = d.Id
        LEFT JOIN Cargo c ON e.CargoId = c.Id
        WHERE u.Id = @UsuarioId;
        
        COMMIT TRANSACTION;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();
        
        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END;
GO


-----


USE DBEmpleados;
GO

-- Eliminar el SP si existe
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_CrearEmpleado')
    DROP PROCEDURE sp_CrearEmpleado;
GO

CREATE PROCEDURE sp_CrearEmpleado
    @Dni VARCHAR(15),
    @Nombres VARCHAR(100),
    @Apellidos VARCHAR(100),
    @FechaNacimiento DATE,
    @FechaIngreso DATE,
    @Sueldo DECIMAL(10,2),
    @NombreDepartamento VARCHAR(100),
    @NombreCargo VARCHAR(100),
    @NombreAFP VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @DepartamentoId INT;
    DECLARE @CargoId INT;
    DECLARE @AFPId INT;
    DECLARE @Estado BIT = 1;
    DECLARE @FechaActual DATETIME = GETDATE();
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- 1. Validar que el DNI no exista
        IF EXISTS (SELECT 1 FROM Empleado WHERE Dni = @Dni)
        BEGIN
            RAISERROR('Ya existe un empleado con este DNI', 16, 1);
            RETURN;
        END
        
        -- 2. Buscar el ID del Departamento por nombre
        SELECT @DepartamentoId = Id 
        FROM Departamento 
        WHERE Nombre = @NombreDepartamento AND Estado = 1;
        
        IF @DepartamentoId IS NULL
        BEGIN
            RAISERROR('No se encontró el departamento especificado o está inactivo', 16, 1);
            RETURN;
        END
        
        -- 3. Buscar el ID del Cargo por nombre
        SELECT @CargoId = Id 
        FROM Cargo 
        WHERE Nombre = @NombreCargo AND Estado = 1;
        
        IF @CargoId IS NULL
        BEGIN
            RAISERROR('No se encontró el cargo especificado o está inactivo', 16, 1);
            RETURN;
        END
        
        -- 4. Buscar el ID de la AFP por nombre
        SELECT @AFPId = Id 
        FROM AFP 
        WHERE Nombre = @NombreAFP AND Estado = 1;
        
        IF @AFPId IS NULL
        BEGIN
            RAISERROR('No se encontró la AFP especificada o está inactiva', 16, 1);
            RETURN;
        END
        
        -- 5. Validar que la fecha de nacimiento sea válida (mayor de 18 años)
        IF DATEDIFF(YEAR, @FechaNacimiento, GETDATE()) < 18
        BEGIN
            RAISERROR('El empleado debe tener al menos 18 años', 16, 1);
            RETURN;
        END
        
        -- 6. Validar que la fecha de ingreso no sea futura
        IF @FechaIngreso > GETDATE()
        BEGIN
            RAISERROR('La fecha de ingreso no puede ser futura', 16, 1);
            RETURN;
        END
        
        -- 7. Insertar el nuevo empleado
        INSERT INTO Empleado (
            Dni, 
            Nombres, 
            Apellidos, 
            FechaNacimiento, 
            FechaIngreso, 
            Sueldo, 
            DepartamentoId, 
            CargoId, 
            AFPId, 
            Estado, 
            CreatedAt, 
            UpdatedAt
        )
        VALUES (
            @Dni, 
            @Nombres, 
            @Apellidos, 
            @FechaNacimiento, 
            @FechaIngreso, 
            @Sueldo, 
            @DepartamentoId, 
            @CargoId, 
            @AFPId, 
            @Estado, 
            @FechaActual, 
            @FechaActual
        );
        
        -- 8. Obtener el ID del empleado insertado
        DECLARE @EmpleadoId INT = SCOPE_IDENTITY();
        
        -- 9. Retornar el empleado creado con sus relaciones
        SELECT 
            e.Id,
            e.Dni,
            e.Nombres,
            e.Apellidos,
            e.FechaNacimiento,
            e.FechaIngreso,
            e.Sueldo,
            e.DepartamentoId,
            e.CargoId,
            e.AFPId,
            e.Estado,
            e.CreatedAt,
            e.UpdatedAt,
            -- Datos del departamento
            d.Id AS Departamento_Id,
            d.Nombre AS Departamento_Nombre,
            d.Descripcion AS Departamento_Descripcion,
            d.Estado AS Departamento_Estado,
            -- Datos del cargo
            c.Id AS Cargo_Id,
            c.Nombre AS Cargo_Nombre,
            c.Descripcion AS Cargo_Descripcion,
            c.Estado AS Cargo_Estado,
            -- Datos de la AFP
            a.Id AS AFP_Id,
            a.Nombre AS AFP_Nombre,
            a.PorcentajeAporte AS AFP_PorcentajeAporte,
            a.Estado AS AFP_Estado
        FROM Empleado e
        INNER JOIN Departamento d ON e.DepartamentoId = d.Id
        INNER JOIN Cargo c ON e.CargoId = c.Id
        INNER JOIN AFP a ON e.AFPId = a.Id
        WHERE e.Id = @EmpleadoId;
        
        COMMIT TRANSACTION;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();
        
        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END;
GO




USE DBEmpleados;
GO

-- Eliminar el SP si existe
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_EliminarEmpleado')
    DROP PROCEDURE sp_EliminarEmpleado;
GO

CREATE PROCEDURE sp_EliminarEmpleado
    @EmpleadoId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- 1. Validar que el empleado exista
        IF NOT EXISTS (SELECT 1 FROM Empleado WHERE Id = @EmpleadoId)
        BEGIN
            RAISERROR('No se encontró el empleado con el ID especificado', 16, 1);
            RETURN;
        END
        
        -- 2. Verificar si el empleado tiene un usuario asociado
        DECLARE @UsuarioId INT;
        SELECT @UsuarioId = Id FROM Usuario WHERE EmpleadoId = @EmpleadoId;
        
        -- 3. Si tiene usuario asociado, eliminarlo primero
        IF @UsuarioId IS NOT NULL
        BEGIN
            DELETE FROM Usuario WHERE Id = @UsuarioId;
        END
        
        -- 4. Eliminar registros relacionados en HistorialLaboral si existen
        IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'HistorialLaboral')
        BEGIN
            DELETE FROM HistorialLaboral WHERE EmpleadoId = @EmpleadoId;
        END
        
        -- 5. Eliminar registros relacionados en Evaluacion si existen
        IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Evaluacion')
        BEGIN
            DELETE FROM Evaluacion WHERE EmpleadoId = @EmpleadoId;
        END
        
        -- 6. Eliminar el empleado
        DELETE FROM Empleado WHERE Id = @EmpleadoId;
        
        -- 7. Verificar que se eliminó
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('No se pudo eliminar el empleado', 16, 1);
            RETURN;
        END
        
        COMMIT TRANSACTION;
        
        -- Retornar éxito
        SELECT 1 AS Success, 'Empleado eliminado correctamente' AS Message;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();
        
        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END;
GO


USE DBEmpleados;
GO

-- Eliminar el SP si existe
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_ActualizarEmpleado')
    DROP PROCEDURE sp_ActualizarEmpleado;
GO

CREATE PROCEDURE sp_ActualizarEmpleado
    @EmpleadoId INT,
    @Dni VARCHAR(15) = NULL,
    @Nombres VARCHAR(100) = NULL,
    @Apellidos VARCHAR(100) = NULL,
    @FechaNacimiento DATE = NULL,
    @FechaIngreso DATE = NULL,
    @Sueldo DECIMAL(10,2) = NULL,
    @NombreDepartamento VARCHAR(100) = NULL,
    @NombreCargo VARCHAR(100) = NULL,
    @NombreAFP VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @DepartamentoId INT = NULL;
    DECLARE @CargoId INT = NULL;
    DECLARE @AFPId INT = NULL;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- 1. Validar que el empleado exista
        IF NOT EXISTS (SELECT 1 FROM Empleado WHERE Id = @EmpleadoId)
        BEGIN
            RAISERROR('No se encontró el empleado con el ID especificado', 16, 1);
            RETURN;
        END
        
        -- 2. Si se proporciona DNI, validar que no exista en otro empleado
        IF @Dni IS NOT NULL AND @Dni != ''
        BEGIN
            IF EXISTS (SELECT 1 FROM Empleado WHERE Dni = @Dni AND Id != @EmpleadoId)
            BEGIN
                RAISERROR('Ya existe otro empleado con este DNI', 16, 1);
                RETURN;
            END
        END
        
        -- 3. Si se proporciona nombre de departamento, buscar su ID
        IF @NombreDepartamento IS NOT NULL AND @NombreDepartamento != ''
        BEGIN
            SELECT @DepartamentoId = Id 
            FROM Departamento 
            WHERE Nombre = @NombreDepartamento AND Estado = 1;
            
            IF @DepartamentoId IS NULL
            BEGIN
                RAISERROR('No se encontró el departamento especificado o está inactivo', 16, 1);
                RETURN;
            END
        END
        
        -- 4. Si se proporciona nombre de cargo, buscar su ID
        IF @NombreCargo IS NOT NULL AND @NombreCargo != ''
        BEGIN
            SELECT @CargoId = Id 
            FROM Cargo 
            WHERE Nombre = @NombreCargo AND Estado = 1;
            
            IF @CargoId IS NULL
            BEGIN
                RAISERROR('No se encontró el cargo especificado o está inactivo', 16, 1);
                RETURN;
            END
        END
        
        -- 5. Si se proporciona nombre de AFP, buscar su ID
        IF @NombreAFP IS NOT NULL AND @NombreAFP != ''
        BEGIN
            SELECT @AFPId = Id 
            FROM AFP 
            WHERE Nombre = @NombreAFP AND Estado = 1;
            
            IF @AFPId IS NULL
            BEGIN
                RAISERROR('No se encontró la AFP especificada o está inactiva', 16, 1);
                RETURN;
            END
        END
        
        -- 6. Si se proporciona fecha de nacimiento, validar edad (18 años)
        IF @FechaNacimiento IS NOT NULL
        BEGIN
            IF DATEDIFF(YEAR, @FechaNacimiento, GETDATE()) < 18
            BEGIN
                RAISERROR('El empleado debe tener al menos 18 años', 16, 1);
                RETURN;
            END
        END
        
        -- 7. Si se proporciona fecha de ingreso, validar que no sea futura
        IF @FechaIngreso IS NOT NULL
        BEGIN
            IF @FechaIngreso > GETDATE()
            BEGIN
                RAISERROR('La fecha de ingreso no puede ser futura', 16, 1);
                RETURN;
            END
        END
        
        -- 8. Actualizar solo los campos que no sean NULL
        UPDATE Empleado
        SET 
            Dni = COALESCE(@Dni, Dni),
            Nombres = COALESCE(@Nombres, Nombres),
            Apellidos = COALESCE(@Apellidos, Apellidos),
            FechaNacimiento = COALESCE(@FechaNacimiento, FechaNacimiento),
            FechaIngreso = COALESCE(@FechaIngreso, FechaIngreso),
            Sueldo = COALESCE(@Sueldo, Sueldo),
            DepartamentoId = COALESCE(@DepartamentoId, DepartamentoId),
            CargoId = COALESCE(@CargoId, CargoId),
            AFPId = COALESCE(@AFPId, AFPId),
            UpdatedAt = GETDATE()
        WHERE Id = @EmpleadoId;
        
        -- 9. Verificar que se actualizó
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('No se pudo actualizar el empleado', 16, 1);
            RETURN;
        END
        
        -- 10. Retornar el empleado actualizado con sus relaciones
        SELECT 
            e.Id,
            e.Dni,
            e.Nombres,
            e.Apellidos,
            e.FechaNacimiento,
            e.FechaIngreso,
            e.Sueldo,
            e.DepartamentoId,
            e.CargoId,
            e.AFPId,
            e.Estado,
            e.CreatedAt,
            e.UpdatedAt,
            -- Datos del departamento
            d.Id AS Departamento_Id,
            d.Nombre AS Departamento_Nombre,
            d.Descripcion AS Departamento_Descripcion,
            d.Estado AS Departamento_Estado,
            -- Datos del cargo
            c.Id AS Cargo_Id,
            c.Nombre AS Cargo_Nombre,
            c.Descripcion AS Cargo_Descripcion,
            c.Estado AS Cargo_Estado,
            -- Datos de la AFP
            a.Id AS AFP_Id,
            a.Nombre AS AFP_Nombre,
            a.PorcentajeAporte AS AFP_PorcentajeAporte,
            a.Estado AS AFP_Estado
        FROM Empleado e
        INNER JOIN Departamento d ON e.DepartamentoId = d.Id
        INNER JOIN Cargo c ON e.CargoId = c.Id
        LEFT JOIN AFP a ON e.AFPId = a.Id
        WHERE e.Id = @EmpleadoId;
        
        COMMIT TRANSACTION;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();
        
        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END;
GO
