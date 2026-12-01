FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl unzip \
    && rm -rf /var/lib/apt/lists/*

RUN mkdir /ocr-packages \
    && curl -fsSL --retry 3 \
       https://www.nuget.org/api/v2/package/CoreOCRRuntime.Onnx.CPU.linux-x64/4.3.0 \
       -o /ocr-packages/CoreOCRRuntime.Onnx.CPU.linux-x64.4.3.0.nupkg

RUN curl -fsSL --retry 3 \
       https://github.com/PaddleOCRCore/CoreOCROnnx/releases/download/v4.3.0/CoreOCR.yyy_x86_V4.3.0-20261130.zip \
       -o /tmp/coreocr-demo.zip \
    && echo '5487638da7c69c11d68e163d7d58bdbcedc100b0354183f23d8a9183bcbca0db  /tmp/coreocr-demo.zip' | sha256sum -c - \
    && unzip -p /tmp/coreocr-demo.zip CoreOCRV4.3.0/models/yolov8s.onnx > /tmp/yolov8s.onnx \
    && rm /tmp/coreocr-demo.zip

WORKDIR /src
COPY CoreOCROnnx.SDK/CoreOCROnnx.SDK.csproj CoreOCROnnx.SDK/
COPY CoreOCROnnx.WebApi/CoreOCROnnx.WebApi.csproj CoreOCROnnx.WebApi/
RUN dotnet restore CoreOCROnnx.WebApi/CoreOCROnnx.WebApi.csproj \
    -p:RuntimeIdentifier=linux-x64 -p:RestoreAdditionalProjectSources=/ocr-packages \
    -p:CoreOCRRuntimeKeepNativeInRidFolder=false

COPY CoreOCROnnx.SDK/ CoreOCROnnx.SDK/
COPY CoreOCROnnx.WebApi/ CoreOCROnnx.WebApi/
RUN dotnet publish CoreOCROnnx.WebApi/CoreOCROnnx.WebApi.csproj \
    --configuration Release --runtime linux-x64 --no-self-contained --no-restore \
    -p:CoreOCRRuntimeKeepNativeInRidFolder=false --output /publish \
    && cp /tmp/yolov8s.onnx /publish/models/yolov8s.onnx \
    && test -s /publish/PaddleOCROnnx.so \
    && test -s /publish/libSkiaSharp.so \
    && test -s /publish/models/PP-OCRv6_tiny_det.onnx \
    && test -s /publish/models/PP-OCRv6_tiny_rec.onnx \
    && test -s /publish/models/ch_PP-LCNet_x0_25_textline_ori_cls_mobile.onnx \
    && test -s /publish/models/ppocrv6tiny_dict.txt \
    && mv /publish/models /publish/default-models

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS runtime

RUN apt-get update \
    && apt-get install -y --no-install-recommends \
       curl libopencv-core406t64 libopencv-dnn406t64 libopencv-imgcodecs406t64 libopencv-imgproc406t64 \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=build /publish/ ./
COPY docker/entrypoint.sh /usr/local/bin/coreocr-entrypoint.sh
RUN sed -i 's/\r$//' /usr/local/bin/coreocr-entrypoint.sh \
    && install -d -o app -g app -m 0750 /var/lib/coreocr /app/Nlogs /app/wwwroot/UploadFile /app/models \
    && ln -sfn /var/lib/coreocr/machine-id /etc/machine-id

ENV ASPNETCORE_HTTP_PORTS=17865
EXPOSE 17865

ENTRYPOINT ["/bin/sh", "/usr/local/bin/coreocr-entrypoint.sh"]
