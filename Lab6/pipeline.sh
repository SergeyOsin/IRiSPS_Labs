#!/bin/bash
set -e

echo "[CI] Запуск тестов..."
cd FoodSelectionAPITests
python3 -m pytest . -v
cd ..

echo "[CI] Анализ кода SonarQube..."
docker run --rm \
  -v $(pwd):/usr/src \
  sonarsource/sonar-scanner-cli:latest \
  -Dsonar.projectKey=Lab6_Microservices \
  -Dsonar.sources=. \
  -Dsonar.host.url=http://localhost:9000 \
  -Dsonar.login=admin

echo "[CD] Сборка Docker-образов..."
docker-compose build

echo "[CD] Развертывание через Ansible..."
cd Ansible
ansible-playbook -i inventory.yml playbook.yml \
  --vault-id main@~/.secure_keys/encryption_key.txt
cd ..
EOF