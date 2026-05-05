using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Laba4
{
    internal class QHandler
    {
        public delegate void QDel();

        private static QDel? _qEvent;

        public static event QDel QEvent { 
            add
            {
                _qEvent = value;
            }
            
            remove
            {
                if (_qEvent == value) {
                    _qEvent = null;
                }

            }
        }

        public static void Invoke() { 
            _qEvent?.Invoke();
        }
    }
}
