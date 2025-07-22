using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfTest.Model
{
    public class User 
    {
        public string UserName { get; set; }
        public string UserPwd { get; set; }
    }

    

    public class LoginReponseDto
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string UserPwd { get; set; }
        public string Token { get; set; }
    }


}
