Imports System.Data.SqlClient

Public Class DatabaseHelper
        Private connectionString As String = ConfigurationManager.ConnectionStrings("UsuariosDBConnectionString").ConnectionString

        Public Sub New()
            EnsureErrorLogTableExists() ' Asegúrate de que la tabla exista al crear una instancia.
        End Sub

        ' Método para obtener la conexión
        Public Function GetConnection() As SqlConnection
            Dim conn As New SqlConnection(connectionString)
            Try
                conn.Open()
            Catch ex As SqlException
                Throw New Exception("Error al abrir la conexión a la base de datos: " & ex.Message)
            End Try
            Return conn
        End Function

        ' Método para ejecutar un comando SQL (INSERT, UPDATE, DELETE)
        Public Sub ExecuteNonQuery(query As String, Optional parameters As List(Of SqlParameter) = Nothing)
            Using conn As SqlConnection = GetConnection()
                Using cmd As New SqlCommand(query, conn)
                    If parameters IsNot Nothing Then
                        cmd.Parameters.AddRange(parameters.ToArray())
                    End If
                    Try
                        cmd.ExecuteNonQuery()
                    Catch ex As Exception
                        LogError(ex, query) ' Registrar el error en caso de excepción
                        Throw New Exception("Error al ejecutar el comando: " & ex.Message)
                    End Try
                End Using
            End Using
        End Sub

        ' Método para ejecutar una consulta SQL y devolver un DataTable
        Public Function ExecuteQuery(query As String, Optional parameters As List(Of SqlParameter) = Nothing) As DataTable
            Dim dt As New DataTable()
            Using conn As SqlConnection = GetConnection()
                Using cmd As New SqlCommand(query, conn)
                    If parameters IsNot Nothing Then
                        cmd.Parameters.AddRange(parameters.ToArray())
                    End If
                    Try
                        Using adapter As New SqlDataAdapter(cmd)
                            adapter.Fill(dt)
                        End Using
                    Catch ex As Exception
                        LogError(ex, query) ' Registrar el error en caso de excepción
                        Throw New Exception("Error al ejecutar la consulta: " & ex.Message)
                    End Try
                End Using
            End Using
            Return dt
        End Function

        ' Método para asegurar que la tabla ErrorLog existe
        Private Sub EnsureErrorLogTableExists()
            Dim query As String = "
            IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ErrorLog')
            BEGIN
                CREATE TABLE ErrorLog (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    ErrorMessage NVARCHAR(4000),
                    ErrorSeverity INT,
                    ErrorState INT,
                    ErrorProcedure NVARCHAR(200),
                    ErrorLine INT,
                    ErrorDateTime DATETIME DEFAULT GETDATE()
                )
            END"

            ExecuteNonQuery(query)
        End Sub

        ' Método para registrar errores en una tabla de auditoría.
        Private Sub LogError(ex As Exception, Optional query As String = "")
            Dim errorMessage As String = ex.Message.Replace("'", "''") ' Escapar comillas simples.
            Dim severity As Integer = 16 ' Puedes ajustar según el tipo de error.
            Dim state As Integer = 1     ' Estado del error.
            Dim procedureName As String = If(ex.TargetSite IsNot Nothing, ex.TargetSite.Name, DBNull.Value)
            Dim lineNumber As Integer = If(ex.StackTrace IsNot Nothing AndAlso ex.StackTrace.Contains(":line "), Integer.Parse(ex.StackTrace.Split(":line ").Last().Split(" "c)(0)), 0)

            Dim logQuery As String = "
            INSERT INTO ErrorLog (ErrorMessage, ErrorSeverity, ErrorState, ErrorProcedure, ErrorLine, ErrorDateTime) 
            VALUES (@ErrorMessage, @ErrorSeverity, @ErrorState, @ErrorProcedure, @ErrorLine, GETDATE())"

            Dim parameters As New List(Of SqlParameter) From {
                New SqlParameter("@ErrorMessage", errorMessage),
                New SqlParameter("@ErrorSeverity", severity),
                New SqlParameter("@ErrorState", state),
                New SqlParameter("@ErrorProcedure", procedureName),
                New SqlParameter("@ErrorLine", lineNumber)
            }

            ExecuteNonQuery(logQuery, parameters) ' Llamar a ExecuteNonQuery para registrar el error.
        End Sub

    ' Paciente
    Public Function ValidarPaciente(email As String, Contrasena As String) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM Paciente WHERE Email = @Email AND Contrasena = @Contrasena"
        Dim parameters As New List(Of SqlParameter) From {
            New SqlParameter("@Email", email),
            New SqlParameter("@Contrasena", Contrasena)
        }
        Dim dt As DataTable = ExecuteQuery(query, parameters)
        If dt.Rows.Count > 0 AndAlso Convert.ToInt32(dt.Rows(0)(0)) > 0 Then
            Return True
        End If
        Return False
    End Function

    ' administrador
    Public Function ValidarAdministrador(email As String, Contrasena As String) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM Administrador WHERE Email = @Email AND Contrasena = @Contrasena"
        Dim parameters As New List(Of SqlParameter) From {
            New SqlParameter("@Email", email),
            New SqlParameter("@Contrasena", Contrasena)
        }
        Dim dt As DataTable = ExecuteQuery(query, parameters)
        If dt.Rows.Count > 0 AndAlso Convert.ToInt32(dt.Rows(0)(0)) > 0 Then
            Return True
        End If
        Return False
    End Function

    Public Function ObtenerCitasPaciente(email As String) As DataTable
        Dim query As String = "SELECT Cita.Id, Doctor.Nombre AS NombreDoctor, Doctor.Especialidad, Cita.FechaHora, Cita.Motivo
                           FROM Cita
                           INNER JOIN Paciente ON Cita.IdPaciente = Paciente.Id
                           INNER JOIN Doctor ON Cita.IdDoctor = Doctor.Id
                           WHERE Paciente.Email = @Email"
        Dim parameters As New List(Of SqlParameter) From {
        New SqlParameter("@Email", email)
    }
        Return ExecuteQuery(query, parameters)
    End Function

    ' Obtener horarios disponibles
    Public Function ObtenerHorariosDisponibles() As DataTable
        Dim query As String = "SELECT Horario.Id, Doctor.Nombre AS Doctor, Horario.FechaHora
                               FROM Horario
                               INNER JOIN Doctor ON Horario.IdDoctor = Doctor.Id
                               WHERE Horario.Disponible = 1"
        Return ExecuteQuery(query)
    End Function

    Public Function ReservarCita(emailPaciente As String, idHorario As Integer, motivo As String) As Boolean
        ' Obtener IdPaciente
        Dim queryPaciente As String = "SELECT Id FROM Paciente WHERE Email = @Email"
        Dim parametersPaciente As New List(Of SqlParameter) From {
            New SqlParameter("@Email", emailPaciente)
        }
        Dim dtPaciente As DataTable = ExecuteQuery(queryPaciente, parametersPaciente)
        If dtPaciente.Rows.Count = 0 Then Return False
        Dim idPaciente As Integer = Convert.ToInt32(dtPaciente.Rows(0)("Id"))

        ' Obtener IdDoctor
        Dim queryHorario As String = "SELECT IdDoctor, FechaHora FROM Horario WHERE Id = @Id"
        Dim parametersHorario As New List(Of SqlParameter) From {
            New SqlParameter("@Id", idHorario)
        }
        Dim dtHorario As DataTable = ExecuteQuery(queryHorario, parametersHorario)
        If dtHorario.Rows.Count = 0 Then Return False
        Dim idDoctor As Integer = Convert.ToInt32(dtHorario.Rows(0)("IdDoctor"))
        Dim fechaHora As DateTime = Convert.ToDateTime(dtHorario.Rows(0)("FechaHora"))

        ' Insertar la cita
        Dim queryCita As String = "INSERT INTO Cita (IdPaciente, IdDoctor, FechaHora, Motivo) VALUES (@IdPaciente, @IdDoctor, @FechaHora, @Motivo)"
        Dim parametersCita As New List(Of SqlParameter) From {
            New SqlParameter("@IdPaciente", idPaciente),
            New SqlParameter("@IdDoctor", idDoctor),
            New SqlParameter("@FechaHora", fechaHora),
            New SqlParameter("@Motivo", motivo)
        }
        ExecuteNonQuery(queryCita, parametersCita)

        ' Marcar el horario 
        Dim queryUpdateHorario As String = "UPDATE Horario SET Disponible = 0 WHERE Id = @Id"
        Dim parametersUpdateHorario As New List(Of SqlParameter) From {
            New SqlParameter("@Id", idHorario)
        }
        ExecuteNonQuery(queryUpdateHorario, parametersUpdateHorario)

        Return True
    End Function

    Public Function ObtenerHorariosDisponiblesPorEspecialidad(especialidad As String) As DataTable
        Dim query As String = "SELECT Horario.Id, Doctor.Nombre AS Doctor, Doctor.Especialidad, Horario.FechaHora
                           FROM Horario
                           INNER JOIN Doctor ON Horario.IdDoctor = Doctor.Id
                           WHERE Horario.Disponible = 1 AND Doctor.Especialidad = @Especialidad"
        Dim parameters As New List(Of SqlParameter) From {
            New SqlParameter("@Especialidad", especialidad)
        }
        Return ExecuteQuery(query, parameters)
    End Function
End Class

