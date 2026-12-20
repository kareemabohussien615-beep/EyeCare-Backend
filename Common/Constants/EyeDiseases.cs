namespace EyeCare.Api.Common.Constants;

/// <summary>Arabic names for the diseases the AI model returns, for the app screens.</summary>
public static class EyeDiseases
{
    private static readonly Dictionary<string, string> ArabicNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Cataract"] = "المياه البيضاء",
        ["Glaucoma"] = "المياه الزرقاء",
        ["Glaucoma Suspect"] = "اشتباه مياه زرقاء",
        ["Diabetic Retinopathy"] = "اعتلال الشبكية السكري",
        ["Macular Edema"] = "تورم مركز الشبكية",
        ["Dry Eye Syndrome"] = "جفاف العين",
        ["Corneal Abrasion"] = "خدش القرنية",
        ["Normal"] = "سليم"
    };

    public static string? ArabicName(string disease) => ArabicNames.GetValueOrDefault(disease);
}
