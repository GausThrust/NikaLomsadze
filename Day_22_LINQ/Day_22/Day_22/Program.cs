namespace Day_22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string customersPath = "C:\\Users\\nikal\\OneDrive\\Desktop\\Customers.txt";
            string ordersPath = "C:\\Users\\nikal\\OneDrive\\Desktop\\Orders.txt";

            string[] customersLines = File.ReadAllLines(customersPath);
            string[] ordersLines = File.ReadAllLines(ordersPath);

            var customers = customersLines.Select(x =>
            {
                string[] info = x.Split('|');
                return new { CustomerID = int.Parse(info[0]), CustomerName = info[1] };
            });

            var orders = ordersLines.Select(x =>
            {
                string[] info = x.Split('|');
                return new { OrderID = int.Parse(info[0]), Date = info[1], Product = info[2], Price = decimal.Parse(info[3]), CustomerID = int.Parse(info[4]) };
            });

            //Task1
            Console.WriteLine("-----Task 1-----");

            var CustomerAndNumberOfOrders = customers.Select(customer =>
            {
                int count = orders.Count(order => order.CustomerID == customer.CustomerID);

                return new { customer.CustomerID, count };
            });

            foreach (var item in CustomerAndNumberOfOrders)
            {
                Console.WriteLine($"CustomerID - {item.CustomerID} => Order Count - {item.count}");
            }

            Console.WriteLine();
            

            //Task2
            Console.WriteLine("-----Task 2-----");

            var CustomerAndSumOfAmounts = customers.Select(customer =>
            {
                decimal SumOfAmounts = orders.Where(order => order.CustomerID == customer.CustomerID).Sum(order => order.Price);

                return new { customer.CustomerID, SumOfAmounts };
            });

            foreach (var item in CustomerAndSumOfAmounts)
            {
                Console.WriteLine($"CustomerID - {item.CustomerID} => SumOfAmounts - {item.SumOfAmounts}");
            }

            Console.WriteLine();
            

            //Task3
            Console.WriteLine("-----Task 3-----");

            var CustomerAndMinAmount = customers.Select(customer =>
            {
                decimal minAmount = orders.Where(order => order.CustomerID == customer.CustomerID).Min(order => order.Price);

                return new { customer.CustomerID, minAmount };
            });

            foreach (var item in CustomerAndMinAmount)
            {
                Console.WriteLine($"CustomerID - {item.CustomerID} => MinAmount - {item.minAmount}");
            }

            Console.WriteLine();
            

            //Task4
            Console.WriteLine("-----Task 4-----");

            var CustomerAndMin2Orders = CustomerAndNumberOfOrders.Where(item => item.count > 3);

            foreach (var item in CustomerAndMin2Orders)
            {
                Console.WriteLine($"CustomerID - {item.CustomerID} => Order Count - {item.count}");
            }

            Console.WriteLine();
            

            //Task5
            Console.WriteLine("-----Task 5-----");

            var CustomerAndAvgAmount = CustomerAndSumOfAmounts.Select(item =>
            {
                int count = CustomerAndNumberOfOrders.Single(customer => customer.CustomerID == item.CustomerID).count;
                decimal avgAmount = item.SumOfAmounts / count;
                return new { item.CustomerID, avgAmount };
            }).Where(item => item.avgAmount > (decimal)2.5);

            foreach (var item in CustomerAndAvgAmount)
            {
                Console.WriteLine($"CustomerID - {item.CustomerID} => Avg Amount - {item.avgAmount}");
            }

            Console.WriteLine();
            
        }
    }
}
