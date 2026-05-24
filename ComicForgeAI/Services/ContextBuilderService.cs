using System.Collections.Generic;
using System.Linq;
using System.Text;
using ComicForgeAI.Models;

namespace ComicForgeAI.Services
{
    public class ContextBuilderService
    {
        public string BuildGeneratorContext(ComicProject project, List<ReviewIteration> iterations) => "Histórico resumido:\r\n" + SummarizePreviousIterations(iterations);
        public string BuildReviewerContext(ComicProject project, List<ReviewIteration> iterations) => "História original:\r\n" + project.OriginalText + "\r\n\r\nHistórico:\r\n" + SummarizePreviousIterations(iterations);
        public string SummarizePreviousIterations(List<ReviewIteration> iterations)
        {
            var sb = new StringBuilder();
            foreach (var i in iterations.Skip(System.Math.Max(0, iterations.Count - 5))) sb.AppendLine($"Iteração {i.IterationNumber}: aprovado={i.Approved}; feedback={i.Feedback}");
            return sb.ToString();
        }
    }
}
