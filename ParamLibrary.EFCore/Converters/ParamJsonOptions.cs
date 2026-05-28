using System.Text.Json;

namespace ParamLibrary.EFCore.Converters
{
    public static class ParamJsonOptions
    {
        public static readonly JsonSerializerOptions Options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };
    }
}
