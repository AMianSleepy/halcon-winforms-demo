using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinForms_union_Halcon.Models
{
    public class NccModel
    {
        /// <summary>
        ///  创建模板参数
        /// </summary>
        [Category("创建模板参数"), Description("金字塔层数*[定义数组][开始层和结束层][可以达到多层金字塔搜索]")]
        public int NumLevels_CreateModel { get; set; } = 5;
        [Category("创建模板参数"), Description("开始角度")]
        public double AngleStart_CreateModel { get; set; } = 0;
        [Category("创建模板参数"), Description("角度范围")]
        public double AngleExtent_CreateModel { get; set; } = 360;
        [Category("创建模板参数"), Description("角度步长,设定值越小，程序耗时越长")]
        public string AngleStep_CreateModel { get; set; } = "auto";
        [Category("创建模板参数"), Description("策略:黑白对比度一致:使用极性use_polarity\r\n        //黑白对比度不一致:忽略极性ignore_global_polarity\r\n        //黑白对比局部不一致:忽略局部极性ignore_local_polarity")]
        public string Metric_CreateModel { get; set; } = "use_polarity";



        /// <summary>
        /// 模板匹配参数
        /// </summary>
        [Category("模板匹配参数"), Description("开始角度")]
        public double AngleStart_FindModel { get; set; } = 0;
        [Category("模板匹配参数"), Description("角度范围")]
        public double AngleExtent_FindModel { get; set; } = 360;
        [Category("模板匹配参数"), Description("最小得分")]
        public double MinScore_FindModel { get; set; } = 0.5;
        [Category("模板匹配参数"), Description("匹配个数")]
        public int NumMatches_FindModel { get; set; } = 1;
        [Category("模板匹配参数"), Description("最大重叠")]
        public double MaxOverlap_FindModel { get; set; } = 0.5;
        [Category("模板匹配参数"), Description("是否亚像素")]
        public string SubPixel_FindModel { get; set; } = "true";
        [Category("模板匹配参数"), Description("金字塔层数")]
        public int NumLevels_FindModel { get; set; } = 0;
    }
}
