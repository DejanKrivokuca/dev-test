-- Insert all 32 NHL teams into TTeam
-- Icon path is relative to wwwroot/assets/images/teams/

DECLARE @CreatedBy VARCHAR(50) = '2D994B14-CAA8-EF11-B183-04421A531159'

INSERT INTO [dbo].[TTeam] ([Name], [ShortName], [Icon], [CreatedBy], [LastUpdatedBy])
VALUES
    ('Anaheim Ducks', 'Ducks', 'nhl/anaheim-ducks.svg', @CreatedBy, @CreatedBy),
    ('Boston Bruins', 'Bruins', 'nhl/boston-bruins.svg', @CreatedBy, @CreatedBy),
    ('Buffalo Sabres', 'Sabres', 'nhl/buffalo-sabres.svg', @CreatedBy, @CreatedBy),
    ('Calgary Flames', 'Flames', 'nhl/calgary-flames.svg', @CreatedBy, @CreatedBy),
    ('Carolina Hurricanes', 'Hurricanes', 'nhl/carolina-hurricanes.svg', @CreatedBy, @CreatedBy),
    ('Chicago Blackhawks', 'Blackhawks', 'nhl/chicago-blackhawks.svg', @CreatedBy, @CreatedBy),
    ('Colorado Avalanche', 'Avalanche', 'nhl/colorado-avalanche.svg', @CreatedBy, @CreatedBy),
    ('Columbus Blue Jackets', 'Blue Jackets', 'nhl/columbus-blue-jackets.svg', @CreatedBy, @CreatedBy),
    ('Dallas Stars', 'Stars', 'nhl/dallas-stars.svg', @CreatedBy, @CreatedBy),
    ('Detroit Red Wings', 'Red Wings', 'nhl/detroit-red-wings.svg', @CreatedBy, @CreatedBy),
    ('Edmonton Oilers', 'Oilers', 'nhl/edmonton-oilers.svg', @CreatedBy, @CreatedBy),
    ('Florida Panthers', 'Panthers', 'nhl/florida-panthers.svg', @CreatedBy, @CreatedBy),
    ('Los Angeles Kings', 'Kings', 'nhl/los-angeles-kings.svg', @CreatedBy, @CreatedBy),
    ('Minnesota Wild', 'Wild', 'nhl/minnesota-wild.svg', @CreatedBy, @CreatedBy),
    ('Montreal Canadiens', 'Canadiens', 'nhl/montreal-canadiens.svg', @CreatedBy, @CreatedBy),
    ('Nashville Predators', 'Predators', 'nhl/nashville-predators.svg', @CreatedBy, @CreatedBy),
    ('New Jersey Devils', 'Devils', 'nhl/new-jersey-devils.svg', @CreatedBy, @CreatedBy),
    ('New York Islanders', 'Islanders', 'nhl/new-york-islanders.svg', @CreatedBy, @CreatedBy),
    ('New York Rangers', 'Rangers', 'nhl/new-york-rangers.svg', @CreatedBy, @CreatedBy),
    ('Ottawa Senators', 'Senators', 'nhl/ottawa-senators.svg', @CreatedBy, @CreatedBy),
    ('Philadelphia Flyers', 'Flyers', 'nhl/philadelphia-flyers.svg', @CreatedBy, @CreatedBy),
    ('Pittsburgh Penguins', 'Penguins', 'nhl/pittsburgh-penguins.svg', @CreatedBy, @CreatedBy),
    ('San Jose Sharks', 'Sharks', 'nhl/san-jose-sharks.svg', @CreatedBy, @CreatedBy),
    ('Seattle Kraken', 'Kraken', 'nhl/seattle-kraken.svg', @CreatedBy, @CreatedBy),
    ('St. Louis Blues', 'Blues', 'nhl/st-louis-blues.svg', @CreatedBy, @CreatedBy),
    ('Tampa Bay Lightning', 'Lightning', 'nhl/tampa-bay-lightning.svg', @CreatedBy, @CreatedBy),
    ('Toronto Maple Leafs', 'Maple Leafs', 'nhl/toronto-maple-leafs.svg', @CreatedBy, @CreatedBy),
    ('Utah Mammoth', 'Mammoth', 'nhl/utah-mammoth.svg', @CreatedBy, @CreatedBy),
    ('Vancouver Canucks', 'Canucks', 'nhl/vancouver-canucks.svg', @CreatedBy, @CreatedBy),
    ('Vegas Golden Knights', 'Golden Knights', 'nhl/vegas-golden-knights.svg', @CreatedBy, @CreatedBy),
    ('Washington Capitals', 'Capitals', 'nhl/washington-capitals.svg', @CreatedBy, @CreatedBy),
    ('Winnipeg Jets', 'Jets', 'nhl/winnipeg-jets.svg', @CreatedBy, @CreatedBy)
