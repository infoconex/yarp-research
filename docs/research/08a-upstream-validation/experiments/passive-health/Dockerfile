# Reuse the accepted shared OS foundation; only package files are copied here.
FROM shared_foundation
COPY harness /opt/ph/harness
COPY functional /opt/ph/functional
COPY package.py /opt/ph/package.py
USER 10001:10001
ENTRYPOINT ["python3","/opt/ph/package.py"]
