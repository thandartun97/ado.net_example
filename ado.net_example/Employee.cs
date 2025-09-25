using System;
using System.Collections.Generic;
using System.Text;

namespace ado.net_example
{
    class Employee:IEmployee
    {
        public int ID { get; }
        public string Name { get; set; }
        public int DID { get; set; }
        public int SSN { get; set; }

        public Employee(int id, string name, int did, int ssn)
        {
            this.ID = id;
            this.Name = name;
            this.DID = did;
            this.SSN = ssn;
        }
    }
}
