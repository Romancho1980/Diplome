using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ParamLibrary.ValueObject;
using System.Text.Json;

namespace ParamLibrary.EFCore.Converters
{
    //    public class ParameterCollectionConverter : ValueConverter<ParameterCollection, string>
    //    {
    //        public ParameterCollectionConverter()
    //            : base(
    //                 v => Serialize(v),
    //                 v => Deserialize(v))
    //        {
    //        }

    //        private static string Serialize(ParameterCollection collection)
    //        {
    //            return JsonSerializer.Serialize(collection, new JsonSerializerOptions
    //            {
    //                WriteIndented = false,
    //                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    //            });
    //        }

    //        private static ParameterCollection Deserialize(string json)
    //        {
    //            if (string.IsNullOrWhiteSpace(json))
    //                return new ParameterCollection();

    //            return JsonSerializer.Deserialize<ParameterCollection>(json, new JsonSerializerOptions
    //            {
    //                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    //            }) ?? new ParameterCollection();

    //        }
    //    }
    //}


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