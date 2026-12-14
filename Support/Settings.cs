using System.Text.Json;

namespace STA.Api.Automation.Support;

public sealed class Settings
{
    private static readonly JsonDocument Config =
        JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "appsettings.json")));

    private static JsonElement Root => Config.RootElement;

    public static string BaseUrl => Root.GetProperty("BaseUrl").GetString()!;
    public static string Username => Root.GetProperty("Username").GetString()!;
    public static string Password => Root.GetProperty("Password").GetString()!;
    public static decimal ExpectedIphone13ProPrice =>
        Root.GetProperty("ExpectedIphone13ProPrice").GetDecimal();
    public static int ProductToUpdateId => Root.GetProperty("ProductToUpdateId").GetInt32();
    public static int CartToDeleteId => Root.GetProperty("CartToDeleteId").GetInt32();
    public static int CartUserId => Root.GetProperty("CartUserId").GetInt32();
    public static int[] CartProductIds =>
        Root.GetProperty("CartProductIds").EnumerateArray().Select(x => x.GetInt32()).ToArray();
    public static int FifteenthProductId =>
        Root.GetProperty("FifteenthProductId").GetInt32();
    public static string FifteenthProductTitle =>
        Root.GetProperty("FifteenthProductTitle").GetString()!;
    public static decimal FifteenthProductPrice =>
        Root.GetProperty("FifteenthProductPrice").GetDecimal();
}
