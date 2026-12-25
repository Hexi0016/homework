# 專案現況

- 階段：Unity 6000.3.17f1 專案骨架與腳本持續建立中。
- Input System：manifest 指定 com.unity.inputsystem 1.19.0；Active Input Handling 與 Editor 編譯狀態尚待本機確認。
- 編譯 / Play Mode / Build：未驗證。
- 本次任務：AR 模型點擊果凍偽動畫。
- 分支：AR。
- 新增：
  - `Assets/_Project/Scripts/Runtime/AR/JellyTapAnimation.cs`：使用新版 Input System 偵測指標按下，透過 AR Camera 射線確認點擊模型，再以 Transform 縮放與旋轉播放回彈效果。
  - 對應 `.meta`。
- DOTween：本次沒有新增依賴；動畫以 Coroutine 實作。
- Inspector 設定：將腳本掛在每隻鳥模型的根物件；模型或其子物件需有 3D Collider；將 Vuforia AR Camera 指派到 Ar Camera 欄位（若有 MainCamera Tag 也可自動取得）。
- 驗證證據：檔案已提交 GitHub；尚未在 Unity Editor 編譯或實機測試。
- 注意：射線使用 3D Physics Collider；若模型只有 2D Collider，無法命中。
- 下一步：在 Unity 6000.3.17f1 確認編譯，於 AR 場景測試觸控與模型碰撞範圍，再調整動畫參數。


## 本次任務：Image Target 辨識後播放鳥叫聲

- 分支：AR。
- 新增：
  - `Assets/_Project/Scripts/Runtime/AR/BirdCallOnTracked.cs`：監聽同一物件上的 Vuforia `ObserverBehaviour.OnTargetStatusChanged`。從未追蹤進入 `TRACKED` 或 `EXTENDED_TRACKED` 時播放一次指定鳥叫聲；追蹤狀態在兩者間切換不會重播，失去追蹤後重新辨識可再次播放。
  - 對應 `.meta`。
- Inspector 設定：將腳本掛在各自的 Image Target 物件上；在 Bird Call 欄位指定該鳥的 AudioClip。AudioSource 會由 `RequireComponent` 自動加入，腳本會設定為不自動播放、不循環及 2D 音效；Volume 預設 1。
- 三個 Image Target 可共用同一腳本，各自指定不同鳥叫聲。
- 驗證證據：腳本與 .meta 已提交 GitHub；尚未在 Unity Editor 編譯、Play Mode 或手機實機驗證。
- 注意：此腳本只負責播放聲音，不會取代或修改 Vuforia 原本的 DefaultObserverEventHandler 顯示/隱藏處理。
