using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP._01._01.A
{
    public partial class User
    {
        public bool IsAdmin => RoleID == 1;
        public bool IsManager => RoleID == 2;

    }
}
