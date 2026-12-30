
using System.ComponentModel;

namespace AisLaba6Model
{
    public abstract class Employee : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public string Name;
        public double BaseSalary;
        public IBankService BankService;

        public abstract string GetInfo();

        public double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }

        public void SetName(string name)
        {
            Name = name;
        }

        protected string AddInfo() {
            return $"\nС окладом {BaseSalary}\nИ банком {BankService.Name()}\n";
        }
    }
}
