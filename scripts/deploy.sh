#!/bin/bash
# publish new build to /var/www/inpad-store-* folders. After publish need to restart systemd
SERVER_DIR="/var/www/inpad-store-server"
WORKER_DIR="/var/www/inpad-store-worker"
CLIENT_DIR="/var/www/inpad-store-client"

# Remove old build
sudo rm -rf $SERVER_DIR
sudo rm -rf $WORKER_DIR
sudo rm -rf $CLIENT_DIR

# Copy new build
sudo cp -r build/api-publish/ $SERVER_DIR
sudo cp -r build/worker-publish/ $WORKER_DIR
sudo cp -r build/client-build/ $CLIENT_DIR

sudo chmod -R 777 /var/www/inpad-store-server/

# Restart services
sudo systemctl restart inpad-store-server
sudo systemctl restart inpad-store-worker
sudo systemctl restart nginx