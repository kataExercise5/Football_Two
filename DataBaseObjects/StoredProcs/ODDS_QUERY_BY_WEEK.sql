CREATE PROCEDURE [dbo].[ODDS_QUERY_BY_WEEK]
	@scheduleYear int,
	@scheduleWeek int
AS
BEGIN
	SET NOCOUNT ON;
	
	SELECT
		g.gameId, b.linesByTeamId, b.teamId as teamId, '' as teamName, 
		b.bookMakerId as bookMakerId, '' as bookieTitle,
		b.datePublished, b.price, b.spread, b.betType,
		g.homeTeam, g.homeScore, g.visitingTeam, g.visitorScore, b.result

	FROM games g
	JOIN LinesByTeam b on b.gameId = g.gameId
	WHERE scheduleWeek = @scheduleYear AND scheduleWeek = @scheduleWeek;

END