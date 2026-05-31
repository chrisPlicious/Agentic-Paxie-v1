# PAXIE-prod Setup Guide

## Prerequisites

- **Docker Desktop** installed and running
- **pgAdmin** installed
- **Git** installed

---

## 1. Clone the Repository

```bash
git clone https://github.com/Npaxcsmatuguina/PAXIE-prod.git
```

## 2. Add Configuration Files

The following files will be provided to you separately. Place them in the correct directories:

- **Python API env** — `Agentic-RAG-Api/.env`
- **Frontend env** — `Paxie-Frontend/.env`
- **Nginx config** — `nginx/nginx.conf`

> Ask your team lead or project admin if you haven't received these files yet.

## 3. Add Startup Delay for Python AI

Open `docker-compose.yml` and find the `python-ai` service. Add a `sleep` to the command so it waits for the .NET backend to finish migrating the database:

from this:

```yaml
command: uvicorn src.main:app --host 0.0.0.0 --port 8000
```

to this:

```yaml
command: bash -c "sleep 30 && uvicorn src.main:app --host 0.0.0.0 --port 8000"
```

> **Note:** You can remove the `sleep 30` after the initial setup is up and running. This is only needed for first-time setup.

## 4. Run the Setup Script

Open a terminal, navigate to the project root, and run:

```powershell
cd PAXIE-prod
./setup.ps1
```

If you get an execution policy error, run this first:

```powershell
Set-ExecutionPolicy -Scope CurrentUser -ExecutionPolicy RemoteSigned
```

Then re-run `./setup.ps1`.

Once complete, you should see **"Setup Complete!"** in the terminal along with the ports and credentials.

## 5. Log in to the Admin Panel

1. Open [http://localhost:5173/admin/login](http://localhost:5173/admin/login)
2. Log in with the credentials shown in the terminal under "Setup Complete!":
   - **Username:** `admin`
   - **Password:** `Admin123!`
3. Once logged in, proceed to set up the database server through pgAdmin 4

## 6. Set Up the Database Server in pgAdmin

### Register the Server

1. Open **pgAdmin**
2. Right-click **Servers** → **Register** → **Server...**
3. Fill in the following:

| Tab            | Field                | Value                 |
| -------------- | -------------------- | --------------------- |
| **General**    | Name                 | _(anything you want)_ |
| **Connection** | Host                 | `localhost`           |
| **Connection** | Port                 | `6024`                |
| **Connection** | Maintenance database | `NpaxChatAssistant`   |
| **Connection** | Username             | `langchain`           |
| **Connection** | Password             | `langchain`           |

4. Click **Save**

### Verify Databases

Expand the server dropdown under **Databases**. You should see **3 databases**:

- `DocumentIngestion`
- `NpaxChatAssistant`
- `NpaxIdentity`

If `DocumentIngestion` is **missing**, create it manually:

1. Right-click **Databases** → **Create** → **Database...**
2. Set **Database name** to `DocumentIngestion`
3. Click **Save**

If all 3 databases are present, skip to Step 7.

## 7. Verify the Setup

1. Open **Swagger UI** at: [http://localhost:5000/swagger](http://localhost:5000/swagger)
2. Find the `/api/Auth/login` endpoint and execute it with:
   - **Username:** `admin`
   - **Password:** `Admin123!`
3. Scroll to the bottom and find the **Security** endpoint
4. Execute the **GET** request — you should receive a public key in the response:

```
MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA...
```

If you see the key returned, verify it in pgAdmin:
under NpaxChatAssistant → Schemas → public → Tables → Keys → View Data. it should have 1 row of data.

---

## Quick Reference

| Service        | URL                                                                    |
| -------------- | ---------------------------------------------------------------------- |
| Application    | [http://localhost:8090](http://localhost:8090)                         |
| Admin Panel    | [http://localhost:8090/admin/login](http://localhost:8090/admin/login) |
| Swagger API    | [http://localhost:5000/swagger](http://localhost:5000/swagger)         |
| Python AI Docs | [http://localhost:8000/docs](http://localhost:8000/docs)               |
| PostgreSQL     | `localhost:6024`                                                       |

## Useful Commands

```bash
docker compose logs -f        # View all logs
docker compose ps              # Check service status
docker compose down            # Stop all services
docker compose restart         # Restart all services
```
