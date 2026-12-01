# CoreOCR WebAPI

CoreOCR WebAPI 极速离线 OCR 文字识别和 YOLO 目标检测。镜像支持 Linux `amd64`，使用 .NET 10 和 ONNX Runtime CPU，内置 PP-OCRv6 tiny 和 YOLOv8s 模型。

## 快速启动

```bash
docker run -d --name coreocr-webapi -p 17865:17865 --mount "type=bind,source=${PWD}/docker/models,target=/app/models" --mount type=volume,source=coreocr_license,target=/var/lib/coreocr paddleocrcore/coreocr-webapi:latest

`--mount` 需要宿主机的 `docker/models/` 目录已存在。镜像启动时会自动填充缺少的文件。`coreocr_license` 卷用于保存授权所用的容器机器标识。
```

- Web 页面 `http://localhost:17865`
- API 文档和在线调试 `http://localhost:17865/scalar`

运行指定版本时，把 `latest` 换成 Tags 页面上的版本标签。

## 持久化部署

使用 Docker Compose 可将模型、字典和 `appsettings.json` 映射到宿主机。首次启动会将缺少的默认模型复制到挂载目录，保留已有的同名文件。[Docker Compose 部署说明](https://github.com/PaddleOCRCore/CoreOCROnnx/blob/master/docker/README.md)
