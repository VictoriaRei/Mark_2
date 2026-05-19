namespace Mark_2

{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            menuStrip1 = new MenuStrip();
            menuTask = new ToolStripMenuItem();
            menuCreate = new ToolStripMenuItem();
            menuEdit = new ToolStripMenuItem();
            menuAdd = new ToolStripMenuItem();
            menuAddFirst = new ToolStripMenuItem();
            menuAddLast = new ToolStripMenuItem();
            menuAddPos = new ToolStripMenuItem();
            menuRemove = new ToolStripMenuItem();
            menuRemoveFirst = new ToolStripMenuItem();
            menuRemoveLast = new ToolStripMenuItem();
            menuRemovePos = new ToolStripMenuItem();
            menuProcess = new ToolStripMenuItem();
            menuDestroy = new ToolStripMenuItem();
            menuAbout = new ToolStripMenuItem();
            menuExit = new ToolStripMenuItem();
            panelAbout = new Panel();
            lblAbout = new Label();
            panelTask = new Panel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            listBoxResult = new ListBox();
            listBoxSource = new ListBox();
            label4 = new Label();
            menuStrip1.SuspendLayout();
            panelAbout.SuspendLayout();
            panelTask.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuTask, menuAbout, menuExit });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(814, 24);
            menuStrip1.TabIndex = 2;
            // 
            // menuTask
            // 
            menuTask.DropDownItems.AddRange(new ToolStripItem[] { menuCreate, menuEdit, menuProcess, menuDestroy });
            menuTask.Name = "menuTask";
            menuTask.Size = new Size(64, 20);
            menuTask.Text = "Задание";
            menuTask.Click += menuTask_Click;
            // 
            // menuCreate
            // 
            menuCreate.Name = "menuCreate";
            menuCreate.Size = new Size(204, 22);
            menuCreate.Text = "Создание списка";
            menuCreate.Click += MenuCreate_Click;
            // 
            // menuEdit
            // 
            menuEdit.DropDownItems.AddRange(new ToolStripItem[] { menuAdd, menuRemove });
            menuEdit.Name = "menuEdit";
            menuEdit.Size = new Size(204, 22);
            menuEdit.Text = "Редактирование списка";
            // 
            // menuAdd
            // 
            menuAdd.DropDownItems.AddRange(new ToolStripItem[] { menuAddFirst, menuAddLast, menuAddPos });
            menuAdd.Name = "menuAdd";
            menuAdd.Size = new Size(196, 22);
            menuAdd.Text = "Добавление элемента";
            // 
            // menuAddFirst
            // 
            menuAddFirst.Name = "menuAddFirst";
            menuAddFirst.Size = new Size(200, 22);
            menuAddFirst.Text = "В начало";
            menuAddFirst.Click += MenuAddFirst_Click;
            // 
            // menuAddLast
            // 
            menuAddLast.Name = "menuAddLast";
            menuAddLast.Size = new Size(200, 22);
            menuAddLast.Text = "В конец";
            menuAddLast.Click += MenuAddLast_Click;
            // 
            // menuAddPos
            // 
            menuAddPos.Name = "menuAddPos";
            menuAddPos.Size = new Size(200, 22);
            menuAddPos.Text = "В произвольную точку";
            menuAddPos.Click += MenuAddAtPos_Click;
            // 
            // menuRemove
            // 
            menuRemove.DropDownItems.AddRange(new ToolStripItem[] { menuRemoveFirst, menuRemoveLast, menuRemovePos });
            menuRemove.Name = "menuRemove";
            menuRemove.Size = new Size(196, 22);
            menuRemove.Text = "Удаление элемента";
            // 
            // menuRemoveFirst
            // 
            menuRemoveFirst.Name = "menuRemoveFirst";
            menuRemoveFirst.Size = new Size(198, 22);
            menuRemoveFirst.Text = "В начале";
            menuRemoveFirst.Click += MenuRemoveFirst_Click;
            // 
            // menuRemoveLast
            // 
            menuRemoveLast.Name = "menuRemoveLast";
            menuRemoveLast.Size = new Size(198, 22);
            menuRemoveLast.Text = "В конце";
            menuRemoveLast.Click += MenuRemoveLast_Click;
            // 
            // menuRemovePos
            // 
            menuRemovePos.Name = "menuRemovePos";
            menuRemovePos.Size = new Size(198, 22);
            menuRemovePos.Text = "В произвольной точке";
            menuRemovePos.Click += MenuRemoveAtPos_Click;
            // 
            // menuProcess
            // 
            menuProcess.Name = "menuProcess";
            menuProcess.Size = new Size(204, 22);
            menuProcess.Text = "Обработка списка";
            menuProcess.Click += MenuProcess_Click;
            // 
            // menuDestroy
            // 
            menuDestroy.Name = "menuDestroy";
            menuDestroy.Size = new Size(204, 22);
            menuDestroy.Text = "Разрушение списка";
            menuDestroy.Click += MenuDestroy_Click;
            // 
            // menuAbout
            // 
            menuAbout.Name = "menuAbout";
            menuAbout.Size = new Size(94, 20);
            menuAbout.Text = "О программе";
            menuAbout.Click += menuAbout_Click;
            // 
            // menuExit
            // 
            menuExit.Name = "menuExit";
            menuExit.Size = new Size(53, 20);
            menuExit.Text = "Выход";
            menuExit.Click += MenuExit_Click;
            // 
            // panelAbout
            // 
            panelAbout.BackColor = Color.LightBlue;
            panelAbout.Controls.Add(lblAbout);
            panelAbout.Dock = DockStyle.Fill;
            panelAbout.Location = new Point(0, 24);
            panelAbout.Name = "panelAbout";
            panelAbout.Size = new Size(814, 481);
            panelAbout.TabIndex = 1;
            panelAbout.Visible = false;
            panelAbout.Paint += panelAbout_Paint;
            // 
            // lblAbout
            // 
            lblAbout.BackColor = Color.LightBlue;
            lblAbout.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            lblAbout.ForeColor = Color.SteelBlue;
            lblAbout.Location = new Point(0, 133);
            lblAbout.Name = "lblAbout";
            lblAbout.Size = new Size(814, 201);
            lblAbout.TabIndex = 0;
            lblAbout.Text = resources.GetString("lblAbout.Text");
            lblAbout.Click += lblAbout_Click_1;
            // 
            // panelTask
            // 
            panelTask.BackColor = Color.LightBlue;
            panelTask.Controls.Add(label3);
            panelTask.Controls.Add(label2);
            panelTask.Controls.Add(label1);
            panelTask.Controls.Add(listBoxResult);
            panelTask.Controls.Add(listBoxSource);
            panelTask.Controls.Add(label4);
            panelTask.Dock = DockStyle.Fill;
            panelTask.Location = new Point(0, 0);
            panelTask.Name = "panelTask";
            panelTask.Size = new Size(814, 505);
            panelTask.TabIndex = 0;
            panelTask.Visible = false;
            panelTask.Paint += panelTask_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Amagro bold", 48F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.ForeColor = Color.SteelBlue;
            label3.Location = new Point(12, 8);
            label3.Name = "label3";
            label3.Size = new Size(789, 77);
            label3.TabIndex = 8;
            label3.Text = "---------------------------";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Amagro bold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.SteelBlue;
            label2.Location = new Point(459, 89);
            label2.Name = "label2";
            label2.Size = new Size(258, 19);
            label2.TabIndex = 0;
            label2.Text = "Новый список (результат)";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Amagro bold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(131, 89);
            label1.Name = "label1";
            label1.Size = new Size(188, 19);
            label1.TabIndex = 1;
            label1.Text = "Исходный список";
            // 
            // listBoxResult
            // 
            listBoxResult.Font = new Font("SeoulHangang M", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBoxResult.FormattingEnabled = true;
            listBoxResult.Location = new Point(467, 111);
            listBoxResult.Name = "listBoxResult";
            listBoxResult.Size = new Size(250, 276);
            listBoxResult.TabIndex = 2;
            // 
            // listBoxSource
            // 
            listBoxSource.Font = new Font("SeoulHangang M", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBoxSource.FormattingEnabled = true;
            listBoxSource.Location = new Point(100, 111);
            listBoxSource.Name = "listBoxSource";
            listBoxSource.Size = new Size(250, 276);
            listBoxSource.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Amagro bold", 48F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label4.ForeColor = Color.SteelBlue;
            label4.Location = new Point(12, 395);
            label4.Name = "label4";
            label4.Size = new Size(789, 77);
            label4.TabIndex = 7;
            label4.Text = "---------------------------";
            // 
            // MainForm
            // 
            ClientSize = new Size(814, 505);
            Controls.Add(panelAbout);
            Controls.Add(menuStrip1);
            Controls.Add(panelTask);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Лабораторная работа №2";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelAbout.ResumeLayout(false);
            panelTask.ResumeLayout(false);
            panelTask.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        private System.Windows.Forms.MenuStrip menuStrip1; private System.Windows.Forms.ToolStripMenuItem menuAbout; private System.Windows.Forms.ToolStripMenuItem menuTask; private System.Windows.Forms.ToolStripMenuItem menuCreate; private System.Windows.Forms.ToolStripMenuItem menuEdit; private System.Windows.Forms.ToolStripMenuItem menuAdd; private System.Windows.Forms.ToolStripMenuItem menuAddFirst; private System.Windows.Forms.ToolStripMenuItem menuAddLast; private System.Windows.Forms.ToolStripMenuItem menuAddPos; private System.Windows.Forms.ToolStripMenuItem menuRemove; private System.Windows.Forms.ToolStripMenuItem menuRemoveFirst; private System.Windows.Forms.ToolStripMenuItem menuRemoveLast; private System.Windows.Forms.ToolStripMenuItem menuRemovePos; private System.Windows.Forms.ToolStripMenuItem menuProcess; private System.Windows.Forms.ToolStripMenuItem menuDestroy; private System.Windows.Forms.ToolStripMenuItem menuExit; private System.Windows.Forms.Panel panelAbout; private System.Windows.Forms.Label lblAbout; private System.Windows.Forms.Panel panelTask; private System.Windows.Forms.ListBox listBoxSource; private System.Windows.Forms.ListBox listBoxResult; private System.Windows.Forms.Label label2; private System.Windows.Forms.Label label1;
        private Label label4;
        private Label label3;
    }
}