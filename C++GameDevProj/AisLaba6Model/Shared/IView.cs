using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Collections.Generic;

namespace Shared
{
    public interface IView
    {
        public int RenderChooseScene(List<string> listik);
        public T RenderInputScene<T>(string desc) where T : IParsable<T>;
        public void ShowInfo(string info);
        public void Init();
    }
}
