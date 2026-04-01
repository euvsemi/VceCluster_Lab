// See https://aka.ms/new-console-template for more information

using System.Text;
using System.Text.Json;

var memoryStream = new MemoryStream();

Utf8JsonWriter writer = new Utf8JsonWriter(memoryStream);

writer.WriteStartObject();
writer.WritePropertyName("Name");
writer.WriteStringValue("Jack");
writer.WriteNumber("Age", 17);
writer.WritePropertyName("Skills");
writer.WriteStartArray();
writer.WriteStringValue("C#");
writer.WriteStringValue("JavaScript");
writer.WriteEndArray();
writer.WriteEndObject();
writer.Flush();
string json = Encoding.UTF8.GetString(memoryStream.ToArray());
Console.WriteLine(json);



