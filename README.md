[<img src="https://img.shields.io/badge/Language-简体中文-red.svg">](README.md) [<img src="https://img.shields.io/badge/Language-English-blue.svg">](README_EN.md)
<h1 align="center">CoreOCROnnx 离线 OCR 与 YOLO 推理组件</h1>
<p align="center">
    <a href="./LICENSE"><img src="https://img.shields.io/badge/license-Apache%202-dfd.svg"></a>
    <a href="https://github.com/PaddleOCRCore/CoreOCROnnx/releases"><img src="https://img.shields.io/github/v/release/PaddleOCRCore/CoreOCROnnx?color=ffa"></a>
    <a href="https://www.nuget.org/packages/CoreOCROnnx.SDK"><img src="https://img.shields.io/nuget/v/CoreOCROnnx.SDK?label=NuGet" alt="CoreOCROnnx.SDK on NuGet"></a>
    <a href="https://github.com/PaddleOCRCore/CoreOCROnnx/stargazers"><img src="https://img.shields.io/github/stars/PaddleOCRCore/CoreOCROnnx?color=ccf"></a>
</p>

## 简介
CoreOCROnnx 提供离线 PaddleOCR 文字识别和 YOLO 目标检测，支持 ONNX Runtime、DirectML、OpenVINO 和 TensorRT 后端及多线程并发。支持 C#、C++、Java、Python、Go 和易语言。
喜欢的请给本项目点一个免费的Star

支持最新PP-OCRv6/PP-OCRv5模型，向下兼容V4/V3模型

Paddle推理库版本请移步：[PaddleOCRCore/PaddleOCRApi](https://github.com/PaddleOCRCore/PaddleOCRApi)

[.NET 快速开始](#net-快速开始) · [Python 快速开始](#python-快速开始) · [示例与 Web API](#示例与-web-api) · [NuGet 后端与部署](#nuget-后端与部署) · [TensorRT 安装](#tensorrt-安装) · [OCR 性能测试](#ocr-性能测试) · [更新日志](#更新日志)

## .NET 快速开始

### 安装 NuGet 包

在控制台项目的 `.csproj` 所在目录运行以下命令。示例使用 Windows x64 CPU 运行时及随包的 PP-OCRv6 tiny 模型。

```bash
dotnet add package CoreOCROnnx.SDK
dotnet add package CoreOCRRuntime.Onnx.CPU.win-x64
```

Linux x64 的 CPU 应用使用 `CoreOCRRuntime.Onnx.CPU.linux-x64`。GPU 应用按目标平台和设备选择相应的运行时包。Linux 或 GPU 应用需在初始化前激活许可证。[NuGet 后端与部署](#nuget-后端与部署)

### C# OCR 示例

将以下代码保存到控制台项目的 `Program.cs`，把 `input.jpg` 放在项目目录后运行 `dotnet run`。示例从构建输出的 `models` 目录读取模型和配套字典。

```csharp
using System;
using System.IO;
using CoreOCROnnx.SDK;

string models = Path.Combine(AppContext.BaseDirectory, "models");
var ocr = new OCRService();

ocr.Init(new InitParamater
{
    det_infer = Path.Combine(models, "PP-OCRv6_tiny_det.onnx"),
    cls_infer = Path.Combine(models, "ch_PP-LCNet_x0_25_textline_ori_cls_mobile.onnx"),
    rec_infer = Path.Combine(models, "PP-OCRv6_tiny_rec.onnx"),
    keyFile = Path.Combine(models, "ppocrv6tiny_dict.txt"),
    paraType = EnumParaType.Class,
    ocrpara = OCRParameter.CreateDefault()
});

try
{
    OCRResult result = ocr.Detect(File.ReadAllBytes("input.jpg"));
    Console.WriteLine(result.StrRes);
}
finally
{
    ocr.FreeEngine();
}
```

批量识别可以复用同一个已初始化的引擎，处理结束后再调用 `FreeEngine`。完整 JSON 结果可以通过 `result.JsonText` 获取。[.NET SDK 文档](./CoreOCROnnx.SDK/readme.md)

## Python 快速开始

使用 64 位 Python 3.9 或以上版本。PyPI 提供 Windows x64 和 Linux x86_64 的 CPU 运行时，Linux 需要 glibc 2.39 或以上版本。[PyPI 项目页](https://pypi.org/project/coreocr/)

```bash
python -m pip install coreocr
```

将代码保存为 `ocr_demo.py`，把 `input.jpg` 放在当前目录，再运行 `python ocr_demo.py`。首次初始化会按需下载 PP-OCRv6 tiny 模型和配套字典，缓存齐全后可离线运行。

```python
from coreocr import CoreOCROnnx

CoreOCROnnx.Init()
try:
    result = CoreOCROnnx.Detect("input.jpg")
    print(result["strRes"])
finally:
    CoreOCROnnx.FreeEngine()
```

可通过 `result["textBlocks"]` 逐行处理识别结果。已有本地模型时，可以使用 `CoreOCROnnx.Init({"models_root": "./models"})`。[Python OCR、YOLO 和 Windows GPU 示例](./Demo/Python/README.md)

## 示例与 Web API

- [C# WinForms](./Demo/WinFormsOnnx)
- [C++](./Demo/CPP)
- [Go](./Demo/GoDemo)
- [Python](./Demo/Python/README.md)
- [Web API 部署与接口文档](./CoreOCROnnx.WebApi/README.md)
- [Docker 安装与模型映射](./docker/README.md)

<img src="./CoreOCROnnx.SDK/OCRRuntime/ocrDemo.png" width="800px;" alt="WinForms OCR 示例" />

## NuGet 后端与部署

构建本仓库需要 Visual Studio 2022 或更新版本以及 .NET 10 SDK。原生运行库在 Windows 为 `PaddleOCROnnx.dll`，在 Linux 为 `PaddleOCROnnx.so`。应用进程的操作系统和架构必须与运行时包匹配。

### 运行时包列表

C# 应用使用 `CoreOCROnnx.SDK` 和一个匹配目标环境的运行时包。本仓库的 Web API 已通过项目引用使用 SDK，可以直接选择运行时包。不同后端使用同名原生库，分别发布到独立目录。[NuGet 运行时包](https://www.nuget.org/packages?q=CoreOCRRuntime)

| NuGet 包 | 平台/架构 | 推理设备 | 主要模型格式 | License 要求 |
| --- | --- | --- | --- | --- |
| [`CoreOCRRuntime.Onnx.CPU.win-x86`](https://www.nuget.org/packages/CoreOCRRuntime.Onnx.CPU.win-x86) | Windows x86 | CPU | `.onnx` | 不需要 |
| [`CoreOCRRuntime.Onnx.CPU.win-x64`](https://www.nuget.org/packages/CoreOCRRuntime.Onnx.CPU.win-x64) | Windows x64 | CPU | `.onnx` | 不需要 |
| [`CoreOCRRuntime.Onnx.CPU.linux-x64`](https://www.nuget.org/packages/CoreOCRRuntime.Onnx.CPU.linux-x64) | Linux x64 | CPU | `.onnx` | 需要 |
| [`CoreOCRRuntime.DirectML.win-x86`](https://www.nuget.org/packages/CoreOCRRuntime.DirectML.win-x86) | Windows x86 | DirectML GPU，也可使用 CPU | `.onnx` | CPU 不需要；GPU 需要 |
| [`CoreOCRRuntime.DirectML.win-x64`](https://www.nuget.org/packages/CoreOCRRuntime.DirectML.win-x64) | Windows x64 | DirectML GPU，也可使用 CPU | `.onnx` | CPU 不需要；GPU 需要 |
| [`CoreOCRRuntime.OpenVino.win-x64`](https://www.nuget.org/packages/CoreOCRRuntime.OpenVino.win-x64) | Windows x64 | CPU、Intel GPU | `.onnx`、`.xml` + `.bin` | CPU 免费，GPU 需要授权 |
| [`CoreOCRRuntime.OpenVino.linux-x64`](https://www.nuget.org/packages/CoreOCRRuntime.OpenVino.linux-x64) | Linux x64 | CPU、Intel GPU | `.onnx`、`.xml` + `.bin` | CPU 和 GPU 均需激活，GPU 需要相应授权 |
| [`CoreOCRRuntime.TensorRT.GPU.win-x64`](https://www.nuget.org/packages/CoreOCRRuntime.TensorRT.GPU.win-x64) | Windows x64 | NVIDIA GPU | `.onnx`、`.engine`、`.plan` | 需要 GPU 授权 |
| [`CoreOCRRuntime.TensorRT.GPU.linux-x64`](https://www.nuget.org/packages/CoreOCRRuntime.TensorRT.GPU.linux-x64) | Linux x64 | NVIDIA GPU | `.onnx`、`.engine`、`.plan` | 需要 GPU 授权 |

选择建议：

- 通用 CPU 部署或希望减少外部依赖：选择对应平台的 ONNX Runtime CPU 包。
- Windows 上使用 AMD、Intel 或 NVIDIA GPU：选择 DirectML 包。
- Windows 和 Linux 上使用 OpenVINO 部署 CPU 或 Intel GPU 推理时，按操作系统选择对应的 OpenVINO 包。
- Windows/Linux NVIDIA GPU 且性能优先：选择 TensorRT 包。

Runtime 包附带 PP-OCRv6 ONNX 示例模型、识别字典和相关资源，安装或发布后可在应用输出目录中找到，也可以替换为自己的兼容模型。Windows 包还提供 License 申请码工具；Linux 请通过 SDK 的 `GetLicenseRequestCode()` 获取申请码。发布时请保留实际使用的模型和字典文件。

### 授权与原生依赖

- Windows CPU 模式免费，不需要激活 License。
- Windows GPU 模式（DirectML、OpenVINO GPU、TensorRT）需要激活允许 GPU 的 License。
- Linux 无论使用 CPU 还是 GPU 都需要激活 License；NuGet 包不包含已激活的商业 License。
- 需要授权时，请在最终部署机器上获取申请码，并前往 [CoreOCROnnx 在线授权](http://ocr.axinw.com) 申请匹配当前机器、平台和产品版本的 License。
- DirectML/OpenVINO 的依赖文件由对应 runtime 包带入输出目录。手动部署时，请复制完整的运行时文件。
- TensorRT 部署需要 TensorRT 11.1、CUDA 12.9 和兼容的 NVIDIA 驱动。[TensorRT 安装](#tensorrt-安装)

需要手动部署原生文件时，可从 [GitHub Releases](https://github.com/PaddleOCRCore/CoreOCROnnx/releases) 下载对应版本。必须复制压缩包内的完整后端依赖，不能混用不同后端或不同架构的文件。

## 调用参数
| 参数名称                     | 默认值 | 值说明                                                                                   |
| ---------------------------- | ------ | ---------------------------------------------------------------------------------------- |
| det_model_dir                | -      | 检测模型inference model地址                                                              |
| cls_model_dir                | -      | 方向分类器inference model地址                                                            |
| rec_infer                    | -      | 文字识别模型inference model地址                                                          |
| keys                         | -      | 与识别模型配套的字典文件。PP-OCRv6 tiny 使用 `ppocrv6tiny_dict.txt`。 |
| 通用参数                     | --     | -- |
| cpu_mem                      | 4000   | CPU内存占用上限，单位MB。-1表示不限制                                                    |
| cpu_math_library_num_threads | 10     | CPU预测时的线程数，在机器核数充足的情况下，该值越大，预测速度越快                        |
| cpu_threads                  | 8      | CPU预测时的线程数，默认值为8                                                             |
| use_gpu                      | false  | 是否使用GPU；TensorRT 后端始终使用 GPU，此参数仅为 ABI 兼容保留                          |
| gpu_id                       | 0      | GPU id；TensorRT 后端表示 CUDA 设备编号                                                   |
| gpu_mem                      | 4000   | GPU 内存参数；实际含义及支持情况取决于所使用的后端                                       |
| padding                      | 20     | 图像预处理，在图片外周添加白边，用于提升识别率，文字框没有正确框住所有文字时，增加此值。 | 
| maxSideLen                   | 1024   | 按图片最长边的长度，此值为0代表不缩放，例：1024，如果图片长边大于1024则把图像整          |
| boxScoreThresh               | 0.5    | 文字框置信度门限，文字框没有正确框住所有文字时，减小此值。                               |
| boxThresh                    | 0.3    | 请自行试验                                                                               |
| unClipRatio                  | 1.6    | 单个文字框大小倍率，越大时单个文字框越大。此项与图片的大小相关，越大的图片此值应该越大。 |
| doAngle                      | true   | 只有图片倒置的情况下(旋转90~270度的图片)，才需要启用文字方向检测。                       |
| mostAngle                    | true   | 启用(1) / 禁用(0) 角度投票(整张图片以最大可能文字方向来识别)，当禁用文字方向检测时，此项也不起作用。|
| visualize                    | false  | 是否对结果进行可视化，为true时，预测结果会保存在output文件夹下和输入图像同名的图像上。   |
| enable_log                   | false  | 是否输出到文件日志，在log目录下                                                          |
| isOutputConsole              | true   | 是否输出到控制台日志                                                                     |

### YoloInitJson 参数说明

`YoloInitJson` 使用 JSON 字符串初始化 YOLO 模型。完整的 `parameterjson` 示例：

```json
{
    "model_type": 1,
    "input_width": 640,
    "input_height": 640,
    "confidence_threshold": 0.25,
    "point_score_threshold": 0.25,
    "iou_threshold": 0.45,
    "enable_nms": false,
    "key_points_num": 17,
    "num_threads": 4,
    "use_gpu": false,
    "gpu_id": 0,
    "warmup": true,
    "visualize": false,
    "enable_log": false,
    "class_names_preset": "auto",
    "class_names": ["person", "car"],
    "class_names_file": "coco.names"
}
```

| 参数名称 | 示例值 | 说明 |
| --- | --- | --- |
| `model_type` | `1` | 模型类型：`1`=detect、`2`=pose、`3`=classification、`4`=detect FP16、`5`=pose FP16、`6`=classification FP16、`7`=seg、`8`=obb、`9`=seg FP16、`10`=obb FP16。 |
| `input_width` / `input_height` | `640` | 模型输入尺寸。固定尺寸模型可自动从 ONNX 读取；动态尺寸模型未传入时默认使用 640。 |
| `confidence_threshold` | `0.25` | 目标或类别置信度阈值，低于该值的候选结果会被过滤。 |
| `point_score_threshold` | `0.25` | pose 关键点绘制阈值，低于该值的关键点和骨架线不绘制。 |
| `iou_threshold` | `0.45` | NMS 重叠框过滤阈值，仅在 `enable_nms=true` 时生效。 |
| `enable_nms` | `false` | 是否启用 NMS，默认 `false`。为 `false` 时不按重叠框过滤检测结果；Tensor 接口的原始输出不受该参数影响。 |
| `key_points_num` | `17` | pose 模型的关键点数量，COCO 人体姿态模型通常为 17。 |
| `num_threads` | `4` | CPU 推理线程数，默认值为 1。 |
| `use_gpu` | `false` | 是否使用 GPU 或加速后端；必须由 License 允许，并使用对应后端构建。TensorRT 后端始终使用 GPU。 |
| `gpu_id` | `0` | GPU 设备编号，默认值为 0。 |
| `warmup` | `true` | 初始化后是否执行一次预热推理，默认值为 `true`。 |
| `visualize` | `false` | 是否将可视化图片保存到 `output` 目录。JSON 接口会返回 `vis_path`；Tensor 接口仅产生可视化副作用。 |
| `enable_log` | `false` | 是否将 YOLO 运行日志输出到控制台。 |
| `class_names_preset` | `"auto"` | 类别名称预设：`auto` 表示按模型任务自动设置，`none` 表示不使用预设类别名。 |
| `class_names` | `["person", "car"]` | 类别名称，可传 JSON 数组，也可传逗号或换行分隔的字符串；优先级高于 `class_names_preset`。 |
| `class_names_file` | `"coco.names"` | 类别名称文件路径，按行读取；设置后会覆盖 `class_names`。 |

接口定义：

```cpp
Paddle_API bool CALL_CONV YoloInitJson(const char* modelPath, const char* parameterjson);
```

- `modelPath`：YOLO ONNX 模型路径；使用 OpenVINO 或 TensorRT 后端时，也可使用对应后端支持的模型格式。
- `parameterjson`：YOLO 初始化参数 JSON 字符串。
- 返回值：成功返回 `true`，失败返回 `false`；错误信息可通过 `GetError` 获取。

## TensorRT 安装

TensorRT 后端需要 **TensorRT 11.1 + CUDA 12.9**。部署环境为 Windows 或 Linux x64，需使用 NVIDIA GPU、兼容 CUDA 12.9 的驱动和允许 GPU 推理的许可证。

| 依赖 | NVIDIA 官方下载 |
| --- | --- |
| TensorRT 11.1.0.106 | [Windows x64（ZIP）](https://developer.download.nvidia.com/compute/machine-learning/tensorrt/11.1.0/zip/TensorRT-Enterprise-11.1.0.106-Windows-amd64-cuda-12.9-Release-external.zip) · [Linux x86_64（TAR.ZST）](https://developer.download.nvidia.com/compute/machine-learning/tensorrt/11.1.0/tars/TensorRT-Enterprise-11.1.0.106-Linux-x86_64-cuda-12.9-Release-external.tar.zst) |
| CUDA 12.9 | [CUDA 12.9.2 下载页](https://developer.nvidia.com/cuda-12-9-2-download-archive) |

1. 安装 CUDA 12.9，解压对应平台的 TensorRT 压缩包，并选择同平台的 `CoreOCRRuntime.TensorRT.GPU.win-x64` 或 `CoreOCRRuntime.TensorRT.GPU.linux-x64`。
2. Windows 将 TensorRT 的 DLL 目录加入应用进程的 `PATH`，或将 DLL 与 `PaddleOCROnnx.dll` 放在同一运行目录。确保可加载 `nvinfer_11.dll`、`nvonnxparser_11.dll`、配套的 builder resource DLL 和 CUDA 运行库。
3. Linux 将 TensorRT 的 `lib` 目录加入系统动态库搜索路径或 `LD_LIBRARY_PATH`。确保可加载 `libnvinfer.so.11`、`libnvonnxparser.so.11`、配套的 builder resource 库和 CUDA 运行库。

## OCR 性能测试

### 测试说明

- 模型为 PP-OCRv6 tiny。
- 测试图片为同一张洗发水图。
- 每个后端先执行 2 次初始化预热，再循环 60 次，取后 50 次统计。
- 推理线程参数为 8。
- 方向分类（cls）已开启，`mostAngle=true`。
- 其他耗时为全流程减去检测、方向分类和文字识别耗时，包括裁剪、旋转、结果组装与排序。
- CPU 后端使用 `use_gpu=false`，GPU 后端使用设备 0。
- 测试范围为单张图片的 OCR。FPS 按 `1000 / 整图平均耗时（ms）` 换算。「相对最快耗时」表示平台内相对最低平均耗时的倍数，保留两位小数。

### 测试环境

- 操作系统为 Windows 11 和 Ubuntu 24.04 LTS，CPU 均为 Intel Core Ultra 7 265K。
- 两份报告均记录了 NVIDIA GeForce RTX 5070 Ti。Windows 报告还列出了 Intel Graphics。TensorRT 使用 NVIDIA GPU，OpenVINO GPU 使用 Intel GPU。

### Windows 11 测试结果

| 后端 | 设备 | 状态 | 整图平均 ms | P50 ms | P95 ms | FPS | 检测 ms | 方向分类 ms | 识别 ms | 其他 ms | 相对最快耗时 |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| TensorRT GPU x64 | GPU | 通过 | 19.68 | 20.1 | 21.82 | 50.82 | 2.77 | 3.81 | 12.32 | 0.78 | 1.00x |
| ONNX CPU x64 | CPU | 通过 | 27.63 | 27.48 | 28.73 | 36.2 | 8.6 | 5.8 | 12.49 | 0.73 | 1.41x |
| ONNX CPU x86 | CPU | 通过 | 71.22 | 70.23 | 78.92 | 14.04 | 22.04 | 11.42 | 36.91 | 0.86 | 3.63x |
| OpenVINO CPU x64 | CPU | 通过 | 26.2 | 25.96 | 28.14 | 38.17 | 5.55 | 4.86 | 15.09 | 0.7 | 1.34x |
| OpenVINO GPU x64 | GPU | 通过 | 66.14 | 66.03 | 68.11 | 15.12 | 17.61 | 7.23 | 40.52 | 0.77 | 3.37x |
| ONNX DirectML x64 | GPU | 通过 | 19.6 | 19.61 | 20.16 | 51.01 | 4.33 | 2.95 | 11.61 | 0.71 | 1.00x |
| ONNX DirectML x86 | GPU | 通过 | 47.1 | 46.69 | 49.09 | 21.23 | 5.17 | 3.15 | 37.91 | 0.88 | 2.40x |

### Ubuntu 24.04 LTS 测试结果

| 后端 | 设备 | 状态 | 整图平均 ms | P50 ms | P95 ms | FPS | 检测 ms | 方向分类 ms | 识别 ms | 其他 ms | 相对最快耗时 |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| TensorRT GPU x64 | GPU | 通过 | 18.29 | 18.15 | 22.06 | 54.67 | 2.77 | 3.48 | 11.47 | 0.56 | 1.00x |
| ONNX CPU x64 | CPU | 通过 | 35.03 | 34.88 | 36.53 | 28.54 | 10 | 7.04 | 17.41 | 0.59 | 1.92x |
| OpenVINO CPU x64 | CPU | 通过 | 29.22 | 29.2 | 31.24 | 34.22 | 5.59 | 3.92 | 19.1 | 0.62 | 1.60x |
| OpenVINO GPU x64 | GPU | 通过 | 101.21 | 100.29 | 108.61 | 9.88 | 21.48 | 10.16 | 68.85 | 0.72 | 5.53x |

## 开发交流群

欢迎加入QQ群475159576交流,或者添加QQ：2380243976,若您喜欢本项目，请点击免费的Star

<img src="./CoreOCROnnx.SDK/OCRRuntime/qq.png" width="300px;" />

## 捐助

如果这个项目对您有所帮助，请扫下方二维码打赏一杯咖啡。

<img src="./CoreOCROnnx.SDK/OCRRuntime/donate.jpg" width="300px;" />

## 更新日志

### v4.3.0 `2026.11.30`

- 重点优化原生推理库 `PaddleOCROnnx.dll`，大幅提升后端 OCR 识别速度。[性能测试](#ocr-性能测试)
- 将 Windows OpenVINO 的 CPU 和 Intel GPU 运行时合并为一个包，并新增同样支持 CPU 和 Intel GPU 的 Linux x64 包。

### v4.2.1 `2026.9.22`

- 升级 OCR 运行库以加快识别，默认使用 8 个 CPU 推理线程，并允许配置 OCR 引擎实例数以提高并发吞吐量。
- 支持中文模型和图片路径，可按需返回单字坐标。
- 更新 C++、C#、Go、Python 和 WinForms 示例，改进 WinForms 批量识别的异步处理与日志输出。[GitHub 发布说明](https://github.com/PaddleOCRCore/CoreOCROnnx/releases/tag/v4.2.1)

### v4.1.0 `2026.7.15`
- 增加后端TensorRT支持。
### v4.0.0 `2026.6.7`
- 增加Yolo支持，增加OpenVino支持
### v1.0.0 `2026.1.18`
- 初版发行: CoreOCROnnx.WebApi

## ⭐️ Star

[![Star History Chart](https://api.star-history.com/svg?repos=PaddleOCRCore/CoreOCROnnx&type=Date)](https://star-history.com/#PaddleOCRCore/CoreOCROnnx&Date)

## 📄 许可证书

本项目的发布受 [Apache License Version 2.0](./LICENSE) 许可认证, 欢迎大家使用和贡献。

## CoreOCROnnx 及配套易语言模块使用限制与免责声明
本声明适用于 CoreOCROnnx 核心识别引擎、CoreOCR 易语言调用模块及所有随附的示例程序、接口文档、辅助工具（以下统称“本软件”）。在使用本软件前，请您仔细阅读本声明全部内容。您的下载、安装、复制或使用行为，将被视为已充分理解并同意本声明的全部条款。

一、合法使用前提
您仅可在完全遵守所有适用法律法规、且已获得对应场景下全部合法授权的前提下，使用本软件提供的屏幕截图、文字识别、目标检测等功能。任何超出合法授权范围的使用行为，均属于本声明明确禁止的违规行为。

二、明确禁止的使用场景
‌游戏辅助与外挂类禁止行为‌
您不得利用本软件开发、测试、运行、销售或向他人传播任何游戏辅助工具、外挂程序、自动化作弊脚本。包括但不限于通过本软件的窗口截图、文字识别、目标检测能力实现自动瞄准、自动战斗、挂机刷取游戏资源、自动完成任务、规避或干扰游戏反作弊机制等破坏游戏公平性的功能。
您也不得通过二次封装本软件、对外提供远程识别接口、代他人处理识别请求等方式，间接协助第三方实施上述游戏违规行为。

‌违法侵权类禁止行为‌
您不得利用本软件实施诈骗、盗取他人账号密码、非法监控他人活动、窃取商业秘密等任何违反法律法规的活动。
未经屏幕所有者、内容相关方的明确书面授权，您不得擅自截取他人屏幕画面、识别私人通信内容、提取敏感个人信息；也不得非法收集、存储、使用、向他人出售或传播个人身份信息、账号凭据、隐私数据及其他受法律保护的信息内容。

三、责任划分与免责约定
若您违反本声明第二条约定的禁止性条款，所有由此产生的全部后果由您本人独立承担，包括但不限于游戏账号封禁、设备受限、自身或第三方的经济损失、平台追责、行政机关处罚乃至相应的刑事法律责任。
在中华人民共和国法律允许的最大范围内，本软件的开发者、发布者均不对您的违规使用行为及其产生的任何后果承担任何直接或间接责任，也无义务为您的违规行为提供任何形式的协助、辩护或补偿。
本声明中的任何内容，均不构成对法律规定不得免除、不得限制的法定责任的排除或缩减。
