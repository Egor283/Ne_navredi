using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control2.Data
{
    public partial class Client
    {
        public string fio { get { return name + " " + patronymic + " " + lastname; } }
    }
}
