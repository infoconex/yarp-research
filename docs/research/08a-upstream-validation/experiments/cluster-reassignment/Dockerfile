# Reuse the accepted shared OS foundation; only package files are copied here.
FROM shared_foundation
COPY harness /opt/cr/harness
COPY functional /opt/cr/functional
COPY package.py /opt/cr/package.py
USER 10001:10001
ENTRYPOINT ["python3","/opt/cr/package.py"]
