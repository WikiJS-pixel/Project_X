using System;
using System.Collections.Generic;
using UnityEngine;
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
        private const string ResumeHostName = "ResumeHost";

        private const string TitleKey = "ui.interview.title";
        private const string CandidatesTitleKey = "ui.interview.candidates_title";
        private const string SlotsCaptionKey = "ui.interview.slots_left";
        private const string AskTitleKey = "ui.interview.ask_title";
        private const string NotebookTitleKey = "ui.interview.notebook_title";
        private const string NotebookEmptyKey = "ui.interview.notebook_empty";

        private const string ReactionNervousKey = "ui.interview.reaction_nervous";
        private const string ReactionPleasedKey = "ui.interview.reaction_pleased";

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
        private const string NoteReactionClass = "interview__note-reaction";
        private const string NoteReactionNervousClass = "interview__note-reaction--nervous";
        private const string NoteReactionPleasedClass = "interview__note-reaction--pleased";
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

        [Tooltip("Разметка карточки резюме (UI/Components/ResumeCard.uxml).")]
        [SerializeField] private VisualTreeAsset _resumeCardLayout;

        private readonly Dictionary<string, Button> _tabs = new Dictionary<string, Button>();
        private readonly Dictionary<QuestionTypeDefinition, Button> _questionButtons = new Dictionary<QuestionTypeDefinition, Button>();
        private readonly Dictionary<string, QuestionTypeDefinition> _questionTypesById = new Dictionary<string, QuestionTypeDefinition>();

        private InterviewService _interview;
        private IReadOnlyList<QuestionTypeDefinition> _questionTypes;
        private IReadOnlyList<IInterviewCandidate> _candidates;
        private string _selectedCandidateId;

        private Label _titleLabel;
        private Label _candidatesTitleLabel;
        private VisualElement _candidateTabs;
        private Label _slotsCaptionLabel;
        private Label _slotsValueLabel;
        private VisualElement _portrait;
        private Label _answerLabel;
        private Label _askTitleLabel;
        private VisualElement _questionButtonsContainer;
        private Label _notebookTitleLabel;
        private Label _notebookEmptyLabel;
        private ScrollView _notebookList;
        private VisualElement _resumeHost;
        private ResumeCard _resumeCard;

        /// <summary>Передаёт экрану раунд, типы вопросов и кандидатов. Вызывает Bootstrap.</summary>
        public void Initialize(
            InterviewService interview,
            IReadOnlyList<QuestionTypeDefinition> questionTypes,
            IReadOnlyList<IInterviewCandidate> candidates)
        {
            _interview = interview ?? throw new ArgumentNullException(nameof(interview));
            _questionTypes = questionTypes ?? throw new ArgumentNullException(nameof(questionTypes));
            _candidates = candidates ?? throw new ArgumentNullException(nameof(candidates));

            _questionTypesById.Clear();

            foreach (QuestionTypeDefinition questionType in questionTypes)
            {
                _questionTypesById.Add(questionType.Id, questionType);
            }
        }

        protected override void OnBind()
        {
            _titleLabel = Require<Label>(TitleLabelName);
            _candidatesTitleLabel = Require<Label>(CandidatesTitleLabelName);
            _slotsCaptionLabel = Require<Label>(SlotsCaptionLabelName);
            _askTitleLabel = Require<Label>(AskTitleLabelName);
            _notebookTitleLabel = Require<Label>(NotebookTitleLabelName);
            _notebookEmptyLabel = Require<Label>(NotebookEmptyLabelName);

            _candidateTabs = Require<VisualElement>(CandidateTabsName);
            _slotsValueLabel = Require<Label>(SlotsValueLabelName);
            _portrait = Require<VisualElement>(PortraitName);
            _answerLabel = Require<Label>(AnswerLabelName);
            _questionButtonsContainer = Require<VisualElement>(QuestionButtonsName);
            _notebookList = Require<ScrollView>(NotebookListName);
            _resumeHost = Require<VisualElement>(ResumeHostName);
        }

        protected override void OnShown()
        {
            if (_interview == null)
            {
                throw new InvalidOperationException("InterviewScreen показан до Initialize: Bootstrap должен передать раунд и данные.");
            }

            if (_resumeCardLayout == null)
            {
                throw new InvalidOperationException("У InterviewScreen не задан Resume Card Layout (UI/Components/ResumeCard.uxml).");
            }

            BindStaticTexts();
            BuildResumeCard();
            BuildTabs();
            BuildQuestionButtons();

            _interview.RoundStarted += OnRoundStarted;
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
                _interview.RoundStarted -= OnRoundStarted;
                _interview.QuestionAsked -= OnQuestionAsked;
                _interview.MarkChanged -= OnMarkChanged;
            }

            _tabs.Clear();
            _questionButtons.Clear();

            ResumeCard resumeCard = _resumeCard;
            _resumeCard = null;

            // В Unity 6.6 при выгрузке сцены PanelRenderer освобождает элементы раньше OnDisable:
            // если panel == null, дерево уже разобрано и трогать элементы нельзя.
            if (_candidateTabs == null || _candidateTabs.panel == null)
            {
                return;
            }

            UnbindStaticTexts();
            UiText.Unbind(_answerLabel);

            resumeCard?.Unbind();
            _resumeHost.Clear();

            _candidateTabs.Clear();
            _questionButtonsContainer.Clear();
            _notebookList.Clear();
        }

        private void BindStaticTexts()
        {
            UiText.Bind(_titleLabel, TitleKey);
            UiText.Bind(_candidatesTitleLabel, CandidatesTitleKey);
            UiText.Bind(_slotsCaptionLabel, SlotsCaptionKey);
            UiText.Bind(_askTitleLabel, AskTitleKey);
            UiText.Bind(_notebookTitleLabel, NotebookTitleKey);
            UiText.Bind(_notebookEmptyLabel, NotebookEmptyKey);
        }

        private void UnbindStaticTexts()
        {
            UiText.Unbind(_titleLabel);
            UiText.Unbind(_candidatesTitleLabel);
            UiText.Unbind(_slotsCaptionLabel);
            UiText.Unbind(_askTitleLabel);
            UiText.Unbind(_notebookTitleLabel);
            UiText.Unbind(_notebookEmptyLabel);
        }

        // Карточка создаётся при каждом показе экрана: Unbind() снимает и подписи, поэтому переиспользовать её нельзя.
        private void BuildResumeCard()
        {
            _resumeHost.Clear();

            VisualElement cardRoot = _resumeCardLayout.Instantiate();
            _resumeHost.Add(cardRoot);
            _resumeCard = new ResumeCard(cardRoot);
        }

        private void ShowResume(IInterviewCandidate candidate)
        {
            _resumeCard.Show(candidate.Resume);
        }

        private void BuildTabs()
        {
            _candidateTabs.Clear();
            _tabs.Clear();

            foreach (IInterviewCandidate candidate in _candidates)
            {
                string candidateId = candidate.Id;
                var tab = new Button();
                tab.AddToClassList(ButtonClass);
                tab.AddToClassList(TabClass);

                if (!string.IsNullOrWhiteSpace(candidate.NameKey))
                {
                    UiText.Bind(tab, UiText.ContentTable, candidate.NameKey);
                }
                else
                {
                    tab.text = candidateId;
                }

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
            ShowResume(FindCandidate(candidateId));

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
            IInterviewCandidate candidate = FindCandidate(_selectedCandidateId);

            foreach (KeyValuePair<QuestionTypeDefinition, Button> pair in _questionButtons)
            {
                AskStatus status = _interview.CheckAsk(candidate.Id, pair.Key, candidate.HasPreviousJob);
                pair.Value.SetEnabled(status == AskStatus.Ok);
            }
        }

        // Портрет и поле ответа показывают последнюю запись выбранного кандидата.
        private void RefreshDialogue()
        {
            IInterviewCandidate candidate = FindCandidate(_selectedCandidateId);
            NoteEntry latest = FindLatestNote(_selectedCandidateId);

            _portrait.style.backgroundColor = candidate.PortraitPlaceholderColor;
            _portrait.EnableInClassList(PortraitCalmClass, latest == null || latest.Reaction == Reaction.Calm);
            _portrait.EnableInClassList(PortraitNervousClass, latest != null && latest.Reaction == Reaction.Nervous);
            _portrait.EnableInClassList(PortraitPleasedClass, latest != null && latest.Reaction == Reaction.Pleased);

            _answerLabel.EnableInClassList(AnswerEmptyClass, latest == null);

            if (latest != null)
            {
                UiText.Bind(_answerLabel, UiText.AnswersTable, latest.TextKey, candidate.AnswerArguments);
            }
            else
            {
                UiText.Unbind(_answerLabel);
                _answerLabel.text = string.Empty;
            }
        }

        private void RefreshNotebook()
        {
            IInterviewCandidate candidate = FindCandidate(_selectedCandidateId);
            _notebookList.Clear();
            bool hasNotes = false;

            foreach (NoteEntry note in _interview.Round.Notes)
            {
                if (note.CandidateId != _selectedCandidateId)
                {
                    continue;
                }

                hasNotes = true;
                _notebookList.Add(BuildNoteRow(note, candidate));
            }

            _notebookEmptyLabel.EnableInClassList(HiddenClass, hasNotes);
        }

        private VisualElement BuildNoteRow(NoteEntry note, IInterviewCandidate candidate)
        {
            var row = new VisualElement();
            row.AddToClassList(NoteClass);

            var questionLabel = new Label();
            questionLabel.AddToClassList(NoteQuestionClass);
            UiText.Bind(questionLabel, _questionTypesById[note.QuestionTypeId].NameKey);

            var answerLabel = new Label();
            answerLabel.AddToClassList(NoteAnswerClass);
            UiText.Bind(answerLabel, UiText.AnswersTable, note.TextKey, candidate.AnswerArguments);

            var marks = new VisualElement();
            marks.AddToClassList(NoteMarksClass);
            marks.Add(BuildMarkButton(note, PlayerMark.Plus, PlusSymbol));
            marks.Add(BuildMarkButton(note, PlayerMark.Minus, MinusSymbol));
            marks.Add(BuildMarkButton(note, PlayerMark.Question, QuestionSymbol));

            row.Add(questionLabel);
            row.Add(answerLabel);

            if (note.Reaction != Reaction.Calm)
            {
                row.Add(BuildReactionLabel(note.Reaction));
            }

            row.Add(marks);

            return row;
        }

        // Реакцию записываем словами: портрет показывает её только у последнего ответа.
        private static Label BuildReactionLabel(Reaction reaction)
        {
            bool isNervous = reaction == Reaction.Nervous;

            var label = new Label();
            label.AddToClassList(NoteReactionClass);
            label.AddToClassList(isNervous ? NoteReactionNervousClass : NoteReactionPleasedClass);
            UiText.Bind(label, isNervous ? ReactionNervousKey : ReactionPleasedKey);
            return label;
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
            IInterviewCandidate candidate = FindCandidate(_selectedCandidateId);
            _interview.Ask(candidate.Id, questionType, candidate.HasPreviousJob);
        }

        private void OnRoundStarted()
        {
            if (_candidates.Count > 0)
            {
                SelectCandidate(_candidates[0].Id);
            }
        }

        private void OnQuestionAsked(NoteEntry note)
        {
            Refresh();
        }

        private void OnMarkChanged(NoteEntry note)
        {
            RefreshNotebook();
        }

        private IInterviewCandidate FindCandidate(string candidateId)
        {
            foreach (IInterviewCandidate candidate in _candidates)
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