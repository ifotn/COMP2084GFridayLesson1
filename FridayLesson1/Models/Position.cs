namespace FridayLesson1.Models
{
    public class Position
    {
        public int PositionId {  get; set; }
        public string Name { get; set; }
        public List<Player>? Players { get; set; }

    }
}
