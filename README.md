# jubo-homework

前端 (React + Material UI)・後端 (.NET 8 Web API with Dapper)・資料庫 (PostgreSQL)。  
可由根目錄一鍵啟動：`docker compose up --build`。

## 需求對應
- 顯示 5 位 **patients**，點擊後跳出 **Dialog** 顯示該病人的 **orders**。
- Dialog 右上可 **新增 Order**，現有醫囑可 **編輯後回存**。
- 前端使用 **React hooks**；元件採 **Material UI**。
- 後端為 **.NET 8**（Minimal API + Dapper）；DB 使用 **PostgreSQL**，以 SQL 檔初始化 & seed 5 位病人與範例醫囑。

## 一鍵啟動
1. 安裝 Docker Desktop
2. 在專案根目錄執行：
   ```bash
   docker compose up --build
   ```
3. 服務：
   - 前端： http://localhost:3000
   - 後端 Swagger： http://localhost:8080/swagger
   - DB： localhost:5432（帳密見 `.env`）

> 欲調整 DB 帳密，修改 `.env` 內的 `POSTGRES_*`。

## 專案架構
```
jubo-homework/
├─ docker-compose.yml
├─ .env
├─ README.md
├─ db/
│  └─ init/
│     ├─ 01_schema.sql
│     └─ 02_seed.sql
├─ backend/
│  ├─ Dockerfile
│  ├─ Jubo.sln
│  └─ Jubo.Api/
│     ├─ Jubo.Api.csproj
│     ├─ Program.cs
│     └─ appsettings.json
└─ frontend/
   ├─ Dockerfile
   ├─ nginx.conf
   ├─ index.html
   ├─ vite.config.js
   ├─ package.json
   └─ src/
      ├─ main.jsx
      ├─ App.jsx
      └─ api.js
```

## API
- `GET /api/patients` → 取得所有病人
- `GET /api/patients/{id}/orders` → 取得該病人的所有醫囑
- `POST /api/orders` → 建立醫囑 `{ patientId, message }`
- `PUT /api/orders/{id}` → 更新醫囑 `{ message }`

所有 API 可在 **Swagger** 測試： http://localhost:8080/swagger

## 本地 VS 開發（可選）
- 後端：開啟 `backend/Jubo.sln`，執行 `Jubo.Api` 專案；
  連線字串讀取 `appsettings.json` 或環境變數 `ConnectionStrings__Postgres`。
- 前端：`cd frontend && npm i && npm run dev`（開發時以 Vite 5173 服務）。
