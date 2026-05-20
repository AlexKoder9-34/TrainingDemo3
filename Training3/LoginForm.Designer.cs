namespace Training3
{
    partial class LoginForm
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
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            loginTextBox = new TextBox();
            passwordTextBox = new TextBox();
            exitButton = new Button();
            logInButton = new Button();
            guestButton = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(324, 37);
            label1.Name = "label1";
            label1.Size = new Size(152, 26);
            label1.TabIndex = 0;
            label1.Text = "ООО «Обувь»";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Icon;
            pictureBox1.Location = new Point(32, 26);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(196, 170);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(324, 170);
            label2.Name = "label2";
            label2.Size = new Size(88, 26);
            label2.TabIndex = 2;
            label2.Text = "Пароль:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(324, 93);
            label3.Name = "label3";
            label3.Size = new Size(78, 26);
            label3.TabIndex = 3;
            label3.Text = "Логин:";
            // 
            // loginTextBox
            // 
            loginTextBox.Location = new Point(324, 122);
            loginTextBox.Name = "loginTextBox";
            loginTextBox.Size = new Size(277, 27);
            loginTextBox.TabIndex = 4;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(324, 199);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PasswordChar = '*';
            passwordTextBox.Size = new Size(277, 27);
            passwordTextBox.TabIndex = 5;
            // 
            // exitButton
            // 
            exitButton.Location = new Point(15, 402);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(137, 33);
            exitButton.TabIndex = 6;
            exitButton.Text = "Выход";
            exitButton.UseVisualStyleBackColor = true;
            // 
            // logInButton
            // 
            logInButton.Location = new Point(324, 257);
            logInButton.Name = "logInButton";
            logInButton.Size = new Size(88, 33);
            logInButton.TabIndex = 7;
            logInButton.Text = "Войти";
            logInButton.UseVisualStyleBackColor = true;
            logInButton.Click += logInButton_Click;
            // 
            // guestButton
            // 
            guestButton.Location = new Point(467, 257);
            guestButton.Name = "guestButton";
            guestButton.Size = new Size(137, 33);
            guestButton.TabIndex = 8;
            guestButton.Text = "Войти как гость";
            guestButton.UseVisualStyleBackColor = true;
            guestButton.Click += this.guestButton_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(guestButton);
            Controls.Add(logInButton);
            Controls.Add(exitButton);
            Controls.Add(passwordTextBox);
            Controls.Add(loginTextBox);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Name = "LoginForm";
            Text = "Авторизация";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label3;
        private TextBox loginTextBox;
        private TextBox passwordTextBox;
        private Button exitButton;
        private Button logInButton;
        private Button guestButton;
    }
}
