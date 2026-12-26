namespace LabirentOyunu
{
    partial class AnaMenuForm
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
            menuStrip1 = new MenuStrip();
            lblHosgeldin = new Label();
            lblRekor = new Label();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(578, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // lblHosgeldin
            // 
            lblHosgeldin.AutoSize = true;
            lblHosgeldin.Location = new Point(12, 40);
            lblHosgeldin.Name = "lblHosgeldin";
            lblHosgeldin.Size = new Size(59, 25);
            lblHosgeldin.TabIndex = 1;
            lblHosgeldin.Text = "label1";
            // 
            // lblRekor
            // 
            lblRekor.AutoSize = true;
            lblRekor.Location = new Point(12, 90);
            lblRekor.Name = "lblRekor";
            lblRekor.Size = new Size(59, 25);
            lblRekor.TabIndex = 2;
            lblRekor.Text = "label2";
            // 
            // AnaMenuForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(578, 344);
            Controls.Add(lblRekor);
            Controls.Add(lblHosgeldin);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "AnaMenuForm";
            Text = "AnaMenuForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private Label lblHosgeldin;
        private Label lblRekor;
    }
}