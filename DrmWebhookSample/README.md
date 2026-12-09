# DRM Webhook Sample API

這是一個簡化版的 ASP.NET Core Web API 範例，用來對應 DRM 文件中的外部系統流程。

此專案示範以下行為：

1. 接收 UOF X 傳入的 DRM Webhook 通知。
2. 立即回應 HTTP 200，避免 Webhook 因逾時而重送。
3. 將通知送入背景佇列處理。
4. 以複製檔案的方式模擬「解除檔案保護」。
5. 完成後呼叫 UOF X 的 Callback API。

## 專案結構

- Controllers/DrmWebhookController.cs：接收 Webhook 通知。
- Services/DrmProcessingWorker.cs：背景處理佇列。
- Services/DrmProcessingService.cs：執行檔案處理。
- Services/DrmCallbackClient.cs：呼叫 Callback API。
- appsettings.json：設定本機儲存路徑與 Callback 目標。

## 執行方式

1. 切換到專案目錄。
2. 執行 dotnet run。
3. 使用 drm-webhook-sample.http 或其他 HTTP 工具送出測試請求。

## 設定方式

appsettings.json 中的 DrmSample 區段提供以下設定：

- StorageRoot：Webhook 檔案路徑所對應的本機根目錄。
- UofxBaseUrl：UOF X 網址。
- AccessToken：呼叫 Callback API 所需的 Bearer Token。
- SkipCallbackWhenNotConfigured：若未設定 Callback 參數，是否僅記錄警告並略過呼叫。

## 本機測試檔案

此範例會將 OriginalFilePath 與 DecryptedFilePath 視為 StorageRoot 下的相對路徑。

例如：

- StorageRoot：SampleStorage
- OriginalFilePath：_temp/protection/original/demo/input.pdf
- DecryptedFilePath：_temp/protection/decrypted/demo/output.pdf

執行前，請先建立下列檔案：

SampleStorage/_temp/protection/original/demo/input.pdf

本範例中的「解除檔案保護」僅示範為複製檔案。若要接入真實 DRM 系統，請將 DrmProcessingService 中的檔案複製邏輯替換為實際解密流程。