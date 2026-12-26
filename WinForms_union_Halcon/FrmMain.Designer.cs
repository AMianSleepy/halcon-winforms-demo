namespace WinForms_union_Halcon
{
    partial class FrmMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.materialTabControl = new ReaLTaiizor.Controls.MaterialTabControl();
            this.tabPage_ShapeMatching = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel_ShapeMatching = new System.Windows.Forms.TableLayoutPanel();
            this.hWindow_Final_ShapeMatching = new HalconControl.HWindow_Final();
            this.propertyGrid_ShapeMatching = new System.Windows.Forms.PropertyGrid();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_SaveShapeModelParam = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_MatchModel = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_ModifyModel = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_SaveModel = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_CreateModel = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_SearchRegion = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_LoadImage = new ReaLTaiizor.Controls.MaterialButton();
            this.tabPage_Grayscale = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.hWindow_Final_Grayscale = new HalconControl.HWindow_Final();
            this.propertyGrid_Grayscale = new System.Windows.Forms.PropertyGrid();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_SaveNccModelParam = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_MatchModel_Ncc = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_SaveModel_Ncc = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_CreateModel_Ncc = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_SearchRegion_Ncc = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_LoadImage_Ncc = new ReaLTaiizor.Controls.MaterialButton();
            this.tabPage_DetectMonkeyEyes = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.hWindow_Final_Defect = new HalconControl.HWindow_Final();
            this.propertyGrid_DetectMonkeyEyes = new System.Windows.Forms.PropertyGrid();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_Eyes_Func = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_Eyes_Engine = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_LoadImage_Defect = new ReaLTaiizor.Controls.MaterialButton();
            this.tabPage_BurrDetection = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.hWindow_Final_BurrDetection = new HalconControl.HWindow_Final();
            this.propertyGrid_BurrDetection = new System.Windows.Forms.PropertyGrid();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_BurrDetection_Func = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_SaveBurrDetectionParam = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_BurrDetection_Engine = new ReaLTaiizor.Controls.MaterialButton();
            this.btn_LoadImage_Burr = new ReaLTaiizor.Controls.MaterialButton();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.materialTabControl.SuspendLayout();
            this.tabPage_ShapeMatching.SuspendLayout();
            this.tableLayoutPanel_ShapeMatching.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tabPage_Grayscale.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tabPage_DetectMonkeyEyes.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tabPage_BurrDetection.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.SuspendLayout();
            // 
            // materialTabControl
            // 
            this.materialTabControl.Controls.Add(this.tabPage_ShapeMatching);
            this.materialTabControl.Controls.Add(this.tabPage_Grayscale);
            this.materialTabControl.Controls.Add(this.tabPage_DetectMonkeyEyes);
            this.materialTabControl.Controls.Add(this.tabPage_BurrDetection);
            this.materialTabControl.Depth = 0;
            this.materialTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialTabControl.ImageList = this.imageList1;
            this.materialTabControl.Location = new System.Drawing.Point(3, 64);
            this.materialTabControl.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.materialTabControl.Multiline = true;
            this.materialTabControl.Name = "materialTabControl";
            this.materialTabControl.SelectedIndex = 0;
            this.materialTabControl.Size = new System.Drawing.Size(1994, 1058);
            this.materialTabControl.TabIndex = 0;
            // 
            // tabPage_ShapeMatching
            // 
            this.tabPage_ShapeMatching.Controls.Add(this.tableLayoutPanel_ShapeMatching);
            this.tabPage_ShapeMatching.ImageKey = "形状匹配.png";
            this.tabPage_ShapeMatching.Location = new System.Drawing.Point(4, 39);
            this.tabPage_ShapeMatching.Name = "tabPage_ShapeMatching";
            this.tabPage_ShapeMatching.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_ShapeMatching.Size = new System.Drawing.Size(1986, 1015);
            this.tabPage_ShapeMatching.TabIndex = 0;
            this.tabPage_ShapeMatching.Text = "形状匹配";
            this.tabPage_ShapeMatching.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel_ShapeMatching
            // 
            this.tableLayoutPanel_ShapeMatching.ColumnCount = 3;
            this.tableLayoutPanel_ShapeMatching.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel_ShapeMatching.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableLayoutPanel_ShapeMatching.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel_ShapeMatching.Controls.Add(this.hWindow_Final_ShapeMatching, 1, 0);
            this.tableLayoutPanel_ShapeMatching.Controls.Add(this.propertyGrid_ShapeMatching, 0, 0);
            this.tableLayoutPanel_ShapeMatching.Controls.Add(this.tableLayoutPanel3, 2, 0);
            this.tableLayoutPanel_ShapeMatching.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_ShapeMatching.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel_ShapeMatching.Name = "tableLayoutPanel_ShapeMatching";
            this.tableLayoutPanel_ShapeMatching.RowCount = 1;
            this.tableLayoutPanel_ShapeMatching.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_ShapeMatching.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1009F));
            this.tableLayoutPanel_ShapeMatching.Size = new System.Drawing.Size(1980, 1009);
            this.tableLayoutPanel_ShapeMatching.TabIndex = 1;
            // 
            // hWindow_Final_ShapeMatching
            // 
            this.hWindow_Final_ShapeMatching.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final_ShapeMatching.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final_ShapeMatching.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final_ShapeMatching.DrawModel = false;
            this.hWindow_Final_ShapeMatching.Image = null;
            this.hWindow_Final_ShapeMatching.Location = new System.Drawing.Point(400, 4);
            this.hWindow_Final_ShapeMatching.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hWindow_Final_ShapeMatching.Name = "hWindow_Final_ShapeMatching";
            this.hWindow_Final_ShapeMatching.Size = new System.Drawing.Size(1279, 1001);
            this.hWindow_Final_ShapeMatching.TabIndex = 0;
            // 
            // propertyGrid_ShapeMatching
            // 
            this.propertyGrid_ShapeMatching.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid_ShapeMatching.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.propertyGrid_ShapeMatching.Location = new System.Drawing.Point(3, 3);
            this.propertyGrid_ShapeMatching.Name = "propertyGrid_ShapeMatching";
            this.propertyGrid_ShapeMatching.Size = new System.Drawing.Size(390, 1003);
            this.propertyGrid_ShapeMatching.TabIndex = 1;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Controls.Add(this.btn_SaveShapeModelParam, 0, 9);
            this.tableLayoutPanel3.Controls.Add(this.btn_MatchModel, 0, 5);
            this.tableLayoutPanel3.Controls.Add(this.btn_ModifyModel, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.btn_SaveModel, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.btn_CreateModel, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.btn_SearchRegion, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.btn_LoadImage, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(1686, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 10;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(291, 1003);
            this.tableLayoutPanel3.TabIndex = 2;
            // 
            // btn_SaveShapeModelParam
            // 
            this.btn_SaveShapeModelParam.AutoSize = false;
            this.btn_SaveShapeModelParam.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_SaveShapeModelParam.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_SaveShapeModelParam.Depth = 0;
            this.btn_SaveShapeModelParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_SaveShapeModelParam.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_SaveShapeModelParam.HighEmphasis = true;
            this.btn_SaveShapeModelParam.Icon = null;
            this.btn_SaveShapeModelParam.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_SaveShapeModelParam.Location = new System.Drawing.Point(4, 906);
            this.btn_SaveShapeModelParam.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_SaveShapeModelParam.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_SaveShapeModelParam.Name = "btn_SaveShapeModelParam";
            this.btn_SaveShapeModelParam.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_SaveShapeModelParam.Size = new System.Drawing.Size(283, 91);
            this.btn_SaveShapeModelParam.TabIndex = 6;
            this.btn_SaveShapeModelParam.Text = "保存参数";
            this.btn_SaveShapeModelParam.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_SaveShapeModelParam.UseAccentColor = false;
            this.btn_SaveShapeModelParam.UseVisualStyleBackColor = true;
            this.btn_SaveShapeModelParam.Click += new System.EventHandler(this.btn_SaveShapeModelParam_Click);
            // 
            // btn_MatchModel
            // 
            this.btn_MatchModel.AutoSize = false;
            this.btn_MatchModel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_MatchModel.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_MatchModel.Depth = 0;
            this.btn_MatchModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_MatchModel.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_MatchModel.HighEmphasis = true;
            this.btn_MatchModel.Icon = null;
            this.btn_MatchModel.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_MatchModel.Location = new System.Drawing.Point(4, 506);
            this.btn_MatchModel.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_MatchModel.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_MatchModel.Name = "btn_MatchModel";
            this.btn_MatchModel.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_MatchModel.Size = new System.Drawing.Size(283, 88);
            this.btn_MatchModel.TabIndex = 5;
            this.btn_MatchModel.Text = "模板匹配";
            this.btn_MatchModel.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_MatchModel.UseAccentColor = false;
            this.btn_MatchModel.UseVisualStyleBackColor = true;
            this.btn_MatchModel.Click += new System.EventHandler(this.btn_MatchModel_Click);
            // 
            // btn_ModifyModel
            // 
            this.btn_ModifyModel.AutoSize = false;
            this.btn_ModifyModel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_ModifyModel.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_ModifyModel.Depth = 0;
            this.btn_ModifyModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_ModifyModel.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_ModifyModel.HighEmphasis = true;
            this.btn_ModifyModel.Icon = null;
            this.btn_ModifyModel.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_ModifyModel.Location = new System.Drawing.Point(4, 406);
            this.btn_ModifyModel.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_ModifyModel.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_ModifyModel.Name = "btn_ModifyModel";
            this.btn_ModifyModel.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_ModifyModel.Size = new System.Drawing.Size(283, 88);
            this.btn_ModifyModel.TabIndex = 4;
            this.btn_ModifyModel.Text = "修改模板（掩膜）";
            this.btn_ModifyModel.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_ModifyModel.UseAccentColor = false;
            this.btn_ModifyModel.UseVisualStyleBackColor = true;
            this.btn_ModifyModel.Click += new System.EventHandler(this.btn_ModifyModel_Click);
            // 
            // btn_SaveModel
            // 
            this.btn_SaveModel.AutoSize = false;
            this.btn_SaveModel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_SaveModel.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_SaveModel.Depth = 0;
            this.btn_SaveModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_SaveModel.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_SaveModel.HighEmphasis = true;
            this.btn_SaveModel.Icon = null;
            this.btn_SaveModel.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_SaveModel.Location = new System.Drawing.Point(4, 306);
            this.btn_SaveModel.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_SaveModel.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_SaveModel.Name = "btn_SaveModel";
            this.btn_SaveModel.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_SaveModel.Size = new System.Drawing.Size(283, 88);
            this.btn_SaveModel.TabIndex = 3;
            this.btn_SaveModel.Text = "保存模板";
            this.btn_SaveModel.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_SaveModel.UseAccentColor = false;
            this.btn_SaveModel.UseVisualStyleBackColor = true;
            this.btn_SaveModel.Click += new System.EventHandler(this.btn_SaveModel_Click);
            // 
            // btn_CreateModel
            // 
            this.btn_CreateModel.AutoSize = false;
            this.btn_CreateModel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_CreateModel.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_CreateModel.Depth = 0;
            this.btn_CreateModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_CreateModel.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_CreateModel.HighEmphasis = true;
            this.btn_CreateModel.Icon = null;
            this.btn_CreateModel.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_CreateModel.Location = new System.Drawing.Point(4, 206);
            this.btn_CreateModel.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_CreateModel.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_CreateModel.Name = "btn_CreateModel";
            this.btn_CreateModel.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_CreateModel.Size = new System.Drawing.Size(283, 88);
            this.btn_CreateModel.TabIndex = 2;
            this.btn_CreateModel.Text = "绘制模板";
            this.btn_CreateModel.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_CreateModel.UseAccentColor = false;
            this.btn_CreateModel.UseVisualStyleBackColor = true;
            this.btn_CreateModel.Click += new System.EventHandler(this.btn_CreateModel_Click);
            // 
            // btn_SearchRegion
            // 
            this.btn_SearchRegion.AutoSize = false;
            this.btn_SearchRegion.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_SearchRegion.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_SearchRegion.Depth = 0;
            this.btn_SearchRegion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_SearchRegion.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_SearchRegion.HighEmphasis = true;
            this.btn_SearchRegion.Icon = null;
            this.btn_SearchRegion.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_SearchRegion.Location = new System.Drawing.Point(4, 106);
            this.btn_SearchRegion.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_SearchRegion.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_SearchRegion.Name = "btn_SearchRegion";
            this.btn_SearchRegion.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_SearchRegion.Size = new System.Drawing.Size(283, 88);
            this.btn_SearchRegion.TabIndex = 1;
            this.btn_SearchRegion.Text = "搜索区域（裁切）";
            this.btn_SearchRegion.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_SearchRegion.UseAccentColor = false;
            this.btn_SearchRegion.UseVisualStyleBackColor = true;
            this.btn_SearchRegion.Click += new System.EventHandler(this.btn_SearchRegion_Click);
            // 
            // btn_LoadImage
            // 
            this.btn_LoadImage.AutoSize = false;
            this.btn_LoadImage.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_LoadImage.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_LoadImage.Depth = 0;
            this.btn_LoadImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_LoadImage.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_LoadImage.HighEmphasis = true;
            this.btn_LoadImage.Icon = null;
            this.btn_LoadImage.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_LoadImage.Location = new System.Drawing.Point(4, 6);
            this.btn_LoadImage.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_LoadImage.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_LoadImage.Name = "btn_LoadImage";
            this.btn_LoadImage.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_LoadImage.Size = new System.Drawing.Size(283, 88);
            this.btn_LoadImage.TabIndex = 0;
            this.btn_LoadImage.Text = "加载图像";
            this.btn_LoadImage.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_LoadImage.UseAccentColor = false;
            this.btn_LoadImage.UseVisualStyleBackColor = true;
            this.btn_LoadImage.Click += new System.EventHandler(this.btn_LoadImage_Click);
            // 
            // tabPage_Grayscale
            // 
            this.tabPage_Grayscale.Controls.Add(this.tableLayoutPanel1);
            this.tabPage_Grayscale.ImageKey = "灰度匹配.png";
            this.tabPage_Grayscale.Location = new System.Drawing.Point(4, 39);
            this.tabPage_Grayscale.Name = "tabPage_Grayscale";
            this.tabPage_Grayscale.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Grayscale.Size = new System.Drawing.Size(1986, 1015);
            this.tabPage_Grayscale.TabIndex = 1;
            this.tabPage_Grayscale.Text = "灰度匹配";
            this.tabPage_Grayscale.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel1.Controls.Add(this.hWindow_Final_Grayscale, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.propertyGrid_Grayscale, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 2, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1009F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1980, 1009);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // hWindow_Final_Grayscale
            // 
            this.hWindow_Final_Grayscale.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final_Grayscale.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final_Grayscale.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final_Grayscale.DrawModel = false;
            this.hWindow_Final_Grayscale.Image = null;
            this.hWindow_Final_Grayscale.Location = new System.Drawing.Point(400, 4);
            this.hWindow_Final_Grayscale.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hWindow_Final_Grayscale.Name = "hWindow_Final_Grayscale";
            this.hWindow_Final_Grayscale.Size = new System.Drawing.Size(1279, 1001);
            this.hWindow_Final_Grayscale.TabIndex = 0;
            // 
            // propertyGrid_Grayscale
            // 
            this.propertyGrid_Grayscale.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid_Grayscale.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.propertyGrid_Grayscale.Location = new System.Drawing.Point(3, 3);
            this.propertyGrid_Grayscale.Name = "propertyGrid_Grayscale";
            this.propertyGrid_Grayscale.Size = new System.Drawing.Size(390, 1003);
            this.propertyGrid_Grayscale.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Controls.Add(this.btn_SaveNccModelParam, 0, 9);
            this.tableLayoutPanel2.Controls.Add(this.btn_MatchModel_Ncc, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.btn_SaveModel_Ncc, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.btn_CreateModel_Ncc, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.btn_SearchRegion_Ncc, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.btn_LoadImage_Ncc, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(1686, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 10;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(291, 1003);
            this.tableLayoutPanel2.TabIndex = 2;
            // 
            // btn_SaveNccModelParam
            // 
            this.btn_SaveNccModelParam.AutoSize = false;
            this.btn_SaveNccModelParam.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_SaveNccModelParam.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_SaveNccModelParam.Depth = 0;
            this.btn_SaveNccModelParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_SaveNccModelParam.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_SaveNccModelParam.HighEmphasis = true;
            this.btn_SaveNccModelParam.Icon = null;
            this.btn_SaveNccModelParam.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_SaveNccModelParam.Location = new System.Drawing.Point(4, 906);
            this.btn_SaveNccModelParam.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_SaveNccModelParam.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_SaveNccModelParam.Name = "btn_SaveNccModelParam";
            this.btn_SaveNccModelParam.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_SaveNccModelParam.Size = new System.Drawing.Size(283, 91);
            this.btn_SaveNccModelParam.TabIndex = 7;
            this.btn_SaveNccModelParam.Text = "保存参数";
            this.btn_SaveNccModelParam.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_SaveNccModelParam.UseAccentColor = false;
            this.btn_SaveNccModelParam.UseVisualStyleBackColor = true;
            this.btn_SaveNccModelParam.Click += new System.EventHandler(this.btn_SaveNccModelParam_Click);
            // 
            // btn_MatchModel_Ncc
            // 
            this.btn_MatchModel_Ncc.AutoSize = false;
            this.btn_MatchModel_Ncc.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_MatchModel_Ncc.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_MatchModel_Ncc.Depth = 0;
            this.btn_MatchModel_Ncc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_MatchModel_Ncc.HighEmphasis = true;
            this.btn_MatchModel_Ncc.Icon = null;
            this.btn_MatchModel_Ncc.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_MatchModel_Ncc.Location = new System.Drawing.Point(4, 406);
            this.btn_MatchModel_Ncc.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_MatchModel_Ncc.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_MatchModel_Ncc.Name = "btn_MatchModel_Ncc";
            this.btn_MatchModel_Ncc.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_MatchModel_Ncc.Size = new System.Drawing.Size(283, 88);
            this.btn_MatchModel_Ncc.TabIndex = 6;
            this.btn_MatchModel_Ncc.Text = "模板匹配";
            this.btn_MatchModel_Ncc.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_MatchModel_Ncc.UseAccentColor = false;
            this.btn_MatchModel_Ncc.UseVisualStyleBackColor = true;
            this.btn_MatchModel_Ncc.Click += new System.EventHandler(this.btn_MatchModel_Ncc_Click);
            // 
            // btn_SaveModel_Ncc
            // 
            this.btn_SaveModel_Ncc.AutoSize = false;
            this.btn_SaveModel_Ncc.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_SaveModel_Ncc.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_SaveModel_Ncc.Depth = 0;
            this.btn_SaveModel_Ncc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_SaveModel_Ncc.HighEmphasis = true;
            this.btn_SaveModel_Ncc.Icon = null;
            this.btn_SaveModel_Ncc.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_SaveModel_Ncc.Location = new System.Drawing.Point(4, 306);
            this.btn_SaveModel_Ncc.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_SaveModel_Ncc.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_SaveModel_Ncc.Name = "btn_SaveModel_Ncc";
            this.btn_SaveModel_Ncc.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_SaveModel_Ncc.Size = new System.Drawing.Size(283, 88);
            this.btn_SaveModel_Ncc.TabIndex = 3;
            this.btn_SaveModel_Ncc.Text = "保存模板";
            this.btn_SaveModel_Ncc.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_SaveModel_Ncc.UseAccentColor = false;
            this.btn_SaveModel_Ncc.UseVisualStyleBackColor = true;
            this.btn_SaveModel_Ncc.Click += new System.EventHandler(this.btn_SaveModel_Ncc_Click);
            // 
            // btn_CreateModel_Ncc
            // 
            this.btn_CreateModel_Ncc.AutoSize = false;
            this.btn_CreateModel_Ncc.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_CreateModel_Ncc.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_CreateModel_Ncc.Depth = 0;
            this.btn_CreateModel_Ncc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_CreateModel_Ncc.HighEmphasis = true;
            this.btn_CreateModel_Ncc.Icon = null;
            this.btn_CreateModel_Ncc.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_CreateModel_Ncc.Location = new System.Drawing.Point(4, 206);
            this.btn_CreateModel_Ncc.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_CreateModel_Ncc.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_CreateModel_Ncc.Name = "btn_CreateModel_Ncc";
            this.btn_CreateModel_Ncc.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_CreateModel_Ncc.Size = new System.Drawing.Size(283, 88);
            this.btn_CreateModel_Ncc.TabIndex = 2;
            this.btn_CreateModel_Ncc.Text = "绘制模板";
            this.btn_CreateModel_Ncc.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_CreateModel_Ncc.UseAccentColor = false;
            this.btn_CreateModel_Ncc.UseVisualStyleBackColor = true;
            this.btn_CreateModel_Ncc.Click += new System.EventHandler(this.btn_CreateModel_Ncc_Click);
            // 
            // btn_SearchRegion_Ncc
            // 
            this.btn_SearchRegion_Ncc.AutoSize = false;
            this.btn_SearchRegion_Ncc.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_SearchRegion_Ncc.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_SearchRegion_Ncc.Depth = 0;
            this.btn_SearchRegion_Ncc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_SearchRegion_Ncc.HighEmphasis = true;
            this.btn_SearchRegion_Ncc.Icon = null;
            this.btn_SearchRegion_Ncc.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_SearchRegion_Ncc.Location = new System.Drawing.Point(4, 106);
            this.btn_SearchRegion_Ncc.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_SearchRegion_Ncc.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_SearchRegion_Ncc.Name = "btn_SearchRegion_Ncc";
            this.btn_SearchRegion_Ncc.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_SearchRegion_Ncc.Size = new System.Drawing.Size(283, 88);
            this.btn_SearchRegion_Ncc.TabIndex = 1;
            this.btn_SearchRegion_Ncc.Text = "搜索区域（裁切）";
            this.btn_SearchRegion_Ncc.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_SearchRegion_Ncc.UseAccentColor = false;
            this.btn_SearchRegion_Ncc.UseVisualStyleBackColor = true;
            this.btn_SearchRegion_Ncc.Click += new System.EventHandler(this.btn_SearchRegion_Ncc_Click);
            // 
            // btn_LoadImage_Ncc
            // 
            this.btn_LoadImage_Ncc.AutoSize = false;
            this.btn_LoadImage_Ncc.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_LoadImage_Ncc.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_LoadImage_Ncc.Depth = 0;
            this.btn_LoadImage_Ncc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_LoadImage_Ncc.HighEmphasis = true;
            this.btn_LoadImage_Ncc.Icon = null;
            this.btn_LoadImage_Ncc.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_LoadImage_Ncc.Location = new System.Drawing.Point(4, 6);
            this.btn_LoadImage_Ncc.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_LoadImage_Ncc.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_LoadImage_Ncc.Name = "btn_LoadImage_Ncc";
            this.btn_LoadImage_Ncc.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_LoadImage_Ncc.Size = new System.Drawing.Size(283, 88);
            this.btn_LoadImage_Ncc.TabIndex = 0;
            this.btn_LoadImage_Ncc.Text = "加载图像";
            this.btn_LoadImage_Ncc.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_LoadImage_Ncc.UseAccentColor = false;
            this.btn_LoadImage_Ncc.UseVisualStyleBackColor = true;
            this.btn_LoadImage_Ncc.Click += new System.EventHandler(this.btn_LoadImage_Ncc_Click);
            // 
            // tabPage_DetectMonkeyEyes
            // 
            this.tabPage_DetectMonkeyEyes.Controls.Add(this.tableLayoutPanel4);
            this.tabPage_DetectMonkeyEyes.ImageKey = "眼睛提取.png";
            this.tabPage_DetectMonkeyEyes.Location = new System.Drawing.Point(4, 39);
            this.tabPage_DetectMonkeyEyes.Name = "tabPage_DetectMonkeyEyes";
            this.tabPage_DetectMonkeyEyes.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_DetectMonkeyEyes.Size = new System.Drawing.Size(1986, 1015);
            this.tabPage_DetectMonkeyEyes.TabIndex = 2;
            this.tabPage_DetectMonkeyEyes.Text = "猴子眼睛提取";
            this.tabPage_DetectMonkeyEyes.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 3;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel4.Controls.Add(this.hWindow_Final_Defect, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.propertyGrid_DetectMonkeyEyes, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel5, 2, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1009F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(1980, 1009);
            this.tableLayoutPanel4.TabIndex = 3;
            // 
            // hWindow_Final_Defect
            // 
            this.hWindow_Final_Defect.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final_Defect.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final_Defect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final_Defect.DrawModel = false;
            this.hWindow_Final_Defect.Image = null;
            this.hWindow_Final_Defect.Location = new System.Drawing.Point(400, 4);
            this.hWindow_Final_Defect.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hWindow_Final_Defect.Name = "hWindow_Final_Defect";
            this.hWindow_Final_Defect.Size = new System.Drawing.Size(1279, 1001);
            this.hWindow_Final_Defect.TabIndex = 0;
            // 
            // propertyGrid_DetectMonkeyEyes
            // 
            this.propertyGrid_DetectMonkeyEyes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid_DetectMonkeyEyes.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.propertyGrid_DetectMonkeyEyes.Location = new System.Drawing.Point(3, 3);
            this.propertyGrid_DetectMonkeyEyes.Name = "propertyGrid_DetectMonkeyEyes";
            this.propertyGrid_DetectMonkeyEyes.Size = new System.Drawing.Size(390, 1003);
            this.propertyGrid_DetectMonkeyEyes.TabIndex = 1;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 1;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel5.Controls.Add(this.btn_Eyes_Func, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.btn_Eyes_Engine, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.btn_LoadImage_Defect, 0, 0);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(1686, 3);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 10;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(291, 1003);
            this.tableLayoutPanel5.TabIndex = 2;
            // 
            // btn_Eyes_Func
            // 
            this.btn_Eyes_Func.AutoSize = false;
            this.btn_Eyes_Func.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_Eyes_Func.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_Eyes_Func.Depth = 0;
            this.btn_Eyes_Func.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_Eyes_Func.HighEmphasis = true;
            this.btn_Eyes_Func.Icon = null;
            this.btn_Eyes_Func.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_Eyes_Func.Location = new System.Drawing.Point(4, 206);
            this.btn_Eyes_Func.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_Eyes_Func.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_Eyes_Func.Name = "btn_Eyes_Func";
            this.btn_Eyes_Func.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_Eyes_Func.Size = new System.Drawing.Size(283, 88);
            this.btn_Eyes_Func.TabIndex = 8;
            this.btn_Eyes_Func.Text = "开始提取\r\n（方法调用）";
            this.btn_Eyes_Func.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_Eyes_Func.UseAccentColor = false;
            this.btn_Eyes_Func.UseVisualStyleBackColor = true;
            this.btn_Eyes_Func.Click += new System.EventHandler(this.btn_Eyes_Func_Click);
            // 
            // btn_Eyes_Engine
            // 
            this.btn_Eyes_Engine.AutoSize = false;
            this.btn_Eyes_Engine.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_Eyes_Engine.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_Eyes_Engine.Depth = 0;
            this.btn_Eyes_Engine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_Eyes_Engine.HighEmphasis = true;
            this.btn_Eyes_Engine.Icon = null;
            this.btn_Eyes_Engine.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_Eyes_Engine.Location = new System.Drawing.Point(4, 106);
            this.btn_Eyes_Engine.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_Eyes_Engine.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_Eyes_Engine.Name = "btn_Eyes_Engine";
            this.btn_Eyes_Engine.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_Eyes_Engine.Size = new System.Drawing.Size(283, 88);
            this.btn_Eyes_Engine.TabIndex = 1;
            this.btn_Eyes_Engine.Text = "开始提取\r\n（Halcon引擎）";
            this.btn_Eyes_Engine.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_Eyes_Engine.UseAccentColor = false;
            this.btn_Eyes_Engine.UseVisualStyleBackColor = true;
            this.btn_Eyes_Engine.Click += new System.EventHandler(this.btn_Eyes_Engine_Click);
            // 
            // btn_LoadImage_Defect
            // 
            this.btn_LoadImage_Defect.AutoSize = false;
            this.btn_LoadImage_Defect.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_LoadImage_Defect.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_LoadImage_Defect.Depth = 0;
            this.btn_LoadImage_Defect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_LoadImage_Defect.HighEmphasis = true;
            this.btn_LoadImage_Defect.Icon = null;
            this.btn_LoadImage_Defect.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_LoadImage_Defect.Location = new System.Drawing.Point(4, 6);
            this.btn_LoadImage_Defect.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_LoadImage_Defect.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_LoadImage_Defect.Name = "btn_LoadImage_Defect";
            this.btn_LoadImage_Defect.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_LoadImage_Defect.Size = new System.Drawing.Size(283, 88);
            this.btn_LoadImage_Defect.TabIndex = 0;
            this.btn_LoadImage_Defect.Text = "加载图像";
            this.btn_LoadImage_Defect.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_LoadImage_Defect.UseAccentColor = false;
            this.btn_LoadImage_Defect.UseVisualStyleBackColor = true;
            this.btn_LoadImage_Defect.Click += new System.EventHandler(this.btn_LoadImage_Defect_Click);
            // 
            // tabPage_BurrDetection
            // 
            this.tabPage_BurrDetection.Controls.Add(this.tableLayoutPanel6);
            this.tabPage_BurrDetection.ImageKey = "缺陷检测.png";
            this.tabPage_BurrDetection.Location = new System.Drawing.Point(4, 39);
            this.tabPage_BurrDetection.Name = "tabPage_BurrDetection";
            this.tabPage_BurrDetection.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_BurrDetection.Size = new System.Drawing.Size(1986, 1015);
            this.tabPage_BurrDetection.TabIndex = 3;
            this.tabPage_BurrDetection.Text = "毛刺检测";
            this.tabPage_BurrDetection.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 3;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel6.Controls.Add(this.hWindow_Final_BurrDetection, 1, 0);
            this.tableLayoutPanel6.Controls.Add(this.propertyGrid_BurrDetection, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.tableLayoutPanel7, 2, 0);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 1;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1009F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(1980, 1009);
            this.tableLayoutPanel6.TabIndex = 4;
            // 
            // hWindow_Final_BurrDetection
            // 
            this.hWindow_Final_BurrDetection.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final_BurrDetection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final_BurrDetection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final_BurrDetection.DrawModel = false;
            this.hWindow_Final_BurrDetection.Image = null;
            this.hWindow_Final_BurrDetection.Location = new System.Drawing.Point(400, 4);
            this.hWindow_Final_BurrDetection.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hWindow_Final_BurrDetection.Name = "hWindow_Final_BurrDetection";
            this.hWindow_Final_BurrDetection.Size = new System.Drawing.Size(1279, 1001);
            this.hWindow_Final_BurrDetection.TabIndex = 0;
            // 
            // propertyGrid_BurrDetection
            // 
            this.propertyGrid_BurrDetection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid_BurrDetection.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.propertyGrid_BurrDetection.Location = new System.Drawing.Point(3, 3);
            this.propertyGrid_BurrDetection.Name = "propertyGrid_BurrDetection";
            this.propertyGrid_BurrDetection.Size = new System.Drawing.Size(390, 1003);
            this.propertyGrid_BurrDetection.TabIndex = 1;
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 1;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel7.Controls.Add(this.btn_BurrDetection_Func, 0, 2);
            this.tableLayoutPanel7.Controls.Add(this.btn_SaveBurrDetectionParam, 0, 9);
            this.tableLayoutPanel7.Controls.Add(this.btn_BurrDetection_Engine, 0, 1);
            this.tableLayoutPanel7.Controls.Add(this.btn_LoadImage_Burr, 0, 0);
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(1686, 3);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 10;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(291, 1003);
            this.tableLayoutPanel7.TabIndex = 2;
            // 
            // btn_BurrDetection_Func
            // 
            this.btn_BurrDetection_Func.AutoSize = false;
            this.btn_BurrDetection_Func.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_BurrDetection_Func.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_BurrDetection_Func.Depth = 0;
            this.btn_BurrDetection_Func.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_BurrDetection_Func.HighEmphasis = true;
            this.btn_BurrDetection_Func.Icon = null;
            this.btn_BurrDetection_Func.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_BurrDetection_Func.Location = new System.Drawing.Point(4, 206);
            this.btn_BurrDetection_Func.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_BurrDetection_Func.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_BurrDetection_Func.Name = "btn_BurrDetection_Func";
            this.btn_BurrDetection_Func.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_BurrDetection_Func.Size = new System.Drawing.Size(283, 88);
            this.btn_BurrDetection_Func.TabIndex = 8;
            this.btn_BurrDetection_Func.Text = "缺陷检测\r\n（方法调用）";
            this.btn_BurrDetection_Func.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_BurrDetection_Func.UseAccentColor = false;
            this.btn_BurrDetection_Func.UseVisualStyleBackColor = true;
            this.btn_BurrDetection_Func.Click += new System.EventHandler(this.btn_BurrDetection_Func_Click);
            // 
            // btn_SaveBurrDetectionParam
            // 
            this.btn_SaveBurrDetectionParam.AutoSize = false;
            this.btn_SaveBurrDetectionParam.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_SaveBurrDetectionParam.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_SaveBurrDetectionParam.Depth = 0;
            this.btn_SaveBurrDetectionParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_SaveBurrDetectionParam.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_SaveBurrDetectionParam.HighEmphasis = true;
            this.btn_SaveBurrDetectionParam.Icon = null;
            this.btn_SaveBurrDetectionParam.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_SaveBurrDetectionParam.Location = new System.Drawing.Point(4, 906);
            this.btn_SaveBurrDetectionParam.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_SaveBurrDetectionParam.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_SaveBurrDetectionParam.Name = "btn_SaveBurrDetectionParam";
            this.btn_SaveBurrDetectionParam.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_SaveBurrDetectionParam.Size = new System.Drawing.Size(283, 91);
            this.btn_SaveBurrDetectionParam.TabIndex = 7;
            this.btn_SaveBurrDetectionParam.Text = "保存参数";
            this.btn_SaveBurrDetectionParam.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_SaveBurrDetectionParam.UseAccentColor = false;
            this.btn_SaveBurrDetectionParam.UseVisualStyleBackColor = true;
            this.btn_SaveBurrDetectionParam.Click += new System.EventHandler(this.btn_SaveBurrDetectionParam_Click);
            // 
            // btn_BurrDetection_Engine
            // 
            this.btn_BurrDetection_Engine.AutoSize = false;
            this.btn_BurrDetection_Engine.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_BurrDetection_Engine.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_BurrDetection_Engine.Depth = 0;
            this.btn_BurrDetection_Engine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_BurrDetection_Engine.HighEmphasis = true;
            this.btn_BurrDetection_Engine.Icon = null;
            this.btn_BurrDetection_Engine.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_BurrDetection_Engine.Location = new System.Drawing.Point(4, 106);
            this.btn_BurrDetection_Engine.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_BurrDetection_Engine.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_BurrDetection_Engine.Name = "btn_BurrDetection_Engine";
            this.btn_BurrDetection_Engine.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_BurrDetection_Engine.Size = new System.Drawing.Size(283, 88);
            this.btn_BurrDetection_Engine.TabIndex = 1;
            this.btn_BurrDetection_Engine.Text = "缺陷检测\r\n（Halcon引擎）";
            this.btn_BurrDetection_Engine.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_BurrDetection_Engine.UseAccentColor = false;
            this.btn_BurrDetection_Engine.UseVisualStyleBackColor = true;
            this.btn_BurrDetection_Engine.Click += new System.EventHandler(this.btn_BurrDetection_Engine_Click);
            // 
            // btn_LoadImage_Burr
            // 
            this.btn_LoadImage_Burr.AutoSize = false;
            this.btn_LoadImage_Burr.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_LoadImage_Burr.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btn_LoadImage_Burr.Depth = 0;
            this.btn_LoadImage_Burr.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_LoadImage_Burr.HighEmphasis = true;
            this.btn_LoadImage_Burr.Icon = null;
            this.btn_LoadImage_Burr.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            this.btn_LoadImage_Burr.Location = new System.Drawing.Point(4, 6);
            this.btn_LoadImage_Burr.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btn_LoadImage_Burr.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            this.btn_LoadImage_Burr.Name = "btn_LoadImage_Burr";
            this.btn_LoadImage_Burr.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btn_LoadImage_Burr.Size = new System.Drawing.Size(283, 88);
            this.btn_LoadImage_Burr.TabIndex = 0;
            this.btn_LoadImage_Burr.Text = "加载图像";
            this.btn_LoadImage_Burr.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btn_LoadImage_Burr.UseAccentColor = false;
            this.btn_LoadImage_Burr.UseVisualStyleBackColor = true;
            this.btn_LoadImage_Burr.Click += new System.EventHandler(this.btn_LoadImage_Burr_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "形状匹配.png");
            this.imageList1.Images.SetKeyName(1, "灰度匹配.png");
            this.imageList1.Images.SetKeyName(2, "眼睛提取.png");
            this.imageList1.Images.SetKeyName(3, "缺陷检测.png");
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2000, 1125);
            this.Controls.Add(this.materialTabControl);
            this.DrawerShowIconsWhenHidden = true;
            this.DrawerTabControl = this.materialTabControl;
            this.Name = "FrmMain";
            this.Text = "算法模块";
            this.materialTabControl.ResumeLayout(false);
            this.tabPage_ShapeMatching.ResumeLayout(false);
            this.tableLayoutPanel_ShapeMatching.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tabPage_Grayscale.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tabPage_DetectMonkeyEyes.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tabPage_BurrDetection.ResumeLayout(false);
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel7.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.MaterialTabControl materialTabControl;
        private System.Windows.Forms.TabPage tabPage_ShapeMatching;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel_ShapeMatching;
        private HalconControl.HWindow_Final hWindow_Final_ShapeMatching;
        private System.Windows.Forms.PropertyGrid propertyGrid_ShapeMatching;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private ReaLTaiizor.Controls.MaterialButton btn_LoadImage;
        private ReaLTaiizor.Controls.MaterialButton btn_SearchRegion;
        private ReaLTaiizor.Controls.MaterialButton btn_SaveModel;
        private ReaLTaiizor.Controls.MaterialButton btn_CreateModel;
        private System.Windows.Forms.TabPage tabPage_Grayscale;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private HalconControl.HWindow_Final hWindow_Final_Grayscale;
        private System.Windows.Forms.PropertyGrid propertyGrid_Grayscale;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private ReaLTaiizor.Controls.MaterialButton btn_SaveModel_Ncc;
        private ReaLTaiizor.Controls.MaterialButton btn_CreateModel_Ncc;
        private ReaLTaiizor.Controls.MaterialButton btn_SearchRegion_Ncc;
        private ReaLTaiizor.Controls.MaterialButton btn_LoadImage_Ncc;
        private ReaLTaiizor.Controls.MaterialButton btn_MatchModel;
        private ReaLTaiizor.Controls.MaterialButton btn_ModifyModel;
        private ReaLTaiizor.Controls.MaterialButton btn_MatchModel_Ncc;
        private ReaLTaiizor.Controls.MaterialButton btn_SaveShapeModelParam;
        private ReaLTaiizor.Controls.MaterialButton btn_SaveNccModelParam;
        private System.Windows.Forms.TabPage tabPage_DetectMonkeyEyes;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private HalconControl.HWindow_Final hWindow_Final_Defect;
        private System.Windows.Forms.PropertyGrid propertyGrid_DetectMonkeyEyes;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private ReaLTaiizor.Controls.MaterialButton btn_Eyes_Engine;
        private ReaLTaiizor.Controls.MaterialButton btn_LoadImage_Defect;
        private ReaLTaiizor.Controls.MaterialButton btn_Eyes_Func;
        private System.Windows.Forms.TabPage tabPage_BurrDetection;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private HalconControl.HWindow_Final hWindow_Final_BurrDetection;
        private System.Windows.Forms.PropertyGrid propertyGrid_BurrDetection;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private ReaLTaiizor.Controls.MaterialButton btn_BurrDetection_Func;
        private ReaLTaiizor.Controls.MaterialButton btn_SaveBurrDetectionParam;
        private ReaLTaiizor.Controls.MaterialButton btn_BurrDetection_Engine;
        private ReaLTaiizor.Controls.MaterialButton btn_LoadImage_Burr;
    }
}

