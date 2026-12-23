namespace AgentEval.Api.Models
{
    public class Agents
    {



        public int Id { get; set; }


        public string Name { get; set; } = string.Empty;


        public string Team { get; set; } = string.Empty;



        public bool IsActive { get; set; } = true;



      public List<Evaluation> Evaluation { get; set; } = new();







    }
}
