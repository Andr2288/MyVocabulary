using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyVocabulary
{
    //Готово
    public class VocabularyWord
    {
        private string word;
        private string wordDescription;
        private string vocabularyWordType;
        
        public string Word
        {
            get { return word; }
            set { word = value; }
        }

        public string WordDescription
        {
            get { return wordDescription; }
            set { wordDescription = value; }
        }

        public string VocabularyWordType
        {
            get { return vocabularyWordType; }
            set { vocabularyWordType = value; }
        }

        public VocabularyWord()
        {
        }
        public VocabularyWord(string sourseWord, string sourseWordDescription)
        {
            word = sourseWord;
            wordDescription = sourseWordDescription;
        }

        ~VocabularyWord()
        {
            Console.WriteLine("Об'єкт видалено");
        }
    }
}
