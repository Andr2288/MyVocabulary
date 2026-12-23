using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyVocabulary
{
    public interface IVocabularyMeneger
    {
        // Зберігає конкретний словник в текстовий файл
        void saveVocabularyWordListToFile(string sourseFolderPath, string sourseFileName, List<VocabularyWord> sourseListToSave);

        // Завантажує конкретний словник із текстового файлу
        List<VocabularyWord> loadVocabularyWordListFromFile(string sourseFolderPath, string sourseFileName);
    }
}
