//using Microsoft.EntityFrameworkCore;
//using ParamLibrary.EFCore.Converters;
//using ParamLibrary.ValueObject;

//namespace ParamLibrary.Serialization.Extensions
//{
//    /// <summary>
//    /// Методы расширения для ModelBuilder, упрощающие подключение ParamLibrary.
//    /// </summary>
//    /// 
//    /// Проходим по всем сущностям в модели.
//    /// Находим свойство с именем Params(ты можешь указать другое, но мы договоримся использовать Params).
//    /// Если тип свойства — ParameterCollection, применяем наш конвертер.
//    /// Вызов делается один раз в OnModelCreating — и все сущности, у которых есть Params, автоматически получают JSON-сериализацию.



//    public static class ModelBuilderExtensions
//    {
//        /// <summary>
//        /// Применяет конвертер ParameterCollection для свойства "Params" ко всем сущностям,
//        /// у которых есть такое свойство.
//        /// </summary>
//        /// <param name="modelBuilder">ModelBuilder из OnModelCreating</param>
//        /// <param name="propertyName">Имя свойства, по умолчанию "Params"</param>
//        public static void UseParamLibrary(this ModelBuilder modelBuilder, string propertyName = "Params")
//        {
//            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
//            {
//                var property = entityType.FindProperty(propertyName);
//                if (property != null && property.ClrType == typeof(ParameterCollection))
//                {
//                    property.SetValueConverter(new ParameterCollectionConverter());
//                }
//            }
//        }
//    }
//}
