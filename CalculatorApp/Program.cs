using System.Text.Json;
using System.Xml.Linq;
using System.Xml.Serialization;
using CalculatorApp;

var builder = WebApplication.CreateBuilder();
builder.Services.AddMvcCore(config => { }).AddXmlSerializerFormatters();
builder.Services.AddControllers().AddXmlSerializerFormatters();
var app = builder.Build();

app.MapGet("", () => "Calculator Service Running");

app.MapPost("/calc", (HttpContext context) =>
{
    var reader = new StreamReader(context.Request.Body);
    var res = reader.ReadToEndAsync().Result;
    StringReader stringReader = new(res);

    var isXml = false;

    double result = 0;
    try
    {
        Maths? maths = new();
        var xml = XDocument.Parse(res);
        isXml = true;
        if (stringReader is not null)
        {
            using (stringReader)
            {

                XmlSerializer mathSerializer = new(typeof(Maths));
                maths = mathSerializer.Deserialize(stringReader) as Maths;
            }
        }

        if (maths is not null && maths.Operation is not null)
        {
            var calculation = maths.Operation;
            if (calculation.ID is not null && calculation.Value is not null)
            {
                try
                {
                    result = Calculations.Calculate(calculation);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    return Results.BadRequest("Could not perform the calculation");
                }
            }
            else
            {
                return Results.BadRequest("Could not parse the calculation");
            }

        }
        var resp = new Response { Result = result.ToString() };
        var serializer = new XmlSerializer(typeof(Response));
        using var stringWriter = new StringWriter();
        serializer.Serialize(stringWriter, resp);
        return Results.Content(stringWriter.ToString(), "application/xml");
    }
    catch (System.Xml.XmlException)
    {
        //not xml, check if JSON
        isXml = false;
    }

    if (!isXml)
    {
        try
        {
            var json = JsonDocument.Parse(res);
            var root = JsonSerializer.Deserialize<Rootobject>(json);
            Console.WriteLine(root);
            if (root is null || root.Maths is null)
            {
                return Results.BadRequest("Could not perform the calculation");
            }
            var calculation = root.Maths.Operation ?? throw new Exception("No calc found");

            if (calculation.ID is not null && calculation.Value is not null)
            {
                try
                {
                    result = Calculations.Calculate(calculation);
                }
                catch (Exception ex)
                {
                    return Results.BadRequest("Could not perform the calculation");
                }
            }
            else
            {
                return Results.BadRequest("Could not parse the calculation");
            }
            var data = new { Result = result };
            return Results.Ok(data);
        }
        catch (JsonException)
        {
            return Results.BadRequest("Could not parse content");
        }
    }
    return Results.NotFound();
}
);

app.Run();

public partial class Program { }