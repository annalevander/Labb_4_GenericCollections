namespace Labb_4_GenericCollections
{
    public class Order
    {
        // I denna klass använder vi i stället private fields
        static int orderIdCounter = 1;
        private int _orderId;
        private List<MenuItem> _orderItems;
        private int _tableNumber;

        //constructor som skapar en ny order och id
        public Order(List<MenuItem> orderItems, int tableNumber)
        {
            // Automatiskt skapande av id
            _orderId = orderIdCounter;
            orderIdCounter++;
            _orderItems = orderItems;
            _tableNumber = tableNumber;
        }

        //hämtar ID
        public int GetOrderId()
        {
            return _orderId;
        }

        //skriver ut ordern i konsollen och vilket bordsnummer som beställde
        public void ShowOrder()
        {
            Console.WriteLine($"Table {_tableNumber} ordered:");

            //skriver ut varje rätt i ordern
            foreach (var item in _orderItems)
            {
                Console.WriteLine($"- {item.Name}");
            }
        }
    }
}
