namespace Labb_4_GenericCollections
{
    public class Restaurant
    {
        //lista som inehåller alla menu items
        public List<MenuItem> menu = new List<MenuItem>();

        //en kö för att hantera ordrar i rätt ordning
        private Queue<Order> orderQueue = new Queue<Order>();
        
        //constructor med menyns standard rätter
        public Restaurant()
        {
            menu.Add(new MenuItem(1,"Cheeseburger With Fries", 99.0m));
            menu.Add(new MenuItem(2,"Pasta Carbonara", 120.0m));
            menu.Add(new MenuItem(3,"Fishsoup", 80.0m));
            menu.Add(new MenuItem(4,"Steak", 200.0m));
            menu.Add(new MenuItem(5,"Aglio Olio", 110.0m));
        }
       
        //metod för att lägga till nya rätter i menyn
        public void AddToMenu(MenuItem menuItem)
        {
            menu.Add(menuItem);
            Console.WriteLine($"Added {menuItem} to the menu.\n");
        }

        //skriver ut hela menyn i konsollen
        public void ShowMenu()
        {
            Console.WriteLine("Menu:\n");
            foreach(var item in menu)
            {
                Console.WriteLine(item);
                Console.WriteLine();
            }
        }

        //lägger till en ny order i sist kön
        public void CreateOrder(Order order)
        {
            orderQueue.Enqueue(order);
            Console.WriteLine($"Order {order.GetOrderId()} added to queue.\n");
        }

        //tar bort första order i kön (dequeue) för att hantera den
        public void HandleOrder()
        {
            if (orderQueue.Count > 0)
            {
                Order handledOrder = orderQueue.Dequeue();
                Console.WriteLine($"Handled order {handledOrder.GetOrderId()}\n");
            }
            else
            {
                Console.WriteLine("No orders to handle");
            }
        }

        //visar alla ordrar i kön
        public void ShowOrders()
        {
            Console.WriteLine("Orders in queue:\n");
            foreach(var order in orderQueue)
            {
                order.ShowOrder();
                Console.WriteLine();
            }
        }

        // visar nästa order i kön med peek
        public void ShowNextOrder()
        {
            if(orderQueue.Count > 0)
            {
                Console.WriteLine("Next order in queue:\n");
                orderQueue.Peek().ShowOrder();
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Queue is empty");
            }
        }

        //visar hur många ordrar i kön
        public void ShowOrderCount()
        {
            Console.WriteLine($"Number of orders in queue { orderQueue.Count}\n");
        }
    }
}

