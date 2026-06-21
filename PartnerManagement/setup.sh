#!/bin/bash
# Setup script for Partner Management application
# Used for Linux/macOS development environment

echo ""
echo "==================================="
echo "Partner Management System - SETUP"
echo "==================================="
echo ""

# Check .NET SDK
if ! command -v dotnet &> /dev/null; then
    echo "ERROR: .NET SDK is not installed!"
    echo "Download .NET 8.0 SDK from https://dotnet.microsoft.com/download"
    exit 1
fi

echo "[OK] .NET SDK found"

# Check Git
if ! command -v git &> /dev/null; then
    echo "WARNING: Git is not installed"
    echo "Git is not required, but recommended"
fi

# Install NuGet packages
echo ""
echo "Installing NuGet packages..."
dotnet restore
if [ $? -ne 0 ]; then
    echo "ERROR: Package restore failed!"
    exit 1
fi

echo "[OK] Packages installed"

# Build
echo ""
echo "Building project..."
dotnet build
if [ $? -ne 0 ]; then
    echo "ERROR: Build failed!"
    exit 1
fi

echo "[OK] Project built"

# Display message
echo ""
echo "==================================="
echo "Setup completed successfully!"
echo "==================================="
echo ""
echo "Next steps:"
echo "1. Initialize the database:"
echo "   - Use SQL Server tool"
echo "   - Execute Data/InitializeDatabase.sql"
echo ""
echo "2. Update connection string in appsettings.json"
echo "   (if needed)"
echo ""
echo "3. Run the application:"
echo "   dotnet run"
echo ""
echo "4. Open browser:"
echo "   https://localhost:5001"
echo ""
