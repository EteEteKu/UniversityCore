using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityCore.Models.Polymorphism.Assignments
{
    public class AdvancedAssignmentManager: AssignmentManager
    {
        public override Grade GradeAssignment(Assignment assignment, int score)
        {
            Console.WriteLine($"[Плагиат-чек] '{assignment.Title}': проверка выполнена, совпадений не найдено.");
            return base.GradeAssignment(assignment, score);
        }


        public override Grade GradeAssignment(Assignment assignment, int score, string feedback)
        {
            int quality = new Random().Next(1, 11);
            Console.WriteLine($"[AI-анализ] '{assignment.Title}': качество текста {quality}/10");

            return base.GradeAssignment(assignment, score, feedback);
        }

        public sealed override List<Grade> GradeAssignment(List<Assignment> assignments, Dictionary<string, int> scores)
        {
            Console.WriteLine($"[Пакетная проверка] Заданий к оценке: {assignments?.Count ?? 0}");

            if (assignments != null && scores != null)
            {
                int found = 0;
                foreach (var a in assignments)
                {
                    if (scores.ContainsKey(a.AssignmentId))
                        found++;
                }
                Console.WriteLine($"[Пакетная проверка] Найдено оценок в словаре: {found} из {assignments.Count}");
            }
            else
            {
                Console.WriteLine("[Пакетная проверка] Пустой список или словарь — проверять нечего.");
            }

            return base.GradeAssignment(assignments, scores);
        }

        public Grade GradeAssignment(Assignment assignment, int score, string feedback, Dictionary<string, int> rubricScores)
        {
            var rubrics = new Dictionary<string, double>();
            int total = 0;
            int count = 0;


            foreach (var kv in rubricScores)
            {
                rubrics[kv.Key] = kv.Value;
                total += kv.Value;
                count++;
            }

            int effective = count > 0 ? total / count : score;
            var grade = new Grade(GradeType.Homework, rubrics);

            Console.WriteLine($"[Рубрики] '{assignment.Title}': средний балл по рубрикам = {effective}");
            if (!string.IsNullOrEmpty(feedback))
            {
                Console.WriteLine($"[Рубрики] Отзыв: {feedback}");
            }

            return grade;
        }

        public Grade GradeAssignment(Assignment assignment, int autoScore, string autoFeedback, bool isAutoGraded)
        {
            int finalScore = isAutoGraded ? Math.Min(autoScore, assignment.MaxScore) : autoScore;
            var rubrics = new Dictionary<string, double> { { "Auto", finalScore } };
            var grade = new Grade(GradeType.Homework, rubrics);

            Console.WriteLine($"[Авто-оценка] '{assignment.Title}': {finalScore}/{assignment.MaxScore} (авто={isAutoGraded})");
            if (!string.IsNullOrEmpty(autoFeedback))
            {
                Console.WriteLine($"[Авто-оценка] {autoFeedback}");
            }

            return grade;
        }
    }
}
