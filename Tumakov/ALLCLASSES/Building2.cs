using DeveloperInfoAttributes1;

namespace Buildings2
{
    [DeveloperInfoAttribute1("Иванов Иван Иванович", "ООО 'СтройПроект'")]
    class Building2
    {
        private static long lastUsedId = 1;
        private long buildingId;
        private double height;
        private int floorsCount;
        private int apartmentsCount;
        private int entrancesCount;

        public Building2(double hgt, int flrs, int aprts, int entrcs)
        {
            buildingId = NextBuildingId();
            height = hgt;
            floorsCount = flrs;
            apartmentsCount = aprts;
            entrancesCount = entrcs;
        }

        private long NextBuildingId()
        {
            return ++lastUsedId;
        }

        public long Id
        {
            get { return buildingId; }
        }
        public double Height
        {
            get { return height; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Высота здания должна быть положительным числом.");
                height = value;
            }
        }
        public int FloorsCount
        {
            get { return floorsCount; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Количество этажей должно быть положительным числом.");
                floorsCount = value;
            }
        }
        public int ApartmentsCount
        {
            get { return apartmentsCount; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Количество квартир должно быть положительным числом.");
                apartmentsCount = value;
            }
        }
        public int EntrancesCount
        {
            get { return entrancesCount; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Количество подъездов должно быть положительным числом.");
                entrancesCount = value;
            }
        }
        public double FloorHeight()
        {
            return Math.Round(height / floorsCount, 2);
        }
        public int ApartmentPerEntrance()
        {
            return apartmentsCount / entrancesCount;
        }
        public int AverageAptPerFloor()
        {
            return apartmentsCount / floorsCount;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Уникальный номер здания: {buildingId}");
            Console.WriteLine($"Высота здания: {height}m");
            Console.WriteLine($"Количество этажей: {floorsCount}");
            Console.WriteLine($"Количество квартир: {apartmentsCount}");
            Console.WriteLine($"Количество подъездов: {entrancesCount}");
            Console.WriteLine($"Средняя высота этажа: {FloorHeight()}m");
            Console.WriteLine($"Количество квартир в подъезде: {ApartmentPerEntrance()}");
            Console.WriteLine($"Среднее количество квартир на этаже: {AverageAptPerFloor()}");
        }
    }

}
