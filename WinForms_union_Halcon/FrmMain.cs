using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconControl;
using HalconDotNet;
using ReaLTaiizor.Extension;
using ReaLTaiizor.Forms;
using WinForms_union_Halcon.Models;
using WinForms_union_Halcon.Helper;
using System.IO;
using System.Security.Cryptography.X509Certificates;

namespace WinForms_union_Halcon
{
    public partial class FrmMain : MaterialForm
    {
        public FrmMain()
        {
            InitializeComponent();

            // 1.完成鼠标上抬事件的绑定
            hWindow_Final_ShapeMatching.hWindowControl.MouseUp += HWindowControl_MouseUp;
            hWindow_Final_Grayscale.hWindowControl.MouseUp += HWindowControl_Ncc_MouseUp;

            if (!File.Exists(ShapeModelXmlPath))
            {
                propertyGrid_ShapeMatching.SelectedObject = new ShapeModel();
            }
            else
            {
                propertyGrid_ShapeMatching.SelectedObject = (ShapeModel)XmlSerializerHelper.ReadXML(ShapeModelXmlPath, typeof(ShapeModel));
            }
            if (!File.Exists(NccModelXmlPath))
            {
                propertyGrid_Grayscale.SelectedObject = new NccModel();
            }
            else
            {
                propertyGrid_Grayscale.SelectedObject = (NccModel)XmlSerializerHelper.ReadXML(NccModelXmlPath, typeof(NccModel));
            }
            if (!File.Exists(BurrModelXmlPath))
            {
                propertyGrid_BurrDetection.SelectedObject = new BurrModel();
            }
            else
            {
                propertyGrid_BurrDetection.SelectedObject = (BurrModel)XmlSerializerHelper.ReadXML(BurrModelXmlPath, typeof(BurrModel));
            }

            btn_SearchRegion.Enabled = false;
            btn_CreateModel.Enabled = false;
            btn_SaveModel.Enabled = false;
            btn_ModifyModel.Enabled = false;
            btn_MatchModel.Enabled = false;
            btn_SearchRegion_Ncc.Enabled = false;
            btn_CreateModel_Ncc.Enabled = false;
            btn_SaveModel_Ncc.Enabled = false;
            btn_MatchModel_Ncc.Enabled = false;
            btn_Eyes_Engine.Enabled = false;
            btn_Eyes_Func.Enabled = false;
            btn_BurrDetection_Engine.Enabled = false;
            btn_BurrDetection_Func.Enabled = false;

            // 二、设置halcon引擎初始化hdpl文件位置
            myEngine.SetProcedurePath(HalconFuncDir);
        }

        #region 运行时相对路径
        private static readonly string BaseDir = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string XmlDir = Path.Combine(BaseDir, "XML");
        private static readonly string HalconFuncDir = Path.Combine(BaseDir, "HalconFunc");
        private static readonly string ImageDir = Path.Combine(BaseDir, "image");
        private static readonly string ShapeModelXmlPath = Path.Combine(XmlDir, "ShapeModel.xml");
        private static readonly string NccModelXmlPath = Path.Combine(XmlDir, "NccModel.xml");
        private static readonly string BurrModelXmlPath = Path.Combine(XmlDir, "BurrModel.xml");
        private static readonly string ModelImagePath = Path.Combine(ImageDir, "ModelImage");
        private static readonly string ModelImageBmpPath = Path.Combine(ImageDir, "ModelImage.bmp");
        private static readonly string PaintRegionPath = Path.Combine(ImageDir, "paint_region_final.reg");
        private static readonly string NccModelImagePath = Path.Combine(ImageDir, "NccModelImage");
        #endregion

        #region 全局属性和字段的定义
        /// <summary>
        /// 确定模式：1：搜索区域的确定；2：模板区域的确定
        /// </summary>
        int Flag_Model = -1;

        /// <summary>
        /// 当前图像
        /// </summary>
        HObject CurrImage;

        /// <summary>
        /// 搜索绘制的区域
        /// </summary>
        List<ViewWindow.Model.ROI> SearchDrawRegion;

        /// <summary>
        /// 搜索区域
        /// </summary>
        HObject SearchRegion;

        /// <summary>
        /// 模板匹配绘制的区域
        /// </summary>
        List<ViewWindow.Model.ROI> ModelDrawRegion;

        /// <summary>
        /// 模板区域
        /// </summary>
        HObject ModelRegion;

        /// <summary>
        /// 擦除结束标志
        /// 擦除结束时，可能忘记右键结束而直接点击模板匹配
        /// </summary>
        bool modifyModelFlag = false;


        // 一、加载Halcon引擎
        public HDevEngine myEngine = new HDevEngine();
        #endregion


        /// <summary>
        /// 鼠标上抬事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void HWindowControl_MouseUp(object sender, MouseEventArgs e)
        {
            // 定义搜索区域的数据
            List<double> SearchData;

            // 定义选取框的索引
            int index = -1;

            // 获取选取框的数据和索引
            hWindow_Final_ShapeMatching.viewWindow.smallestActiveROI(out SearchData, out index);

            if (index >= 0)// 索引存在且为搜索模式
            {
                if (Flag_Model == 1)
                {
                    HOperatorSet.GenRectangle1(out SearchRegion, SearchData[0], SearchData[1], SearchData[2], SearchData[3]);

                    btn_CreateModel.Enabled = true;
                }
                else if (Flag_Model == 2)
                {
                    HOperatorSet.GenRectangle1(out ModelRegion, SearchData[0], SearchData[1], SearchData[2], SearchData[3]);

                    btn_SaveModel.Enabled = true;
                }
            }
        }

        private void btn_LoadImage_Click(object sender, EventArgs e)
        {
            btn_SearchRegion.Enabled = false;
            btn_CreateModel.Enabled = false;
            btn_SaveModel.Enabled = false;
            btn_ModifyModel.Enabled = false;
            btn_MatchModel.Enabled = false;

            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = openFileDialog.FileName;
                HOperatorSet.ReadImage(out CurrImage, fileName);
                // 显示图像
                hWindow_Final_ShapeMatching.HobjectToHimage(CurrImage);

                btn_SearchRegion.Enabled = true;
            }
        }

        private void btn_SearchRegion_Click(object sender, EventArgs e)
        {
            Flag_Model = 1;

            // 绘制搜索区域                                 默认区域坐标        搜索区域变量
            hWindow_Final_ShapeMatching.viewWindow.genRect1(100, 100, 200, 200, ref SearchDrawRegion);
        }


        private void btn_CreateModel_Click(object sender, EventArgs e)
        {
            Flag_Model = 2;

            // 绘制模板区域
            hWindow_Final_ShapeMatching.viewWindow.genRect1(100, 100, 200, 200, ref ModelDrawRegion);
        }

        private void btn_SaveModel_Click(object sender, EventArgs e)
        {
            // 1.获取模板图像
            HOperatorSet.ReduceDomain(CurrImage, ModelRegion, out HObject ModelImage);
            // 裁切
            HOperatorSet.CropDomain(ModelImage, out HObject ModelCropImage);

            hWindow_Final_ShapeMatching.HobjectToHimage(ModelCropImage);
            // 2.创建模板
            //HOperatorSet.CreateShapeModel(ModelCropImage, 0, -3.14, 6.28, "auto", "auto", "use_polarity", 30, "auto", out HTuple modelID);
            HOperatorSet.CreateShapeModel(ModelCropImage, // 输入图像
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).NumLevels_CreateModel,// 金字塔层数 Default:"auto"
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).AngleStart_CreateModel,// 开始角度 Default: -0.39
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).AngleExtent_CreateModel,// 旋转角度范围 Default:0.79
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).AngleStep_CreateModel,// Default: "auto"
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).Optimization_CreateModel,// 优化方式 Default: "auto"
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).Metric_CreateModel,// 匹配度量 "use_polarity"
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).Contrast_CreateModel,// 对比度 Default:"auto"
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).MinContrast_CreateModel,// 最小灰度值 Default:"auto"
                out HTuple ModelID);

            // 3.保存模板（图像）
            Directory.CreateDirectory(ImageDir);
            HOperatorSet.WriteImage(ModelCropImage, "bmp", 0, ModelImagePath);

            // 4.获取搜索区域的图像
            HOperatorSet.ReduceDomain(CurrImage, SearchRegion, out HObject SerachImage);

            // 5.模板匹配
            //HOperatorSet.FindShapeModel(SerachImage, ModelID, -3.14, 6.28, 0.5, 1, 0.5, "least_squares", 0, 0.5, out HTuple Row, out HTuple Column, out HTuple Angle, out HTuple Score);
            HOperatorSet.FindShapeModel(SerachImage, ModelID,
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).AngleStart_FindModel, // 开始角度
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).AngleExtent_FindModel, // 角度范围
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).MinScore_FindModel, // 最小得分
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).NumMatches_FindModel, // 匹配个数
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).MaxOverlap_FindModel, // 最大重叠
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).SubPixel_FindModel, // 是否亚像素
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).NumLevels_FindModel, // 金字塔层数
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).Greediness_FindModel, // 贪婪度
                out HTuple Row, out HTuple Column, out HTuple Angle, out HTuple Score);

            // 6.显示匹配结果
            hWindow_Final_ShapeMatching.HobjectToHimage(SerachImage);
            // 十字×
            HOperatorSet.GenCrossContourXld(out HObject cross, Row, Column, 60, 0);
            hWindow_Final_ShapeMatching.DispObj(cross);

            MessageBox.Show("模板保存成功！");

            btn_ModifyModel.Enabled = true;
            btn_MatchModel.Enabled = true;
        }


        private void btn_ModifyModel_Click(object sender, EventArgs e)
        {
            // 一、初始化参数
            // 1.获取模板图像
            HOperatorSet.ReduceDomain(CurrImage, ModelRegion, out HObject ModelImage);
            // 裁切
            HOperatorSet.CropDomain(ModelImage, out ModelImage);
            // 2.获取窗口的句柄
            HTuple hv_WindowHandle = hWindow_Final_ShapeMatching.getHWindowControl().HalconWindow;
            // 3.涂抹区域
            HObject paint_region = new HRegion();
            // 4.涂抹区域取反
            HObject paint_region_final = new HObject();
            // 5.开启绘制模式（不允许缩放、右键显示菜单栏）
            hWindow_Final_ShapeMatching.DrawModel = true;

            // 6.获取焦点
            //this.BeginInvoke((MethodInvoker)delegate
            //{
            //    hWindow_Final_ShapeMatching.Focus();
            //});

            // 7.鼠标状态（左键进行涂抹，右键结束涂抹）1：左键按下；2：中键按下；4：右键按下；0：没有按键按下
            HTuple hv_MouseState;
            // 8.鼠标的坐标（将橡皮擦移动到此坐标）
            HTuple x_Mouse = null, y_Mouse = null;
            // 9.橡皮擦（圆形。半径需小于x/y）
            HTuple x_Brush = ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).Size + 10, y_Brush = ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).Size + 10, r_Brush = ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).Size;
            // 10.仿射矩阵
            HTuple homMat2D;
            // 11.仿射变换之前的橡皮擦
            HObject brush_region = new HObject();
            // 11.仿射变换之后的橡皮擦
            HObject brush_region_affine = new HObject();
            // 12.模型的轮廓
            HObject modelXLD = null;
            // 13.仿射变换之后的模型轮廓
            HObject modelXLDAffineTrans = null;

            // 二、模板轮廓的获取
            HOperatorSet.CreateShapeModel(ModelImage, "auto", -3.14, 6.28, "auto", "auto", "use_polarity", 30, "auto", out HTuple ModelID);
            // 1.获取模板的轮廓
            HOperatorSet.GetShapeModelContours(out modelXLD, ModelID, 1);
            // 2.模板位置纠正
            HOperatorSet.GetImageSize(ModelImage, out HTuple width, out HTuple height);
            //仿射变换的生成
            HOperatorSet.VectorAngleToRigid(0, 0, 0, height / 2, width / 2, 0, out homMat2D);
            HOperatorSet.AffineTransContourXld(modelXLD, out modelXLDAffineTrans, homMat2D);

            // 三、制作橡皮擦
            try
            {
                HOperatorSet.GenCircle(out brush_region, y_Brush, x_Brush, r_Brush);

                // 初始化
                //1.显示
                hWindow_Final_ShapeMatching.HobjectToHimage(ModelImage);//图像
                HOperatorSet.SetColor(hv_WindowHandle, "blue");// 颜色
                //2.鼠标状态
                hv_MouseState = 0;
                //3.停止标志位初始化
                modifyModelFlag = false;

                // 四、开始涂抹
                while (hv_MouseState != 4 && modifyModelFlag == false)
                {//    未点击右键            未停止
                    // 防止循环结束后，所有积累的事件一次性爆发
                    System.Windows.Forms.Application.DoEvents();

                    // 鼠标位置
                    y_Mouse = -1;
                    x_Mouse = -1;

                    //获取鼠标位置和状态
                    try
                    {
                        HOperatorSet.GetMposition(hv_WindowHandle, out y_Mouse, out x_Mouse, out hv_MouseState);
                    }
                    catch (HalconDotNet.HOperatorException ex)
                    {
                        hv_MouseState = 0;
                        // 等待一下再继续，避免疯狂循环报错
                        System.Threading.Thread.Sleep(10);
                        continue; // 跳过本次循环的后续处理

                    }

                    //解决窗口绘制闪烁的问题
                    //HOperatorSet.SetSystem("flush_graphic", "false");

                    // 显示图像
                    HOperatorSet.DispObj(ModelImage, hv_WindowHandle);

                    // 显示模板的轮廓
                    HOperatorSet.DispObj(modelXLDAffineTrans, hv_WindowHandle);

                    // 如果区域已经涂抹过了，则直接进行显示
                    if (paint_region.IsInitialized())
                    {
                        HOperatorSet.DispObj(paint_region, hv_WindowHandle);
                    }

                    // 核心：绘制涂抹区域
                    if (y_Mouse >= 0 && x_Mouse >= 0)
                    {
                        // 仿射变换（橡皮擦移动到鼠标下面）
                        // 1.生成仿射变换矩阵
                        HOperatorSet.VectorAngleToRigid(y_Brush, x_Brush, 0, y_Mouse, x_Mouse, 0, out homMat2D);
                        // 2.进行仿射变换
                        HOperatorSet.AffineTransRegion(brush_region, out brush_region_affine, homMat2D, "nearest_neighbor");
                        // 3.显示仿射变换后的区域
                        HOperatorSet.DispObj(brush_region_affine, hv_WindowHandle);
                        // 4.解决绘制时窗口闪烁问题
                        //HOperatorSet.SetSystem("flush_graphic", "true");
                        // 5.提示：右键结束涂抹
                        ViewROI.HalconTool.set_display_font(hv_WindowHandle, 20, "mono", "true", "false");
                        ViewROI.HalconTool.disp_message(hv_WindowHandle, "右键结束涂抹", "window", 20, 20, "red", "false");
                        // 6.区域进行合并显示
                        if (hv_MouseState == 1)//左键按下，进行涂抹
                        {
                            if (paint_region.IsInitialized())//非第一次
                            {
                                HOperatorSet.Union2(paint_region, brush_region_affine, out paint_region);
                            }
                            else// 第一次涂抹
                            {
                                paint_region = brush_region_affine;
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
            finally
            {
                // 五、涂抹结束，显示和保存涂抹区域结果
                // 1.显示图像
                HOperatorSet.DispObj(ModelImage, hv_WindowHandle);
                // 2.显示涂抹区域
                hWindow_Final_ShapeMatching.DispObj(paint_region, "red");
                // 3.绘制模式关闭
                hWindow_Final_ShapeMatching.DrawModel = false;

                // 4.获取原图区域
                HOperatorSet.GetDomain(ModelImage, out HObject AllRegion);
                // 5.相减
                HOperatorSet.Difference(AllRegion, paint_region, out paint_region_final);

                // 6.保存模板区域
                Directory.CreateDirectory(ImageDir);
                HOperatorSet.WriteRegion(paint_region_final, PaintRegionPath);
            }
        }

        private void btn_MatchModel_Click(object sender, EventArgs e)
        {
            // 忘记右键结束掩膜时，直接点击“模板匹配”也可结束掩膜
            modifyModelFlag = true;

            // 1.读取模板图像
            HOperatorSet.ReadImage(out HObject ModelImage, ModelImageBmpPath);
            // 2.读取模板区域
            HOperatorSet.ReadRegion(out HObject paint_region_final, PaintRegionPath);
            // 3.获取模板图像
            HOperatorSet.ReduceDomain(ModelImage, paint_region_final, out HObject RealModelImage);
            // 4.创建模板
            //HOperatorSet.CreateShapeModel(ModelImage, "auto", -3.14, 6.28, "auto", "auto", "use_polarity", 30, "auto", out HTuple ModelID);
            HOperatorSet.CreateShapeModel(RealModelImage, // 输入图像
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).NumLevels_CreateModel,// 金字塔层数 Default:"auto"
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).AngleStart_CreateModel,// 开始角度 Default: -0.39
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).AngleExtent_CreateModel,// 旋转角度范围 Default:0.79
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).AngleStep_CreateModel,// Default: "auto"
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).Optimization_CreateModel,// 优化方式 Default: "auto"
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).Metric_CreateModel,// 匹配度量 "use_polarity"
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).Contrast_CreateModel,// 对比度 Default:"auto"
                ((ShapeModel)(propertyGrid_ShapeMatching.SelectedObject)).MinContrast_CreateModel,// 最小灰度值 Default:"auto"
                out HTuple ModelID);
            // 5.获取搜索区域的图像
            HOperatorSet.ReduceDomain(CurrImage, SearchRegion, out HObject imageReduced);
            // 6.模板匹配
            //HOperatorSet.FindShapeModel(imageReduced, ModelID, -3.14, 6.28, 0.5, 1, 0.5, "least_squares", 0, 0.5, out HTuple row, out HTuple column, out HTuple angle, out HTuple score);
            HOperatorSet.FindShapeModel(imageReduced, ModelID,
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).AngleStart_FindModel, // 开始角度
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).AngleExtent_FindModel, // 角度范围
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).MinScore_FindModel, // 最小得分
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).NumMatches_FindModel, // 匹配个数
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).MaxOverlap_FindModel, // 最大重叠
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).SubPixel_FindModel, // 是否亚像素
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).NumLevels_FindModel, // 金字塔层数
                ((ShapeModel)propertyGrid_ShapeMatching.SelectedObject).Greediness_FindModel, // 贪婪度
                out HTuple Row, out HTuple Column, out HTuple Angle, out HTuple Score);
            // 7.显示匹配结果
            // 7.1刷新当前显示控件
            hWindow_Final_ShapeMatching.HobjectToHimage(imageReduced);
            // 7.2获取模板形状
            HOperatorSet.GetShapeModelContours(out HObject modelXLD, ModelID, 1);
            //7.3 遍历所有匹配结果
            for (int i = 0; i < Row.Length; i++)// 如果匹配结果有多个，也可显示
            {
                // 7.3.1 获取当前匹配的参数
                double row = Row[i].D;
                double col = Column[i].D;
                double angle = Angle[i].D;

                // 7.3.2 获取仿射矩阵
                HOperatorSet.VectorAngleToRigid(0, 0, 0, row, col, angle, out HTuple homMat2D);

                // 7.3.3 进行仿射变换
                HOperatorSet.AffineTransContourXld(modelXLD, out HObject modelXLDAfter, homMat2D);

                // 7.3.4 显示轮廓
                hWindow_Final_ShapeMatching.DispObj(modelXLDAfter, "red");
            }
        }

        #region 灰度匹配
        private void HWindowControl_Ncc_MouseUp(object sender, MouseEventArgs e)
        {
            // 定义搜索区域的数据
            List<double> SearchData;

            // 定义选取框的索引
            int index = -1;

            // 获取选取框的数据和索引
            hWindow_Final_Grayscale.viewWindow.smallestActiveROI(out SearchData, out index);

            if (index >= 0)// 索引存在且为搜索模式
            {
                if (Flag_Model == 1)
                {
                    HOperatorSet.GenRectangle1(out SearchRegion, SearchData[0], SearchData[1], SearchData[2], SearchData[3]);
                }
                else if (Flag_Model == 2)
                {
                    HOperatorSet.GenRectangle1(out ModelRegion, SearchData[0], SearchData[1], SearchData[2], SearchData[3]);
                }
            }
        }

        private void btn_LoadImage_Ncc_Click(object sender, EventArgs e)
        {
            btn_SearchRegion_Ncc.Enabled = false;
            btn_CreateModel_Ncc.Enabled = false;
            btn_SaveModel_Ncc.Enabled = false;
            btn_MatchModel_Ncc.Enabled = false;

            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = openFileDialog.FileName;
                HOperatorSet.ReadImage(out CurrImage, fileName);
                // 显示图像
                hWindow_Final_Grayscale.HobjectToHimage(CurrImage);

                btn_SearchRegion_Ncc.Enabled = true;
            }
        }

        private void btn_SearchRegion_Ncc_Click(object sender, EventArgs e)
        {
            Flag_Model = 1;

            // 绘制搜索区域                                 默认区域坐标        搜索区域变量
            hWindow_Final_Grayscale.viewWindow.genRect1(100, 100, 200, 200, ref SearchDrawRegion);

            btn_CreateModel_Ncc.Enabled = true;
        }

        private void btn_CreateModel_Ncc_Click(object sender, EventArgs e)
        {
            Flag_Model = 2;

            // 绘制模板区域
            hWindow_Final_Grayscale.viewWindow.genRect1(100, 100, 200, 200, ref ModelDrawRegion);

            btn_SaveModel_Ncc.Enabled = true;
        }

        private void btn_SaveModel_Ncc_Click(object sender, EventArgs e)
        {


            // 1.获取模板图像
            HOperatorSet.ReduceDomain(CurrImage, ModelRegion, out HObject ModelImage);
            // 裁切
            HOperatorSet.CropDomain(ModelImage, out HObject ModelCropImage);

            hWindow_Final_Grayscale.HobjectToHimage(ModelCropImage);
            // 2.创建模板
            //HOperatorSet.CreateNccModel(ModelCropImage, 0, -3.14, 6.28, "auto", "use_polarity", out HTuple modelID);
            HOperatorSet.CreateNccModel(ModelCropImage, // 输入图像
                 ((NccModel)(propertyGrid_Grayscale.SelectedObject)).NumLevels_CreateModel,// 金字塔层数 Default:"auto"
                 ((NccModel)(propertyGrid_Grayscale.SelectedObject)).AngleStart_CreateModel,// 开始角度 Default: -0.39
                 ((NccModel)(propertyGrid_Grayscale.SelectedObject)).AngleExtent_CreateModel,// 旋转角度范围 Default:0.79
                 ((NccModel)(propertyGrid_Grayscale.SelectedObject)).AngleStep_CreateModel,// Default: "auto"
                 ((NccModel)(propertyGrid_Grayscale.SelectedObject)).Metric_CreateModel,// 匹配度量 "use_polarity"
                 out HTuple ModelID);

            // 3.保存模板（图像）
            Directory.CreateDirectory(ImageDir);
            HOperatorSet.WriteImage(ModelCropImage, "bmp", 0, NccModelImagePath);

            // 4.获取搜索区域的图像
            HOperatorSet.ReduceDomain(CurrImage, SearchRegion, out HObject SerachImage);

            // 5.模板匹配
            //HOperatorSet.FindNccModel(SerachImage, ModelID, -3.14, 6.28, 0.5, 1, 0.5, "true", 0, out HTuple Row, out HTuple Column, out HTuple Angle, out HTuple Score);
            HOperatorSet.FindNccModel(SerachImage, ModelID,
                 ((NccModel)propertyGrid_Grayscale.SelectedObject).AngleStart_FindModel, // 开始角度
                 ((NccModel)propertyGrid_Grayscale.SelectedObject).AngleExtent_FindModel, // 角度范围
                 ((NccModel)propertyGrid_Grayscale.SelectedObject).MinScore_FindModel, // 最小得分
                 ((NccModel)propertyGrid_Grayscale.SelectedObject).NumMatches_FindModel, // 匹配个数
                 ((NccModel)propertyGrid_Grayscale.SelectedObject).MaxOverlap_FindModel, // 最大重叠
                 ((NccModel)propertyGrid_Grayscale.SelectedObject).SubPixel_FindModel, // 是否亚像素
                 ((NccModel)propertyGrid_Grayscale.SelectedObject).NumLevels_FindModel, // 金字塔层数
                 out HTuple Row, out HTuple Column, out HTuple Angle, out HTuple Score);

            // 6.显示匹配结果
            hWindow_Final_Grayscale.HobjectToHimage(SerachImage);
            // 十字×
            HOperatorSet.GenCrossContourXld(out HObject cross, Row, Column, 60, 0);
            hWindow_Final_Grayscale.DispObj(cross);

            MessageBox.Show("模板保存成功！");

            btn_MatchModel_Ncc.Enabled = true;
        }

        private void btn_MatchModel_Ncc_Click(object sender, EventArgs e)
        {
            // 1.读取图像
            HOperatorSet.ReadImage(out HObject ModelCropImage, NccModelImagePath);

            // 2.创建模板
            //HOperatorSet.CreateNccModel(ModelCropImage, 0, -3.14, 6.28, "auto", "use_polarity", out HTuple modelID);
            HOperatorSet.CreateNccModel(ModelCropImage, // 输入图像
                ((NccModel)(propertyGrid_Grayscale.SelectedObject)).NumLevels_CreateModel,// 金字塔层数 Default:"auto"
                ((NccModel)(propertyGrid_Grayscale.SelectedObject)).AngleStart_CreateModel,// 开始角度 Default: -0.39
                ((NccModel)(propertyGrid_Grayscale.SelectedObject)).AngleExtent_CreateModel,// 旋转角度范围 Default:0.79
                ((NccModel)(propertyGrid_Grayscale.SelectedObject)).AngleStep_CreateModel,// Default: "auto"
                ((NccModel)(propertyGrid_Grayscale.SelectedObject)).Metric_CreateModel,// 匹配度量 "use_polarity"
                out HTuple ModelID);

            // 3.获取搜索区域的图像
            HOperatorSet.ReduceDomain(CurrImage, SearchRegion, out HObject SerachImage);

            // 4.模板匹配
            //HOperatorSet.FindNccModel(SerachImage, ModelID, -3.14, 6.28, 0.5, 1, 0.5, "true", 0, out HTuple Row, out HTuple Column, out HTuple Angle, out HTuple Score);
            HOperatorSet.FindNccModel(SerachImage, ModelID,
                ((NccModel)propertyGrid_Grayscale.SelectedObject).AngleStart_FindModel, // 开始角度
                ((NccModel)propertyGrid_Grayscale.SelectedObject).AngleExtent_FindModel, // 角度范围
                ((NccModel)propertyGrid_Grayscale.SelectedObject).MinScore_FindModel, // 最小得分
                ((NccModel)propertyGrid_Grayscale.SelectedObject).NumMatches_FindModel, // 匹配个数
                ((NccModel)propertyGrid_Grayscale.SelectedObject).MaxOverlap_FindModel, // 最大重叠
                ((NccModel)propertyGrid_Grayscale.SelectedObject).SubPixel_FindModel, // 是否亚像素
                ((NccModel)propertyGrid_Grayscale.SelectedObject).NumLevels_FindModel, // 金字塔层数
                out HTuple Row, out HTuple Column, out HTuple Angle, out HTuple Score);


            // 6.显示匹配结果
            hWindow_Final_Grayscale.HobjectToHimage(SerachImage);
            // 十字×
            HOperatorSet.GenCrossContourXld(out HObject cross, Row, Column, 60, 0);
            hWindow_Final_Grayscale.DispObj(cross, "green");
        }
        #endregion

        #region 保存参数
        private void btn_SaveShapeModelParam_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(XmlDir);
            XmlSerializerHelper.WriteXML((ShapeModel)propertyGrid_ShapeMatching.SelectedObject, ShapeModelXmlPath, typeof(ShapeModel));

            MessageBox.Show("保存成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private void btn_SaveNccModelParam_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(XmlDir);
            XmlSerializerHelper.WriteXML((NccModel)propertyGrid_Grayscale.SelectedObject, NccModelXmlPath, typeof(NccModel));

            MessageBox.Show("保存成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }
        #endregion

        #region 猴子眼睛提取
        private void btn_LoadImage_Defect_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = openFileDialog.FileName;
                HOperatorSet.ReadImage(out CurrImage, fileName);
                // 显示图像
                hWindow_Final_Defect.HobjectToHimage(CurrImage);

                btn_Eyes_Engine.Enabled = true;
                btn_Eyes_Func.Enabled = true;
            }
        }

        private void btn_Eyes_Engine_Click(object sender, EventArgs e)
        {
            // 三、调用方法
            HDevProcedure detectMonkeyEyes = new HDevProcedure("DetectMonkeyEyes");

            // 四、初始化程序调用变量
            HDevProcedureCall detectMonkeyEyes_Call = new HDevProcedureCall(detectMonkeyEyes);

            // 五、设置输入参数                             形参     实参
            detectMonkeyEyes_Call.SetInputIconicParamObject("Image", CurrImage);

            // 六、运行执行函数
            detectMonkeyEyes_Call.Execute();

            // 七、获取结果
            HTuple area = detectMonkeyEyes_Call.GetOutputCtrlParamTuple("Area");
            HObject eyeRegion = detectMonkeyEyes_Call.GetOutputIconicParamObject("RegionUnion");

            // 八、显示结果
            hWindow_Final_Defect.DispObj(eyeRegion);
        }

        public void DetectMonkeyEyes(HObject ho_Image, out HObject ho_RegionUnion, out HTuple hv_Area)
        {



            // Local iconic variables 

            HObject ho_Region, ho_RegionFillUp, ho_ConnectedRegions;
            HObject ho_SelectedRegions, ho_RegionErosion, ho_RegionDilation;

            // Local control variables 

            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
            HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
            HOperatorSet.GenEmptyObj(out ho_RegionErosion);
            HOperatorSet.GenEmptyObj(out ho_RegionDilation);
            hv_Area = new HTuple();
            //阈值分割
            ho_Region.Dispose();
            HOperatorSet.Threshold(ho_Image, out ho_Region, 130, 255);

            //填充
            ho_RegionFillUp.Dispose();
            HOperatorSet.FillUp(ho_Region, out ho_RegionFillUp);

            //打散不连通的区域
            ho_ConnectedRegions.Dispose();
            HOperatorSet.Connection(ho_RegionFillUp, out ho_ConnectedRegions);

            //筛选
            ho_SelectedRegions.Dispose();
            HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "area",
                "and", 800, 1000);

            //腐蚀
            ho_RegionErosion.Dispose();
            HOperatorSet.ErosionCircle(ho_SelectedRegions, out ho_RegionErosion, 3.5);
            //膨胀
            ho_RegionDilation.Dispose();
            HOperatorSet.DilationCircle(ho_RegionErosion, out ho_RegionDilation, 3.5);

            //合并
            ho_RegionUnion.Dispose();
            HOperatorSet.Union1(ho_RegionDilation, out ho_RegionUnion);

            //获取区域中心点和面积
            hv_Area.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
            HOperatorSet.AreaCenter(ho_RegionUnion, out hv_Area, out hv_Row, out hv_Column);
            ho_Region.Dispose();
            ho_RegionFillUp.Dispose();
            ho_ConnectedRegions.Dispose();
            ho_SelectedRegions.Dispose();
            ho_RegionErosion.Dispose();
            ho_RegionDilation.Dispose();

            hv_Row.Dispose();
            hv_Column.Dispose();

            return;
            ho_Region.Dispose();
            ho_RegionFillUp.Dispose();
            ho_ConnectedRegions.Dispose();
            ho_SelectedRegions.Dispose();
            ho_RegionErosion.Dispose();
            ho_RegionDilation.Dispose();

            hv_Row.Dispose();
            hv_Column.Dispose();

            return;
        }

        private void btn_Eyes_Func_Click(object sender, EventArgs e)
        {
            DetectMonkeyEyes(CurrImage, out HObject region, out HTuple area);

            hWindow_Final_Defect.DispObj(region);
        }
        #endregion

        #region 毛刺检测
        private void btn_LoadImage_Burr_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = fileDialog.FileName;
                HOperatorSet.ReadImage(out CurrImage, fileName);
                hWindow_Final_BurrDetection.HobjectToHimage(CurrImage);

                btn_BurrDetection_Engine.Enabled = true;
                btn_BurrDetection_Func.Enabled = true;
            }
        }

        private void btn_SaveBurrDetectionParam_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(XmlDir);
            XmlSerializerHelper.WriteXML((BurrModel)propertyGrid_BurrDetection.SelectedObject, BurrModelXmlPath, typeof(BurrModel));
            MessageBox.Show("保存成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private void btn_BurrDetection_Engine_Click(object sender, EventArgs e)
        {
            // 三、调用方法
            HDevProcedure burrDetection = new HDevProcedure("BurrDetection");

            // 四、初始化程序调用变量
            HDevProcedureCall burrDetection_Call = new HDevProcedureCall(burrDetection);

            // 五、设置输入参数
            burrDetection_Call.SetInputIconicParamObject("Image", CurrImage);

            // 六、运行执行函数
            burrDetection_Call.Execute();

            HObject regionOpening = burrDetection_Call.GetOutputIconicParamObject("RegionOpening1");
            HTuple width = burrDetection_Call.GetOutputCtrlParamTuple("Width");
            HTuple height = burrDetection_Call.GetOutputCtrlParamTuple("Height");
            HTuple area = burrDetection_Call.GetOutputCtrlParamTuple("Area");

            double widthThre = ((BurrModel)(propertyGrid_BurrDetection.SelectedObject)).Width_Thre;
            double heightThre = ((BurrModel)(propertyGrid_BurrDetection.SelectedObject)).Height_Thre;
            double areaThre = ((BurrModel)(propertyGrid_BurrDetection.SelectedObject)).Area_Thre;

            if (width.D > widthThre || height.D > heightThre || area.D > areaThre)
            {
                hWindow_Final_BurrDetection.DispObj(regionOpening);
            }
        }

        private void btn_BurrDetection_Func_Click(object sender, EventArgs e)
        {

        }
        #endregion
    }
}
