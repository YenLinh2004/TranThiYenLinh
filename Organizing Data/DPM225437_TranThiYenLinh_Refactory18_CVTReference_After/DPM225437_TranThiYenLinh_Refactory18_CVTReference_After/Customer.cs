using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory18_CVTReference_After
{
    class Customer
    {
        private static Dictionary<string, Customer> _instances = new Dictionary<string, Customer>();


        public string Name { get; private set; }

        private Customer(string name)
        {
            Name = name;
        }

        public static Customer GetNamed(string name)
        {
            if (!_instances.ContainsKey(name))
                _instances[name] = new Customer(name);
            return _instances[name];
        }
    }
}
