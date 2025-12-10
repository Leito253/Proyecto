using Libribook.DTOs;
using Libribook.Modelos.Entidades;
using Libribook.Mappers;
using MySql.Data.MySqlClient;

namespace Libribook.Services
{
    public class ReseñaService
    {
        private readonly string _connectionString;

        public ReseñaService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public ReseñaDTO CrearReseña(ReseñaCreateDTO dto)
        {
            var reseña = ReseñaMapper.ToModel(dto);

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            // Insertando la reseña (escapando identificadores con backticks por si contienen acentos)
            var insertCmd = new MySqlCommand(@"
                INSERT INTO `Reseñas` (`UsuarioId`, `LibroId`, `Comentario`, `Calificacion`, `FechaReseña`)
                VALUES (@UsuarioId, @LibroId, @Comentario, @Calificacion, @FechaReseña);
            ", conn);

            insertCmd.Parameters.AddWithValue("@UsuarioId", reseña.UsuarioId);
            insertCmd.Parameters.AddWithValue("@LibroId", reseña.LibroId);
            insertCmd.Parameters.AddWithValue("@Comentario", reseña.Comentario);
            insertCmd.Parameters.AddWithValue("@Calificacion", reseña.Calificacion);
            insertCmd.Parameters.AddWithValue("@FechaReseña", reseña.FechaReseña);

            // Ejecuta el INSERT
            insertCmd.ExecuteNonQuery();

            // Recupera el id generado por la última inserción en esta conexión
            using var idCmd = new MySqlCommand("SELECT LAST_INSERT_ID()", conn);
            reseña.Id = Convert.ToInt32(idCmd.ExecuteScalar());

            return ReseñaMapper.ToDTO(reseña);
        }

        public List<ReseñaDTO> ObtenerPorLibro(int libroId)
        {
            var lista = new List<ReseñaDTO>();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            var cmd = new MySqlCommand(
                "SELECT * FROM Reseñas WHERE LibroId = @LibroId ORDER BY FechaReseña DESC",
                conn
            );

            cmd.Parameters.AddWithValue("@LibroId", libroId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var reseña = new Reseña
                {
                    Id = reader.GetInt32("Id"),
                    UsuarioId = reader.GetInt32("UsuarioId"),
                    LibroId = reader.GetInt32("LibroId"),
                    Comentario = reader.GetString("Comentario"),
                    Calificacion = reader.GetInt32("Calificacion"),
                    FechaReseña = reader.GetDateTime("FechaReseña")
                };

                lista.Add(ReseñaMapper.ToDTO(reseña));
            }

            return lista;
        }

        public bool EditarReseña(int userId, ReseñaUpdateDTO dto)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            var checkCmd = new MySqlCommand(
                "SELECT UsuarioId FROM Reseñas WHERE Id=@Id",
                conn
            );

            checkCmd.Parameters.AddWithValue("@Id", dto.Id);

            var result = checkCmd.ExecuteScalar();

            if (result == null || Convert.ToInt32(result) != userId)
                throw new Exception("No puedes editar esta reseña.");

            var cmd = new MySqlCommand(@"
                UPDATE Reseñas 
                SET Comentario=@Comentario, Calificacion=@Calificacion
                WHERE Id=@Id
            ", conn);

            cmd.Parameters.AddWithValue("@Id", dto.Id);
            cmd.Parameters.AddWithValue("@Comentario", dto.Comentario);
            cmd.Parameters.AddWithValue("@Calificacion", dto.Calificacion);

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
