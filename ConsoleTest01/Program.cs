namespace ConsoleTest01
{
    public class Program
    {
        //static void Add2DB()
        //{
        //    var registry = new ParameterTypeRegistry();
        //    registry.Register(new DoubleParameterHandler());
        //    registry.Register(new StringParameterHandler());
        //    // registry.Register(new ForestDataHandler());

        //    var forestHandler = registry.GetHandler("forest-data");

        //    using var db = new DataDBContext();
        //    db.Database.EnsureDeleted();
        //    db.Database.EnsureCreated();

        //    var geo = new GeoSystem_01
        //    {
        //        Id = Guid.NewGuid(),
        //        Name = "Михайловский сад",
        //        Params = new ParameterCollection
        //        {
        //            Parameters = new List<Parameter>
        //            {
        //                new Parameter
        //                {
        //                    Id=Guid.NewGuid(),
        //                    Key="Temperature",
        //                    Type="double",
        //                    Values=new List<ParamValue>
        //                    {
        //                        new ParamValue
        //                        {
        //                            Id=Guid.NewGuid(),
        //                            JsonValue="23.5",
        //                            Source="sersor-1",
        //                            Version=1,
        //                            TimeStamp=DateTime.Now,
        //                            IsActual=true
        //                        }
        //                    }
        //                },
        //                new Parameter
        //                {
        //                    Id=Guid.NewGuid(),
        //                    Key="forest",
        //                    Type="forest-data",
        //                    Values=new List<ParamValue>
        //                    {
        //                        new ParamValue
        //                        {
        //                            Id=Guid.NewGuid(),
        //                            //JSonValue=forestHandler.Serialize(new ForestData
        //                            //{
        //                            //    TreeType="oak",
        //                            //    Height=10,

        //                            //}),

        //                            //JSonValue=ForestData.Serialize(new ForestData
        //                            //{
        //                            //    TreeType="oak",
        //                            //    Height=10,

        //                            //}),

        //                            //JSonValue =
        //                            //   @"{
        //                            //        ""treeType"": ""oak"",
        //                            //        ""height"": 18
        //                            //     }",
        //                            Source="forest-service",
        //                            Version=1,
        //                            TimeStamp=DateTime.UtcNow,
        //                            IsActual=true
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    };

        //    db.GeoSystem.Add(geo);
        //    db.SaveChanges();
        //    Console.WriteLine("Данные сохранены");

        //}

        //static void ReadDataFromDB()
        //{
        //    var registry = new ParameterTypeRegistry();

        //    registry.Register(new DoubleParameterHandler());
        //    registry.Register(new StringParameterHandler());
        //    // registry.Register(new ForestDataHandler());


        //    using var db = new DataDBContext();
        //    db.Database.EnsureCreated();
        //    var data = db.GeoSystem.ToList();

        //    foreach (var item in data)
        //    {
        //        var paramItemCollection = item.Params;
        //        foreach (var param_item in paramItemCollection.Parameters)
        //        {
        //            Console.WriteLine($"Parameter GUID: {param_item.Id}");
        //            Console.WriteLine($"Parameter Key: {param_item.Key}");
        //            Console.WriteLine($"Parameter Type: {param_item.Type}");
        //            Console.WriteLine($"Parameter Values:");
        //            var param_handler = registry.GetHandler(param_item.Type);
        //            //IParameterHandler paramHandler=
        //            foreach (var param_value in param_item.Values)
        //            {
        //                Console.WriteLine($"\t value Id :{param_value.Id}");
        //                Console.WriteLine($"\t value ParameterId :{param_value.ParameterId}");
        //                Console.WriteLine($"\t value Source :{param_value.Source}");
        //                Console.WriteLine($"\t value Version :{param_value.Version}");
        //                Console.WriteLine($"\t value TimeStamp :{param_value.TimeStamp}");
        //                Console.WriteLine($"\t value IsActual :{param_value.IsActual}");
        //                Console.WriteLine($"\t\t JSONValue: {param_value.JsonValue}");
        //                var obj = param_handler.Deserialize(param_value.JsonValue);
        //                Console.WriteLine($"\t\t JSONDeserialize Value:\n\t\t\t {obj}");

        //            }

        //            Console.WriteLine("*****************");
        //        }
        //    }

        //    var param = data[0].Params.Parameters[1];
        //    var handler = registry.GetHandler(param.Type);
        //    var value = handler.Deserialize(param.Values[0].JsonValue);
        //}

        static void Main(string[] args)
        {
            //Add2DB();
            // ReadDataFromDB();
        }
    }
}
