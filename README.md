# Todo Docker 演示

一個最小化的 ASP.NET Core Web API，用於教授 Dockerfile 基礎知識。

## 前置需求

- Docker
- 一個執行中的 PostgreSQL 實例
- Postman（用於測試）

## 構建映像

```bash
cd TodoApi
docker build -t todoapi:local .
```

## 執行容器

在執行時將資料庫憑證作為環境變數傳入 — 切勿在 Dockerfile 中硬編碼機密。

```bash
docker run -p 5000:8080 \
  -e ConnectionStrings__DefaultConnection="Host=<DB_HOST>;Port=5432;Database=tododb;Username=postgres;Password=<PASSWORD>" \
  todoapi:local
```

API 現在可在 `http://localhost:5000` 存取。

## API 端點

| 方法 | URL | 描述 |
|--------|-----|-------------|
| GET | `/api/todo` | 取得所有待辦事項 |
| GET | `/api/todo/{id}` | 按 ID 取得待辦事項 |
| POST | `/api/todo` | 建立待辦事項 |
| PUT | `/api/todo/{id}` | 更新待辦事項 |
| DELETE | `/api/todo/{id}` | 刪除待辦事項 |

## POST 請求示例

```json
{
  "title": "買牛奶",
  "isCompleted": false
}
```

## Docker 教學重點

| 概念 | 位置 |
|---------|-------|
| 基礎映像選擇（sdk vs aspnet） | `FROM` 行 |
| 透過先複製 .csproj 的層快取 | `COPY *.csproj` + `RUN dotnet restore` |
| 多階段構建 | `AS build` + 第二個 `FROM` |
| EXPOSE 是文件，不是連接埠映射 | `EXPOSE 8080` 註釋 |
| 透過環境變數傳入機密，不用 Dockerfile | `docker run -e ...` |
