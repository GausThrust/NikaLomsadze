namespace Day_24
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    class Program
    {
        public class Order
        {
            public int OrderId { get; set; }
            public string OrderStatus { get; set; } = "Processing";
        }

        public static async Task<bool> ValidatePayment(int orderId)
        {
            int delay = new Random().Next(1000, 2000);
            await Task.Delay(delay);
            Console.WriteLine($"Order {orderId}: Payment validated.");
            return true;
        }

        public static async Task<bool> CheckInventory(int orderId)
        {
            int delay = new Random().Next(1500, 2500);
            await Task.Delay(delay);
            Console.WriteLine($"Order {orderId}: Inventory checked.");
            return true;
        }

        public static async Task<bool> PrepareShipment(int orderId)
        {
            int delay = new Random().Next(2000, 3000);
            await Task.Delay(delay);
            Console.WriteLine($"Order {orderId}: Shipment prepared.");
            return true;
        }

        public static async Task ProcessOrder(Order order)
        {
            try
            {
                Console.WriteLine($"Order {order.OrderId}: Processing started.");

                var paymentTask = ValidatePayment(order.OrderId);
                var inventoryTask = CheckInventory(order.OrderId);

                bool[] results = await Task.WhenAll(paymentTask, inventoryTask);

                if (results[0] && results[1])
                {
                    bool shipmentPrepared = await PrepareShipment(order.OrderId);
                    if (shipmentPrepared)
                    {
                        order.OrderStatus = "Shipped";
                        Console.WriteLine($"Order {order.OrderId}: Shipped.");
                    }
                }
                else
                {
                    order.OrderStatus = "Failed";
                    Console.WriteLine($"Order {order.OrderId}: Processing failed.");
                }
            }
            catch (Exception ex)
            {
                order.OrderStatus = "Failed";
                Console.WriteLine($"Order {order.OrderId}: Error occurred - {ex.Message}");
            }
        }

        public static async Task Main(string[] args)
        {
            List<Order> orders = new List<Order>
        {
            new Order { OrderId = 1 },
            new Order { OrderId = 2 },
            new Order { OrderId = 3 },
            new Order { OrderId = 4 },
            new Order { OrderId = 5 }
        };

            List<Task> orderTasks = new List<Task>();

            foreach (var order in orders)
            {
                orderTasks.Add(ProcessOrder(order));
            }

            await Task.WhenAll(orderTasks);

            Console.WriteLine("All orders processed.");
        }
    }

}
