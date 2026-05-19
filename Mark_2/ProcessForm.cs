using Mark_2;
using System;
using System.Windows.Forms;

using System;
using System.Windows.Forms;

namespace Mark_2
{
    public partial class ProcessForm : Form
    {
        private MainForm mainForm;

        public ProcessForm(MainForm form)
        {
            InitializeComponent();
            mainForm = form;
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtK.Text, out int k) || k <= 0)
            {
                MessageBox.Show("k должно быть положительным целым числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtN.Text, out int n))
            {
                MessageBox.Show("n должно быть целым числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            mainForm.ExecuteProcessing(k, n);
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}