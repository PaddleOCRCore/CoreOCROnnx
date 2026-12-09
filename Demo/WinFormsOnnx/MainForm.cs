// Copyright (c) 2025 PaddleOCRCore All Rights Reserved.
// https://github.com/PaddleOCRCore/PaddleOCRApi.git
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using CoreOCROnnx.SDK;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Text;
using WinFormsApp.Services;

namespace WinFormsApp
{
    public partial class MainForm : Form
    {
        private const string ImageFilter = "图片文件 (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|所有文件 (*.*)|*.*";
        private readonly IOCRService ocrService = OCREngine.ocrService;
        private bool operationRunning;
        private bool closeRequested;
        private bool closeAfterRelease;
        private CancellationTokenSource? batchCancellation;
        private Workspace? batchWorkspace;
        private Size yoloInputSize;
        private string? yoloClassNamesPath;

        private static readonly Color SurfaceColor = Color.FromArgb(243, 246, 250);
        private static readonly Color MutedColor = Color.FromArgb(71, 85, 105);
        private static readonly Color AccentColor = Color.FromArgb(29, 78, 216);

        private Workspace ocr = null!;
        private Workspace yolo = null!;
        private readonly ToolTip workspaceToolTips = new();

        private sealed class Workspace(bool isYolo)
        {
            public bool IsYolo { get; } = isYolo;
            public required TabPage Tab { get; init; }
            public required ComboBox Model { get; init; }
            public required ComboBox Device { get; init; }
            public required NumericUpDown GpuId { get; init; }
            public required NumericUpDown Threads { get; init; }
            public required CheckBox NativeVisualization { get; init; }
            public required Button Initialize { get; init; }
            public required Button Release { get; init; }
            public required Button Open { get; init; }
            public required Button Paste { get; init; }
            public required Button Run { get; init; }
            public required Button Stop { get; init; }
            public required Button Clear { get; init; }
            public required Button Copy { get; init; }
            public required Button Export { get; init; }
            public required ListView Files { get; init; }
            public required TabControl ResultTabs { get; init; }
            public required TextBox Result { get; init; }
            public required TextBox Json { get; init; }
            public required TextBox Log { get; init; }
            public required Label PreviewHint { get; init; }
            public required Panel PreviewArea { get; init; }
            public required PictureBox Preview { get; init; }
            public required ComboBox Overlay { get; init; }
            public required ComboBox Zoom { get; init; }
            public NumericUpDown? Memory { get; init; }
            public NumericUpDown? Instances { get; init; }
            public NumericUpDown? Repeat { get; init; }
            public NumericUpDown? Confidence { get; init; }
            public NumericUpDown? Iou { get; init; }
            public CheckBox? CharacterBoxes { get; init; }
            public CheckBox? NativeLog { get; init; }
            public CheckBox? Tensor { get; init; }
            public Control[] InitializationFields { get; set; } = [];
            public string ModelPath { get; set; } = "";
            public string? Configuration { get; set; }
            public string Status { get; set; } = "引擎未初始化";
            public ImageInput? PreviewInput { get; set; }
            public string? PreviewVisualizationPath { get; set; }
            public bool ShowingVisualization { get; set; }
        }

        private Workspace ActiveWorkspace => tabs.SelectedIndex == 1 ? yolo : ocr;

        public MainForm()
        {
            InitializeComponent();
            Text = $"{Text} V{typeof(MainForm).Assembly.GetName().Version?.ToString(3)}--QQ群：475159576 https://github.com/PaddleOCRCore/CoreOCROnnx.git";
            InitializeWorkspaces();
            UpdateState();
        }

        #region OCR 控件事件

        private async void ocrInitialize_Click(object? sender, EventArgs e)
        {
            if (operationRunning || ocr.Configuration != null)
                return;

            bool useGpu = ocrDevice.SelectedIndex == 1;
            int gpuId = (int)ocrGpuId.Value;
            int threads = (int)ocrThreads.Value;
            int modelIndex = ocrModel.SelectedIndex;
            int memory = (int)ocrMemory.Value;
            int instances = (int)ocrInstances.Value;
            bool charBoxes = ocrCharacterBoxes.Checked;
            bool visualize = ocrNativeVisualization.Checked;
            string device = useGpu ? $"GPU {gpuId}" : "CPU";
            string description = $"{ocrModel.Text} · {device} · {threads} 线程 · 内存 {memory} MB · {instances} 实例";

            BeginOperation(ocr, "正在初始化引擎…");
            try
            {
                await Task.Run(() =>
                {
                    const string mobileClassifier = "ch_PP-LCNet_x0_25_textline_ori_cls_mobile.onnx";
                    (OCREngine.det_infer, OCREngine.rec_infer, OCREngine.cls_infer, OCREngine.keys) = modelIndex switch
                    {
                        0 => ("PP-OCRv6_tiny_det.onnx", "PP-OCRv6_tiny_rec.onnx", mobileClassifier, "ppocrv6tiny_dict.txt"),
                        1 => ("PP-OCRv6_small_det.onnx", "PP-OCRv6_small_rec.onnx", mobileClassifier, "ppocrv6small_dict.txt"),
                        2 => ("PP-OCRv6_medium_det.onnx", "PP-OCRv6_medium_rec.onnx", mobileClassifier, "ppocrv6medium_dict.txt"),
                        3 => ("ch_PP-OCRv5_mobile_det.onnx", "ch_PP-OCRv5_rec_mobile_infer.onnx", mobileClassifier, "ppocrv5_dict.txt"),
                        4 => ("ch_PP-OCRv5_det_server.onnx", "ch_PP-OCRv5_rec_server.onnx",
                            "ch_PP-LCNet_x1_0_textline_ori_cls_server.onnx", "ppocrv5_dict.txt"),
                        5 => ("ch_PP-OCRv4_det_infer.onnx", "ch_PP-OCRv4_rec_infer.onnx",
                            "ch_ppocr_mobile_v2.0_cls_infer.onnx", "ppocr_keys_v1.txt"),
                        _ => throw new ArgumentOutOfRangeException(nameof(modelIndex))
                    };
                    OCREngine.use_gpu = useGpu;
                    OCREngine.gpu_id = gpuId;
                    OCREngine.cpu_threads = threads;
                    OCREngine.cpu_mem = memory;
                    OCREngine.ocr_instance_count = instances;
                    OCREngine.returnCharBoxes = charBoxes;
                    OCREngine.visualize = visualize;
                    string status = OCREngine.GetOCREngine();
                    if (status != OCREngine.InitializationSuccess)
                        throw new InvalidOperationException(status);
                });
                ocr.Configuration = description;
                ocr.Status = "引擎就绪";
                AddPageLog(ocr, $"引擎已初始化 · {description}", show: false);
            }
            catch (Exception ex)
            {
                ocr.Status = "初始化失败，可重试";
                AddPageLog(ocr, $"初始化失败：{ex.Message}");
            }
            finally
            {
                EndOperation();
            }
        }

        private async void ocrRelease_Click(object? sender, EventArgs e)
        {
            if (operationRunning || ocr.Configuration == null)
                return;

            BeginOperation(ocr, "正在释放引擎…");
            try
            {
                string error = await Task.Run(ocrService.FreeEngine);
                if (!string.IsNullOrEmpty(error))
                    throw new InvalidOperationException(error);
                ocr.Configuration = null;
                ocr.Status = "引擎未初始化";
            }
            catch (Exception ex)
            {
                ocr.Status = "释放失败，可重试";
                AddPageLog(ocr, $"释放失败：{ex.Message}");
            }
            finally
            {
                EndOperation();
            }
        }

        private void ocrOpen_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Filter = ImageFilter, Multiselect = true };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                AddFiles(ocr, dialog.FileNames);
        }

        private void ocrPaste_Click(object? sender, EventArgs e)
        {
            if (operationRunning)
                return;

            try
            {
                if (Clipboard.ContainsFileDropList())
                {
                    AddFiles(ocr, Clipboard.GetFileDropList().Cast<string>());
                    return;
                }
                using Image? image = Clipboard.GetImage();
                if (image == null)
                {
                    AddPageLog(ocr, "剪贴板中没有图片。");
                    return;
                }
                using var buffer = new MemoryStream();
                image.Save(buffer, System.Drawing.Imaging.ImageFormat.Png);
                AddImages(ocr, [new ImageInput($"剪贴板 {DateTime.Now:HHmmssfff}.png", null, buffer.ToArray())]);
            }
            catch (Exception ex)
            {
                AddPageLog(ocr, $"粘贴图片失败：{ex.Message}");
            }
        }

        private async void ocrRun_Click(object? sender, EventArgs e)
        {
            if (operationRunning || ocr.Configuration == null || ocr.Files.Items.Count == 0)
                return;

            var rows = ocr.Files.Items.Cast<ListViewItem>().ToArray();
            int repeat = (int)ocrRepeat.Value;
            using var cancellation = new CancellationTokenSource();
            batchCancellation = cancellation;
            batchWorkspace = ocr;
            BeginOperation(ocr, $"处理中 0/{rows.Length}");
            foreach (ListViewItem row in rows)
            {
                var input = (ImageInput)row.Tag!;
                input.Output = null;
                SetRowState(row, input, "待识别", MutedColor);
            }
            RenderSelection(ocr);

            int completed = 0;
            int failed = 0;
            try
            {
                foreach (ListViewItem row in rows)
                {
                    if (cancellation.IsCancellationRequested)
                        break;

                    var input = (ImageInput)row.Tag!;
                    SetRowState(row, input, "识别中", AccentColor);
                    row.Selected = true;
                    row.Focused = true;
                    row.EnsureVisible();
                    RenderSelection(ocr);
                    AddPageLog(ocr, $"图片：{input.Path ?? input.Name}", show: false);
                    string? runTiming = null;
                    try
                    {
                        byte[] bytes = await Task.Run(() =>
                        {
                            byte[] data = input.ReadBytes();
                            using var buffer = new MemoryStream(data);
                            using Image image = Image.FromStream(buffer, useEmbeddedColorManagement: false, validateImageData: true);
                            return data;
                        });
                        int runs = 0;
                        int lastBlockCount = 0;
                        double totalMilliseconds = 0;
                        do
                        {
                            runs++;
                            runTiming = null;
                            input.Output = await Task.Run(() =>
                            {
                                var timer = Stopwatch.StartNew();
                                OCRResult? result = null;
                                try
                                {
                                    result = ocrService.Detect(bytes);
                                }
                                finally
                                {
                                    timer.Stop();
                                    double milliseconds = timer.Elapsed.TotalMilliseconds;
                                    totalMilliseconds += milliseconds;
                                    string engineTiming = result == null ? "OCR 识别失败" : $"OCR 耗时 {result.DetectTime:F1} ms";
                                    runTiming = $"第 {runs} 次 · {engineTiming} · 调用耗时 {milliseconds:F1} ms";
                                }

                                double elapsed = totalMilliseconds / runs;
                                var blocks = result.TextBlocks ?? [];
                                lastBlockCount = blocks.Count;
                                var regions = blocks.Select(block => OcrPoints(block.Boxes)).Where(points => points.Length >= 3).ToArray();
                                var characters = blocks.SelectMany(block => block.CharBoxes ?? [])
                                    .Select(character => OcrPoints(character.Boxes)).Where(points => points.Length >= 3).ToArray();
                                string value = (result.StrRes ?? "").ReplaceLineEndings(Environment.NewLine);
                                bool hasResults = blocks.Count > 0 || !string.IsNullOrWhiteSpace(value);
                                return new ImageOutput(hasResults ? value : "未识别出文字", FormatJson(result.JsonText), runTiming,
                                    regions, characters, elapsed, hasResults);
                            });

                            if (row.Selected)
                            {
                                RenderSelection(ocr);
                                ocr.Result.Update();
                                ocr.Json.Update();
                                ocr.Preview.Update();
                            }
                            AddPageLog(ocr, input.Output.Log, show: false);
                            ocr.Log.Update();
                            runTiming = null;
                            if (!cancellation.IsCancellationRequested)
                                ocr.Status = $"处理中 {completed}/{rows.Length} · 当前图 {runs}/{repeat} 次 · 失败 {failed}";
                            UpdateState();
                        } while (runs < repeat && !cancellation.IsCancellationRequested);

                        SetRowState(row, input, input.Output.HasResults ? "已完成" : "无结果", Color.FromArgb(37, 112, 74));
                        AddPageLog(ocr, $"调用 {runs} 次 · 平均调用耗时 {totalMilliseconds / runs:F1} ms · 最近一次识别 {lastBlockCount} 个文本块",
                            show: false);
                    }
                    catch (Exception ex)
                    {
                        if (runTiming != null)
                            AddPageLog(ocr, runTiming, show: false);
                        string error = $"识别失败：{ex.Message}";
                        AddPageLog(ocr, error, show: false);
                        input.Output = new ImageOutput(error, "", error, [], [], null, false);
                        SetRowState(row, input, "失败", Color.FromArgb(166, 52, 51));
                        failed++;
                    }

                    completed++;
                    if (row.Selected)
                        RenderSelection(ocr);
                    ocr.Status = cancellation.IsCancellationRequested
                        ? $"正在停止 · {completed}/{rows.Length}"
                        : $"处理中 {completed}/{rows.Length} · 失败 {failed}";
                    UpdateState();
                    if (completed < rows.Length && row.Selected && ocr.Tab.Visible && !cancellation.IsCancellationRequested)
                    {
                        // Give the selected result time to repaint before advancing to the next image.
                        try
                        {
                            await Task.Delay(150, cancellation.Token);
                        }
                        catch (OperationCanceledException)
                        {
                            break;
                        }
                    }
                }
                ocr.Status = cancellation.IsCancellationRequested
                    ? $"已停止 · 完成 {completed}/{rows.Length} · 失败 {failed}"
                    : $"批次完成 · {completed}/{rows.Length} · 失败 {failed}";
            }
            finally
            {
                batchCancellation = null;
                batchWorkspace = null;
                EndOperation();
            }
        }

        private void ocrStop_Click(object? sender, EventArgs e)
        {
            batchCancellation?.Cancel();
            ocr.Status = "正在停止，等待当前推理结束…";
            UpdateState();
        }

        private void ocrClear_Click(object? sender, EventArgs e)
        {
            ocr.Files.Items.Clear();
            RenderSelection(ocr);
            UpdateState();
        }

        private void ocrCopy_Click(object? sender, EventArgs e)
        {
            TextBox source = ocr.ResultTabs.SelectedIndex switch
            {
                1 => ocr.Json,
                2 => ocr.Log,
                _ => ocr.Result
            };
            string text = source.SelectedText.Length > 0 ? source.SelectedText : source.Text;
            if (string.IsNullOrWhiteSpace(text))
                return;

            try
            {
                Clipboard.SetText(text);
            }
            catch (Exception ex)
            {
                AddPageLog(ocr, ex.Message);
            }
        }

        private void ocrExport_Click(object? sender, EventArgs e)
        {
            TextBox source = ocr.ResultTabs.SelectedIndex switch
            {
                1 => ocr.Json,
                2 => ocr.Log,
                _ => ocr.Result
            };
            string text = source.Text;
            if (string.IsNullOrWhiteSpace(text))
                return;

            try
            {
                bool json = source == ocr.Json;
                string extension = json ? "json" : "txt";
                string fileName = Path.GetFileNameWithoutExtension(SelectedInput(ocr)?.Name ?? ocr.Tab.Text);
                using var dialog = new SaveFileDialog
                {
                    Filter = json ? "JSON 文件 (*.json)|*.json" : "文本文件 (*.txt)|*.txt",
                    DefaultExt = extension,
                    FileName = $"{fileName}.{extension}"
                };
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    File.WriteAllText(dialog.FileName, text, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                AddPageLog(ocr, ex.Message);
            }
        }

        private void ocrFiles_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SelectWorkspaceImage(ocr);
        }

        private void ocrFiles_ClientSizeChanged(object? sender, EventArgs e)
        {
            ResizeFileColumn(ocr);
        }

        private void ocrPreviewArea_Resize(object? sender, EventArgs e)
        {
            LayoutPreview(ocr);
        }

        private void ocrPreview_Paint(object? sender, PaintEventArgs e)
        {
            DrawOverlay(ocr, e.Graphics);
        }

        private void ocrOverlay_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ChangePreviewOverlay(ocr);
        }

        private void ocrZoom_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LayoutPreview(ocr);
        }

        private void ocr_DragDrop(object? sender, DragEventArgs e)
        {
            DropImages(ocr, e);
        }

        #endregion

        #region YOLO 控件事件

        private async void yoloInitialize_Click(object? sender, EventArgs e)
        {
            if (operationRunning || yolo.Configuration != null)
                return;

            if (!File.Exists(yolo.ModelPath))
            {
                yoloModelButton_Click(yoloModelButton, EventArgs.Empty);
                if (!File.Exists(yolo.ModelPath))
                    return;
            }

            string path = yolo.ModelPath;
            string? classNamesPath = yoloClassNamesPath;
            if (classNamesPath != null && !File.Exists(classNamesPath))
            {
                yolo.Status = "类别名文件不可用";
                UpdateState();
                AddPageLog(yolo, $"找不到类别名文件，请重新选择：{classNamesPath}");
                return;
            }

            bool useGpu = yoloDevice.SelectedIndex == 1;
            int gpuId = (int)yoloGpuId.Value;
            int threads = (int)yoloThreads.Value;
            string device = useGpu ? $"GPU {gpuId}" : "CPU";
            string description = $"{Path.GetFileName(path)} · {yoloModel.Text} · {device} · {threads} 线程";
            int[] modelTypes = [1, 2, 3, 7, 8];
            string parameters = JsonConvert.SerializeObject(new
            {
                model_type = modelTypes[yoloModel.SelectedIndex],
                use_gpu = useGpu,
                gpu_id = gpuId,
                num_threads = threads,
                confidence_threshold = (float)yoloConfidence.Value,
                iou_threshold = (float)yoloIou.Value,
                visualize = yoloNativeVisualization.Checked,
                enable_log = yoloNativeLog.Checked,
                class_names_file = classNamesPath
            }, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                StringEscapeHandling = StringEscapeHandling.EscapeNonAscii
            });

            BeginOperation(yolo, "正在初始化引擎…");
            try
            {
                await Task.Run(() =>
                {
                    if (useGpu && !OCREngine.ActivateLicenseIfExists())
                        throw new InvalidOperationException($"GPU 授权未激活，请检查 {OCREngine.ResolveLicensePath()}。{ocrService.GetError()}");
                    try
                    {
                        if (!ocrService.YoloInitJson(path, parameters))
                            throw new InvalidOperationException(ocrService.GetError());
                    }
                    catch when (classNamesPath != null)
                    {
                        // The native initializer can load the detector before reading the names file.
                        ocrService.YoloFreeEngine();
                        throw;
                    }
                });
                yoloInputSize = Size.Empty;
                yolo.Configuration = description;
                yolo.Status = "引擎就绪";
                AddPageLog(yolo, $"引擎已初始化 · {description}", show: false);
            }
            catch (Exception ex)
            {
                yolo.Status = "初始化失败，可重试";
                AddPageLog(yolo, $"初始化失败：{ex.Message}");
            }
            finally
            {
                EndOperation();
            }
        }

        private async void yoloRelease_Click(object? sender, EventArgs e)
        {
            if (operationRunning || yolo.Configuration == null)
                return;

            BeginOperation(yolo, "正在释放引擎…");
            try
            {
                string error = await Task.Run(ocrService.YoloFreeEngine);
                if (!string.IsNullOrEmpty(error))
                    throw new InvalidOperationException(error);
                yolo.Configuration = null;
                yolo.Status = "引擎未初始化";
                yoloInputSize = Size.Empty;
            }
            catch (Exception ex)
            {
                yolo.Status = "释放失败，可重试";
                AddPageLog(yolo, $"释放失败：{ex.Message}");
            }
            finally
            {
                EndOperation();
            }
        }

        private void yoloOpen_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Filter = ImageFilter, Multiselect = true };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                AddFiles(yolo, dialog.FileNames);
        }

        private void yoloPaste_Click(object? sender, EventArgs e)
        {
            if (operationRunning)
                return;

            try
            {
                if (Clipboard.ContainsFileDropList())
                {
                    AddFiles(yolo, Clipboard.GetFileDropList().Cast<string>());
                    return;
                }
                using Image? image = Clipboard.GetImage();
                if (image == null)
                {
                    AddPageLog(yolo, "剪贴板中没有图片。");
                    return;
                }
                using var buffer = new MemoryStream();
                image.Save(buffer, System.Drawing.Imaging.ImageFormat.Png);
                AddImages(yolo, [new ImageInput($"剪贴板 {DateTime.Now:HHmmssfff}.png", null, buffer.ToArray())]);
            }
            catch (Exception ex)
            {
                AddPageLog(yolo, $"粘贴图片失败：{ex.Message}");
            }
        }

        private async void yoloRun_Click(object? sender, EventArgs e)
        {
            if (operationRunning || yolo.Configuration == null || yolo.Files.Items.Count == 0)
                return;

            var rows = yolo.Files.Items.Cast<ListViewItem>().ToArray();
            bool tensorMode = yoloTensor.Checked;
            int modelIndex = yoloModel.SelectedIndex;
            float confidence = (float)yoloConfidence.Value;
            float iou = (float)yoloIou.Value;
            using var cancellation = new CancellationTokenSource();
            batchCancellation = cancellation;
            batchWorkspace = yolo;
            BeginOperation(yolo, $"处理中 0/{rows.Length}");
            foreach (ListViewItem row in rows)
            {
                var input = (ImageInput)row.Tag!;
                input.Output = null;
                SetRowState(row, input, "待识别", MutedColor);
            }
            RenderSelection(yolo);

            int completed = 0;
            int failed = 0;
            try
            {
                foreach (ListViewItem row in rows)
                {
                    if (cancellation.IsCancellationRequested)
                        break;

                    var input = (ImageInput)row.Tag!;
                    SetRowState(row, input, "识别中", AccentColor);
                    row.Selected = true;
                    row.Focused = true;
                    row.EnsureVisible();
                    RenderSelection(yolo);
                    try
                    {
                        input.Output = await Task.Run(() =>
                        {
                            byte[] bytes = input.ReadBytes();
                            using var buffer = new MemoryStream(bytes);
                            using Image image = Image.FromStream(buffer, useEmbeddedColorManagement: false, validateImageData: true);
                            var timer = Stopwatch.StartNew();
                            if (tensorMode)
                            {
                                YoloTensorResult tensor = ocrService.YoloDetectByteTensor(bytes);
                                return BuildTensorOutput(tensor, bytes, image.Size, modelIndex,
                                    confidence, iou, timer.Elapsed.TotalMilliseconds);
                            }

                            JObject result = ParseYoloResult(ocrService.YoloDetect(bytes));
                            return BuildYoloOutput(result, timer.Elapsed.TotalMilliseconds);
                        });
                        SetRowState(row, input, input.Output.HasResults ? "已完成" : "无结果", Color.FromArgb(37, 112, 74));
                    }
                    catch (Exception ex)
                    {
                        input.Output = new ImageOutput($"识别失败：{ex.Message}", "", ex.Message, [], [], null, false);
                        SetRowState(row, input, "失败", Color.FromArgb(166, 52, 51));
                        failed++;
                    }

                    completed++;
                    if (row.Selected)
                        RenderSelection(yolo);
                    AddPageLog(yolo, $"图片：{input.Path ?? input.Name}{Environment.NewLine}{input.Output!.Log}", show: false);
                    yolo.Status = cancellation.IsCancellationRequested
                        ? $"正在停止 · {completed}/{rows.Length}"
                        : $"处理中 {completed}/{rows.Length} · 失败 {failed}";
                    UpdateState();
                    if (completed < rows.Length && row.Selected && yolo.Tab.Visible && !cancellation.IsCancellationRequested)
                    {
                        // Give the selected result time to repaint before advancing to the next image.
                        try
                        {
                            await Task.Delay(150, cancellation.Token);
                        }
                        catch (OperationCanceledException)
                        {
                            break;
                        }
                    }
                }
                yolo.Status = cancellation.IsCancellationRequested
                    ? $"已停止 · 完成 {completed}/{rows.Length} · 失败 {failed}"
                    : $"批次完成 · {completed}/{rows.Length} · 失败 {failed}";
            }
            finally
            {
                batchCancellation = null;
                batchWorkspace = null;
                EndOperation();
            }
        }

        private void yoloStop_Click(object? sender, EventArgs e)
        {
            batchCancellation?.Cancel();
            yolo.Status = "正在停止，等待当前推理结束…";
            UpdateState();
        }

        private void yoloClear_Click(object? sender, EventArgs e)
        {
            yolo.Files.Items.Clear();
            RenderSelection(yolo);
            UpdateState();
        }

        private void yoloCopy_Click(object? sender, EventArgs e)
        {
            TextBox source = yolo.ResultTabs.SelectedIndex switch
            {
                1 => yolo.Json,
                2 => yolo.Log,
                _ => yolo.Result
            };
            string text = source.SelectedText.Length > 0 ? source.SelectedText : source.Text;
            if (string.IsNullOrWhiteSpace(text))
                return;

            try
            {
                Clipboard.SetText(text);
            }
            catch (Exception ex)
            {
                AddPageLog(yolo, ex.Message);
            }
        }

        private void yoloExport_Click(object? sender, EventArgs e)
        {
            TextBox source = yolo.ResultTabs.SelectedIndex switch
            {
                1 => yolo.Json,
                2 => yolo.Log,
                _ => yolo.Result
            };
            string text = source.Text;
            if (string.IsNullOrWhiteSpace(text))
                return;

            try
            {
                bool json = source == yolo.Json;
                string extension = json ? "json" : "txt";
                string fileName = Path.GetFileNameWithoutExtension(SelectedInput(yolo)?.Name ?? yolo.Tab.Text);
                using var dialog = new SaveFileDialog
                {
                    Filter = json ? "JSON 文件 (*.json)|*.json" : "文本文件 (*.txt)|*.txt",
                    DefaultExt = extension,
                    FileName = $"{fileName}.{extension}"
                };
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    File.WriteAllText(dialog.FileName, text, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                AddPageLog(yolo, ex.Message);
            }
        }

        private void yoloFiles_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SelectWorkspaceImage(yolo);
        }

        private void yoloFiles_ClientSizeChanged(object? sender, EventArgs e)
        {
            ResizeFileColumn(yolo);
        }

        private void yoloPreviewArea_Resize(object? sender, EventArgs e)
        {
            LayoutPreview(yolo);
        }

        private void yoloPreview_Paint(object? sender, PaintEventArgs e)
        {
            DrawOverlay(yolo, e.Graphics);
        }

        private void yoloOverlay_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ChangePreviewOverlay(yolo);
        }

        private void yoloZoom_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LayoutPreview(yolo);
        }

        private void yolo_DragDrop(object? sender, DragEventArgs e)
        {
            DropImages(yolo, e);
        }

        private void yoloModelButton_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Filter = "ONNX 模型 (*.onnx)|*.onnx", FileName = yolo.ModelPath };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                SetYoloModel(dialog.FileName);
        }

        private void yoloClassNamesButton_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "类别名文件 (*.txt;*.names)|*.txt;*.names|所有文件 (*.*)|*.*",
                FileName = yoloClassNamesPath ?? "",
                RestoreDirectory = true
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            yoloClassNamesPath = dialog.FileName;
            yoloClassNamesFileName.Text = Path.GetFileName(dialog.FileName);
            workspaceToolTips.SetToolTip(yoloClassNamesFileName, dialog.FileName);
        }

        #endregion

        #region 窗体控件事件

        private void UpdateStatus(object? sender, EventArgs e)
        {
            UpdateState();
            Workspace? page = ActiveWorkspace;
            if (page != null && (sender == tabs || sender == page.ResultTabs) && page.ResultTabs.SelectedIndex == 2)
                ScrollLogToEnd(page.Log);
        }

        private void SelectWorkspaceImage(Workspace? page)
        {
            if (page == null)
                return;

            RenderSelection(page);
            UpdateState();
        }

        private static void ChangePreviewOverlay(Workspace? page)
        {
            if (page == null)
                return;

            UpdatePreview(page, SelectedInput(page));
            page.Preview.Invalidate();
        }

        private void Image_DragEnter(object? sender, DragEventArgs e)
        {
            e.Effect = !operationRunning && e.Data?.GetDataPresent(DataFormats.FileDrop) == true
                ? DragDropEffects.Copy
                : DragDropEffects.None;
        }

        private void DropImages(Workspace? page, DragEventArgs e)
        {
            if (page != null && e.Data?.GetData(DataFormats.FileDrop) is string[] paths)
                AddFiles(page, paths);
        }

        private void ActionGrid_ClientSizeChanged(object? sender, EventArgs e)
        {
            if (sender is TableLayoutPanel grid)
                ResizeActionGrid(grid);
        }

        #endregion

        private void AddFiles(Workspace page, IEnumerable<string> paths)
        {
            var inputs = paths.Where(File.Exists)
                .Select(path => new ImageInput(Path.GetFileName(path), Path.GetFullPath(path), null));
            AddImages(page, inputs);
        }

        private void AddImages(Workspace page, IEnumerable<ImageInput> inputs)
        {
            if (operationRunning)
                return;

            page.Files.BeginUpdate();
            try
            {
                foreach (ImageInput input in inputs)
                {
                    var row = new ListViewItem(input.Name) { Tag = input, ToolTipText = input.Path ?? input.Name };
                    row.SubItems.Add(input.State);
                    page.Files.Items.Add(row);
                }
            }
            finally
            {
                page.Files.EndUpdate();
            }
            if (page.Files.SelectedItems.Count == 0 && page.Files.Items.Count > 0)
                page.Files.Items[0].Selected = true;
            UpdateState();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.V))
            {
                if (tabs.SelectedIndex == 1)
                    yoloPaste_Click(yoloPaste, EventArgs.Empty);
                else
                    ocrPaste_Click(ocrPaste, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void SetYoloModel(string path)
        {
            yolo.ModelPath = path;
            yoloModelFileName.Text = Path.GetFileName(path);
            workspaceToolTips.SetToolTip(yoloModelFileName, path);
        }

        private static void SetRowState(ListViewItem row, ImageInput input, string state, Color color)
        {
            input.State = state;
            row.SubItems[1].Text = state;
            row.SubItems[1].ForeColor = color;
            row.UseItemStyleForSubItems = false;
        }

        private void BeginOperation(Workspace page, string status)
        {
            operationRunning = true;
            page.Status = status;
            UpdateState();
        }

        private void EndOperation()
        {
            operationRunning = false;
            UpdateState();
            if (closeRequested)
                _ = ReleaseAndCloseAsync();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel || closeAfterRelease || e.CloseReason == CloseReason.WindowsShutDown)
                return;
            if (!operationRunning && ocr.Configuration == null && yolo.Configuration == null)
                return;

            e.Cancel = true;
            closeRequested = true;
            batchCancellation?.Cancel();
            UpdateState();
            if (!operationRunning)
                _ = ReleaseAndCloseAsync();
        }

        private async Task ReleaseAndCloseAsync()
        {
            bool releaseOcr = ocr.Configuration != null;
            bool releaseYolo = yolo.Configuration != null;
            operationRunning = true;
            configurationLabel.Text = "正在释放资源…";
            try
            {
                await Task.Run(() =>
                {
                    if (releaseOcr)
                        ocrService.FreeEngine();
                    if (releaseYolo)
                        ocrService.YoloFreeEngine();
                });
            }
            finally
            {
                closeAfterRelease = true;
                BeginInvoke(Close);
            }
        }

        private void LogMessage(string message) => AddPageLog(ActiveWorkspace, message);

        private void AddPageLog(Workspace page, string message, bool show = true)
        {
            const int maxLogLength = 32768;
            page.Log.AppendText(message + Environment.NewLine);
            if (page.Log.TextLength > maxLogLength)
                page.Log.Text = page.Log.Text[^maxLogLength..];

            if (show)
                page.ResultTabs.SelectedIndex = 2;

            if (page.Log.Visible)
                ScrollLogToEnd(page.Log);
        }

        private static void ScrollLogToEnd(TextBox log)
        {
            log.SelectionStart = log.TextLength;
            log.ScrollToCaret();
        }

        private void ToolStripMenuItemGetLicenseRequestCode_Click(object? sender, EventArgs e)
        {
            try
            {
                string code = ocrService.GetLicenseRequestCode();
                LogMessage($"{DateTime.Now:HH:mm:ss.fff}:授权申请码");
                LogMessage(code);
            }
            catch (Exception ex)
            {
                LogMessage($"{DateTime.Now:HH:mm:ss.fff}:生成授权申请码失败: {ex.Message}");
                string error = ocrService.GetError();
                if (!string.IsNullOrWhiteSpace(error))
                {
                    LogMessage($"DLL错误信息: {error}");
                }
            }
        }

        private void ToolStripMenuItemApplyGPUTrial_Click(object? sender, EventArgs e)
        {
            try
            {
                string licensePath = OCREngine.ResolveLicensePath();
                LogMessage($"{DateTime.Now:HH:mm:ss.fff}:尝试激活授权文件: {licensePath}");
                if (string.IsNullOrWhiteSpace(licensePath) || !File.Exists(licensePath))
                {
                    LogMessage($"{DateTime.Now:HH:mm:ss.fff}:未找到默认授权文件，无法免费试用GPU。请将授权文件放到 models/paddleocr.lic");
                    OpenUrl("http://ocr.axinw.com");
                    return;
                }

                bool activated = ocrService.ActivateLicense(licensePath);
                LogMessage(activated ? $"{DateTime.Now:HH:mm:ss.fff}:授权文件激活成功" : $"{DateTime.Now:HH:mm:ss.fff}:授权文件激活失败");
            }
            catch (Exception ex)
            {
                LogMessage($"{DateTime.Now:HH:mm:ss.fff}:免费试用GPU失败: {ex.Message}");
                string error = ocrService.GetError();
                if (!string.IsNullOrWhiteSpace(error))
                {
                    LogMessage($"DLL错误信息: {error}");
                }
            }
        }

        private void ToolStripMenuItemCheckLicense_Click(object? sender, EventArgs e)
        {
            try
            {
                string licensePath = OCREngine.ResolveLicensePath();
                bool licenseFileActivated = false;
                if (!string.IsNullOrWhiteSpace(licensePath) && File.Exists(licensePath))
                {
                    licenseFileActivated = ocrService.ActivateLicense(licensePath);
                }

                LicenseStatus? status = ocrService.GetLicenseStatusInfo();
                if (status == null)
                {
                    string error = ocrService.GetError();
                    LogMessage($"{DateTime.Now:HH:mm:ss.fff}: 未获取到授权状态。{error}");
                    return;
                }

                LogMessage(BuildLicenseStatusText(status, licenseFileActivated));
            }
            catch (Exception ex)
            {
                LogMessage($"{DateTime.Now:HH:mm:ss.fff}: 查看GPU授权失败: {ex.Message}");
                string error = ocrService.GetError();
                if (!string.IsNullOrWhiteSpace(error))
                {
                    LogMessage($"DLL错误信息: {error}");
                }
            }
        }
        private void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"无法打开链接：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string BuildLicenseStatusText(LicenseStatus status, bool licenseFileActivated)
        {
            var builder = new StringBuilder();
            builder.AppendLine($"{DateTime.Now:HH:mm:ss.fff}: GPU授权状态");
            builder.AppendLine("===============================================");
            builder.AppendLine($"授权文件自动激活: {(licenseFileActivated ? "成功" : "未激活或未找到默认授权文件")}");
            builder.AppendLine($"授权状态: {(status.Activated ? "已授权" : "未授权")}");
            builder.AppendLine($"产品名称: {(string.IsNullOrWhiteSpace(status.ProductName) ? "-" : status.ProductName)}");
            builder.AppendLine($"授权编号: {(string.IsNullOrWhiteSpace(status.LicenseId) ? "-" : status.LicenseId)}");
            builder.AppendLine($"授权版本: {(string.IsNullOrWhiteSpace(status.Product_Version) ? "-" : status.Product_Version)}");
            builder.AppendLine($"授权类型: {status.LicenseTypeName}");
            if (status.LicenseType == "LimitedTrial")
            {
                string limit = status.OcrMaxTextBlocks is > 0 ? $"{status.OcrMaxTextBlocks} 个/图" : "未提供";
                builder.AppendLine($"OCR 文本块限制数: {limit}（适用于 GPU 及 Linux CPU）");
            }
            builder.AppendLine($"授权状态描述: {(string.IsNullOrWhiteSpace(status.LicenseState) ? "-" : status.LicenseState)}");
            builder.AppendLine($"GPU权限: {(status.AllowGpu ? "允许" : "不允许")}");
            builder.AppendLine($"设备绑定: {(status.MachineBound ? "已绑定" : "未绑定")}");
            builder.AppendLine($"授权机器码: {(string.IsNullOrWhiteSpace(status.MachineCode) ? "-" : status.MachineCode)}");
            builder.AppendLine($"当前机器码: {(string.IsNullOrWhiteSpace(status.CurrentMachineCode) ? "-" : status.CurrentMachineCode)}");
            builder.AppendLine($"绑定模式: {(string.IsNullOrWhiteSpace(status.BindMode) ? "-" : status.BindMode)}");
            builder.AppendLine($"开始时间: {(string.IsNullOrWhiteSpace(status.StartTime) ? "-" : status.StartTime)}");
            builder.AppendLine($"到期时间: {(string.IsNullOrWhiteSpace(status.ExpireTime) ? "-" : status.ExpireTime)}");
            builder.AppendLine("===============================================");
            return builder.ToString();
        }

        #region 控件状态与布局

        private void InitializeWorkspaces()
        {
            ocr = new Workspace(false)
            {
                Tab = ocrTab,
                Device = ocrDevice,
                Model = ocrModel,
                GpuId = ocrGpuId,
                Threads = ocrThreads,
                NativeVisualization = ocrNativeVisualization,
                Memory = ocrMemory,
                Instances = ocrInstances,
                Repeat = ocrRepeat,
                CharacterBoxes = ocrCharacterBoxes,
                Initialize = ocrInitialize,
                Release = ocrRelease,
                Open = ocrOpen,
                Paste = ocrPaste,
                Run = ocrRun,
                Stop = ocrStop,
                Clear = ocrClear,
                Files = ocrFiles,
                Overlay = ocrOverlay,
                Zoom = ocrZoom,
                PreviewArea = ocrPreviewArea,
                Preview = ocrPreview,
                PreviewHint = ocrPreviewHint,
                ResultTabs = ocrResultTabs,
                Result = ocrResult,
                Json = ocrJson,
                Log = ocrLog,
                Copy = ocrCopy,
                Export = ocrExport,
                InitializationFields = [ocrModel, ocrDevice, ocrGpuId, ocrThreads, ocrNativeVisualization,
                    ocrMemory, ocrInstances, ocrCharacterBoxes]
            };
            yolo = new Workspace(true)
            {
                Tab = yoloTab,
                Device = yoloDevice,
                Model = yoloModel,
                GpuId = yoloGpuId,
                Threads = yoloThreads,
                NativeVisualization = yoloNativeVisualization,
                Confidence = yoloConfidence,
                Iou = yoloIou,
                NativeLog = yoloNativeLog,
                Tensor = yoloTensor,
                Initialize = yoloInitialize,
                Release = yoloRelease,
                Open = yoloOpen,
                Paste = yoloPaste,
                Run = yoloRun,
                Stop = yoloStop,
                Clear = yoloClear,
                Files = yoloFiles,
                Overlay = yoloOverlay,
                Zoom = yoloZoom,
                PreviewArea = yoloPreviewArea,
                Preview = yoloPreview,
                PreviewHint = yoloPreviewHint,
                ResultTabs = yoloResultTabs,
                Result = yoloResult,
                Json = yoloJson,
                Log = yoloLog,
                Copy = yoloCopy,
                Export = yoloExport,
                InitializationFields = [yoloModel, yoloDevice, yoloModelButton, yoloClassNamesButton, yoloGpuId, yoloThreads,
                    yoloNativeVisualization, yoloConfidence, yoloIou, yoloNativeLog]
            };

            ConnectWorkspace(ocr);
            ConnectWorkspace(yolo);
            ResizeActionGrid(ocrActionButtons);
            ResizeActionGrid(yoloActionButtons);
            SetYoloModel(Path.Combine(Application.StartupPath, "models", "yolov8s.onnx"));
            workspaceToolTips.SetToolTip(ocrRepeat, "日志记录每次识别的时间和耗时，结果区显示最后一次识别结果。");
            workspaceToolTips.SetToolTip(ocrMemory, "初始化时传给 OCR 引擎。");
        }

        private void ConnectWorkspace(Workspace page)
        {
            page.Model.SelectedIndex = 0;
            page.Device.SelectedIndex = 0;
            page.Overlay.SelectedIndex = 0;
            page.Zoom.SelectedIndex = 0;

            DimDisabledButton(page.Run);
            DimDisabledButton(page.Stop);
            ResizeFileColumn(page);
        }

        private static void ResizeActionGrid(TableLayoutPanel grid)
        {
            int width = grid.ClientSize.Width / 3;
            if (grid.ColumnStyles[0].Width == width &&
                grid.ColumnStyles[1].Width == width &&
                grid.ColumnStyles[2].Width == width)
                return;

            grid.SuspendLayout();
            for (int column = 0; column < 3; column++)
                grid.ColumnStyles[column].Width = width;
            grid.ResumeLayout();
        }

        private static void DimDisabledButton(Button button)
        {
            Color background = button.BackColor;
            Color foreground = button.ForeColor;
            Color border = button.FlatAppearance.BorderColor;
            button.EnabledChanged += (_, _) =>
            {
                button.BackColor = button.Enabled ? background : SurfaceColor;
                button.ForeColor = button.Enabled ? foreground : MutedColor;
                button.FlatAppearance.BorderColor = button.Enabled ? border : Color.FromArgb(203, 213, 225);
            };
        }

        private static void ResizeFileColumn(Workspace? page)
        {
            if (page == null)
                return;

            int statusWidth = page.Files.Columns[1].Width;
            if (page.Files.ClientSize.Width > statusWidth)
                page.Files.Columns[0].Width = page.Files.ClientSize.Width - statusWidth;
        }

        private void DisposeRuntimeResources()
        {
            workspaceToolTips.Dispose();
            if (ocr != null)
                DisposePreview(ocr);
            if (yolo != null)
                DisposePreview(yolo);
        }

        private void DownloadModels_Click(object? sender, EventArgs e)
        {
            OpenUrl("https://www.modelscope.cn/models/paddleocr/PaddleOCROnnx/tree/master/models");
        }

        private void Base64_Click(object? sender, EventArgs e)
        {
            var page = ActiveWorkspace;
            ImageInput? input = SelectedInput(page);
            try
            {
                if (input == null)
                {
                    using var dialog = new OpenFileDialog { Filter = ImageFilter };
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                        return;
                    input = new ImageInput(Path.GetFileName(dialog.FileName), dialog.FileName, null);
                }

                string base64 = Convert.ToBase64String(input.ReadBytes());
                using var dialogResult = new Form
                {
                    Text = "图片 Base64",
                    StartPosition = FormStartPosition.CenterParent,
                    Size = new Size(760, 420),
                    MinimizeBox = false,
                    ShowInTaskbar = false
                };
                var value = new TextBox
                {
                    Dock = DockStyle.Fill, Multiline = true, ReadOnly = true,
                    ScrollBars = ScrollBars.Vertical, Text = base64
                };
                var copy = new Button { Dock = DockStyle.Bottom, Text = "复制 Base64", Height = 32 };
                copy.Click += (_, _) => Clipboard.SetText(base64);
                dialogResult.Controls.Add(value);
                dialogResult.Controls.Add(copy);
                dialogResult.ShowDialog(this);
            }
            catch (Exception ex)
            {
                AddPageLog(page, $"读取 Base64 失败：{ex.Message}");
            }
        }

        private void ProjectHome_Click(object? sender, EventArgs e)
        {
            OpenUrl("https://github.com/PaddleOCRCore/CoreOCROnnx");
        }

        private void About_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this, Text, "关于 CoreOCR");
        }

        #endregion

        #region OCR 与 YOLO 识别

        private sealed class ImageInput(string name, string? path, byte[]? data)
        {
            public string Name { get; } = name;
            public string? Path { get; } = path;
            public string State { get; set; } = "待识别";
            public ImageOutput? Output { get; set; }
            public byte[] ReadBytes() => data ?? File.ReadAllBytes(Path!);
        }

        private sealed record ImageOutput(string Text, string Json, string Log, PointF[][] Regions,
            PointF[][] Characters, double? Duration, bool HasResults, string? VisualizationPath = null);

        private static PointF[] OcrPoints(IEnumerable<OCRLocation>? points) =>
            points?.Select(point => new PointF(point.x, point.y)).ToArray() ?? [];

        private ImageOutput BuildYoloOutput(JObject result, double elapsed)
        {
            CacheYoloInputSize(result);

            var regions = new List<PointF[]>();
            var lines = new List<string>();
            foreach (JToken item in ((JArray?)result["detections"] ?? []).Concat((JArray?)result["classifications"] ?? []))
            {
                lines.Add(FormatDetection(item.Value<string>("class_name"), item.Value<int>("class_id"),
                    item.Value<float>("confidence"), FormatCoordinates(item["box_xyxy"] as JObject)));
                if (item["obb"]?["points"] is JArray rotated)
                    regions.Add(ReadPolygon(rotated));
                else if (item["box"] is JObject box)
                    regions.Add(RectanglePoints(box.Value<float>("x"), box.Value<float>("y"), box.Value<float>("width"), box.Value<float>("height")));
                if (item["segments"] is JArray segments)
                    regions.AddRange(segments.OfType<JArray>().Select(ReadPolygon));
                if (item["keypoints"] is JArray keypoints)
                    regions.AddRange(keypoints.Where(point => point.Value<float>("score") > 0)
                        .Select(point => new[] { new PointF(point.Value<float>("x"), point.Value<float>("y")) }));
            }

            return new ImageOutput(lines.Count > 0 ? string.Join(Environment.NewLine, lines) : "未检测到目标",
                result.ToString(Formatting.Indented), $"YOLO JSON · {elapsed:F1} ms · {lines.Count} 项结果",
                regions.ToArray(), [], elapsed, lines.Count > 0, result.Value<string>("vis_path"));
        }

        private ImageOutput BuildTensorOutput(YoloTensorResult tensor, byte[] bytes, Size original,
            int modelIndex, float confidence, float iou, double elapsed)
        {
            string diagnostics = $"YOLO Tensor · {elapsed:F1} ms · Shape [{string.Join(", ", tensor.Shape)}] · {tensor.Data.Length} 个值";
            string raw = JsonConvert.SerializeObject(new
            {
                shape = tensor.Shape, length = tensor.Data.Length, preview = tensor.Data.Take(64).ToArray()
            }, Formatting.Indented);
            if (modelIndex != 0)
                return new ImageOutput("已获取 Tensor。坐标后处理适用于 Detect 类型。", raw, diagnostics, [], [], elapsed, true);

            if (yoloInputSize.IsEmpty)
            {
                try
                {
                    CacheYoloInputSize(ParseYoloResult(ocrService.YoloDetect(bytes)));
                }
                catch (Exception ex)
                {
                    diagnostics += $"{Environment.NewLine}读取模型输入尺寸失败：{ex.Message}";
                }
            }
            if (yoloInputSize.IsEmpty)
                return new ImageOutput("已获取 Tensor。缺少模型输入尺寸，无法映射坐标。", raw, diagnostics, [], [], elapsed, true);

            List<YoloDetection> detections = YoloTensorPostProcessor.Process(tensor, new YoloPostProcessOptions
            {
                InputWidth = yoloInputSize.Width,
                InputHeight = yoloInputSize.Height,
                OriginalWidth = original.Width,
                OriginalHeight = original.Height,
                ConfidenceThreshold = confidence,
                IouThreshold = iou,
                EnableNms = true,
                MaxDetections = 100
            });
            diagnostics += $" · 输入 {yoloInputSize.Width} × {yoloInputSize.Height} · {detections.Count} 个目标";
            string text = detections.Count == 0 ? "未检测到目标" : string.Join(Environment.NewLine,
                detections.Select(item => FormatDetection(item.ClassName, item.ClassId, item.Confidence,
                    FormattableString.Invariant($"({item.X1:0.##}, {item.Y1:0.##}, {item.X2:0.##}, {item.Y2:0.##})"))));
            return new ImageOutput(text, raw, diagnostics,
                detections.Select(item => RectanglePoints(item.X, item.Y, item.Width, item.Height)).ToArray(),
                [], elapsed, detections.Count > 0);
        }

        private static JObject ParseYoloResult(string json)
        {
            JObject result = JObject.Parse(json);
            if (result.Value<string>("status") == "error")
                throw new InvalidOperationException(result["error"]?["message"]?.ToString() ?? "YOLO 检测失败");
            return result;
        }

        private void CacheYoloInputSize(JObject result)
        {
            if (result["input"] is not JObject input)
                return;
            int width = input.Value<int>("width");
            int height = input.Value<int>("height");
            if (width > 0 && height > 0)
                yoloInputSize = new Size(width, height);
        }

        private static string FormatDetection(string? name, int id, float confidence, string? coordinates)
        {
            string category = string.IsNullOrWhiteSpace(name) ? $"[{id}]" : $"[{id}] {name}";
            return $"{category}    {confidence:P1}" + (coordinates == null ? "" : $"    box_xyxy={coordinates}");
        }

        private static string? FormatCoordinates(JObject? box)
        {
            if (box?["x1"] is not JValue x1 || box["y1"] is not JValue y1 ||
                box["x2"] is not JValue x2 || box["y2"] is not JValue y2)
                return null;

            return $"({x1.ToString(Formatting.None)}, {y1.ToString(Formatting.None)}, {x2.ToString(Formatting.None)}, {y2.ToString(Formatting.None)})";
        }

        private static PointF[] RectanglePoints(float x, float y, float width, float height) =>
            [new(x, y), new(x + width, y), new(x + width, y + height), new(x, y + height)];

        private static PointF[] ReadPolygon(JArray polygon) => polygon.OfType<JArray>()
            .Where(point => point.Count >= 2).Select(point => new PointF((float)point[0]!, (float)point[1]!)).ToArray();

        private static string FormatJson(string? json) =>
            string.IsNullOrWhiteSpace(json) ? "" : JToken.Parse(json).ToString(Formatting.Indented);

        #endregion

        #region 图片预览

        private static ImageInput? SelectedInput(Workspace page) =>
            page.Files.SelectedItems.Count > 0 ? (ImageInput?)page.Files.SelectedItems[0].Tag : null;

        private void UpdateState()
        {
            if (ocr == null || yolo == null || tabs.SelectedIndex < 0)
                return;

            foreach (Workspace page in new[] { ocr, yolo })
            {
                bool ready = page.Configuration != null;
                bool idle = !operationRunning && !closeRequested;
                page.Initialize.Enabled = idle && !ready;
                page.Release.Enabled = idle && ready;
                page.Run.Enabled = idle && ready && page.Files.Items.Count > 0;
                page.Stop.Enabled = !closeRequested && batchCancellation is { IsCancellationRequested: false } && ReferenceEquals(page, batchWorkspace);
                page.Clear.Enabled = idle && page.Files.Items.Count > 0;
                page.Open.Enabled = idle;
                page.Paste.Enabled = idle;
                if (page.Repeat != null)
                    page.Repeat.Enabled = idle;
                if (page.Tensor != null)
                    page.Tensor.Enabled = idle;
                foreach (Control field in page.InitializationFields)
                    field.Enabled = idle && !ready;
                page.GpuId.Enabled = idle && !ready && page.Device.SelectedIndex == 1;
                var activeText = page.ResultTabs.SelectedIndex switch
                {
                    1 => page.Json,
                    2 => page.Log,
                    _ => page.Result
                };
                page.Copy.Enabled = page.Export.Enabled = activeText.TextLength > 0;
            }

            Workspace active = ActiveWorkspace;
            configurationLabel.Text = active.Configuration ?? $"{active.Tab.Text} · 引擎未初始化";
            operationLabel.Text = closeRequested ? "正在关闭，等待资源释放…" : active.Status;
            durationLabel.Text = SelectedInput(active)?.Output?.Duration is double ms ? $"{ms:F1} ms" : "";
            licenseMenu.Enabled = toolsMenu.Enabled = !operationRunning && !closeRequested;
        }

        private void RenderSelection(Workspace page)
        {
            ImageInput? input = SelectedInput(page);
            UpdatePreview(page, input);

            page.Result.Text = input?.Output?.Text ?? (input?.State == "识别中" ? "正在识别…" : input == null ? "" : "等待识别");
            page.Json.Text = input?.Output?.Json ?? "";
            page.Preview.Invalidate();
        }

        private static void UpdatePreview(Workspace page, ImageInput? input)
        {
            string? visualizationPath = page.IsYolo && page.Overlay.SelectedIndex == 0
                ? input?.Output?.VisualizationPath
                : null;
            bool inputChanged = !ReferenceEquals(input, page.PreviewInput);
            if (!inputChanged && visualizationPath == page.PreviewVisualizationPath)
                return;

            DisposePreview(page);
            page.PreviewInput = input;
            page.PreviewVisualizationPath = visualizationPath;
            page.Preview.Image = TryLoadVisualization(visualizationPath);
            page.ShowingVisualization = page.Preview.Image != null;
            page.PreviewHint.Text = input == null ? "打开、拖入或粘贴图片" : "无法预览此图片";
            if (input != null && !page.ShowingVisualization)
            {
                try
                {
                    using var stream = new MemoryStream(input.ReadBytes());
                    using var source = Image.FromStream(stream);
                    page.Preview.Image = new Bitmap(source);
                }
                catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException or OutOfMemoryException)
                {
                    page.PreviewHint.Text = $"无法预览图片{Environment.NewLine}{ex.Message}";
                }
            }

            if (inputChanged)
                page.PreviewArea.AutoScrollPosition = Point.Empty;
            LayoutPreview(page);
        }

        private static Bitmap? TryLoadVisualization(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;

            try
            {
                // The engine reports relative paths from the current working directory.
                using var stream = File.OpenRead(path);
                using var source = Image.FromStream(stream);
                return new Bitmap(source);
            }
            catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException or OutOfMemoryException)
            {
                return null;
            }
        }

        private static void DisposePreview(Workspace page)
        {
            Image? image = page.Preview.Image;
            if (image != null)
            {
                page.Preview.Image = null;
                image.Dispose();
            }
        }

        private static void LayoutPreview(Workspace? page)
        {
            if (page == null)
                return;

            Image? image = page.Preview.Image;
            page.PreviewHint.Visible = image == null;
            page.Preview.Visible = image != null;
            if (image == null)
            {
                page.PreviewArea.AutoScrollMinSize = Size.Empty;
                return;
            }

            int zoom = page.Zoom.SelectedIndex;
            Size view = page.PreviewArea.ClientSize;
            if (zoom <= 0)
            {
                page.PreviewArea.AutoScrollMinSize = Size.Empty;
                page.PreviewArea.AutoScrollPosition = Point.Empty;
                page.Preview.Bounds = new Rectangle(Point.Empty, page.PreviewArea.ClientSize);
                return;
            }

            double scale = zoom switch { 1 => 1.0, 2 => 1.5, _ => 2.0 };
            var size = new Size(Math.Max(1, (int)(image.Width * scale)), Math.Max(1, (int)(image.Height * scale)));
            page.PreviewArea.AutoScrollMinSize = size;
            Point scroll = page.PreviewArea.AutoScrollPosition;
            page.Preview.Bounds = new Rectangle(
                Math.Max(0, (view.Width - size.Width) / 2) + scroll.X,
                Math.Max(0, (view.Height - size.Height) / 2) + scroll.Y, size.Width, size.Height);
        }

        private static void DrawOverlay(Workspace? page, Graphics graphics)
        {
            if (page == null)
                return;

            Image? image = page.Preview.Image;
            ImageOutput? output = SelectedInput(page)?.Output;
            int mode = page.Overlay.SelectedIndex;
            if (image == null || output == null || mode == 1 || page.ShowingVisualization)
                return;

            double scale = Math.Min((double)page.Preview.ClientSize.Width / image.Width,
                (double)page.Preview.ClientSize.Height / image.Height);
            if (scale <= 0)
                return;

            int width = (int)(image.Width * scale);
            int height = (int)(image.Height * scale);
            int x = (page.Preview.ClientSize.Width - width) / 2;
            int y = (page.Preview.ClientSize.Height - height) / 2;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(0, 141, 93), 2);
            using var brush = new SolidBrush(pen.Color);
            foreach (PointF[] region in mode == 2 ? output.Characters : output.Regions)
            {
                if (region.Length == 0 || region.Any(point => !float.IsFinite(point.X) || !float.IsFinite(point.Y)))
                    continue;
                var points = region.Select(point => new PointF(x + point.X * width / image.Width,
                    y + point.Y * height / image.Height)).ToArray();
                if (points.Length >= 3)
                    graphics.DrawPolygon(pen, points);
                else if (points.Length == 2)
                    graphics.DrawLine(pen, points[0], points[1]);
                else
                    graphics.FillEllipse(brush, points[0].X - 3, points[0].Y - 3, 6, 6);
            }
        }

        #endregion
    }
}
