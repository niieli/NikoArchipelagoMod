using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NikoArchipelago.Archipelago;

public class Location(long id, string flag, int level, Vector3 position = default)
{
    public long ID { get; set; } = id;
    public string Flag { get; set; } = flag;
    public int Level { get; set; } = level;
    public Vector3 Position { get; set; } = position;
}

public static class Locations
{
    private const long BaseID = 598_145_444_000;

    public enum Level
    {
        Home = 0,
        HairballCity = 1,
        TurbineTown = 2,
        SalmonCreekForest = 3,
        PublicPool = 4,
        Bathhouse = 5,
        TadpoleHq = 6,
        GarysGarden = 23
    }
    
    public static readonly Dictionary<long, Location> CoinLocations = new()
    {
    // Home
    { BaseID + 0, new Location(BaseID + 0, "Fetch", 0, new Vector3()) },

    // Hairball City
    { BaseID + 3, new Location(BaseID + 3, "volley", 1, new Vector3(6.96f, 1.79f, -49.37f) ) },
    { BaseID + 4, new Location(BaseID + 4, "Dustan", 1, new Vector3(-91.10f, 26.73f, 81.77f) ) },
    { BaseID + 5, new Location(BaseID + 5, "flowerPuzzle", 1) },
    { BaseID + 6, new Location(BaseID + 6, "main", 1, new Vector3(434.37f, -300.08f, 932.11f) ) },
    { BaseID + 7, new Location(BaseID + 7, "fishing", 1, new Vector3(-60.46f, 9.41f, 20.38f) ) },
    { BaseID + 8, new Location(BaseID + 8, "bug", 1, new Vector3(16.62f, 12.15f, 16.73f) ) },
    { BaseID + 9, new Location(BaseID + 9, "graffiti", 1) },
    { BaseID + 10, new Location(BaseID + 10, "hamsterball", 1, new Vector3(35.97f, 8.36f, -8.58f) ) },
    { BaseID + 11, new Location(BaseID + 11, "cassetteCoin", 1) },
    { BaseID + 12, new Location(BaseID + 12, "cassetteCoin2", 1) },
    { BaseID + 13, new Location(BaseID + 13, "gamerQuest", 1) },
    { BaseID + 14, new Location(BaseID + 14, "arcadeBone", 1, new Vector3(-33.98f, 5996.29f, 36.73f) ) },
    { BaseID + 15, new Location(BaseID + 15, "arcade", 1, new Vector3(-14.36f, 5991.58f, 23.84f) ) }, //TODO: Check if this is the correct position otherwise swap
    { BaseID + 16, new Location(BaseID + 16, "carrynojump", 1, new Vector3(3.85f, -15.14f, 280.63f) ) },

    // Turbine Town
    { BaseID + 17, new Location(BaseID + 17, "fishing", 2) },
    { BaseID + 18, new Location(BaseID + 18, "volley", 2) },
    { BaseID + 19, new Location(BaseID + 19, "flowerPuzzle", 2) },
    { BaseID + 20, new Location(BaseID + 20, "main", 2) },
    { BaseID + 21, new Location(BaseID + 21, "bug", 2) },
    { BaseID + 22, new Location(BaseID + 22, "Dustan", 2) },
    { BaseID + 23, new Location(BaseID + 23, "cassetteCoin", 2) },
    { BaseID + 24, new Location(BaseID + 24, "cassetteCoin2", 2) },
    { BaseID + 25, new Location(BaseID + 25, "arcadeBone", 2) },
    { BaseID + 26, new Location(BaseID + 26, "arcade", 2) },
    { BaseID + 27, new Location(BaseID + 27, "carrynojump", 2) },

    // Salmon Creek Forest
    { BaseID + 28, new Location(BaseID + 28, "main", 3) },
    { BaseID + 29, new Location(BaseID + 29, "cassetteCoin", 3) },
    { BaseID + 30, new Location(BaseID + 30, "Dustan", 3) },
    { BaseID + 31, new Location(BaseID + 31, "hamsterball", 3) },
    { BaseID + 32, new Location(BaseID + 32, "arcadeBone", 3) },
    { BaseID + 33, new Location(BaseID + 33, "tree", 3) },
    { BaseID + 34, new Location(BaseID + 34, "bug", 3) },
    { BaseID + 35, new Location(BaseID + 35, "behindWaterfall", 3) },
    { BaseID + 36, new Location(BaseID + 36, "volley", 3) },
    { BaseID + 37, new Location(BaseID + 37, "flowerPuzzle", 3) },
    { BaseID + 38, new Location(BaseID + 38, "graffiti", 3) },
    { BaseID + 39, new Location(BaseID + 39, "cassetteCoin2", 3) },
    { BaseID + 40, new Location(BaseID + 40, "fishing", 3) },
    { BaseID + 41, new Location(BaseID + 41, "gamerQuest", 3) },
    { BaseID + 42, new Location(BaseID + 42, "arcade", 3) },
    { BaseID + 43, new Location(BaseID + 43, "carrynojump", 3) },

    // Public Pool
    { BaseID + 44, new Location(BaseID + 44, "2D", 4) },
    { BaseID + 45, new Location(BaseID + 45, "cassetteCoin2", 4) },
    { BaseID + 46, new Location(BaseID + 46, "arcadeBone", 4) },
    { BaseID + 47, new Location(BaseID + 47, "arcade", 4) },
    { BaseID + 48, new Location(BaseID + 48, "fishing", 4) },
    { BaseID + 49, new Location(BaseID + 49, "main", 4) },
    { BaseID + 50, new Location(BaseID + 50, "volley", 4) },
    { BaseID + 51, new Location(BaseID + 51, "bug", 4) },
    { BaseID + 52, new Location(BaseID + 52, "cassetteCoin", 4) },
    { BaseID + 53, new Location(BaseID + 53, "flowerPuzzle", 4) },

    // Bathhouse
    { BaseID + 54, new Location(BaseID + 54, "carrynojump", 5) },
    { BaseID + 55, new Location(BaseID + 55, "hamsterball", 5) },
    { BaseID + 56, new Location(BaseID + 56, "main", 5) },
    { BaseID + 57, new Location(BaseID + 57, "graffiti", 5) },
    { BaseID + 58, new Location(BaseID + 58, "cassetteCoin", 5) },
    { BaseID + 59, new Location(BaseID + 59, "cassetteCoin2", 5) },
    { BaseID + 60, new Location(BaseID + 60, "Dustan", 5) },
    { BaseID + 61, new Location(BaseID + 61, "volley", 5) },
    { BaseID + 62, new Location(BaseID + 62, "gamerQuest", 5) },
    { BaseID + 63, new Location(BaseID + 63, "fishing", 5) },
    { BaseID + 64, new Location(BaseID + 64, "bug", 5) },
    { BaseID + 65, new Location(BaseID + 65, "flowerPuzzle", 5) },
    { BaseID + 66, new Location(BaseID + 66, "arcadeBone", 5) },
    { BaseID + 67, new Location(BaseID + 67, "arcade", 5) },

    // Tadpole HQ
    { BaseID + 68, new Location(BaseID + 68, "cassetteCoin2", 6) },
    { BaseID + 69, new Location(BaseID + 69, "cassetteCoin", 6) },
    { BaseID + 70, new Location(BaseID + 70, "main", 6) },
    { BaseID + 71, new Location(BaseID + 71, "volley", 6) },
    { BaseID + 72, new Location(BaseID + 72, "fishing", 6) },
    { BaseID + 73, new Location(BaseID + 73, "flowerPuzzle", 6) },
    { BaseID + 74, new Location(BaseID + 74, "arcade", 6) },
    { BaseID + 75, new Location(BaseID + 75, "bug", 6) },
    { BaseID + 76, new Location(BaseID + 76, "carrynojump", 6) },
    { BaseID + 77, new Location(BaseID + 77, "arcadeBone", 6) },
    };

    public static readonly Dictionary<long, Location> CassetteLocations = new()
    { 
    // Hairball City
    { BaseID + 100, new Location(BaseID + 100, "casHairballCity0", 1) },
    { BaseID + 101, new Location(BaseID + 101, "casHairballCity1", 1) },
    { BaseID + 102, new Location(BaseID + 102, "casHairballCity2", 1) },
    { BaseID + 103, new Location(BaseID + 103, "casHairballCity3", 1) },
    { BaseID + 104, new Location(BaseID + 104, "casHairballCity4", 1) },
    { BaseID + 105, new Location(BaseID + 105, "casHairballCity5", 1) },
    { BaseID + 106, new Location(BaseID + 106, "casHairballCity6", 1) },
    { BaseID + 107, new Location(BaseID + 107, "casHairballCity7", 1) },
    { BaseID + 108, new Location(BaseID + 108, "casHairballCity8", 1) },
    { BaseID + 109, new Location(BaseID + 109, "casHairballCity9", 1) },

    // Turbine Town
    { BaseID + 111, new Location(BaseID + 111, "Cassette", 2) },
    { BaseID + 112, new Location(BaseID + 112, "Cassette (1)", 2) },
    { BaseID + 113, new Location(BaseID + 113, "Cassette (2)", 2) },
    { BaseID + 114, new Location(BaseID + 114, "Cassette (3)", 2) },
    { BaseID + 115, new Location(BaseID + 115, "Cassette (4)", 2) },
    { BaseID + 116, new Location(BaseID + 116, "Cassette (5)", 2) },
    { BaseID + 117, new Location(BaseID + 117, "Cassette (6)", 2) },
    { BaseID + 118, new Location(BaseID + 118, "Cassette (7)", 2) },
    { BaseID + 119, new Location(BaseID + 119, "Cassette (8)", 2) },
    { BaseID + 120, new Location(BaseID + 120, "Cassette (9)", 2) },

    // Salmon Creek Forest
    { BaseID + 122, new Location(BaseID + 122, "Cassette", 3) },
    { BaseID + 123, new Location(BaseID + 123, "Cassette (1)", 3) },
    { BaseID + 124, new Location(BaseID + 124, "Cassette (2)", 3) },
    { BaseID + 125, new Location(BaseID + 125, "Cassette (3)", 3) },
    { BaseID + 126, new Location(BaseID + 126, "Cassette (4)", 3) },
    { BaseID + 127, new Location(BaseID + 127, "Cassette (5)", 3) },
    { BaseID + 128, new Location(BaseID + 128, "Cassette (6)", 3) },
    { BaseID + 129, new Location(BaseID + 129, "Cassette (7)", 3) },
    { BaseID + 130, new Location(BaseID + 130, "Cassette (8)", 3) },
    { BaseID + 131, new Location(BaseID + 131, "Cassette (9)", 3) },
    { BaseID + 132, new Location(BaseID + 132, "Cassette (10)", 3) },
    
    // Public Pool
    { BaseID + 134, new Location(BaseID + 134, "Cassette", 4) },
    { BaseID + 135, new Location(BaseID + 135, "Cassette (1)", 4) },
    { BaseID + 136, new Location(BaseID + 136, "Cassette (2)", 4) },
    { BaseID + 137, new Location(BaseID + 137, "Cassette (3)", 4) },
    { BaseID + 138, new Location(BaseID + 138, "Cassette (4)", 4) },
    { BaseID + 139, new Location(BaseID + 139, "Cassette (5)", 4) },
    { BaseID + 140, new Location(BaseID + 140, "Cassette (6)", 4) },
    { BaseID + 141, new Location(BaseID + 141, "Cassette (7)", 4) },
    { BaseID + 142, new Location(BaseID + 142, "Cassette (8)", 4) },
    { BaseID + 143, new Location(BaseID + 143, "Cassette (9)", 4) },

    // Bathhouse
    { BaseID + 145, new Location(BaseID + 145, "Cassette", 5) },
    { BaseID + 146, new Location(BaseID + 146, "Cassette (1)", 5) },
    { BaseID + 147, new Location(BaseID + 147, "Cassette (2)", 5) },
    { BaseID + 148, new Location(BaseID + 148, "Cassette (3)", 5) },
    { BaseID + 149, new Location(BaseID + 149, "Cassette (4)", 5) },
    { BaseID + 150, new Location(BaseID + 150, "Cassette (5)", 5) },
    { BaseID + 151, new Location(BaseID + 151, "Cassette (6)", 5) },
    { BaseID + 152, new Location(BaseID + 152, "Cassette (7)", 5) },
    { BaseID + 153, new Location(BaseID + 153, "Cassette (8)", 5) },
    { BaseID + 154, new Location(BaseID + 154, "Cassette (9)", 5) },

    // Tadpole HQ
    { BaseID + 156, new Location(BaseID + 156, "Cassette", 6) },
    { BaseID + 157, new Location(BaseID + 157, "Cassette (1)", 6) },
    { BaseID + 158, new Location(BaseID + 158, "Cassette (2)", 6) },
    { BaseID + 159, new Location(BaseID + 159, "Cassette (3)", 6) },
    { BaseID + 160, new Location(BaseID + 160, "Cassette (4)", 6) },
    { BaseID + 161, new Location(BaseID + 161, "Cassette (5)", 6) },
    { BaseID + 162, new Location(BaseID + 162, "Cassette (6)", 6) },
    { BaseID + 163, new Location(BaseID + 163, "Cassette (7)", 6) },
    { BaseID + 164, new Location(BaseID + 164, "Cassette (8)", 6) },
    { BaseID + 165, new Location(BaseID + 165, "Cassette (9)", 6) },
}; 
    public static readonly Dictionary<long, Location> LetterLocations = new()
    {
        { BaseID + 80, new Location(BaseID + 80, "letter12", 0) },
        { BaseID + 81, new Location(BaseID + 81, "letter7", 1) },
        { BaseID + 82, new Location(BaseID + 82, "letter1", 1) },
        { BaseID + 83, new Location(BaseID + 83, "letter2", 2) },
        { BaseID + 84, new Location(BaseID + 84, "letter8", 2) },
        { BaseID + 85, new Location(BaseID + 85, "letter9", 3) },
        { BaseID + 86, new Location(BaseID + 86, "letter3", 3) },
        { BaseID + 87, new Location(BaseID + 87, "letter10", 4) },
        { BaseID + 88, new Location(BaseID + 88, "letter4", 4) }, 
        { BaseID + 89, new Location(BaseID + 89, "letter11", 5) },
        { BaseID + 90, new Location(BaseID + 90, "letter5", 5) }, 
        { BaseID + 250, new Location(BaseID + 250, "letter6", 6) },
    };
    
    public static readonly Dictionary<long, Location> KeyLocations = new()
    {
        { BaseID + 91, new Location(BaseID + 91, "containerKey", 2) },
        { BaseID + 92, new Location(BaseID + 92, "parasolKey", 2) },
        { BaseID + 93, new Location(BaseID + 93, "1Key", 3) },
        { BaseID + 94, new Location(BaseID + 94, "2Key", 3) },
        { BaseID + 95, new Location(BaseID + 95, "3Key", 3) },
        { BaseID + 96, new Location(BaseID + 96, "testKey", 4) },
        { BaseID + 97, new Location(BaseID + 97, "ontoriiKey", 5) },
        { BaseID + 98, new Location(BaseID + 98, "inpuzzleKey", 5) },
        { BaseID + 99, new Location(BaseID + 99, "underfloorKey", 5) }, 
    };
    
    public static readonly Dictionary<long, Location> GeneralLocations = new()
    {
        { BaseID + 166, new Location(BaseID + 166, "SecretMove Obtained", 6) },
        { BaseID + 167, new Location(BaseID + 167, "CL1 Obtained", 3) },
        { BaseID + 168, new Location(BaseID + 168, "CL2 Obtained", 6) },
    };
    
    public static readonly Dictionary<long, Location> AchievementsLocations = new()
    {
        { BaseID + 176, new Location(BaseID + 176, "FROG_FAN", 6) },
        { BaseID + 177, new Location(BaseID + 177, "EMLOYEE_OF_THE_MONTH", 6) },
        { BaseID + 178, new Location(BaseID + 178, "BOTTLED_UP", 6) },
        { BaseID + 179, new Location(BaseID + 179, "SNAIL_FASHION_SHOW", 6) },
        { BaseID + 180, new Location(BaseID + 180, "VOLLEY_DREAMS", 6) },
        { BaseID + 181, new Location(BaseID + 181, "HOPELESS_ROMANTIC", 6) },
        { BaseID + 182, new Location(BaseID + 182, "LOST_AT_SEA", 6) },
        { BaseID + 202, new Location(BaseID + 202, "Dustan", 6) }
    };
    
    public static readonly Dictionary<long, Location> HandsomeLocations = new()
    {
        { BaseID + 193, new Location(BaseID + 193, "Froggy Hairball City", 1) },
        { BaseID + 194, new Location(BaseID + 194, "Froggy Trash Kingdom", 2) },
        { BaseID + 195, new Location(BaseID + 195, "Froggy Salmon Creek Forest", 3) }, 
        { BaseID + 196, new Location(BaseID + 196, "Froggy Public Pool", 4) },
        { BaseID + 197, new Location(BaseID + 197, "Froggy The Bathhouse", 5) },
        { BaseID + 201, new Location(BaseID + 201, "Froggy GarysGarden", 23) },

    };
    
    //Gary's Garden
    public static readonly Dictionary<long, Location> GaryGardenCoinLocations = new()
    {
        //Coins
        { BaseID + 198, new Location(BaseID + 198, "Gary", 23) },
        { BaseID + 199, new Location(BaseID + 199, "cassetteCoin2", 23) },
        { BaseID + 200, new Location(BaseID + 200, "cassetteCoin", 23) },
    };
    
    public static readonly Dictionary<long, Location> GaryGardenCassetteLocations = new()
    {
        //Cassettes
        { BaseID + 183, new Location(BaseID + 183, "Cassette", 23) },
        { BaseID + 184, new Location(BaseID + 184, "Cassette (1)", 23) },
        { BaseID + 185, new Location(BaseID + 185, "Cassette (2)", 23) },
        { BaseID + 186, new Location(BaseID + 186, "Cassette (3)", 23) },
        { BaseID + 187, new Location(BaseID + 187, "Cassette (4)", 23) },
        { BaseID + 188, new Location(BaseID + 188, "Cassette (5)", 23) },
        { BaseID + 189, new Location(BaseID + 189, "Cassette (6)", 23) },
        { BaseID + 190, new Location(BaseID + 190, "Cassette (7)", 23) },
        { BaseID + 191, new Location(BaseID + 191, "Cassette (8)", 23) },
        { BaseID + 192, new Location(BaseID + 192, "Cassette (9)", 23) },
    };
    
    public static readonly Dictionary<long, Location> GaryGardenSeedLocations = new()
    {
        //Seeds
        { BaseID + 2301, new Location(BaseID + 2301, "GardenSeed 1", 23) },
        { BaseID + 2302, new Location(BaseID + 2302, "GardenSeed 2", 23) },
        { BaseID + 2303, new Location(BaseID + 2303, "GardenSeed 3", 23) },
        { BaseID + 2304, new Location(BaseID + 2304, "GardenSeed 4", 23) },
        { BaseID + 2305, new Location(BaseID + 2305, "GardenSeed 5", 23) },
        { BaseID + 2306, new Location(BaseID + 2306, "GardenSeed 6", 23) },
        { BaseID + 2307, new Location(BaseID + 2307, "GardenSeed 7", 23) },
        { BaseID + 2308, new Location(BaseID + 2308, "GardenSeed 8", 23) },
        { BaseID + 2309, new Location(BaseID + 2309, "GardenSeed 9", 23) },
        { BaseID + 2310, new Location(BaseID + 2310, "GardenSeed 10", 23) },
    };
    
    public static readonly Dictionary<long, Location> FishsanityLocations = new()
    {
        //FISH
        { BaseID + 203, new Location(BaseID + 203, "fish0", 1) },
        { BaseID + 204, new Location(BaseID + 204, "fish1", 1) },
        { BaseID + 205, new Location(BaseID + 205, "fish2", 1) },
        { BaseID + 206, new Location(BaseID + 206, "fish3", 1) },
        { BaseID + 207, new Location(BaseID + 207, "fish4", 1) },
        { BaseID + 208, new Location(BaseID + 208, "fish0", 2) },
        { BaseID + 209, new Location(BaseID + 209, "fish1", 2) },
        { BaseID + 210, new Location(BaseID + 210, "fish2", 2) },
        { BaseID + 211, new Location(BaseID + 211, "fish3", 2) },
        { BaseID + 212, new Location(BaseID + 212, "fish4", 2) },
        { BaseID + 213, new Location(BaseID + 213, "fish0", 3) },
        { BaseID + 214, new Location(BaseID + 214, "fish1", 3) },
        { BaseID + 215, new Location(BaseID + 215, "fish2", 3) },
        { BaseID + 216, new Location(BaseID + 216, "fish3", 3) },
        { BaseID + 217, new Location(BaseID + 217, "fish4", 3) },
        { BaseID + 218, new Location(BaseID + 218, "fish0", 4) },
        { BaseID + 219, new Location(BaseID + 219, "fish1", 4) },
        { BaseID + 220, new Location(BaseID + 220, "fish2", 4) },
        { BaseID + 221, new Location(BaseID + 221, "fish3", 4) },
        { BaseID + 222, new Location(BaseID + 222, "fish4", 4) },
        { BaseID + 223, new Location(BaseID + 223, "fish0", 5) },
        { BaseID + 224, new Location(BaseID + 224, "fish1", 5) },
        { BaseID + 225, new Location(BaseID + 225, "fish2", 5) },
        { BaseID + 226, new Location(BaseID + 226, "fish3", 5) },
        { BaseID + 227, new Location(BaseID + 227, "fish4", 5) },
        { BaseID + 228, new Location(BaseID + 228, "fish0", 6) },
        { BaseID + 229, new Location(BaseID + 229, "fish1", 6) },
        { BaseID + 230, new Location(BaseID + 230, "fish2", 6) },
        { BaseID + 231, new Location(BaseID + 231, "fish3", 6) },
        { BaseID + 232, new Location(BaseID + 232, "fish4", 6) },
    };
    
    public static readonly Dictionary<long, Location> KioskLocations = new()
    {
        //Coins
        { BaseID + 170, new Location(BaseID + 170, "KioskHome", 0) },
        { BaseID + 171, new Location(BaseID + 171, "KioskHairball City", 1) },
        { BaseID + 172, new Location(BaseID + 172, "KioskTrash Kingdom", 2) },
        { BaseID + 173, new Location(BaseID + 173, "KioskSalmon Creek Forest", 3) },
        { BaseID + 174, new Location(BaseID + 174, "KioskPublic Pool", 4) },
        { BaseID + 175, new Location(BaseID + 175, "KioskThe Bathhouse", 5) },
    };
    
    public static readonly Dictionary<long, Location> SnailShopLocations = new()
    {
        //Shop
        { BaseID + 233, new Location(BaseID + 233, "true", 0) },
        { BaseID + 234, new Location(BaseID + 234, "true", 1) },
        { BaseID + 235, new Location(BaseID + 235, "true", 2) },
        { BaseID + 236, new Location(BaseID + 236, "true", 3) },
        { BaseID + 237, new Location(BaseID + 237, "true", 4) },
        { BaseID + 238, new Location(BaseID + 238, "true", 5) },
        { BaseID + 239, new Location(BaseID + 239, "true", 6) },
        { BaseID + 240, new Location(BaseID + 240, "true", 7) },
        { BaseID + 241, new Location(BaseID + 241, "true", 8) },
        { BaseID + 242, new Location(BaseID + 242, "true", 9) },
        { BaseID + 243, new Location(BaseID + 243, "true", 10) },
        { BaseID + 244, new Location(BaseID + 244, "true", 11) },
        { BaseID + 245, new Location(BaseID + 245, "true", 12) },
        { BaseID + 246, new Location(BaseID + 246, "true", 13) },
        { BaseID + 247, new Location(BaseID + 247, "true", 14) },
        { BaseID + 248, new Location(BaseID + 248, "true", 15) },
    };
    
    public static readonly Dictionary<long, Location> SunflowerSeedsLocations = new()
    {
        //Seeds
        { BaseID + 260, new Location(BaseID + 260, "Seed", 1) },
        { BaseID + 261, new Location(BaseID + 261, "Seed(1)", 1) },
        { BaseID + 262, new Location(BaseID + 262, "Seed(2)", 1) },
        { BaseID + 263, new Location(BaseID + 263, "Seed(3)", 1) },
        { BaseID + 264, new Location(BaseID + 264, "Seed(4)", 1) },
        { BaseID + 265, new Location(BaseID + 265, "Seed(5)", 1) },
        { BaseID + 266, new Location(BaseID + 266, "Seed(6)", 1) },
        { BaseID + 267, new Location(BaseID + 267, "Seed(7)", 1) },
        { BaseID + 268, new Location(BaseID + 268, "Seed(8)", 1) },
        { BaseID + 269, new Location(BaseID + 269, "Seed(9)", 1) },
        { BaseID + 270, new Location(BaseID + 270, "Seed", 3) },
        { BaseID + 271, new Location(BaseID + 271, "Seed(1)", 3) },
        { BaseID + 272, new Location(BaseID + 272, "Seed(2)", 3) },
        { BaseID + 273, new Location(BaseID + 273, "Seed(3)", 3) },
        { BaseID + 274, new Location(BaseID + 274, "Seed(4)", 3) },
        { BaseID + 275, new Location(BaseID + 275, "Seed(5)", 3) },
        { BaseID + 276, new Location(BaseID + 276, "Seed(6)", 3) },
        { BaseID + 277, new Location(BaseID + 277, "Seed(7)", 3) },
        { BaseID + 278, new Location(BaseID + 278, "Seed(8)", 3) },
        { BaseID + 279, new Location(BaseID + 279, "Seed(9)", 3) },
        { BaseID + 280, new Location(BaseID + 280, "Seed", 5) },
        { BaseID + 281, new Location(BaseID + 281, "Seed(1)", 5) },
        { BaseID + 282, new Location(BaseID + 282, "Seed(2)", 5) },
        { BaseID + 283, new Location(BaseID + 283, "Seed(3)", 5) },
        { BaseID + 284, new Location(BaseID + 284, "Seed(4)", 5) },
        { BaseID + 285, new Location(BaseID + 285, "Seed(5)", 5) },
        { BaseID + 286, new Location(BaseID + 286, "Seed(6)", 5) },
        { BaseID + 287, new Location(BaseID + 287, "Seed(7)", 5) },
        { BaseID + 288, new Location(BaseID + 288, "Seed(8)", 5) },
        { BaseID + 289, new Location(BaseID + 289, "Seed(9)", 5) },
    };
    
    public static readonly Dictionary<long, Location> FlowerbedsLocations = new()
    {
        //Flowerbeds
        { BaseID + 300, new Location(BaseID + 300, "FPuzzle", 1) },
        { BaseID + 301, new Location(BaseID + 301, "FPuzzle (1)", 1) },
        { BaseID + 302, new Location(BaseID + 302, "FPuzzle (2)", 1) },
        { BaseID + 303, new Location(BaseID + 303, "FPuzzle", 2) },
        { BaseID + 304, new Location(BaseID + 304, "FPuzzle (1)", 2) },
        { BaseID + 305, new Location(BaseID + 305, "FPuzzle (2)", 2) },
        { BaseID + 306, new Location(BaseID + 306, "FPuzzle", 3) },
        { BaseID + 307, new Location(BaseID + 307, "FPuzzle (1)", 3) },
        { BaseID + 308, new Location(BaseID + 308, "FPuzzle (2)", 3) },
        { BaseID + 309, new Location(BaseID + 309, "FPuzzle (3)", 3) },
        { BaseID + 310, new Location(BaseID + 310, "FPuzzle (4)", 3) },
        { BaseID + 311, new Location(BaseID + 311, "FPuzzle (5)", 3) },
        { BaseID + 312, new Location(BaseID + 312, "FPuzzle", 4) },
        { BaseID + 313, new Location(BaseID + 313, "FPuzzle (1)", 4) },
        { BaseID + 314, new Location(BaseID + 314, "FPuzzle (2)", 4) },
        { BaseID + 315, new Location(BaseID + 315, "FPuzzle", 5) },
        { BaseID + 316, new Location(BaseID + 316, "FPuzzle (1)", 5) },
        { BaseID + 317, new Location(BaseID + 317, "FPuzzle (2)", 5) },
        { BaseID + 318, new Location(BaseID + 318, "FPuzzle", 6) },
        { BaseID + 319, new Location(BaseID + 319, "FPuzzle (1)", 6) },
        { BaseID + 320, new Location(BaseID + 320, "FPuzzle (2)", 6) },
        { BaseID + 321, new Location(BaseID + 321, "FPuzzle (3)", 6) },
    };
    
    public static readonly Dictionary<long, Location> ApplesanityLocations = new()
    {
        //Applesanity
        { BaseID + 322, new Location(BaseID + 322, "Apple1", 1, new Vector3(105.46f, 0.90f, -67.24f) ) }, // 32 Apples
        { BaseID + 323, new Location(BaseID + 323, "Apple2", 1, new Vector3(104.65f, 0.62f, -65.92f) ) },
        { BaseID + 324, new Location(BaseID + 324, "Apple3", 1, new Vector3(103.83f, 0.44f, -64.70f) ) },
        { BaseID + 325, new Location(BaseID + 325, "Apple4", 1, new Vector3(102.98f, 0.31f, -63.24f) ) },
        { BaseID + 326, new Location(BaseID + 326, "Apple5", 1, new Vector3(102.08f, 0.04f, -61.84f) ) }, 
        { BaseID + 327, new Location(BaseID + 327, "Apple6", 1, new Vector3(47.63f, 8.87f, 10.65f) ) },
        { BaseID + 328, new Location(BaseID + 328, "Apple7", 1, new Vector3(46.87f, 8.87f, 10.05f) ) }, 
        { BaseID + 329, new Location(BaseID + 329, "Apple8", 1, new Vector3(46.80f, 8.87f, 10.95f) ) },
        { BaseID + 330, new Location(BaseID + 330, "Apple9", 1, new Vector3(43.49f, 8.87f, 5.66f) ) }, 
        { BaseID + 331, new Location(BaseID + 331, "Apple10", 1, new Vector3(42.66f, 8.87f, 5.96f) ) },
        { BaseID + 332, new Location(BaseID + 332, "Apple11", 1, new Vector3(42.73f, 8.87f, 5.06f) ) }, 
        { BaseID + 333, new Location(BaseID + 333, "Apple12", 1, new Vector3(48.24f, 8.87f, 0.69f) ) },
        { BaseID + 334, new Location(BaseID + 334, "Apple13", 1, new Vector3(47.41f, 8.87f, 0.99f) ) }, 
        { BaseID + 335, new Location(BaseID + 335, "Apple14", 1, new Vector3(47.48f, 8.87f, 0.09f) ) },
        { BaseID + 336, new Location(BaseID + 336, "Apple15", 1, new Vector3(49.57f, 7.47f, 22.94f) ) }, 
        { BaseID + 337, new Location(BaseID + 337, "Apple16", 1, new Vector3(47.35f, 4.82f, 30.87f) ) },
        { BaseID + 338, new Location(BaseID + 338, "Apple17", 1, new Vector3(33.03f, 4.61f, 38.67f) ) }, 
        { BaseID + 339, new Location(BaseID + 339, "Apple18", 1, new Vector3(30.71f, 4.61f, 41.12f) ) },
        { BaseID + 340, new Location(BaseID + 340, "Apple19", 1, new Vector3(28.23f, 4.61f, 43.61f) ) }, 
        { BaseID + 341, new Location(BaseID + 341, "Apple20", 1, new Vector3(25.81f, 4.61f, 46.07f) ) },
        { BaseID + 342, new Location(BaseID + 342, "Apple21", 1, new Vector3(9.34f, 4.95f, 54.90f) ) }, 
        { BaseID + 343, new Location(BaseID + 343, "Apple22", 1, new Vector3(5.92f, 4.95f, 54.90f) ) },
        { BaseID + 344, new Location(BaseID + 344, "Apple23", 1, new Vector3(2.39f, 4.95f, 54.90f) ) }, 
        { BaseID + 345, new Location(BaseID + 345, "Apple24", 1, new Vector3(60.48f, 1.62f, 62.66f) ) },
        { BaseID + 346, new Location(BaseID + 346, "Apple25", 1, new Vector3(60.22f, 1.62f, 63.67f) ) }, 
        { BaseID + 347, new Location(BaseID + 347, "Apple26", 1, new Vector3(59.51f, 1.62f, 63.08f) ) },
        { BaseID + 348, new Location(BaseID + 348, "Apple27", 1, new Vector3(48.16f, 3.53f, 59.47f) ) }, 
        { BaseID + 349, new Location(BaseID + 349, "Apple28", 1, new Vector3(49.09f, 3.53f, 59.72f) ) },
        { BaseID + 350, new Location(BaseID + 350, "Apple29", 1, new Vector3(48.46f, 3.53f, 60.47f) ) }, 
        { BaseID + 351, new Location(BaseID + 351, "Apple30", 1, new Vector3(15.07f, 9.18f, 45.11f) ) },
        { BaseID + 352, new Location(BaseID + 352, "Apple31", 1, new Vector3(17.41f, 9.18f, 45.85f) ) }, 
        { BaseID + 353, new Location(BaseID + 353, "Apple32", 1, new Vector3(15.72f, 9.18f, 47.63f) ) },
        
        { BaseID + 354, new Location(BaseID + 354, "Apple1", 2) }, // 33 Apples
        { BaseID + 355, new Location(BaseID + 355, "Apple2", 2) },
        { BaseID + 356, new Location(BaseID + 356, "Apple3", 2) },
        { BaseID + 357, new Location(BaseID + 357, "Apple4", 2) },
        { BaseID + 358, new Location(BaseID + 358, "Apple5", 2) }, 
        { BaseID + 359, new Location(BaseID + 359, "Apple6", 2) },
        { BaseID + 360, new Location(BaseID + 360, "Apple7", 2) }, 
        { BaseID + 361, new Location(BaseID + 361, "Apple8", 2) },
        { BaseID + 362, new Location(BaseID + 362, "Apple9", 2) }, 
        { BaseID + 363, new Location(BaseID + 363, "Apple10", 2) },
        { BaseID + 364, new Location(BaseID + 364, "Apple11", 2) }, 
        { BaseID + 365, new Location(BaseID + 365, "Apple12", 2) },
        { BaseID + 366, new Location(BaseID + 366, "Apple13", 2) }, 
        { BaseID + 367, new Location(BaseID + 367, "Apple14", 2) },
        { BaseID + 368, new Location(BaseID + 368, "Apple15", 2) }, 
        { BaseID + 369, new Location(BaseID + 369, "Apple16", 2) },
        { BaseID + 370, new Location(BaseID + 370, "Apple17", 2) }, 
        { BaseID + 371, new Location(BaseID + 371, "Apple18", 2) },
        { BaseID + 372, new Location(BaseID + 372, "Apple19", 2) }, 
        { BaseID + 373, new Location(BaseID + 373, "Apple20", 2) },
        { BaseID + 374, new Location(BaseID + 374, "Apple21", 2) }, 
        { BaseID + 375, new Location(BaseID + 375, "Apple22", 2) },
        { BaseID + 376, new Location(BaseID + 376, "Apple23", 2) }, 
        { BaseID + 377, new Location(BaseID + 377, "Apple24", 2) },
        { BaseID + 378, new Location(BaseID + 378, "Apple25", 2) }, 
        { BaseID + 379, new Location(BaseID + 379, "Apple26", 2) },
        { BaseID + 380, new Location(BaseID + 380, "Apple27", 2) }, 
        { BaseID + 381, new Location(BaseID + 381, "Apple28", 2) },
        { BaseID + 382, new Location(BaseID + 382, "Apple29", 2) }, 
        { BaseID + 383, new Location(BaseID + 383, "Apple30", 2) },
        { BaseID + 384, new Location(BaseID + 384, "Apple31", 2) }, 
        { BaseID + 385, new Location(BaseID + 385, "Apple32", 2) },
        { BaseID + 386, new Location(BaseID + 386, "Apple33", 2) },
        
        { BaseID + 387, new Location(BaseID + 387, "Apple1", 3) }, // 126 Apples
        { BaseID + 388, new Location(BaseID + 388, "Apple2", 3) },
        { BaseID + 389, new Location(BaseID + 389, "Apple3", 3) },
        { BaseID + 390, new Location(BaseID + 390, "Apple4", 3) },
        { BaseID + 391, new Location(BaseID + 391, "Apple5", 3) }, 
        { BaseID + 392, new Location(BaseID + 392, "Apple6", 3) },
        { BaseID + 393, new Location(BaseID + 393, "Apple7", 3) }, 
        { BaseID + 394, new Location(BaseID + 394, "Apple8", 3) },
        { BaseID + 395, new Location(BaseID + 395, "Apple9", 3) }, 
        { BaseID + 396, new Location(BaseID + 396, "Apple10", 3) },
        { BaseID + 397, new Location(BaseID + 397, "Apple11", 3) }, 
        { BaseID + 398, new Location(BaseID + 398, "Apple12", 3) },
        { BaseID + 399, new Location(BaseID + 399, "Apple13", 3) }, 
        { BaseID + 400, new Location(BaseID + 400, "Apple14", 3) },
        { BaseID + 401, new Location(BaseID + 401, "Apple15", 3) }, 
        { BaseID + 402, new Location(BaseID + 402, "Apple16", 3) },
        { BaseID + 403, new Location(BaseID + 403, "Apple17", 3) }, 
        { BaseID + 404, new Location(BaseID + 404, "Apple18", 3) },
        { BaseID + 405, new Location(BaseID + 405, "Apple19", 3) }, 
        { BaseID + 406, new Location(BaseID + 406, "Apple20", 3) },
        { BaseID + 407, new Location(BaseID + 407, "Apple21", 3) }, 
        { BaseID + 408, new Location(BaseID + 408, "Apple22", 3) },
        { BaseID + 409, new Location(BaseID + 409, "Apple23", 3) }, 
        { BaseID + 410, new Location(BaseID + 410, "Apple24", 3) },
        { BaseID + 411, new Location(BaseID + 411, "Apple25", 3) }, 
        { BaseID + 412, new Location(BaseID + 412, "Apple26", 3) },
        { BaseID + 413, new Location(BaseID + 413, "Apple27", 3) }, 
        { BaseID + 414, new Location(BaseID + 414, "Apple28", 3) },
        { BaseID + 415, new Location(BaseID + 415, "Apple29", 3) }, 
        { BaseID + 416, new Location(BaseID + 416, "Apple30", 3) },
        { BaseID + 417, new Location(BaseID + 417, "Apple31", 3) }, 
        { BaseID + 418, new Location(BaseID + 418, "Apple32", 3) },
        { BaseID + 419, new Location(BaseID + 419, "Apple33", 3) },
        { BaseID + 420, new Location(BaseID + 420, "Apple34", 3) },
        { BaseID + 421, new Location(BaseID + 421, "Apple35", 3) },
        { BaseID + 422, new Location(BaseID + 422, "Apple36", 3) }, 
        { BaseID + 423, new Location(BaseID + 423, "Apple37", 3) },
        { BaseID + 424, new Location(BaseID + 424, "Apple38", 3) }, 
        { BaseID + 425, new Location(BaseID + 425, "Apple39", 3) },
        { BaseID + 426, new Location(BaseID + 426, "Apple40", 3) }, 
        { BaseID + 427, new Location(BaseID + 427, "Apple41", 3) },
        { BaseID + 428, new Location(BaseID + 428, "Apple42", 3) }, 
        { BaseID + 429, new Location(BaseID + 429, "Apple43", 3) },
        { BaseID + 430, new Location(BaseID + 430, "Apple44", 3) }, 
        { BaseID + 431, new Location(BaseID + 431, "Apple45", 3) },
        { BaseID + 432, new Location(BaseID + 432, "Apple46", 3) }, 
        { BaseID + 433, new Location(BaseID + 433, "Apple47", 3) },
        { BaseID + 434, new Location(BaseID + 434, "Apple48", 3) }, 
        { BaseID + 435, new Location(BaseID + 435, "Apple49", 3) },
        { BaseID + 436, new Location(BaseID + 436, "Apple50", 3) }, 
        { BaseID + 437, new Location(BaseID + 437, "Apple51", 3) },
        { BaseID + 438, new Location(BaseID + 438, "Apple52", 3) }, 
        { BaseID + 439, new Location(BaseID + 439, "Apple53", 3) },
        { BaseID + 440, new Location(BaseID + 440, "Apple54", 3) }, 
        { BaseID + 441, new Location(BaseID + 441, "Apple55", 3) },
        { BaseID + 442, new Location(BaseID + 442, "Apple56", 3) }, 
        { BaseID + 443, new Location(BaseID + 443, "Apple57", 3) },
        { BaseID + 444, new Location(BaseID + 444, "Apple58", 3) }, 
        { BaseID + 445, new Location(BaseID + 445, "Apple59", 3) },
        { BaseID + 446, new Location(BaseID + 446, "Apple60", 3) }, 
        { BaseID + 447, new Location(BaseID + 447, "Apple61", 3) },
        { BaseID + 448, new Location(BaseID + 448, "Apple62", 3) }, 
        { BaseID + 449, new Location(BaseID + 449, "Apple63", 3) },
        { BaseID + 450, new Location(BaseID + 450, "Apple64", 3) },
        { BaseID + 451, new Location(BaseID + 451, "Apple65", 3) }, 
        { BaseID + 452, new Location(BaseID + 452, "Apple66", 3) },
        { BaseID + 453, new Location(BaseID + 453, "Apple67", 3) }, 
        { BaseID + 454, new Location(BaseID + 454, "Apple68", 3) },
        { BaseID + 455, new Location(BaseID + 455, "Apple69", 3) }, 
        { BaseID + 456, new Location(BaseID + 456, "Apple70", 3) },
        { BaseID + 457, new Location(BaseID + 457, "Apple71", 3) }, 
        { BaseID + 458, new Location(BaseID + 458, "Apple72", 3) },
        { BaseID + 459, new Location(BaseID + 459, "Apple73", 3) }, 
        { BaseID + 460, new Location(BaseID + 460, "Apple74", 3) },
        { BaseID + 461, new Location(BaseID + 461, "Apple75", 3) }, 
        { BaseID + 462, new Location(BaseID + 462, "Apple76", 3) },
        { BaseID + 463, new Location(BaseID + 463, "Apple77", 3) }, 
        { BaseID + 464, new Location(BaseID + 464, "Apple78", 3) },
        { BaseID + 465, new Location(BaseID + 465, "Apple79", 3) }, 
        { BaseID + 466, new Location(BaseID + 466, "Apple80", 3) },
        { BaseID + 467, new Location(BaseID + 467, "Apple81", 3) }, 
        { BaseID + 468, new Location(BaseID + 468, "Apple82", 3) },
        { BaseID + 469, new Location(BaseID + 469, "Apple83", 3) }, 
        { BaseID + 470, new Location(BaseID + 470, "Apple84", 3) },
        { BaseID + 471, new Location(BaseID + 471, "Apple85", 3) }, 
        { BaseID + 472, new Location(BaseID + 472, "Apple86", 3) },
        { BaseID + 473, new Location(BaseID + 473, "Apple87", 3) },
        { BaseID + 474, new Location(BaseID + 474, "Apple88", 3) },
        { BaseID + 475, new Location(BaseID + 475, "Apple89", 3) },
        { BaseID + 476, new Location(BaseID + 476, "Apple90", 3) },
        { BaseID + 477, new Location(BaseID + 477, "Apple91", 3) },
        { BaseID + 478, new Location(BaseID + 478, "Apple92", 3) },
        { BaseID + 479, new Location(BaseID + 479, "Apple93", 3) },
        { BaseID + 480, new Location(BaseID + 480, "Apple94", 3) },
        { BaseID + 481, new Location(BaseID + 481, "Apple95", 3) },
        { BaseID + 482, new Location(BaseID + 482, "Apple96", 3) },
        { BaseID + 483, new Location(BaseID + 483, "Apple97", 3) },
        { BaseID + 484, new Location(BaseID + 484, "Apple98", 3) },
        { BaseID + 485, new Location(BaseID + 485, "Apple99", 3) },
        { BaseID + 486, new Location(BaseID + 486, "Apple100", 3) },
        { BaseID + 487, new Location(BaseID + 487, "Apple101", 3) },
        { BaseID + 488, new Location(BaseID + 488, "Apple102", 3) },
        { BaseID + 489, new Location(BaseID + 489, "Apple103", 3) },
        { BaseID + 490, new Location(BaseID + 490, "Apple104", 3) },
        { BaseID + 491, new Location(BaseID + 491, "Apple105", 3) },
        { BaseID + 492, new Location(BaseID + 492, "Apple106", 3) },
        { BaseID + 493, new Location(BaseID + 493, "Apple107", 3) },
        { BaseID + 494, new Location(BaseID + 494, "Apple108", 3) },
        { BaseID + 495, new Location(BaseID + 495, "Apple109", 3) },
        { BaseID + 496, new Location(BaseID + 496, "Apple110", 3) },
        { BaseID + 497, new Location(BaseID + 497, "Apple111", 3) },
        { BaseID + 498, new Location(BaseID + 498, "Apple112", 3) },
        { BaseID + 499, new Location(BaseID + 499, "Apple113", 3) },
        { BaseID + 500, new Location(BaseID + 500, "Apple114", 3) },
        { BaseID + 501, new Location(BaseID + 501, "Apple115", 3) },
        { BaseID + 502, new Location(BaseID + 502, "Apple116", 3) },
        { BaseID + 503, new Location(BaseID + 503, "Apple117", 3) },
        { BaseID + 504, new Location(BaseID + 504, "Apple118", 3) },
        { BaseID + 505, new Location(BaseID + 505, "Apple119", 3) },
        { BaseID + 506, new Location(BaseID + 506, "Apple120", 3) },
        { BaseID + 507, new Location(BaseID + 507, "Apple121", 3) },
        { BaseID + 508, new Location(BaseID + 508, "Apple122", 3) },
        { BaseID + 509, new Location(BaseID + 509, "Apple123", 3) },
        { BaseID + 510, new Location(BaseID + 510, "Apple124", 3) },
        { BaseID + 511, new Location(BaseID + 511, "Apple125", 3) },
        { BaseID + 512, new Location(BaseID + 512, "Apple126", 3) },
        
        { BaseID + 513, new Location(BaseID + 513, "Apple1", 4) }, // 94 Apples
        { BaseID + 514, new Location(BaseID + 514, "Apple2", 4) },
        { BaseID + 515, new Location(BaseID + 515, "Apple3", 4) },
        { BaseID + 516, new Location(BaseID + 516, "Apple4", 4) }, 
        { BaseID + 517, new Location(BaseID + 517, "Apple5", 4) },
        { BaseID + 518, new Location(BaseID + 518, "Apple6", 4) }, 
        { BaseID + 519, new Location(BaseID + 519, "Apple7", 4) },
        { BaseID + 520, new Location(BaseID + 520, "Apple8", 4) }, 
        { BaseID + 521, new Location(BaseID + 521, "Apple9", 4) },
        { BaseID + 522, new Location(BaseID + 522, "Apple10", 4) }, 
        { BaseID + 523, new Location(BaseID + 523, "Apple11", 4) },
        { BaseID + 524, new Location(BaseID + 524, "Apple12", 4) }, 
        { BaseID + 525, new Location(BaseID + 525, "Apple13", 4) },
        { BaseID + 526, new Location(BaseID + 526, "Apple14", 4) }, 
        { BaseID + 527, new Location(BaseID + 527, "Apple15", 4) },
        { BaseID + 528, new Location(BaseID + 528, "Apple16", 4) }, 
        { BaseID + 529, new Location(BaseID + 529, "Apple17", 4) },
        { BaseID + 530, new Location(BaseID + 530, "Apple18", 4) }, 
        { BaseID + 531, new Location(BaseID + 531, "Apple19", 4) },
        { BaseID + 532, new Location(BaseID + 532, "Apple20", 4) }, 
        { BaseID + 533, new Location(BaseID + 533, "Apple21", 4) },
        { BaseID + 534, new Location(BaseID + 534, "Apple22", 4) }, 
        { BaseID + 535, new Location(BaseID + 535, "Apple23", 4) },
        { BaseID + 536, new Location(BaseID + 536, "Apple24", 4) }, 
        { BaseID + 537, new Location(BaseID + 537, "Apple25", 4) },
        { BaseID + 538, new Location(BaseID + 538, "Apple26", 4) }, 
        { BaseID + 539, new Location(BaseID + 539, "Apple27", 4) },
        { BaseID + 540, new Location(BaseID + 540, "Apple28", 4) },
        { BaseID + 541, new Location(BaseID + 541, "Apple29", 4) },
        { BaseID + 542, new Location(BaseID + 542, "Apple30", 4) },
        { BaseID + 543, new Location(BaseID + 543, "Apple31", 4) }, 
        { BaseID + 544, new Location(BaseID + 544, "Apple32", 4) },
        { BaseID + 545, new Location(BaseID + 545, "Apple33", 4) }, 
        { BaseID + 546, new Location(BaseID + 546, "Apple34", 4) },
        { BaseID + 547, new Location(BaseID + 547, "Apple35", 4) }, 
        { BaseID + 548, new Location(BaseID + 548, "Apple36", 4) },
        { BaseID + 549, new Location(BaseID + 549, "Apple37", 4) }, 
        { BaseID + 550, new Location(BaseID + 550, "Apple38", 4) },
        { BaseID + 551, new Location(BaseID + 551, "Apple39", 4) }, 
        { BaseID + 552, new Location(BaseID + 552, "Apple40", 4) },
        { BaseID + 553, new Location(BaseID + 553, "Apple41", 4) }, 
        { BaseID + 554, new Location(BaseID + 554, "Apple42", 4) },
        { BaseID + 555, new Location(BaseID + 555, "Apple43", 4) }, 
        { BaseID + 556, new Location(BaseID + 556, "Apple44", 4) },
        { BaseID + 557, new Location(BaseID + 557, "Apple45", 4) }, 
        { BaseID + 558, new Location(BaseID + 558, "Apple46", 4) },
        { BaseID + 559, new Location(BaseID + 559, "Apple47", 4) }, 
        { BaseID + 560, new Location(BaseID + 560, "Apple48", 4) },
        { BaseID + 561, new Location(BaseID + 561, "Apple49", 4) }, 
        { BaseID + 562, new Location(BaseID + 562, "Apple50", 4) },
        { BaseID + 563, new Location(BaseID + 563, "Apple51", 4) }, 
        { BaseID + 564, new Location(BaseID + 564, "Apple52", 4) },
        { BaseID + 565, new Location(BaseID + 565, "Apple53", 4) }, 
        { BaseID + 566, new Location(BaseID + 566, "Apple54", 4) },
        { BaseID + 567, new Location(BaseID + 567, "Apple55", 4) }, 
        { BaseID + 568, new Location(BaseID + 568, "Apple56", 4) },
        { BaseID + 569, new Location(BaseID + 569, "Apple57", 4) }, 
        { BaseID + 570, new Location(BaseID + 570, "Apple58", 4) },
        { BaseID + 571, new Location(BaseID + 571, "Apple59", 4) },
        { BaseID + 572, new Location(BaseID + 572, "Apple60", 4) }, 
        { BaseID + 573, new Location(BaseID + 573, "Apple61", 4) },
        { BaseID + 574, new Location(BaseID + 574, "Apple62", 4) }, 
        { BaseID + 575, new Location(BaseID + 575, "Apple63", 4) },
        { BaseID + 576, new Location(BaseID + 576, "Apple64", 4) },
        { BaseID + 577, new Location(BaseID + 577, "Apple65", 4) }, 
        { BaseID + 578, new Location(BaseID + 578, "Apple66", 4) },
        { BaseID + 579, new Location(BaseID + 579, "Apple67", 4) }, 
        { BaseID + 580, new Location(BaseID + 580, "Apple68", 4) },
        { BaseID + 581, new Location(BaseID + 581, "Apple69", 4) }, 
        { BaseID + 582, new Location(BaseID + 582, "Apple70", 4) },
        { BaseID + 583, new Location(BaseID + 583, "Apple71", 4) }, 
        { BaseID + 584, new Location(BaseID + 584, "Apple72", 4) },
        { BaseID + 585, new Location(BaseID + 585, "Apple73", 4) }, 
        { BaseID + 586, new Location(BaseID + 586, "Apple74", 4) },
        { BaseID + 587, new Location(BaseID + 587, "Apple75", 4) }, 
        { BaseID + 588, new Location(BaseID + 588, "Apple76", 4) },
        { BaseID + 589, new Location(BaseID + 589, "Apple77", 4) }, 
        { BaseID + 590, new Location(BaseID + 590, "Apple78", 4) },
        { BaseID + 591, new Location(BaseID + 591, "Apple79", 4) }, 
        { BaseID + 592, new Location(BaseID + 592, "Apple80", 4) },
        { BaseID + 593, new Location(BaseID + 593, "Apple81", 4) }, 
        { BaseID + 594, new Location(BaseID + 594, "Apple82", 4) },
        { BaseID + 595, new Location(BaseID + 595, "Apple83", 4) }, 
        { BaseID + 596, new Location(BaseID + 596, "Apple84", 4) },
        { BaseID + 597, new Location(BaseID + 597, "Apple85", 4) }, 
        { BaseID + 598, new Location(BaseID + 598, "Apple86", 4) },
        { BaseID + 599, new Location(BaseID + 599, "Apple87", 4) }, 
        { BaseID + 600, new Location(BaseID + 600, "Apple88", 4) },
        { BaseID + 601, new Location(BaseID + 601, "Apple89", 4) }, 
        { BaseID + 602, new Location(BaseID + 602, "Apple90", 4) },
        { BaseID + 603, new Location(BaseID + 603, "Apple91", 4) }, 
        { BaseID + 604, new Location(BaseID + 604, "Apple92", 4) },
        { BaseID + 605, new Location(BaseID + 605, "Apple93", 4) },
        { BaseID + 606, new Location(BaseID + 606, "Apple94", 4) },
        
        { BaseID + 607, new Location(BaseID + 607, "Apple1", 5) }, // 72 Apples
        { BaseID + 608, new Location(BaseID + 608, "Apple2", 5) },
        { BaseID + 609, new Location(BaseID + 609, "Apple3", 5) },
        { BaseID + 610, new Location(BaseID + 610, "Apple4", 5) }, 
        { BaseID + 611, new Location(BaseID + 611, "Apple5", 5) },
        { BaseID + 612, new Location(BaseID + 612, "Apple6", 5) }, 
        { BaseID + 613, new Location(BaseID + 613, "Apple7", 5) },
        { BaseID + 614, new Location(BaseID + 614, "Apple8", 5) }, 
        { BaseID + 615, new Location(BaseID + 615, "Apple9", 5) },
        { BaseID + 616, new Location(BaseID + 616, "Apple10", 5) }, 
        { BaseID + 617, new Location(BaseID + 617, "Apple11", 5) },
        { BaseID + 618, new Location(BaseID + 618, "Apple12", 5) }, 
        { BaseID + 619, new Location(BaseID + 619, "Apple13", 5) },
        { BaseID + 620, new Location(BaseID + 620, "Apple14", 5) }, 
        { BaseID + 621, new Location(BaseID + 621, "Apple15", 5) },
        { BaseID + 622, new Location(BaseID + 622, "Apple16", 5) }, 
        { BaseID + 623, new Location(BaseID + 623, "Apple17", 5) },
        { BaseID + 624, new Location(BaseID + 624, "Apple18", 5) }, 
        { BaseID + 625, new Location(BaseID + 625, "Apple19", 5) },
        { BaseID + 626, new Location(BaseID + 626, "Apple20", 5) }, 
        { BaseID + 627, new Location(BaseID + 627, "Apple21", 5) },
        { BaseID + 628, new Location(BaseID + 628, "Apple22", 5) }, 
        { BaseID + 629, new Location(BaseID + 629, "Apple23", 5) },
        { BaseID + 630, new Location(BaseID + 630, "Apple24", 5) }, 
        { BaseID + 631, new Location(BaseID + 631, "Apple25", 5) },
        { BaseID + 632, new Location(BaseID + 632, "Apple26", 5) }, 
        { BaseID + 633, new Location(BaseID + 633, "Apple27", 5) },
        { BaseID + 634, new Location(BaseID + 634, "Apple28", 5) },
        { BaseID + 635, new Location(BaseID + 635, "Apple29", 5) },
        { BaseID + 636, new Location(BaseID + 636, "Apple30", 5) },
        { BaseID + 637, new Location(BaseID + 637, "Apple31", 5) }, 
        { BaseID + 638, new Location(BaseID + 638, "Apple32", 5) },
        { BaseID + 639, new Location(BaseID + 639, "Apple33", 5) }, 
        { BaseID + 640, new Location(BaseID + 640, "Apple34", 5) },
        { BaseID + 641, new Location(BaseID + 641, "Apple35", 5) }, 
        { BaseID + 642, new Location(BaseID + 642, "Apple36", 5) },
        { BaseID + 643, new Location(BaseID + 643, "Apple37", 5) }, 
        { BaseID + 644, new Location(BaseID + 644, "Apple38", 5) },
        { BaseID + 645, new Location(BaseID + 645, "Apple39", 5) }, 
        { BaseID + 646, new Location(BaseID + 646, "Apple40", 5) },
        { BaseID + 647, new Location(BaseID + 647, "Apple41", 5) }, 
        { BaseID + 648, new Location(BaseID + 648, "Apple42", 5) },
        { BaseID + 649, new Location(BaseID + 649, "Apple43", 5) }, 
        { BaseID + 650, new Location(BaseID + 650, "Apple44", 5) },
        { BaseID + 651, new Location(BaseID + 651, "Apple45", 5) }, 
        { BaseID + 652, new Location(BaseID + 652, "Apple46", 5) },
        { BaseID + 653, new Location(BaseID + 653, "Apple47", 5) }, 
        { BaseID + 654, new Location(BaseID + 654, "Apple48", 5) },
        { BaseID + 655, new Location(BaseID + 655, "Apple49", 5) }, 
        { BaseID + 656, new Location(BaseID + 656, "Apple50", 5) },
        { BaseID + 657, new Location(BaseID + 657, "Apple51", 5) }, 
        { BaseID + 658, new Location(BaseID + 658, "Apple52", 5) },
        { BaseID + 659, new Location(BaseID + 659, "Apple53", 5) }, 
        { BaseID + 660, new Location(BaseID + 660, "Apple54", 5) },
        { BaseID + 661, new Location(BaseID + 661, "Apple55", 5) }, 
        { BaseID + 662, new Location(BaseID + 662, "Apple56", 5) },
        { BaseID + 663, new Location(BaseID + 663, "Apple57", 5) }, 
        { BaseID + 664, new Location(BaseID + 664, "Apple58", 5) },
        { BaseID + 665, new Location(BaseID + 665, "Apple59", 5) },
        { BaseID + 666, new Location(BaseID + 666, "Apple60", 5) }, 
        { BaseID + 667, new Location(BaseID + 667, "Apple61", 5) },
        { BaseID + 668, new Location(BaseID + 668, "Apple62", 5) }, 
        { BaseID + 669, new Location(BaseID + 669, "Apple63", 5) },
        { BaseID + 670, new Location(BaseID + 670, "Apple64", 5) },
        { BaseID + 671, new Location(BaseID + 671, "Apple65", 5) }, 
        { BaseID + 672, new Location(BaseID + 672, "Apple66", 5) },
        { BaseID + 673, new Location(BaseID + 673, "Apple67", 5) }, 
        { BaseID + 674, new Location(BaseID + 674, "Apple68", 5) },
        { BaseID + 675, new Location(BaseID + 675, "Apple69", 5) },
        { BaseID + 676, new Location(BaseID + 676, "Apple70", 5) },
        { BaseID + 677, new Location(BaseID + 677, "Apple71", 5) }, 
        { BaseID + 678, new Location(BaseID + 678, "Apple72", 5) },
        
        { BaseID + 679, new Location(BaseID + 679, "Apple1", 6) }, // 14 Apples
        { BaseID + 680, new Location(BaseID + 680, "Apple2", 6) },
        { BaseID + 681, new Location(BaseID + 681, "Apple3", 6) },
        { BaseID + 682, new Location(BaseID + 682, "Apple4", 6) }, 
        { BaseID + 683, new Location(BaseID + 683, "Apple5", 6) },
        { BaseID + 684, new Location(BaseID + 684, "Apple6", 6) }, 
        { BaseID + 685, new Location(BaseID + 685, "Apple7", 6) },
        { BaseID + 686, new Location(BaseID + 686, "Apple8", 6) }, 
        { BaseID + 687, new Location(BaseID + 687, "Apple9", 6) },
        { BaseID + 688, new Location(BaseID + 688, "Apple10", 6) },
        { BaseID + 689, new Location(BaseID + 689, "Apple11", 6) },
        { BaseID + 690, new Location(BaseID + 690, "Apple12", 6) }, 
        { BaseID + 691, new Location(BaseID + 691, "Apple13", 6) },
        { BaseID + 692, new Location(BaseID + 692, "Apple14", 6) },
    };

    public static readonly Dictionary<long, Location> ProgressiveMitchMaiLocations = new()
    {
        //Coins
        { BaseID + 1001, new Location(BaseID + 1001, "MiMa1", 0) },
        { BaseID + 1002, new Location(BaseID + 1002, "MiMa2", 0) },
        { BaseID + 1003, new Location(BaseID + 1003, "MiMa3", 0) },
        { BaseID + 1004, new Location(BaseID + 1004, "MiMa4", 0) },
        { BaseID + 1005, new Location(BaseID + 1005, "MiMa5", 0) },
        { BaseID + 1006, new Location(BaseID + 1006, "MiMa6", 0) },
        { BaseID + 1007, new Location(BaseID + 1007, "MiMa7", 0) },
        { BaseID + 1008, new Location(BaseID + 1008, "MiMa8", 0) },
        { BaseID + 1009, new Location(BaseID + 1009, "MiMa9", 0) },
        { BaseID + 1010, new Location(BaseID + 1010, "MiMa10", 0) },
        { BaseID + 1011, new Location(BaseID + 1011, "MiMa11", 0) },
        { BaseID + 1012, new Location(BaseID + 1012, "MiMa12", 0) },
        { BaseID + 1013, new Location(BaseID + 1013, "MiMa13", 0) },
        { BaseID + 1014, new Location(BaseID + 1014, "MiMa14", 0) },
    };

    public static readonly Dictionary<long, Location> ChatsanityLevelLocations = new()
    {
        // Chats
        { BaseID + 1100, new Location(BaseID +1100, "CHATPepper", 0) },
        { BaseID + 1101, new Location(BaseID +1101, "CHATMata", 0) },
        { BaseID + 1102, new Location(BaseID +1102, "CHATFetchInfo", 0) },
        { BaseID + 1103, new Location(BaseID +1103, "CHATFetchQuest", 0) },
        { BaseID + 1104, new Location(BaseID +1104, "CHATBlastFrog", 0) },
        { BaseID + 1105, new Location(BaseID +1105, "CHATKiosk", 0) },
        { BaseID + 1106, new Location(BaseID +1106, "CHATmonthFrog", 0) },
        { BaseID + 1107, new Location(BaseID +1107, "CHATMoomy", 0) },
        { BaseID + 1108, new Location(BaseID +1108, "CHATBlessley", 0) },
        { BaseID + 1109, new Location(BaseID +1109, "CHATVlogFrog", 0) },
        { BaseID + 1110, new Location(BaseID +1110, "CHATLouist", 0) },
        { BaseID + 1111, new Location(BaseID +1111, "CHATSerschel", 0) },
        { BaseID + 1112, new Location(BaseID +1112, "CHATDustan", 0) },
        { BaseID + 1113, new Location(BaseID +1113, "CHATTravis", 0) },
        { BaseID + 1114, new Location(BaseID +1114, "CHATTrixie", 0) },
        { BaseID + 1115, new Location(BaseID +1115, "CHATMitch", 0) },
        { BaseID + 1116, new Location(BaseID +1116, "CHATMai", 0) },
        { BaseID + 1117, new Location(BaseID +1117, "CHATGunter", 0) },
        { BaseID + 1118, new Location(BaseID +1118, "CHATGabi", 0) },
        { BaseID + 1119, new Location(BaseID +1119, "CHATBlippy", 0) },
        { BaseID + 1120, new Location(BaseID +1120, "CHATGameKid", 0) },
        { BaseID + 1121, new Location(BaseID +1121, "CHATNina", 0) },
        { BaseID + 1122, new Location(BaseID +1122, "CHATStijn", 0) },
        { BaseID + 1123, new Location(BaseID +1123, "CHATMelissa", 0) },
        { BaseID + 1124, new Location(BaseID +1124, "CHATFischer", 0) },
        { BaseID + 1125, new Location(BaseID +1125, "CHATFrogKing", 0) },
        { BaseID + 1126, new Location(BaseID +1126, "CHATPoppy", 0) },
        { BaseID + 1127, new Location(BaseID +1127, "CHATPaul", 0) },
        { BaseID + 1128, new Location(BaseID +1128, "CHATFrogtective", 0) },
        //{ BaseID + 1129, new Location(BaseID +1129, "CHATMata", 0) },
        { BaseID + 1130, new Location(BaseID +1130, "CHATPelican", 0) },
        { BaseID + 1131, new Location(BaseID +1131, "CHATMinoes", 0) },
        { BaseID + 1132, new Location(BaseID +1132, "CHATMaggie", 0) },
        { BaseID + 1133, new Location(BaseID +1133, "CHATCarrot", 0) },
        //{ BaseID + 1134, new Location(BaseID +1134, "CHATDispatched", 0) },
        { BaseID + 1135, new Location(BaseID +1135, "CHATMahjongFrog", 0) },
        { BaseID + 1440, new Location(BaseID +1440, "CHATCoastGaurd", 0) },
        
        // Hairball City
        { BaseID + 1136, new Location(BaseID +1136, "CHATBritney", 1) },
        { BaseID + 1137, new Location(BaseID +1137, "CHATfrogFloaty", 1) },
        { BaseID + 1138, new Location(BaseID +1138, "CHATfrogSmallTalk", 1) },
        { BaseID + 1139, new Location(BaseID +1139, "CHATtrainFrog", 1) },
        { BaseID + 1140, new Location(BaseID +1140, "CHATofficeCat", 1) },
        { BaseID + 1141, new Location(BaseID +1141, "CHAThbcNervousFrog", 1) },
        { BaseID + 1142, new Location(BaseID +1142, "CHAThbcToughFrog", 1) },
        { BaseID + 1143, new Location(BaseID +1143, "CHAThbcImpatientFrog", 1) },
        { BaseID + 1144, new Location(BaseID +1144, "CHATVlogFrog", 1) },
        { BaseID + 1145, new Location(BaseID +1145, "CHATScarefrog", 1) },
        { BaseID + 1146, new Location(BaseID +1146, "CHAThbcJiji", 1) },
        { BaseID + 1147, new Location(BaseID +1147, "CHAThbcMaggie", 1) },
        { BaseID + 1148, new Location(BaseID +1148, "CHAThbcMinoes", 1) },
        { BaseID + 1149, new Location(BaseID +1149, "CHATbreakFrog", 1) },
        { BaseID + 1150, new Location(BaseID +1150, "CHAThbcSimon", 1) },
        { BaseID + 1151, new Location(BaseID +1151, "CHATbrooklynFrog", 1) },
        { BaseID + 1152, new Location(BaseID +1152, "CHAThbcCarrot", 1) },
        { BaseID + 1153, new Location(BaseID +1153, "CHATDustan", 1) },
        { BaseID + 1154, new Location(BaseID +1154, "CHATTravis", 1) },
        { BaseID + 1155, new Location(BaseID +1155, "CHATFlowerShovel", 1) },
        { BaseID + 1156, new Location(BaseID +1156, "CHATFlowerPlant", 1) },
        { BaseID + 1157, new Location(BaseID +1157, "CHATfrogHUD", 1) },
        { BaseID + 1158, new Location(BaseID +1158, "CHATpepperMain", 1) },
        { BaseID + 1159, new Location(BaseID +1159, "CHATGunter", 1) },
        { BaseID + 1160, new Location(BaseID +1160, "CHATArcadeBone", 1) },
        { BaseID + 1161, new Location(BaseID +1161, "CHATArcade", 1) },
        { BaseID + 1162, new Location(BaseID +1162, "CHATMoomy", 1) },
        { BaseID + 1163, new Location(BaseID +1163, "CHATBlessley", 1) },
        { BaseID + 1164, new Location(BaseID +1164, "CHATFischer", 1) },
        { BaseID + 1165, new Location(BaseID +1165, "CHATMelissa", 1) },
        { BaseID + 1166, new Location(BaseID +1166, "CHATStijn", 1) },
        { BaseID + 1167, new Location(BaseID +1167, "CHATNina", 1) },
        { BaseID + 1168, new Location(BaseID +1168, "CHATGamer", 1) },
        { BaseID + 1169, new Location(BaseID +1169, "CHATSerschel", 1) },
        { BaseID + 1170, new Location(BaseID +1170, "CHATLouist", 1) },
        { BaseID + 1171, new Location(BaseID +1171, "CHATGabi", 1) },
        { BaseID + 1172, new Location(BaseID +1172, "CHATMitch", 1) },
        { BaseID + 1173, new Location(BaseID +1173, "CHATMai", 1) },
        { BaseID + 1174, new Location(BaseID +1174, "CHATKiosk", 1) },
        { BaseID + 1370, new Location(BaseID +1370, "CHAThbcHandsomeFrog", 1) },
        { BaseID + 1441, new Location(BaseID +1441, "CHATCoastGaurd", 1) },
        { BaseID + 1900, new Location(BaseID +1900, "CHATBoneDog", 1) },
        { BaseID + 1901, new Location(BaseID +1901, "CHATkappa", 1) },
        { BaseID + 1910, new Location(BaseID +1910, "CHATdog", 1) },
        { BaseID + 1911, new Location(BaseID +1911, "CHATdog2", 1) },
        
        // Turbine Town
        { BaseID + 1175, new Location(BaseID +1175, "CHATtrainFrog", 2) },
        { BaseID + 1176, new Location(BaseID +1176, "CHATtrainFrog2", 2) },
        { BaseID + 1177, new Location(BaseID +1177, "CHATVlogFrog", 2) },
        { BaseID + 1178, new Location(BaseID +1178, "CHATForestGull", 2) },
        { BaseID + 1179, new Location(BaseID +1179, "CHATHQGull", 2) },
        { BaseID + 1180, new Location(BaseID +1180, "CHATtownGullNoline", 2) },
        { BaseID + 1181, new Location(BaseID +1181, "CHATbabyGull", 2) },
        { BaseID + 1182, new Location(BaseID +1182, "CHATBritney", 2) },
        { BaseID + 1183, new Location(BaseID +1183, "CHATcultureGull", 2) },
        { BaseID + 1184, new Location(BaseID +1184, "CHATMelissaStijn", 2) },
        { BaseID + 1185, new Location(BaseID +1185, "CHATtipGull1", 2) },
        { BaseID + 1186, new Location(BaseID +1186, "CHATtipGull2", 2) },
        { BaseID + 1187, new Location(BaseID +1187, "CHATtipGull3", 2) },
        { BaseID + 1188, new Location(BaseID +1188, "CHATlockBird", 2) },
        { BaseID + 1189, new Location(BaseID +1189, "CHATpepperMain", 2) },
        { BaseID + 1190, new Location(BaseID +1190, "CHATtownGull2", 2) },
        { BaseID + 1191, new Location(BaseID +1191, "CHATtownGull3", 2) },
        { BaseID + 1192, new Location(BaseID +1192, "CHATButtonBird", 2) },
        { BaseID + 1193, new Location(BaseID +1193, "CHATPostman", 2) },
        { BaseID + 1194, new Location(BaseID +1194, "CHATTravis", 2) },
        { BaseID + 1195, new Location(BaseID +1195, "CHATdragon", 2) },
        { BaseID + 1196, new Location(BaseID +1196, "CHATArcadeBone", 2) },
        { BaseID + 1197, new Location(BaseID +1197, "CHATGabi", 2) },
        { BaseID + 1198, new Location(BaseID +1198, "CHATBlessley", 2) },
        { BaseID + 1199, new Location(BaseID +1199, "CHATFischer", 2) },
        { BaseID + 1200, new Location(BaseID +1200, "CHATArcade", 2) },
        { BaseID + 1201, new Location(BaseID +1201, "CHATPelly", 2) },
        { BaseID + 1202, new Location(BaseID +1202, "CHATSerschel", 2) },
        { BaseID + 1203, new Location(BaseID +1203, "CHATLouist", 2) },
        { BaseID + 1204, new Location(BaseID +1204, "CHATDustan", 2) },
        { BaseID + 1205, new Location(BaseID +1205, "CHATMitch", 2) },
        { BaseID + 1206, new Location(BaseID +1206, "CHATMai", 2) },
        { BaseID + 1207, new Location(BaseID +1207, "CHATKiosk", 2) },
        { BaseID + 1371, new Location(BaseID +1371, "CHAThbcHandsomeFrog", 2) },
        { BaseID + 1442, new Location(BaseID +1442, "CHATCoastGaurd", 2) },
        { BaseID + 1902, new Location(BaseID +1902, "CHATkappa", 2) },
        { BaseID + 1903, new Location(BaseID +1903, "CHATBoneDog", 2) },
        { BaseID + 1912, new Location(BaseID +1912, "CHATdog", 2) },
        { BaseID + 1913, new Location(BaseID +1913, "CHATdog2", 2) },

        // Salmon Creek Forest
        { BaseID + 1208, new Location(BaseID +1208, "CHATstijnsDad", 3) },
        { BaseID + 1209, new Location(BaseID +1209, "CHATstijnsMom", 3) },
        { BaseID + 1210, new Location(BaseID +1210, "CHATtrainFrog", 3) },
        { BaseID + 1211, new Location(BaseID +1211, "CHATtreeFrog", 3) },
        { BaseID + 1212, new Location(BaseID +1212, "CHATMysteriousDoe", 3) },
        { BaseID + 1213, new Location(BaseID +1213, "CHATTurbineStag", 3) },
        { BaseID + 1214, new Location(BaseID +1214, "CHATSteamyStag", 3) },
        { BaseID + 1215, new Location(BaseID +1215, "CHATPoolDoe", 3) },
        { BaseID + 1216, new Location(BaseID +1216, "CHATLoudStag", 3) },
        { BaseID + 1217, new Location(BaseID +1217, "CHATVlogFrog", 3) },
        { BaseID + 1218, new Location(BaseID +1218, "CHATFearDeer", 3) },
        { BaseID + 1219, new Location(BaseID +1219, "CHATDiveDoe", 3) },
        { BaseID + 1220, new Location(BaseID +1220, "CHATcaveDoe", 3) },
        { BaseID + 1221, new Location(BaseID +1221, "CHATpoppy", 3) },
        { BaseID + 1222, new Location(BaseID +1222, "CHATpaul", 3) },
        { BaseID + 1223, new Location(BaseID +1223, "CHATflippy", 3) },
        { BaseID + 1224, new Location(BaseID +1224, "CHATjippy", 3) },
        { BaseID + 1225, new Location(BaseID +1225, "CHATmippy", 3) },
        { BaseID + 1226, new Location(BaseID +1226, "CHATskippy", 3) },
        { BaseID + 1227, new Location(BaseID +1227, "CHATtippy", 3) },
        { BaseID + 1228, new Location(BaseID +1228, "CHATbunkid1", 3) },
        { BaseID + 1229, new Location(BaseID +1229, "CHATbunkid2", 3) },
        { BaseID + 1230, new Location(BaseID +1230, "CHATbunkid3", 3) },
        { BaseID + 1231, new Location(BaseID +1231, "CHATbunkid4", 3) },
        { BaseID + 1232, new Location(BaseID +1232, "CHATbundad", 3) },
        { BaseID + 1233, new Location(BaseID +1233, "CHATbunmom", 3) },
        { BaseID + 1234, new Location(BaseID +1234, "CHATWoodisch", 3) },
        { BaseID + 1235, new Location(BaseID +1235, "CHATScarefrog", 3) },
        { BaseID + 1236, new Location(BaseID +1236, "CHATTreeMan", 3) },
        { BaseID + 1237, new Location(BaseID +1237, "CHATMelissa", 3) },
        { BaseID + 1238, new Location(BaseID +1238, "CHATStijn", 3) },
        { BaseID + 1239, new Location(BaseID +1239, "CHATpepperMain", 3) },
        { BaseID + 1240, new Location(BaseID +1240, "CHATArcadeBone", 3) },
        { BaseID + 1241, new Location(BaseID +1241, "CHATArcade", 3) },
        { BaseID + 1242, new Location(BaseID +1242, "CHATSerschel", 3) },
        { BaseID + 1243, new Location(BaseID +1243, "CHATLouist", 3) },
        { BaseID + 1244, new Location(BaseID +1244, "CHATGabi", 3) },
        { BaseID + 1245, new Location(BaseID +1245, "CHATBlessley", 3) },
        { BaseID + 1246, new Location(BaseID +1246, "CHATFischer", 3) },
        { BaseID + 1247, new Location(BaseID +1247, "CHATDustan", 3) },
        { BaseID + 1248, new Location(BaseID +1248, "CHATTravis", 3) },
        { BaseID + 1249, new Location(BaseID +1249, "CHATMitch", 3) },
        { BaseID + 1250, new Location(BaseID +1250, "CHATMai", 3) },
        { BaseID + 1251, new Location(BaseID +1251, "CHATKiosk", 3) },
        { BaseID + 1372, new Location(BaseID +1372, "CHAThbcHandsomeFrog", 3) },
        { BaseID + 1443, new Location(BaseID +1443, "CHATCoastGaurd", 3) },
        { BaseID + 1450, new Location(BaseID +1450, "CHATNina", 3) },
        { BaseID + 1451, new Location(BaseID +1451, "CHATGamer", 3) },
        { BaseID + 1904, new Location(BaseID +1904, "CHATBoneDog", 3) },
        { BaseID + 1917, new Location(BaseID +1917, "CHATMoomy", 3) },

        // Public Pool
        { BaseID + 1252, new Location(BaseID +1252, "CHATculley", 4) },
        { BaseID + 1253, new Location(BaseID +1253, "CHAThatkid", 4) },
        { BaseID + 1254, new Location(BaseID +1254, "CHATfrogFloaty", 4) },
        { BaseID + 1255, new Location(BaseID +1255, "CHATFizzy", 4) },
        { BaseID + 1256, new Location(BaseID +1256, "CHATtownGull2", 4) },
        { BaseID + 1257, new Location(BaseID +1257, "CHATtownGull3", 4) },
        { BaseID + 1258, new Location(BaseID +1258, "CHATbabyGull", 4) },
        { BaseID + 1259, new Location(BaseID +1259, "CHATbabyGull2", 4) },
        { BaseID + 1260, new Location(BaseID +1260, "CHATBritney", 4) },
        { BaseID + 1261, new Location(BaseID +1261, "CHATbunkid1", 4) },
        { BaseID + 1262, new Location(BaseID +1262, "CHATbunkid2", 4) },
        { BaseID + 1263, new Location(BaseID +1263, "CHATbunkid4", 4) },
        { BaseID + 1264, new Location(BaseID +1264, "CHATbundad", 4) },
        { BaseID + 1265, new Location(BaseID +1265, "CHATbunmom", 4) },
        { BaseID + 1266, new Location(BaseID +1266, "CHATdirk", 4) },
        { BaseID + 1267, new Location(BaseID +1267, "CHATtrainfrog", 4) },
        { BaseID + 1268, new Location(BaseID +1268, "CHATpepperMain", 4) },
        { BaseID + 1269, new Location(BaseID +1269, "CHATfrogFlowerHint1", 4) },
        { BaseID + 1270, new Location(BaseID +1270, "CHATfrogFlowerHint2", 4) },
        { BaseID + 1271, new Location(BaseID +1271, "CHATVlogFrog", 4) },
        { BaseID + 1272, new Location(BaseID +1272, "CHATArcadeBone", 4) },
        { BaseID + 1273, new Location(BaseID +1273, "CHATArcade", 4) },
        { BaseID + 1274, new Location(BaseID +1274, "CHATpoppy", 4) },
        { BaseID + 1275, new Location(BaseID +1275, "CHATpaul", 4) },
        { BaseID + 1276, new Location(BaseID +1276, "CHATflippy", 4) },
        { BaseID + 1277, new Location(BaseID +1277, "CHATjippy", 4) },
        { BaseID + 1278, new Location(BaseID +1278, "CHATmippy", 4) },
        { BaseID + 1279, new Location(BaseID +1279, "CHATskippy", 4) },
        { BaseID + 1280, new Location(BaseID +1280, "CHATtippy", 4) },
        { BaseID + 1281, new Location(BaseID +1281, "CHATDetective", 4) },
        { BaseID + 1282, new Location(BaseID +1282, "CHATGabi", 4) },
        { BaseID + 1283, new Location(BaseID +1283, "CHATBlessley", 4) },
        { BaseID + 1284, new Location(BaseID +1284, "CHATFischer", 4) },
        { BaseID + 1285, new Location(BaseID +1285, "CHATTravis", 4) },
        { BaseID + 1286, new Location(BaseID +1286, "CHATMitch", 4) },
        { BaseID + 1287, new Location(BaseID +1287, "CHATMai", 4) },
        { BaseID + 1288, new Location(BaseID +1288, "CHATKiosk", 4) },
        { BaseID + 1373, new Location(BaseID +1373, "CHAThandsomeFrog", 4) },
        { BaseID + 1444, new Location(BaseID +1444, "CHATCoastGaurd", 4) },
        { BaseID + 1905, new Location(BaseID +1905, "CHATBoneDog", 4) },
        { BaseID + 1916, new Location(BaseID +1916, "CHATMelissaStijn", 4) },
        
        // Bathhouse
        { BaseID + 1289, new Location(BaseID +1289, "CHATMelissa", 5) },
        { BaseID + 1290, new Location(BaseID +1290, "CHATStijn", 5) },
        { BaseID + 1291, new Location(BaseID +1291, "CHATmonkey1", 5) },
        { BaseID + 1292, new Location(BaseID +1292, "CHATmonkey2", 5) },
        { BaseID + 1293, new Location(BaseID +1293, "CHATmonkey3", 5) },
        { BaseID + 1294, new Location(BaseID +1294, "CHATsteamyStag", 5) },
        { BaseID + 1295, new Location(BaseID +1295, "CHATsteamyDoe", 5) },
        { BaseID + 1296, new Location(BaseID +1296, "CHATsnowFrog", 5) },
        { BaseID + 1297, new Location(BaseID +1297, "CHATfrogBoil", 5) },
        { BaseID + 1298, new Location(BaseID +1298, "CHATbunkid1", 5) },
        { BaseID + 1299, new Location(BaseID +1299, "CHATbunkid2", 5) },
        { BaseID + 1300, new Location(BaseID +1300, "CHATpepperMain", 5) },
        { BaseID + 1301, new Location(BaseID +1301, "CHATbunkid3", 5) },
        { BaseID + 1302, new Location(BaseID +1302, "CHATbunkid4", 5) },
        { BaseID + 1303, new Location(BaseID +1303, "CHATbundad", 5) },
        { BaseID + 1304, new Location(BaseID +1304, "CHATbunmom", 5) },
        { BaseID + 1305, new Location(BaseID +1305, "CHATpenny", 5) },
        { BaseID + 1306, new Location(BaseID +1306, "CHATgashadokuro", 5) },
        { BaseID + 1307, new Location(BaseID +1307, "CHATpaul", 5) },
        { BaseID + 1308, new Location(BaseID +1308, "CHATtippy", 5) },
        { BaseID + 1309, new Location(BaseID +1309, "CHATtrainFrog", 5) },
        { BaseID + 1310, new Location(BaseID +1310, "CHATtbhCarl", 5) },
        { BaseID + 1311, new Location(BaseID +1311, "CHATtbhJess", 5) },
        { BaseID + 1312, new Location(BaseID +1312, "CHATtbhMiki", 5) },
        { BaseID + 1313, new Location(BaseID +1313, "CHATtbhBiki", 5) },
        { BaseID + 1314, new Location(BaseID +1314, "CHATtbhWess", 5) },
        { BaseID + 1315, new Location(BaseID +1315, "CHATmahjongFrog", 5) },
        { BaseID + 1316, new Location(BaseID +1316, "CHATVlogFrog", 5) },
        { BaseID + 1317, new Location(BaseID +1317, "CHATtbhMonty", 5) },
        { BaseID + 1318, new Location(BaseID +1318, "CHATArcadeBone", 5) },
        { BaseID + 1319, new Location(BaseID +1319, "CHATArcade", 5) },
        { BaseID + 1320, new Location(BaseID +1320, "CHATUnderhero", 5) },
        { BaseID + 1321, new Location(BaseID +1321, "CHATTravis", 5) },
        { BaseID + 1322, new Location(BaseID +1322, "CHATSerschel", 5) },
        { BaseID + 1323, new Location(BaseID +1323, "CHATLouist", 5) },
        { BaseID + 1324, new Location(BaseID +1324, "CHATGabi", 5) },
        { BaseID + 1325, new Location(BaseID +1325, "CHATBlessley", 5) },
        { BaseID + 1326, new Location(BaseID +1326, "CHATFischer", 5) },
        { BaseID + 1327, new Location(BaseID +1327, "CHATDustan", 5) },
        { BaseID + 1328, new Location(BaseID +1328, "CHATMitch", 5) },
        { BaseID + 1329, new Location(BaseID +1329, "CHATMai", 5) },
        { BaseID + 1330, new Location(BaseID +1330, "CHATKiosk", 5) },
        { BaseID + 1374, new Location(BaseID +1374, "CHAThbcHandsomeFrog", 5) },
        { BaseID + 1445, new Location(BaseID +1445, "CHATCoastGaurd", 5) },
        { BaseID + 1448, new Location(BaseID +1448, "CHATNina", 5) },
        { BaseID + 1449, new Location(BaseID +1449, "CHATGamer", 5) },
        { BaseID + 1452, new Location(BaseID +1452, "CHATMoomy", 5) },
        { BaseID + 1906, new Location(BaseID +1906, "CHATBoneDog", 5) },
        { BaseID + 1915, new Location(BaseID +1915, "CHATpoppy", 5) },
        
        // Tadpole HQ
        { BaseID + 1331, new Location(BaseID +1331, "CHATmonthFrog", 6) },
        //{ BaseID + 1332, new Location(BaseID +1332, "VlogFrogMonth", 6) },
        { BaseID + 1333, new Location(BaseID +1333, "CHATMelissaStijn", 6) },
        { BaseID + 1334, new Location(BaseID +1334, "CHATfrogSushi", 6) },
        { BaseID + 1335, new Location(BaseID +1335, "CHATricky", 6) },
        { BaseID + 1336, new Location(BaseID +1336, "CHATsweatFrog", 6) },
        { BaseID + 1337, new Location(BaseID +1337, "CHATgameFrog", 6) },
        { BaseID + 1338, new Location(BaseID +1338, "CHATtaxFrog", 6) },
        { BaseID + 1339, new Location(BaseID +1339, "CHATRNDfrog", 6) },
        { BaseID + 1340, new Location(BaseID +1340, "CHATRNDFrog2", 6) },
        { BaseID + 1341, new Location(BaseID +1341, "CHATRNDFrog3", 6) },
        { BaseID + 1342, new Location(BaseID +1342, "CHATslackFrog", 6) },
        { BaseID + 1343, new Location(BaseID +1343, "CHATfrogacc", 6) },
        { BaseID + 1344, new Location(BaseID +1344, "CHATRoboFrog", 6) },
        { BaseID + 1345, new Location(BaseID +1345, "CHATAlice", 6) },
        { BaseID + 1346, new Location(BaseID +1346, "CHATpepperMain", 6) },
        { BaseID + 1347, new Location(BaseID +1347, "CHATGabi", 6) },
        { BaseID + 1348, new Location(BaseID +1348, "CHATVRfrog", 6) },
        { BaseID + 1349, new Location(BaseID +1349, "CHATFrogbucks", 6) },
        { BaseID + 1350, new Location(BaseID +1350, "CHATFrogMagic", 6) },
        { BaseID + 1351, new Location(BaseID +1351, "CHATArcadeBone", 6) },
        { BaseID + 1352, new Location(BaseID +1352, "CHATArcade", 6) },
        { BaseID + 1353, new Location(BaseID +1353, "CHATVlogFrog", 6) },
        { BaseID + 1354, new Location(BaseID +1354, "CHATassistant", 6) },
        { BaseID + 1355, new Location(BaseID +1355, "CHATtrainFrog", 6) },
        { BaseID + 1356, new Location(BaseID +1356, "CHATcoffeeFrog", 6) },
        { BaseID + 1357, new Location(BaseID +1357, "CHATclassicNiko", 6) },
        { BaseID + 1358, new Location(BaseID +1358, "CHATBorbie", 6) },
        { BaseID + 1359, new Location(BaseID +1359, "CHATSerschel", 6) },
        { BaseID + 1360, new Location(BaseID +1360, "CHATLouist", 6) },
        { BaseID + 1361, new Location(BaseID +1361, "CHATBlessley", 6) },
        { BaseID + 1362, new Location(BaseID +1362, "CHATFischer", 6) },
        { BaseID + 1363, new Location(BaseID +1363, "CHATMaster", 6) },
        { BaseID + 1364, new Location(BaseID +1364, "CHATTravis", 6) },
        { BaseID + 1365, new Location(BaseID +1365, "CHATMitch", 6) },
        { BaseID + 1366, new Location(BaseID +1366, "CHATMai", 6) },
        { BaseID + 1367, new Location(BaseID +1367, "CHATElevator", 6) },
        { BaseID + 1368, new Location(BaseID +1368, "CHATKing", 6) },
        { BaseID + 1446, new Location(BaseID +1446, "CHATCoastGaurd", 6) },
        { BaseID + 1907, new Location(BaseID +1907, "CHATBoneDog", 6) },
        { BaseID + 1914, new Location(BaseID +1914, "CHATdog", 6) },
    };
    
    public static readonly Dictionary<long, Location> ChatsanityLevelGarysGardenLocations = new()
    {
        // Chatsanity
        { BaseID + 1380, new Location(BaseID + 1380, "CHATGary", 23) },
        { BaseID + 1381, new Location(BaseID + 1381, "CHATGaryFrog1", 23) },
        { BaseID + 1382, new Location(BaseID + 1382, "CHATGaryFrog2", 23) },
        { BaseID + 1383, new Location(BaseID + 1383, "CHATGaryFrog3", 23) },
        { BaseID + 1384, new Location(BaseID + 1384, "CHATGaryFrog4", 23) },
        { BaseID + 1385, new Location(BaseID + 1385, "CHATGaryFrog5", 23) },
        { BaseID + 1386, new Location(BaseID + 1386, "CHATGaryFrog6", 23) },
        { BaseID + 1387, new Location(BaseID + 1387, "CHATGaryFrog7", 23) },
        { BaseID + 1388, new Location(BaseID + 1388, "CHATGaryFrog8", 23) },
        { BaseID + 1389, new Location(BaseID + 1389, "CHATGaryFrog9", 23) },
        { BaseID + 1390, new Location(BaseID + 1390, "CHATGaryFrog10", 23) },
        { BaseID + 1391, new Location(BaseID + 1391, "CHATGaryFrog11", 23) },
        { BaseID + 1392, new Location(BaseID + 1392, "CHATGunter", 23) },
        { BaseID + 1393, new Location(BaseID + 1393, "CHATMitch", 23) },
        { BaseID + 1394, new Location(BaseID + 1394, "CHATMai", 23) },
        { BaseID + 1447, new Location(BaseID +1447, "CHATCoastGaurd", 23) },
    };
    
    public static readonly Dictionary<long, Location> ChatsanityGlobalLocations = new()
    {
        // Chats
        { BaseID + 2000, new Location(BaseID +2000, "CHATPepper", 0) },
        { BaseID + 2001, new Location(BaseID +2001, "CHATMata", 0) },
        { BaseID + 2002, new Location(BaseID +2002, "CHATFetchInfo", 0) },
        { BaseID + 2003, new Location(BaseID +2003, "CHATFetchQuest", 0) },
        { BaseID + 2004, new Location(BaseID +2004, "CHATBlastFrog", 0) },
        { BaseID + 2005, new Location(BaseID +2005, "CHATKiosk", 0) },
        { BaseID + 2006, new Location(BaseID +2006, "CHATMoomy", 0) },
        { BaseID + 2007, new Location(BaseID +2007, "CHATBlessley", 0) },
        { BaseID + 2008, new Location(BaseID +2008, "CHATVlogFrog", 0) },
        { BaseID + 2009, new Location(BaseID +2009, "CHATLouist", 0) },
        { BaseID + 2010, new Location(BaseID +2010, "CHATSerschel", 0) },
        { BaseID + 2011, new Location(BaseID +2011, "CHATDustan", 0) },
        { BaseID + 2012, new Location(BaseID +2012, "CHATTravis", 0) },
        { BaseID + 2013, new Location(BaseID +2013, "CHATTrixie", 0) },
        { BaseID + 2014, new Location(BaseID +2014, "CHATMitch", 0) },
        { BaseID + 2015, new Location(BaseID +2015, "CHATMai", 0) },
        { BaseID + 2016, new Location(BaseID +2016, "CHATGunter", 0) },
        { BaseID + 2017, new Location(BaseID +2017, "CHATGabi", 0) },
        { BaseID + 2018, new Location(BaseID +2018, "CHATGamer", 0) },
        { BaseID + 2019, new Location(BaseID +2019, "CHATNina", 0) },
        { BaseID + 2020, new Location(BaseID +2020, "CHATStijn", 0) },
        { BaseID + 2021, new Location(BaseID +2021, "CHATMelissa", 0) },
        { BaseID + 2022, new Location(BaseID +2022, "CHATFischer", 0) },
        { BaseID + 2023, new Location(BaseID +2023, "CHATKing", 0) },
        { BaseID + 2024, new Location(BaseID +2024, "CHATPoppy", 0) },
        { BaseID + 2025, new Location(BaseID +2025, "CHATPaul", 0) },
        { BaseID + 2026, new Location(BaseID +2026, "CHATFrogtective", 0) },
        { BaseID + 2027, new Location(BaseID +2027, "CHATPelly", 0) },
        //{ BaseID + 2028, new Location(BaseID +2028, "CHATPelican", 0) },
        { BaseID + 2029, new Location(BaseID +2029, "CHATMinoes", 0) },
        { BaseID + 2030, new Location(BaseID +2030, "CHATMaggie", 0) },
        { BaseID + 2031, new Location(BaseID +2031, "CHATCarrot", 0) },
        { BaseID + 2032, new Location(BaseID +2032, "CHATMahjongFrog", 0) },
        { BaseID + 2033, new Location(BaseID +2033, "CHATCoastGaurd", 0) },
        { BaseID + 2034, new Location(BaseID +2034, "CHATBritney", 0) },
        { BaseID + 2035, new Location(BaseID +2035, "CHATfrogFloaty", 0) },
        { BaseID + 2036, new Location(BaseID +2036, "CHATfrogSmallTalk", 0) },
        { BaseID + 2037, new Location(BaseID +2037, "CHATofficeCat", 1) },
        { BaseID + 2038, new Location(BaseID +2038, "CHAThbcNervousFrog", 1) },
        { BaseID + 2039, new Location(BaseID +2039, "CHAThbcToughFrog", 1) },
        { BaseID + 2040, new Location(BaseID +2040, "CHAThbcImpatientFrog", 1) },
        { BaseID + 2041, new Location(BaseID +2041, "CHAThbcJiji", 1) },
        { BaseID + 2042, new Location(BaseID +2042, "CHATbreakFrog", 1) },
        { BaseID + 2043, new Location(BaseID +2043, "CHAThbcSimon", 1) },
        { BaseID + 2044, new Location(BaseID +2044, "CHATbrooklynFrog", 1) },
        { BaseID + 2045, new Location(BaseID +2045, "CHATFlowerShovel", 1) },
        { BaseID + 2046, new Location(BaseID +2046, "CHATFlowerPlant", 1) },
        { BaseID + 2047, new Location(BaseID +2047, "CHATfrogHUD", 1) },
        { BaseID + 2048, new Location(BaseID +2048, "CHATArcadeBone", 1) },
        { BaseID + 2049, new Location(BaseID +2049, "CHATArcade", 1) },
        { BaseID + 2050, new Location(BaseID +2050, "CHATHandsomeFrog", 1) },
        { BaseID + 2051, new Location(BaseID +2051, "CHATTrainFrog", 1) },
        { BaseID + 2052, new Location(BaseID +2052, "CHATForestGull", 1) },
        { BaseID + 2053, new Location(BaseID +2053, "CHATHQGull", 1) },
        { BaseID + 2054, new Location(BaseID +2054, "CHATtownGullNoline", 1) },
        { BaseID + 2055, new Location(BaseID +2055, "CHATbabyGull", 1) },
        { BaseID + 2056, new Location(BaseID +2056, "CHATcultureGull", 1) },
        { BaseID + 2057, new Location(BaseID +2057, "CHATtipGull1", 1) },
        { BaseID + 2058, new Location(BaseID +2058, "CHATtipGull2", 1) },
        { BaseID + 2059, new Location(BaseID +2059, "CHATtipGull3", 1) },
        { BaseID + 2060, new Location(BaseID +2060, "CHATlockBird", 1) },
        { BaseID + 2061, new Location(BaseID +2061, "CHATtownGull1", 1) },
        { BaseID + 2062, new Location(BaseID +2062, "CHATtownGull2", 1) },
        { BaseID + 2063, new Location(BaseID +2063, "CHATtownGull3", 1) },
        { BaseID + 2064, new Location(BaseID +2064, "CHATButtonBird", 1) },
        { BaseID + 2065, new Location(BaseID +2065, "CHATPostman", 1) },
        { BaseID + 2066, new Location(BaseID +2066, "CHATdragon", 1) },
        { BaseID + 2067, new Location(BaseID +2067, "CHATstijnsDad", 1) },
        { BaseID + 2068, new Location(BaseID +2068, "CHATstijnsMom", 1) },
        { BaseID + 2069, new Location(BaseID +2069, "CHATtreeFrog", 1) },
        { BaseID + 2070, new Location(BaseID +2070, "CHATMysteriousDoe", 1) },
        { BaseID + 2071, new Location(BaseID +2071, "CHATTurbineStag", 1) },
        { BaseID + 2072, new Location(BaseID +2072, "CHATSteamyStag", 1) },
        { BaseID + 2073, new Location(BaseID +2073, "CHATPoolDoe", 1) },
        { BaseID + 2074, new Location(BaseID +2074, "CHATLoudStag", 1) },
        { BaseID + 2075, new Location(BaseID +2075, "CHATFearDeer", 1) },
        { BaseID + 2076, new Location(BaseID +2076, "CHATDiveDoe", 1) },
        { BaseID + 2077, new Location(BaseID +2077, "CHATcaveDoe", 1) },
        { BaseID + 2078, new Location(BaseID +2078, "CHATflippy", 2) },
        { BaseID + 2079, new Location(BaseID +2079, "CHATjippy", 2) },
        { BaseID + 2080, new Location(BaseID +2080, "CHATmippy", 2) },
        { BaseID + 2081, new Location(BaseID +2081, "CHATskippy", 2) },
        { BaseID + 2082, new Location(BaseID +2082, "CHATtippy", 2) },
        { BaseID + 2083, new Location(BaseID +2083, "CHATbunkid1", 2) },
        { BaseID + 2084, new Location(BaseID +2084, "CHATbunkid2", 2) },
        { BaseID + 2085, new Location(BaseID +2085, "CHATbunkid3", 2) },
        { BaseID + 2086, new Location(BaseID +2086, "CHATbunkid4", 2) },
        { BaseID + 2087, new Location(BaseID +2087, "CHATbundad", 2) },
        { BaseID + 2088, new Location(BaseID +2088, "CHATbunmom", 2) },
        { BaseID + 2089, new Location(BaseID +2089, "CHATWoodisch", 2) },
        { BaseID + 2090, new Location(BaseID +2090, "CHATScarefrog", 2) },
        { BaseID + 2091, new Location(BaseID +2091, "CHATTreeMan", 2) },
        //{ BaseID + 2092, new Location(BaseID +2092, "CHATScarefrog", 2) },
        { BaseID + 2093, new Location(BaseID +2093, "CHAThatkid", 2) },
        { BaseID + 2094, new Location(BaseID +2094, "CHATVacationFrog", 2) },
        { BaseID + 2095, new Location(BaseID +2095, "CHATFizzy", 2) },
        { BaseID + 2096, new Location(BaseID +2096, "CHATMomGull", 2) },
        { BaseID + 2097, new Location(BaseID +2097, "CHATMomGull2", 2) },
        { BaseID + 2098, new Location(BaseID +2098, "CHATbabyGull2", 2) },
        { BaseID + 2099, new Location(BaseID +2099, "CHATdirk", 2) },
        { BaseID + 2100, new Location(BaseID +2100, "CHATmonkey1", 2) },
        //{ BaseID + 2101, new Location(BaseID +2101, "CHAT", 2) },
        //{ BaseID + 2102, new Location(BaseID +2102, "CHAT", 2) },
        { BaseID + 2103, new Location(BaseID +2103, "CHATmonkey2", 2) },
        { BaseID + 2104, new Location(BaseID +2104, "CHATmonkey3", 2) },
        { BaseID + 2105, new Location(BaseID +2105, "CHATsteamyStag", 2) },
        { BaseID + 2106, new Location(BaseID +2106, "CHATsteamyDoe", 2) },
        { BaseID + 2107, new Location(BaseID +2107, "CHATSnowFrog", 2) },
        { BaseID + 2108, new Location(BaseID +2108, "CHATfrogBoil", 2) },
        { BaseID + 2109, new Location(BaseID +2109, "CHATPenny", 2) },
        { BaseID + 2110, new Location(BaseID +2110, "CHATgashadokuro", 2) },
        { BaseID + 2111, new Location(BaseID +2111, "CHATtbhCarl", 2) },
        { BaseID + 2112, new Location(BaseID +2112, "CHATtbhJess", 2) },
        { BaseID + 2113, new Location(BaseID +2113, "CHATtbhMiki", 3) },
        { BaseID + 2114, new Location(BaseID +2114, "CHATtbhBiki", 3) },
        { BaseID + 2115, new Location(BaseID +2115, "CHATtbhWess", 3) },
        //{ BaseID + 2116, new Location(BaseID +2116, "CHATmahjongFrog", 3) },
        { BaseID + 2117, new Location(BaseID +2117, "CHATtbhMonty", 3) },
        { BaseID + 2118, new Location(BaseID +2118, "CHATUnderhero", 3) },
        { BaseID + 2119, new Location(BaseID +2119, "CHATmonthFrog", 3) },
        //{ BaseID + 2120, new Location(BaseID +2120, "CHAT", 3) },
        { BaseID + 2121, new Location(BaseID +2121, "CHATfrogSushi", 3) },
        { BaseID + 2122, new Location(BaseID +2122, "CHATricky", 3) },
        { BaseID + 2123, new Location(BaseID +2123, "CHATsweatFrog", 3) },
        { BaseID + 2124, new Location(BaseID +2124, "CHATgameFrog", 3) },
        { BaseID + 2125, new Location(BaseID +2125, "CHATtaxFrog", 3) },
        { BaseID + 2126, new Location(BaseID +2126, "CHATRNDFrog2", 3) },
        { BaseID + 2127, new Location(BaseID +2127, "CHATRNDFrog3", 3) },
        { BaseID + 2128, new Location(BaseID +2128, "CHATRNDfrog", 3) },
        { BaseID + 2129, new Location(BaseID +2129, "CHATslackFrog", 3) },
        { BaseID + 2130, new Location(BaseID +2130, "CHATfrogacc", 3) },
        { BaseID + 2131, new Location(BaseID +2131, "CHATRoboFrog", 3) },
        { BaseID + 2132, new Location(BaseID +2132, "CHATAlice", 3) },
        { BaseID + 2133, new Location(BaseID +2133, "CHATVRfrog", 3) },
        { BaseID + 2134, new Location(BaseID +2134, "CHATFrogbucks", 3) },
        { BaseID + 2135, new Location(BaseID +2135, "CHATFrogMagic", 3) },
        { BaseID + 2136, new Location(BaseID +2136, "CHATassistant", 3) },
        { BaseID + 2137, new Location(BaseID +2137, "CHATcoffeeFrog", 3) },
        { BaseID + 2138, new Location(BaseID +2138, "CHATclassicNiko", 3) },
        { BaseID + 2139, new Location(BaseID +2139, "CHATBorbie", 3) },
        { BaseID + 2140, new Location(BaseID +2140, "CHATMaster", 3) },
        { BaseID + 2141, new Location(BaseID +2141, "CHATElevator", 3) },
        { BaseID + 2142, new Location(BaseID +2142, "CHATTipFrog", 3) },
        { BaseID + 2143, new Location(BaseID +2143, "CHATGary", 3) },
        { BaseID + 2144, new Location(BaseID +2144, "CHATGaryFrog1", 3) },
        { BaseID + 2145, new Location(BaseID +2145, "CHATGaryFrog2", 3) },
        { BaseID + 2146, new Location(BaseID +2146, "CHATGaryFrog3", 3) },
        { BaseID + 2147, new Location(BaseID +2147, "CHATGaryFrog4", 3) },
        { BaseID + 2148, new Location(BaseID +2148, "CHATGaryFrog5", 3) },
        { BaseID + 2149, new Location(BaseID +2149, "CHATGaryFrog6", 3) },
        { BaseID + 2150, new Location(BaseID +2150, "CHATGaryFrog7", 3) },
        { BaseID + 2151, new Location(BaseID +2151, "CHATGaryFrog8", 3) },
        { BaseID + 2152, new Location(BaseID +2152, "CHATGaryFrog10", 3) },
        { BaseID + 2153, new Location(BaseID +2153, "CHATGaryFrog11", 3) },
        { BaseID + 2154, new Location(BaseID +2154, "CHATBoneDog", 3) },
        { BaseID + 2155, new Location(BaseID +2155, "CHATkappa", 3) },
        { BaseID + 2156, new Location(BaseID +2156, "CHATdog", 3) },
        { BaseID + 2157, new Location(BaseID +2157, "CHATdog2", 3) },
        { BaseID + 2158, new Location(BaseID +2158, "CHATfrogFlowerHint1", 3) },
        { BaseID + 2159, new Location(BaseID +2159, "CHATfrogFlowerHint2", 3) },
    };
    
    public static readonly Dictionary<long, Location> ChatsanityNikoThoughtsLocations = new()
    {
        // Thoughts
        { BaseID + 1400, new Location(BaseID + 1400, "nikoHBCStatue", 1) },
        { BaseID + 1401, new Location(BaseID + 1401, "nikoHBCSnack", 1) },
        { BaseID + 1402, new Location(BaseID + 1402, "nikoHBCSticky", 1) },
        { BaseID + 1403, new Location(BaseID + 1403, "nikoHBCHarbor", 1) },
        { BaseID + 1404, new Location(BaseID + 1404, "nikoHBCBench", 1) },
        
        // Turbine Town
        { BaseID + 1405, new Location(BaseID + 1405, "nikoTTHaring", 2) },
        { BaseID + 1406, new Location(BaseID + 1406, "nikoSCF", 2) },
        { BaseID + 1407, new Location(BaseID + 1407, "nikoTTTown", 2) },
        { BaseID + 1408, new Location(BaseID + 1408, "nikoTTCollider", 2) },
        { BaseID + 1409, new Location(BaseID + 1409, "nikoSpacefrogs", 2) },
        { BaseID + 1410, new Location(BaseID + 1410, "nikoTTGate", 2) },
        
        // Salmon Creek Forest
        { BaseID + 1411, new Location(BaseID + 1411, "nikoSCRocks", 3) },
        { BaseID + 1412, new Location(BaseID + 1412, "nikoMoneySmell", 3) },
        { BaseID + 1413, new Location(BaseID + 1413, "nikoSCFall", 3) },
        
        // Public Pool
        { BaseID + 1414, new Location(BaseID + 1414, "nikoPPVape", 4) },
        { BaseID + 1415, new Location(BaseID + 1415, "nikoBall", 4) },
        { BaseID + 1416, new Location(BaseID + 1416, "nikoPPBath", 4) },
        { BaseID + 1417, new Location(BaseID + 1417, "nikoPP2D", 4) },
        { BaseID + 1418, new Location(BaseID + 1418, "nikoPink", 4) },
        { BaseID + 1419, new Location(BaseID + 1419, "nikoCrime", 4) },
        
        // Bathhouse
        { BaseID + 1420, new Location(BaseID + 1420, "nikoBHMaintain", 5) },
        { BaseID + 1421, new Location(BaseID + 1421, "nikoBHNinja", 5) },
        { BaseID + 1422, new Location(BaseID + 1422, "nikoBHEcho", 5) },
        { BaseID + 1423, new Location(BaseID + 1423, "nikoBHGold", 5) },
        { BaseID + 1424, new Location(BaseID + 1424, "nikoBHHaiku", 5) },
        { BaseID + 1425, new Location(BaseID + 1425, "nikoBHMainBuilding", 5) },
        { BaseID + 1426, new Location(BaseID + 1426, "nikoBHButton", 5) },
        
        // Tadpole HQ
        { BaseID + 1427, new Location(BaseID + 1427, "inspectTPIPond", 6) },
        { BaseID + 1428, new Location(BaseID + 1428, "nikoFish", 6) },
        { BaseID + 1429, new Location(BaseID + 1429, "nikoStatue", 6) },
        { BaseID + 1430, new Location(BaseID + 1430, "nikoTPINightmare", 6) },
    };
    
    public static readonly Dictionary<long, Location> BugsanityLocations = new()
    {
        // Bugs
        { BaseID + 1501, new Location(BaseID + 1501, "Bug1", 1) },
        { BaseID + 1502, new Location(BaseID + 1502, "Bug2", 1) },
        { BaseID + 1503, new Location(BaseID + 1503, "Bug3", 1) },
        { BaseID + 1504, new Location(BaseID + 1504, "Bug4", 1) },
        { BaseID + 1505, new Location(BaseID + 1505, "Bug5", 1) },
        { BaseID + 1506, new Location(BaseID + 1506, "Bug6", 1) },
        { BaseID + 1507, new Location(BaseID + 1507, "Bug7", 1) },
        { BaseID + 1508, new Location(BaseID + 1508, "Bug8", 1) },
        { BaseID + 1509, new Location(BaseID + 1509, "Bug9", 1) },
        { BaseID + 1510, new Location(BaseID + 1510, "Bug10", 1) },
        { BaseID + 1511, new Location(BaseID + 1511, "Bug11", 1) },
        { BaseID + 1512, new Location(BaseID + 1512, "Bug12", 1) },
        { BaseID + 1513, new Location(BaseID + 1513, "Bug13", 1) },
        { BaseID + 1514, new Location(BaseID + 1514, "Bug14", 1) },
        { BaseID + 1515, new Location(BaseID + 1515, "Bug15", 1) },
        { BaseID + 1516, new Location(BaseID + 1516, "Bug16", 1) },
        { BaseID + 1517, new Location(BaseID + 1517, "Bug17", 1) },
        { BaseID + 1518, new Location(BaseID + 1518, "Bug18", 1) },
        { BaseID + 1519, new Location(BaseID + 1519, "Bug19", 1) },
        { BaseID + 1520, new Location(BaseID + 1520, "Bug20", 1) },
        { BaseID + 1521, new Location(BaseID + 1521, "Bug21", 1) },
        { BaseID + 1522, new Location(BaseID + 1522, "Bug22", 1) },
        { BaseID + 1523, new Location(BaseID + 1523, "Bug23", 1) },
        { BaseID + 1524, new Location(BaseID + 1524, "Bug24", 1) },
        { BaseID + 1525, new Location(BaseID + 1525, "Bug25", 1) },
        { BaseID + 1526, new Location(BaseID + 1526, "Bug26", 1) },
        { BaseID + 1527, new Location(BaseID + 1527, "Bug27", 1) },
        { BaseID + 1528, new Location(BaseID + 1528, "Bug28", 1) },
        { BaseID + 1529, new Location(BaseID + 1529, "Bug29", 1) },
        { BaseID + 1530, new Location(BaseID + 1530, "Bug30", 1) },
        { BaseID + 1531, new Location(BaseID + 1531, "Bug31", 1) },
        { BaseID + 1532, new Location(BaseID + 1532, "Bug32", 1) },
        { BaseID + 1533, new Location(BaseID + 1533, "Bug33", 1) },
        { BaseID + 1534, new Location(BaseID + 1534, "Bug34", 1) },
        { BaseID + 1535, new Location(BaseID + 1535, "Bug35", 1) },
        { BaseID + 1536, new Location(BaseID + 1536, "Bug36", 1) },
        { BaseID + 1537, new Location(BaseID + 1537, "Bug37", 1) },
        { BaseID + 1538, new Location(BaseID + 1538, "Bug38", 1) },
        { BaseID + 1539, new Location(BaseID + 1539, "Bug39", 1) },
        { BaseID + 1540, new Location(BaseID + 1540, "Bug40", 1) },
        { BaseID + 1541, new Location(BaseID + 1541, "Bug41", 1) },
        { BaseID + 1542, new Location(BaseID + 1542, "Bug42", 1) },
        { BaseID + 1543, new Location(BaseID + 1543, "Bug43", 1) },
        { BaseID + 1544, new Location(BaseID + 1544, "Bug44", 1) },
        { BaseID + 1545, new Location(BaseID + 1545, "Bug45", 1) },
        { BaseID + 1546, new Location(BaseID + 1546, "Bug46", 1) },
        { BaseID + 1547, new Location(BaseID + 1547, "Bug47", 1) },
        { BaseID + 1548, new Location(BaseID + 1548, "Bug48", 1) },
        { BaseID + 1549, new Location(BaseID + 1549, "Bug49", 1) },
        { BaseID + 1550, new Location(BaseID + 1550, "Bug50", 1) },
        { BaseID + 1551, new Location(BaseID + 1551, "Bug51", 1) },
        { BaseID + 1552, new Location(BaseID + 1552, "Bug52", 1) },
        { BaseID + 1553, new Location(BaseID + 1553, "Bug53", 1) },
        { BaseID + 1554, new Location(BaseID + 1554, "Bug54", 1) },
        { BaseID + 1555, new Location(BaseID + 1555, "Bug55", 1) },
        { BaseID + 1556, new Location(BaseID + 1556, "Bug56", 1) },
        { BaseID + 1557, new Location(BaseID + 1557, "Bug57", 1) },
        { BaseID + 1558, new Location(BaseID + 1558, "Bug58", 1) },
        
        { BaseID + 1559, new Location(BaseID + 1559, "Bug1", 2) },
        { BaseID + 1560, new Location(BaseID + 1560, "Bug2", 2) },
        { BaseID + 1561, new Location(BaseID + 1561, "Bug3", 2) },
        { BaseID + 1562, new Location(BaseID + 1562, "Bug4", 2) },
        { BaseID + 1563, new Location(BaseID + 1563, "Bug5", 2) },
        { BaseID + 1564, new Location(BaseID + 1564, "Bug6", 2) },
        { BaseID + 1565, new Location(BaseID + 1565, "Bug7", 2) },
        { BaseID + 1566, new Location(BaseID + 1566, "Bug8", 2) },
        { BaseID + 1567, new Location(BaseID + 1567, "Bug9", 2) },
        { BaseID + 1568, new Location(BaseID + 1568, "Bug10",2) },
        { BaseID + 1569, new Location(BaseID + 1569, "Bug11",2) },
        { BaseID + 1570, new Location(BaseID + 1570, "Bug12",2) },
        { BaseID + 1571, new Location(BaseID + 1571, "Bug13",2) },
        { BaseID + 1572, new Location(BaseID + 1572, "Bug14",2) },
        { BaseID + 1573, new Location(BaseID + 1573, "Bug15",2) },
        { BaseID + 1574, new Location(BaseID + 1574, "Bug16",2) },
        { BaseID + 1575, new Location(BaseID + 1575, "Bug17",2) },
        { BaseID + 1576, new Location(BaseID + 1576, "Bug18",2) },
        { BaseID + 1577, new Location(BaseID + 1577, "Bug19",2) },
        { BaseID + 1578, new Location(BaseID + 1578, "Bug20",2) },
        { BaseID + 1579, new Location(BaseID + 1579, "Bug21",2) },
        { BaseID + 1580, new Location(BaseID + 1580, "Bug22",2) },
        { BaseID + 1581, new Location(BaseID + 1581, "Bug23",2) },
        { BaseID + 1582, new Location(BaseID + 1582, "Bug24",2) },
        { BaseID + 1583, new Location(BaseID + 1583, "Bug25",2) },
        { BaseID + 1584, new Location(BaseID + 1584, "Bug26",2) },
        { BaseID + 1585, new Location(BaseID + 1585, "Bug27",2) },
        { BaseID + 1586, new Location(BaseID + 1586, "Bug28",2) },
        { BaseID + 1587, new Location(BaseID + 1587, "Bug29",2) },
        { BaseID + 1588, new Location(BaseID + 1588, "Bug30",2) },
        { BaseID + 1589, new Location(BaseID + 1589, "Bug31",2) },
        { BaseID + 1590, new Location(BaseID + 1590, "Bug32",2) },
        { BaseID + 1591, new Location(BaseID + 1591, "Bug33",2) },
        { BaseID + 1592, new Location(BaseID + 1592, "Bug34",2) },
        { BaseID + 1593, new Location(BaseID + 1593, "Bug35",2) },
        { BaseID + 1594, new Location(BaseID + 1594, "Bug36",2) },
        { BaseID + 1595, new Location(BaseID + 1595, "Bug37",2) },
        { BaseID + 1596, new Location(BaseID + 1596, "Bug38",2) },
        { BaseID + 1597, new Location(BaseID + 1597, "Bug39",2) },
        { BaseID + 1598, new Location(BaseID + 1598, "Bug40",2) },
        { BaseID + 1599, new Location(BaseID + 1599, "Bug41",2) },
        { BaseID + 1600, new Location(BaseID + 1600, "Bug42",2) },
        { BaseID + 1601, new Location(BaseID + 1601, "Bug43",2) },
        { BaseID + 1602, new Location(BaseID + 1602, "Bug44",2) },
        { BaseID + 1603, new Location(BaseID + 1603, "Bug45",2) },
        { BaseID + 1604, new Location(BaseID + 1604, "Bug46",2) },
        { BaseID + 1605, new Location(BaseID + 1605, "Bug47",2) },
        { BaseID + 1606, new Location(BaseID + 1606, "Bug48",2) },
        { BaseID + 1607, new Location(BaseID + 1607, "Bug49",2) },
        { BaseID + 1608, new Location(BaseID + 1608, "Bug50",2) },
        { BaseID + 1609, new Location(BaseID + 1609, "Bug51",2) },
        { BaseID + 1610, new Location(BaseID + 1610, "Bug52",2) },
        { BaseID + 1611, new Location(BaseID + 1611, "Bug53",2) },
        { BaseID + 1612, new Location(BaseID + 1612, "Bug54",2) },
        { BaseID + 1613, new Location(BaseID + 1613, "Bug55",2) },
        { BaseID + 1614, new Location(BaseID + 1614, "Bug56",2) },
        { BaseID + 1615, new Location(BaseID + 1615, "Bug57",2) },
        { BaseID + 1616, new Location(BaseID + 1616, "Bug58",2) },
        
        { BaseID + 1617, new Location(BaseID + 1617, "Bug1", 3) },
        { BaseID + 1618, new Location(BaseID + 1618, "Bug2", 3) },
        { BaseID + 1619, new Location(BaseID + 1619, "Bug3", 3) },
        { BaseID + 1620, new Location(BaseID + 1620, "Bug4", 3) },
        { BaseID + 1621, new Location(BaseID + 1621, "Bug5", 3) },
        { BaseID + 1622, new Location(BaseID + 1622, "Bug6", 3) },
        { BaseID + 1623, new Location(BaseID + 1623, "Bug7", 3) },
        { BaseID + 1624, new Location(BaseID + 1624, "Bug8", 3) },
        { BaseID + 1625, new Location(BaseID + 1625, "Bug9", 3) },
        { BaseID + 1626, new Location(BaseID + 1626, "Bug10", 3) },
        { BaseID + 1627, new Location(BaseID + 1627, "Bug11", 3) },
        { BaseID + 1628, new Location(BaseID + 1628, "Bug12", 3) },
        { BaseID + 1629, new Location(BaseID + 1629, "Bug13", 3) },
        { BaseID + 1630, new Location(BaseID + 1630, "Bug14", 3) },
        { BaseID + 1631, new Location(BaseID + 1631, "Bug15", 3) },
        { BaseID + 1632, new Location(BaseID + 1632, "Bug16", 3) },
        { BaseID + 1633, new Location(BaseID + 1633, "Bug17", 3) },
        { BaseID + 1634, new Location(BaseID + 1634, "Bug18", 3) },
        { BaseID + 1635, new Location(BaseID + 1635, "Bug19", 3) },
        { BaseID + 1636, new Location(BaseID + 1636, "Bug20", 3) },
        { BaseID + 1637, new Location(BaseID + 1637, "Bug21", 3) },
        { BaseID + 1638, new Location(BaseID + 1638, "Bug22", 3) },
        { BaseID + 1639, new Location(BaseID + 1639, "Bug23", 3) },
        { BaseID + 1640, new Location(BaseID + 1640, "Bug24", 3) },
        { BaseID + 1641, new Location(BaseID + 1641, "Bug25", 3) },
        { BaseID + 1642, new Location(BaseID + 1642, "Bug26", 3) },
        { BaseID + 1643, new Location(BaseID + 1643, "Bug27", 3) },
        { BaseID + 1644, new Location(BaseID + 1644, "Bug28", 3) },
        { BaseID + 1645, new Location(BaseID + 1645, "Bug29", 3) },
        { BaseID + 1646, new Location(BaseID + 1646, "Bug30", 3) },
        { BaseID + 1647, new Location(BaseID + 1647, "Bug31", 3) },
        { BaseID + 1648, new Location(BaseID + 1648, "Bug32", 3) },
        { BaseID + 1649, new Location(BaseID + 1649, "Bug33", 3) },
        { BaseID + 1650, new Location(BaseID + 1650, "Bug34", 3) },
        { BaseID + 1651, new Location(BaseID + 1651, "Bug35", 3) },
        { BaseID + 1652, new Location(BaseID + 1652, "Bug36", 3) },
        { BaseID + 1653, new Location(BaseID + 1653, "Bug37", 3) },
        { BaseID + 1654, new Location(BaseID + 1654, "Bug38", 3) },
        { BaseID + 1655, new Location(BaseID + 1655, "Bug39", 3) },
        { BaseID + 1656, new Location(BaseID + 1656, "Bug40", 3) },
        { BaseID + 1657, new Location(BaseID + 1657, "Bug41", 3) },
        { BaseID + 1658, new Location(BaseID + 1658, "Bug42", 3) },
        { BaseID + 1659, new Location(BaseID + 1659, "Bug43", 3) },
        { BaseID + 1660, new Location(BaseID + 1660, "Bug44", 3) },
        { BaseID + 1661, new Location(BaseID + 1661, "Bug45", 3) },
        { BaseID + 1662, new Location(BaseID + 1662, "Bug46", 3) },
        { BaseID + 1663, new Location(BaseID + 1663, "Bug47", 3) },
        { BaseID + 1664, new Location(BaseID + 1664, "Bug48", 3) },
        { BaseID + 1665, new Location(BaseID + 1665, "Bug49", 3) },
        { BaseID + 1666, new Location(BaseID + 1666, "Bug50", 3) },
        { BaseID + 1667, new Location(BaseID + 1667, "Bug51", 3) },
        { BaseID + 1668, new Location(BaseID + 1668, "Bug52", 3) },
        { BaseID + 1669, new Location(BaseID + 1669, "Bug53", 3) },
        { BaseID + 1670, new Location(BaseID + 1670, "Bug54", 3) },
        { BaseID + 1671, new Location(BaseID + 1671, "Bug55", 3) },
        { BaseID + 1672, new Location(BaseID + 1672, "Bug56", 3) },
        { BaseID + 1673, new Location(BaseID + 1673, "Bug57", 3) },
        { BaseID + 1674, new Location(BaseID + 1674, "Bug58", 3) },
        { BaseID + 1675, new Location(BaseID + 1675, "Bug59", 3) },
        { BaseID + 1676, new Location(BaseID + 1676, "Bug60", 3) },
        { BaseID + 1677, new Location(BaseID + 1677, "Bug61", 3) },
        { BaseID + 1678, new Location(BaseID + 1678, "Bug62", 3) },
        { BaseID + 1679, new Location(BaseID + 1679, "Bug63", 3) },
        { BaseID + 1680, new Location(BaseID + 1680, "Bug64", 3) },
        { BaseID + 1681, new Location(BaseID + 1681, "Bug65", 3) },
        { BaseID + 1682, new Location(BaseID + 1682, "Bug66", 3) },
        { BaseID + 1683, new Location(BaseID + 1683, "Bug67", 3) },
        { BaseID + 1684, new Location(BaseID + 1684, "Bug68", 3) },
        { BaseID + 1685, new Location(BaseID + 1685, "Bug69", 3) },
        { BaseID + 1686, new Location(BaseID + 1686, "Bug70", 3) },
        { BaseID + 1687, new Location(BaseID + 1687, "Bug71", 3) },
        { BaseID + 1688, new Location(BaseID + 1688, "Bug72", 3) },
        { BaseID + 1689, new Location(BaseID + 1689, "Bug73", 3) },
        { BaseID + 1690, new Location(BaseID + 1690, "Bug74", 3) },
        { BaseID + 1691, new Location(BaseID + 1691, "Bug75", 3) },
        { BaseID + 1692, new Location(BaseID + 1692, "Bug76", 3) },
        { BaseID + 1693, new Location(BaseID + 1693, "Bug77", 3) },
        { BaseID + 1694, new Location(BaseID + 1694, "Bug78", 3) },
        { BaseID + 1695, new Location(BaseID + 1695, "Bug79", 3) },
        { BaseID + 1696, new Location(BaseID + 1696, "Bug80", 3) },
        { BaseID + 1697, new Location(BaseID + 1697, "Bug81", 3) },
        { BaseID + 1698, new Location(BaseID + 1698, "Bug82", 3) },
        { BaseID + 1699, new Location(BaseID + 1699, "Bug83", 3) },
        { BaseID + 1700, new Location(BaseID + 1700, "Bug84", 3) },
        { BaseID + 1701, new Location(BaseID + 1701, "Bug85", 3) },
        { BaseID + 1702, new Location(BaseID + 1702, "Bug86", 3) },
        { BaseID + 1703, new Location(BaseID + 1703, "Bug87", 3) },
        { BaseID + 1704, new Location(BaseID + 1704, "Bug88", 3) },
        { BaseID + 1705, new Location(BaseID + 1705, "Bug89", 3) },
        
        { BaseID + 1706, new Location(BaseID + 1706, "Bug1", 4) },
        { BaseID + 1707, new Location(BaseID + 1707, "Bug2", 4) },
        { BaseID + 1708, new Location(BaseID + 1708, "Bug3", 4) },
        { BaseID + 1709, new Location(BaseID + 1709, "Bug4", 4) },
        { BaseID + 1710, new Location(BaseID + 1710, "Bug5", 4) },
        { BaseID + 1711, new Location(BaseID + 1711, "Bug6", 4) },
        { BaseID + 1712, new Location(BaseID + 1712, "Bug7", 4) },
        { BaseID + 1713, new Location(BaseID + 1713, "Bug8", 4) },
        { BaseID + 1714, new Location(BaseID + 1714, "Bug9", 4) },
        { BaseID + 1715, new Location(BaseID + 1715, "Bug10", 4) },
        { BaseID + 1716, new Location(BaseID + 1716, "Bug11", 4) },
        { BaseID + 1717, new Location(BaseID + 1717, "Bug12", 4) },
        { BaseID + 1718, new Location(BaseID + 1718, "Bug13", 4) },
        { BaseID + 1719, new Location(BaseID + 1719, "Bug14", 4) },
        { BaseID + 1720, new Location(BaseID + 1720, "Bug15", 4) },
        { BaseID + 1721, new Location(BaseID + 1721, "Bug16", 4) },
        { BaseID + 1722, new Location(BaseID + 1722, "Bug17", 4) },
        { BaseID + 1723, new Location(BaseID + 1723, "Bug18", 4) },
        { BaseID + 1724, new Location(BaseID + 1724, "Bug19", 4) },
        { BaseID + 1725, new Location(BaseID + 1725, "Bug20", 4) },
        { BaseID + 1726, new Location(BaseID + 1726, "Bug21", 4) },
        { BaseID + 1727, new Location(BaseID + 1727, "Bug22", 4) },
        { BaseID + 1728, new Location(BaseID + 1728, "Bug23", 4) },
        { BaseID + 1729, new Location(BaseID + 1729, "Bug24", 4) },
        { BaseID + 1730, new Location(BaseID + 1730, "Bug25", 4) },
        { BaseID + 1731, new Location(BaseID + 1731, "Bug26", 4) },
        { BaseID + 1732, new Location(BaseID + 1732, "Bug27", 4) },
        { BaseID + 1733, new Location(BaseID + 1733, "Bug28", 4) },
        { BaseID + 1734, new Location(BaseID + 1734, "Bug29", 4) },
        { BaseID + 1735, new Location(BaseID + 1735, "Bug30", 4) },
        { BaseID + 1736, new Location(BaseID + 1736, "Bug31", 4) },
        { BaseID + 1737, new Location(BaseID + 1737, "Bug32", 4) },
        { BaseID + 1738, new Location(BaseID + 1738, "Bug33", 4) },
        { BaseID + 1739, new Location(BaseID + 1739, "Bug34", 4) },
        { BaseID + 1740, new Location(BaseID + 1740, "Bug35", 4) },
        { BaseID + 1741, new Location(BaseID + 1741, "Bug36", 4) },
        { BaseID + 1742, new Location(BaseID + 1742, "Bug37", 4) },
        { BaseID + 1743, new Location(BaseID + 1743, "Bug38", 4) },
        { BaseID + 1744, new Location(BaseID + 1744, "Bug39", 4) },
        { BaseID + 1745, new Location(BaseID + 1745, "Bug40", 4) },
        { BaseID + 1746, new Location(BaseID + 1746, "Bug41", 4) },
        { BaseID + 1747, new Location(BaseID + 1747, "Bug42", 4) },
        { BaseID + 1748, new Location(BaseID + 1748, "Bug43", 4) },
        
        { BaseID + 1749, new Location(BaseID + 1749, "Bug1", 5) },
        { BaseID + 1750, new Location(BaseID + 1750, "Bug2", 5) },
        { BaseID + 1751, new Location(BaseID + 1751, "Bug3", 5) },
        { BaseID + 1752, new Location(BaseID + 1752, "Bug4", 5) },
        { BaseID + 1753, new Location(BaseID + 1753, "Bug5", 5) },
        { BaseID + 1754, new Location(BaseID + 1754, "Bug6", 5) },
        { BaseID + 1755, new Location(BaseID + 1755, "Bug7", 5) },
        { BaseID + 1756, new Location(BaseID + 1756, "Bug8", 5) },
        { BaseID + 1757, new Location(BaseID + 1757, "Bug9", 5) },
        { BaseID + 1758, new Location(BaseID + 1758, "Bug10", 5) },
        { BaseID + 1759, new Location(BaseID + 1759, "Bug11", 5) },
        { BaseID + 1760, new Location(BaseID + 1760, "Bug12", 5) },
        { BaseID + 1761, new Location(BaseID + 1761, "Bug13", 5) },
        { BaseID + 1762, new Location(BaseID + 1762, "Bug14", 5) },
        { BaseID + 1763, new Location(BaseID + 1763, "Bug15", 5) },
        { BaseID + 1764, new Location(BaseID + 1764, "Bug16", 5) },
        { BaseID + 1765, new Location(BaseID + 1765, "Bug17", 5) },
        { BaseID + 1766, new Location(BaseID + 1766, "Bug18", 5) },
        { BaseID + 1767, new Location(BaseID + 1767, "Bug19", 5) },
        { BaseID + 1768, new Location(BaseID + 1768, "Bug20", 5) },
        { BaseID + 1769, new Location(BaseID + 1769, "Bug21", 5) },
        { BaseID + 1770, new Location(BaseID + 1770, "Bug22", 5) },
        { BaseID + 1771, new Location(BaseID + 1771, "Bug23", 5) },
        { BaseID + 1772, new Location(BaseID + 1772, "Bug24", 5) },
        { BaseID + 1773, new Location(BaseID + 1773, "Bug25", 5) },
        { BaseID + 1774, new Location(BaseID + 1774, "Bug26", 5) },
        { BaseID + 1775, new Location(BaseID + 1775, "Bug27", 5) },
        { BaseID + 1776, new Location(BaseID + 1776, "Bug28", 5) },
        { BaseID + 1777, new Location(BaseID + 1777, "Bug29", 5) },
        { BaseID + 1778, new Location(BaseID + 1778, "Bug30", 5) },
        { BaseID + 1779, new Location(BaseID + 1779, "Bug31", 5) },
        { BaseID + 1780, new Location(BaseID + 1780, "Bug32", 5) },
        { BaseID + 1781, new Location(BaseID + 1781, "Bug33", 5) },
        { BaseID + 1782, new Location(BaseID + 1782, "Bug34", 5) },
        { BaseID + 1783, new Location(BaseID + 1783, "Bug35", 5) },
        { BaseID + 1784, new Location(BaseID + 1784, "Bug36", 5) },
        { BaseID + 1785, new Location(BaseID + 1785, "Bug37", 5) },
        { BaseID + 1786, new Location(BaseID + 1786, "Bug38", 5) },
        { BaseID + 1787, new Location(BaseID + 1787, "Bug39", 5) },
        { BaseID + 1788, new Location(BaseID + 1788, "Bug40", 5) },
        { BaseID + 1789, new Location(BaseID + 1789, "Bug41", 5) },
        { BaseID + 1790, new Location(BaseID + 1790, "Bug42", 5) },
        { BaseID + 1791, new Location(BaseID + 1791, "Bug43", 5) },
        { BaseID + 1792, new Location(BaseID + 1792, "Bug44", 5) },
        { BaseID + 1793, new Location(BaseID + 1793, "Bug45", 5) },
        { BaseID + 1794, new Location(BaseID + 1794, "Bug46", 5) },
        { BaseID + 1795, new Location(BaseID + 1795, "Bug47", 5) },
        { BaseID + 1796, new Location(BaseID + 1796, "Bug48", 5) },
        { BaseID + 1797, new Location(BaseID + 1797, "Bug49", 5) },
        { BaseID + 1798, new Location(BaseID + 1798, "Bug50", 5) },
        { BaseID + 1799, new Location(BaseID + 1799, "Bug51", 5) },
        
        { BaseID + 1800, new Location(BaseID + 1800, "Bug1", 6) },
        { BaseID + 1801, new Location(BaseID + 1801, "Bug2", 6) },
        { BaseID + 1802, new Location(BaseID + 1802, "Bug3", 6) },
        { BaseID + 1803, new Location(BaseID + 1803, "Bug4", 6) },
        { BaseID + 1804, new Location(BaseID + 1804, "Bug5", 6) },
        { BaseID + 1805, new Location(BaseID + 1805, "Bug6", 6) },
        { BaseID + 1806, new Location(BaseID + 1806, "Bug7", 6) },
        { BaseID + 1807, new Location(BaseID + 1807, "Bug8", 6) },
        { BaseID + 1808, new Location(BaseID + 1808, "Bug9", 6) },
        { BaseID + 1809, new Location(BaseID + 1809, "Bug10", 6) },
        { BaseID + 1810, new Location(BaseID + 1810, "Bug11", 6) },
        { BaseID + 1811, new Location(BaseID + 1811, "Bug12", 6) },
        { BaseID + 1812, new Location(BaseID + 1812, "Bug13", 6) },
        { BaseID + 1813, new Location(BaseID + 1813, "Bug14", 6) },
        { BaseID + 1814, new Location(BaseID + 1814, "Bug15", 6) },
        { BaseID + 1815, new Location(BaseID + 1815, "Bug16", 6) },
        { BaseID + 1816, new Location(BaseID + 1816, "Bug17", 6) },
        { BaseID + 1817, new Location(BaseID + 1817, "Bug18", 6) },
        { BaseID + 1818, new Location(BaseID + 1818, "Bug19", 6) },
        { BaseID + 1819, new Location(BaseID + 1819, "Bug20", 6) },
        { BaseID + 1820, new Location(BaseID + 1820, "Bug21", 6) },
        { BaseID + 1821, new Location(BaseID + 1821, "Bug22", 6) },
        { BaseID + 1822, new Location(BaseID + 1822, "Bug23", 6) },
        { BaseID + 1823, new Location(BaseID + 1823, "Bug24", 6) },
        { BaseID + 1824, new Location(BaseID + 1824, "Bug25", 6) },
        { BaseID + 1825, new Location(BaseID + 1825, "Bug26", 6) },
        { BaseID + 1826, new Location(BaseID + 1826, "Bug27", 6) },
        { BaseID + 1827, new Location(BaseID + 1827, "Bug28", 6) },
        { BaseID + 1828, new Location(BaseID + 1828, "Bug29", 6) },
        { BaseID + 1829, new Location(BaseID + 1829, "Bug30", 6) },
        { BaseID + 1830, new Location(BaseID + 1830, "Bug31", 6) },
        { BaseID + 1831, new Location(BaseID + 1831, "Bug32", 6) },
        { BaseID + 1832, new Location(BaseID + 1832, "Bug33", 6) },
        { BaseID + 1833, new Location(BaseID + 1833, "Bug34", 6) },
        { BaseID + 1834, new Location(BaseID + 1834, "Bug35", 6) },
        { BaseID + 1835, new Location(BaseID + 1835, "Bug36", 6) },
        { BaseID + 1836, new Location(BaseID + 1836, "Bug37", 6) },
        { BaseID + 1837, new Location(BaseID + 1837, "Bug38", 6) },
        { BaseID + 1838, new Location(BaseID + 1838, "Bug39", 6) },
        { BaseID + 1839, new Location(BaseID + 1839, "Bug40", 6) },
        { BaseID + 1840, new Location(BaseID + 1840, "Bug41", 6) },
        { BaseID + 1841, new Location(BaseID + 1841, "Bug42", 6) },
        { BaseID + 1842, new Location(BaseID + 1842, "Bug43", 6) },
        { BaseID + 1843, new Location(BaseID + 1843, "Bug44", 6) },
        { BaseID + 1844, new Location(BaseID + 1844, "Bug45", 6) },
        { BaseID + 1845, new Location(BaseID + 1845, "Bug46", 6) },
        { BaseID + 1846, new Location(BaseID + 1846, "Bug47", 6) },
        { BaseID + 1847, new Location(BaseID + 1847, "Bug48", 6) },
        { BaseID + 1848, new Location(BaseID + 1848, "Bug49", 6) },
        { BaseID + 1849, new Location(BaseID + 1849, "Bug50", 6) },
    };
    
    public static readonly Dictionary<long, Location> BonesanityLocations = new()
    {
        //Boner
        { BaseID + 2201, new Location(BaseID + 2201, "Bone", 1) },
        { BaseID + 2202, new Location(BaseID + 2202, "Bone (1)", 1) },
        { BaseID + 2203, new Location(BaseID + 2203, "Bone (2)", 1) },
        { BaseID + 2204, new Location(BaseID + 2204, "Bone (3)", 1) },
        { BaseID + 2205, new Location(BaseID + 2205, "Bone (4)", 1) },
        
        { BaseID + 2206, new Location(BaseID + 2206, "Bone", 2) },
        { BaseID + 2207, new Location(BaseID + 2207, "Bone (1)", 2) },
        { BaseID + 2208, new Location(BaseID + 2208, "Bone (2)", 2) },
        { BaseID + 2209, new Location(BaseID + 2209, "Bone (3)", 2) },
        { BaseID + 2210, new Location(BaseID + 2210, "Bone (4)", 2) },
        
        { BaseID + 2211, new Location(BaseID + 2211, "Bone", 3) },
        { BaseID + 2212, new Location(BaseID + 2212, "Bone (1)", 3) },
        { BaseID + 2213, new Location(BaseID + 2213, "Bone (2)", 3) },
        { BaseID + 2214, new Location(BaseID + 2214, "Bone (3)", 3) },
        { BaseID + 2215, new Location(BaseID + 2215, "Bone (4)", 3) },
        
        { BaseID + 2216, new Location(BaseID + 2216, "Bone", 4) },
        { BaseID + 2217, new Location(BaseID + 2217, "Bone (1)", 4) },
        { BaseID + 2218, new Location(BaseID + 2218, "Bone (2)", 4) },
        { BaseID + 2219, new Location(BaseID + 2219, "Bone (3)", 4) },
        { BaseID + 2220, new Location(BaseID + 2220, "Bone (4)", 4) },
        
        { BaseID + 2221, new Location(BaseID + 2221, "Bone", 5) },
        { BaseID + 2222, new Location(BaseID + 2222, "Bone (1)", 5) },
        { BaseID + 2223, new Location(BaseID + 2223, "Bone (2)", 5) },
        { BaseID + 2224, new Location(BaseID + 2224, "Bone (3)", 5) },
        { BaseID + 2225, new Location(BaseID + 2225, "Bone (4)", 5) },
        
        { BaseID + 2226, new Location(BaseID + 2226, "Bone", 6) },
        { BaseID + 2227, new Location(BaseID + 2227, "Bone (1)", 6) },
        { BaseID + 2228, new Location(BaseID + 2228, "Bone (2)", 6) },
        { BaseID + 2229, new Location(BaseID + 2229, "Bone (3)", 6) },
        { BaseID + 2230, new Location(BaseID + 2230, "Bone (4)", 6) },
    };
    
    public static readonly Dictionary<long, string> ScoutHomeCoinList = ScoutCoins(0);
    public static readonly Dictionary<long, string> ScoutHCCoinList = ScoutCoins(1);
    public static readonly Dictionary<long, string> ScoutTTCoinList = ScoutCoins(2);
    public static readonly Dictionary<long, string> ScoutSCFCoinList = ScoutCoins(3);
    public static readonly Dictionary<long, string> ScoutPPCoinList = ScoutCoins(4);
    public static readonly Dictionary<long, string> ScoutBathCoinList = ScoutCoins(5);
    public static readonly Dictionary<long, string> ScoutHQCoinList = ScoutCoins(6);
    public static readonly Dictionary<long, string> ScoutGardenCoinList = 
        GaryGardenCoinLocations
        .Where(kv => kv.Value.Level == 23)
        .ToDictionary(kv => kv.Key, kv => kv.Value.Flag);
    private static Dictionary<long, string> ScoutCoins(int level)
    {
        return CoinLocations
            .Where(kv => kv.Value.Level == level)
            .ToDictionary(kv => kv.Key, kv => kv.Value.Flag);
    }
    
    public static readonly Dictionary<long, string> ScoutHCCassetteList = ScoutCassettes(1);
    public static readonly Dictionary<long, string> ScoutTTCassetteList = ScoutCassettes(2);
    public static readonly Dictionary<long, string> ScoutSCFCassetteList = ScoutCassettes(3);
    public static readonly Dictionary<long, string> ScoutPPCassetteList = ScoutCassettes(4);
    public static readonly Dictionary<long, string> ScoutBathCassetteList = ScoutCassettes(5);
    public static readonly Dictionary<long, string> ScoutHQCassetteList = ScoutCassettes(6);
    public static readonly Dictionary<long, string> ScoutGardenCassetteList = 
        GaryGardenCassetteLocations
        .Where(kv => kv.Value.Level == 23)
        .ToDictionary(kv => kv.Key, kv => kv.Value.Flag);
    private static Dictionary<long, string> ScoutCassettes(int level)
    {
        return CassetteLocations
            .Where(kv => kv.Value.Level == level)
            .ToDictionary(kv => kv.Key, kv => kv.Value.Flag);
    }
    
    public static readonly Dictionary<long, string> ScoutHCFishList = ScoutFishes(1);
    public static readonly Dictionary<long, string> ScoutTTFishList = ScoutFishes(2);
    public static readonly Dictionary<long, string> ScoutSCFFishList = ScoutFishes(3);
    public static readonly Dictionary<long, string> ScoutPPFishList = ScoutFishes(4);
    public static readonly Dictionary<long, string> ScoutBathFishList = ScoutFishes(5);
    public static readonly Dictionary<long, string> ScoutHQFishList = ScoutFishes(6);
    private static Dictionary<long, string> ScoutFishes(int level)
    {
        return FishsanityLocations
            .Where(kv => kv.Value.Level == level)
            .ToDictionary(kv => kv.Key, kv => kv.Value.Flag);
    }
    
    public static readonly Dictionary<long, string> ScoutHCSeedsList = ScoutSeeds(1);
    public static readonly Dictionary<long, string> ScoutSCFSeedsList = ScoutSeeds(3);
    public static readonly Dictionary<long, string> ScoutBathSeedsList = ScoutSeeds(5);
    private static Dictionary<long, string> ScoutSeeds(int level)
    {
        return SunflowerSeedsLocations
            .Where(kv => kv.Value.Level == level)
            .ToDictionary(kv => kv.Key, kv => kv.Value.Flag);
    }
    
    public static readonly Dictionary<long, string> ScoutHCApplesList = ScoutApples(1);
    public static readonly Dictionary<long, string> ScoutTTApplesList = ScoutApples(2);
    public static readonly Dictionary<long, string> ScoutSCFApplesList = ScoutApples(3);
    public static readonly Dictionary<long, string> ScoutPPApplesList = ScoutApples(4);
    public static readonly Dictionary<long, string> ScoutBathApplesList = ScoutApples(5);
    public static readonly Dictionary<long, string> ScoutHQApplesList = ScoutApples(6);
    private static Dictionary<long, string> ScoutApples(int level)
    {
        return ApplesanityLocations
            .Where(kv => kv.Value.Level == level)
            .ToDictionary(kv => kv.Key, kv => kv.Value.Flag);
    }
    
    public static readonly Dictionary<long, string> ScoutHCBugsList = ScoutBugs(1);
    public static readonly Dictionary<long, string> ScoutTTBugsList = ScoutBugs(2);
    public static readonly Dictionary<long, string> ScoutSCFBugsList = ScoutBugs(3);
    public static readonly Dictionary<long, string> ScoutPPBugsList = ScoutBugs(4);
    public static readonly Dictionary<long, string> ScoutBathBugsList = ScoutBugs(5);
    public static readonly Dictionary<long, string> ScoutHQBugsList = ScoutBugs(6);
    private static Dictionary<long, string> ScoutBugs(int level)
    {
        return BugsanityLocations
            .Where(kv => kv.Value.Level == level)
            .ToDictionary(kv => kv.Key, kv => kv.Value.Flag);
    }

    public static readonly Dictionary<long, string> ScoutHCBoneList = ScoutBones(1);
    public static readonly Dictionary<long, string> ScoutTTBoneList = ScoutBones(2);
    public static readonly Dictionary<long, string> ScoutSCFBoneList = ScoutBones(3);
    public static readonly Dictionary<long, string> ScoutPPBoneList = ScoutBones(4);
    public static readonly Dictionary<long, string> ScoutBathBoneList = ScoutBones(5);
    public static readonly Dictionary<long, string> ScoutHQBoneList = ScoutBones(6);
    private static Dictionary<long, string> ScoutBones(int level)
    {
        return BonesanityLocations
            .Where(kv => kv.Value.Level == level)
            .ToDictionary(kv => kv.Key, kv => kv.Value.Flag);
    }
    
    public static readonly Dictionary<long, string> ScoutGardenSeedsList = 
        GaryGardenSeedLocations
        .Where(kv => kv.Value.Level == 23)
        .ToDictionary(kv => kv.Key, kv => kv.Value.Flag);
    
    public static readonly Dictionary<long, string> ScoutKeyList = 
        KeyLocations.ToDictionary(kv => kv.Key, kv => kv.Value.Flag);
    
    public static readonly Dictionary<long, string> ScoutLetterList = 
        LetterLocations.ToDictionary(kv => kv.Key, kv => kv.Value.Flag);
    
    public static readonly Dictionary<long, string> ScoutContactList = 
        GeneralLocations
            .Where(kv => kv.Value.Flag.StartsWith("CL"))
            .ToDictionary(kv => kv.Key, kv => kv.Value.Flag);
    
    public static readonly Dictionary<long, string> ScoutProgressiveMitchMaiList = 
        ProgressiveMitchMaiLocations.ToDictionary(kv => kv.Key, kv => kv.Value.Flag);

    public static long[] ScoutIDs;
    public static void PopulateScoutList()
    {
        var list = new HashSet<long>();
        
        if (ArchipelagoData.slotData == null)
        {
            Plugin.BepinLogger.LogError("SlotData is null and thus cannot check for enabled options! | ScoutListError");
            return;
        }
        
        // Coins
        list.UnionWith(ScoutHCCoinList.Keys);
        list.UnionWith(ScoutTTCoinList.Keys);
        list.UnionWith(ScoutSCFCoinList.Keys);
        list.UnionWith(ScoutPPCoinList.Keys);
        list.UnionWith(ScoutBathCoinList.Keys);
        list.UnionWith(ScoutHQCoinList.Keys);
        
        // Cassettes
        list.UnionWith(ScoutHCCassetteList.Keys);
        list.UnionWith(ScoutTTCassetteList.Keys);
        list.UnionWith(ScoutSCFCassetteList.Keys);
        list.UnionWith(ScoutPPCassetteList.Keys);
        list.UnionWith(ScoutBathCassetteList.Keys);
        list.UnionWith(ScoutHQCassetteList.Keys);
        list.UnionWith(ScoutGardenCassetteList.Keys);
        
        // Keys
        list.UnionWith(ScoutKeyList.Keys);
        
        // Letters
        list.UnionWith(ScoutLetterList.Keys);
        
        // Contact List
        list.UnionWith(ScoutContactList.Keys);
        
        // Seeds
        if (ArchipelagoData.Options.Seedsanity != ArchipelagoOptions.InsanityLevel.Vanilla)
        {
            list.UnionWith(ScoutHCSeedsList.Keys);
            list.UnionWith(ScoutSCFSeedsList.Keys);
            list.UnionWith(ScoutBathSeedsList.Keys);
        }
        
        // Bones
        if (ArchipelagoData.Options.Bonesanity != ArchipelagoOptions.InsanityLevel.Vanilla)
        {
            list.UnionWith(ScoutHCBoneList.Keys);
            list.UnionWith(ScoutTTBoneList.Keys);
            list.UnionWith(ScoutSCFBoneList.Keys);
            list.UnionWith(ScoutPPBoneList.Keys);
            list.UnionWith(ScoutBathBoneList.Keys);
            list.UnionWith(ScoutHQBoneList.Keys);
        }
        
        // Apples
        if (ArchipelagoData.Options.Applesanity)
        {
            list.UnionWith(ScoutHCApplesList.Keys);
            list.UnionWith(ScoutTTApplesList.Keys);
            list.UnionWith(ScoutSCFApplesList.Keys);
            list.UnionWith(ScoutPPApplesList.Keys);
            list.UnionWith(ScoutBathApplesList.Keys);
            list.UnionWith(ScoutHQApplesList.Keys);
        }
        
        // Bugs
        if (ArchipelagoData.Options.Bugsanity)
        {
            list.UnionWith(ScoutHCBugsList.Keys);
            list.UnionWith(ScoutTTBugsList.Keys);
            list.UnionWith(ScoutSCFBugsList.Keys);
            list.UnionWith(ScoutPPBugsList.Keys);
            list.UnionWith(ScoutBathBugsList.Keys);
            list.UnionWith(ScoutHQBugsList.Keys);
        }
        
        // Progressive Mitch & Mai | dunno why I have that but eh
        if (ArchipelagoData.Options.Cassette == ArchipelagoOptions.CassetteMode.Progressive)
        {
            list.UnionWith(ScoutProgressiveMitchMaiList.Keys);
        }
        
        ScoutIDs = list.ToArray();
    }
    
    public static readonly Dictionary<long, string> ScoutMiMaList = new()
    {
        //Mitch & Mai
        { BaseID + 11, "cassetteCoin"}, // Mitch
        { BaseID + 12, "cassetteCoin2"}, // Mai
        { BaseID + 23, "cassetteCoin"}, // Mitch
        { BaseID + 24, "cassetteCoin2"}, // Mai
        { BaseID + 29, "cassetteCoin"}, // Mitch
        { BaseID + 39, "cassetteCoin2"}, // Mai
        { BaseID + 45, "cassetteCoin2"}, // Mai
        { BaseID + 52, "cassetteCoin"}, // Mitch
        { BaseID + 58, "cassetteCoin"}, // Mitch
        { BaseID + 59, "cassetteCoin2"}, // Mai
        { BaseID + 68, "cassetteCoin2"}, // Mai
        { BaseID + 69, "cassetteCoin"}, // Mitch
        { BaseID + 199, "cassetteCoin2"}, // Mai
        { BaseID + 200, "cassetteCoin"}, // Mitch
    };
    
    public static IEnumerable<Location> GetTrackableLocations(scrWorldSaveDataContainer saveData)
    {
        var allFlags = saveData.coinFlags
            .Concat(saveData.cassetteFlags)
            .Concat(saveData.miscFlags)
            .Concat(saveData.letterFlags);
        return CoinLocations.Values
            .Where(loc => !allFlags.Contains(loc.Flag) 
                          && loc.Level == scrGameSaveManager.instance.gameData.generalGameData.currentLevel);
    }

}

