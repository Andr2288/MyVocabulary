using Microsoft.Scripting.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;



namespace MyVocabulary
{
    public class VocabularyManager : IVocabularyMeneger
    {
        private string[] allVocabulariesFilePathsArray = null;
        private List<String> allVocabularyFileNameList = new List<string>();
        private string allWordsFromMyWocabulariesFileName = "Словник за замовчуванням.txt";
        private bool isAllWordsVocabularyLoaded = false;

        private List<VocabularyWord> currentMainVocabularyWordList = new List<VocabularyWord>();
        private VocabularyWord currentVocabularyWord = new VocabularyWord();
        private ButtonForVocabulariesNamesCreater[] buttonForVocabulariesNamesCreaterArray = null;

        private string mainVocabulariesFolderPath = Environment.CurrentDirectory;
        private string vocabulariesFolderPathAndFolderName = Path.Combine(Environment.CurrentDirectory, "Vocabularies");
        private string forVocabularyiesListingImagePath = Path.Combine(Environment.CurrentDirectory, "Images");

        private Font forButtonsWordsListFont = new Font("Microsoft Sans Serif", 16.2f, FontStyle.Bold);
        private Font forVocabulariesListFont = new Font("Microsoft Sans Serif", 16.2f, FontStyle.Bold);

        private DataMeneger dataMeneger = new DataMeneger();
        private VocabularyManager mainVocabularyManager;
        private ButtonForWordsCreater[] buttonForWordsCreaterArray = null;

        private string currentVocabularyFileName = null;
        private string newCurrentVocabularyFileName = null;
        private int currentMainVocabularyWordListLength = 0;
        private int currentMainVocabularyWordListIndex = 0;
        private string failedVocabularyFileName = null;

        public string[] AllVocabulariesFilePathsArray
        {
            get { return allVocabulariesFilePathsArray; }
            set { allVocabulariesFilePathsArray = value; }
        }

        public string MainVocabulariesFolderPath
        {
            get { return mainVocabulariesFolderPath; }
            set { mainVocabulariesFolderPath = value; }
        }

        public string VocabulariesFolderPathAndFolderName
        {
            get { return vocabulariesFolderPathAndFolderName; }
            set { vocabulariesFolderPathAndFolderName = value; }
        }

        public List<String> AllVocabularyFileNameList
        {
            get { return allVocabularyFileNameList; }
            set { allVocabularyFileNameList = value; }
        }

        public string AllWordsFromMyWocabulariesFileName
        {
            get { return allWordsFromMyWocabulariesFileName; }
            set { allWordsFromMyWocabulariesFileName = value; }
        }

        public List<VocabularyWord> CurrentMainVocabularyWordList
        {
            get { return currentMainVocabularyWordList; }
            set { currentMainVocabularyWordList = value; }
        }
        public VocabularyWord CurrentVocabularyWord
        {
            get { return currentVocabularyWord; }
            set { currentVocabularyWord = value; }
        }
        public string CurrentVocabularyFileName
        {
            get { return currentVocabularyFileName; }
            set { currentVocabularyFileName = value + ".txt"; }
        }

        public string NewCurrentVocabularyFileName
        {
            get
            {
                return newCurrentVocabularyFileName;
            }
            set
            {
                if (value == null)
                {
                    newCurrentVocabularyFileName = null;
                }
                else
                {
                    newCurrentVocabularyFileName = value + ".txt";
                }
            }
        }

        public int CurrentMainVocabularyWordListLength
        {
            get { return currentMainVocabularyWordList.Count; }
            set { currentMainVocabularyWordListLength = value; }
        }

        public int CurrentMainVocabularyWordListIndex
        {
            get
            {
                return currentMainVocabularyWordListIndex;
            }
            set
            {
                currentMainVocabularyWordListIndex = value;
            }
        }

        public string FailedVocabularyFileName
        {
            get { return failedVocabularyFileName; }
            set { failedVocabularyFileName = value; }
        }


        public VocabularyManager MainVocabularyManager
        {
            get { return mainVocabularyManager; }
            set { mainVocabularyManager = value; }
        }

        public bool IsAllWordsLoaded
        {
            get { return isAllWordsVocabularyLoaded; }
            set { isAllWordsVocabularyLoaded = value; }
        }

        public ButtonForWordsCreater[] ButtonForWordsCreaterArray
        {
            get { return buttonForWordsCreaterArray; }
            set { buttonForWordsCreaterArray = value; }
        }

        public ButtonForVocabulariesNamesCreater[] ButtonForVocabulariesNamesCreaterArray
        {
            get { return buttonForVocabulariesNamesCreaterArray; }
            set { buttonForVocabulariesNamesCreaterArray  = value; }
        }

        public string ForVocabularyiesListingImagePath
        {
            get { return forVocabularyiesListingImagePath; }
            set {  forVocabularyiesListingImagePath = value; }
        }

        public Font ForButtonsWordsListFont
        {
            get { return forButtonsWordsListFont; }
            set { forButtonsWordsListFont = value; }
        }

        public Font ForVocabulariesListFont
        {
            get { return forVocabulariesListFont; }
            set { forVocabulariesListFont  = value; }
        }

        public DataMeneger SourseDataMeneger
        {
            get { return dataMeneger; }
            set { dataMeneger = value; }
        }

        public VocabularyManager()
        {

        }
        public VocabularyManager(string sourseMainPathForVocabularies)
        {
            configureStartParameters(sourseMainPathForVocabularies);
        }

        ~VocabularyManager()
        {
            Console.WriteLine("Об'єкт видалено");
        }

        // Встановлює початкові налаштування для коректної роботи програми
        private void configureStartParameters(string sourseMainPathForVocabularies)
        {
            mainVocabulariesFolderPath = sourseMainPathForVocabularies;

            if (!Directory.Exists(vocabulariesFolderPathAndFolderName))
            {
                Directory.CreateDirectory(vocabulariesFolderPathAndFolderName);
            }

            dataMeneger.deleteFile(allWordsFromMyWocabulariesFileName, vocabulariesFolderPathAndFolderName);
            dataMeneger.createFile(vocabulariesFolderPathAndFolderName, allWordsFromMyWocabulariesFileName);

            currentMainVocabularyWordList = new List<VocabularyWord>();
            loadAllWordsFromMyWocabularies(true);
            currentVocabularyFileName = allWordsFromMyWocabulariesFileName;
            currentMainVocabularyWordListLength = currentMainVocabularyWordList.Count;

            currentMainVocabularyWordListIndex = 0;
        }

        // Зберігає конкретний словник в текстовий файл
        public void saveVocabularyWordListToFile(string sourseFolderPath, string sourseFileName, List<VocabularyWord> sourseListToSave)
        {
            dataMeneger.createFile(vocabulariesFolderPathAndFolderName, currentVocabularyFileName);

            try
            {
                string vocabularyFilePath = Path.Combine(sourseFolderPath, sourseFileName); // Об'єднайте шлях та ім'я файлу

                using (StreamWriter myWriter = new StreamWriter(vocabularyFilePath))
                {
                    foreach (VocabularyWord eachWordInVocabulary in sourseListToSave)
                    {
                        eachWordInVocabulary.Word = eachWordInVocabulary.Word.Replace("###$$###", "");
                        eachWordInVocabulary.WordDescription = eachWordInVocabulary.WordDescription.Replace("###$$###", "");

                        myWriter.WriteLine(eachWordInVocabulary.Word);
                        myWriter.WriteLine("###$$###");
                        myWriter.WriteLine(eachWordInVocabulary.WordDescription);
                        myWriter.WriteLine("###$$###");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Виникла помилка {ex.Message}");
            }
        }

        // Зберігає конкретний словник в текстовий файл 
        public void saveVocabularyWordListToFile()
        {
            saveVocabularyWordListToFile(vocabulariesFolderPathAndFolderName, currentVocabularyFileName, currentMainVocabularyWordList);
        }

        // Завантажує конкретний словник з текстового файлу
        public List<VocabularyWord> loadVocabularyWordListFromFile(string sourseFolderPath, string sourseFileName)
        {
            List<VocabularyWord> vocabularyWordsToReturnList = new List<VocabularyWord>();
            string vocabularyFilePath = Path.Combine(sourseFolderPath, sourseFileName);

            string dataLoadedBuffer = "";

            try
            {
                using (StreamReader myReader = new StreamReader(vocabularyFilePath))
                {
                    bool isContinueLoadingData = true;
                    bool isInnerWhileCycleWorks = true;
                    string mainDataToLoad = "";

                    while (isContinueLoadingData)
                    {
                        VocabularyWord vocabularyWordToAppend = new VocabularyWord();
                        do
                        {
                            mainDataToLoad = myReader.ReadLine();
                            if (mainDataToLoad == null)
                            {
                                isContinueLoadingData = false;
                                break;
                            }

                            if (mainDataToLoad != "###$$###")
                            {
                                dataLoadedBuffer += mainDataToLoad;
                            }
                            else
                            {
                                isInnerWhileCycleWorks = false;
                            }

                        } while (isInnerWhileCycleWorks);

                        dataLoadedBuffer = dataLoadedBuffer.Replace("\n", "");
                        vocabularyWordToAppend.Word = dataLoadedBuffer;
                        dataLoadedBuffer = "";

                        isInnerWhileCycleWorks = true;

                        do
                        {
                            mainDataToLoad = myReader.ReadLine();
                            if (mainDataToLoad == null)
                            {
                                isContinueLoadingData = false;
                                break;
                            }

                            if (mainDataToLoad != "###$$###")
                            {
                                dataLoadedBuffer += mainDataToLoad + Environment.NewLine;
                            }
                            else
                            {
                                isInnerWhileCycleWorks = false;
                            }
                        } while (isInnerWhileCycleWorks);

                        dataLoadedBuffer = Regex.Replace(dataLoadedBuffer, @"(\n\s*)+", Environment.NewLine + Environment.NewLine);
                        vocabularyWordToAppend.WordDescription = dataLoadedBuffer;
                        dataLoadedBuffer = "";

                        isInnerWhileCycleWorks = true;

                        vocabularyWordsToReturnList.Add(vocabularyWordToAppend);
                    }
                    vocabularyWordsToReturnList.RemoveAt(vocabularyWordsToReturnList.Count - 1);
                    return vocabularyWordsToReturnList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Виникла помилка {ex.Message}");
                return null;
            }
        }

        // Завантажує конкретний словник з текстового файлу
        public void loadVocabularyWordListFromFile()
        {
            currentMainVocabularyWordList = loadVocabularyWordListFromFile(vocabulariesFolderPathAndFolderName, currentVocabularyFileName);
        }

        // Повертає конкретний об’єкт(слово та опис до нього) із поточного словника
        public VocabularyWord getSpecificVocabularyWordFromVocabulary(int vocabularyWordInVocabularyIndex)
        {
            currentMainVocabularyWordListIndex = vocabularyWordInVocabularyIndex;

            if (currentMainVocabularyWordListLength != 0)
            {
                currentVocabularyWord = currentMainVocabularyWordList[currentMainVocabularyWordListIndex];
                return currentVocabularyWord;
            }
            else
            {
                return null;
            }
        }

        // Додає новий об’єкт(слово та опис до нього) до поточного словника
        public void appendNewWordToVocabulary(VocabularyWord sourseVocabularyWord)
        {
            dataMeneger.createFile(vocabulariesFolderPathAndFolderName, currentVocabularyFileName);
            VocabularyWord newVocabularyWord = sourseVocabularyWord;

            newVocabularyWord.Word = sourseVocabularyWord.Word;
            newVocabularyWord.WordDescription = sourseVocabularyWord.WordDescription;


            dataMeneger.createFile(vocabulariesFolderPathAndFolderName, currentVocabularyFileName);
            currentMainVocabularyWordList.Add(newVocabularyWord);
            saveVocabularyWordListToFile(vocabulariesFolderPathAndFolderName, currentVocabularyFileName, currentMainVocabularyWordList);


            currentMainVocabularyWordListIndex = currentMainVocabularyWordList.Count - 1;
            currentMainVocabularyWordListLength = currentMainVocabularyWordList.Count;
        }

        // Повертає наступний об’єкт(слово та опис до нього) відносно поточного
        public VocabularyWord getNextVocabularyWord()
        {
            if (currentMainVocabularyWordListLength != 0 && currentMainVocabularyWordListIndex < currentMainVocabularyWordListLength - 1)
            {
                currentMainVocabularyWordListIndex += 1;
                currentVocabularyWord = currentMainVocabularyWordList[currentMainVocabularyWordListIndex];
                return currentVocabularyWord;
            }
            else
            {
                return null;
            }
        }

        // Повертає попередній об’єкт(слово та опис до нього) відносно поточного
        public VocabularyWord getPreviousVocabularyWord()
        {
            if (currentMainVocabularyWordListLength != 0 && currentMainVocabularyWordListIndex > 0)
            {
                currentMainVocabularyWordListIndex--;
                currentVocabularyWord = currentMainVocabularyWordList[currentMainVocabularyWordListIndex];
                return currentVocabularyWord;
            }
            else
            {
                return null;
            }
        }

        // Створює новий словник
        public int createVocabulary()
        {
            string newVocabularyFileName = newCurrentVocabularyFileName;
            string newVocabularyFilePath = Path.Combine(vocabulariesFolderPathAndFolderName, newVocabularyFileName);

            if (!File.Exists(newVocabularyFilePath))
            {
                try
                {
                    File.Create(newVocabularyFilePath).Close();

                    currentMainVocabularyWordListIndex = 0;
                    currentVocabularyFileName = newVocabularyFileName;
                    return 1;
                }
                catch
                {
                    MessageBox.Show($"Виникла помилка\n\nМожливо ви ввели некоректні символи");
                    return 2;
                }

            }
            else
            {
                return 2;
            }
        }

        // Завантажує попередньо вибраний словник
        public void changeVocabulary(string sourseVocabularyFileName)
        {
            string vocabularyToChangeFilePath = Path.Combine(vocabulariesFolderPathAndFolderName, newCurrentVocabularyFileName);


            if (File.Exists(vocabularyToChangeFilePath))
            {
                if (sourseVocabularyFileName == allWordsFromMyWocabulariesFileName)
                {
                    loadAllWordsFromMyWocabularies(true);
                }
                else
                {
                    currentVocabularyFileName = newCurrentVocabularyFileName;
                    currentMainVocabularyWordList = loadVocabularyWordListFromFile(vocabulariesFolderPathAndFolderName, newCurrentVocabularyFileName);

                    currentMainVocabularyWordListLength = currentMainVocabularyWordList.Count;
                    currentMainVocabularyWordListIndex = 0;
                    newCurrentVocabularyFileName = null;
                }
            }
            else
            {
                newCurrentVocabularyFileName = null;
            }
        }

        // Завантажує всі створені словники
        public int loadAllWordsFromMyWocabularies(bool load)
        {
            if (load == true)
            {
                retrieveVocabulariesNamesFromFolder();
            }

            currentMainVocabularyWordList = new List<VocabularyWord>();

            List<VocabularyWord> vocabularyBuffer = new List<VocabularyWord>();
            int wordsCount = 0;

            for (int i = 0; i < allVocabularyFileNameList.Count; i++)
            {
                vocabularyBuffer = new List<VocabularyWord>();

                vocabularyBuffer = loadVocabularyWordListFromFile(vocabulariesFolderPathAndFolderName, allVocabularyFileNameList[i] + ".txt");

                if (vocabularyBuffer.Count > 0 && load == true)
                {
                    currentMainVocabularyWordList.AddRange(vocabularyBuffer);
                }
                else if(vocabularyBuffer.Count > 0 && load == false)
                {
                    wordsCount += vocabularyBuffer.Count;
                }
            }

            currentVocabularyFileName = allWordsFromMyWocabulariesFileName;
            currentMainVocabularyWordListLength = currentMainVocabularyWordList.Count;
            currentMainVocabularyWordListIndex = 0;

            return wordsCount;
        }

        // Створює та відображає елементи Button, кожен з яких відповідає за конкретне слово в поточному словнику
        public void createWordListButtons(Panel sourseButtonsToAttachPanel, TextBox sourseWordtextBox, TextBox sourseWordDescriptionTextBox)
        {
            sourseButtonsToAttachPanel.Controls.Clear();
            currentMainVocabularyWordList.Reverse();

            ButtonForWordsCreater[] buttonForWordArray = new ButtonForWordsCreater[currentMainVocabularyWordList.Count];                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                
            for (int i = 0, j = buttonForWordArray.Length - 1; i < buttonForWordArray.Length; i++, j--)
            {
                buttonForWordArray[i] = new ButtonForWordsCreater(sourseWordtextBox, sourseWordDescriptionTextBox, currentMainVocabularyWordList[i], mainVocabularyManager, sourseButtonsToAttachPanel);
                buttonForWordArray[i].ButtonWordIndex = j;

                buttonForWordArray[i].Height = 50;
                buttonForWordArray[i].Dock = DockStyle.Top;
                buttonForWordArray[i].BackColor = Color.LightSeaGreen;
                buttonForWordArray[i].Font = forButtonsWordsListFont;
                buttonForWordArray[i].ForeColor = Color.WhiteSmoke;
                buttonForWordArray[i].Text = buttonForWordArray[i].VocabularyWordAttachedToButton.Word;
                buttonForWordArray[i].FlatStyle = FlatStyle.Flat;
                buttonForWordArray[i].FlatAppearance.BorderSize = 1;
                buttonForWordArray[i].FlatAppearance.BorderColor = Color.Teal;
                buttonForWordArray[i].Cursor = Cursors.Hand;

                sourseButtonsToAttachPanel.Controls.Add(buttonForWordArray[i]);
            }
            currentMainVocabularyWordList.Reverse();

            buttonForWordsCreaterArray = new ButtonForWordsCreater[currentMainVocabularyWordList.Count];
            buttonForWordsCreaterArray = buttonForWordArray;
        }

        // Отримує тип слова(іменник, дієслово, фраза тощо) із словника за його описом 
        private string retrieveTypeOfWord(string sourseVocabularyWordDescription)
        {
            string wordTypePattern = @"\/(\w+)\/";

            Regex myRegex = new Regex(wordTypePattern);

            MatchCollection myRegexMatches = myRegex.Matches(sourseVocabularyWordDescription);

            string newWordType = "";
            if (myRegexMatches.Count > 0)
            {
                newWordType = myRegexMatches[0].Groups[1].Value;
            }
            else
            {
                return "Інші";
            }

            newWordType = newWordType.ToLower();

            if (myRegexMatches.Count > 0)
            {
                if (newWordType == "noun") { newWordType = "Іменник"; }
                else if (newWordType == "adjective") { newWordType = "Прикметник"; }
                else if (newWordType == "verb") { newWordType = "Дієслово"; }
                else if (newWordType == "adverb") { newWordType = "Прислівник"; }
                else if (newWordType == "pronoun") { newWordType = "Займенник"; }
                else { newWordType = "Інші"; }

                return newWordType;
            }
            else
            {
                newWordType = "Інші";
                return newWordType;
            }
        }

        // Витягує назву кожного словника в директорії за його шляхом
        public void retrieveVocabulariesNamesFromFolder()
        {
            allVocabularyFileNameList = new List<string>();

            if (Directory.Exists(vocabulariesFolderPathAndFolderName))
            {
                allVocabulariesFilePathsArray = Directory.GetFiles(vocabulariesFolderPathAndFolderName);
            }

            for (int i = 0; i < allVocabulariesFilePathsArray.Length; i++)
            {
                string fileNameWhithinPathPattern = @"\\([!@\s#$%^\w&*()_]+)\.txt";

                Regex myRegex = new Regex(fileNameWhithinPathPattern);

                MatchCollection myRegexMatches = myRegex.Matches(allVocabulariesFilePathsArray[i]);

                if (myRegexMatches.Count > 0)
                {
                    string newFileName = myRegexMatches[0].Groups[1].Value;
                    allVocabularyFileNameList.Add(newFileName);
                }
            }
        }

        // Створює та відображає елементи Button, кожен з яких відповідає за конкретний словник в директорії
        public void createVocabularyNameButtonList(Panel sourseVocabularyNameButtonToAttachPanel)
        {
            sourseVocabularyNameButtonToAttachPanel.Controls.Clear();

            ButtonForVocabulariesNamesCreater[] buttonsForVocabulariesNamesCreaterArray = new ButtonForVocabulariesNamesCreater[allVocabularyFileNameList.Count];
            int newVocabularyCapacity = 0;

            for (int i = 0; i < buttonsForVocabulariesNamesCreaterArray.Length; i++)
            {
                buttonsForVocabulariesNamesCreaterArray[i] = new ButtonForVocabulariesNamesCreater(mainVocabularyManager, sourseVocabularyNameButtonToAttachPanel);

                List<VocabularyWord> wordsBuff = new List<VocabularyWord>();

                if (allVocabularyFileNameList[i] + ".txt" == allWordsFromMyWocabulariesFileName)
                {
                    newVocabularyCapacity = loadAllWordsFromMyWocabularies(false);                }
                else
                {
                    wordsBuff = loadVocabularyWordListFromFile(vocabulariesFolderPathAndFolderName, allVocabularyFileNameList[i] + ".txt");
                    newVocabularyCapacity = wordsBuff.Count;
                }

                buttonsForVocabulariesNamesCreaterArray[i].VocabularyCapacity = newVocabularyCapacity;
                buttonsForVocabulariesNamesCreaterArray[i].ButtonVocabularyNameAttached = allVocabularyFileNameList[i];

                buttonsForVocabulariesNamesCreaterArray[i].Height = 55;
                buttonsForVocabulariesNamesCreaterArray[i].Dock = DockStyle.Top;
                buttonsForVocabulariesNamesCreaterArray[i].BackColor = Color.DarkCyan;
                buttonsForVocabulariesNamesCreaterArray[i].Font = forVocabulariesListFont;
                buttonsForVocabulariesNamesCreaterArray[i].ForeColor = Color.WhiteSmoke;
                buttonsForVocabulariesNamesCreaterArray[i].Text = buttonsForVocabulariesNamesCreaterArray[i].ButtonVocabularyNameAttached;
                buttonsForVocabulariesNamesCreaterArray[i].FlatStyle = FlatStyle.Flat;
                buttonsForVocabulariesNamesCreaterArray[i].FlatAppearance.BorderSize = 1;
                buttonsForVocabulariesNamesCreaterArray[i].FlatAppearance.BorderColor = Color.Teal;

                string imagePath = Path.Combine(forVocabularyiesListingImagePath, "book_dictionary.png");
                Image myImage = Image.FromFile(imagePath);

                buttonsForVocabulariesNamesCreaterArray[i].TextImageRelation = TextImageRelation.ImageBeforeText;
                buttonsForVocabulariesNamesCreaterArray[i].ImageAlign = ContentAlignment.MiddleLeft;
                buttonsForVocabulariesNamesCreaterArray[i].TextAlign = ContentAlignment.MiddleLeft;
                buttonsForVocabulariesNamesCreaterArray[i].Image = myImage;

                sourseVocabularyNameButtonToAttachPanel.Controls.Add(buttonsForVocabulariesNamesCreaterArray[i]);
            }

            buttonForVocabulariesNamesCreaterArray = new ButtonForVocabulariesNamesCreater[allVocabularyFileNameList.Count];
            buttonForVocabulariesNamesCreaterArray = buttonsForVocabulariesNamesCreaterArray;
        }

        // Міняє властивість BackColor для елементів Button,
        // які відповідають за  конкретний словник у директорії
        public void colorVocabularyNameButtonList()
        {
            for (int i = 0; i < buttonForVocabulariesNamesCreaterArray.Length; i++)
            {
                buttonForVocabulariesNamesCreaterArray[i].BackColor = Color.DarkCyan;
            }
        }

        // Сортує словники за  їхньою назвою за зростанням або спаданням
        // в залежності від параметра sourseComboBox типу ComboBox
        public void sortVocabularyByName(ComboBox sourseComboBox)
        {
            if (sourseComboBox.SelectedIndex == 0)
            {
                if (allVocabularyFileNameList.Count > 0)
                {
                    bool swappedElement;
                    do
                    {
                        swappedElement = false;

                        for (int i = 1; i < allVocabularyFileNameList.Count; i++)
                        {
                            if (string.Compare(allVocabularyFileNameList[i - 1], allVocabularyFileNameList[i]) > 0)
                            {
                                string temporaryValue = allVocabularyFileNameList[i - 1];
                                allVocabularyFileNameList[i - 1] = allVocabularyFileNameList[i];
                                allVocabularyFileNameList[i] = temporaryValue;

                                swappedElement = true;
                            }
                        }

                    } while (swappedElement);
                }
                else
                {
                    MessageBox.Show("Словник наразі порожній");
                }
                allVocabularyFileNameList.Reverse();
            }
            else
            {
                if (allVocabularyFileNameList.Count > 0)
                {
                    bool swappedElement;
                    do
                    {
                        swappedElement = false;

                        for (int i = 1; i < allVocabularyFileNameList.Count; i++)
                        {
                            if (string.Compare(allVocabularyFileNameList[i - 1], allVocabularyFileNameList[i]) > 0)
                            {
                                string temporaryValue = allVocabularyFileNameList[i - 1];
                                allVocabularyFileNameList[i - 1] = allVocabularyFileNameList[i];
                                allVocabularyFileNameList[i] = temporaryValue;

                                swappedElement = true;
                            }
                        }

                    } while (swappedElement);
                }
                else
                {
                    MessageBox.Show("Словник наразі порожній");
                }
            }
        }

        //  Сортує словники за кількістю слів
        //  за зростанням або спаданням в залежності від
        //  параметра sortVocabulariesSelectVariationComboBox типу ComboBox
        public void sortVocabularyByCapacity(ComboBox sortVocabulariesSelectVariationComboBox)
        {
            if (buttonForVocabulariesNamesCreaterArray.Length > 0)
            {
                bool swappedElement;
                do
                {
                    swappedElement = false;

                    for (int i = 1; i < buttonForVocabulariesNamesCreaterArray.Length; i++)
                    {
                        if (buttonForVocabulariesNamesCreaterArray[i - 1].VocabularyCapacity >= buttonForVocabulariesNamesCreaterArray[i].VocabularyCapacity)
                        {
                            ButtonForVocabulariesNamesCreater temporaryValue = buttonForVocabulariesNamesCreaterArray[i - 1];
                            buttonForVocabulariesNamesCreaterArray[i - 1] = buttonForVocabulariesNamesCreaterArray[i];
                            buttonForVocabulariesNamesCreaterArray[i] = temporaryValue;

                            swappedElement = true;
                        }
                    }

                } while (swappedElement);
            }
            else
            {
                MessageBox.Show("Словник наразі порожній");
            }


            if (sortVocabulariesSelectVariationComboBox.SelectedIndex == 0)
            {
                for (int i = 0; i < buttonForVocabulariesNamesCreaterArray.Length; i++)
                {
                    allVocabularyFileNameList[i] = buttonForVocabulariesNamesCreaterArray[i].ButtonVocabularyNameAttached;
                }
                allVocabularyFileNameList.Reverse();
            }
            else
            {
                for (int i = 0; i < buttonForVocabulariesNamesCreaterArray.Length; i++)
                {
                    allVocabularyFileNameList[i] = buttonForVocabulariesNamesCreaterArray[i].ButtonVocabularyNameAttached;
                }
            }
        }

        // Видаляє попередньо вибраний словник
        public void deleteVocabulary()
        {
            string vocabularyToDeleteFilePath = Path.Combine(vocabulariesFolderPathAndFolderName, newCurrentVocabularyFileName);

            try
            {
                File.Delete(vocabularyToDeleteFilePath);
                MessageBox.Show("Словник під назвою '" + newCurrentVocabularyFileName + "' видалено");
                newCurrentVocabularyFileName = null;
                retrieveVocabulariesNamesFromFolder();
            }
            catch (IOException e)
            {
                MessageBox.Show($"Виникла помилка {e.Message}");
            }
        }

        // Видаляє попередньо вибраний об’єкт(слово та опис до нього) із поточного словника
        public void deleteWordFromCurrentVocabulary()
        {
            if (currentMainVocabularyWordList.Count > 0)
            {
                currentMainVocabularyWordList.RemoveAt(currentMainVocabularyWordListIndex);
                saveVocabularyWordListToFile(vocabulariesFolderPathAndFolderName, currentVocabularyFileName, currentMainVocabularyWordList);
            }
            else
            {
                MessageBox.Show("Словник порожній");
            }
        }

        // Перейменовує попередньо вибраний словник
        public bool renameVocabulary(string sourseNewNameForVocabulary)
        {
            bool isRenamed = false;
            string vocabularyToRenameFilePath = Path.Combine(vocabulariesFolderPathAndFolderName, newCurrentVocabularyFileName);
            string newNameForVocabulary = sourseNewNameForVocabulary + ".txt";

            try
            {
                File.Move(vocabularyToRenameFilePath, Path.Combine(Path.GetDirectoryName(vocabularyToRenameFilePath), newNameForVocabulary));
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Виникла помилка");
                isRenamed = false;
            }

            return isRenamed;
        }

        // Шукає об’єкт(слово та опис до нього) у поточному словнику за попередньо введеним словом
        public int searchWordInCurrentVocabulary(string sourseWordToSearchInVocabulary)
        {
            int wordIndexToReturn = -1;

            for (int i = 0; i < currentMainVocabularyWordList.Count; i++)
            {
                if (currentMainVocabularyWordList[i].Word == sourseWordToSearchInVocabulary)
                {
                    wordIndexToReturn = i;
                    break;
                }
            }
            return wordIndexToReturn;
        }

        // Сортує слова у поточному словнику за типом(іменник, дієслово, фраза тощо)
        // за зростанням або  за спаданням в залежності від
        // параметра sourseSelectVariationComboBox типу ComboBox 
        public void sortVocabularyWordsInCurrentVocabulary(ComboBox sourseSelectTypeComboBox, ComboBox sourseSelectVariationComboBox)
        {
            if (currentVocabularyFileName == allWordsFromMyWocabulariesFileName)
            {
                loadAllWordsFromMyWocabularies(true);
            }
            else
            {
                currentMainVocabularyWordList = loadVocabularyWordListFromFile(vocabulariesFolderPathAndFolderName, currentVocabularyFileName);
            }

            if (currentMainVocabularyWordList.Count == 0) {
                MessageBox.Show("Словник наразі порожній");
            }

            for (int i = 0; i < currentMainVocabularyWordList.Count; i++)
            {
                currentMainVocabularyWordList[i].VocabularyWordType = retrieveTypeOfWord(currentMainVocabularyWordList[i].WordDescription);
            }

            List<VocabularyWord> sortedWordsList = new List<VocabularyWord>();
            if (sourseSelectTypeComboBox.SelectedIndex == 0)
            {
                sortedWordsList = currentMainVocabularyWordList;
            }
            else
            {
                for (int i = 0; i < currentMainVocabularyWordList.Count; i++)
                {
                    if (currentMainVocabularyWordList[i].VocabularyWordType == sourseSelectTypeComboBox.SelectedItem)
                    {
                        sortedWordsList.Add(currentMainVocabularyWordList[i]);
                    }
                }
            }

            if (sourseSelectVariationComboBox.SelectedIndex == 0)
            {
                sortedWordsList = sortVocabularyWordsByIncreasing(sortedWordsList);
            }
            else
            {
                sortedWordsList = sortVocabularyWordsByDecreasing(sortedWordsList);
            }

            currentMainVocabularyWordList = sortedWordsList;
            currentMainVocabularyWordListLength = currentMainVocabularyWordList.Count;
            currentMainVocabularyWordListIndex = 0;
        }

        // Сортує слова у поточному словнику за зростанням
        public List<VocabularyWord> sortVocabularyWordsByIncreasing(List<VocabularyWord> wordsToSort)
        {
            bool swappedElement;
            do
            {
                swappedElement = false;

                for (int i = 1; i < wordsToSort.Count; i++)
                {
                    if (string.Compare(wordsToSort[i - 1].Word, wordsToSort[i].Word) > 0)
                    {
                        VocabularyWord temporaryValue = wordsToSort[i - 1];
                        wordsToSort[i - 1] = wordsToSort[i];
                        wordsToSort[i] = temporaryValue;

                        swappedElement = true;
                    }
                }

            } while (swappedElement);


            return wordsToSort;
        }

        // Сортує слова у поточному словнику за спаданням
        public List<VocabularyWord> sortVocabularyWordsByDecreasing(List<VocabularyWord> wordsToSort)
        {
            bool swappedElement;
            do
            {
                swappedElement = false;

                for (int i = 1; i < wordsToSort.Count; i++)
                {
                    if (string.Compare(wordsToSort[i - 1].Word, wordsToSort[i].Word) < 0)
                    {
                        VocabularyWord temporaryValue = wordsToSort[i - 1];
                        wordsToSort[i - 1] = wordsToSort[i];
                        wordsToSort[i] = temporaryValue;

                        swappedElement = true;
                    }
                }

            } while (swappedElement);


            return wordsToSort;
        }
    }
}