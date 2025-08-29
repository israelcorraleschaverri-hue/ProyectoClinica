<%@ Page Language="VB" AutoEventWireup="false" CodeBehind="Paciente.aspx.vb" Inherits="ProyectoClinica.Paciente" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Reservar Cita</title>
    <link href="Content/estilos.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <div class="center-container">
        <form id="form1" runat="server">
            <asp:Button ID="btnCerrarSesion" runat="server" CssClass="aspNetButton" Text="Cerrar Sesión" OnClick="btnCerrarSesion_Click" />
            <div class="crud-container">
                <h2>Mis Citas</h2>
                <asp:GridView ID="GridViewCitas" runat="server" CssClass="aspNetGridView" AutoGenerateColumns="False">
                    <Columns>
                        <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="NombreDoctor" HeaderText="Doctor" />
                        <asp:BoundField DataField="Especialidad" HeaderText="Especialidad" />
                        <asp:BoundField DataField="FechaHora" HeaderText="Fecha y Hora" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                        <asp:BoundField DataField="Motivo" HeaderText="Motivo" />
                    </Columns>
                </asp:GridView>
            </div>
            <div class="crud-container" id="crudForm">
                <h2>Reservar Nueva Cita</h2>
                <asp:DropDownList ID="DropDownListEspecialidades" runat="server" CssClass="aspNetButton" AutoPostBack="True" OnSelectedIndexChanged="DropDownListEspecialidades_SelectedIndexChanged" />
                <asp:DropDownList ID="DropDownListHorarios" runat="server" CssClass="aspNetButton" />
                <asp:TextBox ID="txtMotivo" runat="server" CssClass="aspNetButton" placeholder="Motivo de la cita" />
                <asp:Button ID="btnReservar" runat="server" CssClass="aspNetButton" Text="Reservar" OnClick="btnReservar_Click" />
                <asp:Label ID="lblMensaje" runat="server" ForeColor="Green" />
            </div>
        </form>
    </div>
</body>
</html>