namespace ServerResepts
{
    partial class Form1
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
            Starter = new Button();
            Requests = new ListBox();
            SuspendLayout();
            // 
            // Starter
            // 
            Starter.Location = new Point(12, 12);
            Starter.Name = "Starter";
            Starter.Size = new Size(211, 29);
            Starter.TabIndex = 0;
            Starter.Text = "Start/Stop";
            Starter.UseVisualStyleBackColor = true;
            Starter.Click += Starter_Click;
            // 
            // Requests
            // 
            Requests.FormattingEnabled = true;
            Requests.Location = new Point(12, 76);
            Requests.Name = "Requests";
            Requests.Size = new Size(211, 184);
            Requests.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(242, 307);
            Controls.Add(Requests);
            Controls.Add(Starter);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button Starter;
        private ListBox Requests;
    }
}
