using AisLaba6Model;
using Shared;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace ViewModel
{
    public class ViewModel : IViewModel
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private readonly ObservableCollection<Employee> _employees;

        public ViewModel(MainLogic logica) {
            _employees = logica._employees;
        }

        public ObservableCollection<Employee> GetEmplyess() { 
            return _employees;
        }
    }
}
