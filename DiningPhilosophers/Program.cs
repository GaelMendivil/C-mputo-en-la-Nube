using System;
using System.Threading;

namespace DiningPhilosophers
{
    public class Fork
    {
        private readonly object _lock = new object();
        public int Id { get; }

        public Fork(int id)
        {
            Id = id;
        }
        public object Lock => _lock;
    }

    public class Philosopher
    {
        public int Id { get; }
        private readonly Fork _leftFork;
        private readonly Fork _rightFork;
        private readonly Random _random = new Random();

        public Philosopher(int id, Fork leftFork, Fork rightFork)
        {
            Id = id;
            _leftFork = leftFork;
            _rightFork = rightFork;
        }

        public void Start()
        {
            for (int i = 0; i < 1; i++)
            {
                Think();
                Eat();
            }

        }

        private void Think()
        {
            Console.WriteLine($"Philosopher {Id} is thinking.");
            Thread.Sleep(_random.Next(1000, 3000));
        }

        private void Eat()
        {
            Fork first = (Id % 2 == 0) ? _leftFork : _rightFork;
            Fork second = (Id % 2 == 0) ? _rightFork : _leftFork;

            lock (first.Lock)
            {
                Console.WriteLine($"Philosopher {Id} picked up fork {first.Id}.");
                lock (second.Lock)
                {
                    Console.WriteLine($"Philosopher {Id} picked up fork {second.Id} and is eating.");
                    Thread.Sleep(_random.Next(1000, 3000));
                    Console.WriteLine($"Philosopher {Id} put down fork {second.Id}.");
                }
                Console.WriteLine($"Philosopher {Id} put down fork {first.Id}.");
            }
        }
    }

    public class MainApplication
    {
        private const int NumPhil = 5;

        public static void Main(string[] args)
        {
            Fork[] forks = new Fork[NumPhil];
            for (int i = 0; i < NumPhil; i++)
            {
                forks[i] = new Fork(i);
            }

            Philosopher[] philosophers = new Philosopher[NumPhil];
            Thread[] threads = new Thread[NumPhil];
            for (int i = 0; i < NumPhil; i++)
            {
                Fork leftFork = forks[i];
                Fork rightFork = forks[(i + 1) % NumPhil];

                philosophers[i] = new Philosopher(i, leftFork, rightFork);
                threads[i] = new Thread(philosophers[i].Start);

            }
            foreach (Thread t in threads)
            {
                t.Start();
            }
            foreach (Thread t in threads)
            {
                t.Join();
            }
            Console.WriteLine("Everyone finished eating.");


        }
    }
}