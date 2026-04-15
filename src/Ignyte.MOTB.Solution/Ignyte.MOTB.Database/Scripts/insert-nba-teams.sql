-- Insert all 30 NBA teams into TTeam
-- Icon path is relative to wwwroot/assets/images/teams/

DECLARE @CreatedBy VARCHAR(50) = '2D994B14-CAA8-EF11-B183-04421A531159'

INSERT INTO [dbo].[TTeam] ([Name], [ShortName], [Icon], [CreatedBy], [LastUpdatedBy])
VALUES
    ('Atlanta Hawks', 'Hawks', 'nba/atlanta-hawks.png', @CreatedBy, @CreatedBy),
    ('Boston Celtics', 'Celtics', 'nba/boston-celtics.png', @CreatedBy, @CreatedBy),
    ('Brooklyn Nets', 'Nets', 'nba/brooklyn-nets.png', @CreatedBy, @CreatedBy),
    ('Charlotte Hornets', 'Hornets', 'nba/charlotte-hornets.png', @CreatedBy, @CreatedBy),
    ('Chicago Bulls', 'Bulls', 'nba/chicago-bulls.png', @CreatedBy, @CreatedBy),
    ('Cleveland Cavaliers', 'Cavaliers', 'nba/cleveland-cavaliers.png', @CreatedBy, @CreatedBy),
    ('Dallas Mavericks', 'Mavericks', 'nba/dallas-mavericks.png', @CreatedBy, @CreatedBy),
    ('Denver Nuggets', 'Nuggets', 'nba/denver-nuggets.png', @CreatedBy, @CreatedBy),
    ('Detroit Pistons', 'Pistons', 'nba/detroit-pistons.png', @CreatedBy, @CreatedBy),
    ('Golden State Warriors', 'Warriors', 'nba/golden-state-warriors.png', @CreatedBy, @CreatedBy),
    ('Houston Rockets', 'Rockets', 'nba/houston-rockets.png', @CreatedBy, @CreatedBy),
    ('Indiana Pacers', 'Pacers', 'nba/indiana-pacers.png', @CreatedBy, @CreatedBy),
    ('Los Angeles Clippers', 'Clippers', 'nba/los-angeles-clippers.png', @CreatedBy, @CreatedBy),
    ('Los Angeles Lakers', 'Lakers', 'nba/los-angeles-lakers.png', @CreatedBy, @CreatedBy),
    ('Memphis Grizzlies', 'Grizzlies', 'nba/memphis-grizzlies.png', @CreatedBy, @CreatedBy),
    ('Miami Heat', 'Heat', 'nba/miami-heat.png', @CreatedBy, @CreatedBy),
    ('Milwaukee Bucks', 'Bucks', 'nba/milwaukee-bucks.png', @CreatedBy, @CreatedBy),
    ('Minnesota Timberwolves', 'Timberwolves', 'nba/minnesota-timberwolves.png', @CreatedBy, @CreatedBy),
    ('New Orleans Pelicans', 'Pelicans', 'nba/new-orleans-pelicans.png', @CreatedBy, @CreatedBy),
    ('New York Knicks', 'Knicks', 'nba/new-york-knicks.png', @CreatedBy, @CreatedBy),
    ('Oklahoma City Thunder', 'Thunder', 'nba/oklahoma-city-thunder.png', @CreatedBy, @CreatedBy),
    ('Orlando Magic', 'Magic', 'nba/orlando-magic.png', @CreatedBy, @CreatedBy),
    ('Philadelphia 76ers', '76ers', 'nba/philadelphia-76ers.png', @CreatedBy, @CreatedBy),
    ('Phoenix Suns', 'Suns', 'nba/phoenix-suns.png', @CreatedBy, @CreatedBy),
    ('Portland Trail Blazers', 'Trail Blazers', 'nba/portland-trail-blazers.png', @CreatedBy, @CreatedBy),
    ('Sacramento Kings', 'Kings', 'nba/sacramento-kings.png', @CreatedBy, @CreatedBy),
    ('San Antonio Spurs', 'Spurs', 'nba/san-antonio-spurs.png', @CreatedBy, @CreatedBy),
    ('Toronto Raptors', 'Raptors', 'nba/toronto-raptors.png', @CreatedBy, @CreatedBy),
    ('Utah Jazz', 'Jazz', 'nba/utah-jazz.png', @CreatedBy, @CreatedBy),
    ('Washington Wizards', 'Wizards', 'nba/washington-wizards.png', @CreatedBy, @CreatedBy)
