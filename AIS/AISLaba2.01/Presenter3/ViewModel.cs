using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter3
{
    internal abstract class ViewModel
    {
        protected event Action<int[], Dictionary<string, Action>> _propertyChangedEvent;

        public void NotifyProperty(int[] property, Dictionary<string, Action> keys) { 
            _propertyChangedEvent?.Invoke(property, keys);
        }
    }
}
