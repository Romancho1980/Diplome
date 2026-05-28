using Demo.DomainTypes;
using Demo.Entity.TestGeoSystem;
using Demo.MyDbContext;
using Microsoft.Extensions.DependencyInjection;
using ParamLibrary.Core.Factories;
using ParamLibrary.Handlers.Custom;
using ParamLibrary.Interfaces;
using ParamLibrary.Model;
using ParamLibrary.Serialization.Extensions;
using ParamLibrary.ValueObject;

namespace Demo
{
    internal class Program
    {

        static void ReadDataFromDB(ParameterHandlerFactory factory)
        {
            //var registry = new ParameterTypeRegistry();

            //registry.Register(new DoubleParameterHandler());
            //registry.Register(new StringParameterHandler());
            //// registry.Register(new ForestDataHandler());


            using var db = new DataDBContext();
            db.Database.EnsureCreated();
            var data = db.GeoSystem.ToList();

            foreach (var item in data)
            {
                var paramItemCollection = item.Params;
                foreach (var param_item in paramItemCollection.Parameters)
                {
                    Console.WriteLine($"Parameter GUID: {param_item.Id}");
                    Console.WriteLine($"Parameter Key: {param_item.Key}");
                    Console.WriteLine($"Parameter Type: {param_item.Type}");
                    Console.WriteLine($"Parameter Values:");
                    var param_handler = factory.GetHandler(param_item.Type);
                    //IParameterHandler paramHandler=
                    foreach (var param_value in param_item.Values)
                    {
                        Console.WriteLine($"\t value Id :{param_value.Id}");
                        Console.WriteLine($"\t value ParameterId :{param_value.ParameterId}");
                        Console.WriteLine($"\t value Source :{param_value.Source}");
                        Console.WriteLine($"\t value Version :{param_value.Version}");
                        Console.WriteLine($"\t value TimeStamp :{param_value.TimeStamp}");
                        Console.WriteLine($"\t value IsActual :{param_value.IsActual}");
                        Console.WriteLine($"\t\t JSONValue: {param_value.JsonValue}");
                        var obj = param_handler.Deserialize(param_value.JsonValue);
                        Console.WriteLine($"\t\t JSONDeserialize Value:\n\t\t\t {obj}");

                    }

                    Console.WriteLine("*****************");
                }
            }

            var param = data[0].Params.Parameters[1];
            var handler = factory.GetHandler(param.Type);
            var value = handler.Deserialize(param.Values[0].JsonValue);
        }



        static void SeedNewData_To_Database(ParameterHandlerFactory factory)
        {
            //var registry = new ParameterTypeRegistry();
            //registry.Register(new DoubleParameterHandler());
            //registry.Register(new StringParameterHandler());
            // registry.Register(new ForestDataHandler());

            //var forestHandler = registry.GetHandler("forest-data");
            var forestHandler = factory.GetHandler("forest-data");

            using var db = new DataDBContext();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            var geo = new GeoSystem_01
            {
                Id = Guid.NewGuid(),
                Name = "Михайловский сад",
                Params = new ParameterCollection
                {
                    Parameters = new List<Parameter>
                    {
                        new Parameter
                        {
                            Id=Guid.NewGuid(),
                            Key="Temperature",
                            Type="double",
                            Values=new List<ParamValue>
                            {
                                new ParamValue
                                {
                                    Id=Guid.NewGuid(),
                                    JsonValue="23.5",
                                    Source="sersor-1",
                                    Version=1,
                                    TimeStamp=DateTime.Now,
                                    IsActual=true
                                }
                            }
                        },
                        new Parameter
                        {
                            Id=Guid.NewGuid(),
                            Key="forest",
                            Type="forest-data",
                            Values=new List<ParamValue>
                            {
                                new ParamValue
                                {
                                    Id=Guid.NewGuid(),
                                    JsonValue=factory.GetHandler("forest-data").Serialize(new ForestData
                                    {
                                        TreeType="oak",
                                        Height=10
                                    }),
                                    //JSonValue=forestHandler.Serialize(new ForestData
                                    //{
                                    //    TreeType="oak",
                                    //    Height=10,

                                    //}),

                                    //JSonValue=ForestData.Serialize(new ForestData
                                    //{
                                    //    TreeType="oak",
                                    //    Height=10,

                                    //}),

                                    //JSonValue =
                                    //   @"{
                                    //        ""treeType"": ""oak"",
                                    //        ""height"": 18
                                    //     }",
                                    Source="forest-service",
                                    Version=1,
                                    TimeStamp=DateTime.UtcNow,
                                    IsActual=true
                                }
                            }
                        }
                    }
                }
            };

            db.GeoSystem.Add(geo);
            db.SaveChanges();
            Console.WriteLine("Данные сохранены");

        }



        //Фабрика не должна знать о DI-контейнере.
        //Она принимает IEnumerable<IParameterHandler> через конструктор — это чистая инъекция зависимости.

        //Регистрация хендлеров всегда происходит на стороне потребляющего приложения.
        //Так ты можешь без изменения библиотек добавить новый хендлер..






        static void Main(string[] args)
        {
            var services = new ServiceCollection();

            // 1. Стандартные хендлеры (string, double, int)
            services.AddParamLibrarySerialization();

            // 2. Кастомный хендлер (лежит в проекте, а не в библиотеке)
            services.AddSingleton<IParameterHandler, ForestDataHandler>();

            // 3. Фабрика, которая получит ВСЕ зарегистрированные IParameterHandler
            services.AddSingleton<ParameterHandlerFactory>();

            // Строим провайдер
            var serviceProvider = services.BuildServiceProvider();

            // Получаем фабрику и работаем
            var factory = serviceProvider.GetRequiredService<ParameterHandlerFactory>();



            //SeedNewData_To_Database(factory);
            ReadDataFromDB(factory);








            //var handlers = new List<IParameterHandler>
            //{
            //    new DoubleParameterHandler(),
            //    new StringParameterHandler(),
            //    new IntegerParameterHandler(),
            //    new ForestDataHandler()        // ← лежит в ConsoleTest01, а не в библиотеке
            //};

            //var factory = new ParameterHandlerFactory(handlers);


        }
    }
}
