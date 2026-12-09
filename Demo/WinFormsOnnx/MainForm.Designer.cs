#nullable disable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp
{
    partial class MainForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DisposeRuntimeResources();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(MainForm));
            mainMenu = new MenuStrip();
            licenseMenu = new ToolStripMenuItem();
            licenseRequestMenu = new ToolStripMenuItem();
            licenseTrialMenu = new ToolStripMenuItem();
            licenseStatusMenu = new ToolStripMenuItem();
            toolsMenu = new ToolStripMenuItem();
            modelsMenu = new ToolStripMenuItem();
            base64Menu = new ToolStripMenuItem();
            helpMenu = new ToolStripMenuItem();
            projectMenu = new ToolStripMenuItem();
            aboutMenu = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            configurationLabel = new ToolStripStatusLabel();
            operationLabel = new ToolStripStatusLabel();
            durationLabel = new ToolStripStatusLabel();
            tabs = new TabControl();
            ocrTab = new TabPage();
            ocrLayout = new TableLayoutPanel();
            ocrHeader = new TableLayoutPanel();
            ocrSettings = new GroupBox();
            ocrSettingsLayout = new TableLayoutPanel();
            ocrSetting0A = new Label();
            ocrModel = new ComboBox();
            ocrSetting0B = new Label();
            ocrDevice = new ComboBox();
            ocrSetting1A = new Label();
            ocrGpuId = new NumericUpDown();
            ocrRepeatLabel = new Label();
            ocrRepeat = new NumericUpDown();
            ocrToggles = new FlowLayoutPanel();
            ocrCharacterBoxes = new CheckBox();
            ocrNativeVisualization = new CheckBox();
            ocrSetting1B = new Label();
            ocrThreads = new NumericUpDown();
            ocrSetting2A = new Label();
            ocrMemory = new NumericUpDown();
            ocrSetting2B = new Label();
            ocrInstances = new NumericUpDown();
            ocrActions = new GroupBox();
            ocrActionButtons = new TableLayoutPanel();
            ocrInitialize = new Button();
            ocrRelease = new Button();
            ocrOpen = new Button();
            ocrPaste = new Button();
            ocrClear = new Button();
            ocrRun = new Button();
            ocrStop = new Button();
            ocrSplit = new SplitContainer();
            ocrFiles = new ListView();
            ocrFileColumn = new ColumnHeader();
            ocrStatusColumn = new ColumnHeader();
            ocrContentSplit = new SplitContainer();
            ocrPreviewArea = new Panel();
            ocrPreview = new PictureBox();
            ocrPreviewHint = new Label();
            ocrPreviewTools = new FlowLayoutPanel();
            ocrPreviewLabel = new Label();
            ocrOverlay = new ComboBox();
            ocrZoom = new ComboBox();
            ocrResultTabs = new TabControl();
            ocrResultTab = new TabPage();
            ocrResult = new TextBox();
            ocrJsonTab = new TabPage();
            ocrJson = new TextBox();
            ocrLogTab = new TabPage();
            ocrLog = new TextBox();
            ocrResultTools = new FlowLayoutPanel();
            ocrCopy = new Button();
            ocrExport = new Button();
            yoloTab = new TabPage();
            yoloLayout = new TableLayoutPanel();
            yoloHeader = new TableLayoutPanel();
            yoloSettings = new GroupBox();
            yoloSettingsLayout = new TableLayoutPanel();
            yoloFileSelectors = new TableLayoutPanel();
            yoloModelButton = new Button();
            yoloModelFileName = new Label();
            yoloClassNamesButton = new Button();
            yoloClassNamesFileName = new Label();
            yoloSetting1A = new Label();
            yoloModel = new ComboBox();
            yoloSetting1B = new Label();
            yoloDevice = new ComboBox();
            yoloSetting2A = new Label();
            yoloGpuId = new NumericUpDown();
            yoloSetting2B = new Label();
            yoloThreads = new NumericUpDown();
            yoloSetting3A = new Label();
            yoloConfidence = new NumericUpDown();
            yoloSetting3B = new Label();
            yoloIou = new NumericUpDown();
            yoloTensor = new CheckBox();
            yoloNativeVisualization = new CheckBox();
            yoloNativeLog = new CheckBox();
            yoloActions = new GroupBox();
            yoloActionButtons = new TableLayoutPanel();
            yoloInitialize = new Button();
            yoloRelease = new Button();
            yoloOpen = new Button();
            yoloPaste = new Button();
            yoloClear = new Button();
            yoloRun = new Button();
            yoloStop = new Button();
            yoloSplit = new SplitContainer();
            yoloFiles = new ListView();
            yoloFileColumn = new ColumnHeader();
            yoloStatusColumn = new ColumnHeader();
            yoloContentSplit = new SplitContainer();
            yoloPreviewArea = new Panel();
            yoloPreview = new PictureBox();
            yoloPreviewHint = new Label();
            yoloPreviewTools = new FlowLayoutPanel();
            yoloPreviewLabel = new Label();
            yoloOverlay = new ComboBox();
            yoloZoom = new ComboBox();
            yoloResultTabs = new TabControl();
            yoloResultTab = new TabPage();
            yoloResult = new TextBox();
            yoloJsonTab = new TabPage();
            yoloJson = new TextBox();
            yoloLogTab = new TabPage();
            yoloLog = new TextBox();
            yoloResultTools = new FlowLayoutPanel();
            yoloCopy = new Button();
            yoloExport = new Button();
            mainMenu.SuspendLayout();
            statusStrip.SuspendLayout();
            tabs.SuspendLayout();
            ocrTab.SuspendLayout();
            ocrLayout.SuspendLayout();
            ocrHeader.SuspendLayout();
            ocrSettings.SuspendLayout();
            ocrSettingsLayout.SuspendLayout();
            ((ISupportInitialize)ocrGpuId).BeginInit();
            ((ISupportInitialize)ocrRepeat).BeginInit();
            ocrToggles.SuspendLayout();
            ((ISupportInitialize)ocrThreads).BeginInit();
            ((ISupportInitialize)ocrMemory).BeginInit();
            ((ISupportInitialize)ocrInstances).BeginInit();
            ocrActions.SuspendLayout();
            ocrActionButtons.SuspendLayout();
            ((ISupportInitialize)ocrSplit).BeginInit();
            ocrSplit.Panel1.SuspendLayout();
            ocrSplit.Panel2.SuspendLayout();
            ocrSplit.SuspendLayout();
            ((ISupportInitialize)ocrContentSplit).BeginInit();
            ocrContentSplit.Panel1.SuspendLayout();
            ocrContentSplit.Panel2.SuspendLayout();
            ocrContentSplit.SuspendLayout();
            ocrPreviewArea.SuspendLayout();
            ((ISupportInitialize)ocrPreview).BeginInit();
            ocrPreviewTools.SuspendLayout();
            ocrResultTabs.SuspendLayout();
            ocrResultTab.SuspendLayout();
            ocrJsonTab.SuspendLayout();
            ocrLogTab.SuspendLayout();
            ocrResultTools.SuspendLayout();
            yoloTab.SuspendLayout();
            yoloLayout.SuspendLayout();
            yoloHeader.SuspendLayout();
            yoloSettings.SuspendLayout();
            yoloSettingsLayout.SuspendLayout();
            yoloFileSelectors.SuspendLayout();
            ((ISupportInitialize)yoloGpuId).BeginInit();
            ((ISupportInitialize)yoloThreads).BeginInit();
            ((ISupportInitialize)yoloConfidence).BeginInit();
            ((ISupportInitialize)yoloIou).BeginInit();
            yoloActions.SuspendLayout();
            yoloActionButtons.SuspendLayout();
            ((ISupportInitialize)yoloSplit).BeginInit();
            yoloSplit.Panel1.SuspendLayout();
            yoloSplit.Panel2.SuspendLayout();
            yoloSplit.SuspendLayout();
            ((ISupportInitialize)yoloContentSplit).BeginInit();
            yoloContentSplit.Panel1.SuspendLayout();
            yoloContentSplit.Panel2.SuspendLayout();
            yoloContentSplit.SuspendLayout();
            yoloPreviewArea.SuspendLayout();
            ((ISupportInitialize)yoloPreview).BeginInit();
            yoloPreviewTools.SuspendLayout();
            yoloResultTabs.SuspendLayout();
            yoloResultTab.SuspendLayout();
            yoloJsonTab.SuspendLayout();
            yoloLogTab.SuspendLayout();
            yoloResultTools.SuspendLayout();
            SuspendLayout();
            // 
            // mainMenu
            // 
            mainMenu.BackColor = Color.White;
            mainMenu.Items.AddRange(new ToolStripItem[] { licenseMenu, toolsMenu, helpMenu });
            mainMenu.Location = new Point(0, 0);
            mainMenu.Name = "mainMenu";
            mainMenu.Size = new Size(1260, 25);
            mainMenu.TabIndex = 2;
            // 
            // licenseMenu
            // 
            licenseMenu.DropDownItems.AddRange(new ToolStripItem[] { licenseRequestMenu, licenseTrialMenu, licenseStatusMenu });
            licenseMenu.Name = "licenseMenu";
            licenseMenu.Size = new Size(73, 21);
            licenseMenu.Text = "GPU 授权";
            // 
            // licenseRequestMenu
            // 
            licenseRequestMenu.Name = "licenseRequestMenu";
            licenseRequestMenu.Size = new Size(160, 22);
            licenseRequestMenu.Text = "生成授权申请码";
            licenseRequestMenu.Click += ToolStripMenuItemGetLicenseRequestCode_Click;
            // 
            // licenseTrialMenu
            // 
            licenseTrialMenu.Name = "licenseTrialMenu";
            licenseTrialMenu.Size = new Size(160, 22);
            licenseTrialMenu.Text = "免费试用 GPU";
            licenseTrialMenu.Click += ToolStripMenuItemApplyGPUTrial_Click;
            // 
            // licenseStatusMenu
            // 
            licenseStatusMenu.Name = "licenseStatusMenu";
            licenseStatusMenu.Size = new Size(160, 22);
            licenseStatusMenu.Text = "查看 GPU 授权";
            licenseStatusMenu.Click += ToolStripMenuItemCheckLicense_Click;
            // 
            // toolsMenu
            // 
            toolsMenu.DropDownItems.AddRange(new ToolStripItem[] { modelsMenu, base64Menu });
            toolsMenu.Name = "toolsMenu";
            toolsMenu.Size = new Size(44, 21);
            toolsMenu.Text = "工具";
            // 
            // modelsMenu
            // 
            modelsMenu.Name = "modelsMenu";
            modelsMenu.Size = new Size(158, 22);
            modelsMenu.Text = "下载 OCR 模型";
            modelsMenu.Click += DownloadModels_Click;
            // 
            // base64Menu
            // 
            base64Menu.Name = "base64Menu";
            base64Menu.Size = new Size(158, 22);
            base64Menu.Text = "图片 Base64";
            base64Menu.Click += Base64_Click;
            // 
            // helpMenu
            // 
            helpMenu.DropDownItems.AddRange(new ToolStripItem[] { projectMenu, aboutMenu });
            helpMenu.Name = "helpMenu";
            helpMenu.Size = new Size(44, 21);
            helpMenu.Text = "帮助";
            // 
            // projectMenu
            // 
            projectMenu.Name = "projectMenu";
            projectMenu.Size = new Size(124, 22);
            projectMenu.Text = "项目主页";
            projectMenu.Click += ProjectHome_Click;
            // 
            // aboutMenu
            // 
            aboutMenu.Name = "aboutMenu";
            aboutMenu.Size = new Size(124, 22);
            aboutMenu.Text = "关于";
            aboutMenu.Click += About_Click;
            // 
            // statusStrip
            // 
            statusStrip.BackColor = Color.White;
            statusStrip.Items.AddRange(new ToolStripItem[] { configurationLabel, operationLabel, durationLabel });
            statusStrip.Location = new Point(0, 738);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1260, 22);
            statusStrip.SizingGrip = false;
            statusStrip.TabIndex = 1;
            // 
            // configurationLabel
            // 
            configurationLabel.Name = "configurationLabel";
            configurationLabel.Size = new Size(1245, 17);
            configurationLabel.Spring = true;
            configurationLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // operationLabel
            // 
            operationLabel.ForeColor = Color.FromArgb(71, 85, 105);
            operationLabel.Name = "operationLabel";
            operationLabel.Size = new Size(0, 17);
            // 
            // durationLabel
            // 
            durationLabel.ForeColor = Color.FromArgb(71, 85, 105);
            durationLabel.Name = "durationLabel";
            durationLabel.Size = new Size(0, 17);
            // 
            // tabs
            // 
            tabs.Controls.Add(ocrTab);
            tabs.Controls.Add(yoloTab);
            tabs.Dock = DockStyle.Fill;
            tabs.Location = new Point(0, 25);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(1260, 713);
            tabs.TabIndex = 0;
            tabs.SelectedIndexChanged += UpdateStatus;
            // 
            // ocrTab
            // 
            ocrTab.AllowDrop = true;
            ocrTab.BackColor = Color.FromArgb(243, 246, 250);
            ocrTab.Controls.Add(ocrLayout);
            ocrTab.Location = new Point(4, 26);
            ocrTab.Name = "ocrTab";
            ocrTab.Padding = new Padding(12, 8, 12, 10);
            ocrTab.Size = new Size(1252, 683);
            ocrTab.TabIndex = 0;
            ocrTab.Text = "OCR";
            ocrTab.DragDrop += ocr_DragDrop;
            ocrTab.DragEnter += Image_DragEnter;
            // 
            // ocrLayout
            // 
            ocrLayout.ColumnCount = 1;
            ocrLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            ocrLayout.Controls.Add(ocrHeader, 0, 0);
            ocrLayout.Controls.Add(ocrSplit, 0, 1);
            ocrLayout.Dock = DockStyle.Fill;
            ocrLayout.Location = new Point(12, 8);
            ocrLayout.Margin = new Padding(0);
            ocrLayout.Name = "ocrLayout";
            ocrLayout.RowCount = 2;
            ocrLayout.RowStyles.Add(new RowStyle());
            ocrLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ocrLayout.Size = new Size(1228, 665);
            ocrLayout.TabIndex = 0;
            // 
            // ocrHeader
            // 
            ocrHeader.AutoSize = true;
            ocrHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ocrHeader.ColumnCount = 2;
            ocrHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61F));
            ocrHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39F));
            ocrHeader.Controls.Add(ocrSettings, 0, 0);
            ocrHeader.Controls.Add(ocrActions, 1, 0);
            ocrHeader.Dock = DockStyle.Fill;
            ocrHeader.Location = new Point(0, 0);
            ocrHeader.Margin = new Padding(0, 0, 0, 8);
            ocrHeader.Name = "ocrHeader";
            ocrHeader.RowCount = 1;
            ocrHeader.RowStyles.Add(new RowStyle());
            ocrHeader.Size = new Size(1228, 140);
            ocrHeader.TabIndex = 0;
            // 
            // ocrSettings
            // 
            ocrSettings.AutoSize = true;
            ocrSettings.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ocrSettings.BackColor = Color.White;
            ocrSettings.Controls.Add(ocrSettingsLayout);
            ocrSettings.Dock = DockStyle.Fill;
            ocrSettings.Location = new Point(0, 0);
            ocrSettings.Margin = new Padding(0, 0, 8, 0);
            ocrSettings.Name = "ocrSettings";
            ocrSettings.Padding = new Padding(10, 8, 10, 8);
            ocrSettings.Size = new Size(741, 140);
            ocrSettings.TabIndex = 0;
            ocrSettings.TabStop = false;
            ocrSettings.Text = "识别设置";
            // 
            // ocrSettingsLayout
            // 
            ocrSettingsLayout.AutoSize = true;
            ocrSettingsLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ocrSettingsLayout.ColumnCount = 6;
            ocrSettingsLayout.ColumnStyles.Add(new ColumnStyle());
            ocrSettingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            ocrSettingsLayout.ColumnStyles.Add(new ColumnStyle());
            ocrSettingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            ocrSettingsLayout.ColumnStyles.Add(new ColumnStyle());
            ocrSettingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            ocrSettingsLayout.Controls.Add(ocrSetting0A, 0, 0);
            ocrSettingsLayout.Controls.Add(ocrModel, 1, 0);
            ocrSettingsLayout.Controls.Add(ocrSetting0B, 2, 0);
            ocrSettingsLayout.Controls.Add(ocrDevice, 3, 0);
            ocrSettingsLayout.Controls.Add(ocrSetting1A, 0, 1);
            ocrSettingsLayout.Controls.Add(ocrGpuId, 1, 1);
            ocrSettingsLayout.Controls.Add(ocrRepeatLabel, 0, 2);
            ocrSettingsLayout.Controls.Add(ocrRepeat, 1, 2);
            ocrSettingsLayout.Controls.Add(ocrToggles, 2, 2);
            ocrSettingsLayout.Controls.Add(ocrSetting1B, 4, 0);
            ocrSettingsLayout.Controls.Add(ocrThreads, 5, 0);
            ocrSettingsLayout.Controls.Add(ocrSetting2A, 2, 1);
            ocrSettingsLayout.Controls.Add(ocrMemory, 3, 1);
            ocrSettingsLayout.Controls.Add(ocrSetting2B, 4, 1);
            ocrSettingsLayout.Controls.Add(ocrInstances, 5, 1);
            ocrSettingsLayout.Dock = DockStyle.Fill;
            ocrSettingsLayout.Location = new Point(10, 24);
            ocrSettingsLayout.Margin = new Padding(0);
            ocrSettingsLayout.Name = "ocrSettingsLayout";
            ocrSettingsLayout.RowCount = 3;
            ocrSettingsLayout.RowStyles.Add(new RowStyle());
            ocrSettingsLayout.RowStyles.Add(new RowStyle());
            ocrSettingsLayout.RowStyles.Add(new RowStyle());
            ocrSettingsLayout.Size = new Size(721, 108);
            ocrSettingsLayout.TabIndex = 0;
            // 
            // ocrSetting0A
            // 
            ocrSetting0A.Anchor = AnchorStyles.Right;
            ocrSetting0A.AutoSize = true;
            ocrSetting0A.ForeColor = Color.FromArgb(71, 85, 105);
            ocrSetting0A.Location = new Point(28, 8);
            ocrSetting0A.Margin = new Padding(4, 0, 8, 0);
            ocrSetting0A.Name = "ocrSetting0A";
            ocrSetting0A.Size = new Size(56, 17);
            ocrSetting0A.TabIndex = 0;
            ocrSetting0A.Text = "模型方案";
            ocrSetting0A.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ocrModel
            // 
            ocrModel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            ocrModel.DropDownStyle = ComboBoxStyle.DropDownList;
            ocrModel.Items.AddRange(new object[] { "PP-OCRv6_tiny", "PP-OCRv6_small", "PP-OCRv6_medium", "PP-OCRv5_mobile", "PP-OCRv5_server", "ch_PP-OCRv4" });
            ocrModel.Location = new Point(95, 4);
            ocrModel.Margin = new Padding(3, 4, 5, 4);
            ocrModel.Name = "ocrModel";
            ocrModel.Size = new Size(157, 25);
            ocrModel.TabIndex = 1;
            // 
            // ocrSetting0B
            // 
            ocrSetting0B.Anchor = AnchorStyles.Right;
            ocrSetting0B.AutoSize = true;
            ocrSetting0B.ForeColor = Color.FromArgb(71, 85, 105);
            ocrSetting0B.Location = new Point(313, 8);
            ocrSetting0B.Margin = new Padding(4, 0, 8, 0);
            ocrSetting0B.Name = "ocrSetting0B";
            ocrSetting0B.Size = new Size(32, 17);
            ocrSetting0B.TabIndex = 2;
            ocrSetting0B.Text = "设备";
            ocrSetting0B.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ocrDevice
            // 
            ocrDevice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            ocrDevice.DropDownStyle = ComboBoxStyle.DropDownList;
            ocrDevice.Items.AddRange(new object[] { "CPU", "GPU" });
            ocrDevice.Location = new Point(356, 4);
            ocrDevice.Margin = new Padding(3, 4, 5, 4);
            ocrDevice.Name = "ocrDevice";
            ocrDevice.Size = new Size(148, 25);
            ocrDevice.TabIndex = 3;
            ocrDevice.SelectedIndexChanged += UpdateStatus;
            // 
            // ocrSetting1A
            // 
            ocrSetting1A.Anchor = AnchorStyles.Right;
            ocrSetting1A.AutoSize = true;
            ocrSetting1A.ForeColor = Color.FromArgb(71, 85, 105);
            ocrSetting1A.Location = new Point(34, 40);
            ocrSetting1A.Margin = new Padding(4, 0, 8, 0);
            ocrSetting1A.Name = "ocrSetting1A";
            ocrSetting1A.Size = new Size(50, 17);
            ocrSetting1A.TabIndex = 4;
            ocrSetting1A.Text = "GPU ID";
            ocrSetting1A.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ocrGpuId
            // 
            ocrGpuId.Anchor = AnchorStyles.Left;
            ocrGpuId.Location = new Point(95, 37);
            ocrGpuId.Margin = new Padding(3, 4, 5, 4);
            ocrGpuId.Name = "ocrGpuId";
            ocrGpuId.Size = new Size(67, 23);
            ocrGpuId.TabIndex = 5;
            // 
            // ocrRepeatLabel
            // 
            ocrRepeatLabel.Anchor = AnchorStyles.Right;
            ocrRepeatLabel.AutoSize = true;
            ocrRepeatLabel.ForeColor = Color.FromArgb(71, 85, 105);
            ocrRepeatLabel.Location = new Point(4, 77);
            ocrRepeatLabel.Margin = new Padding(4, 0, 8, 0);
            ocrRepeatLabel.Name = "ocrRepeatLabel";
            ocrRepeatLabel.Size = new Size(80, 17);
            ocrRepeatLabel.TabIndex = 12;
            ocrRepeatLabel.Text = "每图运行次数";
            ocrRepeatLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ocrRepeat
            // 
            ocrRepeat.Anchor = AnchorStyles.Left;
            ocrRepeat.Location = new Point(95, 74);
            ocrRepeat.Margin = new Padding(3, 4, 5, 4);
            ocrRepeat.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            ocrRepeat.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            ocrRepeat.Name = "ocrRepeat";
            ocrRepeat.Size = new Size(67, 23);
            ocrRepeat.TabIndex = 13;
            ocrRepeat.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // ocrToggles
            // 
            ocrToggles.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            ocrToggles.AutoSize = true;
            ocrToggles.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ocrSettingsLayout.SetColumnSpan(ocrToggles, 4);
            ocrToggles.Controls.Add(ocrCharacterBoxes);
            ocrToggles.Controls.Add(ocrNativeVisualization);
            ocrToggles.Location = new Point(257, 70);
            ocrToggles.Margin = new Padding(0);
            ocrToggles.Name = "ocrToggles";
            ocrToggles.Size = new Size(464, 31);
            ocrToggles.TabIndex = 14;
            // 
            // ocrCharacterBoxes
            // 
            ocrCharacterBoxes.AutoSize = true;
            ocrCharacterBoxes.Location = new Point(3, 6);
            ocrCharacterBoxes.Margin = new Padding(3, 6, 13, 4);
            ocrCharacterBoxes.Name = "ocrCharacterBoxes";
            ocrCharacterBoxes.Size = new Size(99, 21);
            ocrCharacterBoxes.TabIndex = 0;
            ocrCharacterBoxes.Text = "生成单字坐标";
            ocrCharacterBoxes.UseVisualStyleBackColor = true;
            // 
            // ocrNativeVisualization
            // 
            ocrNativeVisualization.AutoSize = true;
            ocrNativeVisualization.Checked = true;
            ocrNativeVisualization.CheckState = CheckState.Checked;
            ocrNativeVisualization.Location = new Point(118, 6);
            ocrNativeVisualization.Margin = new Padding(3, 6, 13, 4);
            ocrNativeVisualization.Name = "ocrNativeVisualization";
            ocrNativeVisualization.Size = new Size(123, 21);
            ocrNativeVisualization.TabIndex = 1;
            ocrNativeVisualization.Text = "保存引擎可视化图";
            ocrNativeVisualization.UseVisualStyleBackColor = true;
            // 
            // ocrSetting1B
            // 
            ocrSetting1B.Anchor = AnchorStyles.Right;
            ocrSetting1B.AutoSize = true;
            ocrSetting1B.ForeColor = Color.FromArgb(71, 85, 105);
            ocrSetting1B.Location = new Point(513, 8);
            ocrSetting1B.Margin = new Padding(4, 0, 8, 0);
            ocrSetting1B.Name = "ocrSetting1B";
            ocrSetting1B.Size = new Size(60, 17);
            ocrSetting1B.TabIndex = 6;
            ocrSetting1B.Text = "CPU 线程";
            ocrSetting1B.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ocrThreads
            // 
            ocrThreads.Anchor = AnchorStyles.Left;
            ocrThreads.Location = new Point(584, 5);
            ocrThreads.Margin = new Padding(3, 4, 5, 4);
            ocrThreads.Name = "ocrThreads";
            ocrThreads.Size = new Size(69, 23);
            ocrThreads.TabIndex = 7;
            ocrThreads.Value = new decimal(new int[] { 8, 0, 0, 0 });
            // 
            // ocrSetting2A
            // 
            ocrSetting2A.Anchor = AnchorStyles.Right;
            ocrSetting2A.AutoSize = true;
            ocrSetting2A.ForeColor = Color.FromArgb(71, 85, 105);
            ocrSetting2A.Location = new Point(261, 40);
            ocrSetting2A.Margin = new Padding(4, 0, 8, 0);
            ocrSetting2A.Name = "ocrSetting2A";
            ocrSetting2A.Size = new Size(84, 17);
            ocrSetting2A.TabIndex = 8;
            ocrSetting2A.Text = "内存上限(MB)";
            ocrSetting2A.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ocrMemory
            // 
            ocrMemory.Anchor = AnchorStyles.Left;
            ocrMemory.Location = new Point(356, 37);
            ocrMemory.Margin = new Padding(3, 4, 5, 4);
            ocrMemory.Maximum = new decimal(new int[] { 8000, 0, 0, 0 });
            ocrMemory.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            ocrMemory.Name = "ocrMemory";
            ocrMemory.Size = new Size(65, 23);
            ocrMemory.TabIndex = 9;
            // 
            // ocrSetting2B
            // 
            ocrSetting2B.Anchor = AnchorStyles.Right;
            ocrSetting2B.AutoSize = true;
            ocrSetting2B.ForeColor = Color.FromArgb(71, 85, 105);
            ocrSetting2B.Location = new Point(529, 40);
            ocrSetting2B.Margin = new Padding(4, 0, 8, 0);
            ocrSetting2B.Name = "ocrSetting2B";
            ocrSetting2B.Size = new Size(44, 17);
            ocrSetting2B.TabIndex = 10;
            ocrSetting2B.Text = "实例数";
            ocrSetting2B.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ocrInstances
            // 
            ocrInstances.Anchor = AnchorStyles.Left;
            ocrInstances.Location = new Point(584, 37);
            ocrInstances.Margin = new Padding(3, 4, 5, 4);
            ocrInstances.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            ocrInstances.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            ocrInstances.Name = "ocrInstances";
            ocrInstances.Size = new Size(69, 23);
            ocrInstances.TabIndex = 11;
            ocrInstances.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // ocrActions
            // 
            ocrActions.AutoSize = true;
            ocrActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ocrActions.BackColor = Color.White;
            ocrActions.Controls.Add(ocrActionButtons);
            ocrActions.Dock = DockStyle.Fill;
            ocrActions.Location = new Point(749, 0);
            ocrActions.Margin = new Padding(0);
            ocrActions.Name = "ocrActions";
            ocrActions.Padding = new Padding(10, 8, 10, 8);
            ocrActions.Size = new Size(479, 140);
            ocrActions.TabIndex = 1;
            ocrActions.TabStop = false;
            ocrActions.Text = "操作";
            // 
            // ocrActionButtons
            // 
            ocrActionButtons.AutoSize = true;
            ocrActionButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ocrActionButtons.ColumnCount = 3;
            ocrActionButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 147F));
            ocrActionButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 139F));
            ocrActionButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 101F));
            ocrActionButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            ocrActionButtons.Controls.Add(ocrInitialize, 0, 0);
            ocrActionButtons.Controls.Add(ocrRelease, 1, 0);
            ocrActionButtons.Controls.Add(ocrOpen, 0, 1);
            ocrActionButtons.Controls.Add(ocrPaste, 1, 1);
            ocrActionButtons.Controls.Add(ocrClear, 2, 1);
            ocrActionButtons.Controls.Add(ocrRun, 0, 2);
            ocrActionButtons.Controls.Add(ocrStop, 1, 2);
            ocrActionButtons.Dock = DockStyle.Fill;
            ocrActionButtons.Location = new Point(10, 24);
            ocrActionButtons.Margin = new Padding(0);
            ocrActionButtons.Name = "ocrActionButtons";
            ocrActionButtons.RowCount = 3;
            ocrActionButtons.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            ocrActionButtons.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            ocrActionButtons.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            ocrActionButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ocrActionButtons.Size = new Size(459, 108);
            ocrActionButtons.TabIndex = 0;
            ocrActionButtons.ClientSizeChanged += ActionGrid_ClientSizeChanged;
            // 
            // ocrInitialize
            // 
            ocrInitialize.BackColor = Color.FromArgb(248, 250, 252);
            ocrInitialize.Dock = DockStyle.Fill;
            ocrInitialize.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            ocrInitialize.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
            ocrInitialize.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            ocrInitialize.FlatStyle = FlatStyle.Flat;
            ocrInitialize.ForeColor = Color.FromArgb(30, 41, 59);
            ocrInitialize.Location = new Point(3, 3);
            ocrInitialize.Name = "ocrInitialize";
            ocrInitialize.Size = new Size(141, 30);
            ocrInitialize.TabIndex = 0;
            ocrInitialize.Text = "初始化 OCR";
            ocrInitialize.UseVisualStyleBackColor = false;
            ocrInitialize.Click += ocrInitialize_Click;
            // 
            // ocrRelease
            // 
            ocrRelease.BackColor = Color.FromArgb(248, 250, 252);
            ocrRelease.Dock = DockStyle.Fill;
            ocrRelease.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            ocrRelease.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
            ocrRelease.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            ocrRelease.FlatStyle = FlatStyle.Flat;
            ocrRelease.ForeColor = Color.FromArgb(30, 41, 59);
            ocrRelease.Location = new Point(150, 3);
            ocrRelease.Name = "ocrRelease";
            ocrRelease.Size = new Size(133, 30);
            ocrRelease.TabIndex = 1;
            ocrRelease.Text = "释放 OCR";
            ocrRelease.UseVisualStyleBackColor = false;
            ocrRelease.Click += ocrRelease_Click;
            // 
            // ocrOpen
            // 
            ocrOpen.BackColor = Color.FromArgb(248, 250, 252);
            ocrOpen.Dock = DockStyle.Fill;
            ocrOpen.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            ocrOpen.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
            ocrOpen.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            ocrOpen.FlatStyle = FlatStyle.Flat;
            ocrOpen.ForeColor = Color.FromArgb(30, 41, 59);
            ocrOpen.Location = new Point(3, 39);
            ocrOpen.Name = "ocrOpen";
            ocrOpen.Size = new Size(141, 30);
            ocrOpen.TabIndex = 2;
            ocrOpen.Text = "打开图片";
            ocrOpen.UseVisualStyleBackColor = false;
            ocrOpen.Click += ocrOpen_Click;
            // 
            // ocrPaste
            // 
            ocrPaste.BackColor = Color.FromArgb(248, 250, 252);
            ocrPaste.Dock = DockStyle.Fill;
            ocrPaste.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            ocrPaste.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
            ocrPaste.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            ocrPaste.FlatStyle = FlatStyle.Flat;
            ocrPaste.ForeColor = Color.FromArgb(30, 41, 59);
            ocrPaste.Location = new Point(150, 39);
            ocrPaste.Name = "ocrPaste";
            ocrPaste.Size = new Size(133, 30);
            ocrPaste.TabIndex = 3;
            ocrPaste.Text = "粘贴图片";
            ocrPaste.UseVisualStyleBackColor = false;
            ocrPaste.Click += ocrPaste_Click;
            // 
            // ocrClear
            // 
            ocrClear.BackColor = Color.FromArgb(248, 250, 252);
            ocrClear.Dock = DockStyle.Fill;
            ocrClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            ocrClear.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
            ocrClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            ocrClear.FlatStyle = FlatStyle.Flat;
            ocrClear.ForeColor = Color.FromArgb(30, 41, 59);
            ocrClear.Location = new Point(289, 39);
            ocrClear.Name = "ocrClear";
            ocrClear.Size = new Size(167, 30);
            ocrClear.TabIndex = 4;
            ocrClear.Text = "清空列表";
            ocrClear.UseVisualStyleBackColor = false;
            ocrClear.Click += ocrClear_Click;
            // 
            // ocrRun
            // 
            ocrRun.BackColor = Color.FromArgb(29, 78, 216);
            ocrRun.Dock = DockStyle.Fill;
            ocrRun.FlatAppearance.BorderColor = Color.FromArgb(29, 78, 216);
            ocrRun.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 58, 138);
            ocrRun.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
            ocrRun.FlatStyle = FlatStyle.Flat;
            ocrRun.ForeColor = Color.FromArgb(255, 255, 255);
            ocrRun.Location = new Point(3, 75);
            ocrRun.Name = "ocrRun";
            ocrRun.Size = new Size(141, 30);
            ocrRun.TabIndex = 5;
            ocrRun.Text = "开始识别";
            ocrRun.UseVisualStyleBackColor = false;
            ocrRun.Click += ocrRun_Click;
            // 
            // ocrStop
            // 
            ocrStop.BackColor = Color.FromArgb(255, 247, 237);
            ocrStop.Dock = DockStyle.Fill;
            ocrStop.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            ocrStop.FlatAppearance.MouseDownBackColor = Color.FromArgb(254, 215, 170);
            ocrStop.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 237, 213);
            ocrStop.FlatStyle = FlatStyle.Flat;
            ocrStop.ForeColor = Color.FromArgb(154, 52, 18);
            ocrStop.Location = new Point(150, 75);
            ocrStop.Name = "ocrStop";
            ocrStop.Size = new Size(133, 30);
            ocrStop.TabIndex = 6;
            ocrStop.Text = "停止批次";
            ocrStop.UseVisualStyleBackColor = false;
            ocrStop.Click += ocrStop_Click;
            // 
            // ocrSplit
            // 
            ocrSplit.BackColor = Color.FromArgb(243, 246, 250);
            ocrSplit.Dock = DockStyle.Fill;
            ocrSplit.FixedPanel = FixedPanel.Panel1;
            ocrSplit.Location = new Point(3, 151);
            ocrSplit.Name = "ocrSplit";
            // 
            // ocrSplit.Panel1
            // 
            ocrSplit.Panel1.BackColor = Color.White;
            ocrSplit.Panel1.Controls.Add(ocrFiles);
            ocrSplit.Panel1MinSize = 115;
            // 
            // ocrSplit.Panel2
            // 
            ocrSplit.Panel2.BackColor = Color.White;
            ocrSplit.Panel2.Controls.Add(ocrContentSplit);
            ocrSplit.Panel2MinSize = 380;
            ocrSplit.Size = new Size(1222, 511);
            ocrSplit.SplitterDistance = 175;
            ocrSplit.SplitterWidth = 7;
            ocrSplit.TabIndex = 1;
            // 
            // ocrFiles
            // 
            ocrFiles.AccessibleName = "待识别图片";
            ocrFiles.AllowDrop = true;
            ocrFiles.BorderStyle = BorderStyle.None;
            ocrFiles.Columns.AddRange(new ColumnHeader[] { ocrFileColumn, ocrStatusColumn });
            ocrFiles.Dock = DockStyle.Fill;
            ocrFiles.FullRowSelect = true;
            ocrFiles.Location = new Point(0, 0);
            ocrFiles.MultiSelect = false;
            ocrFiles.Name = "ocrFiles";
            ocrFiles.ShowItemToolTips = true;
            ocrFiles.Size = new Size(175, 511);
            ocrFiles.TabIndex = 0;
            ocrFiles.UseCompatibleStateImageBehavior = false;
            ocrFiles.View = View.Details;
            ocrFiles.SelectedIndexChanged += ocrFiles_SelectedIndexChanged;
            ocrFiles.ClientSizeChanged += ocrFiles_ClientSizeChanged;
            ocrFiles.DragDrop += ocr_DragDrop;
            ocrFiles.DragEnter += Image_DragEnter;
            // 
            // ocrFileColumn
            // 
            ocrFileColumn.Text = "图片";
            ocrFileColumn.Width = 95;
            // 
            // ocrStatusColumn
            // 
            ocrStatusColumn.Text = "状态";
            ocrStatusColumn.Width = 70;
            // 
            // ocrContentSplit
            // 
            ocrContentSplit.BackColor = Color.FromArgb(243, 246, 250);
            ocrContentSplit.Dock = DockStyle.Fill;
            ocrContentSplit.Location = new Point(0, 0);
            ocrContentSplit.Name = "ocrContentSplit";
            // 
            // ocrContentSplit.Panel1
            // 
            ocrContentSplit.Panel1.BackColor = Color.White;
            ocrContentSplit.Panel1.Controls.Add(ocrPreviewArea);
            ocrContentSplit.Panel1.Controls.Add(ocrPreviewTools);
            ocrContentSplit.Panel1MinSize = 130;
            // 
            // ocrContentSplit.Panel2
            // 
            ocrContentSplit.Panel2.BackColor = Color.White;
            ocrContentSplit.Panel2.Controls.Add(ocrResultTabs);
            ocrContentSplit.Panel2.Controls.Add(ocrResultTools);
            ocrContentSplit.Panel2MinSize = 180;
            ocrContentSplit.Size = new Size(1040, 511);
            ocrContentSplit.SplitterDistance = 503;
            ocrContentSplit.SplitterWidth = 7;
            ocrContentSplit.TabIndex = 0;
            // 
            // ocrPreviewArea
            // 
            ocrPreviewArea.AllowDrop = true;
            ocrPreviewArea.AutoScroll = true;
            ocrPreviewArea.BackColor = Color.FromArgb(243, 246, 250);
            ocrPreviewArea.Controls.Add(ocrPreview);
            ocrPreviewArea.Controls.Add(ocrPreviewHint);
            ocrPreviewArea.Dock = DockStyle.Fill;
            ocrPreviewArea.Location = new Point(0, 41);
            ocrPreviewArea.Name = "ocrPreviewArea";
            ocrPreviewArea.Size = new Size(503, 470);
            ocrPreviewArea.TabIndex = 0;
            ocrPreviewArea.DragDrop += ocr_DragDrop;
            ocrPreviewArea.DragEnter += Image_DragEnter;
            ocrPreviewArea.Resize += ocrPreviewArea_Resize;
            // 
            // ocrPreview
            // 
            ocrPreview.AccessibleName = "图片预览";
            ocrPreview.AllowDrop = true;
            ocrPreview.Location = new Point(0, 0);
            ocrPreview.Name = "ocrPreview";
            ocrPreview.Size = new Size(100, 50);
            ocrPreview.SizeMode = PictureBoxSizeMode.Zoom;
            ocrPreview.TabIndex = 0;
            ocrPreview.TabStop = false;
            ocrPreview.Visible = false;
            ocrPreview.DragDrop += ocr_DragDrop;
            ocrPreview.DragEnter += Image_DragEnter;
            ocrPreview.Paint += ocrPreview_Paint;
            // 
            // ocrPreviewHint
            // 
            ocrPreviewHint.AllowDrop = true;
            ocrPreviewHint.Dock = DockStyle.Fill;
            ocrPreviewHint.ForeColor = Color.FromArgb(71, 85, 105);
            ocrPreviewHint.Location = new Point(0, 0);
            ocrPreviewHint.Name = "ocrPreviewHint";
            ocrPreviewHint.Size = new Size(503, 470);
            ocrPreviewHint.TabIndex = 1;
            ocrPreviewHint.Text = "打开、拖入或粘贴图片";
            ocrPreviewHint.TextAlign = ContentAlignment.MiddleCenter;
            ocrPreviewHint.DragDrop += ocr_DragDrop;
            ocrPreviewHint.DragEnter += Image_DragEnter;
            // 
            // ocrPreviewTools
            // 
            ocrPreviewTools.AutoSize = true;
            ocrPreviewTools.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ocrPreviewTools.BackColor = Color.White;
            ocrPreviewTools.Controls.Add(ocrPreviewLabel);
            ocrPreviewTools.Controls.Add(ocrOverlay);
            ocrPreviewTools.Controls.Add(ocrZoom);
            ocrPreviewTools.Dock = DockStyle.Top;
            ocrPreviewTools.Location = new Point(0, 0);
            ocrPreviewTools.Margin = new Padding(0);
            ocrPreviewTools.Name = "ocrPreviewTools";
            ocrPreviewTools.Padding = new Padding(4);
            ocrPreviewTools.Size = new Size(503, 41);
            ocrPreviewTools.TabIndex = 1;
            // 
            // ocrPreviewLabel
            // 
            ocrPreviewLabel.Anchor = AnchorStyles.Left;
            ocrPreviewLabel.AutoSize = true;
            ocrPreviewLabel.ForeColor = Color.FromArgb(71, 85, 105);
            ocrPreviewLabel.Location = new Point(8, 12);
            ocrPreviewLabel.Margin = new Padding(4, 0, 8, 0);
            ocrPreviewLabel.Name = "ocrPreviewLabel";
            ocrPreviewLabel.Size = new Size(32, 17);
            ocrPreviewLabel.TabIndex = 0;
            ocrPreviewLabel.Text = "预览";
            ocrPreviewLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ocrOverlay
            // 
            ocrOverlay.Anchor = AnchorStyles.Left;
            ocrOverlay.DropDownStyle = ComboBoxStyle.DropDownList;
            ocrOverlay.Items.AddRange(new object[] { "文字框", "原图", "单字框" });
            ocrOverlay.Location = new Point(51, 8);
            ocrOverlay.Margin = new Padding(3, 4, 10, 4);
            ocrOverlay.Name = "ocrOverlay";
            ocrOverlay.Size = new Size(88, 25);
            ocrOverlay.TabIndex = 1;
            ocrOverlay.SelectedIndexChanged += ocrOverlay_SelectedIndexChanged;
            // 
            // ocrZoom
            // 
            ocrZoom.Anchor = AnchorStyles.Left;
            ocrZoom.DropDownStyle = ComboBoxStyle.DropDownList;
            ocrZoom.Items.AddRange(new object[] { "适应窗口", "100%", "150%", "200%" });
            ocrZoom.Location = new Point(152, 8);
            ocrZoom.Margin = new Padding(3, 4, 10, 4);
            ocrZoom.Name = "ocrZoom";
            ocrZoom.Size = new Size(94, 25);
            ocrZoom.TabIndex = 2;
            ocrZoom.SelectedIndexChanged += ocrZoom_SelectedIndexChanged;
            // 
            // ocrResultTabs
            // 
            ocrResultTabs.Controls.Add(ocrResultTab);
            ocrResultTabs.Controls.Add(ocrJsonTab);
            ocrResultTabs.Controls.Add(ocrLogTab);
            ocrResultTabs.Dock = DockStyle.Fill;
            ocrResultTabs.Location = new Point(0, 0);
            ocrResultTabs.Name = "ocrResultTabs";
            ocrResultTabs.SelectedIndex = 0;
            ocrResultTabs.Size = new Size(530, 465);
            ocrResultTabs.TabIndex = 0;
            ocrResultTabs.SelectedIndexChanged += UpdateStatus;
            // 
            // ocrResultTab
            // 
            ocrResultTab.BackColor = Color.White;
            ocrResultTab.Controls.Add(ocrResult);
            ocrResultTab.Location = new Point(4, 26);
            ocrResultTab.Name = "ocrResultTab";
            ocrResultTab.Padding = new Padding(8);
            ocrResultTab.Size = new Size(522, 435);
            ocrResultTab.TabIndex = 0;
            ocrResultTab.Text = "结果";
            // 
            // ocrResult
            // 
            ocrResult.AccessibleName = "结果";
            ocrResult.BackColor = Color.White;
            ocrResult.BorderStyle = BorderStyle.None;
            ocrResult.Dock = DockStyle.Fill;
            ocrResult.Location = new Point(8, 8);
            ocrResult.MaxLength = 0;
            ocrResult.Multiline = true;
            ocrResult.Name = "ocrResult";
            ocrResult.ReadOnly = true;
            ocrResult.ScrollBars = ScrollBars.Vertical;
            ocrResult.Size = new Size(506, 419);
            ocrResult.TabIndex = 0;
            // 
            // ocrJsonTab
            // 
            ocrJsonTab.BackColor = Color.White;
            ocrJsonTab.Controls.Add(ocrJson);
            ocrJsonTab.Location = new Point(4, 26);
            ocrJsonTab.Name = "ocrJsonTab";
            ocrJsonTab.Padding = new Padding(8);
            ocrJsonTab.Size = new Size(521, 435);
            ocrJsonTab.TabIndex = 1;
            ocrJsonTab.Text = "JSON";
            // 
            // ocrJson
            // 
            ocrJson.AccessibleName = "JSON";
            ocrJson.BackColor = Color.White;
            ocrJson.BorderStyle = BorderStyle.None;
            ocrJson.Dock = DockStyle.Fill;
            ocrJson.Location = new Point(8, 8);
            ocrJson.MaxLength = 0;
            ocrJson.Multiline = true;
            ocrJson.Name = "ocrJson";
            ocrJson.ReadOnly = true;
            ocrJson.ScrollBars = ScrollBars.Both;
            ocrJson.Size = new Size(505, 419);
            ocrJson.TabIndex = 0;
            ocrJson.WordWrap = false;
            // 
            // ocrLogTab
            // 
            ocrLogTab.BackColor = Color.White;
            ocrLogTab.Controls.Add(ocrLog);
            ocrLogTab.Location = new Point(4, 26);
            ocrLogTab.Name = "ocrLogTab";
            ocrLogTab.Padding = new Padding(8);
            ocrLogTab.Size = new Size(521, 435);
            ocrLogTab.TabIndex = 2;
            ocrLogTab.Text = "日志";
            // 
            // ocrLog
            // 
            ocrLog.AccessibleName = "日志";
            ocrLog.BackColor = Color.White;
            ocrLog.BorderStyle = BorderStyle.None;
            ocrLog.Dock = DockStyle.Fill;
            ocrLog.Location = new Point(8, 8);
            ocrLog.MaxLength = 0;
            ocrLog.Multiline = true;
            ocrLog.Name = "ocrLog";
            ocrLog.ReadOnly = true;
            ocrLog.ScrollBars = ScrollBars.Vertical;
            ocrLog.Size = new Size(505, 419);
            ocrLog.TabIndex = 0;
            // 
            // ocrResultTools
            // 
            ocrResultTools.AutoSize = true;
            ocrResultTools.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ocrResultTools.BackColor = Color.White;
            ocrResultTools.Controls.Add(ocrCopy);
            ocrResultTools.Controls.Add(ocrExport);
            ocrResultTools.Dock = DockStyle.Bottom;
            ocrResultTools.Location = new Point(0, 465);
            ocrResultTools.Margin = new Padding(0);
            ocrResultTools.Name = "ocrResultTools";
            ocrResultTools.Padding = new Padding(4);
            ocrResultTools.Size = new Size(530, 46);
            ocrResultTools.TabIndex = 1;
            // 
            // ocrCopy
            // 
            ocrCopy.AutoSize = true;
            ocrCopy.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ocrCopy.BackColor = Color.White;
            ocrCopy.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            ocrCopy.FlatStyle = FlatStyle.Flat;
            ocrCopy.ForeColor = Color.FromArgb(30, 41, 59);
            ocrCopy.Location = new Point(7, 7);
            ocrCopy.Margin = new Padding(3, 3, 5, 3);
            ocrCopy.MinimumSize = new Size(77, 32);
            ocrCopy.Name = "ocrCopy";
            ocrCopy.Padding = new Padding(7, 1, 7, 1);
            ocrCopy.Size = new Size(77, 32);
            ocrCopy.TabIndex = 0;
            ocrCopy.Text = "复制";
            ocrCopy.UseVisualStyleBackColor = false;
            ocrCopy.Click += ocrCopy_Click;
            // 
            // ocrExport
            // 
            ocrExport.AutoSize = true;
            ocrExport.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ocrExport.BackColor = Color.White;
            ocrExport.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            ocrExport.FlatStyle = FlatStyle.Flat;
            ocrExport.ForeColor = Color.FromArgb(30, 41, 59);
            ocrExport.Location = new Point(92, 7);
            ocrExport.Margin = new Padding(3, 3, 5, 3);
            ocrExport.MinimumSize = new Size(77, 32);
            ocrExport.Name = "ocrExport";
            ocrExport.Padding = new Padding(7, 1, 7, 1);
            ocrExport.Size = new Size(77, 32);
            ocrExport.TabIndex = 1;
            ocrExport.Text = "导出";
            ocrExport.UseVisualStyleBackColor = false;
            ocrExport.Click += ocrExport_Click;
            // 
            // yoloTab
            // 
            yoloTab.AllowDrop = true;
            yoloTab.BackColor = Color.FromArgb(243, 246, 250);
            yoloTab.Controls.Add(yoloLayout);
            yoloTab.Location = new Point(4, 26);
            yoloTab.Name = "yoloTab";
            yoloTab.Padding = new Padding(12, 8, 12, 10);
            yoloTab.Size = new Size(1252, 683);
            yoloTab.TabIndex = 1;
            yoloTab.Text = "YOLO";
            yoloTab.DragDrop += yolo_DragDrop;
            yoloTab.DragEnter += Image_DragEnter;
            // 
            // yoloLayout
            // 
            yoloLayout.ColumnCount = 1;
            yoloLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            yoloLayout.Controls.Add(yoloHeader, 0, 0);
            yoloLayout.Controls.Add(yoloSplit, 0, 1);
            yoloLayout.Dock = DockStyle.Fill;
            yoloLayout.Location = new Point(12, 8);
            yoloLayout.Margin = new Padding(0);
            yoloLayout.Name = "yoloLayout";
            yoloLayout.RowCount = 2;
            yoloLayout.RowStyles.Add(new RowStyle());
            yoloLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            yoloLayout.Size = new Size(1228, 665);
            yoloLayout.TabIndex = 0;
            // 
            // yoloHeader
            // 
            yoloHeader.AutoSize = true;
            yoloHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            yoloHeader.ColumnCount = 2;
            yoloHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61F));
            yoloHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39F));
            yoloHeader.Controls.Add(yoloSettings, 0, 0);
            yoloHeader.Controls.Add(yoloActions, 1, 0);
            yoloHeader.Dock = DockStyle.Fill;
            yoloHeader.Location = new Point(0, 0);
            yoloHeader.Margin = new Padding(0, 0, 0, 8);
            yoloHeader.Name = "yoloHeader";
            yoloHeader.RowCount = 1;
            yoloHeader.RowStyles.Add(new RowStyle());
            yoloHeader.Size = new Size(1228, 163);
            yoloHeader.TabIndex = 0;
            // 
            // yoloSettings
            // 
            yoloSettings.AutoSize = true;
            yoloSettings.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            yoloSettings.BackColor = Color.White;
            yoloSettings.Controls.Add(yoloSettingsLayout);
            yoloSettings.Dock = DockStyle.Fill;
            yoloSettings.Location = new Point(0, 0);
            yoloSettings.Margin = new Padding(0, 0, 8, 0);
            yoloSettings.Name = "yoloSettings";
            yoloSettings.Padding = new Padding(10, 8, 10, 8);
            yoloSettings.Size = new Size(741, 163);
            yoloSettings.TabIndex = 0;
            yoloSettings.TabStop = false;
            yoloSettings.Text = "识别设置";
            // 
            // yoloSettingsLayout
            // 
            yoloSettingsLayout.AutoSize = true;
            yoloSettingsLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            yoloSettingsLayout.ColumnCount = 5;
            yoloSettingsLayout.ColumnStyles.Add(new ColumnStyle());
            yoloSettingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            yoloSettingsLayout.ColumnStyles.Add(new ColumnStyle());
            yoloSettingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            yoloSettingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 138F));
            yoloSettingsLayout.Controls.Add(yoloFileSelectors, 0, 0);
            yoloSettingsLayout.Controls.Add(yoloSetting1A, 0, 1);
            yoloSettingsLayout.Controls.Add(yoloModel, 1, 1);
            yoloSettingsLayout.Controls.Add(yoloSetting1B, 2, 1);
            yoloSettingsLayout.Controls.Add(yoloDevice, 3, 1);
            yoloSettingsLayout.Controls.Add(yoloSetting2A, 0, 2);
            yoloSettingsLayout.Controls.Add(yoloGpuId, 1, 2);
            yoloSettingsLayout.Controls.Add(yoloSetting2B, 2, 2);
            yoloSettingsLayout.Controls.Add(yoloThreads, 3, 2);
            yoloSettingsLayout.Controls.Add(yoloSetting3A, 0, 3);
            yoloSettingsLayout.Controls.Add(yoloConfidence, 1, 3);
            yoloSettingsLayout.Controls.Add(yoloSetting3B, 2, 3);
            yoloSettingsLayout.Controls.Add(yoloIou, 3, 3);
            yoloSettingsLayout.Controls.Add(yoloTensor, 4, 1);
            yoloSettingsLayout.Controls.Add(yoloNativeVisualization, 4, 2);
            yoloSettingsLayout.Controls.Add(yoloNativeLog, 4, 3);
            yoloSettingsLayout.Dock = DockStyle.Fill;
            yoloSettingsLayout.Location = new Point(10, 24);
            yoloSettingsLayout.Margin = new Padding(0);
            yoloSettingsLayout.Name = "yoloSettingsLayout";
            yoloSettingsLayout.RowCount = 4;
            yoloSettingsLayout.RowStyles.Add(new RowStyle());
            yoloSettingsLayout.RowStyles.Add(new RowStyle());
            yoloSettingsLayout.RowStyles.Add(new RowStyle());
            yoloSettingsLayout.RowStyles.Add(new RowStyle());
            yoloSettingsLayout.Size = new Size(721, 131);
            yoloSettingsLayout.TabIndex = 0;
            // 
            // yoloFileSelectors
            //
            yoloSettingsLayout.SetColumnSpan(yoloFileSelectors, 5);
            yoloFileSelectors.AutoSize = true;
            yoloFileSelectors.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            yoloFileSelectors.ColumnCount = 4;
            yoloFileSelectors.ColumnStyles.Add(new ColumnStyle());
            yoloFileSelectors.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            yoloFileSelectors.ColumnStyles.Add(new ColumnStyle());
            yoloFileSelectors.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            yoloFileSelectors.Controls.Add(yoloModelButton, 0, 0);
            yoloFileSelectors.Controls.Add(yoloModelFileName, 1, 0);
            yoloFileSelectors.Controls.Add(yoloClassNamesButton, 2, 0);
            yoloFileSelectors.Controls.Add(yoloClassNamesFileName, 3, 0);
            yoloFileSelectors.Dock = DockStyle.Fill;
            yoloFileSelectors.Margin = new Padding(0);
            yoloFileSelectors.Name = "yoloFileSelectors";
            yoloFileSelectors.RowCount = 1;
            yoloFileSelectors.RowStyles.Add(new RowStyle());
            yoloFileSelectors.TabIndex = 0;
            //
            // yoloModelButton
            //
            yoloModelButton.BackColor = Color.FromArgb(248, 250, 252);
            yoloModelButton.AutoSize = true;
            yoloModelButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            yoloModelButton.Dock = DockStyle.Fill;
            yoloModelButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            yoloModelButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
            yoloModelButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            yoloModelButton.FlatStyle = FlatStyle.Flat;
            yoloModelButton.ForeColor = Color.FromArgb(30, 41, 59);
            yoloModelButton.MinimumSize = new Size(88, 28);
            yoloModelButton.Name = "yoloModelButton";
            yoloModelButton.Padding = new Padding(5, 0, 5, 0);
            yoloModelButton.TabIndex = 0;
            yoloModelButton.Text = "选择模型";
            yoloModelButton.UseVisualStyleBackColor = false;
            yoloModelButton.Click += yoloModelButton_Click;
            //
            // yoloModelFileName
            //
            yoloModelFileName.AccessibleName = "已选 YOLO 模型文件";
            yoloModelFileName.AutoEllipsis = true;
            yoloModelFileName.Dock = DockStyle.Fill;
            yoloModelFileName.Margin = new Padding(4, 0, 10, 0);
            yoloModelFileName.Name = "yoloModelFileName";
            yoloModelFileName.Text = "未选择";
            yoloModelFileName.TextAlign = ContentAlignment.MiddleLeft;
            yoloModelFileName.UseMnemonic = false;
            //
            // yoloClassNamesButton
            //
            yoloClassNamesButton.AutoSize = true;
            yoloClassNamesButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            yoloClassNamesButton.BackColor = Color.FromArgb(248, 250, 252);
            yoloClassNamesButton.Dock = DockStyle.Fill;
            yoloClassNamesButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            yoloClassNamesButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
            yoloClassNamesButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            yoloClassNamesButton.FlatStyle = FlatStyle.Flat;
            yoloClassNamesButton.ForeColor = Color.FromArgb(30, 41, 59);
            yoloClassNamesButton.MinimumSize = new Size(112, 28);
            yoloClassNamesButton.Name = "yoloClassNamesButton";
            yoloClassNamesButton.Padding = new Padding(5, 0, 5, 0);
            yoloClassNamesButton.TabIndex = 1;
            yoloClassNamesButton.Text = "选择类别名文件";
            yoloClassNamesButton.UseVisualStyleBackColor = false;
            yoloClassNamesButton.Click += yoloClassNamesButton_Click;
            //
            // yoloClassNamesFileName
            //
            yoloClassNamesFileName.AccessibleName = "已选类别名文件";
            yoloClassNamesFileName.AutoEllipsis = true;
            yoloClassNamesFileName.Dock = DockStyle.Fill;
            yoloClassNamesFileName.Margin = new Padding(4, 0, 4, 0);
            yoloClassNamesFileName.Name = "yoloClassNamesFileName";
            yoloClassNamesFileName.Text = "未选择";
            yoloClassNamesFileName.TextAlign = ContentAlignment.MiddleLeft;
            yoloClassNamesFileName.UseMnemonic = false;
            //
            // yoloSetting1A
            // 
            yoloSetting1A.Anchor = AnchorStyles.Right;
            yoloSetting1A.AutoSize = true;
            yoloSetting1A.ForeColor = Color.FromArgb(71, 85, 105);
            yoloSetting1A.Location = new Point(22, 44);
            yoloSetting1A.Margin = new Padding(4, 0, 8, 0);
            yoloSetting1A.Name = "yoloSetting1A";
            yoloSetting1A.Size = new Size(56, 17);
            yoloSetting1A.TabIndex = 2;
            yoloSetting1A.Text = "模型类型";
            yoloSetting1A.TextAlign = ContentAlignment.MiddleRight;
            // 
            // yoloModel
            // 
            yoloModel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            yoloModel.DropDownStyle = ComboBoxStyle.DropDownList;
            yoloModel.Items.AddRange(new object[] { "Detect", "Pose", "Cls", "Seg", "OBB" });
            yoloModel.Location = new Point(89, 40);
            yoloModel.Margin = new Padding(3, 4, 10, 4);
            yoloModel.Name = "yoloModel";
            yoloModel.Size = new Size(208, 25);
            yoloModel.TabIndex = 3;
            // 
            // yoloSetting1B
            // 
            yoloSetting1B.Anchor = AnchorStyles.Right;
            yoloSetting1B.AutoSize = true;
            yoloSetting1B.ForeColor = Color.FromArgb(71, 85, 105);
            yoloSetting1B.Location = new Point(339, 44);
            yoloSetting1B.Margin = new Padding(4, 0, 8, 0);
            yoloSetting1B.Name = "yoloSetting1B";
            yoloSetting1B.Size = new Size(32, 17);
            yoloSetting1B.TabIndex = 4;
            yoloSetting1B.Text = "设备";
            yoloSetting1B.TextAlign = ContentAlignment.MiddleRight;
            // 
            // yoloDevice
            // 
            yoloDevice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            yoloDevice.DropDownStyle = ComboBoxStyle.DropDownList;
            yoloDevice.Items.AddRange(new object[] { "CPU", "GPU" });
            yoloDevice.Location = new Point(382, 40);
            yoloDevice.Margin = new Padding(3, 4, 10, 4);
            yoloDevice.Name = "yoloDevice";
            yoloDevice.Size = new Size(191, 25);
            yoloDevice.TabIndex = 5;
            yoloDevice.SelectedIndexChanged += UpdateStatus;
            // 
            // yoloSetting2A
            // 
            yoloSetting2A.Anchor = AnchorStyles.Right;
            yoloSetting2A.AutoSize = true;
            yoloSetting2A.ForeColor = Color.FromArgb(71, 85, 105);
            yoloSetting2A.Location = new Point(28, 76);
            yoloSetting2A.Margin = new Padding(4, 0, 8, 0);
            yoloSetting2A.Name = "yoloSetting2A";
            yoloSetting2A.Size = new Size(50, 17);
            yoloSetting2A.TabIndex = 6;
            yoloSetting2A.Text = "GPU ID";
            yoloSetting2A.TextAlign = ContentAlignment.MiddleRight;
            // 
            // yoloGpuId
            // 
            yoloGpuId.Anchor = AnchorStyles.Left;
            yoloGpuId.Location = new Point(89, 73);
            yoloGpuId.Margin = new Padding(3, 4, 10, 4);
            yoloGpuId.Maximum = new decimal(new int[] { 16, 0, 0, 0 });
            yoloGpuId.Name = "yoloGpuId";
            yoloGpuId.Size = new Size(75, 23);
            yoloGpuId.TabIndex = 7;
            // 
            // yoloSetting2B
            // 
            yoloSetting2B.Anchor = AnchorStyles.Right;
            yoloSetting2B.AutoSize = true;
            yoloSetting2B.ForeColor = Color.FromArgb(71, 85, 105);
            yoloSetting2B.Location = new Point(311, 76);
            yoloSetting2B.Margin = new Padding(4, 0, 8, 0);
            yoloSetting2B.Name = "yoloSetting2B";
            yoloSetting2B.Size = new Size(60, 17);
            yoloSetting2B.TabIndex = 8;
            yoloSetting2B.Text = "CPU 线程";
            yoloSetting2B.TextAlign = ContentAlignment.MiddleRight;
            // 
            // yoloThreads
            // 
            yoloThreads.Anchor = AnchorStyles.Left;
            yoloThreads.Location = new Point(382, 73);
            yoloThreads.Margin = new Padding(3, 4, 10, 4);
            yoloThreads.Maximum = new decimal(new int[] { 128, 0, 0, 0 });
            yoloThreads.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            yoloThreads.Name = "yoloThreads";
            yoloThreads.Size = new Size(75, 23);
            yoloThreads.TabIndex = 9;
            yoloThreads.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // yoloSetting3A
            // 
            yoloSetting3A.Anchor = AnchorStyles.Right;
            yoloSetting3A.AutoSize = true;
            yoloSetting3A.ForeColor = Color.FromArgb(71, 85, 105);
            yoloSetting3A.Location = new Point(34, 107);
            yoloSetting3A.Margin = new Padding(4, 0, 8, 0);
            yoloSetting3A.Name = "yoloSetting3A";
            yoloSetting3A.Size = new Size(44, 17);
            yoloSetting3A.TabIndex = 10;
            yoloSetting3A.Text = "置信度";
            yoloSetting3A.TextAlign = ContentAlignment.MiddleRight;
            // 
            // yoloConfidence
            // 
            yoloConfidence.Anchor = AnchorStyles.Left;
            yoloConfidence.DecimalPlaces = 2;
            yoloConfidence.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            yoloConfidence.Location = new Point(89, 104);
            yoloConfidence.Margin = new Padding(3, 4, 10, 4);
            yoloConfidence.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            yoloConfidence.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            yoloConfidence.Name = "yoloConfidence";
            yoloConfidence.Size = new Size(75, 23);
            yoloConfidence.TabIndex = 11;
            yoloConfidence.Value = new decimal(new int[] { 25, 0, 0, 131072 });
            // 
            // yoloSetting3B
            // 
            yoloSetting3B.Anchor = AnchorStyles.Right;
            yoloSetting3B.AutoSize = true;
            yoloSetting3B.ForeColor = Color.FromArgb(71, 85, 105);
            yoloSetting3B.Location = new Point(342, 107);
            yoloSetting3B.Margin = new Padding(4, 0, 8, 0);
            yoloSetting3B.Name = "yoloSetting3B";
            yoloSetting3B.Size = new Size(29, 17);
            yoloSetting3B.TabIndex = 12;
            yoloSetting3B.Text = "IoU";
            yoloSetting3B.TextAlign = ContentAlignment.MiddleRight;
            // 
            // yoloIou
            // 
            yoloIou.Anchor = AnchorStyles.Left;
            yoloIou.DecimalPlaces = 2;
            yoloIou.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            yoloIou.Location = new Point(382, 104);
            yoloIou.Margin = new Padding(3, 4, 10, 4);
            yoloIou.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            yoloIou.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            yoloIou.Name = "yoloIou";
            yoloIou.Size = new Size(75, 23);
            yoloIou.TabIndex = 13;
            yoloIou.Value = new decimal(new int[] { 45, 0, 0, 131072 });
            // 
            // yoloTensor
            // 
            yoloTensor.Anchor = AnchorStyles.Left;
            yoloTensor.AutoSize = true;
            yoloTensor.Location = new Point(586, 42);
            yoloTensor.Margin = new Padding(3, 4, 5, 4);
            yoloTensor.Name = "yoloTensor";
            yoloTensor.Size = new Size(95, 21);
            yoloTensor.TabIndex = 14;
            yoloTensor.Text = "Tensor 诊断";
            yoloTensor.UseVisualStyleBackColor = true;
            // 
            // yoloNativeVisualization
            // 
            yoloNativeVisualization.Anchor = AnchorStyles.Left;
            yoloNativeVisualization.AutoSize = true;
            yoloNativeVisualization.Checked = true;
            yoloNativeVisualization.CheckState = CheckState.Checked;
            yoloNativeVisualization.Location = new Point(586, 74);
            yoloNativeVisualization.Margin = new Padding(3, 4, 5, 4);
            yoloNativeVisualization.Name = "yoloNativeVisualization";
            yoloNativeVisualization.Size = new Size(123, 21);
            yoloNativeVisualization.TabIndex = 15;
            yoloNativeVisualization.Text = "保存引擎可视化图";
            yoloNativeVisualization.UseVisualStyleBackColor = true;
            // 
            // yoloNativeLog
            // 
            yoloNativeLog.Anchor = AnchorStyles.Left;
            yoloNativeLog.AutoSize = true;
            yoloNativeLog.Location = new Point(586, 105);
            yoloNativeLog.Margin = new Padding(3, 4, 5, 4);
            yoloNativeLog.Name = "yoloNativeLog";
            yoloNativeLog.Size = new Size(75, 21);
            yoloNativeLog.TabIndex = 16;
            yoloNativeLog.Text = "引擎日志";
            yoloNativeLog.UseVisualStyleBackColor = true;
            // 
            // yoloActions
            // 
            yoloActions.AutoSize = true;
            yoloActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            yoloActions.BackColor = Color.White;
            yoloActions.Controls.Add(yoloActionButtons);
            yoloActions.Dock = DockStyle.Fill;
            yoloActions.Location = new Point(749, 0);
            yoloActions.Margin = new Padding(0);
            yoloActions.Name = "yoloActions";
            yoloActions.Padding = new Padding(10, 8, 10, 8);
            yoloActions.Size = new Size(479, 163);
            yoloActions.TabIndex = 1;
            yoloActions.TabStop = false;
            yoloActions.Text = "操作";
            // 
            // yoloActionButtons
            // 
            yoloActionButtons.AutoSize = true;
            yoloActionButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            yoloActionButtons.CausesValidation = false;
            yoloActionButtons.ColumnCount = 3;
            yoloActionButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 151F));
            yoloActionButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 131F));
            yoloActionButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));
            yoloActionButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            yoloActionButtons.Controls.Add(yoloInitialize, 0, 0);
            yoloActionButtons.Controls.Add(yoloRelease, 1, 0);
            yoloActionButtons.Controls.Add(yoloOpen, 0, 1);
            yoloActionButtons.Controls.Add(yoloPaste, 1, 1);
            yoloActionButtons.Controls.Add(yoloClear, 2, 1);
            yoloActionButtons.Controls.Add(yoloRun, 0, 2);
            yoloActionButtons.Controls.Add(yoloStop, 1, 2);
            yoloActionButtons.Dock = DockStyle.Fill;
            yoloActionButtons.Location = new Point(10, 24);
            yoloActionButtons.Margin = new Padding(0);
            yoloActionButtons.Name = "yoloActionButtons";
            yoloActionButtons.RowCount = 3;
            yoloActionButtons.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            yoloActionButtons.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            yoloActionButtons.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            yoloActionButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            yoloActionButtons.Size = new Size(459, 131);
            yoloActionButtons.TabIndex = 0;
            yoloActionButtons.ClientSizeChanged += ActionGrid_ClientSizeChanged;
            // 
            // yoloInitialize
            // 
            yoloInitialize.BackColor = Color.FromArgb(248, 250, 252);
            yoloInitialize.Dock = DockStyle.Fill;
            yoloInitialize.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            yoloInitialize.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
            yoloInitialize.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            yoloInitialize.FlatStyle = FlatStyle.Flat;
            yoloInitialize.ForeColor = Color.FromArgb(30, 41, 59);
            yoloInitialize.Location = new Point(3, 3);
            yoloInitialize.Name = "yoloInitialize";
            yoloInitialize.Size = new Size(145, 42);
            yoloInitialize.TabIndex = 0;
            yoloInitialize.Text = "初始化 YOLO";
            yoloInitialize.UseVisualStyleBackColor = false;
            yoloInitialize.Click += yoloInitialize_Click;
            // 
            // yoloRelease
            // 
            yoloRelease.BackColor = Color.FromArgb(248, 250, 252);
            yoloRelease.Dock = DockStyle.Fill;
            yoloRelease.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            yoloRelease.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
            yoloRelease.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            yoloRelease.FlatStyle = FlatStyle.Flat;
            yoloRelease.ForeColor = Color.FromArgb(30, 41, 59);
            yoloRelease.Location = new Point(154, 3);
            yoloRelease.Name = "yoloRelease";
            yoloRelease.Size = new Size(125, 42);
            yoloRelease.TabIndex = 1;
            yoloRelease.Text = "释放 YOLO";
            yoloRelease.UseVisualStyleBackColor = false;
            yoloRelease.Click += yoloRelease_Click;
            // 
            // yoloOpen
            // 
            yoloOpen.BackColor = Color.FromArgb(248, 250, 252);
            yoloOpen.Dock = DockStyle.Fill;
            yoloOpen.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            yoloOpen.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
            yoloOpen.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            yoloOpen.FlatStyle = FlatStyle.Flat;
            yoloOpen.ForeColor = Color.FromArgb(30, 41, 59);
            yoloOpen.Location = new Point(3, 51);
            yoloOpen.Name = "yoloOpen";
            yoloOpen.Size = new Size(145, 32);
            yoloOpen.TabIndex = 2;
            yoloOpen.Text = "打开图片";
            yoloOpen.UseVisualStyleBackColor = false;
            yoloOpen.Click += yoloOpen_Click;
            // 
            // yoloPaste
            // 
            yoloPaste.BackColor = Color.FromArgb(248, 250, 252);
            yoloPaste.Dock = DockStyle.Fill;
            yoloPaste.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            yoloPaste.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
            yoloPaste.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            yoloPaste.FlatStyle = FlatStyle.Flat;
            yoloPaste.ForeColor = Color.FromArgb(30, 41, 59);
            yoloPaste.Location = new Point(154, 51);
            yoloPaste.Name = "yoloPaste";
            yoloPaste.Size = new Size(125, 32);
            yoloPaste.TabIndex = 3;
            yoloPaste.Text = "粘贴图片";
            yoloPaste.UseVisualStyleBackColor = false;
            yoloPaste.Click += yoloPaste_Click;
            // 
            // yoloClear
            // 
            yoloClear.BackColor = Color.FromArgb(248, 250, 252);
            yoloClear.Dock = DockStyle.Fill;
            yoloClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            yoloClear.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 234, 254);
            yoloClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 246, 255);
            yoloClear.FlatStyle = FlatStyle.Flat;
            yoloClear.ForeColor = Color.FromArgb(30, 41, 59);
            yoloClear.Location = new Point(285, 51);
            yoloClear.Name = "yoloClear";
            yoloClear.Size = new Size(171, 32);
            yoloClear.TabIndex = 4;
            yoloClear.Text = "清空列表";
            yoloClear.UseVisualStyleBackColor = false;
            yoloClear.Click += yoloClear_Click;
            // 
            // yoloRun
            // 
            yoloRun.BackColor = Color.FromArgb(29, 78, 216);
            yoloRun.Dock = DockStyle.Fill;
            yoloRun.FlatAppearance.BorderColor = Color.FromArgb(29, 78, 216);
            yoloRun.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 58, 138);
            yoloRun.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 64, 175);
            yoloRun.FlatStyle = FlatStyle.Flat;
            yoloRun.ForeColor = Color.FromArgb(255, 255, 255);
            yoloRun.Location = new Point(3, 89);
            yoloRun.Name = "yoloRun";
            yoloRun.Size = new Size(145, 39);
            yoloRun.TabIndex = 5;
            yoloRun.Text = "开始识别";
            yoloRun.UseVisualStyleBackColor = false;
            yoloRun.Click += yoloRun_Click;
            // 
            // yoloStop
            // 
            yoloStop.BackColor = Color.FromArgb(255, 247, 237);
            yoloStop.Dock = DockStyle.Fill;
            yoloStop.FlatAppearance.BorderColor = Color.FromArgb(253, 186, 116);
            yoloStop.FlatAppearance.MouseDownBackColor = Color.FromArgb(254, 215, 170);
            yoloStop.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 237, 213);
            yoloStop.FlatStyle = FlatStyle.Flat;
            yoloStop.ForeColor = Color.FromArgb(154, 52, 18);
            yoloStop.Location = new Point(154, 89);
            yoloStop.Name = "yoloStop";
            yoloStop.Size = new Size(125, 39);
            yoloStop.TabIndex = 6;
            yoloStop.Text = "停止批次";
            yoloStop.UseVisualStyleBackColor = false;
            yoloStop.Click += yoloStop_Click;
            // 
            // yoloSplit
            // 
            yoloSplit.BackColor = Color.FromArgb(243, 246, 250);
            yoloSplit.Dock = DockStyle.Fill;
            yoloSplit.FixedPanel = FixedPanel.Panel1;
            yoloSplit.Location = new Point(3, 174);
            yoloSplit.Name = "yoloSplit";
            // 
            // yoloSplit.Panel1
            // 
            yoloSplit.Panel1.BackColor = Color.White;
            yoloSplit.Panel1.Controls.Add(yoloFiles);
            yoloSplit.Panel1MinSize = 115;
            // 
            // yoloSplit.Panel2
            // 
            yoloSplit.Panel2.BackColor = Color.White;
            yoloSplit.Panel2.Controls.Add(yoloContentSplit);
            yoloSplit.Panel2MinSize = 380;
            yoloSplit.Size = new Size(1222, 488);
            yoloSplit.SplitterDistance = 175;
            yoloSplit.SplitterWidth = 7;
            yoloSplit.TabIndex = 1;
            // 
            // yoloFiles
            // 
            yoloFiles.AccessibleName = "待识别图片";
            yoloFiles.AllowDrop = true;
            yoloFiles.BorderStyle = BorderStyle.None;
            yoloFiles.Columns.AddRange(new ColumnHeader[] { yoloFileColumn, yoloStatusColumn });
            yoloFiles.Dock = DockStyle.Fill;
            yoloFiles.FullRowSelect = true;
            yoloFiles.Location = new Point(0, 0);
            yoloFiles.MultiSelect = false;
            yoloFiles.Name = "yoloFiles";
            yoloFiles.ShowItemToolTips = true;
            yoloFiles.Size = new Size(175, 488);
            yoloFiles.TabIndex = 0;
            yoloFiles.UseCompatibleStateImageBehavior = false;
            yoloFiles.View = View.Details;
            yoloFiles.SelectedIndexChanged += yoloFiles_SelectedIndexChanged;
            yoloFiles.ClientSizeChanged += yoloFiles_ClientSizeChanged;
            yoloFiles.DragDrop += yolo_DragDrop;
            yoloFiles.DragEnter += Image_DragEnter;
            // 
            // yoloFileColumn
            // 
            yoloFileColumn.Text = "图片";
            yoloFileColumn.Width = 95;
            // 
            // yoloStatusColumn
            // 
            yoloStatusColumn.Text = "状态";
            yoloStatusColumn.Width = 70;
            // 
            // yoloContentSplit
            // 
            yoloContentSplit.BackColor = Color.FromArgb(243, 246, 250);
            yoloContentSplit.Dock = DockStyle.Fill;
            yoloContentSplit.Location = new Point(0, 0);
            yoloContentSplit.Name = "yoloContentSplit";
            // 
            // yoloContentSplit.Panel1
            // 
            yoloContentSplit.Panel1.BackColor = Color.White;
            yoloContentSplit.Panel1.Controls.Add(yoloPreviewArea);
            yoloContentSplit.Panel1.Controls.Add(yoloPreviewTools);
            yoloContentSplit.Panel1MinSize = 130;
            // 
            // yoloContentSplit.Panel2
            // 
            yoloContentSplit.Panel2.BackColor = Color.White;
            yoloContentSplit.Panel2.Controls.Add(yoloResultTabs);
            yoloContentSplit.Panel2.Controls.Add(yoloResultTools);
            yoloContentSplit.Panel2MinSize = 180;
            yoloContentSplit.Size = new Size(1040, 488);
            yoloContentSplit.SplitterDistance = 503;
            yoloContentSplit.SplitterWidth = 7;
            yoloContentSplit.TabIndex = 0;
            // 
            // yoloPreviewArea
            // 
            yoloPreviewArea.AllowDrop = true;
            yoloPreviewArea.AutoScroll = true;
            yoloPreviewArea.BackColor = Color.FromArgb(243, 246, 250);
            yoloPreviewArea.Controls.Add(yoloPreview);
            yoloPreviewArea.Controls.Add(yoloPreviewHint);
            yoloPreviewArea.Dock = DockStyle.Fill;
            yoloPreviewArea.Location = new Point(0, 41);
            yoloPreviewArea.Name = "yoloPreviewArea";
            yoloPreviewArea.Size = new Size(503, 447);
            yoloPreviewArea.TabIndex = 0;
            yoloPreviewArea.DragDrop += yolo_DragDrop;
            yoloPreviewArea.DragEnter += Image_DragEnter;
            yoloPreviewArea.Resize += yoloPreviewArea_Resize;
            // 
            // yoloPreview
            // 
            yoloPreview.AccessibleName = "图片预览";
            yoloPreview.AllowDrop = true;
            yoloPreview.Location = new Point(0, 0);
            yoloPreview.Name = "yoloPreview";
            yoloPreview.Size = new Size(100, 50);
            yoloPreview.SizeMode = PictureBoxSizeMode.Zoom;
            yoloPreview.TabIndex = 0;
            yoloPreview.TabStop = false;
            yoloPreview.Visible = false;
            yoloPreview.DragDrop += yolo_DragDrop;
            yoloPreview.DragEnter += Image_DragEnter;
            yoloPreview.Paint += yoloPreview_Paint;
            // 
            // yoloPreviewHint
            // 
            yoloPreviewHint.AllowDrop = true;
            yoloPreviewHint.Dock = DockStyle.Fill;
            yoloPreviewHint.ForeColor = Color.FromArgb(71, 85, 105);
            yoloPreviewHint.Location = new Point(0, 0);
            yoloPreviewHint.Name = "yoloPreviewHint";
            yoloPreviewHint.Size = new Size(503, 447);
            yoloPreviewHint.TabIndex = 1;
            yoloPreviewHint.Text = "打开、拖入或粘贴图片";
            yoloPreviewHint.TextAlign = ContentAlignment.MiddleCenter;
            yoloPreviewHint.DragDrop += yolo_DragDrop;
            yoloPreviewHint.DragEnter += Image_DragEnter;
            // 
            // yoloPreviewTools
            // 
            yoloPreviewTools.AutoSize = true;
            yoloPreviewTools.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            yoloPreviewTools.BackColor = Color.White;
            yoloPreviewTools.Controls.Add(yoloPreviewLabel);
            yoloPreviewTools.Controls.Add(yoloOverlay);
            yoloPreviewTools.Controls.Add(yoloZoom);
            yoloPreviewTools.Dock = DockStyle.Top;
            yoloPreviewTools.Location = new Point(0, 0);
            yoloPreviewTools.Margin = new Padding(0);
            yoloPreviewTools.Name = "yoloPreviewTools";
            yoloPreviewTools.Padding = new Padding(4);
            yoloPreviewTools.Size = new Size(503, 41);
            yoloPreviewTools.TabIndex = 1;
            // 
            // yoloPreviewLabel
            // 
            yoloPreviewLabel.Anchor = AnchorStyles.Left;
            yoloPreviewLabel.AutoSize = true;
            yoloPreviewLabel.ForeColor = Color.FromArgb(71, 85, 105);
            yoloPreviewLabel.Location = new Point(8, 12);
            yoloPreviewLabel.Margin = new Padding(4, 0, 8, 0);
            yoloPreviewLabel.Name = "yoloPreviewLabel";
            yoloPreviewLabel.Size = new Size(32, 17);
            yoloPreviewLabel.TabIndex = 0;
            yoloPreviewLabel.Text = "预览";
            yoloPreviewLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // yoloOverlay
            // 
            yoloOverlay.Anchor = AnchorStyles.Left;
            yoloOverlay.DropDownStyle = ComboBoxStyle.DropDownList;
            yoloOverlay.Items.AddRange(new object[] { "叠加框", "原图" });
            yoloOverlay.Location = new Point(51, 8);
            yoloOverlay.Margin = new Padding(3, 4, 10, 4);
            yoloOverlay.Name = "yoloOverlay";
            yoloOverlay.Size = new Size(88, 25);
            yoloOverlay.TabIndex = 1;
            yoloOverlay.SelectedIndexChanged += yoloOverlay_SelectedIndexChanged;
            // 
            // yoloZoom
            // 
            yoloZoom.Anchor = AnchorStyles.Left;
            yoloZoom.DropDownStyle = ComboBoxStyle.DropDownList;
            yoloZoom.Items.AddRange(new object[] { "适应窗口", "100%", "150%", "200%" });
            yoloZoom.Location = new Point(152, 8);
            yoloZoom.Margin = new Padding(3, 4, 10, 4);
            yoloZoom.Name = "yoloZoom";
            yoloZoom.Size = new Size(94, 25);
            yoloZoom.TabIndex = 2;
            yoloZoom.SelectedIndexChanged += yoloZoom_SelectedIndexChanged;
            // 
            // yoloResultTabs
            // 
            yoloResultTabs.Controls.Add(yoloResultTab);
            yoloResultTabs.Controls.Add(yoloJsonTab);
            yoloResultTabs.Controls.Add(yoloLogTab);
            yoloResultTabs.Dock = DockStyle.Fill;
            yoloResultTabs.Location = new Point(0, 0);
            yoloResultTabs.Name = "yoloResultTabs";
            yoloResultTabs.SelectedIndex = 0;
            yoloResultTabs.Size = new Size(530, 442);
            yoloResultTabs.TabIndex = 0;
            yoloResultTabs.SelectedIndexChanged += UpdateStatus;
            // 
            // yoloResultTab
            // 
            yoloResultTab.BackColor = Color.White;
            yoloResultTab.Controls.Add(yoloResult);
            yoloResultTab.Location = new Point(4, 26);
            yoloResultTab.Name = "yoloResultTab";
            yoloResultTab.Padding = new Padding(8);
            yoloResultTab.Size = new Size(522, 412);
            yoloResultTab.TabIndex = 0;
            yoloResultTab.Text = "结果";
            // 
            // yoloResult
            // 
            yoloResult.AccessibleName = "结果";
            yoloResult.BackColor = Color.White;
            yoloResult.BorderStyle = BorderStyle.None;
            yoloResult.Dock = DockStyle.Fill;
            yoloResult.Location = new Point(8, 8);
            yoloResult.MaxLength = 0;
            yoloResult.Multiline = true;
            yoloResult.Name = "yoloResult";
            yoloResult.ReadOnly = true;
            yoloResult.ScrollBars = ScrollBars.Vertical;
            yoloResult.Size = new Size(506, 396);
            yoloResult.TabIndex = 0;
            // 
            // yoloJsonTab
            // 
            yoloJsonTab.BackColor = Color.White;
            yoloJsonTab.Controls.Add(yoloJson);
            yoloJsonTab.Location = new Point(4, 26);
            yoloJsonTab.Name = "yoloJsonTab";
            yoloJsonTab.Padding = new Padding(8);
            yoloJsonTab.Size = new Size(521, 412);
            yoloJsonTab.TabIndex = 1;
            yoloJsonTab.Text = "JSON";
            // 
            // yoloJson
            // 
            yoloJson.AccessibleName = "JSON";
            yoloJson.BackColor = Color.White;
            yoloJson.BorderStyle = BorderStyle.None;
            yoloJson.Dock = DockStyle.Fill;
            yoloJson.Location = new Point(8, 8);
            yoloJson.MaxLength = 0;
            yoloJson.Multiline = true;
            yoloJson.Name = "yoloJson";
            yoloJson.ReadOnly = true;
            yoloJson.ScrollBars = ScrollBars.Both;
            yoloJson.Size = new Size(505, 396);
            yoloJson.TabIndex = 0;
            yoloJson.WordWrap = false;
            // 
            // yoloLogTab
            // 
            yoloLogTab.BackColor = Color.White;
            yoloLogTab.Controls.Add(yoloLog);
            yoloLogTab.Location = new Point(4, 26);
            yoloLogTab.Name = "yoloLogTab";
            yoloLogTab.Padding = new Padding(8);
            yoloLogTab.Size = new Size(521, 412);
            yoloLogTab.TabIndex = 2;
            yoloLogTab.Text = "日志";
            // 
            // yoloLog
            // 
            yoloLog.AccessibleName = "日志";
            yoloLog.BackColor = Color.White;
            yoloLog.BorderStyle = BorderStyle.None;
            yoloLog.Dock = DockStyle.Fill;
            yoloLog.Location = new Point(8, 8);
            yoloLog.MaxLength = 0;
            yoloLog.Multiline = true;
            yoloLog.Name = "yoloLog";
            yoloLog.ReadOnly = true;
            yoloLog.ScrollBars = ScrollBars.Vertical;
            yoloLog.Size = new Size(505, 396);
            yoloLog.TabIndex = 0;
            // 
            // yoloResultTools
            // 
            yoloResultTools.AutoSize = true;
            yoloResultTools.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            yoloResultTools.BackColor = Color.White;
            yoloResultTools.Controls.Add(yoloCopy);
            yoloResultTools.Controls.Add(yoloExport);
            yoloResultTools.Dock = DockStyle.Bottom;
            yoloResultTools.Location = new Point(0, 442);
            yoloResultTools.Margin = new Padding(0);
            yoloResultTools.Name = "yoloResultTools";
            yoloResultTools.Padding = new Padding(4);
            yoloResultTools.Size = new Size(530, 46);
            yoloResultTools.TabIndex = 1;
            // 
            // yoloCopy
            // 
            yoloCopy.AutoSize = true;
            yoloCopy.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            yoloCopy.BackColor = Color.White;
            yoloCopy.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            yoloCopy.FlatStyle = FlatStyle.Flat;
            yoloCopy.ForeColor = Color.FromArgb(30, 41, 59);
            yoloCopy.Location = new Point(7, 7);
            yoloCopy.Margin = new Padding(3, 3, 5, 3);
            yoloCopy.MinimumSize = new Size(77, 32);
            yoloCopy.Name = "yoloCopy";
            yoloCopy.Padding = new Padding(7, 1, 7, 1);
            yoloCopy.Size = new Size(77, 32);
            yoloCopy.TabIndex = 0;
            yoloCopy.Text = "复制";
            yoloCopy.UseVisualStyleBackColor = false;
            yoloCopy.Click += yoloCopy_Click;
            // 
            // yoloExport
            // 
            yoloExport.AutoSize = true;
            yoloExport.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            yoloExport.BackColor = Color.White;
            yoloExport.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            yoloExport.FlatStyle = FlatStyle.Flat;
            yoloExport.ForeColor = Color.FromArgb(30, 41, 59);
            yoloExport.Location = new Point(92, 7);
            yoloExport.Margin = new Padding(3, 3, 5, 3);
            yoloExport.MinimumSize = new Size(77, 32);
            yoloExport.Name = "yoloExport";
            yoloExport.Padding = new Padding(7, 1, 7, 1);
            yoloExport.Size = new Size(77, 32);
            yoloExport.TabIndex = 1;
            yoloExport.Text = "导出";
            yoloExport.UseVisualStyleBackColor = false;
            yoloExport.Click += yoloExport_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            ClientSize = new Size(1260, 760);
            Controls.Add(tabs);
            Controls.Add(statusStrip);
            Controls.Add(mainMenu);
            ForeColor = Color.FromArgb(30, 41, 59);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = mainMenu;
            MinimumSize = new Size(790, 580);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CoreOCR识别（后端支持OnnxRuntime、OpenVino、TensorRT）";
            mainMenu.ResumeLayout(false);
            mainMenu.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            tabs.ResumeLayout(false);
            ocrTab.ResumeLayout(false);
            ocrLayout.ResumeLayout(false);
            ocrLayout.PerformLayout();
            ocrHeader.ResumeLayout(false);
            ocrHeader.PerformLayout();
            ocrSettings.ResumeLayout(false);
            ocrSettings.PerformLayout();
            ocrSettingsLayout.ResumeLayout(false);
            ocrSettingsLayout.PerformLayout();
            ((ISupportInitialize)ocrGpuId).EndInit();
            ((ISupportInitialize)ocrRepeat).EndInit();
            ocrToggles.ResumeLayout(false);
            ocrToggles.PerformLayout();
            ((ISupportInitialize)ocrThreads).EndInit();
            ((ISupportInitialize)ocrMemory).EndInit();
            ((ISupportInitialize)ocrInstances).EndInit();
            ocrActions.ResumeLayout(false);
            ocrActions.PerformLayout();
            ocrActionButtons.ResumeLayout(false);
            ocrSplit.Panel1.ResumeLayout(false);
            ocrSplit.Panel2.ResumeLayout(false);
            ((ISupportInitialize)ocrSplit).EndInit();
            ocrSplit.ResumeLayout(false);
            ocrContentSplit.Panel1.ResumeLayout(false);
            ocrContentSplit.Panel1.PerformLayout();
            ocrContentSplit.Panel2.ResumeLayout(false);
            ocrContentSplit.Panel2.PerformLayout();
            ((ISupportInitialize)ocrContentSplit).EndInit();
            ocrContentSplit.ResumeLayout(false);
            ocrPreviewArea.ResumeLayout(false);
            ((ISupportInitialize)ocrPreview).EndInit();
            ocrPreviewTools.ResumeLayout(false);
            ocrPreviewTools.PerformLayout();
            ocrResultTabs.ResumeLayout(false);
            ocrResultTab.ResumeLayout(false);
            ocrResultTab.PerformLayout();
            ocrJsonTab.ResumeLayout(false);
            ocrJsonTab.PerformLayout();
            ocrLogTab.ResumeLayout(false);
            ocrLogTab.PerformLayout();
            ocrResultTools.ResumeLayout(false);
            ocrResultTools.PerformLayout();
            yoloTab.ResumeLayout(false);
            yoloLayout.ResumeLayout(false);
            yoloLayout.PerformLayout();
            yoloHeader.ResumeLayout(false);
            yoloHeader.PerformLayout();
            yoloSettings.ResumeLayout(false);
            yoloSettings.PerformLayout();
            yoloFileSelectors.ResumeLayout(false);
            yoloFileSelectors.PerformLayout();
            yoloSettingsLayout.ResumeLayout(false);
            yoloSettingsLayout.PerformLayout();
            ((ISupportInitialize)yoloGpuId).EndInit();
            ((ISupportInitialize)yoloThreads).EndInit();
            ((ISupportInitialize)yoloConfidence).EndInit();
            ((ISupportInitialize)yoloIou).EndInit();
            yoloActions.ResumeLayout(false);
            yoloActions.PerformLayout();
            yoloActionButtons.ResumeLayout(false);
            yoloSplit.Panel1.ResumeLayout(false);
            yoloSplit.Panel2.ResumeLayout(false);
            ((ISupportInitialize)yoloSplit).EndInit();
            yoloSplit.ResumeLayout(false);
            yoloContentSplit.Panel1.ResumeLayout(false);
            yoloContentSplit.Panel1.PerformLayout();
            yoloContentSplit.Panel2.ResumeLayout(false);
            yoloContentSplit.Panel2.PerformLayout();
            ((ISupportInitialize)yoloContentSplit).EndInit();
            yoloContentSplit.ResumeLayout(false);
            yoloPreviewArea.ResumeLayout(false);
            ((ISupportInitialize)yoloPreview).EndInit();
            yoloPreviewTools.ResumeLayout(false);
            yoloPreviewTools.PerformLayout();
            yoloResultTabs.ResumeLayout(false);
            yoloResultTab.ResumeLayout(false);
            yoloResultTab.PerformLayout();
            yoloJsonTab.ResumeLayout(false);
            yoloJsonTab.PerformLayout();
            yoloLogTab.ResumeLayout(false);
            yoloLogTab.PerformLayout();
            yoloResultTools.ResumeLayout(false);
            yoloResultTools.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip mainMenu;
        private ToolStripMenuItem licenseMenu;
        private ToolStripMenuItem licenseRequestMenu;
        private ToolStripMenuItem licenseTrialMenu;
        private ToolStripMenuItem licenseStatusMenu;
        private ToolStripMenuItem toolsMenu;
        private ToolStripMenuItem modelsMenu;
        private ToolStripMenuItem base64Menu;
        private ToolStripMenuItem helpMenu;
        private ToolStripMenuItem projectMenu;
        private ToolStripMenuItem aboutMenu;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel configurationLabel;
        private ToolStripStatusLabel operationLabel;
        private ToolStripStatusLabel durationLabel;
        private TabControl tabs;
        private TabPage ocrTab;
        private TableLayoutPanel ocrLayout;
        private TableLayoutPanel ocrHeader;
        private GroupBox ocrSettings;
        private GroupBox ocrActions;
        private TableLayoutPanel ocrSettingsLayout;
        private ComboBox ocrDevice;
        private ComboBox ocrModel;
        private NumericUpDown ocrGpuId;
        private NumericUpDown ocrThreads;
        private CheckBox ocrNativeVisualization;
        private FlowLayoutPanel ocrToggles;
        private Label ocrSetting0A;
        private Label ocrSetting0B;
        private Label ocrSetting1A;
        private Label ocrSetting1B;
        private NumericUpDown ocrMemory;
        private NumericUpDown ocrInstances;
        private Label ocrSetting2A;
        private Label ocrSetting2B;
        private Label ocrRepeatLabel;
        private NumericUpDown ocrRepeat;
        private CheckBox ocrCharacterBoxes;
        private TableLayoutPanel ocrActionButtons;
        private Button ocrInitialize;
        private Button ocrRelease;
        private Button ocrOpen;
        private Button ocrPaste;
        private Button ocrRun;
        private Button ocrStop;
        private Button ocrClear;
        private SplitContainer ocrSplit;
        private SplitContainer ocrContentSplit;
        private ListView ocrFiles;
        private ColumnHeader ocrFileColumn;
        private ColumnHeader ocrStatusColumn;
        private FlowLayoutPanel ocrPreviewTools;
        private Label ocrPreviewLabel;
        private ComboBox ocrOverlay;
        private ComboBox ocrZoom;
        private Panel ocrPreviewArea;
        private PictureBox ocrPreview;
        private Label ocrPreviewHint;
        private TabControl ocrResultTabs;
        private TabPage ocrResultTab;
        private TextBox ocrResult;
        private TabPage ocrJsonTab;
        private TextBox ocrJson;
        private TabPage ocrLogTab;
        private TextBox ocrLog;
        private FlowLayoutPanel ocrResultTools;
        private Button ocrCopy;
        private Button ocrExport;
        private TabPage yoloTab;
        private TableLayoutPanel yoloLayout;
        private TableLayoutPanel yoloHeader;
        private GroupBox yoloSettings;
        private GroupBox yoloActions;
        private TableLayoutPanel yoloSettingsLayout;
        private ComboBox yoloDevice;
        private ComboBox yoloModel;
        private NumericUpDown yoloGpuId;
        private NumericUpDown yoloThreads;
        private CheckBox yoloNativeVisualization;
        private TableLayoutPanel yoloFileSelectors;
        private Label yoloModelFileName;
        private Button yoloClassNamesButton;
        private Label yoloClassNamesFileName;
        private Label yoloSetting1A;
        private Label yoloSetting1B;
        private Label yoloSetting2A;
        private Label yoloSetting2B;
        private NumericUpDown yoloConfidence;
        private NumericUpDown yoloIou;
        private Label yoloSetting3A;
        private Label yoloSetting3B;
        private CheckBox yoloNativeLog;
        private CheckBox yoloTensor;
        private TableLayoutPanel yoloActionButtons;
        private Button yoloModelButton;
        private Button yoloInitialize;
        private Button yoloRelease;
        private Button yoloOpen;
        private Button yoloPaste;
        private Button yoloRun;
        private Button yoloStop;
        private Button yoloClear;
        private SplitContainer yoloSplit;
        private SplitContainer yoloContentSplit;
        private ListView yoloFiles;
        private ColumnHeader yoloFileColumn;
        private ColumnHeader yoloStatusColumn;
        private FlowLayoutPanel yoloPreviewTools;
        private Label yoloPreviewLabel;
        private ComboBox yoloOverlay;
        private ComboBox yoloZoom;
        private Panel yoloPreviewArea;
        private PictureBox yoloPreview;
        private Label yoloPreviewHint;
        private TabControl yoloResultTabs;
        private TabPage yoloResultTab;
        private TextBox yoloResult;
        private TabPage yoloJsonTab;
        private TextBox yoloJson;
        private TabPage yoloLogTab;
        private TextBox yoloLog;
        private FlowLayoutPanel yoloResultTools;
        private Button yoloCopy;
        private Button yoloExport;
    }
}
