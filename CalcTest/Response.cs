using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace CalcTest
{
    class Response
    {
        [JsonPropertyName("result")]
        [XmlElement(ElementName = "Result")]
        public int Result { get; set; }
    }
}
