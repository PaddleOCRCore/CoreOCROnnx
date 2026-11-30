"""Windows x64 free CPU example. Install with python -m pip install coreocr."""

from pathlib import Path

from coreocr import CoreOCROnnx

HERE = Path(__file__).resolve().parent
IMAGE = HERE / "input.jpg"

# Optional license activation for Windows CPU.
# CoreOCROnnx.ActivateLicense(HERE / "models" / "paddleoce.lic")

# OCR
ocr_config = {
    # "models_root": HERE / "models",  # 启用此项后从本地目录加载模型
    "det_infer": "PP-OCRv6_tiny_det.onnx",
    "cls_infer": "ch_PP-LCNet_x0_25_textline_ori_cls_mobile.onnx",
    "rec_infer": "PP-OCRv6_tiny_rec.onnx",
    "keyFile": "ppocrv6tiny_dict.txt",  # 与识别模型配套的字典
    "OCRLicense": None,  # 可选的 OCR 许可证路径
    "use_gpu": False,  # pip 版运行在 CPU 上
    "gpu_id": 0,  # GPU 参数，CPU 模式无需修改
    "gpu_mem": 4000,  # GPU 参数，CPU 模式无需修改
    "cpu_mem": 0,
    "cpu_threads": 8,
    "ocr_instance_count": 3,
    "padding": 0,  # 图像外边距，单位为像素
    "maxSideLen": 1024,  # 图像最长边限制，0 表示不缩放
    "boxScoreThresh": 0.5,  # 文本框置信度阈值
    "boxThresh": 0.3,  # 文本检测二值化阈值
    "unClipRatio": 1.6,  # 文本框扩张倍率
    "doAngle": True,  # 启用方向分类
    "mostAngle": True,  # 方向分类使用角度投票
    "visualize": True,  # 生成 OCR 标注图
    "enable_log": False,
    "isOutputConsole": False,
    "returnCharBoxes": False,  # 返回字符框
}
CoreOCROnnx.Init(ocr_config)
try:
    ocr = CoreOCROnnx.Detect(IMAGE)
    print(ocr["strRes"])
    if ocr_config["visualize"]:
        ocr.vis(HERE / "ocr_result.jpg")
finally:
    CoreOCROnnx.FreeEngine()

# YOLO
CoreOCROnnx.YoloInitJson(parameterJson={"confidence_threshold": 0.25})
try:
    yolo = CoreOCROnnx.YoloDetect(IMAGE)
    print(f"Detections: {yolo['count']}")
    for detection in yolo["detections"]:
        print(detection.get("class_name", detection["class_id"]), detection["confidence"])
    yolo.vis(HERE / "yolo_result.jpg")
finally:
    CoreOCROnnx.YoloFreeEngine()
