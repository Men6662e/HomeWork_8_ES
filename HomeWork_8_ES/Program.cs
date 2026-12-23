/* 
 * ПОДКЛЮЧЕНИЕ ЗАВИСИМОСТЕЙ
 * Минимальный набор пространств имен для работы с консолью, 
 * кодировкой UTF-8 (для корректного вывода кириллицы) и списками объектов.
 */
using System;
using System.Collections.Generic;
using System.Text; /* опять же они главное для низких .NET ну и для красоты тоже подайдёт */

namespace ExportStrategyDemo
{
    /* 
     * КЛИЕНТ
     * Отвечает за запуск программы, подготовку данных и выбор нужной стратегии.
     * Только клиент знает, какие конкретно алгоритмы существуют, и управляет их сменой.
     */
    class Program
    {
        static void Main()
        {
            void enter() // ПРОБЕЛЫ
            {
                Console.WriteLine();
            }

            // Настройка среды и подготовка тестовой коллекции объектов
            Console.OutputEncoding = Encoding.UTF8;
            enter();
            Console.WriteLine("--- Универсальный экспортер данных ---");
            enter();

            var products = new List<Product>
            {
                new Product { Name = "Ноутбук", Price = 1200 },
                new Product { Name = "Мышь", Price = 25 }
            };

            Console.WriteLine("Данные для экспорта:");
            foreach (var p in products)
            {
                Console.WriteLine($"- Продукт: {p.Name}, Цена: {p.Price}");
            }
            enter();

            // Инициализация контекста с базовой стратегией (CSV) и запуск экспорта
            DataExporter exporter = new DataExporter(new CsvExportStrategy());

            Console.WriteLine("Экспорт в формате CSV:");
            exporter.ExportData(products);
            enter();

            // Динамическая подмена поведения на лету (Runtime) без пересоздания экспортера
            Console.WriteLine("--- Меняем стратегию на JSON ---");
            enter();
            exporter.SetStrategy(new JsonExportStrategy());

            Console.WriteLine("Экспорт в формате JSON:");
            exporter.ExportData(products);
            Console.ReadLine();
        }
    }
}
