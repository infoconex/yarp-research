ARG BASE_IMAGE
FROM ${BASE_IMAGE}
ARG BASE_IMAGE
LABEL org.opencontainers.image.title="YARP research lab foundation" org.opencontainers.image.base.name="${BASE_IMAGE}"
ENV TZ=UTC LANG=C.UTF-8 LC_ALL=C.UTF-8 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_NOLOGO=1
RUN apt-get update && apt-get install -y --no-install-recommends ca-certificates curl git python3 libicu74 libssl3t64 zlib1g libgssapi-krb5-2 libstdc++6 && rm -rf /var/lib/apt/lists/* \
    && groupadd --gid 10001 lab && useradd --uid 10001 --gid 10001 --create-home lab \
    && mkdir -p /work /evidence /opt/lab /opt/dotnet && chown -R 10001:10001 /work /evidence /opt/dotnet \
    && dpkg-query -W -f='${Package}\t${Version}\n' > /opt/lab/os-packages.tsv
COPY scripts/smoke.py scripts/install-toolchain.py versions.json /opt/lab/
USER 10001:10001
WORKDIR /work
CMD ["timeout","--kill-after=5s","60s","python3","/opt/lab/smoke.py"]

