using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Laba4
{
    internal class EnterHandler
    {
        public delegate void EnterDel();

        private static EnterDel? _enterEvent;

        public static event EnterDel EnterEvent { 
            add
            {
                _enterEvent = value;
            }
            
            remove
            {
                if (_enterEvent == value) {
                    _enterEvent = null;
                }

            }
        }

        public static void Invoke() { 
            _enterEvent?.Invoke();
        }
    }
}
