namespace LINQTask
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public int Stock { get; set; }

        override public string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Price: {Price}, Category: {Category}, Stock: {Stock}";
        }
    }
}