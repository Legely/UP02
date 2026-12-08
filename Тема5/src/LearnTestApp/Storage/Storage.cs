using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace LearnTestApp.Storage
{
    public class Topic
    {
        public string Title { get; set; }
        public string Theory { get; set; }
        public string Example { get; set; }
    }

    public class Question
    {
        public string Topic { get; set; }
        public string Text { get; set; }
        public List<string> Options { get; set; }
        /// <summary>Индексы правильных вариантов (для множественного выбора — несколько).</summary>
        public List<int> Correct { get; set; }
        public bool Multiple { get; set; }
    }

    public class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
    }

    public class TestResult
    {
        public string Login { get; set; }
        public string Topic { get; set; }
        public int Total { get; set; }
        public int CorrectCount { get; set; }
        public int SecondsSpent { get; set; }
        public DateTime FinishedAt { get; set; }
    }

    /// <summary>Модуль хранения контента: профили пользователей, темы, банк вопросов, результаты (JSON-файлы).</summary>
    public class Storage
    {
        private static readonly string Dir =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LearnTestApp");

        private static string PathOf(string file) { return Path.Combine(Dir, file); }

        private static T Load<T>(string file) where T : new()
        {
            if (!File.Exists(PathOf(file))) return new T();
            return JsonSerializer.Deserialize<T>(File.ReadAllText(PathOf(file))) ?? new T();
        }

        private static void Save<T>(string file, T obj)
        {
            Directory.CreateDirectory(Dir);
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(PathOf(file), JsonSerializer.Serialize(obj, options));
        }

        public List<User> LoadUsers() { return Load<List<User>>("users.json"); }
        public void SaveUsers(List<User> users) { Save("users.json", users); }

        public List<Topic> LoadTopics()
        {
            var topics = Load<List<Topic>>("topics.json");
            if (topics.Count == 0) { topics = DefaultTopics(); Save("topics.json", topics); }
            return topics;
        }

        public List<Question> LoadQuestions()
        {
            var q = Load<List<Question>>("questions.json");
            if (q.Count == 0) { q = DefaultQuestions(); Save("questions.json", q); }
            return q;
        }

        public List<TestResult> LoadResults() { return Load<List<TestResult>>("results.json"); }
        public void AddResult(TestResult r)
        {
            var all = LoadResults();
            all.Add(r);
            Save("results.json", all);
        }

        /// <summary>Статистика: число попыток, средний балл в процентах, лучший результат.</summary>
        public string Statistics(string login)
        {
            var mine = LoadResults().FindAll(r => r.Login == login);
            if (mine.Count == 0) return "Попыток тестирования пока не было.";
            double avg = 0;
            int best = 0;
            foreach (var r in mine)
            {
                avg += 100.0 * r.CorrectCount / Math.Max(1, r.Total);
                best = Math.Max(best, r.CorrectCount);
            }
            return string.Format("Попыток: {0}\nСредний результат: {1:0.0}%\nЛучший результат: {2} правильных ответов",
                mine.Count, avg / mine.Count, best);
        }

        private static List<Topic> DefaultTopics()
        {
            return new List<Topic>
            {
                new Topic { Title = "Основы C#", Theory =
                    "C# — объектно-ориентированный язык от Microsoft. Основные типы: int, double, string, bool. " +
                    "Класс описывает структуру и поведение объектов; метод — блок кода, выполняющий действие. " +
                    "Управление потоком: if/else, switch, циклы for, while, foreach.",
                    Example = "int sum = 0;\nfor (int i = 1; i <= 10; i++) sum += i;\n// sum = 55" },
                new Topic { Title = "Массивы и коллекции", Theory =
                    "Массив — набор элементов одного типа фиксированной длины: int[] a = new int[10];. " +
                    "List<T> — динамическая коллекция с методами Add, Remove, Contains. " +
                    "Словарь Dictionary<K,V> хранит пары ключ-значение.",
                    Example = "var list = new List<string>();\nlist.Add(\"Иванов\");\nlist.Sort();" },
                new Topic { Title = "Базы данных", Theory =
                    "Реляционная БД хранит данные в таблицах со строками и столбцами. Первичный ключ уникально " +
                    "определяет запись; внешний ключ связывает таблицы. SQL: SELECT, INSERT, UPDATE, DELETE.",
                    Example = "SELECT LastName, GradeValue\nFROM Students JOIN Grades ON Students.Id = Grades.StudentId;" }
            };
        }

        private static List<Question> DefaultQuestions()
        {
            return new List<Question>
            {
                new Question { Topic = "Основы C#", Text = "Какой цикл проверяет условие ПОСЛЕ выполнения тела?",
                    Options = new List<string> { "for", "while", "do-while", "foreach" },
                    Correct = new List<int> { 2 }, Multiple = false },
                new Question { Topic = "Основы C#", Text = "Какие типы являются значимыми в C#?",
                    Options = new List<string> { "int", "string", "bool", "object" },
                    Correct = new List<int> { 0, 2 }, Multiple = true },
                new Question { Topic = "Массивы и коллекции", Text = "Что вернёт list.Count у пустого списка?",
                    Options = new List<string> { "0", "1", "-1", "Исключение" },
                    Correct = new List<int> { 0 }, Multiple = false },
                new Question { Topic = "Массивы и коллекции", Text = "Какой метод добавляет элемент в конец List<T>?",
                    Options = new List<string> { "Insert", "Add", "Append", "Push" },
                    Correct = new List<int> { 1 }, Multiple = false },
                new Question { Topic = "Базы данных", Text = "Какая команда SQL выбирает данные?",
                    Options = new List<string> { "SELECT", "UPDATE", "DROP", "GRANT" },
                    Correct = new List<int> { 0 }, Multiple = false },
                new Question { Topic = "Базы данных", Text = "Что гарантирует первичный ключ?",
                    Options = new List<string> { "Сортировку строк", "Уникальность записи", "Шифрование", "Индекс только для чтения" },
                    Correct = new List<int> { 1 }, Multiple = false }
            };
        }
    }
}
