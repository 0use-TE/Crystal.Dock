using GOZA.Dock;
using System;
using System.Collections.Generic;
using System.Text;

namespace Crystal.Dock.ViewModels
{
    internal class OutputViewModel : DockViewModel
    {
        public override string Id => "output";

        public override string Header => "Output";

        public override bool ReuseSurface => false;

        public override bool IsClosable => true;
        public override DockPosition DockPosition => DockPosition.LeftBottom;
    }
}
