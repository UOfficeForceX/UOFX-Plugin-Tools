主要用於存放提供給外掛模組的應用範例，方便統一管理對外提供的範例。
* [SchedulerSample](SchedulerSample) 排程範例
* DrmWebhookSample DRM 外部系統範例

## 重新產生排程範例的 TaskEngine.exe

排程引擎的原始碼位於 [SchedulerSample.TaskEngine](SchedulerSample.TaskEngine)。請使用 .NET 8 SDK，擇一方式發佈 Windows x64 的獨立式單檔。若要替換的執行檔正在執行，請先停止程式或對應的 Windows 服務。

### 方法一：Visual Studio

1. 使用 Visual Studio 2022 17.8 或更新版本，開啟 [TaskEngine.csproj](SchedulerSample.TaskEngine/TaskEngine.csproj)。
2. 在方案總管右鍵點選 `TaskEngine` 專案 → **發佈**，選擇現有的 `FolderProfile`。若沒有顯示此設定，新增以「資料夾」為目標的發佈設定。
3. 編輯發佈設定：組態選 `Release`、目標架構選 `net8.0`、目標執行階段選 `win-x64`、部署模式選「獨立式」，並勾選「產生單一檔案」。將原本的 `E:\UOFX\Publish\TaskEngine` 改成自己可寫入的輸出資料夾。
4. 若要與下方 PowerShell 指令一樣將原生程式庫也封裝到 EXE，在使用的 [發佈設定檔](SchedulerSample.TaskEngine/Properties/PublishProfiles/FolderProfile.pubxml) 的 `<PropertyGroup>` 加入 `<IncludeNativeLibrariesForSelfExtract>true</IncludeNativeLibrariesForSelfExtract>`。
5. 按下 **發佈**。成功後，只將輸出資料夾中的 `TaskEngine.exe` 複製到 [SchedulerSample](SchedulerSample)，再開啟並建置 [SchedulerSample.csproj](SchedulerSample/SchedulerSample.csproj)。

### 方法二：PowerShell

在此儲存庫根目錄開啟 PowerShell，執行：

```powershell
$publishDir = '.\SchedulerSample.TaskEngine\bin\publish\win-x64'

dotnet publish .\SchedulerSample.TaskEngine\TaskEngine.csproj `
	-c Release -r win-x64 --self-contained true `
	-p:PublishSingleFile=true `
	-p:IncludeNativeLibrariesForSelfExtract=true `
	-o $publishDir
if ($LASTEXITCODE -ne 0) { throw 'TaskEngine 發佈失敗，未更新範例。' }

Copy-Item -LiteralPath (Join-Path $publishDir 'TaskEngine.exe') `
	-Destination .\SchedulerSample\TaskEngine.exe -Force -ErrorAction Stop

dotnet build .\SchedulerSample\SchedulerSample.csproj
```

兩種方式都只替換執行檔，不覆蓋範例的 [TaskEngine.config](SchedulerSample/TaskEngine.config)。重新建置範例時，會將新版執行檔和範例設定一起複製到範例的建置輸出目錄。