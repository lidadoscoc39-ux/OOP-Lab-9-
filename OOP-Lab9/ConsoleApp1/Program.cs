using Lab9_Variant4;
using System;
using System.Text;

namespace Lab9_Var4_Interface
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("============================================================");
            Console.WriteLine("РЕЖИМ ПРОГРАМИ: ІНТЕРФЕЙС (ITrigonometricFigure)");
            Console.WriteLine("Фігури Sphere, Cube, Cone реалізують інтерфейс ITrigonometricFigure.");
            Console.WriteLine("============================================================");
            Console.WriteLine();

            Console.WriteLine("=== ЗАВДАННЯ 1: Інтерфейс ITrigonometricFigure ===");
            ITrigonometricFigure[] figures =
            {
                new Sphere(3.0),
                new Cube(4.0),
                new Cone(3.0, 5.0)
            };

            foreach (ITrigonometricFigure figure in figures)
            {
                Console.WriteLine($"  [Інтерфейс] {figure.GetType().Name}: Об'єм = {figure.GetVolume():F4}");
            }

            Console.WriteLine();

            Organization[] organizations =
            {
                new Organization("ТехноСвіт", 120, 88.5),
                new Organization("АльфаЛогістик", 45, 72.0),
                new Organization("БетаІнфо", 120, 94.0),
                new Organization("ГаммаБуд", 310, 61.5),
                new Organization("ДельтаМаркет", 45, 55.0),
                new Organization("ОмегаСофт", 18, 96.2)
            };

            Console.WriteLine("=== ЗАВДАННЯ 2.1: Сортування за кількістю співробітників (IComparable) ===");
            Organization[] byEmployees = new Organization[organizations.Length];
            Array.Copy(organizations, byEmployees, organizations.Length);
            Array.Sort(byEmployees);
            foreach (Organization org in byEmployees)
                Console.WriteLine("  " + org);

            Console.WriteLine();

            Console.WriteLine("=== ЗАВДАННЯ 2.2: Сортування за кількістю співробітників і рейтингом (IComparer) ===");
            Organization[] byEmployeesAndRating = new Organization[organizations.Length];
            Array.Copy(organizations, byEmployeesAndRating, organizations.Length);
            Array.Sort(byEmployeesAndRating, new OrganizationByEmployeesAndRatingComparer());
            foreach (Organization org in byEmployeesAndRating)
                Console.WriteLine("  " + org);

            Console.WriteLine();

            Console.WriteLine("=== ЗАВДАННЯ 2.3: Список організацій, впорядкований за рейтингом (IEnumerable) ===");
            Organization[] byRating = new Organization[organizations.Length];
            Array.Copy(organizations, byRating, organizations.Length);
            Array.Sort(byRating, new OrganizationByRatingComparer());

            OrganizationCollection collection = new OrganizationCollection(byRating);
            foreach (Organization org in collection)
                Console.WriteLine("  " + org);

            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}