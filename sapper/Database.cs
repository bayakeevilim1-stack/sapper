using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace sapper
{
    public static class Database
    {
        // подставьте свой пароль от MySQL
        const string ConnStr =
            "Server=localhost;Port=3306;Database=saper;Uid=root;Pwd=ВАШ_ПАРОЛЬ;CharSet=utf8mb4;";

        // находит игрока по имени или создаёт нового, возвращает его id
        public static int GetOrCreatePlayer(string name)
        {
            using (var con = new MySqlConnection(ConnStr))
            {
                con.Open();

                using (var cmd = new MySqlCommand(
                    "INSERT IGNORE INTO players(username) VALUES(@n)", con))
                {
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new MySqlCommand(
                    "SELECT id FROM players WHERE username = @n", con))
                {
                    cmd.Parameters.AddWithValue("@n", name);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void SaveGame(int playerId, string level, int seconds, bool won)
        {
            using (var con = new MySqlConnection(ConnStr))
            {
                con.Open();
                using (var cmd = new MySqlCommand(
                    "INSERT INTO games(player_id, level, seconds, won) " +
                    "VALUES(@p, @l, @s, @w)", con))
                {
                    cmd.Parameters.AddWithValue("@p", playerId);
                    cmd.Parameters.AddWithValue("@l", level);
                    cmd.Parameters.AddWithValue("@s", seconds);
                    cmd.Parameters.AddWithValue("@w", won ? 1 : 0);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // личная статистика по уровням
        public static DataTable GetPlayerStats(int playerId)
        {
            return Query(
                "SELECT level AS 'Уровень', COUNT(*) AS 'Игр', " +
                "SUM(won) AS 'Побед', " +
                "MIN(CASE WHEN won = 1 THEN seconds END) AS 'Лучшее время, с' " +
                "FROM games WHERE player_id = @p GROUP BY level",
                new MySqlParameter("@p", playerId));
        }

        // таблица рекордов: лучшее время побед каждого игрока по уровням
        public static DataTable GetLeaderboard()
        {
            return Query(
                "SELECT g.level AS 'Уровень', p.username AS 'Игрок', " +
                "MIN(g.seconds) AS 'Лучшее время, с', COUNT(*) AS 'Побед' " +
                "FROM games g JOIN players p ON p.id = g.player_id " +
                "WHERE g.won = 1 " +
                "GROUP BY g.level, p.id, p.username " +
                "ORDER BY g.level, MIN(g.seconds)");
        }

        static DataTable Query(string sql, params MySqlParameter[] prms)
        {
            var table = new DataTable();
            using (var con = new MySqlConnection(ConnStr))
            using (var cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(prms);
                new MySqlDataAdapter(cmd).Fill(table);
            }
            return table;
        }
    }
}