#!/bin/sh
set -eu

# Use the host directory owner when it is a regular Linux user.
app_uid=$(stat -c '%u' /app/models)
app_gid=$(stat -c '%g' /app/models)
if [ "$app_uid" -eq 0 ]; then
    app_uid=$(id -u app)
    app_gid=$(id -g app)
fi

copy_missing() {
    source_file=$1
    target_file=$2
    mode=$3
    if [ -e "$target_file" ] || [ -L "$target_file" ]; then
        return
    fi

    temporary_file=$(mktemp "${target_file}.XXXXXX")
    trap 'rm -f "$temporary_file"' EXIT
    install -o "$app_uid" -g "$app_gid" -m "$mode" "$source_file" "$temporary_file"
    mv -nT "$temporary_file" "$target_file"
    rm -f "$temporary_file"
    trap - EXIT
}

machine_id_file=/var/lib/coreocr/machine-id
if [ ! -s "$machine_id_file" ]; then
    umask 077
    temporary_id_file=$(mktemp "${machine_id_file}.XXXXXX")
    trap 'rm -f "$temporary_id_file"' EXIT
    tr -d '-' < /proc/sys/kernel/random/uuid > "$temporary_id_file"
    mv "$temporary_id_file" "$machine_id_file"
    trap - EXIT
    umask 022
fi

if [ ! -e /var/lib/coreocr/license-migrated ]; then
    if [ ! -f /app/models/paddleocr-lnux.lic ]; then
        for old_license in /var/lib/coreocr/paddleocr-linux.lic /var/lib/coreocr/paddleocr-lnux.lic /var/lib/coreocr/paddleocr.lic; do
            if [ -f "$old_license" ]; then
                copy_missing "$old_license" /app/models/paddleocr-linux.lic 0600
                break
            fi
        done
    fi
    touch /var/lib/coreocr/license-migrated
fi

for model in /app/default-models/*; do
    if [ "${model##*/}" = paddleocr-linux.lic ] && [ -f /app/models/paddleocr-lnux.lic ]; then
        continue
    fi
    copy_missing "$model" "/app/models/${model##*/}" 0644
done

chown "$app_uid:$app_gid" /var/lib/coreocr "$machine_id_file" /app/Nlogs /app/wwwroot/UploadFile
exec setpriv --reuid "$app_uid" --regid "$app_gid" --clear-groups dotnet CoreOCROnnx.WebApi.dll "$@"
