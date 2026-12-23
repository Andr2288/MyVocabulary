using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyVocabulary
{
    public class ChatGPTApi
    {
        DataMeneger dataMeneger = new DataMeneger();

        private static string currentDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.Parent.FullName;

        private static string textToRespondFileName = "TextToRespond.txt";
        private static string responseFileName = "Response.txt";
        private static string isRequestHasErrorsFileName = "IsRequestHasErrors.txt";

        private static string settingsNewAPIKeyFileName = "SettingsNewAPIKey.txt";
        private static string settingsNewGPTModelFileName = "SettingsNewGPTModel.txt";
        private static string settingsNewMaxTokensFileName = "SettingsNewMaxTokens.txt";
        private static string settingsNewEnglishLevelFileName = "SettingsNewEnglishLevel.txt";
        private static string settingsAdditionalTextForRespondFileName = "AdditionalTextForRespond.txt";
        private static string settingsAdditionalTextForRespondBufferFileName = "AdditionalTextForRespondBuffer.txt";
        private static string settingsAdditionalTextForRespondBuffer2FileName = "AdditionalTextForRespondBuffer2.txt";

        private string responseExcistingNumberFilePath = Path.Combine(currentDirectory, isRequestHasErrorsFileName);

        private string currentSettingsAPIKey = null;
        private string currentSettingsMaxTokens = "1000";
        private string currentSettingsGPTModel = "gpt-4-1106-preview";
        private string currentSettingsEnglishLevel = "Pre-Intermediate (A2)";
        private string settingsAdditionalTextForRespond = null;
        private string additionalTextForRespondBuffer = null;
        private string additionalTextForRespondBuffer2 = null;

        private string textToRespond = null;
        private bool isResponseExcisting = false;
        public string TextToRespond
        {
            get { return dataMeneger.loadDataFromFile(textToRespondFileName, currentDirectory); }
            set { textToRespond = value; }
        }

        public string ResponseFileName
        {
            get { return responseFileName; }
            set { responseFileName = value; }
        }

        public string IsRequestHasErrorsFileName
        {
            get { return isRequestHasErrorsFileName; }
            set { isRequestHasErrorsFileName = value; }
        }

        public string SettingsNewAPIKeyFileName
        {
            get { return settingsNewAPIKeyFileName; }
            set { settingsNewAPIKeyFileName = value; }
        }

        public string SettingsNewGPTModelFileName
        {
            get { return settingsNewGPTModelFileName; }
            set { settingsNewGPTModelFileName = value; }
        }

        public string SettingsNewMaxTokensFileName
        {
            get { return settingsNewMaxTokensFileName; }
            set { settingsNewMaxTokensFileName = value; }
        }

        public string SettingsNewEnglishLevelFileName
        {
            get { return settingsNewEnglishLevelFileName; }
            set { settingsNewEnglishLevelFileName = value; }
        }

        public string SettingsAdditionalTextForRespondFileName
        {
            get { return settingsAdditionalTextForRespondFileName; }
            set { settingsAdditionalTextForRespondFileName = value; }
        }

        public string SettingsAdditionalTextForRespondBufferFileName
        {
            get { return settingsAdditionalTextForRespondBufferFileName; }
            set { settingsAdditionalTextForRespondBufferFileName = value; }
        }

        public string ResponseExcistingNumberFilePath
        {
            get { return responseExcistingNumberFilePath; }
            set { responseExcistingNumberFilePath = value; }
        }

        public string CurrentSettingsAPIKey
        {
            get
            {
                return dataMeneger.loadDataFromFile(settingsNewAPIKeyFileName, currentDirectory);
            }
            set
            {
                currentSettingsAPIKey = value;
            }
        }

        public string CurrentSettingsMaxTokens
        {
            get
            {
                return dataMeneger.loadDataFromFile(settingsNewMaxTokensFileName, currentDirectory);
            }
            set
            {
                currentSettingsMaxTokens = value;
            }
        }

        public string CurrentSettingsGPTModel
        {
            get
            {
                return dataMeneger.loadDataFromFile(settingsNewGPTModelFileName, currentDirectory);
            }
            set 
            {
                currentSettingsGPTModel = value;
            }
        }

        public string CurrentSettingsEnglishLevel
        {
            get {
                return dataMeneger.loadDataFromFile(settingsNewEnglishLevelFileName, currentDirectory);
            }
            set { currentSettingsEnglishLevel = value; }
        }

        public string SettingsAdditionalTextForRespond
        {
            get { return dataMeneger.loadDataFromFile(settingsAdditionalTextForRespondFileName, currentDirectory); }
            set { settingsAdditionalTextForRespond = value; }
        }

        public string SettingsNewAdditionalTextForRespondBuffer
        {
            get { return dataMeneger.loadDataFromFile(settingsAdditionalTextForRespondBufferFileName, currentDirectory); }
            set { additionalTextForRespondBuffer = value; }
        }

        public bool IsResponseExcistingNumber
        {
            get { return isResponseExcisting; }
            set { isResponseExcisting = value;}
        }

        public ChatGPTApi()
        {
        }
        public ChatGPTApi(bool sourseIsResponseExcisting)
        {
            loadAndConfigureStartParameters(sourseIsResponseExcisting);
        }

        ~ChatGPTApi()
        {
            Console.WriteLine("Об'єкт видалено");
        }

        // Завантажує та встановлює початкові налаштування для коректної роботи програми
        private void loadAndConfigureStartParameters(bool sourseIsResponseExcisting)
        {
            DataMeneger dataBase = new DataMeneger();
            isResponseExcisting = sourseIsResponseExcisting;

            currentSettingsAPIKey = dataMeneger.loadDataFromFile(settingsNewAPIKeyFileName, currentDirectory);
            currentSettingsMaxTokens = dataMeneger.loadDataFromFile(settingsNewMaxTokensFileName, currentDirectory);
            currentSettingsGPTModel = dataMeneger.loadDataFromFile(settingsNewGPTModelFileName, currentDirectory);
            currentSettingsEnglishLevel = dataMeneger.loadDataFromFile(settingsNewEnglishLevelFileName, currentDirectory);
            additionalTextForRespondBuffer = dataMeneger.loadDataFromFile(settingsAdditionalTextForRespondBufferFileName, currentDirectory);
            additionalTextForRespondBuffer2 = dataMeneger.loadDataFromFile(settingsAdditionalTextForRespondBuffer2FileName, currentDirectory);

            if (currentSettingsMaxTokens.Equals(""))
            {
                currentSettingsMaxTokens = "100";
                dataBase.saveDataToFile(settingsNewMaxTokensFileName, currentDirectory, currentSettingsMaxTokens);
            }
            if (currentSettingsGPTModel.Equals(""))
            {
                currentSettingsGPTModel = "gpt-3.5-turbo";
                dataBase.saveDataToFile(settingsNewGPTModelFileName, currentDirectory, currentSettingsGPTModel);
            }

            dataMeneger.createFile(currentDirectory, textToRespondFileName);
            dataMeneger.createFile(currentDirectory, responseFileName);
            dataMeneger.createFile(currentDirectory, isRequestHasErrorsFileName);

            dataMeneger.createFile(currentDirectory, settingsNewAPIKeyFileName);
            dataMeneger.createFile(currentDirectory, settingsNewMaxTokensFileName);
            dataMeneger.createFile(currentDirectory, settingsNewGPTModelFileName);
            dataMeneger.createFile(currentDirectory, settingsNewEnglishLevelFileName);
            dataMeneger.createFile(currentDirectory, settingsAdditionalTextForRespondFileName);
            dataMeneger.createFile(currentDirectory, settingsAdditionalTextForRespondBufferFileName);
        }

        // Зберігає запит для генерування
        public void SetRespondUkrSentences()
        {
            settingsAdditionalTextForRespond = additionalTextForRespondBuffer + "\"" + textToRespond + "\""; // + ".\n" + "P.S: рівень англійської для речень " + $"{currentSettingsEnglishLevel}";
            dataMeneger.saveDataToFile(settingsAdditionalTextForRespondFileName, currentDirectory, settingsAdditionalTextForRespond);
        }

        public void SetRespondUkrTranslation()
        {
            settingsAdditionalTextForRespond = additionalTextForRespondBuffer2 + "\"" + textToRespond + "\".";
            dataMeneger.saveDataToFile(settingsAdditionalTextForRespondFileName, currentDirectory, settingsAdditionalTextForRespond);
        }

        /* Запускає сторонню програму на Python,
         * яка інтегрує Chat GPT та генерує відповідь
         * (в даному випадку опис до попередньо заданого слова) */
        public async Task generateResponse()
        {
            try
            {
                string fileToExecutePath = Path.Combine(currentDirectory, @"CGAPI/build/exe.win-amd64-3.11/main.exe");

                ProcessStartInfo startCGApiInfo = new ProcessStartInfo
                {
                    FileName = fileToExecutePath,
                    UseShellExecute = true,
                    WindowStyle = ProcessWindowStyle.Normal
                };

                Process cgApiProcess = Process.Start(startCGApiInfo);

                await Task.Run(() => cgApiProcess.WaitForExit());

                int exitCode = cgApiProcess.ExitCode;
                isResponseExcisting = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Виникла помилка: " + ex.Message);
            }
        }

        //Завантажує відповідь на запит, який згенерував інтегрований  Chat GPT
        public string loadResponseFromFile()
        {
            string responseFilePath = Path.Combine(currentDirectory, responseFileName);

            try
            {
                string responseFromFile = File.ReadAllText(responseFilePath);
                return responseFromFile;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка {ex.Message}");
                return null;
            }
        }

        /* Перевіряє на помилки, які можуть виникнути
         * під час  генерування відповіді на запит,
         * який генерує інтегрований ChatGPT */
        public string checkForErrors()
        {
            try
            {
                string isRequestHasErrors = File.ReadAllText(responseExcistingNumberFilePath);
                return isRequestHasErrors;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка {ex.Message}");
                return null;
            }
        }

        // Зберігає нові налаштування для інтегрованого ChatGPT
        public void setNewSettings()
        {
            DataMeneger dataBase = new DataMeneger();
            dataBase.saveDataToFile(settingsNewAPIKeyFileName, currentDirectory, currentSettingsAPIKey);
            dataBase.saveDataToFile(settingsNewMaxTokensFileName, currentDirectory, currentSettingsMaxTokens);
            dataBase.saveDataToFile(settingsNewGPTModelFileName, currentDirectory, currentSettingsGPTModel);
            dataMeneger.saveDataToFile(settingsNewEnglishLevelFileName, currentDirectory, currentSettingsEnglishLevel);

            currentSettingsEnglishLevel = dataMeneger.loadDataFromFile(settingsNewEnglishLevelFileName, currentDirectory);
            additionalTextForRespondBuffer = dataMeneger.loadDataFromFile(settingsAdditionalTextForRespondBufferFileName, currentDirectory);
        }
    }
}