FROM debian:stable-slim

# Instala o gforth
RUN apt-get update && apt-get install -y gforth && apt-get clean

WORKDIR /app

# Copia os arquivos do projeto
COPY . /app

# Comando para iniciar a calculadora
CMD