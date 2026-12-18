using Adaptive;
using AISLaba2._01;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter3
{
    public class ViewModelFirst : ViewModel
    {
        IMainLogic logic;
        IViewManager view;

        public ViewModelFirst(IMainLogic logica, IViewManager view) {
            logic = logica;
            this.view = view;
            _propertyChangedEvent += Subscribed;
        }

        public void BeginApp() {
            view.Instantiate();
            logic.StartGame(NotifyProperty);
        }

        private void Subscribed(int[] frame, Dictionary<string, Action> keys) { 
            view.HandleKeys(keys);
            view.DrawFrame(frame);
        }
    }
}
