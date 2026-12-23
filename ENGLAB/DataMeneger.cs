using System;
using System.IO;
using System.Windows.Forms;

namespace MyVocabulary
{
    public class DataMeneger: MainDataMeneger
    {
        public DataMeneger()
        {
        }

        public DataMeneger(string sourseMainFilePath)
        {
            mainFilePath = sourseMainFilePath;
        }

        ~DataMeneger()
        {
            Console.WriteLine("Об'єкт видалено");
        }


        // Створює текстовий файл
        public override void createFile(string sourseFolderPath, string sourseFileName)
        {
            string filePathToVarify = Path.Combine(sourseFolderPath, sourseFileName);

            try
            {
                if (!File.Exists(filePathToVarify))
                {
                    File.Create(filePathToVarify).Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Виникла помилка {ex.Message}");
            }
        }

        // Зберігає дані в текстовий файл
        public override void saveDataToFile(string sourceFileName, string sourceFilePath, string sourceDataToSave)
        {
            string dataToSaveFilePath = Path.Combine(sourceFilePath, sourceFileName);

            try
            {
                string contentToWrite = sourceDataToSave;
                File.WriteAllText(dataToSaveFilePath, contentToWrite);
                Console.WriteLine($"Data saved to {dataToSaveFilePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Виникла помилка {ex.Message}");
            }
        }

        // Зчитує дані із текстового файлу
        public override string loadDataFromFile(string sourceFileName, string sourceFilePath)
        {
            string filePath = Path.Combine(sourceFilePath, sourceFileName);

            try
            {
                if (File.Exists(filePath))
                {
                    string loadedContent = File.ReadAllText(filePath);
                    return loadedContent;
                }
                else
                {
                    MessageBox.Show($"Не існує файлу під назвою {sourceFileName}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Виникла помилка {ex.Message}");
                return null;
            }
        }

        // Видаляє текстовий файл
        public void deleteFile(string sourseFileName, string sourseFilePath)
        {
            string fileToDeletePAth = Path.Combine(sourseFilePath, sourseFileName);

            try
            {
                if (File.Exists(fileToDeletePAth))
                {
                    File.Delete(fileToDeletePAth);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Виникла помилка {ex.Message}");
            }
        }
    }
}
