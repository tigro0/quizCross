using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace quizCrossKRUSA.model
{
    public class Domanda
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("difficulty")]
        public string Difficulty { get; set; }

        [JsonPropertyName("category")]
        public string Category { get; set; }

        [JsonPropertyName("question")]
        public string Question { get; set; }

        [JsonPropertyName("correct_answer")]
        public string Correct_answer { get; set; }

        [JsonPropertyName("incorrect_answers")]
        public List<string> Incorrect_answers { get; set; }

        public List<string> GetRisposteMischiate()
        {
            Random rnd = new Random();
            List<string> finale = new List<string>();
            
            foreach(string s in Incorrect_answers) { finale.Add(s); }
            int posizioneCasuale = rnd.Next(finale.Count);

            string temp=finale[posizioneCasuale];
            finale[posizioneCasuale] = Correct_answer;
            finale.Add(temp);

            return finale;
        }

    }
}
