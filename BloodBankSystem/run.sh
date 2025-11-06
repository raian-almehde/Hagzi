#!/bin/bash

echo "=================================="
echo "Blood Bank Management System"
echo "نظام إدارة بنك الدم"
echo "=================================="
echo ""

# Check if .NET is installed
if ! command -v dotnet &> /dev/null
then
    echo "❌ .NET SDK is not installed!"
    echo "❌ .NET SDK غير مثبت!"
    echo ""
    echo "Please install .NET 6.0 or higher from: https://dotnet.microsoft.com/download"
    echo "الرجاء تثبيت .NET 6.0 أو أحدث من: https://dotnet.microsoft.com/download"
    exit 1
fi

# Display .NET version
echo "✓ .NET SDK Found"
echo "✓ تم العثور على .NET SDK"
dotnet --version
echo ""

# Build the project
echo "Building project..."
echo "جاري بناء المشروع..."
dotnet build --verbosity quiet

if [ $? -eq 0 ]; then
    echo "✓ Build successful"
    echo "✓ تم البناء بنجاح"
    echo ""
    echo "Starting Blood Bank System..."
    echo "جاري تشغيل نظام بنك الدم..."
    echo ""
    echo "=================================="
    echo ""

    # Run the project
    dotnet run
else
    echo "❌ Build failed"
    echo "❌ فشل البناء"
    exit 1
fi
