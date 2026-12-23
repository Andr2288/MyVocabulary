using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyVocabulary
{
    public abstract class MainDataMeneger
    {
        public string mainFilePath;

        public string MainFilePath
        {
            get { return mainFilePath; }
            set { mainFilePath = value; }
        }

        public MainDataMeneger()
        {

        }

        public MainDataMeneger(string sourseMainFilePath)
        {
            mainFilePath = sourseMainFilePath;
        }

        ~MainDataMeneger()
        {
            Console.WriteLine("Об'єкт видалено");
        }

        // Абстрактний метод, який створює текстовий файл
        public abstract void createFile(string sourseFolderPath, string sourseFileName);

        // Абстрактний метод, який зберігає дані в текстовий файл
        public abstract void saveDataToFile(string sourceFileName, string sourceFilePath, string sourceDataToSave);

        // Абстрактний метод, який зчитує дані із текстового файлу
        public abstract string loadDataFromFile(string sourceFileName, string sourceFilePath);
    }
}
