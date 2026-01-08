using System.Collections.Generic;

namespace ChessHistory
{
    public class ChessMaster
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public string Years { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Era { get; set; }
        public List<string> Achievements { get; set; }
        public int Rating { get; set; }

        public ChessMaster()
        {
            Achievements = new List<string>();
        }
    }
}