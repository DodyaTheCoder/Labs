using AisLaba6Model;
using Shared;

namespace Presenter
{
    public class Presek
    {
        private IView v;
        private MainLogic l;

        private readonly (string Name, Func<IBankService> Create)[] _banks =
        [
            ("Сбер", () => new Sber()),
            ("Газпром", () => new Gasprom())
        ];

        private readonly (string Name, Func<string, double, IBankService, Employee> Create)[] _roles = [
            ("Инженер",  (name, salary, bank) => new Engineer { Name = name, BaseSalary = salary, BankService = bank }),
            ("Менеджер", (name, salary, bank) => new Manager { Name = name, BaseSalary = salary, BankService = bank }),
            ("Учёный",   (name, salary, bank) => new Ucheniy { Name = name, BaseSalary = salary, BankService = bank })];

        private readonly (string Name, Func<Employee, Employee> Aply)[] _decorators;

        private readonly (string Name, Action act)[] _mainmenushit;

        public Presek(IView view, MainLogic logica) { 
            v = view;
            l = logica;

            _decorators = [
                ("Сертификат об инглише", emp => new EnglishGradeDecor
                (emp,v.RenderInputScene<string>("Введите название сертификата"),v.RenderInputScene<DateOnly>("Введите дату получения"))),
                ("Сертификат о научной работе", emp => new ScienceDegreeDecor
                (emp,v.RenderInputScene<string>("Введите информацию об области исследования"),v.RenderInputScene<string>("Введите название труда"),v.RenderInputScene<DateOnly>("Введите дату защиты")))];

            _mainmenushit = [
                ("добавить нового раба", () => l.AddEmployee(CreateEmployer())), 
                ("удалить раба", () => l.RemoveEmployee(ChooseEmployer())), 
                ("получить информацию о рабе", () => v.ShowInfo(ChooseEmployer().GetInfo())), 
                ("Перевести раба на другой банк", () => l.ChangeBank(ChooseEmployerID(), _banks[v.RenderChooseScene(_banks.Select(b => b.Name).ToList())].Create()))];

            v.Init();
        }

        public void StartApp() {
            while (true) { 
                int choice = v.RenderChooseScene(_mainmenushit.Select(a => a.Name).ToList());

                _mainmenushit[choice].act.Invoke();
            }
        }

        private Employee CreateEmployer()
        {
            int gi = v.RenderChooseScene(_roles.Select(r => r.Name).ToList());

            string name = v.RenderInputScene<string>("Впишите имя данного существа");
            double basesalary = v.RenderInputScene<double>("Впишите базовый оклад данной челяди");
            IBankService bank = _banks[v.RenderChooseScene(_banks.Select(b => b.Name).ToList())].Create();

            Employee tosend = _roles[gi].Create(name, basesalary, bank);

            bool ans = v.RenderInputScene<bool>("Вы хотите добавить сертификатик?(false|true)");
            while (ans)
            {
                tosend = _decorators[v.RenderChooseScene(_decorators.Select(d => d.Name).ToList())].Aply(tosend);

                ans = v.RenderInputScene<bool>("Вы хотите добавить ещё сертификатик?(false|true)");
            }

            return tosend;
        }

        private Employee ChooseEmployer()
        {
            List<Employee> emps = l._employees;
            if (emps.Count == 0) throw new Exception("Вы забыли добавить сотрудников");

            return emps[v.RenderChooseScene(emps.Select(e => e.Name).ToList())];
        }

        private int ChooseEmployerID()
        {
            List<Employee> emps = l._employees;

            return v.RenderChooseScene(emps.Select(e => e.Name).ToList());
        }
    }
}
