Public Class Doctor
    Private _ID As Integer
    Private _Nombre As String
    Private _Apellido As String
    Private _Especialidad As String
    Private _Telefono As String
    Private _Email As String

    Public Sub New()
    End Sub

    Public Sub New(id As Integer, nombre As String, apellido As String, especialidad As String, telefono As String, email As String)
        Me.ID = id
        Me.Nombre = nombre
        Me.Apellido = apellido
        Me.Especialidad = especialidad
        Me.Telefono = telefono
        Me.Email = email
    End Sub

    Public Property ID As Integer
        Get
            Return _ID
        End Get
        Set(value As Integer)
            _ID = value
        End Set
    End Property

    Public Property Nombre As String
        Get
            Return _Nombre
        End Get
        Set(value As String)
            _Nombre = value
        End Set
    End Property

    Public Property Apellido As String
        Get
            Return _Apellido
        End Get
        Set(value As String)
            _Apellido = value
        End Set
    End Property

    Public Property Especialidad As String
        Get
            Return _Especialidad
        End Get
        Set(value As String)
            _Especialidad = value
        End Set
    End Property

    Public Property Telefono As String
        Get
            Return _Telefono
        End Get
        Set(value As String)
            _Telefono = value
        End Set
    End Property

    Public Property Email As String
        Get
            Return _Email
        End Get
        Set(value As String)
            _Email = value
        End Set
    End Property
End Class