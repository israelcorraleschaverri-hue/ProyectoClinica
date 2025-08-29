Public Class Cita
    Private _ID As Integer
    Private _IdPaciente As Integer
    Private _IdDoctor As Integer
    Private _FechaHora As Date
    Private _Motivo As String

    Public Sub New()
    End Sub

    Public Sub New(id As Integer, idPaciente As Integer, idDoctor As Integer, fechaHora As Date, motivo As String)
        Me.ID = id
        Me.IdPaciente = idPaciente
        Me.IdDoctor = idDoctor
        Me.FechaHora = fechaHora
        Me.Motivo = motivo
    End Sub

    Public Property ID As Integer
        Get
            Return _ID
        End Get
        Set(value As Integer)
            _ID = value
        End Set
    End Property

    Public Property IdPaciente As Integer
        Get
            Return _IdPaciente
        End Get
        Set(value As Integer)
            _IdPaciente = value
        End Set
    End Property

    Public Property IdDoctor As Integer
        Get
            Return _IdDoctor
        End Get
        Set(value As Integer)
            _IdDoctor = value
        End Set
    End Property

    Public Property FechaHora As Date
        Get
            Return _FechaHora
        End Get
        Set(value As Date)
            _FechaHora = value
        End Set
    End Property

    Public Property Motivo As String
        Get
            Return _Motivo
        End Get
        Set(value As String)
            _Motivo = value
        End Set
    End Property
End Class