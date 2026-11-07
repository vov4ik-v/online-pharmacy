using Pharmacy.Domain.Catalog;
using Pharmacy.Domain.Pharmacies;

namespace Pharmacy.Infrastructure.Persistence.Seed;

/// <summary>
/// Тестові дані для розробки та демонстрації: дерево категорій, виробники,
/// товари, аптеки Львова та залишки. Ціни умовні.
/// </summary>
public static class CatalogSeeder
{
    public static async Task SeedAsync(PharmacyDbContext db)
    {
        var categories = BuildCategories();
        var manufacturers = BuildManufacturers();
        var products = BuildProducts(categories, manufacturers);
        var pharmacies = BuildPharmacies();
        var stocks = BuildStocks(pharmacies, products);

        db.Categories.AddRange(categories.Values.Where(c => c.Parent is null));
        db.Manufacturers.AddRange(manufacturers.Values);
        db.Products.AddRange(products);
        db.Pharmacies.AddRange(pharmacies);
        db.Stocks.AddRange(stocks);

        await db.SaveChangesAsync();
    }

    // ---------- Категорії (Composite: дерево) ----------

    private static Dictionary<string, Category> BuildCategories()
    {
        var all = new Dictionary<string, Category>();

        Category Root(string slug, string name) => all[slug] = new Category { Slug = slug, Name = name };

        Category Child(Category parent, string slug, string name)
        {
            var child = new Category { Slug = slug, Name = name };
            parent.AddChild(child);
            return all[slug] = child;
        }

        var medicines = Root("medicines", "Ліки");
        Child(medicines, "pain-fever", "Знеболювальні та жарознижувальні");
        Child(medicines, "cold-flu", "Застуда та грип");
        Child(medicines, "antibiotics", "Антибіотики");
        Child(medicines, "heart-pressure", "Серце і тиск");
        Child(medicines, "diabetes", "Діабет");
        Child(medicines, "digestion", "Травлення");
        Child(medicines, "allergy", "Алергія");

        var vitamins = Root("vitamins", "Вітаміни та добавки");
        Child(vitamins, "multivitamins", "Мультивітаміни");
        Child(vitamins, "vitamin-d-calcium", "Вітамін D і кальцій");
        Child(vitamins, "immunity", "Імунітет");
        Child(vitamins, "minerals", "Мінерали");

        var devices = Root("devices", "Медичні вироби");
        Child(devices, "diagnostics", "Тонометри та термометри");
        Child(devices, "dressings", "Перев'язувальні матеріали");
        Child(devices, "protection", "Засоби захисту");

        return all;
    }

    // ---------- Виробники ----------

    private static Dictionary<string, Manufacturer> BuildManufacturers()
    {
        (string Key, string Name, string Country)[] data =
        [
            ("darnytsia", "Дарниця", "Україна"),
            ("farmak", "Фармак", "Україна"),
            ("arterium", "Артеріум", "Україна"),
            ("borshchahivskyi", "Борщагівський ХФЗ", "Україна"),
            ("kvz", "Київський вітамінний завод", "Україна"),
            ("bayer", "Bayer", "Німеччина"),
            ("sanofi", "Sanofi", "Франція"),
            ("reckitt", "Reckitt", "Велика Британія"),
            ("krka", "KRKA", "Словенія"),
            ("teva", "Teva", "Ізраїль"),
            ("sandoz", "Sandoz", "Швейцарія"),
            ("berlin-chemie", "Berlin-Chemie", "Німеччина"),
            ("egis", "Egis", "Угорщина"),
            ("solgar", "Solgar", "США"),
            ("microlife", "Microlife", "Швейцарія"),
            ("omron", "Omron", "Японія"),
            ("hartmann", "Hartmann", "Німеччина"),
            ("igar", "Ігар", "Україна"),
        ];
        return data.ToDictionary(d => d.Key, d => new Manufacturer { Name = d.Name, Country = d.Country });
    }

    // ---------- Товари ----------

    private static List<Product> BuildProducts(Dictionary<string, Category> c, Dictionary<string, Manufacturer> m)
    {
        var list = new List<Product>();

        void Med(string name, string category, string manufacturer, decimal price, string ingredient,
            string form, string strength, bool rx = false, bool social = false, string description = "")
        {
            var med = new Medicine
            {
                Name = name, Category = c[category], Manufacturer = m[manufacturer], Price = price,
                ActiveIngredient = ingredient, DosageForm = form, Strength = strength, IsSocial = social,
                Description = description
            };
            med.SetPrescriptionRequired(rx);
            list.Add(med);
        }

        void Vit(string name, string category, string manufacturer, decimal price, string composition,
            string form, string description = "") =>
            list.Add(new Vitamin
            {
                Name = name, Category = c[category], Manufacturer = m[manufacturer], Price = price,
                Composition = composition, DosageForm = form, Description = description
            });

        void Dev(string name, string category, string manufacturer, decimal price, string purpose,
            int? warranty = null, string description = "") =>
            list.Add(new MedicalDevice
            {
                Name = name, Category = c[category], Manufacturer = m[manufacturer], Price = price,
                Purpose = purpose, WarrantyMonths = warranty, Description = description
            });

        // Знеболювальні та жарознижувальні
        Med("Парацетамол-Дарниця, табл. 500 мг №10", "pain-fever", "darnytsia", 24.50m, "Парацетамол", "Таблетки", "500 мг",
            description: "Жарознижувальний та знеболювальний засіб.");
        Med("Нурофен, табл. 200 мг №12", "pain-fever", "reckitt", 98.00m, "Ібупрофен", "Таблетки", "200 мг",
            description: "Нестероїдний протизапальний засіб при болю та гарячці.");
        Med("Аспірин, табл. 500 мг №10", "pain-fever", "bayer", 119.00m, "Ацетилсаліцилова кислота", "Таблетки", "500 мг");
        Med("Цитрамон-Дарниця, табл. №6", "pain-fever", "darnytsia", 14.80m, "Ацетилсаліцилова кислота, парацетамол, кофеїн", "Таблетки", "—");
        Med("Ібупрофен, табл. 400 мг №20", "pain-fever", "farmak", 62.00m, "Ібупрофен", "Таблетки", "400 мг");
        Med("Кеторолак, табл. 10 мг №20", "pain-fever", "borshchahivskyi", 45.00m, "Кеторолак", "Таблетки", "10 мг", rx: true,
            description: "Сильний знеболювальний засіб, відпускається за рецептом.");

        // Застуда та грип
        Med("Амізон, табл. 250 мг №20", "cold-flu", "farmak", 289.00m, "Енісамію йодид", "Таблетки", "250 мг");
        Med("Лазолван, сироп 15 мг/5 мл, 100 мл", "cold-flu", "sanofi", 168.00m, "Амброксол", "Сироп", "15 мг/5 мл");
        Med("АЦЦ 200, табл. шипучі №20", "cold-flu", "sandoz", 154.00m, "Ацетилцистеїн", "Шипучі таблетки", "200 мг");
        Med("Нафтизин, краплі назальні 0,1%, 10 мл", "cold-flu", "borshchahivskyi", 29.50m, "Нафазолін", "Краплі назальні", "0,1%");
        Med("Амброксол-Дарниця, табл. 30 мг №20", "cold-flu", "darnytsia", 38.00m, "Амброксол", "Таблетки", "30 мг");

        // Антибіотики (рецептурні)
        Med("Амоксицилін, капс. 500 мг №20", "antibiotics", "arterium", 112.00m, "Амоксицилін", "Капсули", "500 мг", rx: true);
        Med("Азитроміцин-Дарниця, табл. 500 мг №3", "antibiotics", "darnytsia", 96.00m, "Азитроміцин", "Таблетки", "500 мг", rx: true);
        Med("Цефтріаксон, порошок 1 г, флакон", "antibiotics", "arterium", 34.00m, "Цефтріаксон", "Порошок для ін'єкцій", "1 г", rx: true);
        Med("Ципрофлоксацин, табл. 500 мг №10", "antibiotics", "farmak", 58.00m, "Ципрофлоксацин", "Таблетки", "500 мг", rx: true);

        // Серце і тиск (частина за соціальною програмою)
        Med("Еналаприл, табл. 10 мг №20", "heart-pressure", "farmak", 32.00m, "Еналаприл", "Таблетки", "10 мг", rx: true, social: true);
        Med("Амлодипін-Дарниця, табл. 5 мг №30", "heart-pressure", "darnytsia", 41.00m, "Амлодипін", "Таблетки", "5 мг", rx: true, social: true);
        Med("Аторис, табл. 20 мг №30", "heart-pressure", "krka", 265.00m, "Аторвастатин", "Таблетки", "20 мг", rx: true, social: true);
        Med("Бісопролол, табл. 5 мг №30", "heart-pressure", "teva", 78.00m, "Бісопролол", "Таблетки", "5 мг", rx: true, social: true);
        Med("Валідол, табл. 60 мг №10", "heart-pressure", "darnytsia", 18.00m, "Ментилізовалерат", "Таблетки", "60 мг");
        Med("Валеріани екстракт, табл. 20 мг №50", "heart-pressure", "borshchahivskyi", 27.00m, "Екстракт кореня валеріани", "Таблетки", "20 мг");

        // Діабет
        Med("Метформін, табл. 850 мг №60", "diabetes", "teva", 118.00m, "Метформін", "Таблетки", "850 мг", rx: true, social: true);
        Med("Гліклазид, табл. 60 мг №30", "diabetes", "arterium", 136.00m, "Гліклазид", "Таблетки", "60 мг", rx: true, social: true);

        // Травлення
        Med("Мезим форте, табл. №20", "digestion", "berlin-chemie", 94.00m, "Панкреатин", "Таблетки", "—");
        Med("Омепразол-Дарниця, капс. 20 мг №30", "digestion", "darnytsia", 64.00m, "Омепразол", "Капсули", "20 мг");
        Med("Лоперамід, капс. 2 мг №10", "digestion", "darnytsia", 21.00m, "Лоперамід", "Капсули", "2 мг");
        Med("Вугілля активоване, табл. 250 мг №10", "digestion", "borshchahivskyi", 9.50m, "Активоване вугілля", "Таблетки", "250 мг");

        // Алергія
        Med("Лоратадин-Дарниця, табл. 10 мг №10", "allergy", "darnytsia", 28.00m, "Лоратадин", "Таблетки", "10 мг");
        Med("Цетиризин, табл. 10 мг №10", "allergy", "arterium", 46.00m, "Цетиризин", "Таблетки", "10 мг");
        Med("Супрастин, табл. 25 мг №20", "allergy", "egis", 132.00m, "Хлоропірамін", "Таблетки", "25 мг");

        // Вітаміни
        Vit("Декамевіт, табл. №20", "multivitamins", "kvz", 39.00m, "10 вітамінів і метіонін", "Таблетки");
        Vit("Ундевіт, драже №50", "multivitamins", "kvz", 36.00m, "11 вітамінів", "Драже");
        Vit("Супрадин, табл. шипучі №10", "multivitamins", "bayer", 245.00m, "Вітаміни та мінерали", "Шипучі таблетки");
        Vit("Solgar Formula VM-75, табл. №30", "multivitamins", "solgar", 720.00m, "Вітаміни, мінерали, рослинні екстракти", "Таблетки");
        Vit("Solgar Vitamin D3 1000 МО, капс. №100", "vitamin-d-calcium", "solgar", 510.00m, "Холекальциферол 25 мкг", "Капсули");
        Vit("Кальцемін, табл. №30", "vitamin-d-calcium", "bayer", 289.00m, "Кальцій, вітамін D3, цинк, мідь, марганець", "Таблетки");
        Vit("Аскорбінова кислота 500 мг, табл. №10", "immunity", "kvz", 19.00m, "Вітамін C 500 мг", "Таблетки жувальні");
        Vit("Solgar Zinc Picolinate 22 мг, табл. №100", "immunity", "solgar", 640.00m, "Цинк 22 мг", "Таблетки");
        Vit("Магне-B6, табл. №50", "minerals", "sanofi", 365.00m, "Магній, вітамін B6", "Таблетки");
        Vit("Аспаркам, табл. №50", "minerals", "farmak", 32.00m, "Калію та магнію аспарагінат", "Таблетки");

        // Медичні вироби
        Dev("Тонометр автоматичний Omron M2 Basic", "diagnostics", "omron", 1650.00m, "Вимірювання артеріального тиску", 36);
        Dev("Тонометр Microlife BP A2 Basic", "diagnostics", "microlife", 1480.00m, "Вимірювання артеріального тиску", 60);
        Dev("Термометр електронний Microlife MT 600", "diagnostics", "microlife", 189.00m, "Вимірювання температури тіла", 24);
        Dev("Бинт марлевий стерильний 7 м × 14 см", "dressings", "igar", 22.00m, "Перев'язування ран");
        Dev("Пластир Omniplast 2,5 см × 5 м", "dressings", "hartmann", 74.00m, "Фіксація пов'язок");
        Dev("Вата медична хірургічна 100 г", "dressings", "igar", 31.00m, "Обробка шкіри та ран");
        Dev("Маски медичні тришарові №50", "protection", "igar", 95.00m, "Захист органів дихання");
        Dev("Рукавички нітрилові оглядові, розмір M №100", "protection", "igar", 245.00m, "Захист рук");
        Dev("Антисептик для рук Sterillium, 100 мл", "protection", "hartmann", 118.00m, "Гігієнічна обробка рук");

        return list;
    }

    // ---------- Аптеки Львова ----------

    private static List<PharmacyStore> BuildPharmacies() =>
    [
        new() { Name = "Аптека №1 на Городоцькій", City = "Львів", Address = "вул. Городоцька, 120", Phone = "+380 32 200 10 01", OpeningHours = "08:00–21:00", Latitude = 49.8337, Longitude = 23.9925 },
        new() { Name = "Аптека №2 у центрі", City = "Львів", Address = "пр. Свободи, 25", Phone = "+380 32 200 10 02", OpeningHours = "цілодобово", Latitude = 49.8430, Longitude = 24.0270 },
        new() { Name = "Аптека №3 на Науковій", City = "Львів", Address = "вул. Наукова, 7", Phone = "+380 32 200 10 03", OpeningHours = "08:00–22:00", Latitude = 49.8135, Longitude = 24.0125 },
        new() { Name = "Аптека №4 на Зеленій", City = "Львів", Address = "вул. Зелена, 115", Phone = "+380 32 200 10 04", OpeningHours = "08:00–21:00", Latitude = 49.8220, Longitude = 24.0590 },
        new() { Name = "Аптека №5 на Сихові", City = "Львів", Address = "пр. Червоної Калини, 60", Phone = "+380 32 200 10 05", OpeningHours = "08:00–22:00", Latitude = 49.7810, Longitude = 24.0560 },
        new() { Name = "Аптека №6 на Шевченка", City = "Львів", Address = "вул. Шевченка, 300", Phone = "+380 32 200 10 06", OpeningHours = "09:00–20:00", Latitude = 49.8650, Longitude = 23.9550 },
        new() { Name = "Аптека №7 на Личаківській", City = "Львів", Address = "вул. Личаківська, 85", Phone = "+380 32 200 10 07", OpeningHours = "08:00–21:00", Latitude = 49.8370, Longitude = 24.0580 },
        new() { Name = "Аптека №8 на Хмельницького", City = "Львів", Address = "вул. Б. Хмельницького, 176", Phone = "+380 32 200 10 08", OpeningHours = "08:00–20:00", Latitude = 49.8650, Longitude = 24.0350 },
    ];

    // ---------- Залишки ----------

    private static List<Stock> BuildStocks(List<PharmacyStore> pharmacies, List<Product> products)
    {
        // Фіксоване зерно: при кожному seed однакові дані
        var random = new Random(2025);
        var stocks = new List<Stock>();

        foreach (var pharmacy in pharmacies)
        {
            var isFlagship = pharmacy.OpeningHours == "цілодобово";
            foreach (var product in products)
            {
                var roll = random.NextDouble();
                if (!isFlagship && roll < 0.15) continue;           // товару в цій аптеці взагалі немає
                var quantity = !isFlagship && roll < 0.25 ? 0       // закінчився
                    : random.Next(3, 41);
                stocks.Add(new Stock { Pharmacy = pharmacy, Product = product, Quantity = quantity });
            }
        }

        return stocks;
    }
}
