using GeneratorQRs.Models;
using Microsoft.AspNetCore.Mvc;
using QRCoder;
using static QRCoder.PayloadGenerator;

namespace GeneratorQRs.Controllers;

public class HomeController(QrCodesDb Db) : Controller
{
    private readonly QRCodeGenerator qrGenerator = new();

    public IActionResult Index()
    {
        var qrCodes = new Dictionary<string, string>
        {
            {"Basic String", GenerateQRCodeString() },
            {"URL", GenerateQRCodeURL() },
            { "Phone Number", GenerateQRCodePhoneNumber() },
            { "Custom", GenerateQRCodeCustom() }
        };
        var model = new HomeModel(qrCodes);

        return View(model);
    }

    private string GenerateQRCodeString()
    {
        var qrCodeData = qrGenerator.CreateQrCode("Hello CodeMaze readers", QRCodeGenerator.ECCLevel.Q);
        return GeneratePng(qrCodeData);
    }

    private static string GeneratePng(QRCodeData data)
    {
        using var qrCode = new PngByteQRCode(data);
        var qrCodeImage = qrCode.GetGraphic(20);
        return $"data:image/png;base64,{Convert.ToBase64String(qrCodeImage)}";
    }

    private string GenerateQRCodeURL()
    {
        var qrCodeData = qrGenerator.CreateQrCode(new Url("https://www.code-maze.com"));

        return GeneratePng(qrCodeData);
    }

    private string GenerateQRCodePhoneNumber()
    {
        var qrCodeData = qrGenerator.CreateQrCode(new PhoneNumber("+123456789"));
        return GeneratePng(qrCodeData);
    }

    //private string GenerateQRCodeCustom()
    //{
    //    var qrCodeData = qrGenerator.CreateQrCode(new CustomPayload("Reader"));
    //    return GeneratePng(qrCodeData);
    //}
    private string GenerateQRCodeCustom()
    {
        const string key = "Custom";
        var raw = Db.Get(key);
        if (raw == null)
        {
            var qrCodeData = qrGenerator.CreateQrCode(new CustomPayload("Reader"));
            Db.Add(key, qrCodeData);
            raw = qrCodeData.GetRawData(QRCodeData.Compression.Uncompressed);
        }
        return GeneratePng(new QRCodeData(raw, QRCodeData.Compression.Uncompressed));
    }
}
