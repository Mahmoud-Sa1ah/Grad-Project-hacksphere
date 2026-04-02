FROM python:3.12-alpine
RUN pip install --no-cache-dir flask
COPY app.py /app/app.py
WORKDIR /app

RUN addgroup -S chall_group && adduser -S chall_user -G chall_group && \
    chown -R chall_user:chall_group /app
USER chall_user

EXPOSE 80
CMD ["python", "app.py"]
