namespace StoryScraper.Models
{
    public class NavigationItem
    {
        public string Title { get; set; }
        public object ViewModel { get; set; }

        public NavigationItem(string title, object viewModel)
        {
            Title = title;
            ViewModel = viewModel;
        }
    }
}
