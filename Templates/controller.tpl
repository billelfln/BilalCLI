using System;
using Models;

namespace Controllers
{
    public class {{ControllerName}}
    {
        public void Index()
        {
            Console.WriteLine("Get all records");
        }

        public void Show(int id)
        {
            Console.WriteLine($"Get record {id}");
        }

        public void Create()
        {
            Console.WriteLine("Create record");
        }

        public void Update(int id)
        {
            Console.WriteLine($"Update record {id}");
        }

        public void Delete(int id)
        {
            Console.WriteLine($"Delete record {id}");
        }
    }
}