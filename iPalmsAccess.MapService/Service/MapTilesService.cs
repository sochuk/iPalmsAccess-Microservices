namespace iPalmsAccess.MapService.Service
{
    using Microsoft.Data.Sqlite;
    using System.Collections.Generic;
    using System.IO;
    public class MapTilesService
    {
        private readonly string _basePath;

        public MapTilesService(string basePath = "Data/MBTiles")
        {
            _basePath = basePath;
            // Ensure directory exists
            if (!Directory.Exists(_basePath))
            {
                Directory.CreateDirectory(_basePath);
            }
        }

        public IEnumerable<string> GetAvailableEstates()
        {
            var files = Directory.GetFiles(_basePath, "*.mbtiles");
            foreach (var file in files)
            {
                yield return Path.GetFileNameWithoutExtension(file);
            }
        }

        private string GetFilePath(string unitCode)
        {
            var filePath = Path.Combine(_basePath, $"{unitCode}.mbtiles");
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"MBTiles file not found for estate: {unitCode}");
            }
            return filePath;
        }
        public Dictionary<string, string> GetMetadata(string unitCode)
        {
            var filePath = GetFilePath(unitCode);
            var metadata = new Dictionary<string, string>();

            using var connection = new SqliteConnection($"Data Source={filePath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT name, value FROM metadata";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                metadata[reader.GetString(0)] = reader.GetString(1);
            }

            return metadata;
        }

        public byte[]? GetTile(string unitCode, int z, int x, int y)
        {
            var filePath = GetFilePath(unitCode);

            using var connection = new SqliteConnection($"Data Source={filePath}");
            connection.Open();

            // MBTiles uses TMS tile y-axis orientation
            var tmsY = (1 << z) - 1 - y;

            var command = connection.CreateCommand();
            command.CommandText = @"
            SELECT tile_data FROM tiles
            WHERE zoom_level = $z
            AND tile_column = $x
            AND tile_row = $y
            LIMIT 1";

            command.Parameters.AddWithValue("$z", z);
            command.Parameters.AddWithValue("$x", x);
            command.Parameters.AddWithValue("$y", tmsY);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return (byte[])reader["tile_data"];
            }

            return null;
        }


    }
}
