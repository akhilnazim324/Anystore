namespace Anystore.UI
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            PanelLogin = new Panel();
            pcb1 = new PictureBox();
            pboxClose = new PictureBox();
            btnLogin = new Button();
            cmbUserType = new ComboBox();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            lblUserType = new Label();
            lblPassword = new Label();
            lblUsername = new Label();
            lblHeader = new Label();
            PanelLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcb1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pboxClose).BeginInit();
            SuspendLayout();
            // 
            // PanelLogin
            // 
            PanelLogin.BackColor = SystemColors.ButtonFace;
            PanelLogin.Controls.Add(pcb1);
            PanelLogin.Controls.Add(pboxClose);
            PanelLogin.Controls.Add(btnLogin);
            PanelLogin.Controls.Add(cmbUserType);
            PanelLogin.Controls.Add(txtPassword);
            PanelLogin.Controls.Add(txtUsername);
            PanelLogin.Controls.Add(lblUserType);
            PanelLogin.Controls.Add(lblPassword);
            PanelLogin.Controls.Add(lblUsername);
            PanelLogin.Controls.Add(lblHeader);
            PanelLogin.Location = new Point(163, 43);
            PanelLogin.Name = "PanelLogin";
            PanelLogin.Size = new Size(355, 455);
            PanelLogin.TabIndex = 0;
            // 
            // pcb1
            // 
            pcb1.Image = (Image)resources.GetObject("pcb1.Image");
            pcb1.Location = new Point(301, 187);
            pcb1.Name = "pcb1";
            pcb1.Size = new Size(20, 27);
            pcb1.SizeMode = PictureBoxSizeMode.StretchImage;
            pcb1.TabIndex = 9;
            pcb1.TabStop = false;
            pcb1.Click += pcb1_Click;
            // 
            // pboxClose
            // 
            pboxClose.Image = (Image)resources.GetObject("pboxClose.Image");
            pboxClose.Location = new Point(301, 22);
            pboxClose.Name = "pboxClose";
            pboxClose.Size = new Size(41, 32);
            pboxClose.SizeMode = PictureBoxSizeMode.StretchImage;
            pboxClose.TabIndex = 8;
            pboxClose.TabStop = false;
            pboxClose.Click += pboxClose_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.IndianRed;
            btnLogin.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(116, 357);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(94, 29);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // cmbUserType
            // 
            cmbUserType.FormattingEnabled = true;
            cmbUserType.Items.AddRange(new object[] { "User", "Admin" });
            cmbUserType.Location = new Point(69, 275);
            cmbUserType.Name = "cmbUserType";
            cmbUserType.Size = new Size(217, 28);
            cmbUserType.TabIndex = 6;
            
            cmbUserType.MouseHover += cmbUserType_MouseHover;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(69, 187);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(217, 27);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Location = new Point(69, 120);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(217, 27);
            txtUsername.TabIndex = 4;
            // 
            // lblUserType
            // 
            lblUserType.AutoSize = true;
            lblUserType.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserType.Location = new Point(64, 239);
            lblUserType.Name = "lblUserType";
            lblUserType.Size = new Size(85, 23);
            lblUserType.TabIndex = 3;
            lblUserType.Text = "User Type";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(64, 155);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(82, 23);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(64, 94);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(87, 23);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeader.Location = new Point(126, 29);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(68, 25);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "LOGIN";
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Blue;
            ClientSize = new Size(691, 560);
            Controls.Add(PanelLogin);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "login";
            Load += frmLogin_Load;
            PanelLogin.ResumeLayout(false);
            PanelLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcb1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pboxClose).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelLogin;
        private Label lblHeader;
        private Label lblUsername;
        private Label lblUserType;
        private Label lblPassword;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private ComboBox cmbUserType;
        private Button btnLogin;
        private PictureBox pboxClose;
        private PictureBox pcb1;
    }
}