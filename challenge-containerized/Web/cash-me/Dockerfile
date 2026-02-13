FROM python:3.11-alpine

RUN addgroup -S chall_group && adduser -S chall_user -G chall_group

WORKDIR /app

COPY app.py /app/app.py
COPY templates/ /app/templates/

RUN pip install flask --no-cache-dir && \
    chown -R chall_user:chall_group /app

USER chall_user

EXPOSE 80

ENTRYPOINT ["python", "app.py"]
