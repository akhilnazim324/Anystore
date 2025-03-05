namespace Anystore
{
    partial class frmUserDashboard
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
            menuStripTop = new MenuStrip();
            purchaseToolStripMenuItem = new ToolStripMenuItem();
            salesToolStripMenuItem = new ToolStripMenuItem();
            inventoryToolStripMenuItem = new ToolStripMenuItem();
            tblAppFname = new Label();
            pnlFooter = new Panel();
            label1 = new Label();
            lblLoggedInUser = new Label();
            label2 = new Label();
            menuStripTop.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripTop
            // 
            menuStripTop.ImageScalingSize = new Size(20, 20);
            menuStripTop.Items.AddRange(new ToolStripItem[] { purchaseToolStripMenuItem, salesToolStripMenuItem, inventoryToolStripMenuItem });
            menuStripTop.Location = new Point(0, 0);
            menuStripTop.Name = "menuStripTop";
            menuStripTop.Size = new Size(800, 28);
            menuStripTop.TabIndex = 0;
            menuStripTop.Text = "menuStrip1";
            // 
            // purchaseToolStripMenuItem
            // 
            purchaseToolStripMenuItem.Name = "purchaseToolStripMenuItem";
            purchaseToolStripMenuItem.Size = new Size(82, 24);
            purchaseToolStripMenuItem.Text = "purchase";
            // 
            // salesToolStripMenuItem
            // 
            salesToolStripMenuItem.Name = "salesToolStripMenuItem";
            salesToolStripMenuItem.Size = new Size(55, 24);
            salesToolStripMenuItem.Text = "sales";
            // 
            // inventoryToolStripMenuItem
            // 
            inventoryToolStripMenuItem.Name = "inventoryToolStripMenuItem";
            inventoryToolStripMenuItem.Size = new Size(84, 24);
            inventoryToolStripMenuItem.Text = "inventory";
            // 
            // tblAppFname
            // 
            tblAppFname.AutoSize = true;
            tblAppFname.Font = new Font("Algerian", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tblAppFname.Location = new Point(307, 242);
            tblAppFname.Name = "tblAppFname";
            tblAppFname.Size = new Size(118, 22);
            tblAppFname.TabIndex = 6;
            tblAppFname.Text = "Anystore";
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.Coral;
            pnlFooter.Controls.Add(label1);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 394);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(800, 56);
            pnlFooter.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.CornflowerBlue;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(516, 12);
            label1.Name = "label1";
            label1.Size = new Size(168, 20);
            label1.TabIndex = 0;
            label1.Text = "Developed by akhil";
            // 
            // lblLoggedInUser
            // 
            lblLoggedInUser.AutoSize = true;
            lblLoggedInUser.Location = new Point(47, 99);
            lblLoggedInUser.Name = "lblLoggedInUser";
            lblLoggedInUser.Size = new Size(0, 20);
            lblLoggedInUser.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 99);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 7;
            label2.Text = "user:";
            // 
            // frmUserDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblLoggedInUser);
            Controls.Add(label2);
            Controls.Add(tblAppFname);
            Controls.Add(pnlFooter);
            Controls.Add(menuStripTop);
            MainMenuStrip = menuStripTop;
            Name = "frmUserDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User Dashboard";
            WindowState = FormWindowState.Maximized;
            Load += frmUserDashboard_Load;
            menuStripTop.ResumeLayout(false);
            menuStripTop.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripTop;
        private ToolStripMenuItem purchaseToolStripMenuItem;
        private ToolStripMenuItem salesToolStripMenuItem;
        private ToolStripMenuItem inventoryToolStripMenuItem;
        private Label tblAppFname;
        private Panel pnlFooter;
        private Label label1;
        private Label lblLoggedInUser;
        private Label label2;
    }
}