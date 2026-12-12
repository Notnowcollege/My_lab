namespace kn22_oop
{
    public class AppBase
    {

        public void StartApp()
        {
            while (true)
            {
                Console.WriteLine("\nМЕНЮ");
                Console.WriteLine("1. Реєстрація");
                Console.WriteLine("2. Вхід");

                Int32.TryParse(Console.ReadLine(), out int choice);
                if (choice == 1)
                {
                    User user = new User();

                    Console.Write("Введіть ваше ім'я: ");
                    user.Name = Console.ReadLine();

                    Console.Write("Введіть ваш емайл: ");
                    user.Email = Console.ReadLine();

                    Console.Write("Введіть ваш пароль: ");
                    user.Password = Console.ReadLine();

                    Register(user);
                }
                else if (choice == 2)
                {
                    Console.Write("Введіть ваш емайл: ");
                    string email = Console.ReadLine();

                    Console.Write("Введіть ваш пароль: ");
                    string password = Console.ReadLine();

                    Login(email, password);
                }
            }
        }
    }
}