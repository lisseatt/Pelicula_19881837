using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Pelicula_19881837
{
    public partial class form1 : Form
    {
        // Variables globales movidas dentro de la clase

        public form1()
        {
            InitializeComponent();
        }
        System.Data.OleDb.OleDbConnection conBD = new System.Data.OleDb.OleDbConnection();
        String sAccion = "";

        public void abrirConexion()
        {
            // Se crea el string de conexión a la base de datos
   
            conBD.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\MINEDUCYT\Documents\Pelicula_19881837.accdb;Persist Security Info=False";
            try

            {
                // Se abre la base de datos
                
                conBD.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("¡Error real!: " + ex.Message);
            }
        }
        public void cerrarConexion()
        {
            // Se chequea si está la conexión abierta
            if (conBD.State == ConnectionState.Open)
            {
                // Se cierra la conexión
                conBD.Close();
            }
        }

        private void desactivarAcciones()
        {
            btnConsulta.Enabled = false;
            btnAlta.Enabled = false;
            btnBaja.Enabled = false;
            btnModificacion.Enabled = false;
            btnAceptar.Enabled = true;
            btnCancelar.Enabled = true;
        }
        private void activarAcciones()
        {
            btnConsulta.Enabled = true;
            btnAlta.Enabled = true;
            btnBaja.Enabled = true;
            btnModificacion.Enabled = true;
            btnAceptar.Enabled = false;
            btnCancelar.Enabled = false;
            // Se cancela la acción a realizar
            sAccion = "";
        }
        private void form1_Load(object sender, EventArgs e)
        {
            // Se abre la conexión con la base de datos
            abrirConexion();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Se cierra la conexión antes de terminar
            cerrarConexion();
            // Se finaliza el programa
            this.Close();
        }

        private void btnConsulta_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Consulta";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Alta";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Baja";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();
        }

        private void btnModificacion_Click(object sender, EventArgs e)
        {
            // Se indica la acción que hay que realizar
            sAccion = "Modificación";
            // Se activan y desactivan los botones correspondientes
            desactivarAcciones();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Se activan y desactivan los botones correspondientes
            activarAcciones();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Se chequea la acción que hay que ejecutar
            if (sAccion == "Consulta")
            {
                // Se chequea si hay algún código metido
                try
                {
                    if (Convert.ToInt32(txtCodigo.Text) > 0)
                    {
                        // Se realiza la consulta

                        String sConsulta = "SELECT * FROM Pelicula WHERE Codigo= " + txtCodigo.Text;
                        OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD);
                        OleDbDataReader oleReader = oleComando.ExecuteReader();
                        // Se lee el resultado para ver si hay alguno
                        if (oleReader.Read())
                        {
                            // Se modifican las cajas de texto con los
                            // datos del registro leído
                            txtTitulo.Text = Convert.ToString(oleReader["Titulo"]);
                            txtMinutos.Text = Convert.ToString(oleReader["Duracion"]);
                        }
                        else
                        {
                            // Si sale este mensaje, es que el código de película no existe en la tabla
                            MessageBox.Show("No se encontró ninguna película con ese código");
                        }
                    }
                    else
                    {
                        // Si se ha metido un código negativo, se
                        // solicita otro
                        MessageBox.Show("Introducir un código válido antes de consultar");
                    }
                }


                catch (Exception ex)
                {
                    // Si se ha introducido un código no numérico, se
                    // solicita otro
                    MessageBox.Show("Introducir un código antes de consultar");
                }
            }

            else
            {
                if (sAccion == "Alta")
                {
                    try
                    {
                        // Se realiza la inserción
                        String sConsulta = "INSERT INTO Pelicula (Titulo, Duracion) " + "VALUES ('" + txtTitulo.Text + "', " + txtMinutos.Text + ")";
                        OleDbCommand oleComando = new OleDbCommand();
                        oleComando.CommandType = CommandType.Text;
                        oleComando.CommandText = sConsulta;
                        oleComando.Connection = conBD;
                        // Se ejecuta el comando de inserción
                        oleComando.ExecuteNonQuery();
                        // Se borran las cajas de texto
                        txtCodigo.Text = "";
                        txtTitulo.Text = "";
                        txtMinutos.Text = "";
                    }
                    catch (Exception ex)
                    {
                        // Si se ha producido un error, se muestra un
                        // mensaje
                        MessageBox.Show("Error en la inserción");
                    }
                }
                else
                {
                    if (sAccion == "Baja")
                    {
                        try
                        {
                            // Se realiza la eliminación
                            String sConsulta = "DELETE FROM Pelicula " + "WHERE Codigo=" + txtCodigo.Text;
                            OleDbCommand oleComando = new OleDbCommand();
                            oleComando.CommandType = CommandType.Text;
                            oleComando.CommandText = sConsulta;
                            oleComando.Connection = conBD;
                            // Se ejecuta el comando de eliminación
                            oleComando.ExecuteNonQuery();
                            // Se borran las cajas de texto
                            txtCodigo.Text = "";
                            txtTitulo.Text = "";
                            txtMinutos.Text = "";
                        }
                        catch (Exception ex)
                        {
                            // Si se ha producido un error,
                            // se muestra un mensaje
                            MessageBox.Show("Error en el borrado");
                        }
                    }

                    else
                    {
                        if (sAccion == "Modificación")
                        {
                            try
                            {
                                // Se realiza la modificación
                                String sConsulta = "UPDATE Pelicula " + "SET Titulo='" + txtTitulo.Text + "', " + "Duracion=" + txtMinutos.Text + " " + "WHERE Codigo=" + txtCodigo.Text;
                                OleDbCommand oleComando = new OleDbCommand();
                                oleComando.CommandType = CommandType.Text;
                                oleComando.CommandText = sConsulta;
                                oleComando.Connection = conBD;
                                // Se ejecuta el comando de modificación
                                oleComando.ExecuteNonQuery();
                                // Se borran las cajas de texto
                                txtCodigo.Text = "";
                                txtTitulo.Text = "";
                                txtMinutos.Text = "";
                            }
                            catch (Exception ex)
                            {
                                // Si se ha producido un error, se mues-
                                // tra un mensaje
                                MessageBox.Show("Error al modificar");
                            }
                        }
                    }
                }

                // Se termina la acción realizada
                sAccion = "";
                // Se activan y desactivan los botones correspondientes
                activarAcciones();
            } 
        }
        
        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}