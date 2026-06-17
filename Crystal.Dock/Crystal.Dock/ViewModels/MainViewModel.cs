using Avalonia.Input;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GOZA.Dock;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Crystal.Dock.ViewModels
{
    internal partial class MainViewModel : ViewModelBase
    {
        public ObservableCollection<IDockTabItem> LeftTopItems { get; } = new ObservableCollection<IDockTabItem>();
        public ObservableCollection<IDockTabItem> LeftDownItems { get; } = new ObservableCollection<IDockTabItem>();
        public ObservableCollection<IDockTabItem> RightItems { get; } = new ObservableCollection<IDockTabItem>();
        [ObservableProperty]
        private IDockTabItem ? _leftBottomSelectedItem;
        [ObservableProperty]
        private IDockTabItem? _rightSelectedItem;
        [ObservableProperty]
        private IDockTabItem? _leftTopSelectedItem;
        public IEnumerable<IDockTabItem> Items =>LeftTopItems.Concat(LeftDownItems).Concat(RightItems);
        private readonly IServiceProvider _serviceProvider;
        public MainViewModel(IEnumerable<DockViewModel> dockItems,IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            foreach(var item in dockItems)
            {
                switch (item.DockPosition)
                {
                    case DockPosition.LeftBottom:
                        LeftDownItems.Add(item);
                        break;
                    case DockPosition.LeftTop:
                        LeftTopItems.Add(item);
                        break;
                    case DockPosition.Right:
                        RightItems.Add(item);
                        break;
                }
            }

            LeftTopItems.Add(new DocViewModel());
            LeftTopItems.Add(new DocViewModel());
        }
        [RelayCommand]
        public void OpenToolView()
        {
            var toolViewModel= _serviceProvider.GetService<ToolViewModel>();
            if(toolViewModel != null)
                Focus(toolViewModel);
        }
        [RelayCommand]
        public void SwitchTheme()
        {
            if(App.Current!=null)
                if(App.Current.ActualThemeVariant== ThemeVariant.Dark)
                    App.Current.RequestedThemeVariant = ThemeVariant.Light;
                else
                    App.Current.RequestedThemeVariant = ThemeVariant.Dark;
        }
        [RelayCommand]
        public void OpenOutputView()
        {
            var outputViewModel = _serviceProvider.GetService<OutputViewModel>();
            if (outputViewModel != null)
                Focus(outputViewModel);
        }
        private void Focus(DockViewModel item)
        {
            if (item == null)
                return;

            if (!Items.Contains(item))
            {
                switch (item.DockPosition)
                {
                    case DockPosition.LeftBottom:
                        LeftDownItems.Add(item);
                        break;

                    case DockPosition.LeftTop:
                        LeftTopItems.Add(item);
                        break;

                    case DockPosition.Right:
                        RightItems.Add(item);
                        break;
                }
            }
            if (LeftTopItems.Contains(item))
                LeftTopSelectedItem = item;
            else if (RightItems.Contains(item))
                RightSelectedItem = item;
            else if (LeftDownItems.Contains(item))
                LeftBottomSelectedItem = item;
        }

        [RelayCommand]
        public void AddDoc()
        {
            LeftTopItems.Add(new DocViewModel());
        }
    }
}
