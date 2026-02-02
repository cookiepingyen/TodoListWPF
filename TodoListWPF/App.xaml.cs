using IOCServiceCollection;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Navigation;
using TodoListWPF.Presenter;
using TodoListWPF.ViewModels;
using static TodoListWPF.Contract.TodoContract;
using ServiceCollection = IOCServiceCollection.ServiceCollection;


namespace TodoListWPF
{
    /// <summary>
    /// App.xaml 的互動邏輯
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider provider = null;

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var collection = new ServiceCollection();

            collection.AddSingleton<Window, MainWindow>();
            collection.AddTransient<ITodoView, MainWindowContext>();
            collection.AddTransient<ITodoPresenter, TodoPresenter>();
            provider = collection.BuildServiceProvider();

            Window window = provider.GetService<Window>();
            window.Show();
        }

    }
}
