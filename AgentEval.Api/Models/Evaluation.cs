namespace AgentEval.Api.Models
{
    public class Evaluation
    {

        public int Id { get; set; }

        public int AgentId { get; set; }

        public Agents Agent { get; set; } = null!;


        public int Month { get; set; }

        public int Year { get; set; }

        public decimal QualityScore { get; set; }


    }
}
