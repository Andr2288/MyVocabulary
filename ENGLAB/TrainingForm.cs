using MyVocabulary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ENGLAB
{
    public partial class TrainingForm : Form
    {
        public static List<VocabularyWord> currentMainVocabularyWordList = new List<VocabularyWord>();
        private ChatGPTApi chatGPTApi = new ChatGPTApi(false);
        private string[] randomWords;

        public List<VocabularyWord> CurrentMainVocabularyWordList
        {
            get { return currentMainVocabularyWordList; }
            set { currentMainVocabularyWordList = value; }
        }

        public TrainingForm()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            generateUkrSentences();
        }

        private async void generateUkrSentences()
        {
            List<VocabularyWord> randomWords = GetRandomWords(5);

            string[] words = new string[randomWords.Count];

            for (int i = 0; i < randomWords.Count; i++)
            {
                words[i] = randomWords[i].Word;
            }

            this.randomWords = words; 

            chatGPTApi.TextToRespond = words[0];
            chatGPTApi.SetRespondUkrSentences();

            await chatGPTApi.generateResponse();
            string response = chatGPTApi.loadResponseFromFile();
            textBox1.Text = response;
        }

        static List<VocabularyWord> GetRandomWords(int count)
        {
            Random random = new Random();

            // Перемішати слова у списку
            List<VocabularyWord> shuffledList = currentMainVocabularyWordList.OrderBy(x => random.Next()).ToList();

            // Вибрати перші "count" елементів
            List<VocabularyWord> randomWords = shuffledList.Take(count).ToList();

            return randomWords;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (randomWords != null && randomWords.Length > 0)
            {
                string message = string.Join(", ", randomWords);
                MessageBox.Show(message);
            }
            else
            {
                MessageBox.Show("No random words available.");
            }
        }
    }
}
