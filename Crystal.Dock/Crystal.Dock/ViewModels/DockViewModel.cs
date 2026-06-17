using Avalonia.Controls;
using Crystal.Avalonia;
using GOZA.Dock;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Crystal.Dock.ViewModels
{
    internal static class Extensions
    {
        public static void AddDockView<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]View,
            [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] ViewModel>(this IServiceCollection services) 
            where View:Control where ViewModel:DockViewModel
        {
            services.AddMvvmSingleton<View,ViewModel>();
            services.AddSingleton<DockViewModel>(sp=>sp.GetRequiredService<ViewModel>());
        }
    }
    internal enum DockPosition
    {
        LeftBottom,
        LeftTop,
        Right
    }
    internal abstract class DockViewModel : ViewModelBase, IDockTabItem
    {
        public abstract string Id { get; }
        public abstract string Header { get; }
        public abstract bool ReuseSurface { get; }
        public abstract bool IsClosable { get; }
        public abstract DockPosition DockPosition { get; } 
    }
}
