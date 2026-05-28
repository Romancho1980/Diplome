using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ParamLibrary.ValueObject;
using System.Text.Json;

namespace ParamLibrary.EFCore.Converters
{
    public class ParameterCollectionConverter : ValueConverter<ParameterCollection, string>
    {
        public ParameterCollectionConverter()
            : base(
                 //v => JsonSerializer.Serialize(v, JsonSerializerOptions.Default),
                 v => Serialize(v),
                 v => Deserialize(v))
        {

        }

        private static string Serialize(ParameterCollection collection)
        {
            return JsonSerializer.Serialize(
                collection,
                ParamJsonOptions.Options);
        }

        private static ParameterCollection Deserialize(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<ParameterCollection>(
                           json,
                           ParamJsonOptions.Options)
                       ?? throw new InvalidOperationException(
                           "ParameterCollection после десериализиции NULL.");
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException(
                    "Ошибка десериализации ParameterCollection. JSON неправильный или несовместим с текущей схемой JSON",
                    ex);
            }
        }
    }
}