using CommunityToolkit.Mvvm.ComponentModel;
using GOZA.Dock;
using System;
using System.Collections.Generic;
using System.Text;

namespace Crystal.Dock.ViewModels
{
    internal partial class DocViewModel : ViewModelBase, IDockTabItem
    {
        public string Id => "doc";

        public string Header => "Doc";

        public bool ReuseSurface => false;

        public bool IsClosable => true;
        [ObservableProperty]
        private string _content="";
    }
}
