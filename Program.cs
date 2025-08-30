using System.Diagnostics;
using System.Threading.Channels;

class Program
{
    static void Main(string[] args)
    {
        List<string> blackList = new List<string>();
        while (true)
        {
            Console.WriteLine("Welcome to the Task Manager!");
            Console.WriteLine("1. Get List all Process");
            Console.WriteLine("2. Start process by Name");
            Console.WriteLine("3. kill process by Id");
            Console.WriteLine("4. Kill process by Name");
            Console.WriteLine("5. Add Black list");
            Console.WriteLine("6. Remove from Black list");
            Console.WriteLine("7. Exit");
            
            string choice = Console.ReadLine()!;

            switch (choice)
            {
                case "1":
                    var processes = Process.GetProcesses();

                    foreach (var proc in processes)
                    {
                        Console.WriteLine($"Process ID: {proc.Id} - Name: {proc.ProcessName}");
                    }
                    
                    break;
                 case "2":
                        Console.Write("Enter process name (e.g. calc, notepad): ");
                        string name = Console.ReadLine()!;

                        if (blackList.Contains(name.ToLower()))
                        {
                            Console.WriteLine($"Process '{name}' is in blacklist! Cannot start.");
                            break;
                        }

                        try
                        {
                            Process.Start(name);
                            Console.WriteLine($"Process '{name}' started.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                        
                        break;

                    case "3": 
                        Console.Write("Enter process Id: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            try
                            {
                                var proc = Process.GetProcessById(id);
                                proc.Kill();
                                Console.WriteLine($"Process {proc.ProcessName} (ID {proc.Id}) killed.");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error: " + ex.Message);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid Id.");
                        }
                        
                        break;

                    case "4": 
                        Console.Write("Enter process name: ");
                        string killName = Console.ReadLine()!;
                        var procs = Process.GetProcessesByName(killName);

                        if (procs.Length == 0)
                        {
                            Console.WriteLine("No process found.");
                            break;
                        }

                        foreach (var p in procs)
                        {
                            p.Kill();
                            Console.WriteLine($"Killed {p.ProcessName} (ID {p.Id})");
                        }
                        
                        break;

                    case "5":
                        Console.Write("Enter process name to blacklist: ");
                        string black = Console.ReadLine()!;
                        if (!blackList.Contains(black.ToLower()))
                        {
                            blackList.Add(black.ToLower());
                            Console.WriteLine($"'{black}' added to blacklist.");
                        }
                        else
                        {
                            Console.WriteLine("Already in blacklist.");
                        }
                        
                        break;

                    case "6": 
                        Console.Write("Enter process name to remove: ");
                        string remove = Console.ReadLine()!;
                        if (blackList.Contains(remove.ToLower()))
                        {
                            blackList.Remove(remove.ToLower());
                            Console.WriteLine($"'{remove}' removed from blacklist.");
                        }
                        else
                        {
                            Console.WriteLine("Not found in blacklist.");
                        }
                        
                        break;

                    case "7": 
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
            }
        }
    }
}