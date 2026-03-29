namespace HashPathThreads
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
            lblShowHash = new Label();
            btnHash = new Button();
            txtInput = new TextBox();
            btnShowConsole = new Button();
            SuspendLayout();
            // 
            // lblShowHash
            // 
            lblShowHash.AutoSize = true;
            lblShowHash.Location = new Point(362, 119);
            lblShowHash.Name = "lblShowHash";
            lblShowHash.Size = new Size(50, 20);
            lblShowHash.TabIndex = 0;
            lblShowHash.Text = "label1";
            // 
            // btnHash
            // 
            btnHash.Location = new Point(340, 212);
            btnHash.Name = "btnHash";
            btnHash.Size = new Size(94, 29);
            btnHash.TabIndex = 1;
            btnHash.Text = "Show";
            btnHash.UseVisualStyleBackColor = true;
            btnHash.Click += btnHash_Click;
            // 
            // txtInput
            // 
            txtInput.Location = new Point(326, 160);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(125, 27);
            txtInput.TabIndex = 2;
            // 
            // btnShowConsole
            // 
            btnShowConsole.Location = new Point(694, 409);
            btnShowConsole.Name = "btnShowConsole";
            btnShowConsole.Size = new Size(94, 29);
            btnShowConsole.TabIndex = 3;
            btnShowConsole.Text = "Show";
            btnShowConsole.UseVisualStyleBackColor = true;
            btnShowConsole.Click += btnShowConsole_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnShowConsole);
            Controls.Add(txtInput);
            Controls.Add(btnHash);
            Controls.Add(lblShowHash);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblShowHash;
        private Button btnHash;
        private TextBox txtInput;
        private Button btnShowConsole;
    }
}
