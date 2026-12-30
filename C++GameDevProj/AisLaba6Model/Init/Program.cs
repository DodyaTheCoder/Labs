using AisLaba6Model;
using Presenter;
using Shared;
using ViewConsole;
using ViewWinForms;

public static class Program
{
    public static int Main(string[] args)
    {
        MainLogic logica = new MainLogic();
        IView view;
        Console.Write("Введите номер вьюхи, которую хотите увидеть(консоль, винформы): ");
        string? ans = Console.ReadLine();

        if (ans == "консоль") { 
            view = new ConsoleView();
        } else if (ans == "винформы") {
            view = new WinFormsView();
        } else {
            throw new Exception("такой вьюхи нету");
        }

        Presek presenter = new Presek(view, logica);
        presenter.StartApp();

        return 0;
    }
}

