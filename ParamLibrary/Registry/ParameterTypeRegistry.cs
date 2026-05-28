using ParamLibrary.Interfaces;
using System.Collections.Concurrent;

namespace ParamLibrary.Registry
{
    public class ParameterTypeRegistry
    {
        /// <summary>
        /// Хранилище зарегистрированных handler'ов
        /// </summary>
        private readonly ConcurrentDictionary<string, IParameterHandler> _handlers
            = new();

        /// <summary>
        /// Регистрация handler'а
        /// </summary>
        public void Register(IParameterHandler handler)
        {
            if (_handlers.ContainsKey(handler.TypeName))
            {
                throw new InvalidOperationException(
                    $"Тип '{handler.TypeName}' уже зарегистрирован.");
            }

            _handlers[handler.TypeName] = handler;
        }

        /// <summary>
        /// Получение handler'а по имени типа
        /// </summary>
        public IParameterHandler GetHandler(string typeName)
        {
            if (_handlers.TryGetValue(typeName, out var handler))
            {
                return handler;
            }

            throw new InvalidOperationException(
                $"Handler для типа '{typeName}' не найден.");
        }

        /// <summary>
        /// Проверка существования типа
        /// </summary>
        public bool Contains(string typeName)
        {
            return _handlers.ContainsKey(typeName);
        }

        /// <summary>
        /// Список всех зарегистрированных типов
        /// </summary>
        public IReadOnlyCollection<string> GetAllTypes()
        {
            return _handlers.Keys.ToList();
        }
    }
}
