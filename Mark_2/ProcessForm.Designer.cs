namespace Mark_2
{
    partial class ProcessForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            lblK = new Label();
            txtK = new TextBox();
            lblN = new Label();
            txtN = new TextBox();
            btnProcess = new Button();
            SuspendLayout();
            // 
            // lblK
            // 
            lblK.Font = new Font("Amagro bold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblK.ForeColor = Color.SteelBlue;
            lblK.Location = new Point(62, 68);
            lblK.Name = "lblK";
            lblK.Size = new Size(200, 20);
            lblK.TabIndex = 4;
            lblK.Text = "Введите шаг (K):";
            // 
            // txtK
            // 
            txtK.Location = new Point(62, 88);
            txtK.Name = "txtK";
            txtK.Size = new Size(200, 23);
            txtK.TabIndex = 3;
            // 
            // lblN
            // 
            lblN.Font = new Font("Amagro bold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblN.ForeColor = Color.SteelBlue;
            lblN.Location = new Point(62, 128);
            lblN.Name = "lblN";
            lblN.Size = new Size(200, 20);
            lblN.TabIndex = 2;
            lblN.Text = "Введите порог (N) :";
            // 
            // txtN
            // 
            txtN.Location = new Point(62, 148);
            txtN.Name = "txtN";
            txtN.Size = new Size(200, 23);
            txtN.TabIndex = 1;
            // 
            // btnProcess
            // 
            btnProcess.BackColor = Color.Azure;
            btnProcess.Font = new Font("Amagro bold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnProcess.ForeColor = Color.SteelBlue;
            btnProcess.Location = new Point(87, 198);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(150, 40);
            btnProcess.TabIndex = 0;
            btnProcess.Text = "Обработать";
            btnProcess.UseVisualStyleBackColor = false;
            btnProcess.Click += btnProcess_Click;
            // 
            // ProcessForm
            // 
            BackColor = Color.LightBlue;
            ClientSize = new Size(334, 291);
            Controls.Add(btnProcess);
            Controls.Add(txtN);
            Controls.Add(lblN);
            Controls.Add(txtK);
            Controls.Add(lblK);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ProcessForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Параметры";
            ResumeLayout(false);
            PerformLayout();
        }
        private System.Windows.Forms.Label lblK; private System.Windows.Forms.TextBox txtK;
        private System.Windows.Forms.Label lblN; private System.Windows.Forms.TextBox txtN;
        private System.Windows.Forms.Button btnProcess;
    }
}