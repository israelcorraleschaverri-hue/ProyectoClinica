Imports System.Data.SqlClient
Imports ProyectoClinica.Models

Public Class Administrador
    Inherits System.Web.UI.Page

    Private db As New DatabaseHelper()

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarPacientes()
            CargarDoctores()
            CargarHorarios()
            CargarCitas()
        End If
    End Sub

    Private Sub CargarPacientes()
        Dim dt = db.ExecuteQuery("SELECT Id, Nombre, Apellido, FechaNacimiento, Email, Telefono FROM Paciente")
        GridViewPacientes.DataSource = dt
        GridViewPacientes.DataBind()
    End Sub

    Protected Sub GridViewPacientes_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim id = Convert.ToInt32(GridViewPacientes.DataKeys(e.RowIndex).Value)
        db.ExecuteNonQuery("DELETE FROM Paciente WHERE Id = @Id", New List(Of SqlParameter) From {New SqlParameter("@Id", id)})
        CargarPacientes()
    End Sub

    Protected Sub GridViewPacientes_RowEditing(sender As Object, e As GridViewEditEventArgs)
        GridViewPacientes.EditIndex = e.NewEditIndex
        CargarPacientes()
    End Sub

    Protected Sub GridViewPacientes_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        GridViewPacientes.EditIndex = -1
        CargarPacientes()
    End Sub

    Protected Sub GridViewPacientes_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim id = Convert.ToInt32(GridViewPacientes.DataKeys(e.RowIndex).Value)
        Dim row = GridViewPacientes.Rows(e.RowIndex)
        Dim nombre = CType(row.Cells(1).Controls(0), TextBox).Text
        Dim apellido = CType(row.Cells(2).Controls(0), TextBox).Text
        Dim fechaNacimiento = CType(row.Cells(3).Controls(0), TextBox).Text
        Dim email = CType(row.Cells(4).Controls(0), TextBox).Text
        Dim telefono = CType(row.Cells(5).Controls(0), TextBox).Text
        db.ExecuteNonQuery("UPDATE Paciente SET Nombre=@Nombre, Apellido=@Apellido, FechaNacimiento=@FechaNacimiento, Email=@Email, Telefono=@Telefono WHERE Id=@Id",
            New List(Of SqlParameter) From {
                New SqlParameter("@Nombre", nombre),
                New SqlParameter("@Apellido", apellido),
                New SqlParameter("@FechaNacimiento", fechaNacimiento),
                New SqlParameter("@Email", email),
                New SqlParameter("@Telefono", telefono),
                New SqlParameter("@Id", id)
            })
        GridViewPacientes.EditIndex = -1
        CargarPacientes()
    End Sub

    Protected Sub btnAgregarPaciente_Click(sender As Object, e As EventArgs)
        Dim nombre = txtNombrePaciente.Text.Trim()
        Dim apellido = txtApellidoPaciente.Text.Trim()
        Dim fechaNacimientoStr = txtFechaNacimientoPaciente.Text.Trim()
        Dim email = txtEmailPaciente.Text.Trim()
        Dim telefono = txtTelefonoPaciente.Text.Trim()
        Dim contrasena = txtContrasenaPaciente.Text.Trim()

        Dim fechaNacimiento As DateTime
        If nombre = "" Or apellido = "" Or fechaNacimientoStr = "" Or email = "" Or contrasena = "" Then
            lblMensaje.Text = "Todos los campos son obligatorios."
            Return
        End If
        If Not DateTime.TryParse(fechaNacimientoStr, fechaNacimiento) Then
            lblMensaje.Text = "Todos los campos son obligatorios."
            Return
        End If

        If ViewState("PacienteEditId") IsNot Nothing Then
            Dim id = Convert.ToInt32(ViewState("PacienteEditId"))
            db.ExecuteNonQuery("UPDATE Paciente SET Nombre=@Nombre, Apellido=@Apellido, FechaNacimiento=@FechaNacimiento, Email=@Email, Telefono=@Telefono, Contrasena=@Contrasena WHERE Id=@Id",
                New List(Of SqlParameter) From {
                    New SqlParameter("@Nombre", nombre),
                    New SqlParameter("@Apellido", apellido),
                    New SqlParameter("@FechaNacimiento", fechaNacimiento),
                    New SqlParameter("@Email", email),
                    New SqlParameter("@Telefono", telefono),
                    New SqlParameter("@Contrasena", contrasena),
                    New SqlParameter("@Id", id)
                })
            lblMensaje.Text = "Paciente actualizado correctamente."
            ViewState("PacienteEditId") = Nothing
            btnAgregarPaciente.Text = "Agregar Paciente"
        Else
            db.ExecuteNonQuery("INSERT INTO Paciente (Nombre, Apellido, FechaNacimiento, Email, Telefono, Contrasena) VALUES (@Nombre, @Apellido, @FechaNacimiento, @Email, @Telefono, @Contrasena)",
                New List(Of SqlParameter) From {
                    New SqlParameter("@Nombre", nombre),
                    New SqlParameter("@Apellido", apellido),
                    New SqlParameter("@FechaNacimiento", fechaNacimiento),
                    New SqlParameter("@Email", email),
                    New SqlParameter("@Telefono", telefono),
                    New SqlParameter("@Contrasena", contrasena)
                })
            lblMensaje.Text = "Paciente agregado correctamente."
        End If

        txtNombrePaciente.Text = ""
        txtApellidoPaciente.Text = ""
        txtFechaNacimientoPaciente.Text = ""
        txtEmailPaciente.Text = ""
        txtTelefonoPaciente.Text = ""
        txtContrasenaPaciente.Text = ""
        CargarPacientes()
    End Sub

    Protected Sub GridViewPacientes_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "EditarPaciente" Then
            Dim id As Integer = Convert.ToInt32(e.CommandArgument)
            Dim dt = db.ExecuteQuery("SELECT * FROM Paciente WHERE Id = @Id", New List(Of SqlParameter) From {New SqlParameter("@Id", id)})
            If dt.Rows.Count > 0 Then
                txtNombrePaciente.Text = dt.Rows(0)("Nombre").ToString()
                txtApellidoPaciente.Text = dt.Rows(0)("Apellido").ToString()
                txtFechaNacimientoPaciente.Text = Convert.ToDateTime(dt.Rows(0)("FechaNacimiento")).ToString("yyyy-MM-dd")
                txtEmailPaciente.Text = dt.Rows(0)("Email").ToString()
                txtTelefonoPaciente.Text = dt.Rows(0)("Telefono").ToString()
                txtContrasenaPaciente.Text = dt.Rows(0)("Contrasena").ToString()
                ViewState("PacienteEditId") = id
                btnAgregarPaciente.Text = "Actualizar Paciente"
            End If
        End If
    End Sub

    Private Sub CargarDoctores()
        Dim dt = db.ExecuteQuery("SELECT Id, Nombre, Apellido, Especialidad, Email, Telefono FROM Doctor")
        GridViewDoctores.DataSource = dt
        GridViewDoctores.DataBind()
    End Sub

    Protected Sub GridViewDoctores_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim id = Convert.ToInt32(GridViewDoctores.DataKeys(e.RowIndex).Value)
        db.ExecuteNonQuery("DELETE FROM Doctor WHERE Id = @Id", New List(Of SqlParameter) From {New SqlParameter("@Id", id)})
        CargarDoctores()
    End Sub

    Protected Sub GridViewDoctores_RowEditing(sender As Object, e As GridViewEditEventArgs)
        GridViewDoctores.EditIndex = e.NewEditIndex
        CargarDoctores()
    End Sub

    Protected Sub GridViewDoctores_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        GridViewDoctores.EditIndex = -1
        CargarDoctores()
    End Sub

    Protected Sub GridViewDoctores_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim id = Convert.ToInt32(GridViewDoctores.DataKeys(e.RowIndex).Value)
        Dim row = GridViewDoctores.Rows(e.RowIndex)
        Dim nombre = CType(row.Cells(1).Controls(0), TextBox).Text
        Dim apellido = CType(row.Cells(2).Controls(0), TextBox).Text
        Dim especialidad = CType(row.Cells(3).Controls(0), TextBox).Text
        Dim email = CType(row.Cells(4).Controls(0), TextBox).Text
        Dim telefono = CType(row.Cells(5).Controls(0), TextBox).Text
        db.ExecuteNonQuery("UPDATE Doctor SET Nombre=@Nombre, Apellido=@Apellido, Especialidad=@Especialidad, Email=@Email, Telefono=@Telefono WHERE Id=@Id",
            New List(Of SqlParameter) From {
                New SqlParameter("@Nombre", nombre),
                New SqlParameter("@Apellido", apellido),
                New SqlParameter("@Especialidad", especialidad),
                New SqlParameter("@Email", email),
                New SqlParameter("@Telefono", telefono),
                New SqlParameter("@Id", id)
            })
        GridViewDoctores.EditIndex = -1
        CargarDoctores()
    End Sub

    Protected Sub btnAgregarDoctor_Click(sender As Object, e As EventArgs)
        Dim nombre = txtNombreDoctor.Text.Trim()
        Dim apellido = txtApellidoDoctor.Text.Trim()
        Dim especialidad = txtEspecialidadDoctor.Text.Trim()
        Dim email = txtEmailDoctor.Text.Trim()
        Dim telefono = txtTelefonoDoctor.Text.Trim()

        If nombre = "" Or apellido = "" Or especialidad = "" Or email = "" Then
            lblMensaje.Text = "Todos los campos son obligatorios."
            Return
        End If

        If ViewState("DoctorEditId") IsNot Nothing Then
            Dim id = Convert.ToInt32(ViewState("DoctorEditId"))
            db.ExecuteNonQuery("UPDATE Doctor SET Nombre=@Nombre, Apellido=@Apellido, Especialidad=@Especialidad, Email=@Email, Telefono=@Telefono WHERE Id=@Id",
                New List(Of SqlParameter) From {
                    New SqlParameter("@Nombre", nombre),
                    New SqlParameter("@Apellido", apellido),
                    New SqlParameter("@Especialidad", especialidad),
                    New SqlParameter("@Email", email),
                    New SqlParameter("@Telefono", telefono),
                    New SqlParameter("@Id", id)
                })
            lblMensaje.Text = "Doctor actualizado correctamente."
            ViewState("DoctorEditId") = Nothing
            btnAgregarDoctor.Text = "Agregar Doctor"
        Else
            db.ExecuteNonQuery("INSERT INTO Doctor (Nombre, Apellido, Especialidad, Email, Telefono) VALUES (@Nombre, @Apellido, @Especialidad, @Email, @Telefono)",
                New List(Of SqlParameter) From {
                    New SqlParameter("@Nombre", nombre),
                    New SqlParameter("@Apellido", apellido),
                    New SqlParameter("@Especialidad", especialidad),
                    New SqlParameter("@Email", email),
                    New SqlParameter("@Telefono", telefono)
                })
            lblMensaje.Text = "Doctor agregado correctamente."
        End If

        txtNombreDoctor.Text = ""
        txtApellidoDoctor.Text = ""
        txtEspecialidadDoctor.Text = ""
        txtEmailDoctor.Text = ""
        txtTelefonoDoctor.Text = ""
        CargarDoctores()
    End Sub

    Protected Sub GridViewDoctores_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "EditarDoctor" Then
            Dim id As Integer = Convert.ToInt32(e.CommandArgument)
            Dim dt = db.ExecuteQuery("SELECT * FROM Doctor WHERE Id = @Id", New List(Of SqlParameter) From {New SqlParameter("@Id", id)})
            If dt.Rows.Count > 0 Then
                txtNombreDoctor.Text = dt.Rows(0)("Nombre").ToString()
                txtApellidoDoctor.Text = dt.Rows(0)("Apellido").ToString()
                txtEspecialidadDoctor.Text = dt.Rows(0)("Especialidad").ToString()
                txtEmailDoctor.Text = dt.Rows(0)("Email").ToString()
                txtTelefonoDoctor.Text = dt.Rows(0)("Telefono").ToString()
                ViewState("DoctorEditId") = id
                btnAgregarDoctor.Text = "Actualizar Doctor"
            End If
        End If
    End Sub

    Private Sub CargarHorarios()
        Dim dt = db.ExecuteQuery("SELECT Id, IdDoctor, FechaHora, Disponible FROM Horario")
        GridViewHorarios.DataSource = dt
        GridViewHorarios.DataBind()
    End Sub

    Protected Sub GridViewHorarios_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim id = Convert.ToInt32(GridViewHorarios.DataKeys(e.RowIndex).Value)
        db.ExecuteNonQuery("DELETE FROM Horario WHERE Id = @Id", New List(Of SqlParameter) From {New SqlParameter("@Id", id)})
        CargarHorarios()
    End Sub

    Protected Sub GridViewHorarios_RowEditing(sender As Object, e As GridViewEditEventArgs)
        GridViewHorarios.EditIndex = e.NewEditIndex
        CargarHorarios()
    End Sub

    Protected Sub GridViewHorarios_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        GridViewHorarios.EditIndex = -1
        CargarHorarios()
    End Sub

    Protected Sub GridViewHorarios_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim id = Convert.ToInt32(GridViewHorarios.DataKeys(e.RowIndex).Value)
        Dim row = GridViewHorarios.Rows(e.RowIndex)
        Dim idDoctor = CType(row.Cells(1).Controls(0), TextBox).Text
        Dim fechaHora = CType(row.Cells(2).Controls(0), TextBox).Text
        Dim disponible = CType(row.Cells(3).Controls(0), TextBox).Text
        db.ExecuteNonQuery("UPDATE Horario SET IdDoctor=@IdDoctor, FechaHora=@FechaHora, Disponible=@Disponible WHERE Id=@Id",
            New List(Of SqlParameter) From {
                New SqlParameter("@IdDoctor", idDoctor),
                New SqlParameter("@FechaHora", fechaHora),
                New SqlParameter("@Disponible", disponible),
                New SqlParameter("@Id", id)
            })
        GridViewHorarios.EditIndex = -1
        CargarHorarios()
    End Sub

    Protected Sub btnAgregarHorario_Click(sender As Object, e As EventArgs)
        Dim idDoctor = txtIdDoctorHorario.Text.Trim()
        Dim fechaHora = txtFechaHoraHorario.Text.Trim()
        Dim disponible = ddlDisponibleHorario.SelectedValue

        If idDoctor = "" Or fechaHora = "" Then
            lblMensaje.Text = "Todos los campos son obligatorios."
            Return
        End If

        If ViewState("HorarioEditId") IsNot Nothing Then
            Dim id = Convert.ToInt32(ViewState("HorarioEditId"))
            db.ExecuteNonQuery("UPDATE Horario SET IdDoctor=@IdDoctor, FechaHora=@FechaHora, Disponible=@Disponible WHERE Id=@Id",
                New List(Of SqlParameter) From {
                    New SqlParameter("@IdDoctor", idDoctor),
                    New SqlParameter("@FechaHora", fechaHora),
                    New SqlParameter("@Disponible", disponible),
                    New SqlParameter("@Id", id)
                })
            lblMensaje.Text = "Horario actualizado correctamente."
            ViewState("HorarioEditId") = Nothing
            btnAgregarHorario.Text = "Agregar Horario"
        Else
            db.ExecuteNonQuery("INSERT INTO Horario (IdDoctor, FechaHora, Disponible) VALUES (@IdDoctor, @FechaHora, @Disponible)",
                New List(Of SqlParameter) From {
                    New SqlParameter("@IdDoctor", idDoctor),
                    New SqlParameter("@FechaHora", fechaHora),
                    New SqlParameter("@Disponible", disponible)
                })
            lblMensaje.Text = "Horario agregado correctamente."
        End If

        txtIdDoctorHorario.Text = ""
        txtFechaHoraHorario.Text = ""
        ddlDisponibleHorario.SelectedIndex = 0
        CargarHorarios()
    End Sub

    Protected Sub GridViewHorarios_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "EditarHorario" Then
            Dim id As Integer = Convert.ToInt32(e.CommandArgument)
            Dim dt = db.ExecuteQuery("SELECT * FROM Horario WHERE Id = @Id", New List(Of SqlParameter) From {New SqlParameter("@Id", id)})
            If dt.Rows.Count > 0 Then
                txtIdDoctorHorario.Text = dt.Rows(0)("IdDoctor").ToString()
                txtFechaHoraHorario.Text = Convert.ToDateTime(dt.Rows(0)("FechaHora")).ToString("yyyy-MM-dd HH:mm")
                ddlDisponibleHorario.SelectedValue = If(Convert.ToBoolean(dt.Rows(0)("Disponible")), "1", "0")
                ViewState("HorarioEditId") = id
                btnAgregarHorario.Text = "Actualizar Horario"
            End If
        End If
    End Sub

    Private Sub CargarCitas()
        Dim dt = db.ExecuteQuery("SELECT Id, IdPaciente, IdDoctor, FechaHora, Motivo FROM Cita")
        GridViewCitas.DataSource = dt
        GridViewCitas.DataBind()
    End Sub

    Protected Sub GridViewCitas_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim id = Convert.ToInt32(GridViewCitas.DataKeys(e.RowIndex).Value)
        db.ExecuteNonQuery("DELETE FROM Cita WHERE Id = @Id", New List(Of SqlParameter) From {New SqlParameter("@Id", id)})
        CargarCitas()
    End Sub

    Protected Sub GridViewCitas_RowEditing(sender As Object, e As GridViewEditEventArgs)
        GridViewCitas.EditIndex = e.NewEditIndex
        CargarCitas()
    End Sub

    Protected Sub GridViewCitas_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        GridViewCitas.EditIndex = -1
        CargarCitas()
    End Sub

    Protected Sub GridViewCitas_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim id = Convert.ToInt32(GridViewCitas.DataKeys(e.RowIndex).Value)
        Dim row = GridViewCitas.Rows(e.RowIndex)
        Dim idPaciente = CType(row.Cells(1).Controls(0), TextBox).Text
        Dim idDoctor = CType(row.Cells(2).Controls(0), TextBox).Text
        Dim fechaHora = CType(row.Cells(3).Controls(0), TextBox).Text
        Dim motivo = CType(row.Cells(4).Controls(0), TextBox).Text
        db.ExecuteNonQuery("UPDATE Cita SET IdPaciente=@IdPaciente, IdDoctor=@IdDoctor, FechaHora=@FechaHora, Motivo=@Motivo WHERE Id=@Id",
            New List(Of SqlParameter) From {
                New SqlParameter("@IdPaciente", idPaciente),
                New SqlParameter("@IdDoctor", idDoctor),
                New SqlParameter("@FechaHora", fechaHora),
                New SqlParameter("@Motivo", motivo),
                New SqlParameter("@Id", id)
            })
        GridViewCitas.EditIndex = -1
        CargarCitas()
    End Sub

    Protected Sub btnAgregarCita_Click(sender As Object, e As EventArgs)
        Dim idPaciente = txtIdPacienteCita.Text.Trim()
        Dim idDoctor = txtIdDoctorCita.Text.Trim()
        Dim fechaHora = txtFechaHoraCita.Text.Trim()
        Dim motivo = txtMotivoCita.Text.Trim()

        If idPaciente = "" Or idDoctor = "" Or fechaHora = "" Or motivo = "" Then
            lblMensaje.Text = "Todos los campos son obligatorios."
            Return
        End If

        If ViewState("CitaEditId") IsNot Nothing Then
            Dim id = Convert.ToInt32(ViewState("CitaEditId"))
            db.ExecuteNonQuery("UPDATE Cita SET IdPaciente=@IdPaciente, IdDoctor=@IdDoctor, FechaHora=@FechaHora, Motivo=@Motivo WHERE Id=@Id",
                New List(Of SqlParameter) From {
                    New SqlParameter("@IdPaciente", idPaciente),
                    New SqlParameter("@IdDoctor", idDoctor),
                    New SqlParameter("@FechaHora", fechaHora),
                    New SqlParameter("@Motivo", motivo),
                    New SqlParameter("@Id", id)
                })
            lblMensaje.Text = "Cita actualizada correctamente."
            ViewState("CitaEditId") = Nothing
            btnAgregarCita.Text = "Agregar Cita"
        Else
            db.ExecuteNonQuery("INSERT INTO Cita (IdPaciente, IdDoctor, FechaHora, Motivo) VALUES (@IdPaciente, @IdDoctor, @FechaHora, @Motivo)",
                New List(Of SqlParameter) From {
                    New SqlParameter("@IdPaciente", idPaciente),
                    New SqlParameter("@IdDoctor", idDoctor),
                    New SqlParameter("@FechaHora", fechaHora),
                    New SqlParameter("@Motivo", motivo)
                })
            lblMensaje.Text = "Cita agregada correctamente."
        End If

        txtIdPacienteCita.Text = ""
        txtIdDoctorCita.Text = ""
        txtFechaHoraCita.Text = ""
        txtMotivoCita.Text = ""
        CargarCitas()
    End Sub

    Protected Sub GridViewCitas_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "EditarCita" Then
            Dim id As Integer = Convert.ToInt32(e.CommandArgument)
            Dim dt = db.ExecuteQuery("SELECT * FROM Cita WHERE Id = @Id", New List(Of SqlParameter) From {New SqlParameter("@Id", id)})
            If dt.Rows.Count > 0 Then
                txtIdPacienteCita.Text = dt.Rows(0)("IdPaciente").ToString()
                txtIdDoctorCita.Text = dt.Rows(0)("IdDoctor").ToString()
                txtFechaHoraCita.Text = Convert.ToDateTime(dt.Rows(0)("FechaHora")).ToString("yyyy-MM-dd HH:mm")
                txtMotivoCita.Text = dt.Rows(0)("Motivo").ToString()
                ViewState("CitaEditId") = id
                btnAgregarCita.Text = "Actualizar Cita"
            End If
        End If
    End Sub
    Protected Sub btnCerrarSesion_Click(sender As Object, e As EventArgs)
        Session.Clear()
        Session.Abandon()
        Response.Redirect("Login.aspx")
    End Sub
End Class