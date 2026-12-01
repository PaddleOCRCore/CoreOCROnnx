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

using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Runtime.InteropServices;

namespace CoreOCROnnx.WebApi
{
    /// <summary>
    /// 
    /// </summary>
    public class ActionBase : ControllerBase
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="OResult"></param>
        /// <returns></returns>
        protected ObjectResult OKResult(object OResult)
        {
            ApiResult result = new ApiResult();
            result.Status = HttpStatusCode.OK;
            result.Data = OResult;
            result.ErrorMessage = "";
            return Ok(result);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="OResult"></param>
        /// <returns></returns>
        protected ObjectResult BadResult(object OResult)
        {
            ApiResult result = new ApiResult();
            result.Status = HttpStatusCode.BadRequest;
            result.Data = "";
            result.ErrorMessage = OResult.ToString();
            return Ok(result);
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class ApiResult
    {
        /// <summary>
        /// 
        /// </summary>
        public HttpStatusCode Status { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public object Data { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ErrorMessage { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class ErrorResult
    {
        /// <summary>
        /// 
        /// </summary>
        public string Message { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class RequestIdOcr
    {
        /// <summary>
        /// 图片Base64字符串
        /// </summary>
        public string Base64String { get; set; }
        /// <summary>
        /// front：身份证含照片的一面；back：身份证带国徽的一面。
        /// </summary>
        public string id_card_side { get; set; } = "front";
    }

    /// <summary>
    /// 
    /// </summary>
    public class RequestOcr
    {
        /// <summary>
        /// 图片Base64字符串
        /// </summary>
        public string Base64String { get; set; }
        /// <summary>
        /// 返回类型
        /// </summary>
        public string ResultType { get; set; } = "text";
    }

    /// <summary>
    /// YOLO Base64图片请求
    /// </summary>
    public class RequestYoloBase64
    {
        /// <summary>
        /// 图片Base64字符串
        /// </summary>
        public string Base64String { get; set; } = string.Empty;
    }

    /// <summary>
    /// YOLO配置
    /// </summary>
    public class YOLOConfig
    {
        /// <summary>
        /// 模型根目录，支持绝对路径或相对程序目录路径
        /// </summary>
        public string models_root { get; set; } = "models";
        /// <summary>
        /// YOLO ONNX模型文件名，默认相对程序models目录
        /// </summary>
        public string model_path { get; set; } = "yolov8s.onnx";
        /// <summary>
        /// 模型类型：Detect=1，Pose=2，Cls=3，Seg=7，OBB=8
        /// </summary>
        public int model_type { get; set; } = 1;
        /// <summary>
        /// 是否使用GPU
        /// </summary>
        public bool use_gpu { get; set; } = false;
        /// <summary>
        /// GPU id，使用GPU时有效
        /// </summary>
        public int gpu_id { get; set; } = 0;
        /// <summary>
        /// CPU预测时的线程数
        /// </summary>
        public int num_threads { get; set; } = 30;
        /// <summary>
        /// 置信度阈值
        /// </summary>
        public float confidence_threshold { get; set; } = 0.25f;
        /// <summary>
        /// NMS IoU阈值
        /// </summary>
        public float iou_threshold { get; set; } = 0.45f;
        /// <summary>
        /// 是否对结果进行可视化
        /// </summary>
        public bool visualize { get; set; } = true;
        /// <summary>
        /// 是否输出到文件日志
        /// </summary>
        public bool enable_log { get; set; } = false;
    }

    /// <summary>
    /// 
    /// </summary>
    public class OCRConfig
    {
        /// <summary>
        /// 模型根目录，支持绝对路径或相对程序目录路径
        /// </summary>
        public string models_root { get; set; } = "models";
        /// <summary>
        /// det_infer模型路径
        /// </summary>
        public string det_infer { get; set; }
        /// <summary>
        /// cls_infer模型路径
        /// </summary>
        public string cls_infer { get; set; }
        /// <summary>
        /// rec_infer模型路径
        /// </summary>
        public string rec_infer { get; set; }
        /// <summary>
        /// ppocr_keys.txt文件名全路径
        /// </summary>
        public string keyFile { get; set; }
        /// <summary>
        /// CPU内存占用上限，单位MB。-1表示不限制，达到上限将自动回收
        /// </summary>
        public int cpu_mem { get; set; } = 2000;
        /// <summary>
        /// CPU预测时的线程数，在机器核数充足的情况下，该值越大，预测速度越快，默认8
        /// </summary>
        public int cpu_threads { get; set; } = 8;
        /// <summary>
        /// 是否使用GPU
        /// </summary>
        public bool use_gpu { get; set; } = false;
        /// <summary>
        /// GPU id，使用GPU时有效
        /// </summary>
        public int gpu_id { get; set; } = 0;
        /// <summary>
        /// 使用GPU时内存
        /// </summary>
        public int gpu_mem { get; set; } = 4000;
        /// <summary>
        /// 图像预处理，在图片外周添加白边，用于提升识别率，文字框没有正确框住所有文字时，增加此值。
        /// </summary>
        public int padding { get; set; } = 20;
        /// <summary>
        /// 按图片最长边的长度，此值为0代表不缩放，例：1024，如果图片长边大于1024则把图像整
        /// </summary>
        public int maxSideLen { get; set; } = 1024;
        /// <summary>
        /// 文字框置信度门限，文字框没有正确框住所有文字时，减小此值。
        /// </summary>
        public float boxScoreThresh { get; set; } = 0.5f;
        /// <summary>
        /// 文字框置信度门限，文字框没有正确框住所有文字时，减小此值。
        /// </summary>
        public float boxThresh { get; set; } = 0.3f;
        /// <summary>
        /// 单个文字框大小倍率，越大时单个文字框越大。此项与图片的大小相关，越大的图片此值应该越大。
        /// </summary>
        public float unClipRatio { get; set; } = 1.6f;
        /// <summary>
        /// 只有图片倒置的情况下(旋转90~270度的图片)，才需要启用文字方向检测。
        /// </summary>
        public bool doAngle { get; set; } = false;
        /// <summary>
        /// 启用(1) / 禁用(0) 角度投票(整张图片以最大可能文字方向来识别)，当禁用文字方向检测时，此项也不起作用。
        /// </summary>
        public bool mostAngle { get; set; } = true;
        /// <summary>
        /// 是否对结果进行可视化
        /// </summary>

        public bool visualize { get; set; } = false;
        /// <summary>
        /// 是否输出到文件日志，在log目录下
        /// </summary>
        public bool enable_log { get; set; } = false;
        /// <summary>
        /// 是否输出到控制台日志
        /// </summary>
        public bool isOutputConsole { get; set; } = true;
        /// <summary>
        /// OCR引擎实例数量，默认1，最大10
        /// </summary>
        public int ocr_instance_count { get; set; } = 1;
        /// <summary>
        /// 是否在 OCR 结果的每个文本块中返回逐字符坐标。
        /// </summary>
        public bool returnCharBoxes { get; set; } = false;
        /// <summary>
        /// 授权文件路径，存在时初始化前自动激活
        /// </summary>
        public string OCRLicense { get; set; } = string.Empty;

        internal string ResolveLicensePath()
        {
            string defaultPath = Path.Combine(AppContext.BaseDirectory, "models",
                OperatingSystem.IsLinux() ? "paddleocr-linux.lic" : "paddleocr.lic");
            string path = string.IsNullOrWhiteSpace(OCRLicense)
                ? defaultPath
                : Path.GetFullPath(OCRLicense, AppContext.BaseDirectory);

            if (OperatingSystem.IsLinux())
            {
                string legacyPath = Path.Combine(AppContext.BaseDirectory, "models", "paddleocr-lnux.lic");
                if (path == legacyPath && !File.Exists(legacyPath))
                    return defaultPath;
                if (path == defaultPath && !File.Exists(defaultPath) && File.Exists(legacyPath))
                    return legacyPath;
            }

            return path;
        }
    }
}
