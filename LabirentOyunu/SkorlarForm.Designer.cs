namespace LabirentOyunu
{
    partial class SkorlarForm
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
            dgvSkorlar = new DataGridView();
            btnDisaAktar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSkorlar).BeginInit();
            SuspendLayout();
            // 
            // dgvSkorlar
            // 
            dgvSkorlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSkorlar.Location = new Point(204, 83);
            dgvSkorlar.Name = "dgvSkorlar";
            dgvSkorlar.RowHeadersWidth = 62;
            dgvSkorlar.Size = new Size(360, 225);
            dgvSkorlar.TabIndex = 0;
            // 
            // btnDisaAktar
            // 
            btnDisaAktar.Location = new Point(95, 380);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(112, 34);
            btnDisaAktar.TabIndex = 1;
            btnDisaAktar.Text = "button1";
            btnDisaAktar.UseVisualStyleBackColor = true;
            // 
            // SkorlarForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDisaAktar);
            Controls.Add(dgvSkorlar);
            Name = "SkorlarForm";
            Text = "SkorlarForm";
            ((System.ComponentModel.ISupportInitialize)dgvSkorlar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvSkorlar;
        private Button btnDisaAktar;
    }
}