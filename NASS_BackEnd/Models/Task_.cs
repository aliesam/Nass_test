namespace NASS_BackEnd.Models
{
    public class Task_
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsComplete { get; set; }

        public Guid UserId { get; set; }

        
    }
}
