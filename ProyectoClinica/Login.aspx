<%@ Page Language="VB" AutoEventWireup="false" CodeBehind="Login.aspx.vb" Inherits="ProyectoClinica.Login" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
    <link href="Content/estilos.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <div class="center-container">
        <form id="form1" runat="server">
            <div class="crud-container" style="max-width:400px;">
                <h2>Iniciar Sesión</h2>
                <asp:Label ID="lblUsuario" runat="server" Text="Usuario:" />
                <asp:TextBox ID="txtUsuario" runat="server" CssClass="aspNetButton" />
                <br />
                <asp:Label ID="lblClave" runat="server" Text="Clave:" />
                <asp:TextBox ID="txtClave" runat="server" CssClass="aspNetButton" TextMode="Password" />
                <br />
                <asp:Label ID="lblRol" runat="server" Text="Rol:" />
                <asp:DropDownList ID="ddlRol" runat="server" CssClass="aspNetButton" />
                <br />
                <asp:Button ID="btnLogin" runat="server" CssClass="aspNetButton" Text="Ingresar" />
                <br />
                <asp:Label ID="lblMensaje" runat="server" ForeColor="Red" />
            </div>
        </form>
    </div>
</body>
</html>