using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP._01._01.A
{
    public class UserData
    {
        public static User User { get; set; } = null;
        public static bool IsAuth => User != null;

    }
}
