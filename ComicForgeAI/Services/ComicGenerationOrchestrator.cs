using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using ComicForgeAI.Models;
using ComicForgeAI.Services.AI;

namespace ComicForgeAI.Services
{
    public class ComicGenerationOrchestrator
    {
        private readonly PromptFileService _prompts = new PromptFileService();
        private readonly ContextBuilderService _context = new ContextBuilderService();
        private readonly JsonParsingService _json = new JsonParsingService();
        private readonly LogService _log;
        public ComicGenerationOrchestrator(LogService log) { _log = log; }
        public async Task<ComicGenerationResult> GenerateAndReviewAsync(ComicProject project, AppSettings settings, IAiTextProvider generator, IAiTextProvider reviewer, CancellationToken cancellationToken)
        {
            if (project == null) throw new InvalidOperationException("Nenhum projeto aberto.");
            if (string.IsNullOrWhiteSpace(project.OriginalText)) throw new InvalidOperationException("Informe o texto original.");
            var generatorPrompt = _prompts.LoadPrompt(settings.GeneratorPromptPath);
            var reviewerPrompt = settings.VerifyResponse ? _prompts.LoadPrompt(settings.ReviewerPromptPath) : "";
            var result = new ComicGenerationResult();
            string lastGenerated = "";
            var totalTimer = Stopwatch.StartNew();
            for (var i = 1; i <= settings.MaxReviewIterations; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var iterationTimer = Stopwatch.StartNew();
                _log.Info("Iniciando iteração " + i);
                var userPrompt = project.OriginalText + "\r\n\r\n" + _context.BuildGeneratorContext(project, project.ReviewIterations);
                if (settings.UseUserDefinedPageCount && settings.DefaultPageCount > 0) userPrompt += "\r\nQuantidade de páginas desejada: " + settings.DefaultPageCount;
                userPrompt += "\r\n\r\nRetorne preferencialmente em JSON válido. Inclua título, sinopse, bíblia de personagens, páginas, quadros, falas, narração e prompts de imagem. Cada quadro deve ter descrição visual suficiente para renderização. Mantenha consistência de personagens, roupas, cenário e continuidade.";
                _log.Info("Prompt enviado ao gerador na iteração " + i + ":\r\n" + userPrompt);
                var generatorTimer = Stopwatch.StartNew();
                var gen = await generator.GenerateTextAsync(new AiTextRequest { SystemPrompt = generatorPrompt, UserPrompt = userPrompt }, cancellationToken);
                generatorTimer.Stop();
                _log.Info("Tempo da etapa gerador na iteração " + i + ": " + FormatElapsed(generatorTimer.Elapsed));
                if (!gen.Success) throw new InvalidOperationException(gen.ErrorMessage);
                lastGenerated = gen.Text;
                _log.Info("Resposta do gerador na iteração " + i + ":\r\n" + lastGenerated);
                if (!settings.VerifyResponse)
                {
                    iterationTimer.Stop();
                    totalTimer.Stop();
                    _log.Info("Verificação de resposta desativada. Aprovando primeira geração automaticamente.");
                    project.FinalAdaptedStory = lastGenerated; await ApplyGeneratedStoryOrStructureAsync(project, lastGenerated, generatorPrompt, generator, cancellationToken);
                    LogProjectExtractionSummary(project);
                    _log.Info("Tempo total da iteração " + i + ": " + FormatElapsed(iterationTimer.Elapsed));
                    _log.Info("Tempo total do processamento: " + FormatElapsed(totalTimer.Elapsed));
                    var autoIteration = new ReviewIteration { IterationNumber = i, GeneratorPrompt = userPrompt, GeneratorResponse = lastGenerated, ReviewerPrompt = "", ReviewerResponse = "Verificação desativada.", Feedback = "Aprovado automaticamente sem revisão.", Approved = true };
                    project.ReviewIterations.Add(autoIteration); result.Iterations.Add(autoIteration);
                    result.Success = true; result.Approved = true; result.FinalText = lastGenerated; return result;
                }
                var reviewUser = BuildReviewerPrompt(project, lastGenerated, settings, i);
                _log.Info("Prompt enviado ao verificador na iteração " + i + ":\r\n" + reviewUser);
                var reviewerTimer = Stopwatch.StartNew();
                var rev = await reviewer.GenerateTextAsync(new AiTextRequest { SystemPrompt = reviewerPrompt, UserPrompt = reviewUser }, cancellationToken);
                reviewerTimer.Stop();
                _log.Info("Tempo da etapa verificador na iteração " + i + ": " + FormatElapsed(reviewerTimer.Elapsed));
                if (!rev.Success) throw new InvalidOperationException(rev.ErrorMessage);
                _log.Info("Resposta do verificador na iteração " + i + ":\r\n" + rev.Text);
                _json.TryParseReviewerApproval(rev.Text, out var approved, out var feedback);
                var iteration = new ReviewIteration { IterationNumber = i, GeneratorPrompt = userPrompt, GeneratorResponse = lastGenerated, ReviewerPrompt = reviewUser, ReviewerResponse = rev.Text, Feedback = feedback, Approved = approved };
                project.ReviewIterations.Add(iteration); result.Iterations.Add(iteration);
                iterationTimer.Stop();
                _log.Info("Resultado da verificação na iteração " + i + ": aprovado=" + approved + "; feedback=" + feedback);
                _log.Info("Tempo total da iteração " + i + ": " + FormatElapsed(iterationTimer.Elapsed));
                if (approved)
                {
                    _log.Info("História aprovada. Extraindo personagens, páginas, quadros e prompts de imagem.");
                    project.FinalAdaptedStory = lastGenerated; await ApplyGeneratedStoryOrStructureAsync(project, lastGenerated, generatorPrompt, generator, cancellationToken);
                    LogProjectExtractionSummary(project);
                    var charactersApproved = await ValidateCharactersAsync(project, lastGenerated, reviewerPrompt, reviewer, cancellationToken, i);
                    if (!charactersApproved)
                    {
                        iteration.Approved = false;
                        iteration.Feedback = feedback + "\r\nValidação de personagens reprovada.";
                        continue;
                    }
                    totalTimer.Stop();
                    _log.Info("Tempo total do processamento: " + FormatElapsed(totalTimer.Elapsed));
                    result.Success = true; result.Approved = true; result.FinalText = lastGenerated; return result;
                }
            }
            totalTimer.Stop();
            _log.Info("Tempo total do processamento: " + FormatElapsed(totalTimer.Elapsed));
            _log.Info("Limite de iterações atingido. Extraindo personagens, páginas, quadros e prompts de imagem do último resultado para edição manual.");
            project.FinalAdaptedStory = lastGenerated; await ApplyGeneratedStoryOrStructureAsync(project, lastGenerated, generatorPrompt, generator, cancellationToken);
            LogProjectExtractionSummary(project);
            await ValidateCharactersAsync(project, lastGenerated, reviewerPrompt, reviewer, cancellationToken, settings.MaxReviewIterations);
            result.Success = true; result.Approved = false; result.FinalText = lastGenerated; result.ErrorMessage = "Limite de iterações atingido."; return result;
        }

        private string BuildReviewerPrompt(ComicProject project, string generatedText, AppSettings settings, int iterationNumber)
        {
            var reviewUser = BuildOriginalAndGeneratedText(project.OriginalText, generatedText);

            if (iterationNumber > 1)
            {
                reviewUser += "\r\n\r\nContexto das interações anteriores:\r\n" + _context.BuildReviewerContext(project, project.ReviewIterations);
            }

            reviewUser += "\r\n\r\nAvalie fidelidade à história original, continuidade, número correto de personagens, coerência de cenas, clareza dos prompts de imagem e estrutura de quadrinhos. Responda obrigatoriamente em JSON válido com approved, summary, issues e requiredChanges. Se estiver tudo adequado, retorne approved=true.";
            return reviewUser;
        }

        private string BuildCharacterReviewerPrompt(ComicProject project, string generatedText)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Valide exclusivamente a bíblia de personagens e o uso dos personagens na preparação da HQ.");
            sb.AppendLine();
            sb.AppendLine("Texto original:");
            sb.AppendLine(project.OriginalText);
            sb.AppendLine();
            sb.AppendLine("Preparação gerada:");
            sb.AppendLine(generatedText);
            sb.AppendLine();
            sb.AppendLine("Personagens extraídos:");
            if (project.Characters.Count == 0)
            {
                sb.AppendLine("(nenhum personagem extraído)");
            }
            else
            {
                foreach (var character in project.Characters)
                    sb.AppendLine("- " + character.Name + " | papel=" + character.Role + " | descrição=" + character.PhysicalDescription + " | roupas=" + character.Clothing);
            }
            sb.AppendLine();
            sb.AppendLine("Confira se todos os personagens relevantes do texto original foram incluídos, se não há personagens inventados, se os nomes estão corretos, se papéis/relações estão coerentes e se as descrições visuais são consistentes entre páginas e prompts.");
            sb.AppendLine("Responda obrigatoriamente em JSON válido com approved, summary, issues e requiredChanges. Se a bíblia e o uso dos personagens estiverem adequados, retorne approved=true.");
            return sb.ToString();
        }

        private async Task<bool> ValidateCharactersAsync(ComicProject project, string generatedText, string reviewerPrompt, IAiTextProvider reviewer, CancellationToken cancellationToken, int iterationNumber)
        {
            var characterValidationTimer = Stopwatch.StartNew();
            var characterReviewUser = BuildCharacterReviewerPrompt(project, generatedText);
            _log.Info("Prompt enviado ao verificador de personagens na iteração " + iterationNumber + ":\r\n" + characterReviewUser);
            var characterRev = await reviewer.GenerateTextAsync(new AiTextRequest { SystemPrompt = reviewerPrompt, UserPrompt = characterReviewUser }, cancellationToken);
            characterValidationTimer.Stop();
            _log.Info("Tempo da etapa validação de personagens na iteração " + iterationNumber + ": " + FormatElapsed(characterValidationTimer.Elapsed));
            if (!characterRev.Success) throw new InvalidOperationException(characterRev.ErrorMessage);
            _log.Info("Resposta do verificador de personagens na iteração " + iterationNumber + ":\r\n" + characterRev.Text);
            _json.TryParseReviewerApproval(characterRev.Text, out var charactersApproved, out var characterFeedback);
            _log.Info("Resultado da validação de personagens na iteração " + iterationNumber + ": aprovado=" + charactersApproved + "; feedback=" + characterFeedback);
            return charactersApproved;
        }

        private async Task ApplyGeneratedStoryOrStructureAsync(ComicProject project, string generatedText, string generatorPrompt, IAiTextProvider generator, CancellationToken cancellationToken)
        {
            if (_json.TryApplyStoryJsonToProject(project, generatedText))
                return;

            _log.Warn("Resultado gerado não contém JSON estruturado extraível. Solicitando estruturação em JSON para personagens, páginas e prompts.");
            var structureTimer = Stopwatch.StartNew();
            var structurePrompt = BuildStructurePrompt(generatedText);
            _log.Info("Prompt enviado ao estruturador JSON:\r\n" + structurePrompt);
            var structured = await generator.GenerateTextAsync(new AiTextRequest { SystemPrompt = generatorPrompt, UserPrompt = structurePrompt }, cancellationToken);
            structureTimer.Stop();
            _log.Info("Tempo da etapa estruturação JSON: " + FormatElapsed(structureTimer.Elapsed));
            if (!structured.Success) throw new InvalidOperationException(structured.ErrorMessage);

            _log.Info("Resposta do estruturador JSON:\r\n" + structured.Text);
            project.FinalAdaptedStory = structured.Text;
            if (!_json.TryApplyStoryJsonToProject(project, structured.Text))
                _log.Warn("Estruturador JSON também não retornou dados extraíveis. Personagens, páginas e prompts permaneceram vazios.");
        }

        private string BuildStructurePrompt(string generatedText)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Converta a preparação de HQ abaixo para JSON válido e estrito, sem markdown e sem texto fora do JSON.");
            sb.AppendLine("O JSON deve conter obrigatoriamente:");
            sb.AppendLine("- title");
            sb.AppendLine("- synopsis");
            sb.AppendLine("- characters: array com name, role, physicalDescription, clothing, visualStyle, colorPalette, personalityNotes, imagePrompt");
            sb.AppendLine("- pages: array com pageNumber e panels");
            sb.AppendLine("- cada panel deve conter panelNumber, sceneDescription, characters, dialogue, narration e imagePrompt");
            sb.AppendLine("Preserve todo o conteúdo já aprovado. Não revise a história; apenas estruture.");
            sb.AppendLine();
            sb.AppendLine("Preparação de HQ:");
            sb.AppendLine(generatedText);
            return sb.ToString();
        }

        private string BuildOriginalAndGeneratedText(string originalText, string generatedText)
        {
            return originalText + "\r\n==\r\n" + generatedText;
        }

        private static string FormatElapsed(TimeSpan elapsed)
        {
            if (elapsed.TotalHours >= 1) return elapsed.ToString(@"hh\:mm\:ss");
            return elapsed.ToString(@"mm\:ss");
        }

        private void LogProjectExtractionSummary(ComicProject project)
        {
            _log.Info("Personagens extraídos: " + project.Characters.Count);
            _log.Info("Páginas extraídas: " + project.Pages.Count);
            _log.Info("Prompts de imagem extraídos: " + project.ImagePrompts.Count);
        }
    }
}
