namespace Jyanken
{
    partial class FormJynken
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBoxCPU = new PictureBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            pictureBoxMyhand = new PictureBox();
            ResultTextBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCPU).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMyhand).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxCPU
            // 
            pictureBoxCPU.Location = new Point(403, 19);
            pictureBoxCPU.Name = "pictureBoxCPU";
            pictureBoxCPU.Size = new Size(332, 284);
            pictureBoxCPU.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxCPU.TabIndex = 3;
            pictureBoxCPU.TabStop = false;
            pictureBoxCPU.UseWaitCursor = true;
            // 
            // button1
            // 
            button1.Image = Properties.Resources.Guu2;
            button1.Location = new Point(173, 716);
            button1.Name = "button1";
            button1.Size = new Size(172, 160);
            button1.TabIndex = 4;
            button1.UseVisualStyleBackColor = true;
            button1.UseWaitCursor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Image = Properties.Resources.Cyoki2;
            button2.Location = new Point(490, 716);
            button2.Name = "button2";
            button2.Size = new Size(166, 160);
            button2.TabIndex = 5;
            button2.UseVisualStyleBackColor = true;
            button2.UseWaitCursor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Image = Properties.Resources.Paa2;
            button3.Location = new Point(792, 717);
            button3.Name = "button3";
            button3.Size = new Size(152, 160);
            button3.TabIndex = 6;
            button3.UseVisualStyleBackColor = true;
            button3.UseWaitCursor = true;
            button3.Click += button3_Click;
            // 
            // pictureBoxMyhand
            // 
            pictureBoxMyhand.Location = new Point(403, 377);
            pictureBoxMyhand.Name = "pictureBoxMyhand";
            pictureBoxMyhand.Size = new Size(332, 266);
            pictureBoxMyhand.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxMyhand.TabIndex = 7;
            pictureBoxMyhand.TabStop = false;
            pictureBoxMyhand.UseWaitCursor = true;
            // 
            // ResultTextBox
            // 
            ResultTextBox.BackColor = SystemColors.Control;
            ResultTextBox.Font = new Font("Yu Gothic UI", 15F);
            ResultTextBox.ForeColor = SystemColors.WindowText;
            ResultTextBox.Location = new Point(173, 325);
            ResultTextBox.Name = "ResultTextBox";
            ResultTextBox.Size = new Size(194, 41);
            ResultTextBox.TabIndex = 8;
            ResultTextBox.UseWaitCursor = true;
            // 
            // FormJynken
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 953);
            Controls.Add(ResultTextBox);
            Controls.Add(pictureBoxMyhand);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(pictureBoxCPU);
            Font = new Font("Yu Gothic UI", 9F);
            Name = "FormJynken";
            Text = "じゃんけん";
            UseWaitCursor = true;
            ((System.ComponentModel.ISupportInitialize)pictureBoxCPU).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMyhand).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button1;
        private Button button2;
        private Button button3;
        private PictureBox pictureBoxMyhand;
        private PictureBox pictureBoxCPU;
        private TextBox ResultTextBox;
    }
}
