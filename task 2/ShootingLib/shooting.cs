namespace ShootingCompetitionLib
{
    public class Shooter
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TotalScore { get; set; }

        public Shooter(int id, string name, int totalScore)
        {
            Id = id;
            Name = name;
            TotalScore = totalScore;
        }
    }
}