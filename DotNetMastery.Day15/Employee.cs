using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace DotNetMastery.Day15
{
    public abstract class Employee
    {
        public string Name { get; set; }
        public abstract void ShowRole();
    }
}
