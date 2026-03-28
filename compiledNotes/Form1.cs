using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using static compiledNotes.Helpers;

namespace compiledNotes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void load_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.Text = File.ReadAllText(openDialog.FileName);
            }
        }

        private void save_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveDialog.FileName, richTextBox1.Text);
            }
        }

        private bool _isProcessing = false;
        private string _lastText = "";

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            if (_isProcessing) return;

            string currentText = richTextBox1.Text.Replace("\r", "");

            //System.Diagnostics.Debug.WriteLine($"fired | isProcessing:{_isProcessing} | match:{currentText == _lastText} | current:'{currentText}' | last:'{_lastText}'");

            if (currentText == _lastText) return;
            _lastText = currentText;

            _isProcessing = true;
            richTextBox1.TextChanged -= new EventHandler(richTextBox1_TextChanged);

            try
            {
                // Mainting textbox
                int savedCursor = richTextBox1.SelectionStart;

                richTextBox1.SelectAll();
                richTextBox1.SelectionColor = Color.Black;

                richTextBox1.SelectionStart = savedCursor;

                //Keywords
                string c = "class";
                string i = "interface";

                // Coloring Keywords
                Helpers.ColorWord(richTextBox1, c, Color.Blue);
                Helpers.ColorWord(richTextBox1, i, Color.YellowGreen);

                List<string> names = new List<string>();

                //Error checking
                if (Helpers.CheckBrackets(richTextBox1, richTextBox2))
                {
                    richTextBox2.Clear();

                    // Checking classes
                    if(Helpers.CheckClassName(richTextBox1, richTextBox2, c, Color.Green, ref names))
                    {
                        richTextBox2.Clear();

                        // Checking interfaces
                        Helpers.CheckClassName(richTextBox1, richTextBox2, i, Color.HotPink, ref names);
                    }
                }

                //Coloring comments
                Helpers.ColorComments(richTextBox1, Color.Olive);
            }
            finally
            {
                _isProcessing = false;
                richTextBox1.BeginInvoke(new Action(() =>
                {
                    richTextBox1.TextChanged += new EventHandler(richTextBox1_TextChanged);
                }));
            }
        }

        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("SOMETHING FUCKED IS HAPPENING");
        }
    }
}
