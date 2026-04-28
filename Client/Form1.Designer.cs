namespace Client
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
            txtGuess = new TextBox();
            btnSend = new Button();
            btnConnect = new Button();
            lstMessages = new ListBox();
            SuspendLayout();
            // 
            // txtGuess
            // 
            txtGuess.Location = new Point(12, 12);
            txtGuess.Name = "txtGuess";
            txtGuess.Size = new Size(347, 23);
            txtGuess.TabIndex = 0;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(12, 41);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(347, 53);
            btnSend.TabIndex = 1;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(12, 100);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(347, 51);
            btnConnect.TabIndex = 2;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            // 
            // lstMessages
            // 
            lstMessages.FormattingEnabled = true;
            lstMessages.ItemHeight = 15;
            lstMessages.Location = new Point(12, 157);
            lstMessages.Name = "lstMessages";
            lstMessages.Size = new Size(347, 214);
            lstMessages.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(373, 388);
            Controls.Add(lstMessages);
            Controls.Add(btnConnect);
            Controls.Add(btnSend);
            Controls.Add(txtGuess);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtGuess;
        private Button btnSend;
        private Button btnConnect;
        private ListBox lstMessages;
    }
}
