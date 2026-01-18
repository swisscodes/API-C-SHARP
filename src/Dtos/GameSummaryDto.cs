namespace GameStoreApi.Dtos;

public record GameSummaryDto(
    int Id,
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);

public class GameData
{
    public static List<GameSummaryDto> Games { get; } =
    [
        new(1, "The Legend of Zelda: Breath of the Wild", "Action-Adventure", 59.99m, new DateOnly(2017, 3, 3) ),
        new(2, "God of War", "Action", 49.99m, new DateOnly(2018, 4, 20) ),
        new(3, "Red Dead Redemption 2", "Action-Adventure", 39.99m, new DateOnly(2018, 10, 26) ),
        new(4, "Minecraft", "Sandbox", 26.95m, new DateOnly(2011, 11, 18) ),
        new(5, "The Witcher 3: Wild Hunt", "RPG", 29.99m, new DateOnly(2015, 5, 19) )
    ];
}
