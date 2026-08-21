namespace GeneratorQRs.Models;

public record class HomeModel(Dictionary<string, string> QrCodes, string? ErrorMessage = null);

