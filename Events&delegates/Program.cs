using System;
using System.Text;
using System.Threading;

namespace DelegatesDemo
{
    public delegate void Notifier(string message);

    class Program
    {
        
        public static event Notifier? OnNotify;

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            
            void NamedHandler(string message)
            {
                Console.WriteLine($"[Іменований метод] Повідомлення: {message}");
            }

            Notifier lambdaHandler = msg => Console.WriteLine($"[Лямбда] >>> {msg.ToUpper()}");

            int counter = 0;
            Notifier counterHandler = null!; 

            counterHandler = msg =>
            {
                counter++;
                Console.WriteLine($"[Лічильник #{counter}] {msg}");
                if (counter >= 5)
                {
                    Console.WriteLine("➡ Досягнуто 5 викликів — відписуюсь від події.\n");
                    OnNotify -= counterHandler;
                }
            };

            
            OnNotify += NamedHandler;
            OnNotify += lambdaHandler;
            OnNotify += counterHandler;

            
            for (int i = 1; i <= 8; i++)
            {
                TriggerEvent($"Подія #{i}");
                Thread.Sleep(500);
            }

            
            OnNotify -= lambdaHandler;

            Console.WriteLine("\nПісля відписки лямбди:");
            TriggerEvent("Фінальна подія.");
        }

        
        static void TriggerEvent(string msg)
        {
            OnNotify?.Invoke(msg);
        }
    }
}
