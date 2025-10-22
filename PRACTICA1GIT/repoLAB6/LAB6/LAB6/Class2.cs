using System.Collections.Generic;
using Libreria.LN.Entidades; // Necesita esta referencia para el objeto Libro
using System;                  // Para manejar excepciones
using System.Data.SqlClient; 

namespace Libreria.AD               //ACCESO A DATOS
{
    public class LibrosAD
    {
        // NOTA: Implementar try-catch para manejo de excepciones de BD.
        private string cadenaConexion = "Data source =localhost;Initial Catalog=Libreria;Integrated Security=true";

        public List<Libro> ObtenerTodos()
        {
            List<Libro> Libros = new List<Libro>();
            try
            {
                using (SqlConnection conn = new SqlConnection(cadenaConexion))
                {
                    conn.Open();
                    String query = "SELECT * FROM Libros";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Libros.Add(new Libro
                            { Id = reader.GetInt32(0),
                              Titulo = reader.GetString(1),
                              Autor = reader.GetString(2),
                              GeneroLiterario = reader.GetString(3),
                              CantidadDisponible = reader.GetInt32(4)
                            });
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                // Manejo de excepciones de SQL
                throw new Exception("Error al acceder a la base de datos.", ex);
            }



            return Libros;
        }

        
        public List<Libro> FiltrarPorGenero(string genero)
        {
            List<Libro> libros = new List<Libro>();

            try
            {
                using (SqlConnection conn = new SqlConnection(cadenaConexion))
                {
                    // Consulta SQL con parámetro
                    string query = "SELECT Id, Titulo, Autor, GeneroLiterario, CantidadDisponible FROM Libros WHERE GeneroLiterario = @genero";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@genero", genero);

                    conn.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    // Leer cada registro
                    while (reader.Read())
                    {
                        Libro libro = new Libro
                        {
                            Id = reader.GetInt32(0),
                            Titulo = reader.GetString(1),
                            Autor = reader.GetString(2),
                            GeneroLiterario = reader.GetString(3),
                            CantidadDisponible = reader.GetInt32(4)
                        };

                        libros.Add(libro);
                    }

                    reader.Close();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Error al filtrar libros por género: {ex.Message}");
            }

            return libros;
        }


        public void AgregarLibro(Libro nuevoLibro)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadenaConexion))
                {
                    // Consulta SQL correcta
                    string query = @"INSERT INTO Libros (Titulo, Autor, GeneroLiterario, CantidadDisponible) 
                            VALUES (@titulo, @autor, @genero, @cantidad)";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Agregar parámetros
                    cmd.Parameters.AddWithValue("@titulo", nuevoLibro.Titulo);
                    cmd.Parameters.AddWithValue("@autor", nuevoLibro.Autor);
                    cmd.Parameters.AddWithValue("@genero", nuevoLibro.GeneroLiterario);
                    cmd.Parameters.AddWithValue("@cantidad", nuevoLibro.CantidadDisponible);

                    conn.Open();

                    // ExecuteNonQuery para INSERT, UPDATE, DELETE
                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas == 0)
                    {
                        throw new Exception("No se pudo agregar el libro.");
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Error al agregar libro: {ex.Message}");
            }
        }

        public void ActualizarCantidad(int idLibro, int nuevaCantidad)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadenaConexion))
                {
                    conn.Open();
                    string query = "UPDATE Libros SET CantidadDisponible = @NuevaCantidad WHERE Id = @IdLibro";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@NuevaCantidad", nuevaCantidad);
                        cmd.Parameters.AddWithValue("@IdLibro", idLibro);
                        cmd.ExecuteNonQuery();  // Ejecuta la actualización
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Error al actualizar la cantidad del libro: {ex.Message}", ex);
            }
        }


        public void EliminarLibro(int idLibro)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadenaConexion))
                {
                    conn.Open();
                    string query = "DELETE FROM Libros WHERE Id = @IdLibro";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdLibro", idLibro);
                        cmd.ExecuteNonQuery();  // Ejecuta la eliminación
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Error al eliminar el libro: {ex.Message}", ex);
            }
        }
    }
}