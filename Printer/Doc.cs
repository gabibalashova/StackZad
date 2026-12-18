using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Printer
{
    public class Doc
    {
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        private int page;
        public int Pages
        {
            get { return page; }
            set { page = value; }
        }

        public Doc(string name, int pages)
        {
            Name = name;
            Pages = pages;
        }
    }
}
