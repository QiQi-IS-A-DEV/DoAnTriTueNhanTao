using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnTriTueNhanTao
{
        // tính năng DoubleBuffered để giảm nhấp nháy khi vẽ
        public class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel()
            {
                this.DoubleBuffered = true;
                this.ResizeRedraw = true; // đảm bảo vẽ lại khi resize
            }
        }
}
