namespace FridayLesson1.Models
{
    public class Player
    {
        public int PlayerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Number { get; set; } 
        public int PositionId { get; set; }
        public Position? Position { get; set; }
    }
}
