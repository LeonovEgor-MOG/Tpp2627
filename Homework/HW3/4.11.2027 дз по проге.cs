using System;
using System.Collections.Generic;

namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            DeliveryService service = new DeliveryService(0);

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1. Нанять курьера");
                Console.WriteLine("2. Уволить курьера");
                Console.WriteLine("3. Создать заказ");
                Console.WriteLine("4. Назначить заказ курьеру");
                Console.WriteLine("5. Отправить курьера");
                Console.WriteLine("6. Завершить день");
                Console.WriteLine("7. Показать курьеров");
                Console.WriteLine("8. Показать заказы");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();

                if (choice == "0" || choice == null)
                {
                    break;
                }

                switch (choice)
                {
                    case "1":
                        Console.Write("Имя: ");
                        string name = Console.ReadLine();
                        Console.Write("Грузоподъёмность (кг): ");
                        float maxWeight = float.Parse(Console.ReadLine());
                        Console.Write("Скорость (км/ч): ");
                        float speed = float.Parse(Console.ReadLine());
                        Console.Write("Зарплата за день: ");
                        float salary = float.Parse(Console.ReadLine()); 
                        service.HireCourier(name, maxWeight, speed, salary);
                        break;
                    case "2":
                        Console.Write("ID курьера: ");
                        int fireId = int.Parse(Console.ReadLine());
                        service.FireCourier(fireId);
                        break;
                    case "3":
                        Console.Write("ID клиента: ");
                        int clientId = int.Parse(Console.ReadLine());
                        Console.Write("Адрес: ");
                        string address = Console.ReadLine();
                        Console.Write("Расстояние (км): ");
                        float distance = float.Parse(Console.ReadLine());
                        Console.Write("Вес (кг): ");
                        float weight = float.Parse(Console.ReadLine());
                        Console.Write("Приоритет (1 — обычный, 2 — экспресс, 3 — срочный): ");
                        int priorityNum = int.Parse(Console.ReadLine());

                        service.CreateOrder(clientId, address, distance, weight, priorityNum);
                        break;
                    case "4":
                        Console.Write("ID заказа: ");
                        int orderId = int.Parse(Console.ReadLine());
                        Console.Write("ID курьера: ");
                        int assignCourierId = int.Parse(Console.ReadLine());
                        service.AssignOrder(orderId, assignCourierId);
                        break;
                    case "5":
                        Console.Write("ID курьера: ");
                        int sendCourierId = int.Parse(Console.ReadLine());
                        service.SendCourier(sendCourierId);
                        break;
                    case "6":
                        service.EndDay();
                        break;
                    case "7":
                        service.ShowCouriers();
                        break;
                    case "8":
                        service.ShowOrders();
                        break;
                    default:
                        Console.WriteLine("Нет такого пункта меню.");
                        break;
                }
            }
        }
    }
    enum OrderPriority
    {
        STANDARD = 1,
        EXPRESS = 2,
        URGENT = 3
    }
    enum OrderStatus
    {
        PENDING,
        ASSIGNED,
        IN_TRANSIT,
        DELIVERED
    }
    enum CourierStatus
    {
        AVAILABLE,
        BUSY,
        OFF_DUTY
    }

    class Courier
    {
        private int id;
        private string name;
        private float maxWeight;
        private float speed;
        private float salary;
        private CourierStatus status;
        private float remainingTime;
        public List<Order> assignedOrders = new List<Order>();

        public int Id { get { return id; } }
        public string Name { get { return name; } }
        public float MaxWeight { get { return maxWeight; } }
        public float Speed { get { return speed; } }
        public float Salary { get { return salary; } }
        public CourierStatus Status
        {
            get { return status; }
            set { status = value; }
        }

        public Courier(int id, string name, float maxWeight, float speed, float salary)
        {
            this.id = id;
            this.name = name;
            this.maxWeight = maxWeight;
            this.speed = speed;
            this.salary = salary;
            this.status = CourierStatus.AVAILABLE;
            this.remainingTime = 0;
        }

        public bool CanTakeOrder(Order order)
        {
            if (order == null || status != CourierStatus.AVAILABLE)
            {
                return false;
            }

            float currentWeight = order.Weight;
            foreach (Order item in assignedOrders)
            {
                currentWeight += item.Weight;
            }

            if (currentWeight <= maxWeight) return true;
            else return false;
        }

        public float Dispatch()
        {
            if (status != CourierStatus.AVAILABLE || assignedOrders.Count == 0)
            {
                return 0;
            }

            float totalDistance = 0;
            foreach (Order order in assignedOrders)
            {
                totalDistance += order.Distance;
                order.Status = OrderStatus.IN_TRANSIT;
            }

            remainingTime = totalDistance / speed;
            status = CourierStatus.BUSY;

            return remainingTime;
        }

        public void FinishDelivery()
        {
            if (status != CourierStatus.BUSY) return;

            foreach (Order order in assignedOrders)
            {
                order.Status = OrderStatus.DELIVERED;
            }

            assignedOrders.Clear();
            remainingTime = 0;
            status = CourierStatus.AVAILABLE;
        }

        public override string ToString()
        {
            return $"ID: {id}, Имя: {name}, Статус: {status}, Заказов: {assignedOrders.Count}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Courier other)
            {
                return this.id == other.id;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return id.GetHashCode();
        }
    }

    class Order
    {
        private int id;
        private int clientId;
        private string destination;
        private float distance;
        private float weight;
        private OrderPriority priority;
        private OrderStatus status;
        private float reward;
        public bool isPaid = false;

        public int Id { get { return id; } }
        public float Distance { get { return distance; } }
        public float Weight { get { return weight; } }
        public float Reward { get { return reward; } }
        public OrderStatus Status
        {
            get { return status; }
            set { status = value; }
        }

        public Order(int id, int clientId, string destination, float distance, float weight, OrderPriority priority)
        {
            this.id = id;
            this.clientId = clientId;
            this.destination = destination;
            this.distance = distance;
            this.weight = weight;
            this.priority = priority;
            this.status = OrderStatus.PENDING;
            CalculateReward(100);
        }

        public void CalculateReward(float baseRate)
        {
            reward = baseRate + (weight * 30 + distance * 15) * (int)priority;
        }

        public override string ToString()
        {
            return $"ID: {id}, Клиент: {clientId}, Адрес: {destination}, Вес: {weight} кг, Приоритет: {priority}, Статус: {status}, Стоимость: {reward}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Order other)
            {
                return this.id == other.id;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return id.GetHashCode();
        }
    }

    class DeliveryService
    {
        private float balance;
        private float profit;
        private int nextCourierId = 1;
        private int nextOrderId = 1;

        public List<Courier> couriers = new List<Courier>();
        public List<Order> orders = new List<Order>();

        public DeliveryService(float startBalance)
        {
            balance = startBalance;
            profit = 0;
        }

        public void HireCourier(string name, float maxWeight, float speed, float salary)
        {
            if (maxWeight <= 0 || speed <= 0 || salary < 0)
            {
                Console.WriteLine("Характеристики курьера НЕдопустимы.");
                return;
            }

            Courier newCourier = new Courier(nextCourierId, name, maxWeight, speed, salary);
            couriers.Add(newCourier);
            nextCourierId++;
            Console.WriteLine($"Курьер нанят. ID: {newCourier.Id}");
        }

        public void FireCourier(int courierId)
        {
            for (int i = 0; i < couriers.Count; i++)
            {
                if (couriers[i].Id == courierId)
                {
                    if (couriers[i].Status == CourierStatus.BUSY)
                    {
                        Console.WriteLine("Курьер сейчас в пути, уволить нельзя.");
                        return;
                    }

                    foreach (Order order in couriers[i].assignedOrders)
                    {
                        order.Status = OrderStatus.PENDING;
                    }

                    couriers.RemoveAt(i);
                    Console.WriteLine("Курьер уволен.");
                    return;
                }
            }

            Console.WriteLine("Курьер не найден.");
        }


           
