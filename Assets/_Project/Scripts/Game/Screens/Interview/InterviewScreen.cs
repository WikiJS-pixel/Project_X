using System;
using System.Collections.Generic;
using UnityEngine.UIElements;
using MonstrInvest.Core;

namespace MonstrInvest.Game
{
    /// <summary>
    /// Экран собеседования: вкладки кандидатов, кнопки типов вопросов, счётчик слотов,
    /// портрет с последним ответом и блокнот. Правил игры в нём нет: вопросы задаёт InterviewService.
    /// Всё нужное передаёт Bootstrap через Initialize до первого показа.
    /// </summary>
    public sealed class InterviewScreen : ScreenBase
    {
        private const string TitleLabelName = "TitleLabel";
        private const string CandidatesTitleLabelName = "CandidatesTitleLabel";
        private const string CandidateTabsName = "CandidateTabs";
        private const string SlotsCaptionLabelName = "SlotsCaptionLabel";
        private const string SlotsValueLabelName = "SlotsValueLabel";
        private const string PortraitName = "Portrait";
        private const string AnswerLabelName = "AnswerLabel";
        private const string AskTitleLabelName = "AskTitleLabel";
        private const string QuestionButtonsName = "QuestionButtons";
        private const string NotebookTitleLabelName = "NotebookTitleLabel";
        private const string NotebookEmptyLabelName = "NotebookEmptyLabel";
        private const string NotebookListName = "NotebookList";

        private const string TitleKey = "ui.interview.title";
        private const string CandidatesTitleKey = "ui.interview.candidates_title";
        private const string SlotsCaptionKey = "ui.interview.slots_left";
        private const string AskTitleKey = "ui.interview.ask_title";
        private const string NotebookTitleKey = "ui.interview.notebook_title";
        private const string NotebookEmptyKey = "ui.interview.notebook_empty";

        private const string ButtonClass = "button";
        private const string TabClass = "interview__tab";
        private const string TabSelectedClass = "interview__tab--selected";
        private const string QuestionClass = "interview__question";
        private const string QuestionCostClass = "interview__question-cost";
        private const string AnswerEmptyClass = "interview__answer--empty";
        private const string HiddenClass = "interview__hidden";
        private const string NoteClass = "interview__note";
        private const string NoteQuestionClass = "interview__note-question";
        private const string NoteAnswerClass = "interview__note-answer";
        private const string NoteMarksClass = "interview__note-marks";
        private const string MarkClass = "interview__mark";
        private const string MarkSelectedClass = "interview__mark--selected";
        private const string PortraitCalmClass = "interview__portrait--calm";
        private const string PortraitNervousClass = "interview__portrait--nervous";
        private const string PortraitPleasedClass = "interview__portrait--pleased";

        // Символы и числа, не переводимый текст.
        private const string CostPrefix = "×";
        private const string SlotsSeparator = " / ";
        private const string PlusSymbol = "+";
        private const string MinusSymbol = "−";
        private const string QuestionSymbol = "?";

        private readonly Dictionary<string, Button> _tabs = new Dictionary<string, Button>();
        private readonly Dictionary<QuestionTypeDefinition, Button> _questionButtons = new Dictionary<QuestionTypeDefinition, Button>();
        private readonly Dictionary<string, QuestionTypeDefinition> _questionTypesById = new Dictionary<string, QuestionTypeDefinition>();

        private InterviewService _interview;
        private IReadOnlyList<QuestionTypeDefinition> _questionTypes;
        private IReadOnlyList<StubCandidate> _candidates;
        private string _selectedCandidateId;

        private VisualElement _candidateTabs;
        private Label _slotsValueLabel;
        private VisualElement _portrait;
        private Label _answerLabel;
        private VisualElement _questionButtonsContainer;
        private Label _notebookEmptyLabel;
        private ScrollView _notebookList;

        /// <summary>Передаёт экрану раунд, типы вопросов и кандидатов. Вызывает Bootstrap.</summary>
        public void Initialize(
            InterviewService interview,
            IReadOnlyList<QuestionTypeDefinition> questionTypes,
            IReadOnlyList<StubCandidate> candidates)
        {
            _interview = interview;
            _questionTypes = questionTypes;
            _candidates = candidates;

            _questionTypesById.Clear();

            foreach (QuestionTypeDefinition questionType in questionTypes)
            {
                _questionTypesById.Add(questionType.Id, questionType);
            }
        }

        protected override void OnBind()
        {
            UiText.Bind(Require<Label>(TitleLabelName), TitleKey);
            UiText.Bind(Require<Label>(CandidatesTitleLabelName), CandidatesTitleKey);
            UiText.Bind(Require<Label>(SlotsCaptionLabelName), SlotsCaptionKey);
            UiText.Bind(Require<Label>(AskTitleLabelName), AskTitleKey);
            UiText.Bind(Require<Label>(NotebookTitleLabelName), NotebookTitleKey);

            _notebookEmptyLabel = Require<Label>(NotebookEmptyLabelName);
            UiText.Bind(_notebookEmptyLabel, NotebookEmptyKey);

            _candidateTabs = Require<VisualElement>(CandidateTabsName);
            _slotsValueLabel = Require<Label>(SlotsValueLabelName);
            _portrait = Require<VisualElement>(PortraitName);
            _answerLabel = Require<Label>(AnswerLabelName);
            _questionButtonsContainer = Require<VisualElement>(QuestionButtonsName);
            _notebookList = Require<ScrollView>(NotebookListName);
        }

        protected override void OnShown()
        {
            if (_interview == null)
            {
                throw new InvalidOperationException("InterviewScreen показан до Initialize: Bootstrap должен передать раунд и данные.");
            }

            BuildTabs();
            BuildQuestionButtons();

            _interview.QuestionAsked += OnQuestionAsked;
            _interview.MarkChanged += OnMarkChanged;

            if (_candidates.Count > 0)
            {
                SelectCandidate(_candidates[0].Id);
            }
        }

        protected override void OnHidden()
        {
            if (_interview != null)
            {
                _interview.QuestionAsked -= OnQuestionAsked;
                _interview.MarkChanged -= OnMarkChanged;
            }

            // Вместе с элементами уходят и обработчики кликов, которые мы вешали при создании.
            _candidateTabs.Clear();
            _questionButtonsContainer.Clear();
            _notebookList.Clear();
            _tabs.Clear();
            _questionButtons.Clear();
        }

        private void BuildTabs()
        {
            _candidateTabs.Clear();
            _tabs.Clear();

            foreach (StubCandidate candidate in _candidates)
            {
                string candidateId = candidate.Id;

                // TODO(F1): показывать имя кандидата (Candidate.NameKey), пока это временный Id.
                var tab = new Button { text = candidateId };
                tab.AddToClassList(ButtonClass);
                tab.AddToClassList(TabClass);
                tab.clicked += () => SelectCandidate(candidateId);

                _candidateTabs.Add(tab);
                _tabs.Add(candidateId, tab);
            }
        }

        private void BuildQuestionButtons()
        {
            _questionButtonsContainer.Clear();
            _questionButtons.Clear();

            foreach (QuestionTypeDefinition type in _questionTypes)
            {
                QuestionTypeDefinition questionType = type;

                var button = new Button();
                button.AddToClassList(ButtonClass);
                button.AddToClassList(QuestionClass);

                // Подписи внутри кнопки не должны перехватывать клики.
                var nameLabel = new Label { pickingMode = PickingMode.Ignore };
                UiText.Bind(nameLabel, questionType.NameKey);

                var costLabel = new Label(CostPrefix + questionType.SlotCost) { pickingMode = PickingMode.Ignore };
                costLabel.AddToClassList(QuestionCostClass);

                button.Add(nameLabel);
                button.Add(costLabel);
                button.clicked += () => OnQuestionClicked(questionType);

                _questionButtonsContainer.Add(button);
                _questionButtons.Add(questionType, button);
            }
        }

        private void SelectCandidate(string candidateId)
        {
            _selectedCandidateId = candidateId;

            foreach (KeyValuePair<string, Button> tab in _tabs)
            {
                tab.Value.EnableInClassList(TabSelectedClass, tab.Key == candidateId);
            }

            Refresh();
        }

        private void Refresh()
        {
            RefreshSlots();
            RefreshQuestionButtons();
            RefreshDialogue();
            RefreshNotebook();
        }

        private void RefreshSlots()
        {
            InterviewRound round = _interview.Round;
            _slotsValueLabel.text = round.SlotsLeft + SlotsSeparator + round.SlotsTotal;
        }

        // Кнопку блокирует InterviewService (CheckAsk): экран правил не знает.
        private void RefreshQuestionButtons()
        {
            StubCandidate candidate = FindCandidate(_selectedCandidateId);

            foreach (KeyValuePair<QuestionTypeDefinition, Button> pair in _questionButtons)
            {
                AskStatus status = _interview.CheckAsk(candidate.Id, pair.Key, candidate.HasPreviousJob);
                pair.Value.SetEnabled(status == AskStatus.Ok);
            }
        }

        // Портрет и поле ответа показывают последнюю запись выбранного кандидата.
        private void RefreshDialogue()
        {
            NoteEntry latest = FindLatestNote(_selectedCandidateId);

            _portrait.EnableInClassList(PortraitCalmClass, latest == null || latest.Reaction == Reaction.Calm);
            _portrait.EnableInClassList(PortraitNervousClass, latest != null && latest.Reaction == Reaction.Nervous);
            _portrait.EnableInClassList(PortraitPleasedClass, latest != null && latest.Reaction == Reaction.Pleased);

            _answerLabel.EnableInClassList(AnswerEmptyClass, latest == null);

            if (latest != null)
            {
                UiText.Bind(_answerLabel, UiText.AnswersTable, latest.TextKey);
            }
        }

        private void RefreshNotebook()
        {
            _notebookList.Clear();
            bool hasNotes = false;

            foreach (NoteEntry note in _interview.Round.Notes)
            {
                if (note.CandidateId != _selectedCandidateId)
                {
                    continue;
                }

                hasNotes = true;
                _notebookList.Add(BuildNoteRow(note));
            }

            _notebookEmptyLabel.EnableInClassList(HiddenClass, hasNotes);
        }

        private VisualElement BuildNoteRow(NoteEntry note)
        {
            var row = new VisualElement();
            row.AddToClassList(NoteClass);

            var questionLabel = new Label();
            questionLabel.AddToClassList(NoteQuestionClass);
            UiText.Bind(questionLabel, _questionTypesById[note.QuestionTypeId].NameKey);

            var answerLabel = new Label();
            answerLabel.AddToClassList(NoteAnswerClass);
            UiText.Bind(answerLabel, UiText.AnswersTable, note.TextKey);

            var marks = new VisualElement();
            marks.AddToClassList(NoteMarksClass);
            marks.Add(BuildMarkButton(note, PlayerMark.Plus, PlusSymbol));
            marks.Add(BuildMarkButton(note, PlayerMark.Minus, MinusSymbol));
            marks.Add(BuildMarkButton(note, PlayerMark.Question, QuestionSymbol));

            row.Add(questionLabel);
            row.Add(answerLabel);
            row.Add(marks);

            return row;
        }

        private Button BuildMarkButton(NoteEntry note, PlayerMark mark, string symbol)
        {
            var button = new Button { text = symbol };
            button.AddToClassList(ButtonClass);
            button.AddToClassList(MarkClass);
            button.EnableInClassList(MarkSelectedClass, note.PlayerMark == mark);

            // Повторный клик по выбранному флажку снимает его.
            button.clicked += () =>
            {
                PlayerMark newMark = note.PlayerMark == mark ? PlayerMark.None : mark;
                _interview.SetMark(note.CandidateId, note.QuestionTypeId, newMark);
            };

            return button;
        }

        private void OnQuestionClicked(QuestionTypeDefinition questionType)
        {
            StubCandidate candidate = FindCandidate(_selectedCandidateId);
            _interview.Ask(candidate.Id, questionType, candidate.HasPreviousJob);
        }

        private void OnQuestionAsked(NoteEntry note)
        {
            Refresh();
        }

        private void OnMarkChanged(NoteEntry note)
        {
            RefreshNotebook();
        }

        private StubCandidate FindCandidate(string candidateId)
        {
            foreach (StubCandidate candidate in _candidates)
            {
                if (candidate.Id == candidateId)
                {
                    return candidate;
                }
            }

            throw new InvalidOperationException($"Кандидата {candidateId} нет в списке экрана.");
        }

        private NoteEntry FindLatestNote(string candidateId)
        {
            List<NoteEntry> notes = _interview.Round.Notes;

            for (int i = notes.Count - 1; i >= 0; i--)
            {
                if (notes[i].CandidateId == candidateId)
                {
                    return notes[i];
                }
            }

            return null;
        }
    }
}
