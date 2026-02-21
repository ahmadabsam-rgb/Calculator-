namespace Calcolatrice2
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
            this.labelCronologia = new System.Windows.Forms.Label();
            this.richTextBoxCronologia = new System.Windows.Forms.RichTextBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelCronologia
            // 
            this.labelCronologia.AutoSize = true;
            this.labelCronologia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCronologia.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCronologia.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.labelCronologia.Location = new System.Drawing.Point(3, 0);
            this.labelCronologia.Name = "labelCronologia";
            this.labelCronologia.Size = new System.Drawing.Size(309, 38);
            this.labelCronologia.TabIndex = 3;
            this.labelCronologia.Text = "Cronologia";
            // 
            // richTextBoxCronologia
            // 
            this.richTextBoxCronologia.BackColor = System.Drawing.Color.Black;
            this.richTextBoxCronologia.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBoxCronologia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBoxCronologia.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBoxCronologia.ForeColor = System.Drawing.Color.White;
            this.richTextBoxCronologia.Location = new System.Drawing.Point(3, 41);
            this.richTextBoxCronologia.Name = "richTextBoxCronologia";
            this.richTextBoxCronologia.ReadOnly = true;
            this.richTextBoxCronologia.Size = new System.Drawing.Size(309, 341);
            this.richTextBoxCronologia.TabIndex = 2;
            this.richTextBoxCronologia.Text = "";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.labelCronologia, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.richTextBoxCronologia, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 90F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(315, 385);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(315, 385);
            this.Controls.Add(this.tableLayoutPanel1);
            this.ForeColor = System.Drawing.Color.White;
            this.MinimumSize = new System.Drawing.Size(331, 424);
            this.Name = "Form2";
            this.Text = "Form2";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelCronologia;
        private System.Windows.Forms.RichTextBox richTextBoxCronologia;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}