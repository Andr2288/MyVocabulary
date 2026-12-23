using ENGLAB;
using System;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MyVocabulary
{
    public partial class Form1 : Form
    {
        private ChatGPTApi chatGPTApi = new ChatGPTApi(false);
        private static VocabularyManager vocabularyManager = new VocabularyManager(Environment.CurrentDirectory);

        private string currentSettingsGPTModel = "gpt-4-1106-preview";
        private string currentSettingsEnglishLevel = "Pre-Intermediate (A2)";

        private int fontChangeNumber = 1;
        private int windowState = 1; 
        private bool isDraggingAllowed = false;
        private Point shift;
        private bool isAllowedEditing = false;
        private bool isAutomaticSavingSetted = false;

        private string allWordsFromMyWocabulariesFileName = "Словник за замовчуванням";
         
        public ChatGPTApi GSChatGPTApi
        {
            get { return chatGPTApi; }
            set { chatGPTApi = value; }
        }

        public VocabularyManager GSVocabularyManager
        {
            get { return vocabularyManager; }
            set { vocabularyManager = value; }
        }

        public string CurrentSettingsGPTModel
        {
            get { return currentSettingsGPTModel; }
            set { currentSettingsGPTModel = value; }
        }

        public string CurrentSettingsEnglishLevel
        {
            get { return currentSettingsEnglishLevel; }
            set { currentSettingsEnglishLevel = value; }
        }

        public int FontChangeNumber
        {
            get { return fontChangeNumber;}
            set { fontChangeNumber = value; }
        }

        public int GSWindowState
        {
            get { return windowState;}
            set { windowState = value; }
        }

        public bool IsDraggingAllowed
        {
            get { return isDraggingAllowed;}
            set { isDraggingAllowed = value; }
        }

        public Point Shift
        {
            get { return shift; }
            set {  shift = value; }
        }

        public bool IsAllowedEditing
        {
            get { return isAllowedEditing; }
            set { isAllowedEditing = value; }
        }

        public bool IsAutomaticSavingSetted
        {
            get { return isAutomaticSavingSetted; }
            set { isAutomaticSavingSetted = value;}
        }

        public string AllWordsFromMyWocabulariesFileName
        {
            get { return allWordsFromMyWocabulariesFileName; }
            set { allWordsFromMyWocabulariesFileName = value; }
        }

        public Form1()
        {
            InitializeComponent();
            loadAndConfigureStartParametersAndConfigureGUI();
        }

        public Form1(int sourseFormWidth, int sourseFormHeight)
        {
            this.Width = sourseFormWidth;
            this.Height = sourseFormHeight;

            InitializeComponent();
            loadAndConfigureStartParametersAndConfigureGUI();
        }

        ~Form1()
        {
            Console.WriteLine("Об'єкт видалено");
        }

        // Завантажує та встановлює початкові параметри програми. Налаштовує інтерфейс програми
        private void loadAndConfigureStartParametersAndConfigureGUI()
        {
            this.Width = 1504;
            this.Height = 854;

            int currentPrimaryScreenWidth = Screen.PrimaryScreen.Bounds.Width;
            int currentPrimaryScreenHeight = Screen.PrimaryScreen.Bounds.Height;

            int newFormLocationX = (currentPrimaryScreenWidth - this.Width) / 2;
            int newFormLocationY = (currentPrimaryScreenHeight - this.Height) / 2;

            this.Location = new System.Drawing.Point(newFormLocationX, newFormLocationY);

            programControlPanel.BackColor = ColorTranslator.FromHtml("#84b184"); //("#84b184");
            toolbarPanel.BackColor = ColorTranslator.FromHtml("#165b5b"); //("#165b5b");
            rightBorderPanel.BackColor = ColorTranslator.FromHtml("#84b184"); //("#84b184");
            bottomPanel.BackColor = ColorTranslator.FromHtml("#84b184"); //("#84b184");

            mainProgramPanel.BackColor = ColorTranslator.FromHtml("#a2c7a1"); //("#a2c7a1");
            vocabularyPanel.BackColor = ColorTranslator.FromHtml("#a2c7a1"); //("#a2c7a1");
            wordListButtonsPanel.BackColor = Color.DarkCyan;

            wordManagerPanel.BackColor = Color.LightSeaGreen; //("#84b184");
            wordDemonstrationPanel.BackColor = Color.LightSeaGreen; //("#84b184");

            newSettingsPanel.BackColor = ColorTranslator.FromHtml("#117372"); //("#117372");
            supportSettingPanel.BackColor = ColorTranslator.FromHtml("#117372"); //("#117372");

            createNewWordPanel.BackColor = ColorTranslator.FromHtml("#117372"); //("#117372");

            myVocabulariesMenegerPanel.BackColor = ColorTranslator.FromHtml("#117372"); //("#117372");
            myVocabulariesMenegerAddicatedPane.BackColor = ColorTranslator.FromHtml("#117372"); //("#117372");

            deleteWordFromCurrentVocabularyPanel.BackColor = ColorTranslator.FromHtml("#117372"); //("#117372");
            createNewVocabularyPanel.BackColor = ColorTranslator.FromHtml("#117372"); //("#117372");
            deleteVocabularyPanel.BackColor = ColorTranslator.FromHtml("#008b8b"); //("#008b8b");
            renameVocabularyPanel.BackColor = ColorTranslator.FromHtml("#008b8b"); //("#008b8b");

            vocabularyManager.MainVocabularyManager = vocabularyManager;

            rightBorderPanel.Left = closeProgramButton.Left;
            mainProgramPanel.Width = programControlPanel.Width;

            currentWordTextBox.ReadOnly = true;
            currentWordDescriptionTextBox.ReadOnly = true;

            setAutomaticSavingCheckBox.Enabled = false;

            sortVocabulariesSelectTypeComboBox.SelectedItem = "За назвою";
            sortVocabulariesSelectVariationComboBox.SelectedItem = "За зростанням";

            sortVocabularyWordsSelectTypeComboBox.SelectedIndex = 0;
            sortVocabularyWordsSelectVariationComboBox.SelectedIndex = 0;

            VocabularyWord vocabularyWord = new VocabularyWord();
            vocabularyWord = vocabularyManager.getSpecificVocabularyWordFromVocabulary(0);
            showWordAndWordDescriptionOnTextBoxes(vocabularyWord);
            showWordInVocabularyOrderNumberToLabel();
            showCurrentOpenedVocabularyNameToLabel();

            vocabularyManager.createWordListButtons(wordListButtonsPanel, currentWordTextBox, currentWordDescriptionTextBox);
            searchWordFromVocabularyTextBox.Focus();
        }

        // Робить деякі елементи недоступними для взаємодії користувачем
        public void disableSomeElements()
        {
            myVocabulariesPanelShowButton.Enabled = false;
            createNewVocabularyMainButton.Enabled = false;
            showSettingsPanelButton.Enabled = false;
            deleteWordFromVocabularyMainButton.Enabled = false;
            sortWordsInVocabularyButton.Enabled = false;
            showNextWordFromCurrentVocabularyButton.Enabled = false;
            showPreviousWordFromCurrentVocabularyButton.Enabled = false;
            createNewWordButton.Enabled = false;
            helpPanelShowButton.Enabled = false;
            informationAboutProgramShowPanelButton.Enabled = false;

            searchWordFromVocabularyTextBox.Enabled = false;
            currentWordTextBox.Enabled = false;
            currentWordDescriptionTextBox.Enabled = false;

            allowEditingCheckBox.Enabled = false;
            setAutomaticSavingCheckBox.Enabled = false;

            wordListButtonsPanel.Enabled = false;
        }

        // Робить деякі елементи доступними для взаємодії користувачем
        public void makeEnabledSomeElements()
        {
            myVocabulariesPanelShowButton.Enabled = true;
            createNewVocabularyMainButton.Enabled = true;
            showSettingsPanelButton.Enabled = true;
            deleteWordFromVocabularyMainButton.Enabled = true;
            sortWordsInVocabularyButton.Enabled = true;
            showNextWordFromCurrentVocabularyButton.Enabled = true;
            showPreviousWordFromCurrentVocabularyButton.Enabled = true;
            createNewWordButton.Enabled = true;
            helpPanelShowButton.Enabled = true;
            informationAboutProgramShowPanelButton.Enabled = true;

            searchWordFromVocabularyTextBox.Enabled = true;
            currentWordTextBox.Enabled = true;
            currentWordDescriptionTextBox.Enabled = true;

            allowEditingCheckBox.Enabled = true;
            setAutomaticSavingCheckBox.Enabled = true;

            wordListButtonsPanel.Enabled = true;
        }

        // Додає новий об’єкт(слово та опис до нього) в поточний словник
        public void appendNewWordAndWordDescriptionToCurrentVocabulary(string sourseNewWord, string sourseNewWordDescription)
        {
            VocabularyWord newVocabularyWord = new VocabularyWord(sourseNewWord, sourseNewWordDescription);
            vocabularyManager.appendNewWordToVocabulary(newVocabularyWord);
        }

        // Відображає слово та опис до нього в текстових полях
        public void showWordAndWordDescriptionOnTextBoxes(VocabularyWord vocabularyWord)
        {
            int currentVocabularyLength = vocabularyManager.CurrentMainVocabularyWordListLength;

            if (currentVocabularyLength != 0)
            {
                currentWordTextBox.Text = vocabularyWord.Word;
                currentWordDescriptionTextBox.Text = vocabularyWord.WordDescription;
            }
        }

        // Відцентровує елемент типу Panel відносно іншого елемента
        public void toCenterPanel(Panel soursePanelToCenter, Panel soursePanel)
        {
            int soursePanelToCenterLocationX = (soursePanel.Width - soursePanelToCenter.Width) / 2;
            int soursePanelToCenterLocationY = (soursePanel.Height - soursePanelToCenter.Height) / 2;
            soursePanelToCenter.Location = new System.Drawing.Point(soursePanelToCenterLocationX, soursePanelToCenterLocationY);
        }

        // Відцентровує елемент Panel відносно іншого елемента,
        // вертикально або горизонтально(залежно від параметрів)
        public void toCenterPanel(Panel soursePanelToCenter, Panel soursePanel, bool horizontally, bool vertically)
        {
            if ((horizontally == true &&  vertically == true) || (horizontally == false && vertically == false))
            {
                int soursePanelToCenterLocationX = (soursePanel.Width - soursePanelToCenter.Width) / 2;
                int soursePanelToCenterLocationY = (soursePanel.Height - soursePanelToCenter.Height) / 2;
                soursePanelToCenter.Location = new System.Drawing.Point(soursePanelToCenterLocationX, soursePanelToCenterLocationY);
            }
            else if (horizontally == true && vertically == false)
            {
                int soursePanelToCenterLocationX = (soursePanel.Width - soursePanelToCenter.Width) / 2;
                int soursePanelToCenterLocationY = soursePanelToCenter.Top;
                soursePanelToCenter.Location = new System.Drawing.Point(soursePanelToCenterLocationX, soursePanelToCenterLocationY);
            }
            else if (horizontally == false && vertically == true)
            {
                int soursePanelToCenterLocationX = soursePanelToCenter.Left;
                int soursePanelToCenterLocationY = (soursePanel.Height - soursePanelToCenter.Height) / 2;
                soursePanelToCenter.Location = new System.Drawing.Point(soursePanelToCenterLocationX, soursePanelToCenterLocationY);
            }

        }

        // Відцентровує елемент типу Panel відносно елемента типу Form
        public void toCenterPanel(Panel soursePanelToCenter, Form sourseForm)
        {
            int soursePanelToCenterLocationX = (sourseForm.Width - soursePanelToCenter.Width) / 2;
            int soursePanelToCenterLocationY = (sourseForm.Height - soursePanelToCenter.Height) / 2;
            soursePanelToCenter.Location = new System.Drawing.Point(soursePanelToCenterLocationX, soursePanelToCenterLocationY);
        }

        // Відцентровує елемент типу Label відносно елемента типу Panel
        public void toCenterLabel(Label sourseLabelToCenter, Panel sourseSupportPanel)
        {
            int sourseLabelToCenterLocationX = (sourseSupportPanel.Width - sourseLabelToCenter.Width) / 2;
            int sourseLabelToCenterLocationY = sourseLabelToCenter.Top;
            sourseLabelToCenter.Location = new System.Drawing.Point(sourseLabelToCenterLocationX, sourseLabelToCenterLocationY);
        }

        // Відображає номер вибраного слова та загальну кількість слів у поточному словнику
        public void showWordInVocabularyOrderNumberToLabel()
        {
            int currentVocabularyLength = vocabularyManager.CurrentMainVocabularyWordListLength;
            if (currentVocabularyLength == 0)
            {
                currentWordTextBox.Text = "Наразі словник порожній";
                currentWordDescriptionTextBox.Text = "";

                currentWordTextBox.BackColor = Color.LightGray;
                currentWordDescriptionTextBox.BackColor = Color.LightGray;

                WordInVocabularyOrderNumberLabel.Text = Convert.ToString(0) + " / "
                    + Convert.ToString(0);

                toCenterLabel(WordInVocabularyOrderNumberLabel, supportForWordOrderShowingPanel);
            }
            else
            {
                currentWordTextBox.BackColor = Color.WhiteSmoke;
                currentWordDescriptionTextBox.BackColor = Color.WhiteSmoke;

                WordInVocabularyOrderNumberLabel.Text = Convert.ToString(vocabularyManager.CurrentMainVocabularyWordListIndex + 1)
                    + " / " + Convert.ToString(vocabularyManager.CurrentMainVocabularyWordListLength);

                toCenterLabel(WordInVocabularyOrderNumberLabel, supportForWordOrderShowingPanel);
            }
        }

        // Відображає назву поточного відкритого словника в елемент типу Label
        public void showCurrentOpenedVocabularyNameToLabel()
        {
            string currentVocabularyName = vocabularyManager.CurrentVocabularyFileName;

            currentOpenedFileNameLabel.ForeColor = Color.WhiteSmoke;
            currentOpenedFileNameLabel.Text = currentVocabularyName;
            toCenterLabel(currentOpenedFileNameLabel, supportForWordOrderShowingPanel);
        }

        // Відображає панель “Керування створеними словниками”
        private void myVocabulariesPanelShow()
        {
            disableSomeElements();

            toCenterPanel(myVocabulariesMenegerPanel, mainProgramPanel);
            myVocabulariesMenegerPanel.Show();

            DataMeneger dataMeneger = new DataMeneger();
            dataMeneger.createFile(vocabularyManager.VocabulariesFolderPathAndFolderName, allWordsFromMyWocabulariesFileName + ".txt");
            vocabularyManager.retrieveVocabulariesNamesFromFolder();
            vocabularyManager.createVocabularyNameButtonList(myVocabulariesPanel);
            myVocabulariesMenegerPanel.Focus();
        }

        // Відображає панель "Новий словник"
        private void createNewVocabularyPanelShow()
        {
            disableSomeElements();
            toCenterPanel(createNewVocabularyPanel, mainProgramPanel);
            NewVocabularyTextBox.Text = "";
            createNewVocabularyPanel.Show();
            createNewVocabularyPanel.Focus();
        }

        // Відображає панель "Нове слово"
        private void createNewWordPanelShow()
        {
            string currentVocabulary = vocabularyManager.CurrentVocabularyFileName;
            if (currentVocabulary == allWordsFromMyWocabulariesFileName + ".txt")
            {
                MessageBox.Show("Ви не можете змінювати словник за замовчуванням");
            }
            else
            {
                disableSomeElements();
                generateNewWordButton.Enabled = true;
                createNewWordPanel.Height = 250;
                toCenterPanel(createNewWordPanel, mainProgramPanel);
                createNewWordPanel.Show();
                createNewWordPanel.Focus();
            }
        }

        // Відображає панель “Налаштування для ChatGPT API” 
        private void showSettingsPanel()
        {
            disableSomeElements();
            toCenterPanel(newSettingsPanel, mainProgramPanel);
            newSettingsPanel.Show();
            uploadAndSetRecentSettings();
            newSettingsPanel.Focus();
        }

        // Відображає панель “Видалення словника”
        private void showDeleteVocabularyPanel()
        {
            string vocabularyToDeleteName = vocabularyManager.NewCurrentVocabularyFileName;
            if (vocabularyToDeleteName == null)
            {
                MessageBox.Show("Спочатку оберіть словник");
            }
            else if (vocabularyToDeleteName == allWordsFromMyWocabulariesFileName + ".txt")
            {
                MessageBox.Show("Ви не можете видалити словник за замовчуванням");
            }
            else
            {
                toCenterPanel(deleteVocabularyPanel, myVocabulariesMenegerPanel);
                deleteVocabularyPanel.Show();
                deleteVocabularyPanel.Focus();
            }
        }

        // Відображає панель “Видалення слова”
        private void showDeleteWordFromVocabularyPanel()
        {
            string vocabularyToDeleteName = vocabularyManager.CurrentVocabularyFileName;
            if (vocabularyManager.CurrentMainVocabularyWordListLength == 0)
            {
                MessageBox.Show("Словник наразі порожній");
            }
            else if (vocabularyToDeleteName == allWordsFromMyWocabulariesFileName + ".txt")
            {
                MessageBox.Show("Ви не можете змінювати словник за замовчуванням");
            }
            else
            {
                wordToDeleteLabel.Text = "Підтвердіть видалення слова\n'" + vocabularyManager.CurrentVocabularyWord.Word + "'";
                toCenterLabel(wordToDeleteLabel, deleteWordFromCurrentVocabularyPanel);

                disableSomeElements();
                toCenterPanel(deleteWordFromCurrentVocabularyPanel, mainProgramPanel);
                deleteWordFromCurrentVocabularyPanel.Show();
                deleteWordFromCurrentVocabularyPanel.Focus();
            }
        }

        // Відображає панель “Перейменування словника”
        private void showRenameVocabularyPanel()
        {
            toCenterPanel(renameVocabularyPanel, myVocabulariesMenegerPanel);

            if (vocabularyManager.NewCurrentVocabularyFileName == null)
            {
                MessageBox.Show("Спочатку виберіть словник");
            }
            else
            {
                renameVocabularyPanel.Show();
                renameVocabularyPanel.Focus();
            }
        }

        // Відображає панель "Допомога"
        private void showHelpPanel()
        {
            string helpInformationFolderPath = Path.Combine(Environment.CurrentDirectory, "Support");

            DataMeneger dataMeneger = new DataMeneger();
            string helpInformation1 = dataMeneger.loadDataFromFile("Як налаштувати ChatGPT API.txt", helpInformationFolderPath);
            helpInformationTextBox.Text = helpInformation1;

            disableSomeElements();
            toCenterPanel(helpInformationPanel, mainProgramPanel);
            helpInformationPanel.Show();
            helpInformationPanel.Focus();
        }

        // Відображає панель "Інфомація про програму"
        private void showInformationAboutProgram()
        {
            disableSomeElements();
            toCenterPanel(aboutProgramPanel, mainProgramPanel);
            aboutProgramPanel.Show();
            aboutProgramPanel.Focus();
        }

        // Відображає панель "Налаштування для сортування"
        private void showConfigureWordSortingPanel()
        {
            disableSomeElements();
            toCenterPanel(sortVocabularyWordsPanel, mainProgramPanel);
            sortVocabularyWordsPanel.Show();
            sortVocabularyWordsPanel.Focus();
        }

        // Відображає панель “Керування створеними словниками”
        private void myVocabulariesPanelShowButton_Click(object sender, EventArgs e)
        {
            myVocabulariesPanelShow();
        }

        // Відображає панель "Налаштування для сортування"
        private void configureWordSortingPanelShowButton_Click(object sender, EventArgs e)
        {
            showConfigureWordSortingPanel();
        }

        // Відображає панель "Інфомація про програму"
        private void informationAboutProgramShowPanelButton_Click(object sender, EventArgs e)
        {
            showInformationAboutProgram();
        }

        // Відображає панель "Допомога"
        private void helpPanelShowButton_Click(object sender, EventArgs e)
        {
            showHelpPanel();
        }

        // Відображає панель “Перейменування словника”
        private void showRenameVocabularyPanelButton_Click(object sender, EventArgs e)
        {
            showRenameVocabularyPanel();
        }

        // Відображає панель “Видалення слова”
        private void deleteWordFromVocabularyPanelShowButton_Click(object sender, EventArgs e)
        {
            showDeleteWordFromVocabularyPanel();
        }

        // Відображає панель “Видалення словника”
        private void showDeleteVocabularyPanelButton_Click(object sender, EventArgs e)
        {
            showDeleteVocabularyPanel();
        }

        // Відображає панель “Налаштування для ChatGPT API”
        private void showSettingsPanelButton_Click(object sender, EventArgs e)
        {
            showSettingsPanel();
        }

        // Відображає панель "Нове слово"
        private void createNewWordPanelShowButton_Click(object sender, EventArgs e)
        {
            createNewWordPanelShow();
        }

        // Відображає панель "Новий словник"
        private void createNewVocabularyPanelShowButton_Click(object sender, EventArgs e)
        {
            createNewVocabularyPanelShow();
        }

        // Приховує панель "Нове слово"
        private void canselCreateNewWord()
        {
            makeEnabledSomeElements();
            createNewWordPanel.Hide();
            createNewWordPanel.Height = 300;
        }

        // Приховує панель "Новий словник"
        private void canselCreatingNewVocabulary()
        {
            makeEnabledSomeElements();
            createNewVocabularyPanel.Hide();
            mainProgramPanel.Focus();
            createNewVocabularyPanel.Hide();
        }

        // Приховує панель “Налаштування для ChatGPT API”
        private void canselChangeSettings()
        {
            makeEnabledSomeElements();
            newSettingsPanel.Hide();
        }

        // Приховує панель “Керування створеними словниками”
        private void hideVocabularyManagerPanel()
        {
            makeEnabledSomeElements();
            vocabularyManager.NewCurrentVocabularyFileName = null;

            setAutomaticSavingCheckBox.Checked = false;
            allowEditingCheckBox.Checked = false;

            myVocabulariesMenegerPanel.Hide();
            mainProgramPanel.Focus();
        }

        // Приховує панель “Перейменування словника”
        private void canselRenamingVocabulary()
        {
            vocabularyManager.NewCurrentVocabularyFileName = null;
            renameVocabularyPanel.Hide();
        }

        // Приховує панель “Видалення словника”
        private void canselDeletingVocabulary()
        {
            deleteVocabularyPanel.Hide();
        }

        // Приховує панель “Видалення слова”
        private void canselDeletingWordFromCurrentVocabulary()
        {
            makeEnabledSomeElements();
            deleteWordFromCurrentVocabularyPanel.Hide();
        }

        // Приховує панель "Інфомація про програму"
        private void hideInformationAboutProgramPanel()
        {
            makeEnabledSomeElements();
            aboutProgramPanel.Hide();
        }

        // Приховує панель "Допомога"
        private void helpInformationPanelHide()
        {
            makeEnabledSomeElements();
            helpInformationPanel.Hide();
            mainProgramPanel.Focus();
        }

        // Приховує панель "Налаштування для сортування"
        private void configureSortingVocabularyWordsInCurrentVocabularyPanelHide()
        {
            makeEnabledSomeElements();
            sortVocabularyWordsPanel.Hide();
        }

        // Приховує панель "Налаштування для сортування"
        private void configureSortingVocabularyWordsInCurrentVocabularyPanelHideButton_Click(object sender, EventArgs e)
        {
            configureSortingVocabularyWordsInCurrentVocabularyPanelHide();
        }

        // Приховує панель "Допомога"
        private void helpInformationPanelHideButton_Click(object sender, EventArgs e)
        {
            helpInformationPanelHide();
        }

        // Приховує панель "Інфомація про програму"
        private void hideInformationAboutProgramPanelButton_Click(object sender, EventArgs e)
        {
            hideInformationAboutProgramPanel();
        }

        // Приховує панель “Видалення слова”
        private void canselDeletingWordFromCurrentVocabularyButton_Click(object sender, EventArgs e)
        {
            canselDeletingWordFromCurrentVocabulary();
        }

        // Приховує панель “Видалення словника”
        private void canselDeletingVocabularyButton_Click(object sender, EventArgs e)
        {
            canselDeletingVocabulary();
        }

        // Приховує панель “Перейменування словника”
        private void canselRenamingVocabularyButton_Click(object sender, EventArgs e)
        {
            canselRenamingVocabulary();
        }

        // Приховує панель “Керування створеними словниками”
        private void closeVocabularyManagerPanelButton_Click(object sender, EventArgs e)
        {
            hideVocabularyManagerPanel();
        }

        // Приховує панель “Налаштування для ChatGPT API”
        private void canselChangeSettingsButton_Click(object sender, EventArgs e)
        {
            canselChangeSettings();
        }

        // Приховує панель "Новий словник"
        private void canselCreatingNewVocabularyButton_Click(object sender, EventArgs e)
        {
            canselCreatingNewVocabulary();
        }

        // Приховує панель "Нове слово"
        private void canselCreateNewWordButton_Click(object sender, EventArgs e)
        {
            canselCreateNewWord();
        }

        // Закриває головне вікно програми
        private void closeProgram()
        {
            this.Close();
        }

        // Закриває головне вікно програми
        private void closeProgramButton_Click(object sender, EventArgs e)
        {
            closeProgram();
        }

        // Створює новий словник
        private void createNewVocabulary()
        {
            string newVocabularyName = NewVocabularyTextBox.Text;
            newVocabularyName = newVocabularyName.Trim();

            if (newVocabularyName == "")
            {
                MessageBox.Show("Введіть назву для нового словника");
            }
            else
            {
                vocabularyManager.NewCurrentVocabularyFileName = newVocabularyName;
                int available = vocabularyManager.createVocabulary();

                if (available == 2)
                {
                    MessageBox.Show($"Словник '{newVocabularyName}' вже існує");
                }
                else
                {
                    currentWordTextBox.Text = "";
                    currentWordDescriptionTextBox.Text = "";

                    vocabularyManager.changeVocabulary(vocabularyManager.CurrentVocabularyFileName);
                    showWordInVocabularyOrderNumberToLabel();
                    showCurrentOpenedVocabularyNameToLabel();
                    vocabularyManager.createWordListButtons(wordListButtonsPanel, currentWordTextBox, currentWordDescriptionTextBox);
                    makeEnabledSomeElements();
                    createNewVocabularyPanel.Hide();

                    MessageBox.Show($"Словник '{newVocabularyName}' створено");
                    mainProgramPanel.Focus();
                }
            }
        }

        // Завантажує попередньо вибраний словник
        public void loadVocabulary()
        {
            string newCurrentFileName = vocabularyManager.NewCurrentVocabularyFileName;
            if (newCurrentFileName == null)
            {
                MessageBox.Show("Спочатку виберіть словник");
            }
            else
            {
                vocabularyManager.changeVocabulary(newCurrentFileName);
                VocabularyWord vocabularyWord = vocabularyManager.getSpecificVocabularyWordFromVocabulary(0);
                showWordAndWordDescriptionOnTextBoxes(vocabularyWord);
                showWordInVocabularyOrderNumberToLabel();
                showCurrentOpenedVocabularyNameToLabel();
                vocabularyManager.createWordListButtons(wordListButtonsPanel, currentWordTextBox, currentWordDescriptionTextBox);

                makeEnabledSomeElements();
                myVocabulariesMenegerPanel.Hide();

                allowEditingCheckBox.Checked = false;
                setAutomaticSavingCheckBox.Checked = false;

                MessageBox.Show("Словнтик '" + newCurrentFileName + "' завантажено");
            }
            mainProgramPanel.Focus();
        }

        // Перейменовує попередньо вибраний словник
        private void renameVocabulary()
        {
            string vocabularyFileNameToRename = vocabularyManager.NewCurrentVocabularyFileName;
            string newNameToRename = newNameForVocabularyTextBox.Text;
            newNameToRename = newNameToRename.Trim();

            if (newNameToRename == "")
            {
                MessageBox.Show("Введіть нову назву для поточного словника");
            }
            else
            {
                if (vocabularyFileNameToRename != null)
                {
                    bool isRenamed;
                    isRenamed = vocabularyManager.renameVocabulary(newNameForVocabularyTextBox.Text);

                    if (isRenamed)
                    {
                        vocabularyManager.retrieveVocabulariesNamesFromFolder();
                        vocabularyManager.createVocabularyNameButtonList(myVocabulariesPanel);
                        vocabularyManager.NewCurrentVocabularyFileName = null;
                        newNameForVocabularyTextBox.Text = "";

                        renameVocabularyPanel.Hide();
                        MessageBox.Show("Словник '" + vocabularyFileNameToRename + "'Перейменовано");
                    }
                }
                else
                {
                    MessageBox.Show("Спочатку виберіть словник, який хочете перейменувати");
                }
            }
        }

        // Видаляє попередньо вибраний словник
        private void deleteVocabulary()
        {
            string vocabularyToDeleteName = vocabularyManager.NewCurrentVocabularyFileName;

            if (vocabularyToDeleteName == vocabularyManager.CurrentVocabularyFileName)
            {
                vocabularyManager.deleteVocabulary();
                vocabularyManager.retrieveVocabulariesNamesFromFolder();
                vocabularyManager.createVocabularyNameButtonList(myVocabulariesPanel);
                vocabularyManager.NewCurrentVocabularyFileName = allWordsFromMyWocabulariesFileName;

                loadVocabulary();
                deleteVocabularyPanel.Hide();
            }
            else
            {
                vocabularyManager.deleteVocabulary();
                vocabularyManager.retrieveVocabulariesNamesFromFolder();
                vocabularyManager.createVocabularyNameButtonList(myVocabulariesPanel);
                vocabularyManager.NewCurrentVocabularyFileName = null;

                deleteVocabularyPanel.Hide();
            }
        }

        // Сортує словники за типом(ім'ям або за кількістю слів) за зростанням або за спаданням
        private void sortVocabulary()
        {
            vocabularyManager.retrieveVocabulariesNamesFromFolder();
            if (sortVocabulariesSelectTypeComboBox.SelectedIndex == 0)
            {
                vocabularyManager.sortVocabularyByName(sortVocabulariesSelectVariationComboBox);
            }
            else
            {
                vocabularyManager.sortVocabularyByCapacity(sortVocabulariesSelectVariationComboBox);
            }
            vocabularyManager.createVocabularyNameButtonList(myVocabulariesPanel);
        }

        // Сортує словники за типом(ім'ям або за кількістю слів) за зростанням або за спаданням
        private void sortVocabularyButton_Click(object sender, EventArgs e)
        {
            sortVocabulary();
        }

        // Видаляє попередньо вибраний словник
        private void deleteVocabularyButton_Click(object sender, EventArgs e)
        {
            deleteVocabulary();
        }

        // Перейменовує попередньо вибраний словник
        private void renameVocabularyButton_Click(object sender, EventArgs e)
        {
            renameVocabulary();
        }

        // Завантажує попередньо вибраний словник
        private void loadVocabularyButton_Click(object sender, EventArgs e)
        {
            loadVocabulary();
        }

        // Створює новий словник
        private void createNewVocabularyButton_Click(object sender, EventArgs e)
        {
            createNewVocabulary();
        }

        // Запускає сторонню програму із вбудованим штучним інтелектом ChatGPT,
        // який генерує наперед задане слово(якщо його ще немає в словнику)
        private void generateNewWord()
        {
            if (newWordTextBox.Text == "")
            {
                MessageBox.Show("Спочатку введіть слово, яке потрібно згенерувати");
            }
            else
            {
                disableSomeElements();
                string wordToSearch = newWordTextBox.Text;
                wordToSearch = wordToSearch.Trim();
                wordToSearch = Regex.Replace(wordToSearch, @"\s+", " ");

                if (wordToSearch == "")
                {
                    MessageBox.Show("Поле не може бути порожнім");
                    makeEnabledSomeElements();
                    return;
                }

                if (wordToSearch.Length >= 2)
                {
                    wordToSearch = char.ToUpper(wordToSearch[0]) + wordToSearch.Substring(1);
                }
                else
                {
                    wordToSearch = Convert.ToString(char.ToUpper(wordToSearch[0]));
                }
                wordToSearch = Convert.ToString(wordToSearch);

                int findedWordFromVocabularyIndex = vocabularyManager.searchWordInCurrentVocabulary(wordToSearch);

                if (findedWordFromVocabularyIndex != -1)
                {
                    MessageBox.Show($"Слово {wordToSearch} вже існує");
                    vocabularyManager.CurrentMainVocabularyWordListIndex = findedWordFromVocabularyIndex;
                    VocabularyWord findedVocabularyWord = new VocabularyWord();
                    findedVocabularyWord = vocabularyManager.getSpecificVocabularyWordFromVocabulary(findedWordFromVocabularyIndex);
                    showWordAndWordDescriptionOnTextBoxes(findedVocabularyWord);
                    showWordInVocabularyOrderNumberToLabel();
                    makeEnabledSomeElements();

                    searchWordFromVocabularyTextBox.Text = findedVocabularyWord.Word;
                    createNewWordPanel.Hide();
                    makeEnabledSomeElements();
                }
                else
                {
                    string newWord = newWordTextBox.Text;
                    newWord = newWord.Trim();
                    newWord = Regex.Replace(newWord, @"\s+", " ");

                    if (newWord.Length >= 2)
                    {
                        newWord = char.ToUpper(newWord[0]) + newWord.Substring(1);
                    }
                    else
                    {
                        newWord = Convert.ToString(char.ToUpper(newWord[0]));
                    }

                    chatGPTApi.IsResponseExcistingNumber = false;
                    chatGPTApi.TextToRespond = newWord;
                    chatGPTApi.SetRespondUkrSentences();
                    chatGPTApi.generateResponse();

                    toCenterPanel(supportForAnimationPanel, createNewWordPanel, true, false);
                    animationLoadingPanel.Top = supportForAnimationPanel.Top;
                    animationLoadingPanel.Left = supportForAnimationPanel.Left;
                    createNewWordPanel.Height = 340;

                    animationLoadingPanel.Visible = true;
                    supportForAnimationPanel.Visible = true;
                    generateNewWordButton.Enabled = false;
                    animationLoadingTimer1.Enabled = true;

                    supportLabel1.Text = "Нове слово";
                    createNewWordPanel.Height = 310;

                    int supportLabel1LocationX = (createNewWordPanel.Width - supportLabel1.Width) / 2;
                    int supportLabel1LocationY = supportLabel1.Top;
                    supportLabel1.Location = new System.Drawing.Point(supportLabel1LocationX, supportLabel1LocationY);
                }
            }
        }

        // Відображає наступне слово в поточному словнику
        private void showNextWordFromCurrentVocabulary()
        {
            VocabularyWord newCurrentWord = vocabularyManager.getNextVocabularyWord();
            int currentVocabularyLength = vocabularyManager.CurrentMainVocabularyWordListLength;

            if (currentVocabularyLength > 0)
            {
                if (newCurrentWord == null)
                {
                    MessageBox.Show("Ви досягли останнього слова");
                    return;
                }
                else
                {
                    showWordAndWordDescriptionOnTextBoxes(newCurrentWord);
                    showWordInVocabularyOrderNumberToLabel();
                }
            }
            else
            {
                MessageBox.Show("Словник наразі порожній");
            }
        }

        // Відображає попереднє слово в поточному словнику
        private void showPreviousWordFromCurrentVocabulary()
        {
            VocabularyWord newCurrentWord = vocabularyManager.getPreviousVocabularyWord();
            int currentVocabularyLength = vocabularyManager.CurrentMainVocabularyWordListLength;

            if (currentVocabularyLength > 0)
            {
                if (newCurrentWord == null)
                {
                    MessageBox.Show("Немає слів перед першим словом у словнику");
                    return;
                }
                else
                {
                    showWordAndWordDescriptionOnTextBoxes(newCurrentWord);
                    showWordInVocabularyOrderNumberToLabel();
                }
            }
            else
            {
                MessageBox.Show("Словник наразі порожній");
            }
        }

        // Шукає попередньо задане слово в поточному словнику та при наявності відображає його.
        // В іншому випадку відображає панель "Нове слово"
        private void findWordInVocabulary()
        {
            disableSomeElements();
            string wordToSearch = searchWordFromVocabularyTextBox.Text;
            wordToSearch = wordToSearch.Trim();
            wordToSearch = Regex.Replace(wordToSearch, @"\s+", " ");

            if (wordToSearch == "")
            {
                MessageBox.Show("Поле не може бути порожнім");
                makeEnabledSomeElements();
                return;
            }

            if (wordToSearch.Length >= 2)
            {
                wordToSearch = char.ToUpper(wordToSearch[0]) + wordToSearch.Substring(1);
            }
            else
            {
                wordToSearch = Convert.ToString(char.ToUpper(wordToSearch[0]));
            }
            wordToSearch = Convert.ToString(wordToSearch);

            int findedWordFromVocabularyIndex = vocabularyManager.searchWordInCurrentVocabulary(wordToSearch);

            if (findedWordFromVocabularyIndex != -1)
            {
                vocabularyManager.CurrentMainVocabularyWordListIndex = findedWordFromVocabularyIndex;
                VocabularyWord findedVocabularyWord = new VocabularyWord();
                findedVocabularyWord = vocabularyManager.getSpecificVocabularyWordFromVocabulary(findedWordFromVocabularyIndex);
                showWordAndWordDescriptionOnTextBoxes(findedVocabularyWord);
                showWordInVocabularyOrderNumberToLabel();
                makeEnabledSomeElements();

                searchWordFromVocabularyTextBox.Text = findedVocabularyWord.Word;
            }
            else
            {
                /*
                generateNewWordButton.Enabled = true;
                createNewWordPanel.Height = 250;
                string textOnLabel = "Слова '" + wordToSearch + "' немає";
                newWordTextBox.Text = wordToSearch;
                supportLabel1.Text = textOnLabel;

                int x0 = (createNewWordPanel.Width - supportLabel1.Width) / 2;
                int y0 = supportLabel1.Top;
                supportLabel1.Location = new System.Drawing.Point(x0, y0);

                int x = (this.ClientSize.Width - createNewWordPanel.Width) / 2;
                int y = (this.ClientSize.Height - createNewWordPanel.Height) / 2;

                createNewWordPanel.Location = new System.Drawing.Point(x, y);

                createNewWordPanel.Show();
                createNewWordPanel.Focus();
                */

                generateNewWordButton.Enabled = true;

                int x = (this.ClientSize.Width - saveNewWordPanel.Width) / 2;
                int y = (this.ClientSize.Height - saveNewWordPanel.Height) / 2;

                saveNewWordPanel.Location = new System.Drawing.Point(x, y);

                saveNewWordPanel.Show();
                saveNewWordPanel.Focus();
            }
        }

        // Видаляє попередньо вибране слово із поточного словника
        private void deleteWordFromCurrentVocabulary()
        {
            vocabularyManager.deleteWordFromCurrentVocabulary();
            vocabularyManager.createWordListButtons(wordListButtonsPanel, currentWordTextBox, currentWordDescriptionTextBox);
            makeEnabledSomeElements();
            deleteWordFromCurrentVocabularyPanel.Hide();

            string deletedWord = currentWordTextBox.Text;
            int currentWordInVocabularyIndex = vocabularyManager.CurrentMainVocabularyWordListIndex;
            int currentVocabularyCapacity = vocabularyManager.CurrentMainVocabularyWordList.Count;
            VocabularyWord newCurrentWord = new VocabularyWord();

            if (currentVocabularyCapacity == 0)
            {
                showWordInVocabularyOrderNumberToLabel();
                MessageBox.Show("Слово '" + deletedWord + "' видалено");
            }
            else if (currentWordInVocabularyIndex == currentVocabularyCapacity)
            {
                newCurrentWord = vocabularyManager.CurrentMainVocabularyWordList[currentWordInVocabularyIndex - 1];
                showWordAndWordDescriptionOnTextBoxes(newCurrentWord);
                vocabularyManager.CurrentMainVocabularyWordListIndex--;

                showWordInVocabularyOrderNumberToLabel();
                MessageBox.Show("Слово '" + deletedWord + "' видалено");
            }
            else
            {
                newCurrentWord = vocabularyManager.CurrentMainVocabularyWordList[currentWordInVocabularyIndex];
                showWordAndWordDescriptionOnTextBoxes(newCurrentWord);

                showWordInVocabularyOrderNumberToLabel();
                MessageBox.Show("Слово '" + deletedWord + "' видалено");
            }
        }

        // Сортує слова у поточному словнику за типом(іменник, дієслово, фраза тощо)
        // за зростанням або за спаданням
        private void sortWordsInVocabulary()
        {
            int currentVocabularyLength = vocabularyManager.CurrentMainVocabularyWordListLength;

            if (currentVocabularyLength > 0 || sortVocabularyWordsSelectTypeComboBox.SelectedIndex == 0)
            {
                vocabularyManager.sortVocabularyWordsInCurrentVocabulary(sortVocabularyWordsSelectTypeComboBox, sortVocabularyWordsSelectVariationComboBox);
                vocabularyManager.createWordListButtons(wordListButtonsPanel, currentWordTextBox, currentWordDescriptionTextBox);

                VocabularyWord vocabularyWord = new VocabularyWord();
                vocabularyWord = vocabularyManager.getSpecificVocabularyWordFromVocabulary(0);
                showWordAndWordDescriptionOnTextBoxes(vocabularyWord);
                showWordInVocabularyOrderNumberToLabel();
            }
            else
            {
                MessageBox.Show("Словник наразі порожній");
            }
        }

        // Зберігає зміни після редагування слова та/або опису до нього в поточному словнику
        private void saveEditedVocabularyWord()
        {
            showWordInVocabularyOrderNumberToLabel();

            if (isAutomaticSavingSetted == false)
            {
                string newEditForWord = currentWordTextBox.Text;
                string newEditForWordDescription = currentWordDescriptionTextBox.Text;

                VocabularyWord editedVocabularyWord = new VocabularyWord();
                editedVocabularyWord.Word = newEditForWord;
                editedVocabularyWord.WordDescription = newEditForWordDescription;

                int currentIndex = vocabularyManager.CurrentMainVocabularyWordListIndex;
                vocabularyManager.CurrentMainVocabularyWordList[currentIndex] = new VocabularyWord();
                vocabularyManager.CurrentMainVocabularyWordList[currentIndex] = editedVocabularyWord;

                vocabularyManager.saveVocabularyWordListToFile();
                vocabularyManager.loadVocabularyWordListFromFile();

                VocabularyWord vocabularyWord = new VocabularyWord();
                vocabularyWord = vocabularyManager.getSpecificVocabularyWordFromVocabulary(currentIndex);

                int currentVocabularyWordButtonIndex = vocabularyManager.ButtonForWordsCreaterArray[currentIndex].ButtonWordIndex;
                vocabularyManager.ButtonForWordsCreaterArray[currentVocabularyWordButtonIndex].Text = vocabularyWord.Word;
            }
        }

        // Зберігає зміни після редагування слова та/або опису до нього
        // в поточному словнику автоматично при введенні даних в текстові поля
        private void saveChangesInVocabularyWordAutomatically()
        {
            showWordInVocabularyOrderNumberToLabel();

            if (isAutomaticSavingSetted == true)
            {
                string newEditForWord = currentWordTextBox.Text;
                string newEditForWordDescription = currentWordDescriptionTextBox.Text;

                VocabularyWord editedVocabularyWord = new VocabularyWord();
                editedVocabularyWord.Word = newEditForWord;
                editedVocabularyWord.WordDescription = newEditForWordDescription;

                int currentIndex = vocabularyManager.CurrentMainVocabularyWordListIndex;
                vocabularyManager.CurrentMainVocabularyWordList[currentIndex] = new VocabularyWord();
                vocabularyManager.CurrentMainVocabularyWordList[currentIndex] = editedVocabularyWord;

                vocabularyManager.saveVocabularyWordListToFile();
                vocabularyManager.loadVocabularyWordListFromFile();

                VocabularyWord vocabularyWord = new VocabularyWord();
                vocabularyWord = vocabularyManager.getSpecificVocabularyWordFromVocabulary(currentIndex);

                int currentVocabularyWordButtonIndex = vocabularyManager.ButtonForWordsCreaterArray[currentIndex].ButtonWordIndex;
                vocabularyManager.ButtonForWordsCreaterArray[currentVocabularyWordButtonIndex].Text = vocabularyWord.Word;
            }
        }

        // Один із методів, який відображає частину анімації генерування слова та
        // перевіряє наявність згенерованого слова 
        private void waitingForResponseWithAnimation1()
        {
            if (chatGPTApi.IsResponseExcistingNumber)
            {
                string isRequestHasErrors = chatGPTApi.checkForErrors();
                if (isRequestHasErrors.Equals("1"))
                {
                    animationLoadingPanel.Visible = false;
                    createNewWordPanel.Height = 300;
                    createNewWordPanel.Hide();
                    animationLoadingTimer1.Enabled = false;
                    animationLoadingTimer2.Enabled = false;

                    createNewWordPanel.Height = 300;
                    makeEnabledSomeElements();

                    MessageBox.Show("Виникла помилка \n\n Спробуйте зробити наступні кроки:" +
                        "\n\n 1)Перевірте наявність інтернет з'єднання." +
                        "\n 2)Перевірте правильність API ключа" +
                        "\n 3)Виберіть іншу модель ChatGPT.");
                }
                else
                {
                    string response = chatGPTApi.loadResponseFromFile();
                    string newWord = newWordTextBox.Text;
                    newWord = newWord.Trim();
                    newWord = Regex.Replace(newWord, @"\s+", " ");

                    if (newWord.Length >= 2)
                    {
                        newWord = char.ToUpper(newWord[0]) + newWord.Substring(1);
                    }
                    else
                    {
                        newWord = Convert.ToString(char.ToUpper(newWord[0]));
                    }

                    appendNewWordAndWordDescriptionToCurrentVocabulary(newWord, response);


                    int currentVocabularyLastIndex = vocabularyManager.CurrentMainVocabularyWordListLength - 1;
                    VocabularyWord vocabularyWord = vocabularyManager.getSpecificVocabularyWordFromVocabulary(currentVocabularyLastIndex);
                    showWordAndWordDescriptionOnTextBoxes(vocabularyWord);
                    vocabularyManager.createWordListButtons(wordListButtonsPanel, currentWordTextBox, currentWordDescriptionTextBox);
                    showWordInVocabularyOrderNumberToLabel();
                    searchWordFromVocabularyTextBox.Text = "";

                    animationLoadingPanel.Visible = false;
                    animationLoadingTimer1.Enabled = false;
                    animationLoadingTimer2.Enabled = false;

                    createNewWordPanel.Height = 300;

                    makeEnabledSomeElements();
                    createNewWordPanel.Hide();
                    MessageBox.Show("Опис до слова '" + newWord + "' згенеровано\nта додано до словника '" + vocabularyManager.CurrentVocabularyFileName + "'");
                }
            }
            else
            {
                if (animationLoadingPanel.Left >= supportForAnimationPanel.Left + supportForAnimationPanel.Width - animationLoadingPanel.Width)
                {
                    animationLoadingTimer1.Enabled = false;
                    animationLoadingTimer2.Enabled = true;
                }
                else
                {
                    animationLoadingPanel.Left += 10;
                }
            }
        }

        // Один із методів, який відображає частину анімації генерування слова та
        // перевіряє наявність згенерованого слова
        private void waitingForResponseWithAnimation2()
        {
            if (chatGPTApi.IsResponseExcistingNumber)
            {
                string isRequestHasErrors = chatGPTApi.checkForErrors();
                if (isRequestHasErrors.Equals("1"))
                {
                    animationLoadingPanel.Visible = false;
                    createNewWordPanel.Height = 300;
                    createNewWordPanel.Hide();
                    animationLoadingTimer1.Enabled = false;
                    animationLoadingTimer2.Enabled = false;

                    createNewWordPanel.Height = 320;
                    makeEnabledSomeElements();

                    MessageBox.Show("Виникла помилка \n\n Спробуйте зробити наступні кроки:" +
                        "\n\n 1)Перевірте наявність інтернет з'єднання." +
                        "\n 2)Перевірте правильність API ключа" +
                        "\n 3)Виберіть іншу модель ChatGPT.");
                }
                else
                {
                    string response = chatGPTApi.loadResponseFromFile();
                    string newWord = newWordTextBox.Text;
                    newWord = newWord.Trim();
                    newWord = Regex.Replace(newWord, @"\s+", " ");

                    if (newWord.Length >= 2)
                    {
                        newWord = char.ToUpper(newWord[0]) + newWord.Substring(1);
                    }
                    else
                    {
                        newWord = Convert.ToString(char.ToUpper(newWord[0]));
                    }

                    appendNewWordAndWordDescriptionToCurrentVocabulary(newWord, response);

                    int currentVocabularyLastIndex = vocabularyManager.CurrentMainVocabularyWordListLength - 1;
                    VocabularyWord vocabularyWord = vocabularyManager.getSpecificVocabularyWordFromVocabulary(currentVocabularyLastIndex);
                    showWordAndWordDescriptionOnTextBoxes(vocabularyWord);
                    vocabularyManager.createWordListButtons(wordListButtonsPanel, currentWordTextBox, currentWordDescriptionTextBox);
                    showWordInVocabularyOrderNumberToLabel();
                    searchWordFromVocabularyTextBox.Text = "";

                    animationLoadingPanel.Visible = false;
                    makeEnabledSomeElements();
                    createNewWordPanel.Hide();
                    animationLoadingTimer1.Enabled = false;
                    animationLoadingTimer2.Enabled = false;

                    createNewWordPanel.Height = 300;
                    MessageBox.Show("Опис до слова '" + newWord + "' згенеровано\nта додано до словника '" + vocabularyManager.CurrentVocabularyFileName + "'");
                }
            }
            else
            {
                if (animationLoadingPanel.Left <= supportForAnimationPanel.Left)
                {
                    animationLoadingTimer2.Enabled = false;
                    animationLoadingTimer1.Enabled = true;
                }
                else
                {
                    animationLoadingPanel.Left -= 10;
                }
            }
        }

        // Один із методів, який відображає частину анімації генерування слова та
        // перевіряє наявність згенерованого слова
        private void waitingForResponseWithAnimationTimer1_Tick(object sender, EventArgs e)
        {
            waitingForResponseWithAnimation1();
        }

        // Один із методів, який відображає частину анімації генерування слова та
        // перевіряє наявність згенерованого слова
        private void waitingForResponseWithAnimationTimer2_Tick(object sender, EventArgs e)
        {
            waitingForResponseWithAnimation2();
        }

        // Встановлює конкретну модель ChatGPT для налаштуваннь
        private void setGPTModel(string model)
        {
            if (model == "gpt-4-1106-preview")
            {
                chatGPTApi.CurrentSettingsGPTModel = "gpt-4-1106-preview";

                setGPTModelButton1.BackColor = Color.LightSeaGreen;
                setGPTModelButton2.BackColor = Color.DarkCyan;
                setGPTModelButton3.BackColor = Color.DarkCyan;
            }
            else if (model == "gpt-3.5-turbo-16k")
            {
                chatGPTApi.CurrentSettingsGPTModel = "gpt-3.5-turbo-16k";

                setGPTModelButton1.BackColor = Color.DarkCyan;
                setGPTModelButton2.BackColor = Color.LightSeaGreen;
                setGPTModelButton3.BackColor = Color.DarkCyan;
            }
            else if (model == "gpt-3.5-turbo")
            {
                chatGPTApi.CurrentSettingsGPTModel = "gpt-3.5-turbo";

                setGPTModelButton1.BackColor = Color.DarkCyan;
                setGPTModelButton2.BackColor = Color.DarkCyan;
                setGPTModelButton3.BackColor = Color.LightSeaGreen;
            }
        }

        // Завантажує останні налаштування для ChatGPT API
        private void uploadAndSetRecentSettings()
        {
            newSettingsAPIKeyTextBox.Text = chatGPTApi.CurrentSettingsAPIKey;
            currentSettingsGPTModel = Convert.ToString(chatGPTApi.CurrentSettingsGPTModel);
            newSettingsMaxTokensTextBox.Text = chatGPTApi.CurrentSettingsMaxTokens;
            currentSettingsEnglishLevel = chatGPTApi.CurrentSettingsEnglishLevel;

            if (currentSettingsGPTModel.Equals("gpt-4-1106-preview"))
            {
                setGPTModelButton1.BackColor = Color.LightSeaGreen;
                setGPTModelButton2.BackColor = Color.DarkCyan;
                setGPTModelButton3.BackColor = Color.DarkCyan;
            }
            else if (currentSettingsGPTModel.Equals("gpt-3.5-turbo-16k"))
            {
                setGPTModelButton1.BackColor = Color.DarkCyan;
                setGPTModelButton2.BackColor = Color.LightSeaGreen;
                setGPTModelButton3.BackColor = Color.DarkCyan;
            }
            else if (currentSettingsGPTModel.Equals("gpt-3.5-turbo"))
            {
                setGPTModelButton1.BackColor = Color.DarkCyan;
                setGPTModelButton2.BackColor = Color.DarkCyan;
                setGPTModelButton3.BackColor = Color.LightSeaGreen;
            }

            if (currentSettingsEnglishLevel.Equals("Pre-Intermediate (A2)"))
            {
                settingsEnglishLevelButton1.BackColor = Color.LightSeaGreen;
                settingsEnglishLevelButton2.BackColor = Color.DarkCyan;
                settingsEnglishLevelButton3.BackColor = Color.DarkCyan;
            }
            else if (currentSettingsEnglishLevel.Equals("Intermediate (B1)"))
            {
                settingsEnglishLevelButton1.BackColor = Color.DarkCyan;
                settingsEnglishLevelButton2.BackColor = Color.LightSeaGreen;
                settingsEnglishLevelButton3.BackColor = Color.DarkCyan;
            }
            else if (currentSettingsEnglishLevel.Equals("Upper-Intermediate(B2)"))
            {
                settingsEnglishLevelButton1.BackColor = Color.DarkCyan;
                settingsEnglishLevelButton2.BackColor = Color.DarkCyan;
                settingsEnglishLevelButton3.BackColor = Color.LightSeaGreen;
            }
        }

        // Зберігає попередньо задані налаштування
        private void saveSettingChanges()
        {
            int newAPIKEYSettingsLength = (newSettingsAPIKeyTextBox.Text).Length;

            if (newSettingsMaxTokensTextBox.Text == "")
            {
                MessageBox.Show("Введіть максимальну кількість токенів");
            }
            else if (newAPIKEYSettingsLength < 51)
            {
                MessageBox.Show("API ключ введено некоректно");
            }
            else
            {
                makeEnabledSomeElements();
                chatGPTApi.setNewSettings();
                newSettingsPanel.Hide();
                MessageBox.Show("Зміни збережено");
            }
        }

        // Встановлює наперед заданий API ключ для налаштувань
        private void SetNewSettingsAPIKey()
        {
            int newAPIKEYSettingsLength = (newSettingsAPIKeyTextBox.Text).Length;
            if (newAPIKEYSettingsLength >= 51)
            {
                chatGPTApi.CurrentSettingsAPIKey = newSettingsAPIKeyTextBox.Text;
            }
        }

        // Встановлює максимальну, наперед задану, кількість токенів для налаштувань
        private void setNewSettingsMaxTokens()
        {
            string newMaxTokens = newSettingsMaxTokensTextBox.Text;

            if (newMaxTokens.Equals(""))
            {
                chatGPTApi.CurrentSettingsMaxTokens = "1";
            }
            else
            {
                int newMaxTokensInt = Convert.ToInt32(newSettingsMaxTokensTextBox.Text);
                if (newMaxTokensInt > 10000)
                {
                    newSettingsMaxTokensTextBox.Text = "10000";
                    chatGPTApi.CurrentSettingsMaxTokens = Convert.ToString(newMaxTokensInt);
                }
                else
                {
                    chatGPTApi.CurrentSettingsMaxTokens = Convert.ToString(newMaxTokensInt);
                }
            }
        }

        // Встановлює конкретний рівень англійської мови для налаштувань
        private void setEnglishLevel(string sourseEnglishLevel)
        {
            if (sourseEnglishLevel == "Pre-Intermediate (A2)")
            {
                chatGPTApi.CurrentSettingsEnglishLevel = "Pre-Intermediate (A2)";

                settingsEnglishLevelButton1.BackColor = Color.LightSeaGreen;
                settingsEnglishLevelButton2.BackColor = Color.DarkCyan;
                settingsEnglishLevelButton3.BackColor = Color.DarkCyan;
            }
            else if (sourseEnglishLevel == "Intermediate (B1)")
            {
                chatGPTApi.CurrentSettingsEnglishLevel = "Intermediate (B1)";

                settingsEnglishLevelButton1.BackColor = Color.DarkCyan;
                settingsEnglishLevelButton2.BackColor = Color.LightSeaGreen;
                settingsEnglishLevelButton3.BackColor = Color.DarkCyan;
            }
            else if (sourseEnglishLevel == "Upper-Intermediate(B2)")
            {
                chatGPTApi.CurrentSettingsEnglishLevel = "Upper-Intermediate(B2)";

                settingsEnglishLevelButton1.BackColor = Color.DarkCyan;
                settingsEnglishLevelButton2.BackColor = Color.DarkCyan;
                settingsEnglishLevelButton3.BackColor = Color.LightSeaGreen;
            }
        }

        // Встановлює конкретний рівень англійської мови для налаштувань
        private void settingsEnglishLevelButton1_Click(object sender, EventArgs e)
        {
            setEnglishLevel("Pre-Intermediate (A2)");
        }

        // Встановлює конкретний рівень англійської мови для налаштувань
        private void settingsEnglishLevelButton2_Click(object sender, EventArgs e)
        {
            setEnglishLevel("Intermediate (B1)");
        }

        // Встановлює конкретний рівень англійської мови для налаштувань
        private void settingsEnglishLevelButton3_Click(object sender, EventArgs e)
        {
            setEnglishLevel("Upper-Intermediate(B2)");
        }

        // Зберігає попередньо задані налаштування
        private void saveSettingChangesButton_Click(object sender, EventArgs e)
        {
            saveSettingChanges();
        }

        // Встановлює конкретну модель ChatGPT для налаштувань
        private void setGPTModelButton1_Click(object sender, EventArgs e)
        {
            setGPTModel("gpt-4-1106-preview");
        }

        // Встановлює конкретну модель ChatGPT для налаштувань
        private void setGPTModelButton2_Click(object sender, EventArgs e)
        {
            setGPTModel("gpt-3.5-turbo-16k");
        }

        // Встановлює конкретну модель ChatGPT для налаштувань
        private void setGPTModelButton3_Click(object sender, EventArgs e)
        {
            setGPTModel("gpt-3.5-turbo");
        }
        
        // Змінює шрифт у двох текстових полях, де відображаються конретні слово та опис до нього відповідно
        private void changeVocabularyPresentingFont()
        {
            fontChangeNumber++;
            if (fontChangeNumber > 6)
            {
                fontChangeNumber = 1;
            }

            switch (fontChangeNumber)
            {
                case 1:
                    Font font1 = new Font("Times New Roman", 18f, FontStyle.Bold);
                    currentWordTextBox.Font = font1;
                    currentWordDescriptionTextBox.Font = font1;
                    break;

                case 2:
                    Font font2 = new Font("Comic Sans MS", 18f, FontStyle.Bold);
                    currentWordTextBox.Font = font2;
                    currentWordDescriptionTextBox.Font = font2;
                    break;

                case 3:
                    Font font3 = new Font("Arial", 18f, FontStyle.Bold);
                    currentWordTextBox.Font = font3;
                    currentWordDescriptionTextBox.Font = font3;
                    break;
                case 4:
                    Font font4 = new Font("Verdana", 18f, FontStyle.Bold);
                    currentWordTextBox.Font = font4;
                    currentWordDescriptionTextBox.Font = font4;
                    break;
                case 5:
                    Font font5 = new Font("Georgia", 18f, FontStyle.Bold);
                    currentWordTextBox.Font = font5;
                    currentWordDescriptionTextBox.Font = font5;
                    break;
                case 6:
                    Font font6 = new Font("Courier New", 18f, FontStyle.Bold);
                    currentWordTextBox.Font = font6;
                    currentWordDescriptionTextBox.Font = font6;
                    break;
            }
        }

        // Змінює шрифт у двох текстових полях, де відображаються конретні слово та опис до нього відповідно
        private void vocabularyPresentingFontChangerImageBox_Click(object sender, EventArgs e)
        {
            changeVocabularyPresentingFont();
        }

        // Змінює розмір вікна
        private void changeWindowState()
        {
            if (windowState == 0)
            {
                this.WindowState = FormWindowState.Normal;
                rightBorderPanel.Left = closeProgramButton.Left;
                mainProgramPanel.Width = programControlPanel.Width;
                windowState = 1;
            }
            else if (windowState == 1)
            {
                this.WindowState = FormWindowState.Maximized;

                rightBorderPanel.Left = closeProgramButton.Left;
                mainProgramPanel.Width = programControlPanel.Width;
                windowState = 0;
            }
            mainProgramPanel.Focus();
        }

        // Дозволяє або забороняє редагування об'єкта(слова та опису до нього)
        private void allowOrDisallowEditing()
        {
            if (allowEditingCheckBox.Checked)
            {
                string currentVocabulary = vocabularyManager.CurrentVocabularyFileName;
                if (currentVocabulary == allWordsFromMyWocabulariesFileName + ".txt")
                {
                    allowEditingCheckBox.Checked = false;
                    MessageBox.Show("Ви не можете змінювати словник за замовчуванням");
                }
                else
                {
                    currentWordTextBox.ReadOnly = false;
                    currentWordDescriptionTextBox.ReadOnly = false;

                    setAutomaticSavingCheckBox.Enabled = true;

                    isAllowedEditing = true;
                }
            }
            else
            {
                currentWordTextBox.ReadOnly = true;
                currentWordDescriptionTextBox.ReadOnly = true;

                setAutomaticSavingCheckBox.Checked = false;
                setAutomaticSavingCheckBox.Enabled = false;

                isAllowedEditing = false;
            }
        }
        
        // Надає дозвіл на автоматисчне зберігання даних при редагуванні об'єкта(слова та описку до нього)
        private void setAutomaticSaving()
        {
            if (setAutomaticSavingCheckBox.Checked)
            {
                isAutomaticSavingSetted = true;
            }
            else
            {
                isAutomaticSavingSetted = false;
            }
        }

        // Завантажує дані для відображення інструкцій(на панелі "Допомога")
        private void loadInformationForHelp(string informationToLoad)
        {
            if (informationToLoad == "Як налаштувати ChatGPT API.txt")
            {
                string helpInformationFolderPath = Path.Combine(Environment.CurrentDirectory, "Support");

                DataMeneger dataMeneger = new DataMeneger();
                string helpInformation1 = dataMeneger.loadDataFromFile("Як налаштувати ChatGPT API.txt", helpInformationFolderPath);

                helpInformationTextBox.Text = helpInformation1;
            }
            else if (informationToLoad == "Як Керувати словниками.txt")
            {
                string helpInformationFolderPath = Path.Combine(Environment.CurrentDirectory, "Support");

                DataMeneger dataMeneger = new DataMeneger();
                string helpInformation2 = dataMeneger.loadDataFromFile("Як Керувати словниками.txt", helpInformationFolderPath);

                helpInformationTextBox.Text = helpInformation2;
            }
            else if (informationToLoad == "Як додати нове слово.txt")
            {
                string helpInformationFolderPath = Path.Combine(Environment.CurrentDirectory, "Support");

                DataMeneger dataMeneger = new DataMeneger();
                string helpInformation3 = dataMeneger.loadDataFromFile("Як додати нове слово.txt", helpInformationFolderPath);

                helpInformationTextBox.Text = helpInformation3;
            }
            else if (informationToLoad == "Як керувати поточним словником.txt")
            {
                string helpInformationFolderPath = Path.Combine(Environment.CurrentDirectory, "Support");

                DataMeneger dataMeneger = new DataMeneger();
                string helpInformation4 = dataMeneger.loadDataFromFile("Як керувати поточним словником.txt", helpInformationFolderPath);

                helpInformationTextBox.Text = helpInformation4;
            }
        }

        // Завантажує та відображає конкретне питання на панелі "Допомога"
        private void helpInformationButton1_Click(object sender, EventArgs e)
        {
            loadInformationForHelp("Як налаштувати ChatGPT API.txt");
        }

        // Завантажує та відображає конкретне питання на панелі "Допомога"
        private void helpInformationButton2_Click(object sender, EventArgs e)
        {
            loadInformationForHelp("Як Керувати словниками.txt");
        }

        // Завантажує та відображає конкретне питання на панелі "Допомога"
        private void helpInformationButton3_Click(object sender, EventArgs e)
        {
            loadInformationForHelp("Як додати нове слово.txt");
        }

        // Завантажує та відображає конкретне питання на панелі "Допомога"
        private void helpInformationButton4_Click(object sender, EventArgs e)
        {
            loadInformationForHelp("Як керувати поточним словником.txt");
        }

        // Сортує слова у поточному словнику за типом(іменник, дієслово, фраза тощо)
        // за зростанням або за спаданням
        private void sortWordsInVocabularyButton_Click(object sender, EventArgs e)
        {
            sortWordsInVocabulary();
        }

        // Змінює розмір вікна
        private void programControlPanel_DoubleClick(object sender, EventArgs e)
        {
            changeWindowState();
        }

        // Змінює розмір вікна
        private void windowStateChangeButton_Click(object sender, EventArgs e)
        {
            changeWindowState();
        }

        // Видаляє попередньо вибране слово із поточного словника
        private void deleteWordFromCurrentVocabularyButton_Click(object sender, EventArgs e)
        {
            deleteWordFromCurrentVocabulary();
        }

        // Відображає попереднє слово в поточному словнику
        private void showPreviousWordFromCurrentVocabularyButton_Click(object sender, EventArgs e)
        {
            showPreviousWordFromCurrentVocabulary();
        }

        // Відображає наступне слово в поточному словнику
        private void showNextWordFromCurrentVocabularyButton_Click(object sender, EventArgs e)
        {
            showNextWordFromCurrentVocabulary();
        }

        // Запускає сторонню програму із вбудованим штучним інтелектом ChatGPT,
        // який генерує наперед задане слово(якщо його ще немає в словнику)
        private void generateNewWordButton_Click(object sender, EventArgs e)
        {
            generateNewWord();
        }

        // Дозволяє переміщувати головне вікно програми
        // за допомогою конкретної панелі
        private void programControlPanel_MouseDown(object sender, MouseEventArgs e)
        {
            isDraggingAllowed = true;
            shift = new Point(e.X, e.Y);
        }

        // переміщує головне вікно програми
        // за допомогою конкретної панелі
        private void programControlPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDraggingAllowed)
            {
                Point newLocation = this.PointToScreen(new Point(e.X, e.Y));
                this.Location = new Point(newLocation.X - shift.X, newLocation.Y - shift.Y);
            }
        }

        // Забороняє переміщувати головне вікно програми
        // за допомогою конкретної панелі
        private void programControlPanel_MouseUp(object sender, MouseEventArgs e)
        {
            isDraggingAllowed = false;
        }

        // Зберігає зміни після редагування слова та/або опису до нього в поточному словнику
        // при натисненні клавіші Enter
        private void currentWordTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (isAllowedEditing)
                {
                    saveEditedVocabularyWord();
                    MessageBox.Show("Зміни збережено");
                }
            }
        }

        // Зберігає зміни після редагування слова та/або опису до нього в поточному словнику
        // при натисненні клавіші Enter
        private void currentWordDescriptionTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (isAllowedEditing)
                {
                    saveEditedVocabularyWord();
                    MessageBox.Show("Зміни збережено");
                }
            }
        }

        // Забороняє вводити деякі символи в текстове поле на панелі "Новий словник"
        private void newVocabularyTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\\' || e.KeyChar == '/' || e.KeyChar == ':' ||
                   e.KeyChar == '*' || e.KeyChar == '?' || e.KeyChar == '"' ||
                   e.KeyChar == '<' || e.KeyChar == '>' || e.KeyChar == '|')
            {
                e.Handled = true;
                MessageBox.Show($"Ви не можете ввести символ '{e.KeyChar}'");
            }
        }

        // Відслідковує натискання клавіш, які виконують деякі функції програми 
        private void mainOnPreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                bool isActionPerformed = false;
                if (myVocabulariesMenegerPanel.Visible && !renameVocabularyPanel.Visible && !deleteVocabularyPanel.Visible)
                {
                    hideVocabularyManagerPanel(); isActionPerformed = true;
                }
                else if (myVocabulariesMenegerPanel.Visible && renameVocabularyPanel.Visible && !deleteVocabularyPanel.Visible)
                {
                    renameVocabularyPanel.Visible = false;
                }
                else if (myVocabulariesMenegerPanel.Visible && !renameVocabularyPanel.Visible && deleteVocabularyPanel.Visible)
                {
                    deleteVocabularyPanel.Visible = false;
                }
                else if (createNewVocabularyPanel.Visible)
                {
                    createNewVocabularyPanel.Visible = false; isActionPerformed = true;
                }
                else if (newSettingsPanel.Visible)
                {
                    newSettingsPanel.Visible = false; isActionPerformed = true;
                }
                else if (helpInformationPanel.Visible)
                {
                    helpInformationPanel.Visible = false; isActionPerformed = true;
                }
                else if (aboutProgramPanel.Visible)
                {
                    aboutProgramPanel.Visible = false; isActionPerformed = true;
                }
                else if (deleteWordFromCurrentVocabularyPanel.Visible)
                {
                    deleteWordFromCurrentVocabularyPanel.Visible = false; isActionPerformed = true;
                }
                else if (createNewWordPanel.Visible)
                {
                    createNewWordPanel.Visible = false; isActionPerformed = true;
                }
                else if (sortVocabularyWordsPanel.Visible)
                {
                    sortVocabularyWordsPanel.Visible = false; isActionPerformed = true;
                }

                if (isActionPerformed == true)
                {
                    makeEnabledSomeElements(); mainProgramPanel.Focus();
                }
            }
            else if (e.KeyCode == Keys.Left)
            {
                if (myVocabulariesMenegerPanel.Visible == false
                    && createNewVocabularyPanel.Visible == false
                    && newSettingsPanel.Visible == false
                    && aboutProgramPanel.Visible == false
                    && deleteWordFromCurrentVocabularyPanel.Visible == false
                    && createNewWordPanel.Visible == false
                    && sortVocabularyWordsPanel.Visible == false)
                {
                    showPreviousWordFromCurrentVocabulary();
                }
            }
            else if (e.KeyCode == Keys.Right)
            {
                if (myVocabulariesMenegerPanel.Visible == false
                    && createNewVocabularyPanel.Visible == false
                    && newSettingsPanel.Visible == false
                    && aboutProgramPanel.Visible == false
                    && deleteWordFromCurrentVocabularyPanel.Visible == false
                    && createNewWordPanel.Visible == false
                    && sortVocabularyWordsPanel.Visible == false)
                {
                    showNextWordFromCurrentVocabulary();
                }
            }
            else if (e.KeyCode == Keys.Enter)
            {
                if (myVocabulariesMenegerPanel.Visible && !renameVocabularyPanel.Visible && !deleteVocabularyPanel.Visible)
                {
                    loadVocabulary();
                }
                else if (myVocabulariesMenegerPanel.Visible && renameVocabularyPanel.Visible && !deleteVocabularyPanel.Visible)
                {
                    renameVocabulary();
                }
                else if (myVocabulariesMenegerPanel.Visible && !renameVocabularyPanel.Visible && deleteVocabularyPanel.Visible)
                {
                    deleteVocabulary();
                }
                else if (createNewVocabularyPanel.Visible)
                {
                    createNewVocabulary();
                }
                else if (newSettingsPanel.Visible)
                {
                    saveSettingChanges();
                }
                else if (helpInformationPanel.Visible)
                {
                    helpInformationPanelHide();
                }
                else if (aboutProgramPanel.Visible)
                {
                    hideInformationAboutProgramPanel();
                }
                else if (deleteWordFromCurrentVocabularyPanel.Visible)
                {
                    deleteWordFromCurrentVocabulary();
                }
                else if (createNewWordPanel.Visible)
                {
                    generateNewWord();
                }
                else if (sortVocabularyWordsPanel.Visible)
                {
                    configureSortingVocabularyWordsInCurrentVocabularyPanelHide();
                }
                else if (saveNewWordPanel.Visible)
                {
                    saveNewWordToCurrentVocabulary();
                }
            }
            else if (e.KeyCode == Keys.F1)
            {
                if (myVocabulariesMenegerPanel.Visible == false
                    && createNewVocabularyPanel.Visible == false
                    && newSettingsPanel.Visible == false
                    && aboutProgramPanel.Visible == false
                    && deleteWordFromCurrentVocabularyPanel.Visible == false
                    && createNewWordPanel.Visible == false
                    && sortVocabularyWordsPanel.Visible == false)
                {
                    showHelpPanel();
                }
            }
        }

        // Забороняє вводити деякі символи в текстове поле на панелі "Новий словник"
        private void newNameForVocabularyTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\\' || e.KeyChar == '/' || e.KeyChar == ':' ||
                    e.KeyChar == '*' || e.KeyChar == '?' || e.KeyChar == '"' ||
                    e.KeyChar == '<' || e.KeyChar == '>' || e.KeyChar == '|')
            {
                e.Handled = true;
                MessageBox.Show($"Ви не можете ввести символ '{e.KeyChar}'");
            }
        }

        // Шукає попередньо задане слово в поточному словнику та при наявності відображає його.
        // В іншому випадку відображає панель "Нове слово"
        private void findWordFromVocabularyTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                findWordInVocabulary();
            }
        }

        // Встановлює наперед заданий API ключ для налаштувань
        private void newSettingsAPIKeyTextBox_TextChanged(object sender, EventArgs e)
        {
            SetNewSettingsAPIKey();
        }

        // Встановлює максимальну, наперед задану, кількість токенів для налаштувань
        private void newSettingsMaxTokensTextBox_TextChanged(object sender, EventArgs e)
        {
            setNewSettingsMaxTokens();
        }

        // Дозволяє введення лише цифрових даних в текстове поле
        private void newSettingsMaxTokensTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show($"Ви не можете ввести символ {e.KeyChar}");
            }
        }

        // Дозволяє або забороняє редагування об'єкта(слова та опису до нього)
        private void allowOrDisallowEditingCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            allowOrDisallowEditing();
        }

        // Надає дозвіл на автоматисчне зберігання даних при редагуванні об'єкта(слова та опису до нього)
        private void setAutomaticSavingCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            setAutomaticSaving();
        }

        // Зберігає зміни під час редагування слова та/або опису до нього в поточному словнику
        private void currentWordTextBox_TextChanged(object sender, EventArgs e)
        {
            saveChangesInVocabularyWordAutomatically();
        }

        // Зберігає зміни під час редагування слова та/або опису до нього в поточному словнику
        private void currentWordDescriptionTextBox_TextChanged(object sender, EventArgs e)
        {
            saveChangesInVocabularyWordAutomatically();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            saveNewWordToCurrentVocabulary();
        }

        private async void saveNewWordToCurrentVocabulary()
        {
            string newWord = searchWordFromVocabularyTextBox.Text;

            newWord = newWord.Trim();
            newWord = Regex.Replace(newWord, @"\s+", " ");

            if (newWord.Length >= 2)
            {
                newWord = char.ToUpper(newWord[0]) + newWord.Substring(1);
            }
            else
            {
                newWord = Convert.ToString(char.ToUpper(newWord[0]));
            }

            chatGPTApi.TextToRespond = newWord;
            chatGPTApi.SetRespondUkrTranslation();
            await chatGPTApi.generateResponse();
            string response = chatGPTApi.loadResponseFromFile();
            string description = response;

            appendNewWordAndWordDescriptionToCurrentVocabulary(newWord, description);

            int currentVocabularyLastIndex = vocabularyManager.CurrentMainVocabularyWordListLength - 1;
            VocabularyWord vocabularyWord = vocabularyManager.getSpecificVocabularyWordFromVocabulary(currentVocabularyLastIndex);
            showWordAndWordDescriptionOnTextBoxes(vocabularyWord);
            vocabularyManager.createWordListButtons(wordListButtonsPanel, currentWordTextBox, currentWordDescriptionTextBox);
            showWordInVocabularyOrderNumberToLabel();
            searchWordFromVocabularyTextBox.Text = "";

            saveNewWordPanel.Hide();
            makeEnabledSomeElements();
        }

        private void trainingButton_Click(object sender, EventArgs e)
        {
            TrainingForm trainingForm = new TrainingForm();
            trainingForm.Show();

            trainingForm.CurrentMainVocabularyWordList = vocabularyManager.CurrentMainVocabularyWordList;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            saveNewWordPanel.Hide();
            makeEnabledSomeElements();
        }
    }
}
