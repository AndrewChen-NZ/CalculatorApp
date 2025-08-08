using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace CalculatorApp
{
    public class Operation
    {
        [JsonPropertyName("@ID")]
        [XmlAttribute(AttributeName = "ID")]
        public string? ID { get; set; }

        [XmlElement(ElementName = "Value")]
        public string[]? Value { get; set; }

        [JsonPropertyName("Operation")]
        [XmlElement(ElementName = "Operation")]
        public Operation? Calculate { get; set; }

    }
}
