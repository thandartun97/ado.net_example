using System;
using System.Collections.Generic;
using System.Text;

namespace ado.net_example
{
    interface IEmployee
    {
        public int ID { get; }
        public string Name { get; set; }
        public int DID { get; set; }
        public int SSN { get; set; }

    }
}
