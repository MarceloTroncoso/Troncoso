using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Troncoso
{
    public partial class registroAlumnos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) 
                {
                CargarAlumnos();
                }
        }
        private void CargarAlumnos()
        {
            try
            {
                SqlConnection conexion = Conexion.Conectar();
                string sql = "SELECT RUT, NOMBRE, NOTA1, NOTA2, NOTA3, PROMEDIO FROM ALUMNO";
                SqlDataAdapter adaptador = new SqlDataAdapter(sql, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dgvAlumnos.DataSource = tabla;
                dgvAlumnos.DataBind();

                conexion.Close();
            }
            catch (Exception ex) 
            {
                lblMensaje.Text = "Error al cargar la  tabla" + ex.Message;
            }
        }
        protected void btnCalcular_Click1(object sender, EventArgs e)
        {
            if (rut.Text.Trim() == "" || nombre.Text.Trim() == "" || txtNota1.Text.Trim() == "" || txtNota2.Text.Trim() == "" || txtNota3.Text.Trim() == "")
            {
                lblMensaje.Text = "Complete los campos antes de guardar";
                return;
            }
            string rutIngresado = rut.Text.Trim();
            
            if(rutIngresado.Length < 8|| !rutIngresado.Contains("-"))
            {
                lblMensaje.Text = "Ingrese un rut valido Ej:12345678-9";
                return;
            }
            try
            {
                decimal nota1 = Convert.ToDecimal(txtNota1.Text.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture);
                decimal nota2 = Convert.ToDecimal(txtNota2.Text.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture);
                decimal nota3 = Convert.ToDecimal(txtNota3.Text.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture);

                if (nota1 < 1 || nota1 > 7 || nota2 < 1 || nota2 > 7 || nota3 < 1 || nota3 > 7)
                {
                    lblMensaje.Text = "las notas deben ser entre 1.0  y 7.0";
                    return;
                }
                decimal promedio = Math.Round((nota1 + nota2 + nota3) / 3, 1);

                SqlConnection conexion = Conexion.Conectar();
                string sqlInsertar = "INSERT INTO ALUMNO (RUT, NOMBRE, NOTA1, NOTA2, NOTA3, PROMEDIO) VALUES (@rut, @nombre, @nota1, @nota2, @nota3, @promedio)";

                SqlCommand cmdGuardar = new SqlCommand(sqlInsertar, conexion);

                cmdGuardar.Parameters.AddWithValue("@rut", rut.Text.Trim());
                cmdGuardar.Parameters.AddWithValue("@nombre", nombre.Text.Trim());
                cmdGuardar.Parameters.AddWithValue("@nota1", nota1);
                cmdGuardar.Parameters.AddWithValue("@nota2", nota2);
                cmdGuardar.Parameters.AddWithValue("@nota3", nota3);
                cmdGuardar.Parameters.AddWithValue("@promedio", promedio);

                cmdGuardar.ExecuteNonQuery();
                conexion.Close();

                lblMensaje.Text = "Alumno guardado, Su promedio es: " + promedio.ToString("0.0");

                rut.Text = "";
                nombre.Text = "";
                txtNota1.Text = "";
                txtNota2.Text = "";
                txtNota3.Text = "";

                CargarAlumnos();
            }
            catch (SqlException)
            {
                lblMensaje.Text = "¡Error el rut ya existe en el sistema!";
            }
            catch (FormatException)
            {
                lblMensaje.Text = "Ingrese las notas correctamente Ej:(5.5)";
            }

        }
    }
}