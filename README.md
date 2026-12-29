# Almighty VRM & VRChat Avatar Checker (VCC / ALCOM VPM Package)

[![Add to VCC / ALCOM](https://img.shields.io/badge/VCC%20%2F%20ALCOM-Add%20VPM%20Repository-black)](https://almighty.you/ja/vcc)

Unity 2022.3 (VRChat SDK3) Editor extension to inspect VRM & VRChat avatars locally before upload, with built-in **日本語 / 繁體中文 / English** UI.

---

## 日本語 (VRChat / VRM クリエイター向け)

Unity Editor 内で選択中のアバター / VRM の以下の項目を1クリックで診断します（モデルデータは一切外部送信しません）。

- **VRChat PC / Quest (Android) パフォーマンスランク判定**（Excellent / Good / Medium / Poor / Very Poor）
- ポリゴン数 (Triangles)・頂点数・SkinnedMeshRenderer 数・マテリアルスロット数
- Humanoid Animator 設定の有無・ボーン数
- リップシンク用 Viseme (`vrc.v_aa` ~ `vrc.v_ou` / VRM `A, I, U, E, O`) とまばたき (`Blink`) 検出
- テクスチャメモリ使用量（概算 MB）とクリップボードへのレポートコピー

### インストール方法（VCC / ALCOM）

1. [日本語インストールページ](https://almighty.you/ja/vcc) の「VCC / ALCOM にワンクリック追加」をクリック、またはリポジトリ URL を追加：
   ```
   https://almighty.you/vpm/index.json
   ```
2. プロジェクトに `Almighty VRM & VRChat Avatar Checker` を追加
3. Unity メニュー `Tools > Almighty 3D > VRM & VRChat Checker` を開く

### 関連する無料ブラウザ3Dツール・メーカー（日本語対応）
- [VRM 軽量化・ポリゴン削減ツール（無料・免アップロード）](https://almighty.you/ja/vrm-optimizer)
- [VRM 1.0 / 0.x バージョン変換](https://almighty.you/ja/vrm-version-converter)
- [イラスト1枚から VRM / VRChat アバター作成（¥800・無料プレビュー）](https://almighty.you/ja/image-to-vrm)
- [Unlimited パス・クレジット料金（¥160〜・買い切り）](https://almighty.you/ja/unlimited)

---

## 繁體中文 (台灣 VRChat / VTuber / Unity 創作者)

在 Unity 2022.3 內一鍵檢查角色的 VRChat PC / Quest 效能等級、三角面數、材質數量、Humanoid 骨架、嘴型 Viseme、眨眼 BlendShape 與貼圖記憶體（純本機運算，不上傳模型）。

### 安裝方式（VCC / ALCOM）

1. 前往 [繁體中文安裝頁](https://almighty.you/zh-tw/vcc) 點擊「一鍵加入 VCC / ALCOM」，或在 VCC / ALCOM 加入套件庫網址：
   ```
   https://almighty.you/vpm/index.json
   ```
2. 在專案加入 `Almighty VRM & VRChat Avatar Checker`
3. 開啟 Unity 上方選單 `Tools > Almighty 3D > VRM & VRChat Checker`

### 搭配使用的 Almighty 繁體中文工具
- [VRM 減面與效能優化工具（免費・免上傳）](https://almighty.you/zh-tw/vrm-optimizer)
- [VRM 1.0 / 0.x 版本轉換器](https://almighty.you/zh-tw/vrm-version-converter)
- [單張立繪生成 VRM / VRChat 角色（NT$160・先免費預覽）](https://almighty.you/zh-tw/image-to-vrm)
- [Unlimited 通行證與點數包（NT$33 起・一次買斷）](https://almighty.you/zh-tw/unlimited)

---

## License

MIT License. Copyright (c) 2026 O-mega Enterprise, Inc. (Almighty 3D).

## Official Install Pages
- English: https://almighty.you/vcc
- 日本語: https://almighty.you/ja/vcc
- 繁體中文: https://almighty.you/zh-tw/vcc
- 한국어: https://almighty.you/ko/vcc ([README.ko.md](./README.ko.md))

## Marketplace Mirrors & Technical Writeups
- **BOOTH.pm (0 JPY Free Download):** https://almighty3d.booth.pm/items/9555906
- **Qiita Guide (Japanese):** https://qiita.com/almighty3d/items/fccc34faacad54aed4df
- **DEV.to Guide (English):** https://dev.to/almighty3d/building-a-zero-upload-vrchat-vcc-alcom-avatar-performance-checker-mit-vpm-repo-1116
