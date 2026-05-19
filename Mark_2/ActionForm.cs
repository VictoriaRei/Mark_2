using Mark_2;
using System;
using System.Windows.Forms;

namespace Mark_2
{
    public partial class ActionForm : Form
    {
        private string actionType;
        private MainForm mainForm;

        public ActionForm(SingleLinkedList list, string action, MainForm main)
        {
            InitializeComponent();
            actionType = action;
            mainForm = main;

            if (actionType == "RemovePos")
            {
                this.Text = "Удаление по номеру";
                txtData.Visible = false; lblData.Visible = false;
            }
            else if (actionType == "AddPos") this.Text = "Вставка в позицию";
            else
            {
                this.Text = "Добавление";
                txtPos.Visible = false; lblPos.Visible = false;
            }
        }

        private void btnExecute_Click(object sender, EventArgs e)
        {
            int data = 0, pos = 0;
            bool success = true;

            if (txtData.Visible && !int.TryParse(txtData.Text, out data))
            {
                MessageBox.Show("Значение должно быть целым числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtPos.Visible && (!int.TryParse(txtPos.Text, out pos) || pos < 1))
            {
                MessageBox.Show("Позиция должна быть целым числом > 0!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (actionType == "Create" || actionType == "AddLast")
                Class.sourceList.AddLast(data);
            else if (actionType == "AddFirst")
                Class.sourceList.AddFirst(data);
            else if (actionType == "AddPos")
                success = Class.sourceList.AddAtPosition(pos, data);
            else if (actionType == "RemovePos")
                success = Class.sourceList.RemoveAtPosition(pos);

            if (!success)
            {
                MessageBox.Show("Ошибка! Указанной позиции не существует в списке.", "Выход за границы", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            mainForm.UpdateLists();
            this.Close();
        }

        private void txtPos_TextChanged(object sender, EventArgs e)
        {

        }
    }
}