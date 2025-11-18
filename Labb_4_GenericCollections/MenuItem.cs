namespace Labb_4_GenericCollections
{
    public class MenuItem
    {
        // I denna klass använder vi auto-implemented properties
        //lagrar id namn och pris
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        //Constructor för menyobjekt
        public MenuItem(int id, string name, decimal price)
        {
            Id = id;
            Name = name;
            Price = price;
        }

        //override gör att det skrivs ut snyggt i konsollen
        public override string ToString()
        {
            return $"{Name} - {Price:C}";
        }
    }
}
