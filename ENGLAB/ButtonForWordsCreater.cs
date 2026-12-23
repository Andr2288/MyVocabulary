using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static MyVocabulary.Form1;

namespace MyVocabulary
{
    public class ButtonForWordsCreater : Button
    {
        private VocabularyManager vocabularyManager;
        private int buttonWordIndex;
        private Panel toAttachPanel;

        private VocabularyWord vocabularyWordAttachedToButton;
        private TextBox wordToShowTextBox;
        private TextBox wordDescriptionToShowTextBox;
        
        public int ButtonWordIndex
        {
            get { return buttonWordIndex; }
            set { buttonWordIndex = value; }
        }
        public TextBox WordTextBox
        {
            get { return wordToShowTextBox; }
            set { wordToShowTextBox = value; }
        }
            
        public TextBox WordDescriptionTextBox
        {
            get { return wordDescriptionToShowTextBox; }
            set { wordDescriptionToShowTextBox = value; }
        }

        public VocabularyWord VocabularyWordAttachedToButton
        {
            get { return vocabularyWordAttachedToButton; }
            set { vocabularyWordAttachedToButton = value; }
        }

        public VocabularyManager VocabularyManager
        {
            get { return vocabularyManager; }
            set { vocabularyManager = value; }
        }

        public Panel ToAttachPanel
        {
            get { return toAttachPanel; }
            set { toAttachPanel = value; }
        }

        public ButtonForWordsCreater()
        {

        }

        public ButtonForWordsCreater (TextBox sourseWordTextBox, TextBox sourseWordDescriptionTextBox, VocabularyWord vocabularyWord, VocabularyManager sourseVocabularyManager, Panel sourseToAttachPanel)
        {
            toAttachPanel = sourseToAttachPanel;
            vocabularyManager = sourseVocabularyManager;
            WordTextBox = sourseWordTextBox;
            WordDescriptionTextBox = sourseWordDescriptionTextBox;
            vocabularyWordAttachedToButton = vocabularyWord;
            this.Click += ButtonForWordsCreater_Click;
        }

        ~ButtonForWordsCreater()
        {
            Console.WriteLine("Об'єкт видалено");
        }

        //Відображає об’єкт(слово та опис до нього) в текстових полях
        private void ButtonForWordsCreater_Click(object sender, EventArgs e)
        {
            vocabularyManager.CurrentMainVocabularyWordListIndex = buttonWordIndex;
            WordTextBox.Text = vocabularyWordAttachedToButton.Word;
            WordDescriptionTextBox.Text = vocabularyWordAttachedToButton.WordDescription;

            toAttachPanel.Focus();
        }
    }
}
    

