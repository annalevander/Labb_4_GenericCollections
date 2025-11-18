namespace Labb_4_GenericCollections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //skapar resturangen
            Restaurant restaurant = new Restaurant();

            //lägger till nya items till menyn
            restaurant.AddToMenu(new MenuItem(6, "Margarita Pizza", 90.0m));
            restaurant.AddToMenu(new MenuItem(7, "Bolognese", 120.0m));
            restaurant.AddToMenu(new MenuItem(8, "Green Eggs And Ham", 1000.0m));
            restaurant.AddToMenu(new MenuItem(9, "Seafood Paella", 130.0m));

            //visar menyn
            restaurant.ShowMenu();

            //hämtar menylistan
            var menu = restaurant.menu;

            //skapar tre beställningar
            Order order1 = new Order(new List<MenuItem> { menu[0], menu[1] }, 1);
            Order order2 = new Order(new List<MenuItem> { menu[2], menu[3] }, 2);
            Order order3 = new Order(new List<MenuItem> { menu[1], menu[2] }, 3);

            //lägger till beställningarna i kön
            restaurant.CreateOrder(order1);
            restaurant.CreateOrder(order2);
            restaurant.CreateOrder(order3);

            //visar beställningarna i kön
            restaurant.ShowOrders();

            //visar hur många ordrar i kön
            restaurant.ShowOrderCount();

            //visar nästa order i kön
            restaurant.ShowNextOrder();

            //hanterar (tar bort) första ordern i kön
            restaurant.HandleOrder();

            //visar hur många ordrar som finns nu
            restaurant.ShowOrderCount();

            //lägget till en nny order
            Order order4 = new Order(new List<MenuItem> { menu[4], menu[2] }, 4);

            restaurant.CreateOrder(order4);

            restaurant.ShowOrderCount();

            //hanterar två beställningar
            restaurant.HandleOrder();
            restaurant.HandleOrder();

            restaurant.ShowOrderCount();

            //visar nästa order i kön
            restaurant.ShowNextOrder();

            //hanterar sista ordern
            restaurant.HandleOrder();

            restaurant.ShowOrderCount();
        }
    }
}
