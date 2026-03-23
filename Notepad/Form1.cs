using System;
using System.IO;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Notepad
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbText.Clear();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "File texts|*.txt|All files|*.*";
            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                rtbText.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.PlainText);
            }
        }


        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "File texts|*.txt|All files|*.*";
            if(saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                rtbText.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.PlainText);
            }
        }

        
        private void viewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        
        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            printDialog1.Document = printDocument1;
            if(printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e){
                        Application.Exit();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString(
                rtbText.Text,
                rtbText.Font,
                System.Drawing.Brushes.Black,
                e.MarginBounds
            );
        }

        private void copiarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbText.Copy();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbText.Cut();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbText.Paste();
        }

        private void findToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string search = Microsoft.VisualBasic.Interaction.InputBox("Enter the text to find: ", "Find");

            if(search != "")
            {
                int pos = rtbText.Find(search);
                if(pos >= 0)
                {
                    rtbText.Select(pos, search.Length);
                    rtbText.Focus();
                }
                else
                {
                    MessageBox.Show("Text not found", "Find", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbText.SelectAll();
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = rtbText.Font;
            if(fontDialog1.ShowDialog() == DialogResult.OK)
            {
                rtbText.Font = fontDialog1.Font;
            }
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = rtbText.ForeColor;
            if(colorDialog1.ShowDialog() == DialogResult.OK)
            {
                rtbText.ForeColor = colorDialog1.Color;
            }
        }
    }
}