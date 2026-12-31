# FAITH｜台灣繁體中文補丁

《FAITH: The Unholy Trinity》非官方、免費的台灣繁體中文補丁。須自行持有正版遊戲。本套件不含完整遊戲，與開發者及發行商無隸屬關係，亦未取得個別正式授權。

- 支援版本為 Steam v1.7，Build 25416947（Windows）。
- [Steam 遊戲頁](https://store.steampowered.com/app/1179080/FAITH_The_Unholy_Trinity/)
- [開發者訪談](https://www.gamespark.jp/article/2022/11/25/124739.html)曾談及歡迎免費志願翻譯。本補丁為非官方製作。

## 下載與安裝

請從 [Releases](https://github.com/Perfectblue978/FAITH_ZH_TW/releases) 下載玩家版 `FAITH_ZH_TW_v1.0.0.zip`。可依 [SHA256SUMS.txt](SHA256SUMS.txt) 核對 SHA-256。

1. 關閉遊戲，建議先自行備份存檔及設定。若使用其他模組，請先還原乾淨的支援版本。
2. 將 ZIP 內所有檔案與資料夾完整解壓至 FAITH 遊戲目錄，與 `FAITH.exe`、`data.win` 放在同一層。
3. 雙擊 `Start_Install.bat`，輸入 `1` 後按 Enter 安裝或更新。安裝器會核對檔案指紋並備份原檔。
4. 從 Steam 啟動遊戲，在語言設定選擇日文文字槽以顯示繁中。配音可獨立選擇 English。

## 還原

關閉遊戲，執行同一個 `Start_Install.bat`，輸入 `2` 後按 Enter。還原後備份仍會保留於 `.faith_zh_tw_D06_backup`。請勿刪除備份，直到確認不再需要還原。輸入 `3` 可離開選單。

若操作失敗，請停止操作並保留備份及錯誤訊息。確認遊戲已關閉、目錄可寫入且版本正確。若先前操作中斷，可由選單嘗試還原。若備份損壞，請先另行備份存檔，再使用 Steam 的檔案完整性驗證功能處理遊戲檔案。

## 已知限制

- 僅支援上述 Build；其他版本、修改過的檔案或未知的混合狀態可能被拒絕。更新前會核對已知狀態與備份。
- 補丁使用日文文字槽，部分原圖、反字及演出依原版呈現。部分自然觸發路徑與高分近景音效未完整驗證。
- 已確認本機 Steam 啟動繁中正常，隔離副本的還原及再啟動已驗證。Steam 雲端同步與玩家原存檔、設定的前後差異未獨立驗證。存檔與設定不在差分清單中。
- 需要 Windows 與 .NET Framework 4.x。

## 回報問題

請透過本儲存庫的 [Issues](https://github.com/Perfectblue978/FAITH_ZH_TW/issues) 回報。附上 Build、補丁 ZIP 的 SHA-256、操作步驟及錯誤訊息。可附去除個人資訊的畫面截圖，請勿上傳遊戲檔、存檔或備份。

## 原始碼與授權

自製安裝器原始碼位於 [src](src/)，建置方式見 [建置說明](docs/build.md)。第三方元件及字形授權見 [第三方通知](THIRD_PARTY_NOTICES.md) 與 [licenses](licenses/)。遊戲內容權利屬原權利人。

### 製作
繁中漢化　Perfectblue & Codex

## GameMaker 漢化 Skill

[GameMaker 漢化 Skill](skills/gamemaker-localization/SKILL.md) 彙整 GameMaker 遊戲的漢化可行性驗證、文本與字型處理、實機驗收及差分補丁交付流程，可用於規劃新案或接手既有漢化。
