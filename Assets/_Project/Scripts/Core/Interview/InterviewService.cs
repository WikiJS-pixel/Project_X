using System;
using System.Collections.Generic;

namespace MonstrInvest.Core
{
    /// <summary>
    /// Раунд собеседований: общий пул слотов, вопросы кандидатам, блокнот HR.
    /// Единственный, кто меняет InterviewRound. Экраны только читают Round и вызывают методы.
    /// </summary>
    public sealed class InterviewService
    {
        /// <summary>Сколько слотов в пуле даётся на каждого кандидата раунда (Р-4: общий пул).</summary>
        public const int SlotsPerCandidate = 2;

        private readonly IAnswerSource _answers;

        public InterviewService(IAnswerSource answers)
        {
            _answers = answers ?? throw new ArgumentNullException(nameof(answers));
        }

        /// <summary>Текущий раунд. null, пока раунд не начат.</summary>
        public InterviewRound Round { get; private set; }

        public event Action RoundStarted;

        /// <summary>Вопрос задан, запись уже в блокноте, слоты потрачены.</summary>
        public event Action<NoteEntry> QuestionAsked;

        public event Action<NoteEntry> MarkChanged;

        public void StartRound(string vacancyId, IReadOnlyList<string> candidateIds)
        {
            if (candidateIds == null || candidateIds.Count == 0)
            {
                throw new ArgumentException("В раунде должен быть хотя бы один кандидат.", nameof(candidateIds));
            }

            var unique = new HashSet<string>(candidateIds);

            if (unique.Count != candidateIds.Count)
            {
                throw new ArgumentException("Кандидаты в раунде не должны повторяться.", nameof(candidateIds));
            }

            int slotsTotal = SlotsPerCandidate * candidateIds.Count;

            Round = new InterviewRound
            {
                VacancyId = vacancyId,
                CandidateIds = new List<string>(candidateIds),
                SlotsTotal = slotsTotal,
                SlotsLeft = slotsTotal,
            };

            RoundStarted?.Invoke();
        }

        /// <summary>Можно ли задать вопрос. Ничего не меняет: годится для блокировки кнопок.</summary>
        public AskStatus CheckAsk(string candidateId, QuestionTypeDefinition questionType, bool candidateHasPreviousJob)
        {
            if (Round == null)
            {
                return AskStatus.NoRound;
            }

            if (!Round.CandidateIds.Contains(candidateId))
            {
                return AskStatus.UnknownCandidate;
            }

            if (questionType.RequiresPreviousJob && !candidateHasPreviousJob)
            {
                return AskStatus.NoPreviousJob;
            }

            // Один тип вопроса одному кандидату только раз: ответ всё равно был бы тем же.
            if (FindNote(candidateId, questionType.Id) != null)
            {
                return AskStatus.AlreadyAsked;
            }

            if (Round.SlotsLeft < questionType.SlotCost)
            {
                return AskStatus.NotEnoughSlots;
            }

            return AskStatus.Ok;
        }

        /// <summary>Задаёт вопрос. Если нельзя, ничего не меняет и возвращает причину.</summary>
        public AskStatus Ask(string candidateId, QuestionTypeDefinition questionType, bool candidateHasPreviousJob)
        {
            AskStatus status = CheckAsk(candidateId, questionType, candidateHasPreviousJob);

            if (status != AskStatus.Ok)
            {
                return status;
            }

            InterviewAnswer answer = _answers.GetAnswer(candidateId, questionType);

            var note = new NoteEntry
            {
                CandidateId = candidateId,
                QuestionTypeId = questionType.Id,
                TextKey = answer.TextKey,
                Reaction = answer.Reaction,
                PlayerMark = PlayerMark.None,
            };

            Round.SlotsLeft -= questionType.SlotCost;
            Round.Notes.Add(note);
            QuestionAsked?.Invoke(note);

            return AskStatus.Ok;
        }

        /// <summary>
        /// Тратит слоты не на вопрос, а на другое действие раунда: обратная связь при отказе
        /// стоит один непотраченный слот за кандидата (Р-34). Если слотов не хватает,
        /// ничего не меняет и возвращает false.
        /// </summary>
        public bool TrySpendSlots(int count)
        {
            if (count < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Тратить можно хотя бы один слот.");
            }

            if (Round == null)
            {
                throw new InvalidOperationException("Раунд не начат.");
            }

            if (Round.SlotsLeft < count)
            {
                return false;
            }

            Round.SlotsLeft -= count;
            return true;
        }

        /// <summary>Ставит флажок на запись блокнота. Повторная установка того же флажка ничего не меняет.</summary>
        public void SetMark(string candidateId, string questionTypeId, PlayerMark mark)
        {
            if (Round == null)
            {
                throw new InvalidOperationException("Раунд не начат.");
            }

            NoteEntry note = FindNote(candidateId, questionTypeId);

            if (note == null)
            {
                throw new InvalidOperationException($"Нет записи блокнота: кандидат {candidateId}, вопрос {questionTypeId}.");
            }

            if (note.PlayerMark == mark)
            {
                return;
            }

            note.PlayerMark = mark;
            MarkChanged?.Invoke(note);
        }

        private NoteEntry FindNote(string candidateId, string questionTypeId)
        {
            foreach (NoteEntry note in Round.Notes)
            {
                if (note.CandidateId == candidateId && note.QuestionTypeId == questionTypeId)
                {
                    return note;
                }
            }

            return null;
        }
    }
}