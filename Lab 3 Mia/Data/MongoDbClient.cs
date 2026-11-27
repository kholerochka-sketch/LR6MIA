using MongoDB.Driver;

namespace Lab_3_Mia.Data
{
    public class MongoDbClient
    {
        private static IMongoDatabase _db;
        private static MongoDbClient _instance;
        private static readonly object _lock = new();

        public static MongoDbClient Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        _instance ??= new MongoDbClient();
                    }
                }
                return _instance;
            }
        }

        private MongoDbClient()
        {
            var connectionString = "mongodb+srv://kholerochka_db_user:c1Ucc5YRpia5owGy@cluster0.e5ijkru.mongodb.net/";
            var client = new MongoClient(connectionString);
            _db = client.GetDatabase("Lab3Db");
        }

        public IMongoCollection<T> GetCollection<T>(string name) => _db.GetCollection<T>(name);
    }
}