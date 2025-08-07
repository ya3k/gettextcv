using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoryScraper.ViewModels
{
    public class View1ViewModel : TemplateViewModel<object>
    {
        public View1ViewModel() : base(new object())
        {
        }

        protected override void Execute()
        {
            StatusText = "View 1 executed.";
            UpdateLog($"View 1 executed at {System.DateTime.Now:HH:mm:ss dd/MM/yyyy}");
        }
    }
}
