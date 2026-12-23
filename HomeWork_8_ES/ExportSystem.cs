/* 
 * ПОДКЛЮЧЕНИЕ ЗАВИСИМОСТЕЙ (ПРОСТРАНСТВ ИМЕН)
 * Объединяет базовые типы .NET, коллекции, LINQ для работы с данными,
 * рефлексию (Reflection) для универсального чтения свойств объектов в CSV-стратегии,
 * а также встроенный сериализатор и настройки кодировки для JSON-стратегии.
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json; /* буквально эти библии не особо то и нужны для этого кода */

namespace ExportStrategyDemo
{
    /* 
     * МОДЕЛЬ ДАННЫХ
     * Простой класс сущности. Стратегии спроектированы так, чтобы работать 
     * с любыми подобными классами без привязки к конкретному типу.
     */
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
    }

    /* 
     * КОНТРАКТ (АБСТРАКЦИЯ)
     * Определяет единый интерфейс для всех алгоритмов экспорта.
     * Именно эта абстракция позволяет DataExporter не зависеть от деталей 
     * реализации конкретных форматов и делает стратегии взаимозаменяемыми.
     */
    public interface IExportStrategy
    {
        void Export(IEnumerable<object> data);
    }

    /* 
     * КОНКРЕТНАЯ СТРАТЕГИЯ: CSV
     * Инкапсулирует логику преобразования данных в табличный текстовый формат.
     * Использует рефлексию (Reflection), чтобы универсально извлекать имена 
     * свойств (для шапки) и их значения из объектов любого класса.
     */
    public class CsvExportStrategy : IExportStrategy
    {
        public void Export(IEnumerable<object> data)
        {
            Console.WriteLine("Экспортирую данные...");

            var items = data?.ToList();
            if (items == null || !items.Any())
            {
                Console.WriteLine("Нет данных для экспорта.");
                return;
            }

            PropertyInfo[] properties = items.First().GetType().GetProperties();
            Console.WriteLine(string.Join(",", properties.Select(p => p.Name)));

            foreach (var item in items)
            {
                var values = properties.Select(p => p.GetValue(item)?.ToString() ?? string.Empty);
                Console.WriteLine(string.Join(",", values));
            }
        }
    }

    /* 
     * КОНКРЕТНАЯ СТРАТЕГИЯ: JSON
     * Инкапсулирует логику сериализации в формат JSON.
     * Настройки сериализатора обеспечивают форматирование с отступами 
     * и корректное отображение кириллицы без экранирования символов.
     */
    public class JsonExportStrategy : IExportStrategy
    {
        public void Export(IEnumerable<object> data)
        {
            Console.WriteLine("Экспортирую данные...");

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string json = JsonSerializer.Serialize(data, options);
            Console.WriteLine(json);
        }
    }

    /* 
     * КОНТЕКСТ (ГЛАВНЫЙ ЭКСПОРТЕР)
     * Реализует принцип открытости/закрытости (OОП):
     * - Закрыт для изменений: при добавлении новых форматов (XML, YAML) код этого класса менять не нужно.
     * - Открыт для расширения: поддерживает подключение любых новых классов, реализующих IExportStrategy.
     * Сам класс не умеет форматировать данные — он лишь хранит ссылку на текущую стратегию и делегирует ей работу.
     */
    public class DataExporter
    {
        private IExportStrategy _strategy;

        public DataExporter(IExportStrategy initialStrategy)
        {
            _strategy = initialStrategy ?? throw new ArgumentNullException(nameof(initialStrategy));
        }

        public void SetStrategy(IExportStrategy strategy)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        public void ExportData(IEnumerable<object> data)
        {
            _strategy.Export(data);
        }
    }
}
