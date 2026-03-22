using System;
using System.Collections.Generic;

namespace WeChatClone
{
    public class User
    {
        public string Username { get; set; }   // 用户名
        public string Password { get; set; }   // 密码
        public string Nickname { get; set; }   // 昵称
        public string AvatarPath { get; set; } // 头像路径
    }
}
