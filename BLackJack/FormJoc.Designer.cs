namespace BLackJack
{
    partial class FormJoc
    {
        
        private System.ComponentModel.IContainer components = null;

       
        /// <param name="disposing"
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
            this.btnHit = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btnStand = new System.Windows.Forms.Button();
            this.lblMesaj = new System.Windows.Forms.Label();
            this.txtAfisaj = new System.Windows.Forms.TextBox();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.cartePlayer1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.cartePlayer1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnHit
            // 
            this.btnHit.Location = new System.Drawing.Point(231, 265);
            this.btnHit.Name = "btnHit";
            this.btnHit.Size = new System.Drawing.Size(206, 45);
            this.btnHit.TabIndex = 0;
            this.btnHit.Text = "Trage carte ";
            this.btnHit.UseVisualStyleBackColor = true;
            this.btnHit.Click += new System.EventHandler(this.btnHit_Click_1);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(493, 197);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(8, 8);
            this.button2.TabIndex = 1;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // btnStand
            // 
            this.btnStand.Location = new System.Drawing.Point(231, 316);
            this.btnStand.Name = "btnStand";
            this.btnStand.Size = new System.Drawing.Size(206, 46);
            this.btnStand.TabIndex = 2;
            this.btnStand.Text = "Stau";
            this.btnStand.UseVisualStyleBackColor = true;
            this.btnStand.Click += new System.EventHandler(this.btnStand_Click_1);
            // 
            // lblMesaj
            // 
            this.lblMesaj.AutoSize = true;
            this.lblMesaj.Location = new System.Drawing.Point(402, 249);
            this.lblMesaj.Name = "lblMesaj";
            this.lblMesaj.Size = new System.Drawing.Size(35, 13);
            this.lblMesaj.TabIndex = 3;
            this.lblMesaj.Text = "label1";
            // 
            // txtAfisaj
            // 
            this.txtAfisaj.Location = new System.Drawing.Point(812, 142);
            this.txtAfisaj.Multiline = true;
            this.txtAfisaj.Name = "txtAfisaj";
            this.txtAfisaj.Size = new System.Drawing.Size(349, 302);
            this.txtAfisaj.TabIndex = 4;
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(592, 142);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.Size = new System.Drawing.Size(214, 302);
            this.txtLog.TabIndex = 5;
            // 
            // cartePlayer1
            // 
            this.cartePlayer1.Location = new System.Drawing.Point(53, 249);
            this.cartePlayer1.Name = "cartePlayer1";
            this.cartePlayer1.Size = new System.Drawing.Size(90, 100);
            this.cartePlayer1.TabIndex = 6;
            this.cartePlayer1.TabStop = false;
            // 
            // FormJoc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1426, 596);
            this.Controls.Add(this.cartePlayer1);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.txtAfisaj);
            this.Controls.Add(this.lblMesaj);
            this.Controls.Add(this.btnStand);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnHit);
            this.Name = "FormJoc";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.cartePlayer1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnHit;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnStand;
        private System.Windows.Forms.Label lblMesaj;
        private System.Windows.Forms.TextBox txtAfisaj;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.PictureBox cartePlayer1;
    }
}

