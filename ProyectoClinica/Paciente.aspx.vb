Imports ProyectoClinica.Models

Partial Public Class Paciente
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim email As String = Session("Usuario").ToString()
            CargarCitas(email)
            CargarEspecialidades()
            LimpiarHorarios()
        End If
    End Sub

    Private Sub CargarCitas(email As String)
        Dim db As New DatabaseHelper()
        GridViewCitas.DataSource = db.ObtenerCitasPaciente(email)
        GridViewCitas.DataBind()
    End Sub

    Private Sub CargarEspecialidades()
        Dim db As New DatabaseHelper()
        Dim dt = db.ExecuteQuery("SELECT DISTINCT Especialidad FROM Doctor")
        DropDownListEspecialidades.Items.Clear()
        DropDownListEspecialidades.Items.Add(New ListItem("-- Seleccione especialidad --", ""))
        For Each row As DataRow In dt.Rows
            DropDownListEspecialidades.Items.Add(New ListItem(row("Especialidad").ToString(), row("Especialidad").ToString()))
        Next
    End Sub

    Private Sub LimpiarHorarios()
        DropDownListHorarios.Items.Clear()
        DropDownListHorarios.Items.Add(New ListItem("-- Seleccione un horario --", ""))
    End Sub

    Protected Sub DropDownListEspecialidades_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim especialidad = DropDownListEspecialidades.SelectedValue
        If especialidad <> "" Then
            Dim db As New DatabaseHelper()
            Dim dt = db.ObtenerHorariosDisponiblesPorEspecialidad(especialidad)
            DropDownListHorarios.Items.Clear()
            DropDownListHorarios.Items.Add(New ListItem("-- Seleccione un horario --", ""))
            For Each row As DataRow In dt.Rows
                Dim texto = row("FechaHora").ToString() & " - " & row("Doctor").ToString()
                DropDownListHorarios.Items.Add(New ListItem(texto, row("Id").ToString()))
            Next
        Else
            LimpiarHorarios()
        End If
    End Sub

    Protected Sub btnReservar_Click(sender As Object, e As EventArgs)
        If String.IsNullOrEmpty(DropDownListHorarios.SelectedValue) Then
            lblMensaje.Text = "Debe seleccionar un horario."
            Return
        End If

        Dim idHorario As Integer = Convert.ToInt32(DropDownListHorarios.SelectedValue)
        Dim email As String = Session("Usuario").ToString()
        Dim motivo As String = txtMotivo.Text.Trim()
        Dim db As New DatabaseHelper()
        If db.ReservarCita(email, idHorario, motivo) Then
            lblMensaje.Text = "Cita reservada exitosamente."
            CargarCitas(email)
            CargarEspecialidades()
            LimpiarHorarios()
        Else
            lblMensaje.Text = "No se pudo reservar la cita."
        End If
    End Sub
    Protected Sub btnCerrarSesion_Click(sender As Object, e As EventArgs)
        Session.Clear()
        Session.Abandon()
        Response.Redirect("Login.aspx")
    End Sub
End Class