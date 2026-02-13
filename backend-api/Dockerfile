# 1. مرحلة البناء (SDK 9.0)
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# انسخ ملف الـ .csproj بناءً على الاسم اللي بعته
COPY ["PentestHub.API.csproj", "./"]
RUN dotnet restore "./PentestHub.API.csproj"

# انسخ باقي الكود وابني المشروع
COPY . .
RUN dotnet build "PentestHub.API.csproj" -c Release -o /app/build

# 2. مرحلة النشر (Publish)
FROM build AS publish
RUN dotnet publish "PentestHub.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 3. الصورة النهائية (Runtime 9.0)
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=publish /app/publish .

# إعداد البورت لـ Render
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# تشغيل الـ DLL الخاص بمشروعك
ENTRYPOINT ["dotnet", "PentestHub.API.dll"]