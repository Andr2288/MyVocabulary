using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyVocabulary
{
    public class ButtonForVocabulariesNamesCreater : Button
    {
        private string buttonVocabularyNameAttached = null;
        private VocabularyManager temporaryVocabularyManager = null;
        private int vocabularyCapacity = 0;
        private Panel toAttachPanel = new Panel();

        public string ButtonVocabularyNameAttached
        {
            get { return buttonVocabularyNameAttached; }
            set { buttonVocabularyNameAttached = value;}
        }

        public VocabularyManager TemporaryVocabularyManager
        {
            get { return temporaryVocabularyManager; }
            set { temporaryVocabularyManager = value; }
        }

        public int VocabularyCapacity
        {
            get { return vocabularyCapacity; }
            set {  vocabularyCapacity = value; }
        }

        public Panel ToAttachPanel
        {
            get { return toAttachPanel; }
            set { toAttachPanel = value; }
        }

        public ButtonForVocabulariesNamesCreater()
        {
        }

        public ButtonForVocabulariesNamesCreater(VocabularyManager sourseVocabularyManager, Panel soursePanelToAttach)
        {
            temporaryVocabularyManager = sourseVocabularyManager;
            toAttachPanel = soursePanelToAttach;

            this.Click += buttonForVocabulariesNamesCreater_Click;
        }
        ~ButtonForVocabulariesNamesCreater()
        {
            Console.WriteLine("Об'єкт видалено");
        }

        //Встановлює поточний словник, яким можна керувати(завантажити, видалити, перейменувати)
        private void buttonForVocabulariesNamesCreater_Click(object sender, EventArgs e)
        {
            temporaryVocabularyManager.NewCurrentVocabularyFileName = buttonVocabularyNameAttached;

            temporaryVocabularyManager.colorVocabularyNameButtonList();
            this.BackColor = Color.LightSeaGreen;

            toAttachPanel.Focus();
        }
    }
}


