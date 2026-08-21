using static QRCoder.PayloadGenerator;

namespace GeneratorQRs.Models;

public class CustomPayload(string name) : Payload
{
    private readonly string _name = name;
    public override string ToString()
    {
        return $"Hello {_name}, hope you're having a great time :) ";
    }
}
