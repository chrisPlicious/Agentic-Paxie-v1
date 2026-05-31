#!/bin/bash
set -e

psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<-EOSQL
    CREATE DATABASE "NpaxIdentity";
    CREATE DATABASE "DocumentIngestion";
EOSQL

# Enable pgvector on DocumentIngestion
psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "DocumentIngestion" <<-EOSQL
    CREATE EXTENSION IF NOT EXISTS vector;
EOSQL

# Enable pgvector on NpaxChatAssistant (in case any vector queries hit it)
psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<-EOSQL
    CREATE EXTENSION IF NOT EXISTS vector;
EOSQL
