using ParamLibrary.Core.Factories;
using ParamLibrary.Model;
using ParamLibrary.ValueObject;

namespace ParamLibrary.Core.Extensions
{
    public static class ParameterCollectionExtensions
    {
        /// <summary>
        /// Получить актуальное значение параметра, приведённое к типу T.
        /// </summary>
        public static T? GetValue<T>(this ParameterCollection collection,
                                      string key,
                                      ParameterHandlerFactory factory)
        {
            var parameter = collection.Parameters
                .FirstOrDefault(p => p.Key == key);

            if (parameter == null)
                return default;

            var actualValue = parameter.Values
                .Where(v => v.IsActual)
                .OrderByDescending(v => v.Version)
                .FirstOrDefault();

            if (actualValue == null)
                return default;

            var handler = factory.GetHandler(parameter.Type);
            var obj = handler.Deserialize(actualValue.JsonValue);
            return obj is T typed ? typed : default;
        }

        /// <summary>
        /// Установить новое значение параметра (добавляет новую версию).
        /// </summary>
        /// 
        /// Важно: метод SetValue<T> сейчас использует typeof(T).Name.ToLower() для получения типа. 
        /// Это временное упрощение. Правильнее будет иметь маппинг между типами C# и строковыми идентификаторами (например, double ↔ "double"),
        /// но для демонстрации сойдёт. Позже можно добавить атрибут или словарь в фабрику.
        /// 

        public static void SetValue<T>(this ParameterCollection collection,
                                       string key,
                                       T value,
                                       string source,
                                       ParameterHandlerFactory factory)
        {
            var handler = factory.GetHandler(typeof(T).Name.ToLower()); // или своя маппинг-логика типа ↔ TypeName
            if (!handler.Validate(value!))
                throw new ArgumentException($"Value of type {typeof(T)} is invalid for handler {handler.TypeName}");

            var json = handler.Serialize(value!);

            var parameter = collection.Parameters.FirstOrDefault(p => p.Key == key);
            if (parameter == null)
            {
                parameter = new Parameter
                {
                    Id = Guid.NewGuid(),
                    Key = key,
                    Type = handler.TypeName,
                    Values = new List<ParamValue>()
                };
                collection.Parameters.Add(parameter);
            }

            int maxVersion = parameter.Values.Any() ? parameter.Values.Max(v => v.Version) : 0;

            // Деактивируем все предыдущие актуальные
            foreach (var v in parameter.Values)
                v.IsActual = false;

            parameter.Values.Add(new ParamValue
            {
                Id = Guid.NewGuid(),
                JsonValue = json,
                Source = source,
                Version = maxVersion + 1,
                TimeStamp = DateTime.UtcNow,
                IsActual = true,
                ParameterId = parameter.Id
            });
        }

        /// <summary>
        /// Получить историю версий параметра.
        /// </summary>
        public static IReadOnlyList<ParamValue> GetHistory(this ParameterCollection collection,
                                                           string key)
        {
            var parameter = collection.Parameters.FirstOrDefault(p => p.Key == key);
            return parameter?.Values
                .OrderByDescending(v => v.Version)
                .ToList()
                .AsReadOnly()
                ?? new List<ParamValue>().AsReadOnly();
        }
    }
}
