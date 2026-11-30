"""Windows x64 GPU example using a native CoreOCR runtime."""

import base64
import ctypes as ct
import json
import os
from pathlib import Path


HERE = Path(__file__).resolve().parent
RUNTIME = HERE / "runtime"
MODELS = HERE / "models"
IMAGE = HERE / "input.jpg"
LICENSE_FILE = MODELS / "paddleoce.lic"
GPU_ID = 0

dll_directory = os.add_dll_directory(str(RUNTIME))
dll = ct.WinDLL(str(RUNTIME / "PaddleOCROnnx.dll"))

string = ct.c_char_p
pointer = ct.c_void_p
for name, (result_type, argument_types) in {
    "ActivateLicense": (ct.c_bool, [string]),
    "GetError": (pointer, []),
    "FreeResultBuffer": (None, [pointer]),
    "Initjson": (ct.c_bool, [string] * 5),
    "Detect": (pointer, [string]),
    "FreeEngine": (ct.c_int, []),
    "YoloInitJson": (ct.c_bool, [string, string]),
    "YoloDetect": (pointer, [string]),
    "YoloFreeEngine": (ct.c_int, []),
}.items():
    function = getattr(dll, name)
    function.restype = result_type
    function.argtypes = argument_types


def read_string(buffer):
    if not buffer:
        return ""
    try:
        return ct.string_at(buffer).decode("utf-8")
    finally:
        dll.FreeResultBuffer(buffer)


def check(success, operation):
    if not success:
        raise RuntimeError(f"{operation}: {read_string(dll.GetError()) or 'native call failed'}")


def read_result(buffer, operation):
    check(buffer, operation)
    result = json.loads(read_string(buffer))
    if result.get("status") == "error":
        raise RuntimeError(f"{operation}: {result['error']['message']}")
    return result


check(dll.ActivateLicense(str(LICENSE_FILE).encode("utf-8")), "ActivateLicense")
image = str(IMAGE).encode("utf-8")

# OCR
det_model = MODELS / "PP-OCRv6_tiny_det.onnx"
cls_model = MODELS / "ch_PP-LCNet_x0_25_textline_ori_cls_mobile.onnx"
rec_model = MODELS / "PP-OCRv6_tiny_rec.onnx"
dictionary = MODELS / "ppocrv6tiny_dict.txt"
ocr_config = {
    "use_gpu": True,
    "gpu_id": GPU_ID,
    "gpu_mem": 4000,  # 含义取决于所选后端
    "cpu_mem": 0,
    "cpu_threads": 8,
    "cls_batch_size": 16,  # 方向分类批量大小，范围 1–16
    "ocr_instance_count": 1,
    "padding": 0,  # 图像外边距，单位为像素
    "maxSideLen": 960,  # 图像最长边限制，0 表示不缩放
    "boxScoreThresh": 0.5,  # 文本框置信度阈值
    "boxThresh": 0.3,  # 文本检测二值化阈值
    "unClipRatio": 1.6,  # 文本框扩张倍率
    "doAngle": True,  # 启用方向分类
    "mostAngle": True,  # 方向分类使用角度投票
    "visualize": True,  # 生成 OCR 标注图
    "return_visualization": True,  # 在检测结果中返回标注图
    "enable_log": False,
    "isOutputConsole": True,
    "returnCharBoxes": False,  # 返回字符框
    # TensorRT 后端可选参数
    # "trt_rec_graph_widths": [160, 192, 224, 256, 320],
    # "trt_rec_graph_memory_mib": 256,
}
check(dll.Initjson(
    str(det_model).encode("utf-8"),
    str(cls_model).encode("utf-8"),
    str(rec_model).encode("utf-8"),
    str(dictionary).encode("utf-8"),
    json.dumps(ocr_config).encode("utf-8"),
), "Initjson")
try:
    ocr = read_result(dll.Detect(image), "Detect")
    print(ocr["strRes"])
    if ocr_config["visualize"] and ocr_config["return_visualization"]:
        (HERE / "ocr_result.jpg").write_bytes(base64.b64decode(ocr["visualization_jpeg"]))
finally:
    check(dll.FreeEngine() == 0, "FreeEngine")

# YOLO
yolo_model = MODELS / "yolov8s.onnx"
yolo_config = {
    "use_gpu": True, "gpu_id": GPU_ID, "model_type": 1, "confidence_threshold": 0.25,
    "visualize": True, "return_visualization": True,
}
check(dll.YoloInitJson(str(yolo_model).encode("utf-8"), json.dumps(yolo_config).encode("utf-8")),
      "YoloInitJson")
try:
    yolo = read_result(dll.YoloDetect(image), "YoloDetect")
    print(f"Detections: {yolo['count']}")
    for detection in yolo["detections"]:
        print(detection.get("class_name", detection["class_id"]), detection["confidence"])
    (HERE / "yolo_result.jpg").write_bytes(base64.b64decode(yolo["visualization_jpeg"]))
finally:
    check(dll.YoloFreeEngine() == 0, "YoloFreeEngine")
