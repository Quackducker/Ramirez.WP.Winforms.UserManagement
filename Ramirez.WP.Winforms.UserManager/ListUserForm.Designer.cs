namespace Ramirez.WP.Winforms.UserManager
{
    partial class ListUserForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgViewUsers = new DataGridView();
            label4 = new Label();
            btnNew = new Button();
            button2 = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgViewUsers).BeginInit();
            SuspendLayout();
            // 
            // dgViewUsers
            // 
            dgViewUsers.BackgroundColor = Color.FromArgb(255, 192, 128);
            dgViewUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgViewUsers.Location = new Point(12, 97);
            dgViewUsers.Name = "dgViewUsers";
            dgViewUsers.Size = new Size(407, 304);
            dgViewUsers.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(116, 20);
            label4.Name = "label4";
            label4.Size = new Size(176, 37);
            label4.TabIndex = 8;
            label4.Text = "List Of Users";
            label4.Click += label4_Click;
            // 
            // btnNew
            // 
            btnNew.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNew.Location = new Point(107, 53);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(185, 38);
            btnNew.TabIndex = 9;
            btnNew.Text = "NEW";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(128, 255, 128);
            button2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(84, 408);
            button2.Name = "button2";
            button2.Size = new Size(279, 52);
            button2.TabIndex = 10;
            button2.Text = "VIEW";
            button2.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackgroundImage = Properties.Resources.refresh_icon_symbol_design_illustration_vector;
            btnRefresh.BackgroundImageLayout = ImageLayout.None;
            btnRefresh.Location = new Point(339, 67);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(89, 30);
            btnRefresh.TabIndex = 11;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // ListUserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(426, 472);
            Controls.Add(btnRefresh);
            Controls.Add(button2);
            Controls.Add(btnNew);
            Controls.Add(label4);
            Controls.Add(dgViewUsers);
            Name = "ListUserForm";
            Text = "ListUserForm";
            ((System.ComponentModel.ISupportInitialize)dgViewUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgViewUsers;
        private Label label4;
        private Button btnNew;
        private Button button2;
        private Button btnRefresh;
    }
}