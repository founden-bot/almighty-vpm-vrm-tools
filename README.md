# Almighty VRM & VRChat Avatar Checker (VCC / ALCOM VPM Package)

[![openupm](https://img.shields.io/npm/v/you.almighty.vrm-checker?label=openupm&registry_uri=https://package.openupm.com)](https://openupm.com/packages/you.almighty.vrm-checker/)

**Install via OpenUPM:** `openupm add you.almighty.vrm-checker` ([OpenUPM Package Page](https://openupm.com/packages/you.almighty.vrm-checker/))

[![Add to VCC / ALCOM](https://img.shields.io/badge/VCC%20%2F%20ALCOM-Add%20VPM%20Repository-black)](https://almighty.you/ja/vcc?utm_source=github&utm_medium=readme&utm_campaign=vpm_ja)

Unity 2022.3 (VRChat SDK3) Editor extension to inspect VRM & VRChat avatars locally before upload, with built-in **日本語 / 繁體中文 / English** UI.

---

## 日本語 (VRChat / VRM クリエイター向け)

Unity Editor 内で選択中のアバター / VRM の以下の項目を1クリックで診断します（モデルデータは一切外部送信しません）。

- **VRChat PC / Quest (Android) パフォーマンスランクの目安**（Excellent / Good / Medium / Poor / Very Poor）
- ポリゴン数 (Triangles)・頂点数・SkinnedMeshRenderer 数・マテリアルスロット数
- Humanoid Animator 設定の有無・ボーン数
- リップシンク用 Viseme (`vrc.v_aa` ~ `vrc.v_ou` / VRM `A, I, U, E, O`) とまばたき (`Blink`) 検出
- テクスチャメモリ使用量（概算 MB）とクリップボードへのレポートコピー

### インストール方法（VCC / ALCOM）

1. [日本語インストールページ](https://almighty.you/ja/vcc?utm_source=github&utm_medium=readme&utm_campaign=vpm_ja) の「VCC / ALCOM にワンクリック追加」をクリック、またはリポジトリ URL を追加：
   ```
   https://almighty.you/vpm/index.json
   ```
2. プロジェクトに `Almighty VRM & VRChat Avatar Checker` を追加
3. Unity メニュー `Tools > Almighty 3D > VRM & VRChat Checker` を開く

### PC 版と Quest 版の違いを調べる

1. [シンガーの VRChat 用 ZIP をダウンロード](https://founden-bot.github.io/free-vrm-avatars/ja/#singer)。解凍して、PC と Quest の各フォルダを Unity に読み込みます。2 つの FBX をそれぞれシーンに置きます。
2. 「`Tools > Almighty 3D > VRM & VRChat Checker`」を開き、Hierarchy で PC 版の親オブジェクトを選びます。「診断を実行」を押し、「レポートをコピー」で結果を保存します。
3. Quest 版の親オブジェクトに切り替えて、三角形の数とマテリアルスロット数を比べます。元の FBX の三角形は PC 版が 58,972、Quest 版が 9,773 です。

ランクは目安です。アップロード前に VRChat SDK の Builder でも確認してください。

### ブラウザで VRM を編集する

- [VRM 軽量化・ポリゴン削減ツール（無料・アップロード不要）](https://almighty.you/ja/vrm-optimizer?utm_source=github&utm_medium=readme&utm_campaign=vpm_ja)
- [VRM 1.0 / 0.x バージョン変換](https://almighty.you/ja/vrm-version-converter?utm_source=github&utm_medium=readme&utm_campaign=vpm_ja)
- [イラスト1枚から VRM / VRChat アバター作成（¥800・無料プレビュー）](https://almighty.you/ja/image-to-vrm?utm_source=github&utm_medium=readme&utm_campaign=vpm_ja)

ファイル変換などに使える Unlimited は、期間限定の買い切りパスか、月額 5 米ドルの自動更新プランを選べます。小物の生成に使う Studio クレジットは買い切りです。アバターの購入は別料金です。 [料金を見る](https://almighty.you/ja/unlimited?utm_source=github&utm_medium=readme&utm_campaign=vpm_ja)

---

## 繁體中文 (台灣 VRChat / VTuber / Unity 創作者)

在 Unity 2022.3 內一鍵檢查角色的 VRChat PC / Quest 預估效能等級、三角面數、材質數量、Humanoid 骨架、嘴型 Viseme、眨眼 BlendShape 與貼圖記憶體（純本機運算，不上傳模型）。

### 安裝方式（VCC / ALCOM）

1. 前往 [繁體中文安裝頁](https://almighty.you/zh-tw/vcc?utm_source=github&utm_medium=readme&utm_campaign=vpm_tw) 點擊「一鍵加入 VCC / ALCOM」，或在 VCC / ALCOM 加入套件庫網址：
   ```
   https://almighty.you/vpm/index.json
   ```
2. 在專案加入 `Almighty VRM & VRChat Avatar Checker`
3. 開啟 Unity 上方選單 `Tools > Almighty 3D > VRM & VRChat Checker`

### 比較 PC 版與 Quest 版的模型

1. [下載歌手的 VRChat 壓縮檔](https://founden-bot.github.io/free-vrm-avatars/tw/#singer)。解壓縮後，把 PC 和 Quest 兩個資料夾匯入 Unity，再將兩個 FBX 分別拖進場景。
2. 開啟「`Tools > Almighty 3D > VRM & VRChat Checker`」，在 Hierarchy 選取 PC 版的根物件。按「開始檢查」，再按「複製報告」保留結果。
3. 改選 Quest 版的根物件，對照三角面數和材質槽數。原始 FBX 的 PC 版有 58,972 個三角面，Quest 版有 9,773 個。

效能等級是估算值，上傳前請再用 VRChat SDK 的 Builder 確認。

### 在瀏覽器裡編輯 VRM

- [VRM 減面與效能優化工具（免費・免上傳）](https://almighty.you/zh-tw/vrm-optimizer?utm_source=github&utm_medium=readme&utm_campaign=vpm_tw)
- [VRM 1.0 / 0.x 版本轉換器](https://almighty.you/zh-tw/vrm-version-converter?utm_source=github&utm_medium=readme&utm_campaign=vpm_tw)
- [單張立繪生成 VRM / VRChat 角色（NT$160・先免費預覽）](https://almighty.you/zh-tw/image-to-vrm?utm_source=github&utm_medium=readme&utm_campaign=vpm_tw)

檔案轉換等工具的 Unlimited 有單次購買的限時通行證，也有每月 5 美元、自動續訂的月費方案。製作 3D 道具的 Studio 點數包只收一次費用。購買角色須另付費。 [查看方案與價格](https://almighty.you/zh-tw/unlimited?utm_source=github&utm_medium=readme&utm_campaign=vpm_tw)

---

## License

MIT License. Copyright (c) 2026 O-mega Enterprise, Inc. (Almighty 3D).

## Official Install Pages
- English: https://almighty.you/vcc
- 日本語: https://almighty.you/ja/vcc?utm_source=github&utm_medium=readme&utm_campaign=vpm_ja
- 繁體中文: https://almighty.you/zh-tw/vcc?utm_source=github&utm_medium=readme&utm_campaign=vpm_tw
- 한국어: https://almighty.you/ko/vcc ([README.ko.md](./README.ko.md))

## Marketplace Mirrors & Technical Writeups
- **BOOTH.pm (0 JPY Free Download):** https://almighty3d.booth.pm/items/9555906
- **Qiita Guide (Japanese):** https://qiita.com/almighty3d/items/fccc34faacad54aed4df
- **DEV.to Guide (English):** https://dev.to/almighty3d/building-a-zero-upload-vrchat-vcc-alcom-avatar-performance-checker-mit-vpm-repo-1116
