-- Insert all 20 EuroLeague teams into TTeam
-- Icon path is relative to wwwroot/assets/images/teams/

DECLARE @CreatedBy VARCHAR(50) = '2D994B14-CAA8-EF11-B183-04421A531159'

INSERT INTO [dbo].[TTeam] ([Name], [ShortName], [Icon], [CreatedBy], [LastUpdatedBy])
VALUES
    ('Anadolu Efes Istanbul', 'Efes', 'euroleague/anadolu-efes-istanbul.png', @CreatedBy, @CreatedBy),
    ('AS Monaco', 'Monaco', 'euroleague/as-monaco.png', @CreatedBy, @CreatedBy),
    ('Crvena Zvezda Belgrade', 'Zvezda', 'euroleague/crvena-zvezda-belgrade.png', @CreatedBy, @CreatedBy),
    ('Dubai Basketball', 'Dubai', 'euroleague/dubai-basketball.png', @CreatedBy, @CreatedBy),
    ('EA7 Emporio Armani Milan', 'Milan', 'euroleague/ea7-emporio-armani-milan.png', @CreatedBy, @CreatedBy),
    ('FC Barcelona', 'Barcelona', 'euroleague/fc-barcelona.png', @CreatedBy, @CreatedBy),
    ('FC Bayern Munich', 'Bayern', 'euroleague/fc-bayern-munich.png', @CreatedBy, @CreatedBy),
    ('Fenerbahce Beko Istanbul', 'Fenerbahce', 'euroleague/fenerbahce-beko-istanbul.png', @CreatedBy, @CreatedBy),
    ('Hapoel IBI Tel Aviv', 'Hapoel', 'euroleague/hapoel-ibi-tel-aviv.png', @CreatedBy, @CreatedBy),
    ('Baskonia Vitoria-Gasteiz', 'Baskonia', 'euroleague/baskonia-vitoria-gasteiz.png', @CreatedBy, @CreatedBy),
    ('LDLC ASVEL Villeurbanne', 'ASVEL', 'euroleague/ldlc-asvel-villeurbanne.png', @CreatedBy, @CreatedBy),
    ('Maccabi Tel Aviv', 'Maccabi', 'euroleague/maccabi-tel-aviv.png', @CreatedBy, @CreatedBy),
    ('Olympiacos Piraeus', 'Olympiacos', 'euroleague/olympiacos-piraeus.png', @CreatedBy, @CreatedBy),
    ('Panathinaikos Athens', 'Panathinaikos', 'euroleague/panathinaikos-athens.png', @CreatedBy, @CreatedBy),
    ('Paris Basketball', 'Paris', 'euroleague/paris-basketball.png', @CreatedBy, @CreatedBy),
    ('Partizan Belgrade', 'Partizan', 'euroleague/partizan-belgrade.png', @CreatedBy, @CreatedBy),
    ('Real Madrid', 'Real Madrid', 'euroleague/real-madrid.png', @CreatedBy, @CreatedBy),
    ('Valencia Basket', 'Valencia', 'euroleague/valencia-basket.png', @CreatedBy, @CreatedBy),
    ('Virtus Bologna', 'Virtus', 'euroleague/virtus-bologna.png', @CreatedBy, @CreatedBy),
    ('Zalgiris Kaunas', 'Zalgiris', 'euroleague/zalgiris-kaunas.png', @CreatedBy, @CreatedBy)
