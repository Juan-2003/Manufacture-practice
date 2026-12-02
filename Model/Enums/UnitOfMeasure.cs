using System.Text.Json.Serialization;
namespace manufacture_practice.Model.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum UnitOfMeasure
    {
        EA,
        KG,
        M
    }
}