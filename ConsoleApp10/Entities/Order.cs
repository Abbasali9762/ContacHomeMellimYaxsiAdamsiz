namespace ConsoleApp10.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;

        public int ProductId { get; set; }
        public virtual Product? Product { get; set; }
    }
}
