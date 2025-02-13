namespace Day_25_01
{
    internal class Program
    {
        static async Task Main(string[] args)
        {

            var source = new CancellationTokenSource();

            List<Task> list = new List<Task>();

            for (int i = 1; i <= 10; i++)
            {
                int taskId = i;

                list.Add(
                Task.Run(async () =>
                {
                    using (StreamWriter sw = new StreamWriter(taskId + ".txt", true))
                    {
                        while (true)
                        {
                            source.Token.ThrowIfCancellationRequested();
                            sw.WriteLine("Task" + taskId);
                            sw.Flush();
                            await Task.Delay(taskId * 100);
                        }
                    };
                }));
            }

            await Task.Run(() =>
            {
                string input = Console.ReadLine()!;
                while (input != "x")
                {
                    input = Console.ReadLine()!;
                }
                source.Cancel();
            });

            try
            {
                await Task.WhenAll(list);
            }
            catch (Exception)
            {
                Console.WriteLine();
            }

        }

    }
}
