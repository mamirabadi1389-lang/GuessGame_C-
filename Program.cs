using System.Drawing;
using System.Runtime.InteropServices;

namespace FinalProject
{

    internal class Program
    {
        static void ShowMenu()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("1.Show_Number");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("2.Start");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("3.exit");
        }

        static void Main(string[] args)
        {

            Console.WriteLine("\u001b[0;37m \u001b[0m\r\n\u001b[0;37m \u001b[0m\r\n\u001b[0;31m  \u001b[0;31;41m▀\u001b[0;33;41m▄▄▄▄▄▄▄\u001b[0;31;41m▀\u001b[0;37m     \u001b[0;31;41m▀\u001b[0;33;41m▄▄\u001b[0;33m▄\u001b[0;37m \u001b[0;33m▄\u001b[0;33;41m▄▄\u001b[0;31;41m▀\u001b[0;37m     \u001b[0;33m▄\u001b[0;33;43m▀▀\u001b[0;37;41m█▀▀█\u001b[0;33;43m▀\u001b[0;33;41m▄\u001b[0;33m▄\u001b[0;37m     \u001b[0;33m▄\u001b[0;33;43m▀▀\u001b[0;37;41m█▀▀█\u001b[0;33;43m▀\u001b[0;33;41m▄\u001b[0;33m▄\u001b[0;37m     \u001b[0;33m▄\u001b[0;33;43m▀▀\u001b[0;37;41m█▀▀█\u001b[0;33;43m▀\u001b[0;33;41m▄\u001b[0;33m▄\u001b[0;37m  \u001b[0m\r\n\u001b[0;31m \u001b[0;33m█\u001b[0;33;41m█▓█\u001b[0;31m█▀█\u001b[0;33;41m█▓█\u001b[0;33m█\u001b[0;37m   \u001b[0;33m█\u001b[0;33;41m█▓█\u001b[0;31m█\u001b[0;37m \u001b[0;33m█\u001b[0;33;41m█▓█\u001b[0;31m█\u001b[0;37m   \u001b[0;33m█\u001b[0;33;43m ░\u001b[0;37;41m▒\u001b[0;33m█\u001b[0;37m  \u001b[0;33;41m▒█▓█\u001b[0;31;41m░\u001b[0;37m   \u001b[0;33m█\u001b[0;33;43m ░\u001b[0;37;41m▒\u001b[0;33m█\u001b[0;37m  \u001b[0;33;41m▒█▓█\u001b[0;31;41m░\u001b[0;37m   \u001b[0;33m█\u001b[0;33;43m ░\u001b[0;37;41m▒\u001b[0;33m█\u001b[0;37m  \u001b[0;33;41m▒█▓█\u001b[0;31;41m░\u001b[0;37m \u001b[0m\r\n\u001b[0;31m█\u001b[0;33;41m▓▒▓ \u001b[0;37m   \u001b[0;33;41m ▓▒▓\u001b[0;31m█\u001b[0;37m \u001b[0;31m█\u001b[0;33;41m▓▒▓ \u001b[0;37m   \u001b[0;33;41m ▓▒▓\u001b[0;31m█\u001b[0;37m \u001b[0;31m█\u001b[0;33;43m▒░▒\u001b[0;37;41m░\u001b[0;37m   \u001b[0;33;41m░▓▀▀\u001b[0;31m▀\u001b[0;37m  \u001b[0;31m█\u001b[0;33;43m▒░▒\u001b[0;37;41m░░\u001b[0;37m  \u001b[0;31m▀\u001b[0;33;41m░▀▀\u001b[0;31m▀\u001b[0;37m  \u001b[0;31m█\u001b[0;33;43m▒░▒\u001b[0;37;41m░░\u001b[0;37m  \u001b[0;31m▀\u001b[0;33;41m░▀▀\u001b[0;31m▀\u001b[0;37m \u001b[0m\r\n\u001b[0;31m█\u001b[0;33;41m▒░▒\u001b[0;31m▓\u001b[0;37m   \u001b[0;31m▓\u001b[0;33;41m▒░▒\u001b[0;31m█\u001b[0;37m \u001b[0;31m█\u001b[0;33;41m▒░▒\u001b[0;31m▓\u001b[0;37m   \u001b[0;31m▓\u001b[0;33;41m▒░▒\u001b[0;31m█\u001b[0;37m \u001b[0;31m█\u001b[0;33;43m▒▓▒\u001b[0;31m█▀■▀▀▀\u001b[0;37m       \u001b[0;31m▀\u001b[0;90m▀▀▀▀▄▄▄▄\u001b[0;33m▄\u001b[0;37m     \u001b[0;31m▀\u001b[0;90m▀▀▀▀▄▄▄▄\u001b[0;33m▄\u001b[0;37m  \u001b[0m\r\n\u001b[0;31m█\u001b[0;33;41m░ ░\u001b[0;31m▓\u001b[0;37m   \u001b[0;31m▓\u001b[0;33;41m░ ░\u001b[0;31m█\u001b[0;37m \u001b[0;31m█\u001b[0;33;41m░ ░\u001b[0;31m▓\u001b[0;37m   \u001b[0;31m▓\u001b[0;33;41m░ ░\u001b[0;31m█\u001b[0;37m \u001b[0;31m█\u001b[0;33;43m▓█▓\u001b[0;31;41m░\u001b[0;37m    \u001b[0;33m▄▄■▄\u001b[0;37m   \u001b[0;33m▄▄\u001b[0;90m▄\u001b[0;31m▄▄\u001b[0;37m  \u001b[0;31m▐\u001b[0;31;41m░\u001b[0;33;43m▓█▓\u001b[0;31m█\u001b[0;37m  \u001b[0;33m▄▄\u001b[0;90m▄\u001b[0;31m▄▄\u001b[0;37m  \u001b[0;31m▐\u001b[0;31;41m░\u001b[0;33;43m▓█▓\u001b[0;31m█\u001b[0m\r\n\u001b[0;37m \u001b[0;31m█\u001b[0;31;41m \u001b[0;33;41m░▒ \u001b[0;31m▄\u001b[0;33;41m ▒░\u001b[0;31;41m \u001b[0;31m██\u001b[0;37m  \u001b[0;31m█\u001b[0;31;41m \u001b[0;33;41m░▒\u001b[0;31m▄\u001b[0;37m \u001b[0;31m▄\u001b[0;33;41m▒░\u001b[0;31;41m \u001b[0;31m█\u001b[0;37m   \u001b[0;31m█\u001b[0;31;41m \u001b[0;33;41m░\u001b[0;31;41m▒\u001b[0;31m▄\u001b[0;37m \u001b[0;31m▄\u001b[0;33;41m▒░░▒\u001b[0;31;41m▓\u001b[0;31m▌\u001b[0;37m \u001b[0;31m▐\u001b[0;31;41m▓\u001b[0;33;41m▒░░▒\u001b[0;31m▄\u001b[0;37m \u001b[0;31m▄\u001b[0;31;41m▒\u001b[0;33;41m░\u001b[0;31;41m \u001b[0;31m█▀\u001b[0;37m \u001b[0;31m▐\u001b[0;31;41m▓\u001b[0;33;41m▒░░▒\u001b[0;31m▄\u001b[0;37m \u001b[0;31m▄\u001b[0;31;41m▒\u001b[0;33;41m░\u001b[0;31;41m \u001b[0;31m█▀\u001b[0m\r\n\u001b[0;37m  \u001b[0;31m▀\u001b[0;31;41m▄▄▄\u001b[0;31m■\u001b[0;31;41m▄■\u001b[0;33;41m░\u001b[0;31m█\u001b[0;33;41m░\u001b[0;31m█\u001b[0;37m   \u001b[0;31m▀\u001b[0;31;41m▄▄▄▄▄▄▄\u001b[0;31m▀\u001b[0;37m      \u001b[0;31m▀\u001b[0;31;41m▄▄▄▄\u001b[0;31m▀▀▀▀\u001b[0;37m     \u001b[0;31m▀▀▀▀\u001b[0;31;41m▄▄▄▄\u001b[0;31m▀\u001b[0;37m      \u001b[0;31m▀▀▀▀\u001b[0;31;41m▄▄▄▄\u001b[0;31m▀\u001b[0;37m   \u001b[0m\r\n\u001b[0;37m    \u001b[0;33m▄▄\u001b[0;37m  \u001b[0;31m█\u001b[0;33;41m▒\u001b[0;31m█\u001b[0;33;41m▒\u001b[0;31m█\u001b[0;37m                                                           \u001b[0m\r\n\u001b[0;37m  \u001b[0;33m▄\u001b[0;33;41m▄▀▀▄▄▄▓▄▀\u001b[0;31m█\u001b[0;37m                                                           \u001b[0m\r\n\u001b[0;37m   \u001b[0;31m▀\u001b[0;37m  \u001b[0;33m▀▀▀▀▀▀\u001b[0;37m                                                            \u001b[0m");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("____________________________________________________________________________");
            string Adad_asli = "2354";
            while (true)
            {
                ShowMenu();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("x_x enter your guess x_x -> ");
                string Choice = Console.ReadLine();
                if (Choice == "1")
                {
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                    Console.WriteLine("______________________");
                    Console.Write(" |=[]=--=[]=--=[]=Finaly Number --> ");
                    Console.WriteLine(Adad_asli);
                    Console.WriteLine("______________________");
                }
                if (Choice == "3")
                {
                    Console.WriteLine("exit ...");
                    break;
                }
                if (Choice == "2")
                {
                    int i = 10;
                    while (i > 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("Enter");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(" Your");
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write(" Guess -> ");
                        try
                        {
                            string UserInput = Console.ReadLine();
                            if (UserInput == Adad_asli)
                            {
                                Console.ForegroundColor = ConsoleColor.DarkGray;
                                Console.WriteLine("ok good");
                                break;
                            }
                            else
                            {
                                i--;
                                Console.WriteLine($"Eshtebah Vared kardid {i} talash digar");
                                if (i == 0)
                                {
                                    Console.WriteLine(@"tamom shod dadash gand zadi  ( ﾉ ﾟｰﾟ)ﾉ( ﾉ ﾟｰﾟ)ﾉ ");
                                    break;
                                }
                            }

                        }
                        catch (Exception)
                        {

                            Console.WriteLine("adad vared konid ");
                        }
                    }
                }
            }
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
