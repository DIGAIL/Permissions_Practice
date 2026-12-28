using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Permission_Practice
{
    internal class Screen
    {
        public int ScreenID { get; set; }
        public string ScreenName { get; set; }
        public Screen _Screen { get; set; }
        public Screen()
        {
            _Screen = new Screen();
        }
        public Screen(Screen screen=null)
        {
            _Screen = screen;
        }


    }
}
