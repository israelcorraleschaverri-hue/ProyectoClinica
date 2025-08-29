Imports System.Data.SqlClient
Imports ProyectoClinica.Models

Partial Public Class Login
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ddlRol.Items.Clear()
            ddlRol.Items.Add("Paciente")
            ddlRol.Items.Add("Administrador")
        End If
    End Sub

    Protected Sub btnLogin_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsuario.Text.Trim()
        Dim password As String = txtClave.Text.Trim()
        Dim rol As String = ddlRol.SelectedValue

        If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
            lblMensaje.Text = "Ingrese usuario y clave."
            Exit Sub
        End If

        'autenticación 
        If AutenticarUsuario(username, password, rol) Then
            Session("Usuario") = username
            Session("Rol") = rol
            If rol = "Paciente" Then
                Response.Redirect("Paciente.aspx")
            ElseIf rol = "Administrador" Then
                Response.Redirect("Administrador.aspx")
            End If
        Else
            lblMensaje.Text = "Usuario o clave incorrectos."
        End If
    End Sub

    Private Function AutenticarUsuario(usuario As String, Contrasena As String, rol As String) As Boolean
        Dim db As New DatabaseHelper()
        If rol = "Paciente" Then
            Return db.ValidarPaciente(usuario, Contrasena)
        ElseIf rol = "Administrador" Then
            Return db.ValidarAdministrador(usuario, Contrasena)
        End If
        Return False
    End Function
End Class