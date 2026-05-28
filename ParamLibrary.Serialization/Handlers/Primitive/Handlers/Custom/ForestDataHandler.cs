//using ParamLibrary.DomainTypes;
//using ParamLibrary.Interfaces;
//using System.Text.Json;

//namespace ParamLibrary.Handlers.Custom
//{
//    public class ForestDataHandler : IParameterHandler
//    {
//        public string TypeName => "forest-data";

//        public string Serialize(object value)
//        {
//            return JsonSerializer.Serialize(value);
//        }

//        public object Deserialize(string json)
//        {
//            return JsonSerializer.Deserialize<ForestData>(json)!;
//        }

//        public bool Validate(object value)
//        {
//            return value is ForestData;
//        }


//    }
//}
