using CommunityToolkit.Mvvm.ComponentModel;
using GOZA.Dock;
using System;
using System.Collections.Generic;
using System.Text;

namespace Crystal.Dock.ViewModels
{
    internal partial class ToolViewModel : DockViewModel
    {
        public  override string Id => "tool";

        public override string Header => "Tool";

        public override bool ReuseSurface => false;

        public override bool IsClosable => true;

        public override DockPosition DockPosition => DockPosition.Right;
        [ObservableProperty]
        private int _testValue=Random.Shared.Next(10000);
    }
}
