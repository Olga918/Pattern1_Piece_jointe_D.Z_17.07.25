using System.Text;

namespace Pattern1_Piece_jointe_D.Z_17._07._25
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Задание 1: Singleton AppConfig ===");
            AppConfig config = AppConfig.Instance;
            config.SetSetting("Theme", "Dark");
            config.SetSetting("Language", "English");

            Console.WriteLine(config.GetSetting("Theme"));     // Dark
            Console.WriteLine(config.GetSetting("Language"));  // English
            Console.WriteLine(object.ReferenceEquals(config, AppConfig.Instance)); // True

            Console.WriteLine("\n=== Задание 2: Фабричный метод ===");
            ShapeFactory circleFactory = new CircleFactory();
            IShape circle = circleFactory.CreateShape();
            circle.Draw(); // Drawing a circle

            ShapeFactory rectangleFactory = new RectangleFactory();
            IShape rectangle = rectangleFactory.CreateShape();
            rectangle.Draw(); // Drawing a rectangle


            // === Задание 3: Построитель SQL-запросов ===
            Console.WriteLine("\n=== Задание 3 ===");
            SqlQueryBuilder builder = new SqlQueryBuilder();
            string query = builder
                .SetTable("Employees")
                .AddColumn("Name")
                .AddColumn("Position")
                .AddWhereCondition("Salary > 50000")
                .SetOrderBy("Name ASC")
                .Build();

            Console.WriteLine(query);


            // === Задание 4 ===
            Console.WriteLine("\n=== Задание 4 ===");
            GeoLocation geoLocation = new GeoLocation();
            ICoordinatesService coordinatesService = new GeoLocationAdapter(geoLocation);
            Coordinates coordinates = coordinatesService.GetCoordinates();
            Console.WriteLine($"Latitude: {coordinates.Latitude}, Longitude: {coordinates.Longitude}");

        }
    
    }
}
