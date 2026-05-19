namespace Mark_2
{
    partial class ActionForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            lblData = new Label();
            txtData = new TextBox();
            lblPos = new Label();
            txtPos = new TextBox();
            btnExecute = new Button();
            SuspendLayout();
            // 
            // lblData
            // 
            lblData.Font = new Font("Amagro bold", 9F, FontStyle.Bold);
            lblData.ForeColor = Color.SteelBlue;
            lblData.Location = new Point(66, 59);
            lblData.Name = "lblData";
            lblData.Size = new Size(200, 20);
            lblData.TabIndex = 4;
            lblData.Text = "Значение элемента:";
            // 
            // txtData
            // 
            txtData.Location = new Point(66, 79);
            txtData.Name = "txtData";
            txtData.Size = new Size(200, 23);
            txtData.TabIndex = 3;
            // 
            // lblPos
            // 
            lblPos.Font = new Font("Amagro bold", 9F, FontStyle.Bold);
            lblPos.ForeColor = Color.SteelBlue;
            lblPos.Location = new Point(66, 119);
            lblPos.Name = "lblPos";
            lblPos.Size = new Size(200, 20);
            lblPos.TabIndex = 2;
            lblPos.Text = "Позиция:";
            // 
            // txtPos
            // 
            txtPos.Location = new Point(66, 139);
            txtPos.Name = "txtPos";
            txtPos.Size = new Size(200, 23);
            txtPos.TabIndex = 1;
            txtPos.TextChanged += txtPos_TextChanged;
            // 
            // btnExecute
            // 
            btnExecute.BackColor = Color.Azure;
            btnExecute.Font = new Font("Amagro bold", 9F, FontStyle.Bold);
            btnExecute.ForeColor = Color.SteelBlue;
            btnExecute.Location = new Point(91, 189);
            btnExecute.Name = "btnExecute";
            btnExecute.Size = new Size(150, 40);
            btnExecute.TabIndex = 0;
            btnExecute.Text = "Выполнить";
            btnExecute.UseVisualStyleBackColor = false;
            btnExecute.Click += btnExecute_Click;
            // 
            // ActionForm
            // 
            BackColor = Color.LightBlue;
            ClientSize = new Size(334, 291);
            Controls.Add(btnExecute);
            Controls.Add(txtPos);
            Controls.Add(lblPos);
            Controls.Add(txtData);
            Controls.Add(lblData);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ActionForm";
            StartPosition = FormStartPosition.CenterParent;
            ResumeLayout(false);
            PerformLayout();
        }
        private System.Windows.Forms.Label lblData; private System.Windows.Forms.TextBox txtData;
        private System.Windows.Forms.Label lblPos; private System.Windows.Forms.TextBox txtPos;
        private System.Windows.Forms.Button btnExecute;
    }
}