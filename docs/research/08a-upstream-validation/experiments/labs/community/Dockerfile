FROM ubuntu@sha256:168a88cc61bdd95c8f871e3903d4e0a525e340c2b28a70dadd6d1503ecc7c391
LABEL org.opencontainers.image.title="YARP community research foundation"
ENV TZ=UTC LANG=C.UTF-8 LC_ALL=C.UTF-8 PYTHONUNBUFFERED=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 DOTNET_NOLOGO=1
# Only OS bootstrap here. Package acquisition, SDK provisioning, restore/build run in capped services.
RUN apt-get update && apt-get install -y --no-install-recommends ca-certificates curl git python3 libicu74 libssl3t64 zlib1g libgssapi-krb5-2 libstdc++6 && rm -rf /var/lib/apt/lists/* \
    && groupadd --gid 10001 lab && useradd --uid 10001 --gid 10001 --create-home lab \
    && mkdir -p /state /evidence /opt/lab && chown -R 10001:10001 /state /evidence \
    && dpkg-query -W -f='${Package}\t${Version}\n' > /opt/lab/os-packages.tsv
COPY inputs.json lab.py source_inputs.py /opt/lab/
USER 10001:10001
WORKDIR /state
ENTRYPOINT ["timeout","--kill-after=5s","2400s","python3","/opt/lab/lab.py"]

