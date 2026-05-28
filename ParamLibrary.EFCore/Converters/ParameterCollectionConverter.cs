using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ParamLibrary.ValueObject;
using System.Text.Json;

namespace ParamLibrary.EFCore.Converters
{
    public class ParameterCollectionConverter : ValueConverter<ParameterCollection, string>
    {
        public ParameterCollectionConverter()
            : base(
                 v => JsonSerializer.Serialize(v, JsonSerializerOptions.Default),
                 v => JsonSerializer.Deserialize<ParameterCollection>(v, JsonSerializerOptions.Default) ?? new ParameterCollection()
                 )
        {

        }
    }
}
