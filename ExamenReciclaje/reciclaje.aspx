<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="reciclaje.aspx.cs" Inherits="ExamenReciclaje.reciclaje" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Sistema de Gestión de Reciclaje</title>
    <link rel="stylesheet" href="styles.css" />
</head>
<body>
<form id="form1" runat="server">

    <div class="hero">
        <h1>Reciclaje de la comunidad</h1>
        <p>Educando para un futuro sostenible</p>
    </div>

    <div class="container">
        <h2>¿De qué trata este proyecto?</h2>
        <p>
            Este sistema busca mejorar la gestión de residuos en centros educativos,
            promoviendo el reciclaje responsable, la participación de la comunidad
            y la economía circular.
        </p>
    </div>

    <!-- OBJETIVO -->
    <div class="container">
        <h2>Objetivo general</h2>
        <p>
            Promover una correcta gestión de residuos en los centros educativos,
            fomentando hábitos sostenibles y el cuidado del medio ambiente.
        </p>
    </div>

    <!-- OBJETIVOS -->
    <div class="container">
        <h2>Objetivos específicos</h2>
        <ul>
            <li>Orientar sobre la correcta separación de residuos.</li>
            <li>Mantener buenas prácticas de reciclaje a largo plazo.</li>
            <li>Ofrecer herramientas y recursos educativos.</li>
            <li>Identificar dificultades en la gestión de residuos.</li>
            <li>Mejorar los procesos de reciclaje en los centros educativos.</li>
        </ul>
    </div>

    <div class="container formulario">
        <h2>Registrar reciclaje</h2>

        <asp:TextBox ID="txtUsuario" runat="server" Placeholder="Usuario"></asp:TextBox>
        <asp:TextBox ID="txtCantidad" runat="server" Placeholder="Cantidad en Kg"></asp:TextBox>

        <h4>Tipo de material:</h4>
        <asp:CheckBox ID="chkPlastico" runat="server" Text="Plástico" />
        <asp:CheckBox ID="chkLatas" runat="server" Text="Latas" />
        <asp:CheckBox ID="chkVidrio" runat="server" Text="Vidrio" />
        <asp:CheckBox ID="chkBiodegradable" runat="server" Text="Biodegradable" />

        <asp:Button ID="btnRegistrar" runat="server" Text="Registrar reciclaje" OnClick="btnRegistrar_Click" />
        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar registro" OnClick="btnEliminar_Click" />
        <asp:Literal runat="server" Text="<link rel='stylesheet' type='text/css' href='estilos.css' />" />

        <div class="resultado">
            <asp:Label ID="lblResultado" runat="server"></asp:Label>
        </div>
    </div>

    <div class="container formulario">
        <asp:Label ID="lblInventario" runat="server"></asp:Label>
    </div>

    <!-- final del page -->
    <footer>
        <p>Proyecto de reciclaje * para la comunidad </p>
    </footer>

</form>
</body>
</html>

