# FIAP X - Email Service
Microsserviço de envio de e-mails via fila RabbitMQ.

## Executar
```bash
dotnet run --project src/FiapX.EmailService
```

## Docker
```bash
docker build -t fiapx-email .
docker run -e RabbitMQ__HostName=host.docker.internal fiapx-email
```
