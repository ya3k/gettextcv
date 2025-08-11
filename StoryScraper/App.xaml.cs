using Microsoft.Extensions.DependencyInjection;
using StoryScraper.Services;
using StoryScraper.Services.Implementation;
using StoryScraper.Services.Interface;
using StoryScraper.ViewModels;
using StoryScraper.Views;
using System;
using System.Windows;

namespace StoryScraper
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;

        public App()
        {
            _serviceProvider = ConfigureServices();
        }

        private IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();
            services.AddSingleton<IStoryScraperService, StoryScraperService>();
            services.AddSingleton<IAudioRenamerService, AudioRenamerService>();
            services.AddSingleton<IChapterConcatenatorService, ChapterConcatenatorService>();

            services.AddSingleton<StoryScraperViewModel>();
            services.AddSingleton<AudioRenamerViewModel>();
            services.AddSingleton<ChapterConcatenatorViewModel>();
            services.AddSingleton<View1ViewModel>();
            services.AddSingleton<View2ViewModel>();
            services.AddSingleton<MainWindowViewModel>();
            services.AddTransient(typeof(TemplateViewModel<>));
            return services.BuildServiceProvider();
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var mainWindow = new MainWindow
            {
                DataContext = _serviceProvider.GetService<MainWindowViewModel>()
            };
            mainWindow.Show();
        }
    }
}