using AccountTypes;
using BankAccounts;
using BankAccounts1;
using BankAccounts2;
using BankTransactions;
using BuildingCollections;
using Buildings;
using Buildings1;
using Buildings2;
using Calculators;
using DeveloperInfoAttributes;
using DeveloperInfoAttributes1;
using RationalNumbers;
using System.Reflection;
class Program
{
    static void Main(string[] args)
    {
        //Задание 1 
        Console.WriteLine("Задание 1");
        Console.WriteLine("\n1. Создание счета с начальным балансом:");
        BankAccount account1 = new BankAccount(10000, AccountType.Savings);
        Console.WriteLine($"Номер счета: {account1.Number}");
        Console.WriteLine($"Тип счета: {account1.Type}");

        Console.WriteLine("\n2. Установка держателя счета:");
        account1.AccountHolder = "Иванов Иван Иванович";
        Console.WriteLine($"Держатель: {account1.AccountHolder}");

        Console.WriteLine("\n3. Операции со счетом:");
        account1.DisplayInfo();
        account1.Deposit(5000);
        account1.Withdraw(3000);

        Console.WriteLine("\n4. Перевод между счетами:");
        BankAccount account2 = new BankAccount(5000, AccountType.Current);
        account2.AccountHolder = "Петрова Мария";
        account1.TransferMoney(account2, 2000);

        Console.WriteLine("\nБалансы после перевода:");
        Console.WriteLine($"Счет {account1.Number}: {account1.Balance}");
        Console.WriteLine($"Счет {account2.Number}: {account2.Balance}");

        Console.WriteLine("\n5. История транзакций счета 1:");
        account1.DisplayTransactionHistory();

        Console.WriteLine("\n6. Проверка свойств BankTransaction:");
        BankTransaction testTransaction = new BankTransaction(1000);
        Console.WriteLine($"Дата: {testTransaction.TransactionDate}");
        Console.WriteLine($"Сумма: {testTransaction.Amount}");
        Console.WriteLine($"Тип: {testTransaction.TransactionType}");

        //Задание 2
        Console.WriteLine("Задание 2");
        BankAccount1 account3 = new BankAccount1(10000, AccountType.Savings);
        account3.AccountHolder = "Иванов Иван Иванович";

        Console.WriteLine("\n1. Выполняем операции со счетом:");
        account3.Deposit(5000);
        account3.Withdraw(3000);
        account3.Deposit(2000);
        account3.Withdraw(1000);

        Console.WriteLine("\n2. Тестирование индексатора:");
        try
        {
            Console.WriteLine("Первая транзакция (индекс 0):");
            BankTransaction firstTransaction = account3[0];
            firstTransaction.DisplayInfo();

            Console.WriteLine("\nВторая транзакция (индекс 1):");
            BankTransaction secondTransaction = account3[1];
            secondTransaction.DisplayInfo();

            Console.WriteLine("\nТретья транзакция (индекс 2):");
            BankTransaction thirdTransaction = account3[2];
            thirdTransaction.DisplayInfo();

            Console.WriteLine("\nПоследняя транзакция:");
            BankTransaction lastTransaction = account3[4];
            lastTransaction.DisplayInfo();

            Console.WriteLine("\nПопытка получить транзакцию с индексом 10:");
            BankTransaction invalidTransaction = account3[10];
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        //Задание 3
        Console.WriteLine("Задание 3");
        try
        {
            Console.WriteLine("Тест 1: Создание здания");
            Building building1 = new Building(50.5, 10, 100, 5);
            building1.PrintInfo();

            Console.WriteLine("\nТест 2: Использование свойств для получения значений");
            Console.WriteLine($"ID здания: {building1.Id}");
            Console.WriteLine($"Высота здания: {building1.Height}m");
            Console.WriteLine($"Этажей: {building1.FloorsCount}");
            Console.WriteLine($"Квартир: {building1.ApartmentsCount}");
            Console.WriteLine($"Подъездов: {building1.EntrancesCount}");

            Console.WriteLine("\nТест 3: Изменение значений через свойства");
            building1.Height = 55.0;
            building1.FloorsCount = 11;
            building1.ApartmentsCount = 110;
            building1.EntrancesCount = 5;

            Console.WriteLine("После изменений:");
            Console.WriteLine($"Высота здания: {building1.Height}m");
            Console.WriteLine($"Средняя высота этажа: {building1.FloorHeight()}m");

            Console.WriteLine("\nТест 4: Проверка валидации");
            try
            {
                building1.Height = -10.0;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка при установке высоты: {ex.Message}");
            }

            try
            {
                building1.FloorsCount = 0;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка при установке этажей: {ex.Message}");
            }

            try
            {
                building1.ApartmentsCount = -5;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка при установке квартир: {ex.Message}");
            }

            Console.WriteLine("\nТест 5: Проверка уникальности ID");
            Building building2 = new Building(30.0, 5, 50, 2);
            Building building3 = new Building(40.0, 8, 80, 4);

            Console.WriteLine($"ID первого здания: {building1.Id}");
            Console.WriteLine($"ID второго здания: {building2.Id}");
            Console.WriteLine($"ID третьего здания: {building3.Id}");

            Console.WriteLine("\nТест 6: Расчетные методы");
            Console.WriteLine($"Высота этажа (building1): {building1.FloorHeight()}m");
            Console.WriteLine($"Квартир в подъезде (building1): {building1.ApartmentPerEntrance()}");
            Console.WriteLine($"Среднее квартир на этаже (building1): {building1.AverageAptPerFloor()}");

            Console.WriteLine($"\nВысота этажа (building2): {building2.FloorHeight()}m");
            Console.WriteLine($"Квартир в подъезде (building2): {building2.ApartmentPerEntrance()}");
            Console.WriteLine($"Среднее квартир на этаже (building2): {building2.AverageAptPerFloor()}");

            Console.WriteLine("\nТест 7: Полная информация о зданиях");
            Console.WriteLine("\nЗдание 1:");
            building1.PrintInfo();

            Console.WriteLine("\nЗдание 2:");
            building2.PrintInfo();

            Console.WriteLine("\nЗдание 3:");
            building3.PrintInfo();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла ошибка: {ex.Message}");
        }

        //Задание 4
        Console.WriteLine("Задание 4");
        try
        {
            BuildingCollection collection = new BuildingCollection();

            Console.WriteLine("Тест 1: Добавление зданий в коллекцию");
            collection.AddBuilding(new Building1(50.5, 10, 100, 5));
            collection.AddBuilding(new Building1(30.0, 5, 50, 2));
            collection.AddBuilding(new Building1(40.0, 8, 80, 4));
            collection.AddBuilding(new Building1(60.0, 12, 120, 6));
            Console.WriteLine($"Добавлено зданий: {collection.Count}");

            Console.WriteLine("\nТест 2: Использование индексатора для получения зданий");
            Console.WriteLine("Первое здание (индекс 0):");
            Building1 firstBuilding = collection[0];
            Console.WriteLine($"ID: {firstBuilding.Id}, Высота: {firstBuilding.Height}m");

            Console.WriteLine("\nВторое здание (индекс 1):");
            Building1 secondBuilding = collection[1];
            Console.WriteLine($"ID: {secondBuilding.Id}, Этажей: {secondBuilding.FloorsCount}");

            Console.WriteLine("\nТест 3: Использование индексатора для изменения зданий");
            Console.WriteLine("Изменяем высоту третьего здания:");
            collection[2].Height = 45.0;
            Console.WriteLine($"Новая высота: {collection[2].Height}m");

            Console.WriteLine("\nТест 4: Перебор зданий через индексатор");
            for (int i = 0; i < collection.Count; i++)
            {
                Console.WriteLine($"Здание #{i + 1}: ID={collection[i].Id}, Высота={collection[i].Height}m");
            }

            Console.WriteLine("\nТест 5: Добавление здания через индексатор");
            collection[4] = new Building1(35.0, 7, 70, 3);
            Console.WriteLine($"Теперь зданий: {collection.Count}");
            Console.WriteLine($"Пятое здание: ID={collection[4].Id}");

            Console.WriteLine("\nТест 6: Удаление здания");
            collection.RemoveBuilding(1);
            Console.WriteLine($"После удаления зданий: {collection.Count}");

            Console.WriteLine("\nЗдания после удаления:");
            for (int i = 0; i < collection.Count; i++)
            {
                Console.WriteLine($"Индекс {i}: ID={collection[i].Id}");
            }

            Console.WriteLine("\nТест 7: Попытка доступа к несуществующему индексу");
            try
            {
                Building1 invalidBuilding = collection[10];
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nТест 8: Поиск здания по ID");
            long searchId = collection[0].Id;
            Building1 foundBuilding = collection.FindBuildingById(searchId);
            if (foundBuilding != null)
            {
                Console.WriteLine($"Найдено здание с ID {searchId}: Высота={foundBuilding.Height}m");
            }

            Console.WriteLine("\nТест 9: Расчетные методы коллекции");
            Console.WriteLine($"Общая высота всех зданий: {collection.GetTotalHeight()}m");
            Console.WriteLine($"Общее количество квартир: {collection.GetTotalApartments()}");

            Console.WriteLine("\nТест 10: Полная информация обо всех зданиях");
            collection.PrintAllBuildings();

            Console.WriteLine("\nТест 11: Попытка добавить более 10 зданий");
            while (collection.Count < 10)
            {
                collection.AddBuilding(new Building1(25.0, 4, 40, 2));
            }

            Console.WriteLine($"Зданий после заполнения: {collection.Count}");

            try
            {
                collection.AddBuilding(new Building1(20.0, 3, 30, 1));
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ошибка при добавлении 11-го здания: {ex.Message}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла ошибка: {ex.Message}");
        }

        //Задание 5
        Console.WriteLine("Задание 5");
        Console.WriteLine("1. Создание банковского счета и выполнение операций:");
        BankAccount2 account5 = new BankAccount2(10000, AccountType.Savings);
        account5.AccountHolder = "Иванов Иван Иванович";
        account5.Deposit(5000);
        account5.Withdraw(3000);
        account5.Deposit(2000);

        Console.WriteLine("\n2. Вызов DisplayInfo (всегда работает):");
        account5.DisplayInfo();

        Console.WriteLine("\n3. Вызов DumpToScreen (зависит от DEBUG_ACCOUNT):");
        account5.DumpToScreen();

        Console.WriteLine("\n4. Тестирование перевода:");
        BankAccount2 account25 = new BankAccount2(5000, AccountType.Current);
        account25.AccountHolder = "Петрова Мария";
        account5.TransferMoney(account25, 2000);

        Console.WriteLine("\n5. Повторный вызов DumpToScreen после перевода:");
        account5.DumpToScreen();

        Console.WriteLine("\n6. Тестирование индексатора транзакций:");
        try
        {
            Console.WriteLine("Первая транзакция:");
            account5[0].DisplayInfo();

            Console.WriteLine("\nПоследняя транзакция:");
            int lastIndex = 0;
            for (int i = 0; ; i++)
            {
                try
                {
                    account5[i].DisplayInfo();
                    lastIndex = i;
                }
                catch (IndexOutOfRangeException)
                {
                    break;
                }
            }
            Console.WriteLine($"\nВсего транзакций: {lastIndex + 1}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine("\n7. Тестирование создания нескольких счетов:");
        BankAccount2[] accounts = new BankAccount2[3];
        accounts[0] = new BankAccount2(5000, AccountType.Current);
        accounts[0].AccountHolder = "Сидоров Алексей";

        accounts[1] = new BankAccount2(AccountType.Credit);
        accounts[1].AccountHolder = "Кузнецова Ольга";
        accounts[1].Deposit(10000);

        accounts[2] = new BankAccount2(15000, AccountType.Savings);
        accounts[2].AccountHolder = "Васильев Дмитрий";

        Console.WriteLine("\nИнформация о всех счетах:");
        foreach (var acc in accounts)
        {
            acc.DisplayInfo();
            acc.DumpToScreen();
            Console.WriteLine();
        }

        //Задание 6
        Console.WriteLine("Задание 6");
        Console.WriteLine("1. ИНФОРМАЦИЯ О РАЗРАБОТЧИКАХ КЛАССА RationalNumber:");
        Type rationalType = typeof(RationalNumber);
        object[] classAttributes = rationalType.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

        if (classAttributes.Length == 0)
        {
            Console.WriteLine("   Атрибуты DeveloperInfo не найдены на классе RationalNumber");
        }
        else
        {
            Console.WriteLine($"   Найдено {classAttributes.Length} атрибутов:");
            for (int i = 0; i < classAttributes.Length; i++)
            {
                DeveloperInfoAttribute attr = (DeveloperInfoAttribute)classAttributes[i];
                Console.WriteLine($"   {i + 1}. {attr}");
            }
        }

        Console.WriteLine("\n2. ПРОВЕРКА МНОГОКРАТНОГО ПРИМЕНЕНИЯ АТРИБУТА:");
        Console.WriteLine($"   Класс RationalNumber имеет {classAttributes.Length} атрибута DeveloperInfo");
        Console.WriteLine("   Это подтверждает возможность AllowMultiple = true");

        Console.WriteLine("\n3. ИНФОРМАЦИЯ О РАЗРАБОТЧИКАХ МЕТОДОВ КЛАССА Calculator:");
        Calculator calculator = new Calculator();
        Type calculatorType = calculator.GetType();
        MethodInfo[] methods = calculatorType.GetMethods(BindingFlags.Public | BindingFlags.Instance);

        foreach (MethodInfo method in methods)
        {
            if (method.DeclaringType == calculatorType)
            {
                object[] methodAttributes = method.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);
                if (methodAttributes.Length > 0)
                {
                    Console.WriteLine($"   Метод: {method.Name}");
                    foreach (DeveloperInfoAttribute attr in methodAttributes)
                    {
                        Console.WriteLine($"     • {attr}");
                    }
                }
            }
        }

        Console.WriteLine("\n4. ДЕМОНСТРАЦИЯ РАБОТЫ С RationalNumber:");
        try
        {
            RationalNumber r1 = new RationalNumber(1, 2);
            RationalNumber r2 = new RationalNumber(3, 4);

            Console.WriteLine($"   Созданы рациональные числа:");
            Console.WriteLine($"   r1 = {r1}");
            Console.WriteLine($"   r2 = {r2}");

            RationalNumber sum = calculator.Add(r1, r2);
            RationalNumber product = calculator.Multiply(r1, r2);

            Console.WriteLine($"\n   Результаты операций:");
            Console.WriteLine($"   r1 + r2 = {sum}");
            Console.WriteLine($"   r1 * r2 = {product}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   Ошибка: {ex.Message}");
        }

        // Задание 7
        Console.WriteLine("Задание 7");
        Console.WriteLine("1. Проверка атрибута на классе Building2:");
        Type buildingType = typeof(Building2);
        bool hasAttribute = Attribute.IsDefined(buildingType, typeof(DeveloperInfoAttribute1));
        Console.WriteLine($"Атрибут применен: {hasAttribute}");

        if (hasAttribute)
        {
            DeveloperInfoAttribute1 attr = (DeveloperInfoAttribute1)
                Attribute.GetCustomAttribute(buildingType, typeof(DeveloperInfoAttribute1));

            Console.WriteLine($"Информация из атрибута:");
            Console.WriteLine($"  {attr}");
            Console.WriteLine($"  Имя разработчика: {attr.DeveloperName}");
            Console.WriteLine($"  Организация: {attr.Organization}");
        }

        Console.WriteLine("\n2. Проверка работы класса Building2:");
        try
        {
            Building2 building = new Building2(50.5, 10, 100, 5);
            building.PrintInfo();
            Console.WriteLine($"ID здания: {building.Id}");

            building.Height = 55.0;
            building.FloorsCount = 11;
            Console.WriteLine($"После изменений: Высота={building.Height}, Этажей={building.FloorsCount}");

            Building2 building2 = new Building2(30.0, 5, 50, 2);
            Console.WriteLine($"Второе здание ID: {building2.Id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine("\n3. Проверка валидации свойств:");
        try
        {
            Building2 testBuilding = new Building2(40.0, 8, 80, 4);
            testBuilding.Height = -10.0;
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Валидация высоты работает");
        }

        try
        {
            Building2 testBuilding = new Building2(40.0, 8, 80, 4);
            testBuilding.FloorsCount = 0;
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Валидация этажей работает");
        }
    }
}
