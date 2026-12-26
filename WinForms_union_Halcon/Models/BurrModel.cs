using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinForms_union_Halcon.Models
{
    public class BurrModel
    {
        [Category("缺陷检测参数"), Description("宽度阈值，高于阈值则认为是缺陷")]
        public double Width_Thre { get; set; } = 10;
        [Category("缺陷检测参数"), Description("高度阈值，高于阈值则认为是缺陷")]
        public double Height_Thre { get; set; } = 10;
        [Category("缺陷检测参数"), Description("面积阈值，高于阈值则认为是缺陷")]
        public double Area_Thre { get; set; } = 100;
    }
}
