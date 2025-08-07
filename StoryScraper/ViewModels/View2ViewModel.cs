using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoryScraper.ViewModels
{
    public class View2ViewModel : TemplateViewModel<object>
    {
        public View2ViewModel() : base(new object())
        {
        }

        protected override void Execute()
        {
            StatusText = "View 2 executed.";
            UpdateLog($"View 2 executed at {System.DateTime.Now:HH:mm:ss dd/MM/yyyy}");
        }
    }
}
