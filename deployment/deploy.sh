#!/bin/bash

# Deploy Azure resources using Bicep
az deployment group create \
  --resource-group elearning-rg \
  --template-file azure-resources.bicep \
  --parameters appNamePrefix=elearning
