using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text;

namespace AisLaba6Model
{
    public class MainLogic
    {
        public List<Employee> _employees { get; private set; } = [];

        public void AddEmployee(Employee emp) { 
            _employees.Add(emp);
        }

        public bool RemoveEmployee(Employee emp) {
            return _employees.Remove(emp);
        }

        public void ChangeBank(int id, IBankService newb) {
            _employees[id].BankService = newb;
        }
    }
}
