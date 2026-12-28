using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Profiling;

namespace Almighty.VrmChecker
{
    public class AlmightyVrmCheckerWindow : EditorWindow
    {
        private enum UiLang { Ja, ZhTw, En }

        private UiLang _lang;
        private GameObject _target;
        private Vector2 _scroll;
        private CheckReport _report;

        private class CheckReport
        {
            public string TargetName;
            public int Triangles;
            public int Vertices;
            public int SkinnedMeshes;
            public int StaticMeshes;
            public int MaterialSlots;
            public int UniqueMaterials;
            public int Bones;
            public int BlendShapes;
            public bool HasHumanoidAnimator;
            public int FoundVisemes;
            public bool HasBlink;
            public float TextureMemoryMb;
            public string PcRank;
            public string QuestRank;
            public List<string> Warnings = new List<string>();
        }

        [MenuItem("Tools/Almighty 3D/VRM & VRChat Checker")]
        public static void ShowWindow()
        {
            var win = GetWindow<AlmightyVrmCheckerWindow>("Almighty Checker");
            win.minSize = new Vector2(420, 520);
            win.Show();
        }

        private void OnEnable()
        {
            if (Application.systemLanguage == SystemLanguage.Japanese)
                _lang = UiLang.Ja;
            else if (Application.systemLanguage == SystemLanguage.ChineseTraditional)
                _lang = UiLang.ZhTw;
            else
                _lang = UiLang.En;

            if (_target == null && Selection.activeGameObject != null)
            {
                _target = Selection.activeGameObject;
                RunCheck();
            }
        }

        private void OnSelectionChange()
        {
            if (Selection.activeGameObject != null)
            {
                _target = Selection.activeGameObject;
                RunCheck();
                Repaint();
            }
        }

        private string T(string ja, string zhTw, string en)
        {
            switch (_lang)
            {
                case UiLang.Ja: return ja;
                case UiLang.ZhTw: return zhTw;
                default: return en;
            }
        }

        private string Prefix()
        {
            switch (_lang)
            {
                case UiLang.Ja: return "/ja";
                case UiLang.ZhTw: return "/zh-tw";
                default: return "";
            }
        }

        private void OnGUI()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.Label("Almighty VRM & VRChat Checker", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();
            if (GUILayout.Toggle(_lang == UiLang.Ja, "日本語", EditorStyles.toolbarButton)) _lang = UiLang.Ja;
            if (GUILayout.Toggle(_lang == UiLang.ZhTw, "繁體中文", EditorStyles.toolbarButton)) _lang = UiLang.ZhTw;
            if (GUILayout.Toggle(_lang == UiLang.En, "EN", EditorStyles.toolbarButton)) _lang = UiLang.En;
            EditorGUILayout.EndHorizontal();

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            EditorGUILayout.Space(8);

            EditorGUI.BeginChangeCheck();
            _target = (GameObject)EditorGUILayout.ObjectField(
                T("対象アバター / VRM", "檢查對象角色 / VRM", "Target Avatar / VRM"),
                _target,
                typeof(GameObject),
                true
            );
            if (EditorGUI.EndChangeCheck() && _target != null)
            {
                RunCheck();
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button(T("診断を実行", "開始檢查", "Run Check"), GUILayout.Height(28)))
            {
                RunCheck();
            }
            if (_report != null && GUILayout.Button(T("レポートをコピー", "複製報告", "Copy Report"), GUILayout.Height(28)))
            {
                EditorGUIUtility.systemCopyBuffer = FormatReportText(_report);
                ShowNotification(new GUIContent(T("クリップボードにコピーしました", "已複製至剪貼簿", "Copied to clipboard")));
            }
            EditorGUILayout.EndHorizontal();

            if (_target == null)
            {
                EditorGUILayout.Space(10);
                EditorGUILayout.HelpBox(
                    T(
                        "Hierarchy または Project でアバターのルートオブジェクトを選択してください。",
                        "請在 Hierarchy 或 Project 視窗選取角色根物件。",
                        "Select an avatar root GameObject in the Hierarchy or Project window."
                    ),
                    MessageType.Info
                );
            }
            else if (_report != null)
            {
                DrawReport(_report);
            }

            DrawLinks();
            EditorGUILayout.EndScrollView();
        }

        private void DrawReport(CheckReport r)
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField(T("VRChat パフォーマンス判定", "VRChat 效能等級預估", "VRChat Performance Estimate"), EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("PC Rank", r.PcRank, EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Quest / Android Rank", r.QuestRank, EditorStyles.boldLabel);
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField(T("メッシュ・リグ・表情統計", "網格、骨架與表情統計", "Mesh, Rig & Expression Stats"), EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField(T("ポリゴン数 (Triangles)", "三角面數 (Triangles)", "Triangles"), r.Triangles.ToString("N0"));
            EditorGUILayout.LabelField(T("頂点数 (Vertices)", "頂點數 (Vertices)", "Vertices"), r.Vertices.ToString("N0"));
            EditorGUILayout.LabelField("SkinnedMeshRenderers", r.SkinnedMeshes.ToString());
            EditorGUILayout.LabelField("MeshRenderers", r.StaticMeshes.ToString());
            EditorGUILayout.LabelField(T("マテリアルスロット / 実数", "材質槽 / 不重複材質", "Material Slots / Unique"), r.MaterialSlots + " / " + r.UniqueMaterials);
            EditorGUILayout.LabelField(T("ボーン数 (概算)", "骨架數 (估算)", "Bones (approx)"), r.Bones.ToString());
            EditorGUILayout.LabelField("Humanoid Animator", r.HasHumanoidAnimator ? "OK" : T("未設定", "未設定", "Missing"));
            EditorGUILayout.LabelField("BlendShapes", r.BlendShapes.ToString());
            EditorGUILayout.LabelField(T("口パクモーフ (Visemes)", "嘴型 Visemes 偵測", "Lip-Sync Visemes"), r.FoundVisemes + " / 5+");
            EditorGUILayout.LabelField(T("まばたきモーフ (Blink)", "眨眼 BlendShape", "Eye Blink"), r.HasBlink ? "OK" : T("未検出", "未偵測到", "Not detected"));
            EditorGUILayout.LabelField(T("テクスチャメモリ (概算)", "貼圖記憶體 (估算)", "Texture Memory (approx)"), r.TextureMemoryMb.ToString("F1") + " MB");
            EditorGUILayout.EndVertical();

            if (r.Warnings.Count > 0)
            {
                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField(T("確認ポイント", "建議修正項目", "Checklist Notes"), EditorStyles.boldLabel);
                foreach (var w in r.Warnings)
                {
                    EditorGUILayout.HelpBox(w, MessageType.Warning);
                }
            }
        }

        private void DrawLinks()
        {
            EditorGUILayout.Space(12);
            EditorGUILayout.LabelField(T("ブラウザでそのまま最適化・生成 (Almighty 3D)", "直接用瀏覽器優化或生成角色 (Almighty 3D)", "Optimize or Generate in Browser (Almighty 3D)"), EditorStyles.boldLabel);
            string p = Prefix();
            if (GUILayout.Button(T("VRM 軽量化・ポリゴン削減ツールを開く (無料)", "開啟免費 VRM 減面優化工具", "Open Free VRM Optimizer")))
                Application.OpenURL("https://almighty.you" + p + "/vrm-optimizer?utm_source=unity-vpm&utm_medium=editor");
            if (GUILayout.Button(T("VRM 1.0 / 0.x バージョン変換を開く (無料)", "開啟 VRM 1.0 / 0.x 版本轉換", "Open VRM 1.0 / 0.x Converter")))
                Application.OpenURL("https://almighty.you" + p + "/vrm-version-converter?utm_source=unity-vpm&utm_medium=editor");
            if (GUILayout.Button(T("イラスト1枚から新しいVRM/VRChatモデル作成", "從單張立繪生成全新 VRM / VRChat 角色", "Create a VRM / VRChat Avatar from 1 Image")))
                Application.OpenURL("https://almighty.you" + p + "/image-to-vrm?utm_source=unity-vpm&utm_medium=editor");
            if (GUILayout.Button(T("Unlimited パス・料金プランを見る", "查看 Unlimited 通行證與點數包", "View Unlimited Pass & Credits")))
                Application.OpenURL("https://almighty.you" + (string.IsNullOrEmpty(p) ? "/unlimited" : p + "/unlimited") + "?utm_source=unity-vpm&utm_medium=editor");
        }

        private void RunCheck()
        {
            if (_target == null) { _report = null; return; }
            var r = new CheckReport { TargetName = _target.name };

            var skinned = _target.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var filters = _target.GetComponentsInChildren<MeshFilter>(true);
            r.SkinnedMeshes = skinned.Length;
            r.StaticMeshes = filters.Length;

            var uniqueMats = new HashSet<Material>();
            var uniqueTex = new HashSet<Texture>();
            var uniqueBones = new HashSet<Transform>();
            var visemeHits = new HashSet<string>();

            foreach (var smr in skinned)
            {
                if (smr.sharedMesh != null)
                {
                    r.Triangles += smr.sharedMesh.triangles.Length / 3;
                    r.Vertices += smr.sharedMesh.vertexCount;
                    int bsCount = smr.sharedMesh.blendShapeCount;
                    r.BlendShapes += bsCount;
                    for (int i = 0; i < bsCount; i++)
                    {
                        string name = smr.sharedMesh.GetBlendShapeName(i).ToLowerInvariant();
                        if (name.Contains("vrc.v_aa") || name.EndsWith("_a") || name == "a" || name == "aa" || name.Contains("fcl_mth_a")) visemeHits.Add("aa");
                        if (name.Contains("vrc.v_ih") || name.EndsWith("_i") || name == "i" || name == "ih" || name.Contains("fcl_mth_i")) visemeHits.Add("ih");
                        if (name.Contains("vrc.v_ou") || name.EndsWith("_u") || name == "u" || name == "ou" || name.Contains("fcl_mth_u")) visemeHits.Add("ou");
                        if (name.Contains("vrc.v_e") || name.EndsWith("_e") || name == "e" || name == "ee" || name.Contains("fcl_mth_e")) visemeHits.Add("ee");
                        if (name.Contains("vrc.v_oh") || name.EndsWith("_o") || name == "o" || name == "oh" || name.Contains("fcl_mth_o")) visemeHits.Add("oh");
                        if (name.Contains("blink") || name.Contains("eye_close") || name.Contains("fcl_eye_close")) r.HasBlink = true;
                    }
                }
                if (smr.bones != null)
                {
                    foreach (var b in smr.bones) if (b != null) uniqueBones.Add(b);
                }
                if (smr.sharedMaterials != null)
                {
                    r.MaterialSlots += smr.sharedMaterials.Length;
                    foreach (var m in smr.sharedMaterials)
                    {
                        if (m != null)
                        {
                            uniqueMats.Add(m);
                            CollectTextures(m, uniqueTex);
                        }
                    }
                }
            }

            foreach (var mf in filters)
            {
                if (mf.sharedMesh != null)
                {
                    r.Triangles += mf.sharedMesh.triangles.Length / 3;
                    r.Vertices += mf.sharedMesh.vertexCount;
                }
                var mr = mf.GetComponent<MeshRenderer>();
                if (mr != null && mr.sharedMaterials != null)
                {
                    r.MaterialSlots += mr.sharedMaterials.Length;
                    foreach (var m in mr.sharedMaterials)
                    {
                        if (m != null)
                        {
                            uniqueMats.Add(m);
                            CollectTextures(m, uniqueTex);
                        }
                    }
                }
            }

            r.UniqueMaterials = uniqueMats.Count;
            r.Bones = uniqueBones.Count;
            r.FoundVisemes = visemeHits.Count;

            long texBytes = 0;
            foreach (var t in uniqueTex)
            {
                texBytes += Profiler.GetRuntimeMemorySizeLong(t);
            }
            r.TextureMemoryMb = texBytes / (1024f * 1024f);

            var anim = _target.GetComponentInChildren<Animator>(true);
            r.HasHumanoidAnimator = anim != null && anim.avatar != null && anim.avatar.isHuman;

            r.PcRank = ComputeRank(r.Triangles, r.MaterialSlots, 32000, 70000, 70000, 70000, 4, 8, 16, 32);
            r.QuestRank = ComputeRank(r.Triangles, r.MaterialSlots, 7500, 10000, 15000, 20000, 1, 1, 2, 4);

            if (!r.HasHumanoidAnimator)
                r.Warnings.Add(T("Humanoid Animator が見つかりません。Rig タブで Animation Type を Humanoid に設定してください。", "未偵測到 Humanoid Animator，請在 Rig 設定中切換為 Humanoid。", "Humanoid Animator not found. Set Animation Type to Humanoid in Rig import settings."));
            if (r.Triangles > 70000)
                r.Warnings.Add(T("ポリゴン数が PC Poor 上限 (70,000) を超えています。軽量化をおすすめします。", "三角面數超過 PC Poor 上限 (70,000)，建議先進行減面。", "Triangle count exceeds VRChat PC Poor limit (70,000). Consider decimating."));
            if (r.Triangles > 20000)
                r.Warnings.Add(T("Quest 単体では 20,000 ポリゴン超のため Very Poor 判定になります。", "Quest 單機超過 20,000 面會被判定為 Very Poor。", "Over 20,000 triangles rates Very Poor on VRChat Quest/Android."));
            if (r.FoundVisemes < 5)
                r.Warnings.Add(T("口パク用モーフ (aa/ih/ou/ee/oh) が不足しています。", "嘴型同步 BlendShape (aa/ih/ou/ee/oh) 不完整。", "Some lip-sync viseme BlendShapes (aa/ih/ou/ee/oh) were not detected."));
            if (!r.HasBlink)
                r.Warnings.Add(T("まばたき用モーフ (Blink) が見つかりませんでした。", "未偵測到眨眼 BlendShape (Blink)。", "No eye blink BlendShape was detected."));
            if (r.TextureMemoryMb > 110f)
                r.Warnings.Add(T("テクスチャメモリが 110 MB を超えています (PC Poor 基準)。解像度圧縮を検討してください。", "貼圖記憶體超過 110 MB (PC Poor 標準)，建議降低貼圖解析度。", "Estimated texture memory exceeds 110 MB. Consider resizing large textures."));

            _report = r;
        }

        private static void CollectTextures(Material mat, HashSet<Texture> dest)
        {
            if (mat == null || mat.shader == null) return;
            int count = ShaderUtil.GetPropertyCount(mat.shader);
            for (int i = 0; i < count; i++)
            {
                if (ShaderUtil.GetPropertyType(mat.shader, i) == ShaderUtil.ShaderPropertyType.TexEnv)
                {
                    string prop = ShaderUtil.GetPropertyName(mat.shader, i);
                    Texture tex = mat.GetTexture(prop);
                    if (tex != null) dest.Add(tex);
                }
            }
        }

        private static string ComputeRank(int tris, int mats, int tEx, int tGood, int tMed, int tPoor, int mEx, int mGood, int mMed, int mPoor)
        {
            if (tris <= tEx && mats <= mEx) return "Excellent";
            if (tris <= tGood && mats <= mGood) return "Good";
            if (tris <= tMed && mats <= mMed) return "Medium";
            if (tris <= tPoor && mats <= mPoor) return "Poor";
            return "Very Poor";
        }

        private static string FormatReportText(CheckReport r)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Almighty VRM & VRChat Check Report: " + r.TargetName);
            sb.AppendLine("PC Rank: " + r.PcRank + " | Quest Rank: " + r.QuestRank);
            sb.AppendLine("Triangles: " + r.Triangles.ToString("N0") + " | Material Slots: " + r.MaterialSlots + " (Unique: " + r.UniqueMaterials + ")");
            sb.AppendLine("SkinnedMeshes: " + r.SkinnedMeshes + " | Bones: " + r.Bones + " | BlendShapes: " + r.BlendShapes);
            sb.AppendLine("Humanoid: " + (r.HasHumanoidAnimator ? "OK" : "Missing") + " | Visemes: " + r.FoundVisemes + "/5 | Blink: " + (r.HasBlink ? "OK" : "Missing"));
            sb.AppendLine("Texture Memory (approx): " + r.TextureMemoryMb.ToString("F1") + " MB");
            return sb.ToString();
        }
    }
}
