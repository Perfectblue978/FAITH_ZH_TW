# 安裝器建置

Windows 需具備 .NET Framework 4.x 的 C# 編譯器。從儲存庫根目錄執行下列命令，將安裝器輸出至 `build/`。

```powershell
.\src\build.ps1
```

原始碼為 `src/PlayerInstaller.cs`，ASCII 啟動檔為 `src/Start_Install.bat`。正式玩家 ZIP 已包含編譯好的 `Patch.exe`、xdelta3、差分、清單與授權文件。一般玩家無須建置。

重新編譯可能產生不同的執行檔指紋。玩家 ZIP 的 `SHA256SUMS.txt` 對應已核准的成品，重建封裝時須重新計算並驗證。差分製作需要合法持有的原版與核准成品，本儲存庫未提供遊戲原檔或完整成品資源。
