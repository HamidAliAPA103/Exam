namespace Adventure.Models
{
    public abstract class BaseEntity
    {
        public int ID { get; set; }
        public bool IsDelete { get; set; }
    }
}
