using Avalonia;
using Avalonia.Markup.Xaml;
using Crystal.Avalonia;
using Crystal.Dock.ViewModels;
using Crystal.Dock.Views;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Crystal.Dock
{
    public partial class App : CrystalApplication
    {
        public override void Initialize() => AvaloniaXamlLoader.Load(this);

        public override void RegisterServices(IServiceCollection services)
        {
            services.AddMvvmSingleton<MainView, MainViewModel>();
            services.AddDockView<ToolView, ToolViewModel>();
            services.AddDockView<OutputView, OutputViewModel>();
        }

        public override void CreateShell(IServiceProvider serviceProvider)
        {
            CreateShell<MainWindow, MainView>();
        }
    }
}
