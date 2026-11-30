# CoreOCR Python 示例

三个脚本可独立运行。把 `input.jpg` 放到脚本旁，或修改脚本里的 `IMAGE`。在该目录直接运行对应脚本，程序先执行 OCR，再执行 YOLO，并在脚本旁保存 `ocr_result.jpg` 和 `yolo_result.jpg`。模型、输出和许可证路径均可在脚本内修改。

## Windows 免费 CPU

使用 64 位 Python 3.9 或以上版本。Windows CPU 默认免激活。需要激活时，取消脚本中 `ActivateLicense` 那一行的注释，默认读取 `models/paddleoce.lic`。[coreocr PyPI 发布页](https://pypi.org/project/coreocr/)

```bash
python -m pip install coreocr
python WindowsCpuDemo.py
```

## Windows GPU

使用 64 位 Python。下载所需的 Windows x64 GPU 后端（DirectML、OpenVINO GPU 或 TensorRT GPU），将 `PaddleOCROnnx.dll` 和同包的依赖文件放到脚本旁的 `runtime` 目录。切换后端时，整套替换该目录下的运行时文件。TensorRT 所需的外部依赖见仓库主文档。[运行时下载](https://github.com/PaddleOCRCore/CoreOCROnnx/releases) · [后端与依赖说明](../../README.md)

选择 OpenVINO 时，使用统一包 `CoreOCRRuntime.OpenVino.win-x64` 的原生文件。脚本中的 `use_gpu=True` 会选择 Intel GPU。

将 GPU 许可证保存为 `models/paddleoce.lic`，把脚本中用到的模型和字典放到 `models` 目录。若使用后端专用格式，请在脚本中修改相应的模型路径。

```bash
python WindowsGpuDemo.py
```

## Linux CPU

使用 x86_64、glibc 2.39 或以上版本，以及 64 位 Python 3.9 或以上版本。将许可证放到脚本旁的 `models/paddleoce-linux.lic`。

```bash
python3 -m pip install coreocr
python3 LinuxDemo.py
```

OCR 参数可直接在各脚本的 `ocr_config` 中修改。`visualize` 设为 `False` 时只输出识别文字。Windows 和 Linux 的 pip 版默认使用 PP-OCRv6 tiny 和 YOLOv8s，首次初始化会下载模型，缓存齐全后可离线运行。使用本地 OCR 模型时取消 `models_root` 的注释，使用本地 YOLO 模型时向 `YoloInitJson` 传入 `modelPath`。

如需申请码，Windows 可运行下载包中的 `CoreOCROnnxLicenseCode.exe`，Linux 可调用 `CoreOCROnnx.GetLicenseRequestCode()`。
