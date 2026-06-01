namespace guiapracticar
{
    partial class Form2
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
			this.button1 = new System.Windows.Forms.Button();
			this.textNota1 = new System.Windows.Forms.TextBox();
			this.textNota2 = new System.Windows.Forms.TextBox();
			this.textNota3 = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(244, 144);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(75, 23);
			this.button1.TabIndex = 0;
			this.button1.Text = "Calcular";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// textNota1
			// 
			this.textNota1.Location = new System.Drawing.Point(390, 53);
			this.textNota1.Name = "textNota1";
			this.textNota1.Size = new System.Drawing.Size(100, 22);
			this.textNota1.TabIndex = 1;
			// 
			// textNota2
			// 
			this.textNota2.Location = new System.Drawing.Point(390, 144);
			this.textNota2.Name = "textNota2";
			this.textNota2.Size = new System.Drawing.Size(100, 22);
			this.textNota2.TabIndex = 2;
			// 
			// textNota3
			// 
			this.textNota3.Location = new System.Drawing.Point(390, 233);
			this.textNota3.Name = "textNota3";
			this.textNota3.Size = new System.Drawing.Size(100, 22);
			this.textNota3.TabIndex = 3;
			// 
			// Form2
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.textNota3);
			this.Controls.Add(this.textNota2);
			this.Controls.Add(this.textNota1);
			this.Controls.Add(this.button1);
			this.Name = "Form2";
			this.Text = "Form2";
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textNota1;
        private System.Windows.Forms.TextBox textNota2;
        private System.Windows.Forms.TextBox textNota3;
    }
}