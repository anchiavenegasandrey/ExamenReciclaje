using ExamenReciclaje.Data;
using System;
using System.Configuration;
using System.Data.SqlClient;
namespace ExamenReciclaje.Data
{
    public class ConexionBD
    {
        public static SqlConnection ObtenerConexion()
        {
            string cadena = ConfigurationManager
                .ConnectionStrings["ConexionReciclaje"].ConnectionString;
            return new SqlConnection(cadena);
        }
    }
}
namespace ExamenReciclaje
{
    public partial class reciclaje : System.Web.UI.Page
    {
        

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            decimal cantidad;
            if (!decimal.TryParse(txtCantidad.Text, out cantidad))
            {
                lblResultado.Text = "Ingrese una cantidad válida.";
                return;
            }

            string material = "";
            int idMaterial = 0;
            bool biodegradable = false;

            if (chkPlastico.Checked) { material = "Plástico"; biodegradable = false; }
            else if (chkLatas.Checked) { material = "Latas"; biodegradable = false; }
            else if (chkVidrio.Checked) { material = "Vidrio"; biodegradable = false; }
            else if (chkBiodegradable.Checked) { material = "Biodegradable"; biodegradable = true; }
            else
            {
                lblResultado.Text = "Seleccione un material.";
                return;
            }

            using (SqlConnection con = ConexionBD.ObtenerConexion())
            {
                con.Open();

                // Guardar material si no existe
                SqlCommand cmdMat = new SqlCommand(
                    "IF NOT EXISTS(SELECT * FROM Materiales WHERE Nombre=@nombre) " +
                    "INSERT INTO Materiales (Nombre, Biodegradable) VALUES(@nombre, @bio);" +
                    "SELECT IdMaterial FROM Materiales WHERE Nombre=@nombre", con);

                cmdMat.Parameters.AddWithValue("@nombre", material);
                cmdMat.Parameters.AddWithValue("@bio", biodegradable);

                idMaterial = Convert.ToInt32(cmdMat.ExecuteScalar());


                int puntos = (int)(cantidad * 10);

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Reciclaje (Usuario, IdMaterial, CantidadKg, Puntos, Fecha) " +
                    "VALUES (@usuario, @idMat, @cantidad, @puntos, GETDATE())", con);

                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@idMat", idMaterial);
                cmd.Parameters.AddWithValue("@cantidad", cantidad);
                cmd.Parameters.AddWithValue("@puntos", puntos);

                cmd.ExecuteNonQuery();
                con.Close();

                lblResultado.Text = $"Registro exitoso: {puntos} puntos asignados a {usuario}.";
                LimpiarFormulario();
            }

            CargarInventario();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string material = "";

            if (chkPlastico.Checked) material = "Plástico";
            else if (chkLatas.Checked) material = "Latas";
            else if (chkVidrio.Checked) material = "Vidrio";
            else if (chkBiodegradable.Checked) material = "Biodegradable";

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(material))
            {
                lblResultado.Text = "Seleccione usuario y material a eliminar.";
                return;
            }

            using (SqlConnection con = ConexionBD.ObtenerConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "DELETE r FROM Reciclaje r " +
                    "INNER JOIN Materiales m ON r.IdMaterial = m.IdMaterial " +
                    "WHERE r.Usuario=@usuario AND m.Nombre=@material", con);

                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@material", material);

                int filas = cmd.ExecuteNonQuery();
                con.Close();

                lblResultado.Text = filas > 0 ? "Registro eliminado." : "No se encontró registro.";
            }

            CargarInventario();
        }

        private void LimpiarFormulario()
        {
            txtUsuario.Text = "";
            txtCantidad.Text = "";
            chkPlastico.Checked = false;
            chkLatas.Checked = false;
            chkVidrio.Checked = false;
            chkBiodegradable.Checked = false;
        }

        private void CargarInventario()
        {
            using (SqlConnection con = ConexionBD.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT m.Nombre, SUM(r.CantidadKg) AS TotalKg, SUM(r.Puntos) AS TotalPuntos " +
                    "FROM Reciclaje r INNER JOIN Materiales m ON r.IdMaterial = m.IdMaterial " +
                    "GROUP BY m.Nombre", con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                string inventario = "<h3>Inventario por material:</h3><ul>";
                while (dr.Read())
                {
                    inventario += $"<li>{dr["Nombre"]}: {dr["TotalKg"]} Kg, {dr["TotalPuntos"]} puntos</li>";
                }
                inventario += "</ul>";
                con.Close();

                lblInventario.Text = inventario;
            }
        }
    }
}
