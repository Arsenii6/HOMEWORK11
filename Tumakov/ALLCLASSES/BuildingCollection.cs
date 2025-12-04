using Buildings1;
namespace BuildingCollections
{
    class BuildingCollection
    {
        private Building1[] buildings;
        private int count;
        public BuildingCollection()
        {
            buildings = new Building1[10];
            count = 0;
        }
        public Building1 this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                {
                    throw new IndexOutOfRangeException($"Индекс {index} вне диапазона. Доступно зданий: {count}");
                }
                return buildings[index];
            }
            set
            {
                if (index < 0 || index >= 10)
                {
                    throw new IndexOutOfRangeException($"Индекс {index} вне диапазона. Максимум зданий: 10");
                }

                if (index >= count)
                {
                    count = index + 1;
                }

                buildings[index] = value;
            }
        }
        public void AddBuilding(Building1 building)
        {
            if (count >= 10)
            {
                throw new InvalidOperationException("Невозможно добавить здание. Достигнут максимум (10 зданий).");
            }

            buildings[count] = building;
            count++;
        }
        public void RemoveBuilding(int index)
        {
            if (index < 0 || index >= count)
            {
                throw new IndexOutOfRangeException($"Индекс {index} вне диапазона. Доступно зданий: {count}");
            }
            for (int i = index; i < count - 1; i++)
            {
                buildings[i] = buildings[i + 1];
            }

            buildings[count - 1] = null;
            count--;
        }
        public int Count
        {
            get { return count; }
        }
        public void PrintAllBuildings()
        {
            Console.WriteLine($"=== Коллекция зданий (всего: {count}) ===\n");

            if (count == 0)
            {
                Console.WriteLine("Зданий нет.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"Здание #{i + 1}:");
                buildings[i].PrintInfo();
                Console.WriteLine();
            }
        }
        public Building1 FindBuildingById(long id)
        {
            for (int i = 0; i < count; i++)
            {
                if (buildings[i].Id == id)
                {
                    return buildings[i];
                }
            }
            return null;
        }
        public double GetTotalHeight()
        {
            double totalHeight = 0;
            for (int i = 0; i < count; i++)
            {
                totalHeight += buildings[i].Height;
            }
            return totalHeight;
        }
        public int GetTotalApartments()
        {
            int totalApartments = 0;
            for (int i = 0; i < count; i++)
            {
                totalApartments += buildings[i].ApartmentsCount;
            }
            return totalApartments;
        }
    }

}
