using Modelos.Conexion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Modelos.Entidades
{
    public class Zapato
    {
        private int idzapato;
        private int idCategoria;
        private string nombre;
        private double precio;
        private string imagenURL;
        private DateTime fechaCreacion;

        public int Idzapato { get => idzapato; set => idzapato = value; }
        public int IdCategoria { get => idCategoria; set => idCategoria = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public double Precio { get => precio; set => precio = value; }
        public string ImagenURL { get => imagenURL; set => imagenURL = value; }
        public DateTime FechaCreacion { get => fechaCreacion; set => fechaCreacion = value; }

        public static DataTable cargarZapatos()
        {
            try
            {
                SqlConnection conexion = ConexionDB.Conectar();
                string cadena = "select *from vistaCategoria;";
                SqlDataAdapter data = new SqlDataAdapter(cadena, conexion);
                DataTable tablavirtual = new DataTable();
                data.Fill(tablavirtual);
                return tablavirtual;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos" + ex);
                return null;
            }
        }
        //Metodo insertarDatos

        public bool insertarZapatos()
        {
            try
            {
                //Siempre traer la conexion
                SqlConnection conexion = ConexionDB.Conectar();
                string ConsultaQueryInsertar = "Insert into Zapatos (CategoriaId,Nombre,Precio,ImagenURL, FechaCreacion) values (@CategoriaId,@Nombre,@Precio,@ImagenURL,@FechaCreacion);";
                SqlCommand insertar = new SqlCommand(ConsultaQueryInsertar, conexion);
                //Vamos a insertar o sustituir los @nombre con los datos que se obtienen en los txt
                insertar.Parameters.AddWithValue("@CategoriaId", idCategoria);
                insertar.Parameters.AddWithValue("@Nombre", nombre);
                insertar.Parameters.AddWithValue("@Precio", precio);
                insertar.Parameters.AddWithValue("@ImagenURL", imagenURL);
                insertar.Parameters.AddWithValue("@FechaCreacion", fechaCreacion);
                insertar.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Verifica si la consulta de insertar esta correcta" + ex, "Error al insertar datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        public bool eliminarZapato(int id)
        {
            //Delete *from zapatos
            try
            {
                SqlConnection conectar = ConexionDB.Conectar();
                string consultaDelete = "Delete from zapatos where id=@id";
                SqlCommand delete = new SqlCommand(consultaDelete,conectar);
                delete.Parameters.AddWithValue("@id",id);
                delete.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                return false;

            }
        }
        public bool actualizarZapato()
        {
            //SqlConnection con = ConexionDB.Conectar();
            //string comando = "UPDATE peliculas set nombre=@nombre, director=@director, fechalanzamiento=@fecha where id_pelicula=@id";
            //SqlCommand cmd = new SqlCommand(comando, con);
            //cmd.Parameters.AddWithValue("@nombre", nombre);
            //cmd.Parameters.AddWithValue("@director", director);
            //cmd.Parameters.AddWithValue("@fecha", fechaLanzamiento);
            //cmd.Parameters.AddWithValue("@id", id);

            SqlConnection conexion = ConexionDB.Conectar();
            string ConsultaQueryUpdate = "UPDATE Zapatos SET  Nombre=@Nombre,Precio=@Precio,ImagenURL=@ImagenURL where id=@id";
            SqlCommand update= new SqlCommand(ConsultaQueryUpdate, conexion);
            //Vamos a insertar o sustituir los @nombre con los datos que se obtienen en los txt
            //update.Parameters.AddWithValue("@CategoriaId", idCategoria);
            update.Parameters.AddWithValue("@Nombre", nombre);
            update.Parameters.AddWithValue("@Precio", precio);
            update.Parameters.AddWithValue("@ImagenURL", imagenURL);
            //update.Parameters.AddWithValue("@FechaCreacion", fechaCreacion);
            

            if (update.ExecuteNonQuery() > 0)
            {

                return true;
            }
            else
            {
                return false;
            }

        }
    }
}
