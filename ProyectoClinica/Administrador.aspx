<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Administrador.aspx.vb" Inherits="ProyectoClinica.Administrador" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Panel de Administración</title>
    <link href="Content/estilos.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <div class="center-container">
        <form id="form1" runat="server">
            <asp:Button ID="btnCerrarSesion" runat="server" CssClass="aspNetButton" Text="Cerrar Sesión" OnClick="btnCerrarSesion_Click" />
            <div class="row-container">
                <div class="crud-container">
                    <h2>Registro y Gestión de Pacientes</h2>
                    <asp:TextBox ID="txtNombrePaciente" runat="server" CssClass="aspNetButton" placeholder="Nombre" />
                    <asp:TextBox ID="txtApellidoPaciente" runat="server" CssClass="aspNetButton" placeholder="Apellido" />
                    <asp:TextBox ID="txtFechaNacimientoPaciente" runat="server" CssClass="aspNetButton" placeholder="Fecha de Nacimiento" TextMode="Date" />
                    <asp:TextBox ID="txtEmailPaciente" runat="server" CssClass="aspNetButton" placeholder="Email" />
                    <asp:TextBox ID="txtTelefonoPaciente" runat="server" CssClass="aspNetButton" placeholder="Teléfono" />
                    <asp:TextBox ID="txtContrasenaPaciente" runat="server" CssClass="aspNetButton" placeholder="Contraseña" TextMode="Password" />
                    <asp:Button ID="btnAgregarPaciente" runat="server" CssClass="aspNetButton" Text="Agregar Paciente" OnClick="btnAgregarPaciente_Click" />
                    <br />
                    <asp:GridView ID="GridViewPacientes" runat="server" CssClass="aspNetGridView"
                        AutoGenerateColumns="False" DataKeyNames="Id"
                        AllowPaging="True" AllowSorting="True"
                        OnRowCommand="GridViewPacientes_RowCommand"
                        OnRowDeleting="GridViewPacientes_RowDeleting">
                        <Columns>
                            <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True" />
                            <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                            <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                            <asp:BoundField DataField="FechaNacimiento" HeaderText="Fecha de Nacimiento" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField DataField="Email" HeaderText="Email" />
                            <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Button ID="btnEditarPaciente" runat="server" Text="Editar" CommandName="EditarPaciente" CommandArgument='<%# Eval("Id") %>' CssClass="aspNetButton" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:CommandField ShowDeleteButton="True" />
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="crud-container">
                    <h2>Registro y Gestión de Doctores</h2>
                    <asp:TextBox ID="txtNombreDoctor" runat="server" CssClass="aspNetButton" placeholder="Nombre" />
                    <asp:TextBox ID="txtApellidoDoctor" runat="server" CssClass="aspNetButton" placeholder="Apellido" />
                    <asp:TextBox ID="txtEspecialidadDoctor" runat="server" CssClass="aspNetButton" placeholder="Especialidad" />
                    <asp:TextBox ID="txtEmailDoctor" runat="server" CssClass="aspNetButton" placeholder="Email" />
                    <asp:TextBox ID="txtTelefonoDoctor" runat="server" CssClass="aspNetButton" placeholder="Teléfono" />
                    <asp:Button ID="btnAgregarDoctor" runat="server" CssClass="aspNetButton" Text="Agregar Doctor" OnClick="btnAgregarDoctor_Click" />
                    <br />
                    <asp:GridView ID="GridViewDoctores" runat="server" CssClass="aspNetGridView"
                        AutoGenerateColumns="False" DataKeyNames="Id"
                        AllowPaging="True" AllowSorting="True"
                        OnRowCommand="GridViewDoctores_RowCommand"
                        OnRowDeleting="GridViewDoctores_RowDeleting">
                        <Columns>
                            <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True" />
                            <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                            <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                            <asp:BoundField DataField="Especialidad" HeaderText="Especialidad" />
                            <asp:BoundField DataField="Email" HeaderText="Email" />
                            <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Button ID="btnEditarDoctor" runat="server" Text="Editar" CommandName="EditarDoctor" CommandArgument='<%# Eval("Id") %>' CssClass="aspNetButton" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:CommandField ShowDeleteButton="True" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
           
            <div class="row-container">
                <div class="crud-container">
                    <h2>Gestión de Horarios Disponibles</h2>
                    <asp:TextBox ID="txtIdDoctorHorario" runat="server" CssClass="aspNetButton" placeholder="ID Doctor" />
                    <asp:TextBox ID="txtFechaHoraHorario" runat="server" CssClass="aspNetButton" placeholder="Fecha y Hora (yyyy-MM-dd HH:mm)" />
                    <asp:DropDownList ID="ddlDisponibleHorario" runat="server" CssClass="aspNetButton">
                        <asp:ListItem Text="Disponible" Value="1" />
                        <asp:ListItem Text="No Disponible" Value="0" />
                    </asp:DropDownList>
                    <asp:Button ID="btnAgregarHorario" runat="server" CssClass="aspNetButton" Text="Agregar Horario" OnClick="btnAgregarHorario_Click" />
                    <br />
                    <asp:GridView ID="GridViewHorarios" runat="server" CssClass="aspNetGridView"
                        AutoGenerateColumns="False" DataKeyNames="Id"
                        AllowPaging="True" AllowSorting="True"
                        OnRowCommand="GridViewHorarios_RowCommand"
                        OnRowDeleting="GridViewHorarios_RowDeleting">
                        <Columns>
                            <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True" />
                            <asp:BoundField DataField="IdDoctor" HeaderText="ID Doctor" />
                            <asp:BoundField DataField="FechaHora" HeaderText="Fecha y Hora" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                            <asp:BoundField DataField="Disponible" HeaderText="Disponible" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Button ID="btnEditarHorario" runat="server" Text="Editar" CommandName="EditarHorario" CommandArgument='<%# Eval("Id") %>' CssClass="aspNetButton" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:CommandField ShowDeleteButton="True" />
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="crud-container">
                    <h2>Gestión de Citas</h2>
                    <asp:TextBox ID="txtIdPacienteCita" runat="server" CssClass="aspNetButton" placeholder="ID Paciente" />
                    <asp:TextBox ID="txtIdDoctorCita" runat="server" CssClass="aspNetButton" placeholder="ID Doctor" />
                    <asp:TextBox ID="txtFechaHoraCita" runat="server" CssClass="aspNetButton" placeholder="Fecha y Hora (yyyy-MM-dd HH:mm)" />
                    <asp:TextBox ID="txtMotivoCita" runat="server" CssClass="aspNetButton" placeholder="Motivo" />
                    <asp:Button ID="btnAgregarCita" runat="server" CssClass="aspNetButton" Text="Agregar Cita" OnClick="btnAgregarCita_Click" />
                    <br />
                    <asp:GridView ID="GridViewCitas" runat="server" CssClass="aspNetGridView"
                        AutoGenerateColumns="False" DataKeyNames="Id"
                        AllowPaging="True" AllowSorting="True"
                        OnRowCommand="GridViewCitas_RowCommand"
                        OnRowDeleting="GridViewCitas_RowDeleting">
                        <Columns>
                            <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True" />
                            <asp:BoundField DataField="IdPaciente" HeaderText="ID Paciente" />
                            <asp:BoundField DataField="IdDoctor" HeaderText="ID Doctor" />
                            <asp:BoundField DataField="FechaHora" HeaderText="Fecha y Hora" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                            <asp:BoundField DataField="Motivo" HeaderText="Motivo" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Button ID="btnEditarCita" runat="server" Text="Editar" CommandName="EditarCita" CommandArgument='<%# Eval("Id") %>' CssClass="aspNetButton" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:CommandField ShowDeleteButton="True" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <asp:Label ID="lblMensaje" runat="server" ForeColor="Red" />
        </form>
    </div>
</body>
</html>