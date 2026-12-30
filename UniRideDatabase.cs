using System;

namespace UniRide.Patterns
{
    public sealed class UniRideDatabase
    {
        private static UniRideDatabase _instance = null;
        private static readonly object _lock = new object();

        private UniRideDatabase()
        {
            Console.WriteLine("UniRide SQL Server connection initialized.");
        }

        public static UniRideDatabase GetInstance()
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new UniRideDatabase();
                }
                return _instance;
            }
        }

        public void ExecuteQuery(string query)
        {
            Console.WriteLine("Executing Query: " + query);
        }
    }

    class Program
    {
        static void Main()
        {
            UniRideDatabase db1 = UniRideDatabase.GetInstance();
            UniRideDatabase db2 = UniRideDatabase.GetInstance();

            db1.ExecuteQuery("SELECT * FROM Rides WHERE Status = 'Active'");
            Console.WriteLine("Same Singleton Instance? " + ReferenceEquals(db1, db2));
        }
    }
}