using Football_Two.Models;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Football_Two.Services
{
    public class DataAccess
    {
        private string localHostConnStr = "Server=localhost;Database=Football;Trusted_Connection=True;";
        public DateTime doNotUsePublishDate;

        public DataAccess()
        {
            doNotUsePublishDate = DateTime.Parse("1900-01-01");
        }
        public Task<Game[]> GameQuery(int scheduleYear, int scheduleWeek)
        {
            List<Game> games = new List<Game>();
            try
            {
                using (SqlConnection conn = new SqlConnection(localHostConnStr))
                {
                    SqlCommand cmd = new SqlCommand("GAME_QUERY", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@scheduleYear", scheduleYear);
                    cmd.Parameters.AddWithValue("@scheduleWeek", scheduleWeek);

                    conn.Open();

                    SqlDataReader rdr = cmd.ExecuteReader();

                    if (rdr.HasRows)
                    {
                        while (rdr.Read())
                        {
                            Game game = new Game();
                            game.gameId = rdr.GetInt32("gameId");
                            game.visitingTeamId = rdr.GetInt32("visitingTeamId");
                            game.visitingTeamName = rdr.GetString("visitingTeamName");
                            game.homeTeamId = rdr.GetInt32("homeTeamId");
                            game.homeTeamName = rdr.GetString("homeTeamName");
                            game.stadium = rdr.GetBoolean("stadium");
                            game.datePlayed = DateOnly.FromDateTime(Convert.ToDateTime(rdr.GetDateTime("datePlayed")));
                            game.dayOfWeekPlayed = rdr.GetInt16("dayOfWeekPlayed");

                            if (!(rdr.IsDBNull("visitingTeamScore")))
                            {
                                game.visitingTeamScore = rdr.GetInt16("visitingTeamScore");
                            }
                            if (!(rdr.IsDBNull("homeTeamScore")))
                            {
                                game.homeTeamScore = rdr.GetInt16("homeTeamScore");
                            }

                            //game.scheduleWeek = rdr.GetInt16("scheduleWeek");

                            games.Add(game);
                        }
                    }

                    rdr.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return Task.FromResult(games.ToArray());
        }

        public Task<Game> GameQueryById(int gameId)
        {
            Game selectedGame = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(localHostConnStr))
                {
                    SqlCommand cmd = new SqlCommand("GAME_QUERY_BY_ID", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@gameId", gameId);

                    conn.Open();

                    SqlDataReader rdr = cmd.ExecuteReader();

                    if (rdr.HasRows)
                    {
                        rdr.Read();
                        selectedGame = new Game();
                        selectedGame.gameId = rdr.GetInt32("gameId");
                        selectedGame.visitingTeamId = rdr.GetInt32("visitingTeamId");
                        selectedGame.visitingTeamName = rdr.GetString("visitingTeamName");
                        selectedGame.homeTeamId = rdr.GetInt32("homeTeamId");
                        selectedGame.homeTeamName = rdr.GetString("homeTeamName");
                        selectedGame.stadium = rdr.GetBoolean("stadium");
                        selectedGame.datePlayed = DateOnly.FromDateTime(Convert.ToDateTime(rdr.GetDateTime("datePlayed")));
                        selectedGame.dayOfWeekPlayed = rdr.GetInt16("dayOfWeekPlayed");
                        selectedGame.scheduleYear = rdr.GetInt16("scheduleYear");
                        selectedGame.scheduleWeek = rdr.GetInt16("scheduleWeek");

                        if (!(rdr.IsDBNull("visitingTeamScore")))
                        {
                            selectedGame.visitingTeamScore = rdr.GetInt16("visitingTeamScore");
                        }
                        if (!(rdr.IsDBNull("homeTeamScore")))
                        {
                            selectedGame.homeTeamScore = rdr.GetInt16("homeTeamScore");
                        }
                    }

                    rdr.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return Task.FromResult(selectedGame);
        }

        public int GameIdQuery(string homeTeam, string visitingTeam, DateTime datePlayed)
        {
            int gameId = -1;
            try
            {
                using (SqlConnection conn = new SqlConnection(localHostConnStr))
                {
                    SqlCommand cmd = new SqlCommand("GAME_QUERY_BY_TEAMS_AND_DATE", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@visitingTeam", visitingTeam);
                    cmd.Parameters.AddWithValue("@homeTeam", homeTeam);

                    //DateTime dt = DateTime.ParseExact(datePlayed, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    SqlParameter dtParm = new SqlParameter("@datePlayed", SqlDbType.DateTime);
                    dtParm.Value = datePlayed;
                    cmd.Parameters.Add(dtParm);

                    conn.Open();

                    SqlDataReader rdr = cmd.ExecuteReader();

                    if (rdr.HasRows)
                    {
                        rdr.Read();
                        gameId = rdr.GetInt32("gameId");
                    }

                    rdr.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return gameId;
        }

        public int GameInsert(string homeTeam, string visitorTeam, DateTime datePlayed)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(localHostConnStr))
                {
                    SqlCommand cmd = new SqlCommand("GAMES_INSERT", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@homeTeamName", homeTeam);
                    cmd.Parameters.AddWithValue("@visitorTeamName", visitorTeam);
                    cmd.Parameters.AddWithValue("@dayOfWeekPlayed", (int)(datePlayed.DayOfWeek));


                    //DateTime dt = DateTime.ParseExact(datePlayed, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    SqlParameter dtParm = new SqlParameter("@datePlayed", SqlDbType.DateTime);
                    dtParm.Value = datePlayed.Date.ToShortDateString(); ;
                    cmd.Parameters.Add(dtParm);

                    cmd.Parameters.Add("@gameId", SqlDbType.Int).Direction = ParameterDirection.Output;

                    conn.Open();

                    int rc = cmd.ExecuteNonQuery();
                    int gameId = Convert.ToInt32(cmd.Parameters["@gameId"].Value);

                    conn.Close();

                    return gameId;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public int ScoreUpdate(int gameId, int visitingTeamScore, int homeTeamScore)
        {
            int rc = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(localHostConnStr))
                {
                    SqlCommand cmd = new SqlCommand("SCORE_UPDATE", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@gameId", gameId);
                    cmd.Parameters.AddWithValue("@visitingTeamScore", visitingTeamScore);
                    cmd.Parameters.AddWithValue("@homeTeamScore", homeTeamScore);

                    conn.Open();

                    rc = cmd.ExecuteNonQuery();

                    conn.Close();

                    return rc;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public int BookMakerIdQuery(string key, string title)
        {
            int bookMakerId = -1;

            try
            {
                using (SqlConnection conn = new SqlConnection(localHostConnStr))
                {
                    SqlCommand cmd = new SqlCommand("BOOKMAKERS_QUERY_OR_INSERT", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@bookMakerKey", key);
                    cmd.Parameters.AddWithValue("@bookMakerTitle", title);
                    cmd.Parameters.Add("@bookMakerId", SqlDbType.Int).Direction = ParameterDirection.Output;

                    conn.Open();

                    int rc = cmd.ExecuteNonQuery();
                    bookMakerId = Convert.ToInt32(cmd.Parameters["@bookMakerId"].Value);

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return bookMakerId;
        }

        public void LineByTeamInsert(int gameId, int bookMakerId, string betType, DateTime lastUpdate, Outcome outcome)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(localHostConnStr))
                {
                    SqlCommand cmd = new SqlCommand("LINES_BY_TEAM_INSERT", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@gameId", gameId);
                    cmd.Parameters.AddWithValue("@bookMakerId", bookMakerId);
                    cmd.Parameters.AddWithValue("@teamName", outcome.name);
                    cmd.Parameters.AddWithValue("@price", outcome.price);
                    cmd.Parameters.AddWithValue("@spread", outcome.point);
                    cmd.Parameters.AddWithValue("@betType", betType);

                    //DateTime dt = DateTime.ParseExact(lastUpdate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    SqlParameter dtParm = new SqlParameter("@datePublished", SqlDbType.DateTime);
                    dtParm.Value = lastUpdate;
                    cmd.Parameters.Add(dtParm);

                    conn.Open();

                    int rc = cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public Task<ScheduleYearWeek[]> ScheduleDatesByWeekQuery(int year)
        {
            List<ScheduleYearWeek> scheduleWeeks = new List<ScheduleYearWeek>();
            try
            {
                using (SqlConnection conn = new SqlConnection(localHostConnStr))
                {
                    SqlCommand cmd = new SqlCommand("SCHEDULE_WEEKS_QUERY", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@scheduleYear", year);

                    conn.Open();

                    SqlDataReader rdr = cmd.ExecuteReader();

                    while (rdr.Read())
                    {
                        ScheduleYearWeek sw = new ScheduleYearWeek()
                        { 
                            year = rdr.GetInt32("ScheduleYear"),
                            week = rdr.GetInt32("ScheduleWeek"),
                            startDate = rdr.GetDateTime("StartDate"),
                            endDate = rdr.GetDateTime("EndDate")
                        };
                        scheduleWeeks.Add(sw);
                    }

                    rdr.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return Task.FromResult(scheduleWeeks.ToArray());
        }

        public Task<List<OddLine>> OddsQueryByGame(int gameId)
        {
            List<OddLine> oddsLines = new List<OddLine>();
            try
            {
                using (SqlConnection conn = new SqlConnection(localHostConnStr))
                {
                    SqlCommand cmd = new SqlCommand("ODDS_QUERY_BY_GAME", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@gameId", gameId);

                    conn.Open();

                    SqlDataReader rdr = cmd.ExecuteReader();

                    while (rdr.Read())
                    {
                        OddLine oddLine = new OddLine();
                        oddLine.gameId = gameId;
                        oddLine.linesByTeamId = rdr.GetInt32("linesByTeamId");
                        oddLine.teamId = rdr.GetInt32("teamId");
                        oddLine.teamName = rdr.GetString("teamName");
                        oddLine.bookMakerId = rdr.GetInt32("bookMakerId");
                        oddLine.bookMakerTitle = rdr.GetString("bookieTitle");
                        oddLine.datePublished = (rdr.GetDateTime("datePublished")).Date;
                        oddLine.price = rdr.GetInt16("price");
                        oddLine.spread = rdr.GetDecimal("spread");
                        oddLine.betType = rdr.GetString("betType");
                        oddLine.homeTeamId = rdr.GetInt32("homeTeam");
                        oddLine.homeTeamScore = rdr.GetInt16("homeScore");
                        oddLine.visitingTeamId = rdr.GetInt32("visitingTeam");
                        oddLine.visitingTeamScore = rdr.GetInt16("visitorScore");
                        oddLine.result = rdr.GetDecimal("result");

                        oddsLines.Add(oddLine);
                    }

                    rdr.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return Task.FromResult(oddsLines);
        }

        public List<OddLine> OddsQueryByWeek(int scheduleWeek)
        {
            List<OddLine> oddsLines = new List<OddLine>();
            try
            {
                using (SqlConnection conn = new SqlConnection(localHostConnStr))
                {
                    SqlCommand cmd = new SqlCommand("ODDS_QUERY_BY_WEEK", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@scheduleWeek", scheduleWeek);

                    conn.Open();

                    SqlDataReader rdr = cmd.ExecuteReader();

                    while (rdr.Read())
                    {
                        OddLine oddLine = new OddLine();
                        oddLine.gameId = rdr.GetInt32("gameId");
                        oddLine.linesByTeamId = rdr.GetInt32("linesByTeamId");
                        oddLine.teamId = rdr.GetInt32("teamId");
                        oddLine.teamName = rdr.GetString("teamName");
                        oddLine.bookMakerId = rdr.GetInt32("bookMakerId");
                        oddLine.bookMakerTitle = rdr.GetString("bookieTitle");
                        oddLine.datePublished = (rdr.GetDateTime("datePublished")).Date;
                        oddLine.price = rdr.GetInt16("price");
                        oddLine.spread = rdr.GetDecimal("spread");
                        oddLine.betType = rdr.GetString("betType");
                        oddLine.homeTeamId = rdr.GetInt32("homeTeam");
                        oddLine.homeTeamScore = rdr.GetInt16("homeScore");
                        oddLine.visitingTeamId = rdr.GetInt32("visitingTeam");
                        oddLine.visitingTeamScore = rdr.GetInt16("visitorScore");
                        oddLine.result = rdr.GetDecimal("result");

                        oddsLines.Add(oddLine);
                    }

                    rdr.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return oddsLines;
        }
    }
}
