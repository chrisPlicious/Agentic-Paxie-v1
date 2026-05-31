#!/bin/bash

# =============================================================================
# N-PAX Ragelicious - Production Setup Script for Ubuntu Server
# =============================================================================

set -e  # Exit on error

echo "=============================================================="
echo "  N-PAX Ragelicious - Production Deployment Setup"
echo "=============================================================="
echo ""

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

# Check if Docker is installed
echo -e "${YELLOW}Checking Docker installation...${NC}"
if ! command -v docker &> /dev/null; then
    echo -e "${RED}✗ Docker is not installed!${NC}"
    echo "Please install Docker first:"
    echo "  curl -fsSL https://get.docker.com -o get-docker.sh"
    echo "  sudo sh get-docker.sh"
    echo "  sudo apt install docker-compose-plugin -y"
    exit 1
fi
echo -e "${GREEN}✓ Docker is installed${NC}"

# Check if Docker Compose is installed
if ! docker compose version &> /dev/null; then
    echo -e "${RED}✗ Docker Compose is not installed!${NC}"
    echo "Please install Docker Compose plugin:"
    echo "  sudo apt install docker-compose-plugin -y"
    exit 1
fi
echo -e "${GREEN}✓ Docker Compose is installed${NC}"
echo ""

# Check if we're in the right directory
if [ ! -f "docker-compose.prod.yml" ]; then
    echo -e "${RED}✗ docker-compose.prod.yml not found!${NC}"
    echo "Please run this script from the project root directory"
    exit 1
fi

# Prompt for configuration
echo -e "${CYAN}Production Configuration:${NC}"
echo ""

read -p "Enter server IP address: " SERVER_IP
if [ -z "$SERVER_IP" ]; then
    echo -e "${RED}✗ Server IP is required${NC}"
    exit 1
fi

read -p "Enter PostgreSQL password [default: langchain]: " POSTGRES_PASSWORD
POSTGRES_PASSWORD=${POSTGRES_PASSWORD:-langchain}

read -p "Enter JWT secret (min 32 chars) [auto-generate]: " JWT_SECRET
if [ -z "$JWT_SECRET" ]; then
    JWT_SECRET=$(openssl rand -base64 48)
    echo -e "${YELLOW}Auto-generated JWT secret${NC}"
fi

echo ""
echo -e "${YELLOW}Creating production .env file...${NC}"

cat > .env << EOF
# N-PAX Ragelicious Production Environment
# Generated: $(date)

# PostgreSQL
POSTGRES_PASSWORD=${POSTGRES_PASSWORD}

# JWT Configuration
JWT_SECRET=${JWT_SECRET}
JWT_ISSUER=http://${SERVER_IP}:8090
JWT_AUDIENCE=http://${SERVER_IP}:8090
EOF

echo -e "${GREEN}✓ .env file created${NC}"
echo ""

# Check Python API .env file
echo -e "${YELLOW}Checking Python API .env configuration...${NC}"
if [ ! -f "Agentic-RAG-Api/.env" ]; then
    echo -e "${RED}✗ Agentic-RAG-Api/.env not found!${NC}"
    echo "Please ensure the Python API .env file exists with PROVIDER configured"
    exit 1
fi

# Verify PROVIDER is uncommented
if ! grep -q "^PROVIDER" Agentic-RAG-Api/.env; then
    echo -e "${YELLOW}⚠ PROVIDER variable is commented or missing${NC}"
    echo "Uncommenting PROVIDER in Agentic-RAG-Api/.env..."
    sed -i 's/^# *PROVIDER/PROVIDER/' Agentic-RAG-Api/.env
fi
echo -e "${GREEN}✓ Python API .env configured${NC}"
echo ""

# Stop any existing containers
echo -e "${YELLOW}Stopping existing containers...${NC}"
docker compose -f docker-compose.prod.yml down 2>/dev/null || true
echo -e "${GREEN}✓ Cleanup complete${NC}"
echo ""

# Build and start services
echo -e "${YELLOW}Building Docker images...${NC}"
echo "This may take 10-15 minutes on first run..."
echo ""

docker compose -f docker-compose.prod.yml build

if [ $? -ne 0 ]; then
    echo -e "${RED}✗ Build failed${NC}"
    exit 1
fi

echo -e "${GREEN}✓ Build complete${NC}"
echo ""

echo -e "${YELLOW}Starting services...${NC}"
docker compose -f docker-compose.prod.yml up -d

if [ $? -ne 0 ]; then
    echo -e "${RED}✗ Failed to start services${NC}"
    exit 1
fi

echo -e "${GREEN}✓ Services started${NC}"
echo ""

# Wait for PostgreSQL
echo -e "${YELLOW}Waiting for PostgreSQL to be ready...${NC}"
max_attempts=60
attempt=0
ready=false

while [ $ready = false ] && [ $attempt -lt $max_attempts ]; do
    attempt=$((attempt + 1))
    echo "  Checking... ($attempt/$max_attempts)"

    if docker compose -f docker-compose.prod.yml exec -T postgres pg_isready -U langchain &>/dev/null; then
        ready=true
        echo -e "${GREEN}✓ PostgreSQL is ready!${NC}"
    else
        sleep 3
    fi
done

if [ $ready = false ]; then
    echo -e "${RED}✗ PostgreSQL failed to start${NC}"
    echo "Check logs with: docker compose -f docker-compose.prod.yml logs postgres"
    exit 1
fi

echo ""

# Wait for backend
echo -e "${YELLOW}Waiting for backend to initialize...${NC}"
sleep 20
echo -e "${GREEN}✓ Backend should be ready${NC}"
echo ""

# Create admin user via API
echo -e "${YELLOW}Creating admin user via API...${NC}"
sleep 5

response=$(curl -s -w "\n%{http_code}" -X POST http://localhost:8090/api/Auth/CreateAdmin \
  -H "Content-Type: application/json" \
  -d '{
    "userName": "aadxadmin",
    "email": "aadx@admin.local",
    "password": "A@dX@1234!",
    "firstName": "admin",
    "lastName": "admin",
    "createAt": "2026-02-18T02:52:38.545Z"
  }')

http_code=$(echo "$response" | tail -n1)

if [ "$http_code" = "200" ]; then
    echo -e "${GREEN}✓ Admin user created successfully${NC}"
elif [ "$http_code" = "400" ]; then
    echo -e "${YELLOW}⚠ Admin user may already exist${NC}"
else
    echo -e "${YELLOW}⚠ Admin user creation returned status: $http_code${NC}"
    echo "You may need to create the admin manually"
fi

echo ""

# Check service health
echo -e "${YELLOW}Checking service health...${NC}"
docker compose -f docker-compose.prod.yml ps
echo ""

echo "=============================================================="
echo -e "${GREEN}  Deployment Complete! 🎉${NC}"
echo "=============================================================="
echo ""
echo "Application is running at:"
echo -e "  → ${CYAN}http://${SERVER_IP}:8090${NC}"
echo ""
echo "Admin Panel:"
echo -e "  → ${CYAN}http://${SERVER_IP}:8090/admin/login${NC}"
echo ""
echo -e "${YELLOW}Login Credentials:${NC}"
echo "  Username: aadxadmin"
echo "  Email:    aadx@admin.local"
echo "  Password: A@dX@1234!"
echo ""
echo -e "${YELLOW}Useful Commands:${NC}"
echo "  View logs:        docker compose -f docker-compose.prod.yml logs -f"
echo "  Stop services:    docker compose -f docker-compose.prod.yml down"
echo "  Restart services: docker compose -f docker-compose.prod.yml restart"
echo "  View status:      docker compose -f docker-compose.prod.yml ps"
echo "  Backend logs:     docker compose -f docker-compose.prod.yml logs -f backend"
echo "  Python AI logs:   docker compose -f docker-compose.prod.yml logs -f python-ai"
echo ""
echo -e "${RED}⚠  Security Reminders:${NC}"
echo "  1. Update AI provider credentials via admin dashboard"
echo "  2. Configure firewall (ufw) to restrict access:"
echo "     sudo ufw allow 8090/tcp"
echo "     sudo ufw enable"
echo "  4. (Optional) Set up SSL/TLS certificates for HTTPS"
echo "  5. (Optional) Set up Nginx on host for SSL termination"
echo ""
echo -e "${CYAN}Configuration saved in .env file${NC}"
echo ""
