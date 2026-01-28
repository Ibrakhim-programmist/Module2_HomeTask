namespace LabWork
{  
    public class Logger
    {
        public void Log(string msg, string type)
        {
            Console.WriteLine(type.ToUpper() + ": " + msg);
        }
    }

    public class Config
    {
        public string connectionString =
            "Server=myServer;Database=myDb;User Id=myUser;Password=myPass;";
    }

    public class DatabaseService
    {
        Config cfg = new Config();

        public void Connect()
        {
            Console.WriteLine("Connecting to DB with: " + cfg.connectionString);
        }
    }

    public class LoggingService
    {
        Config cfg = new Config();

        public void Log(string message)
        {
            Console.WriteLine("Saving log to DB: " + message);
            Console.WriteLine("Using: " + cfg.connectionString);
        }
    }
    public class Numbers
    {
        public void Process(int[] arr)
        {
            if (arr == null) return;

            foreach (int n in arr)
            {
                if (n > 0)
                {
                    Console.WriteLine(n);
                }
            }
        }

        public int Divide(int a, int b)
        {
            if (b == 0)
            {
                Console.WriteLine("Cannot divide by zero");
                return 0;
            }

            return a / b;
        }
    }
    public class User
    {
        public string Name;
        public string Email;
        public string Address;
    }

    public class UserRepo
    {
        public void Save(User u)
        {
            Console.WriteLine("User saved: " + u.Name);
        }
    }

    public class EmailService
    {
        public void Send(User u)
        {
            Console.WriteLine("Email sent to: " + u.Email);
        }
    }

    public class FileReader
    {
        public string Read(string path)
        {
            return File.ReadAllText(path);
        }
    }

    public class ReportGenerator
    {
                  public void GeneratePdf()
        {
            Console.WriteLine("PDF generated");
        }
    }

    class Program
    {  
            static void Main(string[] args)
        {
                            Logger log = new Logger();
                            log.Log("Program started", "info");

                            DatabaseService db = new DatabaseService();
                            db.Connect();

            Numbers nums = new Numbers();
            nums.Process(new int[] { -2, 3, 5, 0 });

            Console.WriteLine("10 / 2 = " + nums.Divide(10, 2));

            User u = new User();
                u.Name = "Ibrahim";
                u.Email = "ibrahim@mail.com";
                u.Address = "Almaty";

                            UserRepo repo = new UserRepo();
                            repo.Save(u);

                            EmailService mail = new EmailService();
                            mail.Send(u);

                            ReportGenerator rep = new ReportGenerator();
                            rep.GeneratePdf();
        }
    }
}
