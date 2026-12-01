# Docker 部署 CoreOCROnnx WebAPI

需要支持 Linux `amd64` 容器的 Docker Engine 和 Docker Compose。镜像使用 .NET 10 和 ONNX Runtime CPU，附带 PP-OCRv6 tiny 和 YOLOv8s 模型。从仓库根目录运行下面的命令。

```bash
docker compose -f docker/compose.yaml up -d --build --wait
```

默认将宿主机 TCP `17865` 映射到容器 TCP `17865`，并监听所有 IPv4 地址。宿主机可访问 `http://127.0.0.1:17865`，同一局域网内的设备使用宿主机的局域网 IP 和 `17865` 端口。接口调试页为 `/scalar`。可用环境变量 `COREOCR_BIND_ADDRESS` 和 `COREOCR_PORT` 调整宿主机绑定地址和端口，容器端口保持 `17865`。首次构建需要访问 NuGet、GitHub、Microsoft Container Registry 和 Ubuntu 软件源。

## 在宿主机管理模型、授权和配置

| 宿主机路径 | 容器路径 | 用途 |
| --- | --- | --- |
| `docker/models/` | `/app/models/` | OCR 模型、字典、YOLO 模型和 Linux 授权 |
| `docker/appsettings.json` | `/app/appsettings.json` | WebAPI 配置，从宿主机编辑 |

容器启动时会把镜像中的默认模型及字典补到宿主机的 `docker/models/`。同名文件保留原内容。可直接更换模型文件，也可修改 `appsettings.json` 的 `OCRConfig`、`YOLOConfig` 来选择其他模型。配置中的相对模型目录和授权路径以 `/app` 为基准。

保存配置或替换模型和授权后，从仓库根目录执行下面的命令。重建容器会重新挂载配置文件，也会重新初始化引擎。

```bash
docker compose -f docker/compose.yaml up -d --force-recreate --wait
```

## 首次激活 Linux 授权

Linux 默认授权文件为 `docker/models/paddleocr-linux.lic`，首次启动会从镜像补齐随包的授权文件。已有独立授权时可替换该文件，或在首页上传 `.lic` 文件。网页上传会写入配置指定的路径。旧版文件名 `paddleocr-lnux.lic` 仍可使用。替换文件后重建容器，再上传图片测试文字识别和目标检测。

从旧镜像升级时，启动脚本会把卷内的旧授权复制到宿主机的默认授权路径，已有文件优先。Compose 命名卷 `license` 继续保存容器的机器标识。运行 `down -v` 会删除该标识，重新生成后可能需要重新申请授权。

## 查看日志与更新

```bash
docker compose -f docker/compose.yaml ps
docker compose -f docker/compose.yaml logs --tail=100 ocrwebapi
```

更新源码后，重新运行首次部署命令即可构建并启动新镜像。

## GitHub Actions

`test` 在 `master` 更新和发起针对 `master` 的 PR 时验证 Windows x64 发布及 Linux x64 容器，也可手动运行。`docker` 可在 Actions 页面手动运行，默认只构建并验证镜像。勾选 `publish` 后推送到 Docker Hub。从 `master` 手动发布时，还可以勾选 `update_latest`。

在 GitHub 仓库的 **Settings → Secrets and variables → Actions** 中设置以下仓库级配置。

| 类型 | 名称 | 值 |
| --- | --- | --- |
| Repository variable | `DOCKERHUB_IMAGE` | `paddleocrcore/coreocr-webapi` |
| Repository variable | `DOCKERHUB_USERNAME` | 有推送权限的 Docker Hub 登录账号 |
| Repository secret | `DOCKERHUB_TOKEN` | 该账号具有推送权限的访问令牌 |

推送 `vX.Y.Z` 稳定版本标签会分别启动 `docker` 和 `release` 工作流。`docker` 在容器验证通过后推送版本、提交和 `latest` 镜像标签。`release` 独立发布 GitHub Release。推送 `vX.Y.Z-rc.1` 等预发布标签只启动 Docker 构建和验证。手动运行 `docker` 可按需发布镜像，选择预发布标签时只执行验证。
