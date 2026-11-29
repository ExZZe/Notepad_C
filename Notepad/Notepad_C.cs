namespace Notepad
{
    public partial class Notepad_C : Form
    {
        public Notepad_C()
        {
            InitializeComponent();
        }
        string currentPath = "";
        private void richtextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void ñîçäàòüToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            currentPath = "";
        }

        private void îòêğûòüToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.Text = File.ReadAllText(openFileDialog1.FileName);
                currentPath = openFileDialog1.FileName;
            }
        }

        private void ñîõğàíèòüToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentPath == "")
            {
                currentPath = saveFileDialog1.FileName;
                File.WriteAllText(currentPath, richTextBox1.Text);
            }else
            {
                File.WriteAllText(currentPath, richTextBox1.Text); 
            }
        }

        private void ñîõğàíèòüÊàêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentPath = saveFileDialog1.FileName;
                File.WriteAllText(currentPath, richTextBox1.Text);
            }
            

        }

        private void âûõîäToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void îòìåíèòüToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Undo();
        }

        private void âûğåçàòüToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void êîïèğîâàòüToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void âñòàâèòüToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void âûäåëèòüÂñåToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectAll();
        }

        private void ïåğåíîñÏîÑëîâàìToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.WordWrap = !richTextBox1.WordWrap;
            ïåğåíîñÏîÑëîâàìToolStripMenuItem.Checked = richTextBox1.WordWrap;
        }

        private void øğèôòToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = richTextBox1.Font;

            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.Font = fontDialog1.Font;
            }
        }

        private void íîâîåÎêíîToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Notepad_C().Show();
        }
    }

}