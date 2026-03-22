using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace WeChatClone
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 当前聊天对象
        private string currentChatUser = "";

        // ================= 登录 =================
        private void btnLogin_Click(object sender, EventArgs e)
        {
            var users = UserService.LoadUsers();

            var user = users.FirstOrDefault(u =>
                u.Username == txtUsername.Text &&
                u.Password == txtPassword.Text);

            if (user == null)
            {
                MessageBox.Show("账号或密码错误！");
                return;
            }

            MessageBox.Show("登录成功！");
            ShowFriendsUI();
        }

        // ================= 注册 =================
        private void btnRegister_Click(object sender, EventArgs e)
        {
            var users = UserService.LoadUsers();

            if (users.Any(u => u.Username == txtUsername.Text))
            {
                MessageBox.Show("用户名已存在！");
                return;
            }

            User newUser = new User()
            {
                Username = txtUsername.Text,
                Password = txtPassword.Text,
                Nickname = txtUsername.Text,
                AvatarPath = ""
            };

            users.Add(newUser);
            UserService.SaveUsers(users);

            MessageBox.Show("注册成功！");
        }

        // ================= 发送消息 =================
        private void btnSend_Click(object sender, EventArgs e)
        {
            string msg = txtMessage.Text.Trim();
            if (msg == "") return;

            // 我（右侧）
            rtbChat.SelectionAlignment = HorizontalAlignment.Right;
            rtbChat.AppendText("我: " + msg + "\n\n");

            // 模拟对方回复（左侧）
            rtbChat.SelectionAlignment = HorizontalAlignment.Left;
            rtbChat.AppendText(currentChatUser + ": 好的\n\n");

            txtMessage.Clear();
        }

        // ================= 头像选择 =================
        private void picAvatar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "图片文件|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picAvatar.ImageLocation = ofd.FileName;
            }
        }

        // ================= 窗体加载 =================
        private void Form1_Load(object sender, EventArgs e)
        {
            ShowLoginUI();

            // ⭐ 关键：绑定事件（防止按钮无效）
            lstFriends.DoubleClick += lstFriends_DoubleClick;
            btnBack.Click += btnBack_Click;
        }

        // ================= 登录界面 =================
        private void ShowLoginUI()
        {
            this.BackgroundImage = Image.FromFile(Application.StartupPath + "\\bg1.jpg");

            txtUsername.Visible = true;
            txtPassword.Visible = true;
            btnLogin.Visible = true;
            btnRegister.Visible = true;

            picAvatar.Visible = false;

            lstFriends.Visible = false;
            rtbChat.Visible = false;
            txtMessage.Visible = false;
            btnSend.Visible = false;

            btnBack.Visible = false;
        }

        // ================= 好友界面 =================
        private void ShowFriendsUI()
        {
            this.BackgroundImage = Image.FromFile(Application.StartupPath + "\\bg2.jpg");

            txtUsername.Visible = false;
            txtPassword.Visible = false;
            btnLogin.Visible = false;
            btnRegister.Visible = false;

            picAvatar.Visible = true;

            lstFriends.Visible = true;

            rtbChat.Visible = false;
            txtMessage.Visible = false;
            btnSend.Visible = false;

            btnBack.Visible = false;

            // 初始化好友列表
            lstFriends.Items.Clear();
            lstFriends.Items.Add("张三");
            lstFriends.Items.Add("李四");
            lstFriends.Items.Add("群聊：学习群");
        }

        // ================= 聊天界面 =================
        private void ShowChatUI()
        {
            this.BackgroundImage = Image.FromFile(Application.StartupPath + "\\bg3.jpg");

            lstFriends.Visible = false;

            rtbChat.Visible = true;
            txtMessage.Visible = true;
            btnSend.Visible = true;

            picAvatar.Visible = true;

            btnBack.Visible = true;

            rtbChat.Clear(); // 清空聊天框
        }

        // ================= 双击好友 =================
        private void lstFriends_DoubleClick(object sender, EventArgs e)
        {
            if (lstFriends.SelectedItem == null) return;

            currentChatUser = lstFriends.SelectedItem.ToString();

            ShowChatUI();
        }

        // ================= 返回按钮 =================
        private void btnBack_Click(object sender, EventArgs e)
        {
            ShowFriendsUI();
        }
    }
}