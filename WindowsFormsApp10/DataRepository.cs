using System;
using System.Collections.Generic;
using System.Linq;

namespace ChessHistory
{
    public static class DataRepository
    {
        public static List<ChessMaster> GetChessMasters()
        {
            return new List<ChessMaster>
            {
                new ChessMaster
                {
                    Id = 1,
                    Name = "Вильгельм Стейниц",
                    Country = "Австро-Венгрия",
                    Years = "1836-1900",
                    Title = "1-й чемпион мира",
                    Description = "Основоположник позиционной школы шахмат. Первый официальный чемпион мира (1886-1894).",
                    Era = "Классика",
                    Achievements = new List<string> { "Первый чемпион мира", "Основатель позиционной игры" },
                    Rating = 2785
                },
                new ChessMaster
                {
                    Id = 2,
                    Name = "Хосе Рауль Капабланка",
                    Country = "Куба",
                    Years = "1888-1942",
                    Title = "3-й чемпион мира",
                    Description = "Известен своим интуитивным стилем и непревзойденным эндшпилем. Чемпион мира (1921-1927).",
                    Era = "Классика",
                    Achievements = new List<string> { "Чемпион мира 1921-1927", "Шахматный автомат" },
                    Rating = 2877
                },
                new ChessMaster
                {
                    Id = 3,
                    Name = "Александр Алехин",
                    Country = "Россия/Франция",
                    Years = "1892-1946",
                    Title = "4-й чемпион мира",
                    Description = "Единственный чемпион мира, умерший непобежденным. Известен комбинационным стилем.",
                    Era = "Классика",
                    Achievements = new List<string> { "Чемпион мира 1927-1946", "Комбинационный гений" },
                    Rating = 2860
                },
                new ChessMaster
                {
                    Id = 4,
                    Name = "Михаил Таль",
                    Country = "Латвия",
                    Years = "1936-1992",
                    Title = "8-й чемпион мира",
                    Description = "Известен как 'Маг из Риги'. Король атакующих шахмат, мастер тактических комбинаций.",
                    Era = "Классика",
                    Achievements = new List<string> { "Чемпион мира 1960-1961", "Шахматный маг" },
                    Rating = 2705
                },
                new ChessMaster
                {
                    Id = 5,
                    Name = "Тигран Петросян",
                    Country = "Армения",
                    Years = "1929-1984",
                    Title = "9-й чемпион мира",
                    Description = "Известен своей непробиваемой защитой. Чемпион мира (1963-1969).",
                    Era = "Классика",
                    Achievements = new List<string> { "Чемпион мира 1963-1969", "Мастер защиты" },
                    Rating = 2645
                },
                new ChessMaster
                {
                    Id = 6,
                    Name = "Борис Спасский",
                    Country = "Россия",
                    Years = "1937-...",
                    Title = "10-й чемпион мира",
                    Description = "Чемпион мира (1969-1972). Участник знаменитого 'матча века' против Фишера.",
                    Era = "Классика",
                    Achievements = new List<string> { "Чемпион мира 1969-1972", "Участник матча века" },
                    Rating = 2690
                },
                new ChessMaster
                {
                    Id = 7,
                    Name = "Роберт Фишер",
                    Country = "США",
                    Years = "1943-2008",
                    Title = "11-й чемпион мира",
                    Description = "Победил Бориса Спасского в 'матче века' (1972). Положил конец советскому доминированию.",
                    Era = "Современность",
                    Achievements = new List<string> { "Чемпион мира 1972-1975", "Победитель матча века" },
                    Rating = 2785
                },
                new ChessMaster
                {
                    Id = 8,
                    Name = "Анатолий Карпов",
                    Country = "Россия",
                    Years = "1951-...",
                    Title = "12-й чемпион мира",
                    Description = "Чемпион мира (1975-1985). Известен своим позиционным стилем и эндшпильным мастерством.",
                    Era = "Современность",
                    Achievements = new List<string> { "Чемпион мира 1975-1985", "Многократный чемпион мира по версии ФИДЕ" },
                    Rating = 2780
                },
                new ChessMaster
                {
                    Id = 9,
                    Name = "Гарри Каспаров",
                    Country = "Россия",
                    Years = "1963-...",
                    Title = "13-й чемпион мира",
                    Description = "Самый молодой чемпион мира (22 года). Доминировал в шахматах 15 лет. Рекордный рейтинг Эло.",
                    Era = "Современность",
                    Achievements = new List<string> { "Чемпион мира 1985-2000", "Самый молодой чемпион", "Рекордный рейтинг" },
                    Rating = 2851
                },
                new ChessMaster
                {
                    Id = 10,
                    Name = "Владимир Крамник",
                    Country = "Россия",
                    Years = "1975-...",
                    Title = "14-й чемпион мира",
                    Description = "Чемпион мира (2000-2007). Известен своим универсальным стилем и глубокой подготовкой.",
                    Era = "Современность",
                    Achievements = new List<string> { "Чемпион мира 2000-2007", "Универсальный игрок" },
                    Rating = 2817
                },
                new ChessMaster
                {
                    Id = 11,
                    Name = "Вишванатан Ананд",
                    Country = "Индия",
                    Years = "1969-...",
                    Title = "15-й чемпион мира",
                    Description = "Первый индийский чемпион мира. Чемпион мира (2007-2013).",
                    Era = "Современность",
                    Achievements = new List<string> { "Чемпион мира 2007-2013", "Первый индийский чемпион" },
                    Rating = 2817
                },
                new ChessMaster
                {
                    Id = 12,
                    Name = "Магнус Карлсен",
                    Country = "Норвегия",
                    Years = "1990-...",
                    Title = "16-й чемпион мира",
                    Description = "Действующий чемпион мира. Обладатель наивысшего рейтинга Эло в истории (2882).",
                    Era = "Современность",
                    Achievements = new List<string> { "Чемпион мира с 2013", "Рекордный рейтинг 2882", "Универсальный игрок" },
                    Rating = 2882
                },
                new ChessMaster
                {
                    Id = 13,
                    Name = "Фабиано Каруана",
                    Country = "США",
                    Years = "1992-...",
                    Title = "Претендент",
                    Description = "Американский гроссмейстер итальянского происхождения. Многократный претендент на звание чемпиона мира.",
                    Era = "Современность",
                    Achievements = new List<string> { "Чемпион мира по блицу 2022", "Многократный претендент" },
                    Rating = 2795
                },
                new ChessMaster
                {
                    Id = 14,
                    Name = "Дин Лижэнь",
                    Country = "Китай",
                    Years = "1992-...",
                    Title = "Чемпион мира",
                    Description = "Китайский гроссмейстер. Чемпион мира с 2023 года.",
                    Era = "Современность",
                    Achievements = new List<string> { "Чемпион мира 2023", "Первый китайский чемпион мира" },
                    Rating = 2780
                },
                new ChessMaster
                {
                    Id = 15,
                    Name = "Алиреза Фирузджа",
                    Country = "Франция",
                    Years = "2003-...",
                    Title = "Вундеркинд",
                    Description = "Ирано-французский гроссмейстер. Самый молодой игрок, преодолевший рубеж 2800 рейтинга Эло.",
                    Era = "Современность",
                    Achievements = new List<string> { "Самый молодой игрок с рейтингом 2800+", "Вундеркинд" },
                    Rating = 2804
                }
            };
        }

        // LINQ методы
        public static List<ChessMaster> GetMastersByEra(string era)
        {
            return GetChessMasters()
                .Where(m => m.Era == era)
                .OrderByDescending(m => m.Rating)
                .ToList();
        }

        public static List<ChessMaster> GetTopRatedMasters(int count)
        {
            return GetChessMasters()
                .OrderByDescending(m => m.Rating)
                .Take(count)
                .ToList();
        }

        public static List<ChessMaster> GetMastersByCountry(string country)
        {
            return GetChessMasters()
                .Where(m => m.Country.Contains(country))
                .OrderByDescending(m => m.Rating)
                .ToList();
        }

        public static Dictionary<string, int> GetMastersByCountryStats()
        {
            var result = new Dictionary<string, int>();
            var groups = GetChessMasters()
                .GroupBy(m => m.Country);

            foreach (var group in groups)
            {
                result[group.Key] = group.Count();
            }

            return result;
        }

        public static List<ChessMaster> SearchMasters(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return GetChessMasters();

            return GetChessMasters()
                .Where(m => m.Name.ToLower().Contains(searchText.ToLower()) ||
                           m.Country.ToLower().Contains(searchText.ToLower()) ||
                           m.Title.ToLower().Contains(searchText.ToLower()) ||
                           m.Era.ToLower().Contains(searchText.ToLower()))
                .OrderByDescending(m => m.Rating)
                .ToList();
        }

        public static List<ChessMaster> GetMastersByRatingRange(int minRating, int maxRating)
        {
            return GetChessMasters()
                .Where(m => m.Rating >= minRating && m.Rating <= maxRating)
                .OrderByDescending(m => m.Rating)
                .ToList();
        }

        public static List<string> GetAllCountries()
        {
            return GetChessMasters()
                .Select(m => m.Country)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }

        public static double GetAverageRating()
        {
            var masters = GetChessMasters();
            if (masters.Count == 0)
                return 0;

            return masters.Average(m => m.Rating);
        }

        public static List<ChessMaster> GetMastersWithHighestRating()
        {
            var maxRating = GetChessMasters().Max(m => m.Rating);
            return GetChessMasters()
                .Where(m => m.Rating == maxRating)
                .ToList();
        }
    }
}