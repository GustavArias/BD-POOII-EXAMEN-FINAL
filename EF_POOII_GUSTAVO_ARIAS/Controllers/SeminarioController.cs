using EF_POOII_GUSTAVO_ARIAS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;




namespace EF_POOII_GUSTAVO_ARIAS.Controllers
{
    public class SeminarioController : Controller
    {
        private readonly IConfiguration _configuration;

        public SeminarioController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult SeminariosDisponibles()
        {
            List<Seminario> lista = new List<Seminario>();

            string cn = _configuration.GetConnectionString("DefaultConnection");


            using (SqlConnection conexion = new SqlConnection(cn))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarSeminariosDisponibles", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                conexion.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Seminario
                    {
                        CodigoSeminario = (int)dr["CodigoSeminario"],
                        NombreCurso = dr["NombreCurso"].ToString(),
                        HorarioClase = dr["HorarioClase"].ToString(),
                        Capacidad = (int)dr["Capacidad"]
                    });
                }
            }

            return View(lista);
        }

        public IActionResult Detalle(int codigo)
        {
            Seminario seminario = null;

            string cn = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection conexion = new SqlConnection(cn))
            {
                SqlCommand cmd = new SqlCommand("sp_ObtenerSeminarioPorCodigo", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CodigoSeminario", codigo);

                conexion.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    seminario = new Seminario
                    {
                        CodigoSeminario = (int)dr["CodigoSeminario"],
                        NombreCurso = dr["NombreCurso"].ToString(),
                        HorarioClase = dr["HorarioClase"].ToString(),
                        Capacidad = (int)dr["Capacidad"]
                    };
                }
            }

            return View(seminario);
        }

        [HttpPost]
        public IActionResult RegistrarAsistencia(int codigoSeminario, int codigoEstudiante)
        {
            string cn = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                // 🔹 PASO 2: Verificar capacidad
                int capacidadActual = 0;

                using (SqlConnection conexion = new SqlConnection(cn))
                {
                    SqlCommand cmdCapacidad = new SqlCommand(
                        "SELECT Capacidad FROM Seminario WHERE CodigoSeminario = @Codigo",
                        conexion);

                    cmdCapacidad.Parameters.AddWithValue("@Codigo", codigoSeminario);

                    conexion.Open();
                    capacidadActual = (int)cmdCapacidad.ExecuteScalar();
                }

                if (capacidadActual <= 0)
                {
                    ViewBag.MensajeError = "No hay cupos disponibles para este seminario.";
                    return View("ResultadoRegistro");
                }

                // 🔹 PASO 3: Verificar duplicado
                int existeRegistro = 0;

                using (SqlConnection conexion = new SqlConnection(cn))
                {
                    SqlCommand cmdExiste = new SqlCommand(
                        @"SELECT COUNT(*) 
                  FROM RegistroAsistencia 
                  WHERE CodigoSeminario = @CodigoSeminario 
                    AND CodigoEstudiante = @CodigoEstudiante",
                        conexion);

                    cmdExiste.Parameters.AddWithValue("@CodigoSeminario", codigoSeminario);
                    cmdExiste.Parameters.AddWithValue("@CodigoEstudiante", codigoEstudiante);

                    conexion.Open();
                    existeRegistro = (int)cmdExiste.ExecuteScalar();
                }

                if (existeRegistro > 0)
                {
                    ViewBag.MensajeError = "El estudiante ya está registrado en este seminario.";
                    return View("ResultadoRegistro");
                }

                // 🔹 Registrar asistencia (SP con transacción)
                int numeroRegistro = 0;

                using (SqlConnection conexion = new SqlConnection(cn))
                {
                    SqlCommand cmd = new SqlCommand("sp_RegistrarAsistencia", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CodigoSeminario", codigoSeminario);
                    cmd.Parameters.AddWithValue("@CodigoEstudiante", codigoEstudiante);

                    SqlParameter paramSalida = new SqlParameter("@NumeroRegistro", SqlDbType.Int);
                    paramSalida.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(paramSalida);

                    conexion.Open();
                    cmd.ExecuteNonQuery();

                    numeroRegistro = (int)paramSalida.Value;
                }

                ViewBag.Mensaje = "Registro exitoso. Número de asistencia: " + numeroRegistro;
                return View("ResultadoRegistro");
            }
            catch (Exception ex)
            {
                // 🔴 Captura cualquier error
                ViewBag.MensajeError = "Ocurrió un error al registrar la asistencia.";
                ViewBag.DetalleError = ex.Message;
                return View("ResultadoRegistro");
            }
        }

    }

}