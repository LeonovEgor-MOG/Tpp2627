using System;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace ConsoleApp
{
    class Program
    {
        static void Main()
        {
            DeliveryService service = new DeliveryService();
            int courierId = 1;
            int orderId = 1;


            while (true)
            {
                Console.WriteLine("\n1. Нанять курьера\n2. Уволить курьера\n3. Создать заказ");
                Console.WriteLine("4. Назначить заказ курьеру\n5. Завершить день");
                Console.WriteLine("6. Показать курьеров\n7. Показать заказы");
                Console.WriteLine("8. Повысить зарплату\n9. Изменить параметры курьера");
                Console.WriteLine("10. Показать статистику компании\n0. Выход");
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();
                if (choice == "0") return;


                try
                {
                    if (choice == "1")
                    {
                        Console.Write("Имя: ");
                        string name = Console.ReadLine();
                        Console.Write("Допустимый вес (кг): ");
                        decimal weight = decimal.Parse(Console.ReadLine());
                        Console.Write("Скорость (м/с): ");
                        decimal speed = decimal.Parse(Console.ReadLine());
                        Console.Write("Зарплата за день: ");
                        decimal salary = decimal.Parse(Console.ReadLine());
                        Courier courier = new Courier(courierId, name, weight, speed, salary);
                        service.couriers.Add(courier);
                        courierId++;
                        Console.WriteLine($"Курьер нанят. ID: {courier.courier_id}");
                    }
                    else if (choice == "3")


                    
                    
                    
                    {
                        foreach (KeyValuePair<string, decimal> city in service.database)
                            Console.WriteLine($"{city.Key}: {city.Value} м");
                        Console.Write("Название заказа: ");
                        string name = Console.ReadLine();
                        Console.Write("Город доставки: ");
                        string address = Console.ReadLine();
                        if (address == null || !service.database.ContainsKey(address))
                        {
                            Console.WriteLine("Такого города нет в базе");
                            continue;
                        }
                        Console.Write("Вес (кг): ");
                        decimal weight = decimal.Parse(Console.ReadLine());
                        Console.Write("Приоритет (LITE или EXTREME): ");
                        string priority = Console.ReadLine();
                        Order order = new Order(orderId, name, address, weight, priority);
                        service.orders.Add(order);
                        orderId++;
                        Console.WriteLine($"Заказ создан. ID: {order.order_id}");
                    }
                    else if (choice == "5") service.EndDay();
                    else if (choice == "6")
                    {
                        foreach (Courier courier in service.couriers) Console.WriteLine(courier);
                    }
                    else if (choice == "7") service.ShowOrders();
                    else if (choice == "10") service.ShowCompanyStatistics();
                    else if (choice == "2" || choice == "4" || choice == "8" || choice == "9")
                    {
                        Console.Write("ID курьера: ");
                        int id = int.Parse(Console.ReadLine());
                        Courier courier = null;
                        foreach (Courier item in service.couriers)
                            if (item.courier_id == id) courier = item;
                        if (courier == null)
                        {
                            Console.WriteLine("Курьер не найден");
                            continue;
                        }


                        if (choice == "2") service.FireCourier(courier);
                        else if (choice == "4")
                        {
                            Console.Write("ID заказа: ");
                            int idOrder = int.Parse(Console.ReadLine());
                            Order order = null;
                            foreach (Order item in service.orders)
                                if (item.order_id == idOrder) order = item;
                            if (order == null)
                            {
                                Console.WriteLine("Заказ не найден");
                                continue;
                            }
                            service.AssignCourier(courier, order);
                        }
                        else if (choice == "8")
                        {
                            Console.Write("Новая зарплата: ");
                            decimal salary = decimal.Parse(Console.ReadLine());
                            service.IncreaseSalary(courier, salary);
                        }
                        else if (choice == "9")
                        {
                            string name = courier.name;
                            decimal weight = courier.weight;
                            decimal speed = courier.speed;
                            Console.WriteLine("1. Имя\n2. Допустимый вес\n3. Скорость");
                            string parameter = Console.ReadLine();
                            Console.Write("Новое значение: ");
                            if (parameter == "1") name = Console.ReadLine();
                            else if (parameter == "2") weight = decimal.Parse(Console.ReadLine());
                            else if (parameter == "3") speed = decimal.Parse(Console.ReadLine());
                            else
                            {
                                Console.WriteLine("Такого параметра нет");
                                continue;
                            }
                            service.UpdateCourierParameters(courier, name, weight, speed);
                        }
                    }
                    else Console.WriteLine("Такого пункта меню нет");
                }
                catch (Exception error)
                {
                    Console.WriteLine($"Ошибка: {error.Message}");
                }
            }
        }
    }


    class Courier
    {
        public int courier_id;
        public string name;
        public decimal weight;
        public decimal speed;
        public string status = "AVAILABLE";
        public decimal salary;
        public decimal day_earned;
        public int completed_orders;
        public Order current_order;


        public Courier(int id, string name, decimal weight, decimal speed, decimal salary)
        {
            if (string.IsNullOrWhiteSpace(name) || weight <= 0 || speed <= 0 || salary < 0)
                throw new ArgumentException("Некорректные параметры курьера");


            courier_id = id;
            this.name = name;
            this.weight = weight;
            this.speed = speed;
            this.salary = salary;
        }


        public async Task StartDelivery(int time, decimal payment, Order order)
        {
            current_order = order;
            status = "BUSY";
            order.status = "IN_DELIVERY";


            await Task.Delay(time);


            lock (this)
            {
                if (current_order != order) return;


                day_earned += payment;
                completed_orders++;
                order.status = "DELIVERED";
                current_order = null;
                status = "AVAILABLE";
                Console.WriteLine($"Заказ {order.name} доставлен, курьер {name} свободен");
            }
        }


        public override string ToString()
        {
            return $"Курьер {courier_id}: {name}, статус: {status}, вес: {weight}, скорость: {speed}, зарплата: {salary}, заработано: {day_earned}";
        }
    }


    class Order
    {
        public int order_id;
        public string name;
        public string address;
        public string status = "WAITING";
        public decimal weight;
        public string priority;


        public Order(int id, string name, string address, decimal weight, string priority)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(address) || weight <= 0)
                throw new ArgumentException("Некорректные параметры заказа");
            if (priority != "LITE" && priority != "EXTREME")
                throw new ArgumentException("Такого приоритета нет");


            order_id = id;
            this.name = name;
            this.address = address;
            this.weight = weight;
            this.priority = priority;
        }


        public override string ToString()
        {
            return $"Заказ {order_id}: {name}, адрес: {address}, вес: {weight}, приоритет: {priority}, статус: {status}";
        }
    }






    class DeliveryService
    {
        public List<Courier> couriers = new List<Courier>();
        public List<Order> orders = new List<Order>();
        public decimal total_balance = 100000;
        public Dictionary<string, decimal> database = new Dictionary<string, decimal>()
        {
            { "Москва", 100 },
            { "Тула", 200 },
            { "Казань", 300 },
            { "Санкт-Петербург", 400 },
            { "Новосибирск", 500 },
            { "Екатеринбург", 600 },
            { "Нижний Новгород", 700 },
            { "Самара", 800 },
            { "Омск", 900 },
            { "Челябинск", 1000 }
        };


        public Task AssignCourier(Courier courier, Order order)
        {
            lock (courier)
            {
                if (!couriers.Contains(courier) || !orders.Contains(order))
                {
                    Console.WriteLine("Курьер или заказ не найден");
                    return Task.CompletedTask;
                }
                if (courier.status == "BUSY" || order.status != "WAITING" || order.weight > courier.weight)
                {
                    Console.WriteLine("Нельзя назначить курьера на этот заказ");
                    return Task.CompletedTask;
                }
                if (!database.ContainsKey(order.address))
                {
                    Console.WriteLine("Такого города нет в базе");
                    return Task.CompletedTask;
                }


                decimal payment = database[order.address] * 10 + order.weight * 50;
                if (order.priority == "EXTREME") payment *= 1.2m;
                payment = Math.Round(payment, 2);
                if (payment > decimal.MaxValue - courier.day_earned)
                {
                    Console.WriteLine("Слишком большой заработок: сначала завершите день");
                    return Task.CompletedTask;
                }
                int time = (int)(database[order.address] / courier.speed * 1000);
                Console.WriteLine($"Курьер {courier.name} отправился с заказом {order.name}, стоимость: {payment} руб.");
                return courier.StartDelivery(time, payment, order);
            }
        }


        public void EndDay()
        {
            decimal payment = 0;
            foreach (Courier courier in couriers)
            {
                lock (courier)
                {
                    if (courier.status == "BUSY")
                    {
                        Console.WriteLine("Сначала дождитесь завершения доставок");
                        return;
                    }
                    payment += courier.salary + courier.day_earned;
                }
            }
            if (payment > total_balance)
            {
                Console.WriteLine("Недостаточно денег для выплат");
                return;
            }


            foreach (Courier courier in couriers)
            {
                Console.WriteLine($"{courier.name} получил {courier.salary + courier.day_earned} руб.");
                courier.day_earned = 0;
            }
            total_balance -= payment;
            Console.WriteLine("День завершён, начался новый день");
        }


        public void FireCourier(Courier courier)
        {
            lock (courier)
            {
                if (!couriers.Contains(courier)) return;
                decimal payment = courier.salary + courier.day_earned;
                if (payment > total_balance)
                {
                    Console.WriteLine("Недостаточно денег для выплаты");
                    return;
                }


                if (courier.current_order != null)
                {
                    courier.current_order.status = "WAITING";
                    courier.current_order = null;
                }
                total_balance -= payment;
                courier.day_earned = 0;
                courier.status = "AVAILABLE";
                couriers.Remove(courier);
                Console.WriteLine($"Курьер {courier.name} уволен, выплачено {payment} руб.");
            }
        }


        public void IncreaseSalary(Courier courier, decimal salary)
        {
            if (couriers.Contains(courier) && salary > courier.salary)
            {
                courier.salary = salary;
                Console.WriteLine("Зарплата повышена");
            }
            else Console.WriteLine("Новая зарплата должна быть больше текущей");
        }


        public void UpdateCourierParameters(Courier courier, string name, decimal weight, decimal speed)
        {
            if (!couriers.Contains(courier) || courier.status == "BUSY" || courier.completed_orders == 0)
            {
                Console.WriteLine("Менять параметры можно после доставки, когда курьер свободен");
                return;
            }
            if (string.IsNullOrWhiteSpace(name) || weight <= 0 || speed <= 0)
            {
                Console.WriteLine("Некорректные параметры курьера");
                return;
            }
            courier.name = name;
            courier.weight = weight;
            courier.speed = speed;
            Console.WriteLine("Параметры изменены");
        }


        public void ShowOrders()
        {
            foreach (Order order in orders) Console.WriteLine(order);
        }


        public void ShowCompanyStatistics()
        {
            decimal salaries = 0;
            int active = 0;
            int delivered = 0;
            int waiting = 0;


            foreach (Courier courier in couriers) salaries += courier.salary;
            foreach (Order order in orders)
            {
                if (order.status == "IN_DELIVERY") active++;
                else if (order.status == "DELIVERED") delivered++;
                else waiting++;
            }


            Console.WriteLine($"Траты на зарплаты за день: {salaries} руб.");
            Console.WriteLine($"Баланс компании: {total_balance} руб.");
            Console.WriteLine($"Курьеров: {couriers.Count}");
            Console.WriteLine($"Заказов в пути: {active}, доставлено: {delivered}, ожидают: {waiting}");
        }
    }
}
