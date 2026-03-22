namespace WeChatClone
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
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnRegister = new Button();
            lstFriends = new ListBox();
            rtbChat = new RichTextBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            picAvatar = new PictureBox();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(269, 126);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(150, 30);
            txtUsername.TabIndex = 0;
            txtUsername.Text = "用户名输入";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(269, 194);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(150, 30);
            txtPassword.TabIndex = 1;
            txtPassword.Text = "密码输入";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(389, 252);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(112, 34);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "登录按钮";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(173, 252);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(112, 34);
            btnRegister.TabIndex = 3;
            btnRegister.Text = "注册按钮";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // lstFriends
            // 
            lstFriends.FormattingEnabled = true;
            lstFriends.ItemHeight = 24;
            lstFriends.Location = new Point(1, 155);
            lstFriends.Name = "lstFriends";
            lstFriends.Size = new Size(160, 268);
            lstFriends.TabIndex = 4;
            // 
            // rtbChat
            // 
            rtbChat.Location = new Point(188, 21);
            rtbChat.Name = "rtbChat";
            rtbChat.Size = new Size(587, 315);
            rtbChat.TabIndex = 5;
            rtbChat.Text = "";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(188, 354);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(587, 30);
            txtMessage.TabIndex = 6;
            txtMessage.Text = "消息输入";
            // 
            // btnSend
            // 
            btnSend.Location = new Point(269, 404);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(150, 34);
            btnSend.TabIndex = 7;
            btnSend.Text = "发送消息";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // picAvatar
            // 
            picAvatar.Location = new Point(1, 0);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(160, 132);
            picAvatar.TabIndex = 8;
            picAvatar.TabStop = false;
            picAvatar.Click += picAvatar_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(514, 404);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 9;
            btnBack.Text = "← 返回";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(picAvatar);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(rtbChat);
            Controls.Add(lstFriends);
            Controls.Add(btnRegister);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Name = "Form1";
            Text = "聊天系统";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private ListBox lstFriends;
        private RichTextBox rtbChat;
        private TextBox txtMessage;
        private Button btnSend;
        private PictureBox picAvatar;
        private Button btnBack;
    }
}
