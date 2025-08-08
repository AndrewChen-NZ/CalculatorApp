using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using System.Xml.Serialization;
using CalculatorApp;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CalcTest
{
    [TestClass]
    public sealed class CalcTest
    {
        [TestMethod]
        public async Task TestJsonOk()
        {
            await using var application = new WebApplicationFactory<Program>();
            using var client = application.CreateClient();

            var root = GenerateValidMsg();

            using StringContent json = new(
                JsonSerializer.Serialize(root),
                Encoding.UTF8,
                "application/json"
                );

            using HttpResponseMessage response = await client.PostAsync(
            "calc",
            json);

            Assert.AreEqual(System.Net.HttpStatusCode.OK, response.StatusCode);

            var respJson = response.Content.ReadAsStringAsync().Result;
            var output = JsonSerializer.Deserialize<Response>(respJson);
            Assert.IsNotNull(output);
            Assert.AreEqual(100, output.Result);
        }

        [TestMethod]
        public async Task TestXmlOk()
        {
            await using var application = new WebApplicationFactory<Program>();
            using var client = application.CreateClient();

            var root = GenerateValidMsg();

            var serializer = new XmlSerializer(typeof(Maths));
            using var stringWriter = new StringWriter();
            serializer.Serialize(stringWriter, root.Maths);

            using StringContent xml = new(
                stringWriter.ToString(),
                Encoding.UTF8,
                "application/xml"
                );

            using HttpResponseMessage response = await client.PostAsync(
            "calc",
            xml);

            Assert.AreEqual(System.Net.HttpStatusCode.OK, response.StatusCode);

            var respXml = response.Content.ReadAsStringAsync().Result;
            XDocument xdoc = XDocument.Parse(respXml);
            Assert.IsNotNull(xdoc.Root);
            var output = from result in xdoc.Root.Elements("Result")
                         select result;

            Assert.IsNotNull(output);
            Assert.AreEqual("100", output.First().Value);
        }
        [TestMethod]
        public async Task TestJsonNotOk()
        {
            await using var application = new WebApplicationFactory<Program>();
            using var client = application.CreateClient();

            var root = GenerateInvalidMsg();

            using StringContent json = new(
                JsonSerializer.Serialize(root),
                Encoding.UTF8,
                "application/json"
                );

            using HttpResponseMessage response = await client.PostAsync(
            "calc",
            json);

            Assert.AreEqual(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestMethod]
        public async Task TestXmlNotOk()
        {
            await using var application = new WebApplicationFactory<Program>();
            using var client = application.CreateClient();

            var root = GenerateInvalidMsg();

            var serializer = new XmlSerializer(typeof(Maths));
            using var stringWriter = new StringWriter();
            serializer.Serialize(stringWriter, root.Maths);

            using StringContent xml = new(
                stringWriter.ToString(),
                Encoding.UTF8,
                "application/xml"
                );

            using HttpResponseMessage response = await client.PostAsync(
            "calc",
            xml);

            Assert.AreEqual(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        }

        public static Rootobject GenerateValidMsg()
        {
            var calc = new Operation
            {
                ID = "Multiply",
                Value = ["4", "5"]
            };

            var operation = new Operation
            {
                ID = "Plus",
                Value = ["2", "3"],
                Calculate = calc
            };

            var math = new Maths
            {
                Operation = operation
            };

            var root = new Rootobject
            {
                Maths = math
            };

            return root;
        }

        public static Rootobject GenerateInvalidMsg()
        {
            var calc = new Operation
            {
                ID = "Something",
                Value = ["A", "B"]
            };

            var operation = new Operation
            {
                ID = "Something",
                Value = ["C", "D"],
                Calculate = calc
            };

            var math = new Maths
            {
                Operation = operation
            };

            var root = new Rootobject
            {
                Maths = math
            };

            return root;

        }
    }
}
