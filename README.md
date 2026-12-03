# DocFlow - Smart Document & InvoiceHub

Upload invoices (PDF/images) -> AI extracts structured data -> validated results stored in PostgreSQL

## Local infrastructure

    cp .env.example .env
    docker compose up -d

| Service    | URL                    |
| ---------- | ---------------------- |
| RabbitMQ   | http://localhost:15672 |
| S3 (API)   | http://localhost:8333  |
| S3 (files) | http://localhost:8888  |
| PostgreSQL | localhost:5433         |
