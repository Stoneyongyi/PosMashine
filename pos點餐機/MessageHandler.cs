using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pos點餐機
{
    internal class MessageHandler
    {
        public static event EventHandler<FlowLayoutPanel> OnReceivedDetailPanel;

        public static void NotifyDetailPanel(FlowLayoutPanel flowLayoutPanel)
        {
            OnReceivedDetailPanel?.Invoke(null, flowLayoutPanel);
        }
    }
}
