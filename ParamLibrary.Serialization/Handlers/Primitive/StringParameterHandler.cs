using ParamLibrary.Interfaces;
using System.Text.Json;

namespace ParamLibrary.ParameterSystem.Handlers.Primitive
{
    public class StringParameterHandler : IParameterHandler
    {
        public string TypeName => "string";

        public string Serialize(object value)
        {
            return JsonSerializer.Serialize(value);
        }

        public object Deserialize(string json)
        {
            return JsonSerializer.Deserialize<string>(json)!;
        }

        public bool Validate(object value)
        {
            return value is string;
        }
    }
}
