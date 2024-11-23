namespace Task4
{
    internal class Program
    {
        static void FileFinder(string path)
        {
            
            if (path.Equals("exit"))
            {
                Console.WriteLine("Program has finished working");
            }
            else 
            {
                if (!Directory.Exists(path))
                {
                    Console.WriteLine($"The Directory {path} does not exist!");
                }

                var files = Directory.GetFiles(path);

                foreach (var file in files)
                {
                    Console.WriteLine(file);
                }

                var dirs = Directory.GetDirectories(path);

                foreach (var dir in dirs)
                {
                    Console.WriteLine(dir);
                    FileFinder(dir);
                }
            }
        }
        static void Main(string[] args)
        {

            Console.WriteLine("To turn off program type \"exit\" otherwise enter the directory path");
            string UserInput = Console.ReadLine();

            FileFinder(UserInput);
        }
    }
}
