using System.Xml.Serialization;

namespace CalculatorApp
{
    public class Rootobject
    {
        public Maths? Maths { get; set; }
    }
    [XmlRoot(ElementName = "Maths")]
    public class Maths
    {
        [XmlElement(ElementName = "Operation")]
        public Operation? Operation { get; set; }
    }


}