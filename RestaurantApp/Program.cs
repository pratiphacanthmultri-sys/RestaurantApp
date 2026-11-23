using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Restaurant> restaurants = new List<Restaurant>
        {
           new Restaurant(1, "Quanjude Roast Duck", "Beijing Cuisine", 4.5),
         new Restaurant(2, "Donglaishun Hot Pot", "Hot Pot", 4.6),
         new Restaurant(3, "Din Tai Fung", "Taiwanese Cuisine", 4.7),
         new Restaurant(4, "Huguosi Snacks" ," Snacks ", 4.2),
         new Restaurant(4, "Haidilao Hot Pot" ," Hot Pot ", 4.5)
            };

            foreach (var item in restaurants)
            {
                Console.WriteLine($"{item.Name} Type {item.Type} -- {item.Rate}");


            }
            int totalRestaurants = restaurants.Count;
            double averageRate = restaurants.Average(r => r.Rate);






            //Rung
            void ShowSummary()
            {
                if (restaurants.Count == 0)
                { Console.WriteLine("ยังไม่มีข้อมูลร้านอาหาร");
                    return;
                }
                var highest = restaurants.OrderByDescending(r => r.Rate).First();
                var lowest = restaurants.OrderBy(r => r.Rate).First();

                Console.WriteLine("ร้านคะแนนสูงสุดๅ: " + highest.Name);
                Console.WriteLine("คะแนน: " + highest.Rate);

                Console.WriteLine("ร้านคะแนนตํ่าสุด: " + lowest.Name);
                Console.WriteLine("คะแนน: " + lowest.Rate);

            }
        }
        public class Restaurant
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Type { get; set; }
            public double Rate { get; set; }

            public Restaurant(int id, string name, string type, double rate)
            {
                this.Id = id;
                this.Name = name;
                this.Type = type;
                this.Rate = rate;


            }
        }
    }
}