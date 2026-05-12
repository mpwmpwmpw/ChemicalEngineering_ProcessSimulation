
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastAutomationFrame.Diagram.FAttribute
{
    [AttributeUsage(AttributeTargets.Class)]
    public class ToolShapeAttribute : Attribute
    {
        public string DisPlayText { get; set; }
    }
}
