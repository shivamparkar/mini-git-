using System;
using Git.Repository;

class Program
{
    static void Main()
    {
        Repository repo = new Repository();

        Console.WriteLine("MiniGit Interactive Mode. Type 'exit' to quit.");

        while (true)
        {
            Console.Write("miniGit> ");
            string input = Console.ReadLine();
            if (input.ToLower() == "exit") break;

            string[] args = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (args.Length == 0) continue;

            string command = args[0].ToLower();
            switch (command)
            {
                case "init":
                    repo.Init();
                    break;
                case "add":
                    if (args.Length < 2) Console.WriteLine("Usage: add <file>");
                    else repo.Add(args[1]);
                    break;
                case "commit":
                    if (args.Length < 2) Console.WriteLine("Usage: commit <message>");
                    else
                    {
                        string message = string.Join(' ', args, 1, args.Length - 1);
                        repo.Commit(message);
                    }
                    break;
                default:
                    Console.WriteLine("Unknown command.");
                    break;
            }
        }
    }
}
