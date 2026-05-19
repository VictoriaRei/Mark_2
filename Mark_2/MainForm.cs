using Mark_2;
using System;
using System.Windows.Forms;

namespace Mark_2
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            panelAbout.Visible = false;
            panelTask.Visible = false;

            this.FormClosing += MainForm_FormClosing;
        }

        public void UpdateLists()
        {
            listBoxSource.Items.Clear();
            listBoxSource.Items.Add(Class.sourceList.Print());


            listBoxResult.Items.Clear();
            listBoxResult.Items.Add(Class.resultList.Print());
        }

        private void ShowTaskPanel()
        {
            panelAbout.Visible = false;
            panelTask.Visible = true;
        }

        private void menuAbout_Click(object sender, EventArgs e)
        {
            panelAbout.Visible = true;
            panelTask.Visible = false;
        }

        private void MenuCreate_Click(object sender, EventArgs e)
        {
            ShowTaskPanel();
            ActionForm form = new ActionForm(Class.sourceList, "Create", this);
            form.ShowDialog();
        }

        private void MenuAddFirst_Click(object sender, EventArgs e)
        {
            ShowTaskPanel();
            ActionForm form = new ActionForm(Class.sourceList, "AddFirst", this);
            form.ShowDialog();
        }

        private void MenuAddLast_Click(object sender, EventArgs e)
        {
            ShowTaskPanel();
            ActionForm form = new ActionForm(Class.sourceList, "AddLast", this);
            form.ShowDialog();
        }

        private void MenuAddAtPos_Click(object sender, EventArgs e)
        {
            ShowTaskPanel();
            ActionForm form = new ActionForm(Class.sourceList, "AddPos", this);
            form.ShowDialog();
        }

        private void MenuRemoveFirst_Click(object sender, EventArgs e)
        {
            ShowTaskPanel();
            Class.sourceList.RemoveFirst();
            UpdateLists();
        }

        private void MenuRemoveLast_Click(object sender, EventArgs e)
        {
            ShowTaskPanel();
            Class.sourceList.RemoveLast();
            UpdateLists();
        }

        private void MenuRemoveAtPos_Click(object sender, EventArgs e)
        {
            if (Class.sourceList.FirstNode == null)
            {
                MessageBox.Show("Список пуст! Удалять нечего.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                ShowTaskPanel();
                ActionForm form = new ActionForm(Class.sourceList, "RemovePos", this);
                form.ShowDialog();
            }
        }

        private void MenuProcess_Click(object sender, EventArgs e)
        {
            if (Class.sourceList.FirstNode == null)
            {
                MessageBox.Show("Исходный список пуст! Пожалуйста, сначала создайте список.", "Ошибка обработки", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                ShowTaskPanel();
                ProcessForm form = new ProcessForm(this);
                form.ShowDialog();
            }
        }

        public void ExecuteProcessing(int k, int n)
        {
            if (Class.sourceList != null && Class.sourceList.FirstNode != null)
            {
                Class.resultList = Class.sourceList.ProcessVariant21(Class.resultList, k, n);

                listBoxResult.Items.Clear();
                listBoxResult.Items.Add(Class.resultList.Print());

                MessageBox.Show("Обработка завершена. Результат во втором списке.");
            }
        }

        private void MenuDestroy_Click(object sender, EventArgs e)
        {
            ShowTaskPanel();
            Class.sourceList.Clear();
            Class.resultList.Clear();
            UpdateLists();
            MessageBox.Show("Списки очищены.");
        }

        private void MenuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult res = MessageBox.Show("Вы действительно хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.No) e.Cancel = true;
        }

        private void panelTask_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void listBoxSource_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblAbout_Click(object sender, EventArgs e)
        {

        }

        private void lblAbout_Click_1(object sender, EventArgs e)
        {

        }

        private void menuTask_Click(object sender, EventArgs e)
        {

        }

        private void panelAbout_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}