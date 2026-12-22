using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;

#if VIETHOA_50
namespace PathfinderWotRVietHoa50
#else
namespace PathfinderWotRVietHoa100
#endif
{
    public static class FontPatcher
    {
        private const string PatchedAtlasSuffix = " Atlas_VNT93";

        internal struct GlyphSpec
        {
            public uint Index;
            public GlyphMetrics Metrics;
            public GlyphRect Rect;
            public float Scale;
            public int AtlasIndex;
        }

        internal struct CharSpec
        {
            public uint Unicode;
            public uint GlyphIndex;
            public float Scale;
        }

        internal sealed class FontDef
        {
            public string RuntimeName;
            public bool ZeroWeightNormal;
            public int AtlasWidth;
            public int AtlasHeight;
            public int AtlasPadding;
            public int AtlasRenderMode;
            public FaceInfo FaceInfo;
            public GlyphSpec[] Glyphs;
            public CharSpec[] Chars;
            public List<TMP_GlyphPairAdjustmentRecord> SortedKerningRecords;
            public Texture2D AtlasTexture;
        }

        private static Dictionary<string, FontDef> s_FontDefs;
        private static readonly HashSet<int> s_PatchedFontIds = new HashSet<int>();
        private static readonly Dictionary<int, FontDef> s_PatchedFontDefById = new Dictionary<int, FontDef>();
        private static readonly Dictionary<int, FontDef> s_OldTexIdToDef = new Dictionary<int, FontDef>();
        private static readonly Dictionary<int, FontDef> s_NewTexIdToDef = new Dictionary<int, FontDef>();
        private static bool s_IsReadingDefinition;
        private static int s_PatchedAssetCount;

        private static int s_IdMainTex;
        private static int s_IdTextureWidth;
        private static int s_IdTextureHeight;
        private static int s_IdWeightNormal;
        private static int s_IdGradientScale;

        private static FieldInfo s_FldAtlasTexture;
        private static FieldInfo s_FldLegacyAtlas;
        private static FieldInfo s_FldAtlasTextureIndex;
        private static FieldInfo s_FldAtlasWidth;
        private static FieldInfo s_FldAtlasHeight;
        private static FieldInfo s_FldAtlasPadding;
        private static FieldInfo s_FldAtlasRenderMode;
        private static FieldInfo s_FldGlyphTable;
        private static FieldInfo s_FldCharacterTable;
        private static FieldInfo s_FldFontFeatureTable;
        private static FieldInfo s_FldGlyphInfoList;

        private static FieldInfo s_FldTextFontAsset;
        private static FieldInfo s_FldTextSharedMaterial;
        private static FieldInfo s_FldTextFontMaterial;
        private static FieldInfo s_FldTextCurrentMaterial;
        private static FieldInfo s_FldTextSharedMaterials;
        private static FieldInfo s_FldTextFontMaterials;
        private static FieldInfo s_FldUguiBaseMaterial;
        private static FieldInfo s_FldUguiMaskMaterial;
        private static FieldInfo s_FldTmp3dRenderer;

        private static FieldInfo s_FldSubFontAsset;
        private static FieldInfo s_FldSubSharedMaterial;
        private static FieldInfo s_FldSubMaterial;
        private static FieldInfo s_FldSubFallbackMaterial;
        private static FieldInfo s_FldSubMaskMaterial;

        private static FieldInfo s_FldSub3dFontAsset;
        private static FieldInfo s_FldSub3dSharedMaterial;
        private static FieldInfo s_FldSub3dMaterial;
        private static FieldInfo s_FldSub3dFallbackMaterial;
        private static FieldInfo s_FldSub3dRenderer;

        public static int LoadedFontDefCount
        {
            get { return s_FontDefs != null ? s_FontDefs.Count : 0; }
        }

        public static int PatchedInstanceCount
        {
            get { return s_PatchedAssetCount; }
        }

        public static bool IsReadingDefinition
        {
            get { return s_IsReadingDefinition; }
        }

        private static FieldInfo FindFieldInHierarchy(Type type, string fieldName)
        {
            BindingFlags bf = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            Type cur = type;
            while (cur != null && cur != typeof(object))
            {
                FieldInfo fi = cur.GetField(fieldName, bf);
                if (fi != null)
                {
                    return fi;
                }
                cur = cur.BaseType;
            }
            return null;
        }

        private static void InitReflectionFields()
        {
            s_IdMainTex = Shader.PropertyToID("_MainTex");
            s_IdTextureWidth = Shader.PropertyToID("_TextureWidth");
            s_IdTextureHeight = Shader.PropertyToID("_TextureHeight");
            s_IdWeightNormal = Shader.PropertyToID("_WeightNormal");
            s_IdGradientScale = Shader.PropertyToID("_GradientScale");

            Type faType = typeof(TMP_FontAsset);
            s_FldAtlasTexture = FindFieldInHierarchy(faType, "m_AtlasTexture");
            s_FldLegacyAtlas = FindFieldInHierarchy(faType, "atlas");
            s_FldAtlasTextureIndex = FindFieldInHierarchy(faType, "m_AtlasTextureIndex");
            s_FldAtlasWidth = FindFieldInHierarchy(faType, "m_AtlasWidth");
            s_FldAtlasHeight = FindFieldInHierarchy(faType, "m_AtlasHeight");
            s_FldAtlasPadding = FindFieldInHierarchy(faType, "m_AtlasPadding");
            s_FldAtlasRenderMode = FindFieldInHierarchy(faType, "m_AtlasRenderMode");
            s_FldGlyphTable = FindFieldInHierarchy(faType, "m_GlyphTable");
            s_FldCharacterTable = FindFieldInHierarchy(faType, "m_CharacterTable");
            s_FldFontFeatureTable = FindFieldInHierarchy(faType, "m_FontFeatureTable");
            s_FldGlyphInfoList = FindFieldInHierarchy(faType, "m_glyphInfoList");

            Type txtType = typeof(TMP_Text);
            s_FldTextFontAsset = FindFieldInHierarchy(txtType, "m_fontAsset");
            s_FldTextSharedMaterial = FindFieldInHierarchy(txtType, "m_sharedMaterial");
            s_FldTextFontMaterial = FindFieldInHierarchy(txtType, "m_fontMaterial");
            s_FldTextCurrentMaterial = FindFieldInHierarchy(txtType, "m_currentMaterial");
            s_FldTextSharedMaterials = FindFieldInHierarchy(txtType, "m_fontSharedMaterials");
            s_FldTextFontMaterials = FindFieldInHierarchy(txtType, "m_fontMaterials");

            Type uguiType = typeof(TextMeshProUGUI);
            s_FldUguiBaseMaterial = FindFieldInHierarchy(uguiType, "m_baseMaterial");
            s_FldUguiMaskMaterial = FindFieldInHierarchy(uguiType, "m_MaskMaterial");

            Type tmp3dType = typeof(TextMeshPro);
            s_FldTmp3dRenderer = FindFieldInHierarchy(tmp3dType, "m_renderer");

            Type subType = typeof(TMP_SubMeshUI);
            s_FldSubFontAsset = FindFieldInHierarchy(subType, "m_fontAsset");
            s_FldSubSharedMaterial = FindFieldInHierarchy(subType, "m_sharedMaterial");
            s_FldSubMaterial = FindFieldInHierarchy(subType, "m_material");
            s_FldSubFallbackMaterial = FindFieldInHierarchy(subType, "m_fallbackMaterial");
            s_FldSubMaskMaterial = FindFieldInHierarchy(subType, "m_MaskMaterial");

            Type sub3dType = typeof(TMP_SubMesh);
            s_FldSub3dFontAsset = FindFieldInHierarchy(sub3dType, "m_fontAsset");
            s_FldSub3dSharedMaterial = FindFieldInHierarchy(sub3dType, "m_sharedMaterial");
            s_FldSub3dMaterial = FindFieldInHierarchy(sub3dType, "m_material");
            s_FldSub3dFallbackMaterial = FindFieldInHierarchy(sub3dType, "m_fallbackMaterial");
            s_FldSub3dRenderer = FindFieldInHierarchy(sub3dType, "m_renderer");
        }

        public static bool Load(string fontsPackPath)
        {
            if (s_FontDefs != null)
            {
                return true;
            }
            if (!File.Exists(fontsPackPath))
            {
                Main.LogError("Missing fonts pack file: " + fontsPackPath);
                return false;
            }

            InitReflectionFields();
            DateTime t0 = DateTime.UtcNow;
            byte[] scratch = new byte[4096];

            using (FileStream fs = new FileStream(fontsPackPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (GZipStream gz = new GZipStream(fs, CompressionMode.Decompress))
            {
                BinaryStreamUtil.ReadExact(gz, scratch, 4);
                string magic = Encoding.ASCII.GetString(scratch, 0, 4);
                if (magic != "VIFN")
                {
                    throw new InvalidDataException("Invalid fonts_pack.bin magic: " + magic);
                }

                int version = BinaryStreamUtil.ReadInt32(gz, scratch);
                if (version != 1)
                {
                    throw new InvalidDataException("Unsupported fonts_pack.bin version: " + version);
                }

                int fontCount = BinaryStreamUtil.ReadInt32(gz, scratch);
                Dictionary<string, FontDef> defs = new Dictionary<string, FontDef>(fontCount, StringComparer.Ordinal);

                for (int f = 0; f < fontCount; f++)
                {
                    FontDef def = new FontDef();
                    def.RuntimeName = BinaryStreamUtil.ReadUtf8(gz, ref scratch);
                    def.ZeroWeightNormal = BinaryStreamUtil.ReadByteValue(gz, scratch) != 0;
                    def.AtlasWidth = BinaryStreamUtil.ReadInt32(gz, scratch);
                    def.AtlasHeight = BinaryStreamUtil.ReadInt32(gz, scratch);
                    def.AtlasPadding = BinaryStreamUtil.ReadInt32(gz, scratch);
                    def.AtlasRenderMode = BinaryStreamUtil.ReadInt32(gz, scratch);

                    FaceInfo fi = new FaceInfo();
                    int ignoredFaceIndex = BinaryStreamUtil.ReadInt32(gz, scratch);
                    if (ignoredFaceIndex < 0) { }
                    fi.familyName = BinaryStreamUtil.ReadUtf8(gz, ref scratch);
                    fi.styleName = BinaryStreamUtil.ReadUtf8(gz, ref scratch);
                    fi.pointSize = BinaryStreamUtil.ReadInt32(gz, scratch);
                    fi.scale = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.lineHeight = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.ascentLine = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.capLine = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.meanLine = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.baseline = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.descentLine = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.superscriptOffset = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.superscriptSize = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.subscriptOffset = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.subscriptSize = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.underlineOffset = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.underlineThickness = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.strikethroughOffset = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.strikethroughThickness = BinaryStreamUtil.ReadSingle(gz, scratch);
                    fi.tabWidth = BinaryStreamUtil.ReadSingle(gz, scratch);
                    def.FaceInfo = fi;

                    int glyphCount = BinaryStreamUtil.ReadInt32(gz, scratch);
                    def.Glyphs = new GlyphSpec[glyphCount];
                    for (int i = 0; i < glyphCount; i++)
                    {
                        GlyphSpec gs;
                        gs.Index = BinaryStreamUtil.ReadUInt32(gz, scratch);
                        float mw = BinaryStreamUtil.ReadSingle(gz, scratch);
                        float mh = BinaryStreamUtil.ReadSingle(gz, scratch);
                        float mbx = BinaryStreamUtil.ReadSingle(gz, scratch);
                        float mby = BinaryStreamUtil.ReadSingle(gz, scratch);
                        float madv = BinaryStreamUtil.ReadSingle(gz, scratch);
                        gs.Metrics = new GlyphMetrics(mw, mh, mbx, mby, madv);
                        int rx = BinaryStreamUtil.ReadInt32(gz, scratch);
                        int ry = BinaryStreamUtil.ReadInt32(gz, scratch);
                        int rw = BinaryStreamUtil.ReadInt32(gz, scratch);
                        int rh = BinaryStreamUtil.ReadInt32(gz, scratch);
                        gs.Rect = new GlyphRect(rx, ry, rw, rh);
                        gs.Scale = BinaryStreamUtil.ReadSingle(gz, scratch);
                        gs.AtlasIndex = BinaryStreamUtil.ReadInt32(gz, scratch);
                        def.Glyphs[i] = gs;
                    }

                    int charCount = BinaryStreamUtil.ReadInt32(gz, scratch);
                    def.Chars = new CharSpec[charCount];
                    for (int i = 0; i < charCount; i++)
                    {
                        CharSpec cs;
                        cs.Unicode = BinaryStreamUtil.ReadUInt32(gz, scratch);
                        cs.GlyphIndex = BinaryStreamUtil.ReadUInt32(gz, scratch);
                        cs.Scale = BinaryStreamUtil.ReadSingle(gz, scratch);
                        def.Chars[i] = cs;
                    }

                    int kernCount = BinaryStreamUtil.ReadInt32(gz, scratch);
                    List<TMP_GlyphPairAdjustmentRecord> kernList = new List<TMP_GlyphPairAdjustmentRecord>(kernCount);
                    for (int i = 0; i < kernCount; i++)
                    {
                        uint g1 = BinaryStreamUtil.ReadUInt32(gz, scratch);
                        float x1 = BinaryStreamUtil.ReadSingle(gz, scratch);
                        float y1 = BinaryStreamUtil.ReadSingle(gz, scratch);
                        float xa1 = BinaryStreamUtil.ReadSingle(gz, scratch);
                        float ya1 = BinaryStreamUtil.ReadSingle(gz, scratch);

                        uint g2 = BinaryStreamUtil.ReadUInt32(gz, scratch);
                        float x2 = BinaryStreamUtil.ReadSingle(gz, scratch);
                        float y2 = BinaryStreamUtil.ReadSingle(gz, scratch);
                        float xa2 = BinaryStreamUtil.ReadSingle(gz, scratch);
                        float ya2 = BinaryStreamUtil.ReadSingle(gz, scratch);
                        int flags = BinaryStreamUtil.ReadInt32(gz, scratch);

                        TMP_GlyphAdjustmentRecord r1 = new TMP_GlyphAdjustmentRecord(g1, new TMP_GlyphValueRecord(x1, y1, xa1, ya1));
                        TMP_GlyphAdjustmentRecord r2 = new TMP_GlyphAdjustmentRecord(g2, new TMP_GlyphValueRecord(x2, y2, xa2, ya2));
                        TMP_GlyphPairAdjustmentRecord pair = new TMP_GlyphPairAdjustmentRecord(r1, r2);
                        pair.featureLookupFlags = (TMPro.FontFeatureLookupFlags)flags;
                        kernList.Add(pair);
                    }

                    if (kernList.Count > 1)
                    {
                        TMP_FontFeatureTable tempFt = new TMP_FontFeatureTable();
                        tempFt.glyphPairAdjustmentRecords = kernList;
                        tempFt.SortGlyphPairAdjustmentRecords();
                        def.SortedKerningRecords = tempFt.glyphPairAdjustmentRecords;
                    }
                    else
                    {
                        def.SortedKerningRecords = kernList;
                    }

                    int rawBytesLen = BinaryStreamUtil.ReadInt32(gz, scratch);
                    byte[] rawAlpha8 = new byte[rawBytesLen];
                    BinaryStreamUtil.ReadExact(gz, rawAlpha8, rawBytesLen);

                    Texture2D tex = new Texture2D(def.AtlasWidth, def.AtlasHeight, TextureFormat.Alpha8, false, true);
                    tex.name = def.RuntimeName + PatchedAtlasSuffix;
                    tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                    tex.wrapMode = TextureWrapMode.Clamp;
                    tex.filterMode = FilterMode.Bilinear;
                    tex.LoadRawTextureData(rawAlpha8);
                    tex.Apply(false, false);
                    def.AtlasTexture = tex;

                    defs[def.RuntimeName] = def;
                    s_NewTexIdToDef[tex.GetInstanceID()] = def;
                }

                s_FontDefs = defs;
            }

            double ms = (DateTime.UtcNow - t0).TotalMilliseconds;
            Main.Log(string.Format("Loaded {0} Vietnamese SDF font atlases (2048x2048 Alpha8) in {1:F0} ms.", s_FontDefs.Count, ms));
            return true;
        }

        private static bool HasMainTexProperty(Material mat)
        {
            return mat != null && mat.shader != null && mat.HasProperty(s_IdMainTex);
        }

        private static Texture SafeGetMainTex(Material mat)
        {
            if (!HasMainTexProperty(mat))
            {
                return null;
            }
            return mat.GetTexture(s_IdMainTex);
        }

        private static FontDef ResolveDefByName(string assetName)
        {
            if (string.IsNullOrEmpty(assetName) || s_FontDefs == null)
            {
                return null;
            }
            FontDef def;
            if (s_FontDefs.TryGetValue(assetName, out def))
            {
                return def;
            }
            const string cloneSuffix = " (Instance)";
            if (assetName.EndsWith(cloneSuffix, StringComparison.Ordinal))
            {
                string trimmed = assetName.Substring(0, assetName.Length - cloneSuffix.Length);
                if (s_FontDefs.TryGetValue(trimmed, out def))
                {
                    return def;
                }
            }
            return null;
        }

        private static FontDef ResolveDefByBoundaryPrefix(string name)
        {
            if (string.IsNullOrEmpty(name) || s_FontDefs == null)
            {
                return null;
            }

            // Never hijack separate dynamic fallback font assets such as "LiberationSans SDF - Fallback".
            if (name.IndexOf("Fallback", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return null;
            }

            FontDef exact;
            if (s_FontDefs.TryGetValue(name, out exact))
            {
                return exact;
            }

            FontDef best = null;
            int bestLen = -1;
            foreach (KeyValuePair<string, FontDef> kv in s_FontDefs)
            {
                string key = kv.Key;
                if (key.Length > bestLen && name.StartsWith(key, StringComparison.Ordinal))
                {
                    if (name.Length == key.Length)
                    {
                        return kv.Value;
                    }
                    char next = name[key.Length];
                    if (next == ' ' || next == '_' || next == '-' || next == '(' || next == '.')
                    {
                        best = kv.Value;
                        bestLen = key.Length;
                    }
                }
            }
            return best;
        }

        internal static FontDef ResolveDefForFont(TMP_FontAsset fa)
        {
            if (fa == null || s_FontDefs == null)
            {
                return null;
            }
            int instId = fa.GetInstanceID();
            if (!s_PatchedFontIds.Contains(instId))
            {
                PatchFontAsset(fa);
            }
            FontDef def;
            if (s_PatchedFontDefById.TryGetValue(instId, out def))
            {
                return def;
            }
            return null;
        }

        internal static FontDef ResolveDefForMaterial(Material mat)
        {
            if (!HasMainTexProperty(mat) || s_FontDefs == null)
            {
                return null;
            }

            Texture mt = mat.GetTexture(s_IdMainTex);
            if (mt != null)
            {
                int texId = mt.GetInstanceID();
                FontDef def;
                if (s_NewTexIdToDef.TryGetValue(texId, out def))
                {
                    return def;
                }
                if (s_OldTexIdToDef.TryGetValue(texId, out def))
                {
                    return def;
                }
                if (!string.IsNullOrEmpty(mt.name) && mt.name.IndexOf("Fallback", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return null;
                }
                def = ResolveDefByBoundaryPrefix(mt.name);
                if (def != null)
                {
                    return def;
                }
            }

            if (mat.HasProperty(s_IdTextureWidth) && mat.HasProperty(s_IdGradientScale))
            {
                return ResolveDefByBoundaryPrefix(mat.name);
            }
            return null;
        }

        private static void RecordOldTexture(Texture tex, FontDef def)
        {
            if (tex != null && def != null && tex != def.AtlasTexture)
            {
                s_OldTexIdToDef[tex.GetInstanceID()] = def;
            }
        }

        internal static bool PatchMaterial(Material mat, FontDef def)
        {
            if (!HasMainTexProperty(mat) || def == null || def.AtlasTexture == null)
            {
                return false;
            }

            bool changed = false;
            Texture curTex = mat.GetTexture(s_IdMainTex);
            if (curTex != def.AtlasTexture)
            {
                RecordOldTexture(curTex, def);
                mat.SetTexture(s_IdMainTex, def.AtlasTexture);
                changed = true;
            }

            if (mat.HasProperty(s_IdTextureWidth))
            {
                float targetW = (float)def.AtlasWidth;
                if (Math.Abs(mat.GetFloat(s_IdTextureWidth) - targetW) > 0.01f)
                {
                    mat.SetFloat(s_IdTextureWidth, targetW);
                    changed = true;
                }
            }

            if (mat.HasProperty(s_IdTextureHeight))
            {
                float targetH = (float)def.AtlasHeight;
                if (Math.Abs(mat.GetFloat(s_IdTextureHeight) - targetH) > 0.01f)
                {
                    mat.SetFloat(s_IdTextureHeight, targetH);
                    changed = true;
                }
            }

            if (def.ZeroWeightNormal && mat.HasProperty(s_IdWeightNormal))
            {
                if (Math.Abs(mat.GetFloat(s_IdWeightNormal)) > 0.0001f)
                {
                    mat.SetFloat(s_IdWeightNormal, 0f);
                    changed = true;
                }
            }

            return changed;
        }

        private static void PatchRelatedFontAssets(TMP_FontAsset fa)
        {
            if (fa == null)
            {
                return;
            }

            try
            {
                List<TMP_FontAsset> fallbacks = fa.fallbackFontAssetTable;
                if (fallbacks != null)
                {
                    for (int i = 0; i < fallbacks.Count; i++)
                    {
                        TMP_FontAsset fb = fallbacks[i];
                        if (fb != null && !s_PatchedFontIds.Contains(fb.GetInstanceID()))
                        {
                            PatchFontAsset(fb);
                        }
                    }
                }

                TMP_FontWeightPair[] weights = fa.fontWeightTable;
                if (weights != null)
                {
                    for (int i = 0; i < weights.Length; i++)
                    {
                        TMP_FontAsset reg = weights[i].regularTypeface;
                        if (reg != null && !s_PatchedFontIds.Contains(reg.GetInstanceID()))
                        {
                            PatchFontAsset(reg);
                        }
                        TMP_FontAsset ita = weights[i].italicTypeface;
                        if (ita != null && !s_PatchedFontIds.Contains(ita.GetInstanceID()))
                        {
                            PatchFontAsset(ita);
                        }
                    }
                }
            }
            catch
            {
            }
        }

        public static bool PatchFontAsset(TMP_FontAsset fa)
        {
            if (fa == null || s_FontDefs == null)
            {
                return false;
            }

            int instId = fa.GetInstanceID();
            if (s_PatchedFontIds.Contains(instId))
            {
                FontDef existingDef;
                if (s_PatchedFontDefById.TryGetValue(instId, out existingDef) && fa.material != null)
                {
                    PatchMaterial(fa.material, existingDef);
                }
                return false;
            }

            FontDef def = ResolveDefByName(fa.name);
            if (def == null)
            {
                return false;
            }

            // Reuse existing 2048x2048 Vietnamese atlas if already patched by sibling VietHoa mod
            if (fa.atlasTexture != null && string.Equals(fa.atlasTexture.name, def.RuntimeName + PatchedAtlasSuffix, StringComparison.Ordinal))
            {
                def.AtlasTexture = fa.atlasTexture;
                s_NewTexIdToDef[fa.atlasTexture.GetInstanceID()] = def;
                s_PatchedFontIds.Add(instId);
                s_PatchedFontDefById[instId] = def;
                s_PatchedAssetCount++;
                return false;
            }

            try
            {
                s_PatchedFontIds.Add(instId);
                s_PatchedFontDefById[instId] = def;

                RecordOldTexture(fa.atlasTexture, def);
                if (fa.atlasTextures != null)
                {
                    for (int i = 0; i < fa.atlasTextures.Length; i++)
                    {
                        RecordOldTexture(fa.atlasTextures[i], def);
                    }
                }
                if (fa.material != null)
                {
                    RecordOldTexture(SafeGetMainTex(fa.material), def);
                }

                fa.atlasPopulationMode = AtlasPopulationMode.Static;
                if (s_FldAtlasWidth != null)
                {
                    s_FldAtlasWidth.SetValue(fa, def.AtlasWidth);
                }
                if (s_FldAtlasHeight != null)
                {
                    s_FldAtlasHeight.SetValue(fa, def.AtlasHeight);
                }
                if (s_FldAtlasPadding != null)
                {
                    s_FldAtlasPadding.SetValue(fa, def.AtlasPadding);
                }
                if (s_FldAtlasRenderMode != null)
                {
                    s_FldAtlasRenderMode.SetValue(fa, Enum.ToObject(typeof(GlyphRenderMode), def.AtlasRenderMode));
                }

                fa.faceInfo = def.FaceInfo;

                Texture2D[] texArr = new Texture2D[] { def.AtlasTexture };
                fa.atlasTextures = texArr;
                if (s_FldAtlasTexture != null)
                {
                    s_FldAtlasTexture.SetValue(fa, def.AtlasTexture);
                }
                if (s_FldLegacyAtlas != null)
                {
                    s_FldLegacyAtlas.SetValue(fa, def.AtlasTexture);
                }
                if (s_FldAtlasTextureIndex != null)
                {
                    s_FldAtlasTextureIndex.SetValue(fa, 0);
                }

                if (s_FldGlyphInfoList != null)
                {
                    IList legacyList = s_FldGlyphInfoList.GetValue(fa) as IList;
                    if (legacyList != null && legacyList.Count > 0)
                    {
                        legacyList.Clear();
                    }
                }

                List<Glyph> glyphList = new List<Glyph>(def.Glyphs.Length);
                Dictionary<uint, Glyph> glyphByIndex = new Dictionary<uint, Glyph>(def.Glyphs.Length);
                for (int i = 0; i < def.Glyphs.Length; i++)
                {
                    GlyphSpec gs = def.Glyphs[i];
                    Glyph g = new Glyph(gs.Index, gs.Metrics, gs.Rect, gs.Scale, gs.AtlasIndex);
                    glyphList.Add(g);
                    glyphByIndex[gs.Index] = g;
                }
                if (s_FldGlyphTable != null)
                {
                    s_FldGlyphTable.SetValue(fa, glyphList);
                }

                List<TMP_Character> charList = new List<TMP_Character>(def.Chars.Length);
                for (int i = 0; i < def.Chars.Length; i++)
                {
                    CharSpec cs = def.Chars[i];
                    Glyph mappedGlyph;
                    TMP_Character tc;
                    if (glyphByIndex.TryGetValue(cs.GlyphIndex, out mappedGlyph))
                    {
                        tc = new TMP_Character(cs.Unicode, fa, mappedGlyph);
                    }
                    else
                    {
                        tc = new TMP_Character();
                        tc.unicode = cs.Unicode;
                        tc.glyphIndex = cs.GlyphIndex;
                    }
                    tc.scale = cs.Scale;
                    charList.Add(tc);
                }
                if (s_FldCharacterTable != null)
                {
                    s_FldCharacterTable.SetValue(fa, charList);
                }

                TMP_FontFeatureTable ft = new TMP_FontFeatureTable();
                ft.glyphPairAdjustmentRecords = new List<TMP_GlyphPairAdjustmentRecord>(def.SortedKerningRecords);
                if (s_FldFontFeatureTable != null)
                {
                    s_FldFontFeatureTable.SetValue(fa, ft);
                }

                if (fa.material != null)
                {
                    PatchMaterial(fa.material, def);
                }

                bool prevGuard = s_IsReadingDefinition;
                s_IsReadingDefinition = true;
                try
                {
                    fa.ReadFontAssetDefinition();
                }
                finally
                {
                    s_IsReadingDefinition = prevGuard;
                }

                PatchRelatedFontAssets(fa);

                s_PatchedAssetCount++;
                TMPro_EventManager.ON_FONT_PROPERTY_CHANGED(true, fa);
                return true;
            }
            catch (Exception ex)
            {
                Main.LogError("Failed to patch TMP_FontAsset '" + fa.name + "': " + ex);
                return false;
            }
        }

        internal static bool IsActiveSceneObject(Component comp)
        {
            if (comp == null)
            {
                return false;
            }
            try
            {
                GameObject go = comp.gameObject;
                return go != null && go.scene.IsValid() && go.activeInHierarchy;
            }
            catch
            {
                return false;
            }
        }

        internal static void PreSyncTextComponent(TMP_Text text)
        {
            if (text == null || s_FontDefs == null)
            {
                return;
            }

            try
            {
                TMP_FontAsset fa = s_FldTextFontAsset != null ? (s_FldTextFontAsset.GetValue(text) as TMP_FontAsset) : text.font;
                FontDef def = ResolveDefForFont(fa);
                if (def == null)
                {
                    return;
                }

                if (s_FldTextSharedMaterial != null)
                {
                    Material sm = s_FldTextSharedMaterial.GetValue(text) as Material;
                    if (sm != null)
                    {
                        PatchMaterial(sm, def);
                    }
                }

                TextMeshProUGUI ugui = text as TextMeshProUGUI;
                if (ugui != null && s_FldUguiBaseMaterial != null)
                {
                    Material bm = s_FldUguiBaseMaterial.GetValue(ugui) as Material;
                    if (bm != null)
                    {
                        PatchMaterial(bm, def);
                    }
                }

                TextMeshPro tmp3d = text as TextMeshPro;
                if (tmp3d != null && s_FldTmp3dRenderer != null)
                {
                    Renderer rend = s_FldTmp3dRenderer.GetValue(tmp3d) as Renderer;
                    if (rend != null && rend.sharedMaterial != null)
                    {
                        PatchMaterial(rend.sharedMaterial, def);
                    }
                }
            }
            catch
            {
            }
        }

        internal static void PreSyncSharedMaterial(TMP_Text text, Material mat)
        {
            if (mat == null || s_FontDefs == null)
            {
                return;
            }

            try
            {
                FontDef def = null;
                if (text != null)
                {
                    TMP_FontAsset fa = s_FldTextFontAsset != null ? (s_FldTextFontAsset.GetValue(text) as TMP_FontAsset) : text.font;
                    def = ResolveDefForFont(fa);
                }
                if (def == null)
                {
                    def = ResolveDefForMaterial(mat);
                }
                if (def != null)
                {
                    PatchMaterial(mat, def);
                }
            }
            catch
            {
            }
        }

        internal static void EnsureUGUIReadyForUpdateMaterial(TextMeshProUGUI ugui)
        {
            if (ugui == null || s_FontDefs == null)
            {
                return;
            }

            try
            {
                TMP_FontAsset fa = s_FldTextFontAsset != null ? (s_FldTextFontAsset.GetValue(ugui) as TMP_FontAsset) : ugui.font;
                FontDef def = ResolveDefForFont(fa);
                if (def == null)
                {
                    return;
                }

                if (s_FldTextSharedMaterial != null)
                {
                    PatchMaterial(s_FldTextSharedMaterial.GetValue(ugui) as Material, def);
                }
                if (s_FldUguiBaseMaterial != null)
                {
                    PatchMaterial(s_FldUguiBaseMaterial.GetValue(ugui) as Material, def);
                }
                if (s_FldTextFontMaterial != null)
                {
                    PatchMaterial(s_FldTextFontMaterial.GetValue(ugui) as Material, def);
                }
                if (s_FldUguiMaskMaterial != null)
                {
                    PatchMaterial(s_FldUguiMaskMaterial.GetValue(ugui) as Material, def);
                }
            }
            catch
            {
            }
        }

        internal static void EnsureTextMeshPro3DReadyForUpdateMaterial(TextMeshPro tmp3d)
        {
            if (tmp3d == null || s_FontDefs == null)
            {
                return;
            }

            try
            {
                TMP_FontAsset fa = s_FldTextFontAsset != null ? (s_FldTextFontAsset.GetValue(tmp3d) as TMP_FontAsset) : tmp3d.font;
                FontDef def = ResolveDefForFont(fa);
                Material sm = s_FldTextSharedMaterial != null ? (s_FldTextSharedMaterial.GetValue(tmp3d) as Material) : null;
                if (def == null && sm != null)
                {
                    def = ResolveDefForMaterial(sm);
                }
                if (def == null)
                {
                    return;
                }

                if (sm != null)
                {
                    PatchMaterial(sm, def);
                }
                if (s_FldTextFontMaterial != null)
                {
                    PatchMaterial(s_FldTextFontMaterial.GetValue(tmp3d) as Material, def);
                }
                Renderer rend = s_FldTmp3dRenderer != null ? (s_FldTmp3dRenderer.GetValue(tmp3d) as Renderer) : tmp3d.renderer;
                if (rend != null && rend.sharedMaterial != null)
                {
                    PatchMaterial(rend.sharedMaterial, def);
                }
            }
            catch
            {
            }
        }

        internal static bool SyncSubMesh3D(TMP_SubMesh sub, bool markDirty)
        {
            if (sub == null || s_FontDefs == null)
            {
                return false;
            }

            try
            {
                TMP_FontAsset fa = s_FldSub3dFontAsset != null ? (s_FldSub3dFontAsset.GetValue(sub) as TMP_FontAsset) : sub.fontAsset;
                FontDef def = ResolveDefForFont(fa);
                Material sm = s_FldSub3dSharedMaterial != null ? (s_FldSub3dSharedMaterial.GetValue(sub) as Material) : sub.sharedMaterial;
                if (def == null && sm != null)
                {
                    def = ResolveDefForMaterial(sm);
                }
                if (def == null)
                {
                    return false;
                }

                bool changed = false;
                if (sm != null && PatchMaterial(sm, def))
                {
                    changed = true;
                }
                if (s_FldSub3dMaterial != null && PatchMaterial(s_FldSub3dMaterial.GetValue(sub) as Material, def))
                {
                    changed = true;
                }
                if (s_FldSub3dFallbackMaterial != null && PatchMaterial(s_FldSub3dFallbackMaterial.GetValue(sub) as Material, def))
                {
                    changed = true;
                }
                Renderer rend = s_FldSub3dRenderer != null ? (s_FldSub3dRenderer.GetValue(sub) as Renderer) : sub.renderer;
                if (rend != null && rend.sharedMaterial != null && PatchMaterial(rend.sharedMaterial, def))
                {
                    changed = true;
                }

                if ((changed || markDirty) && IsActiveSceneObject(sub))
                {
                    sub.SetMaterialDirty();
                }
                return changed;
            }
            catch
            {
                return false;
            }
        }

        internal static bool SyncSubMeshUI(TMP_SubMeshUI sub, bool markDirty)
        {
            if (sub == null || s_FontDefs == null)
            {
                return false;
            }

            try
            {
                TMP_FontAsset fa = s_FldSubFontAsset != null ? (s_FldSubFontAsset.GetValue(sub) as TMP_FontAsset) : sub.fontAsset;
                FontDef def = ResolveDefForFont(fa);
                Material sm = s_FldSubSharedMaterial != null ? (s_FldSubSharedMaterial.GetValue(sub) as Material) : sub.sharedMaterial;
                if (def == null && sm != null)
                {
                    def = ResolveDefForMaterial(sm);
                }
                if (def == null)
                {
                    return false;
                }

                bool changed = false;
                if (sm != null && PatchMaterial(sm, def))
                {
                    changed = true;
                }
                if (s_FldSubMaterial != null && PatchMaterial(s_FldSubMaterial.GetValue(sub) as Material, def))
                {
                    changed = true;
                }
                if (s_FldSubFallbackMaterial != null && PatchMaterial(s_FldSubFallbackMaterial.GetValue(sub) as Material, def))
                {
                    changed = true;
                }
                if (s_FldSubMaskMaterial != null && PatchMaterial(s_FldSubMaskMaterial.GetValue(sub) as Material, def))
                {
                    changed = true;
                }

                if ((changed || markDirty) && IsActiveSceneObject(sub))
                {
                    sub.SetMaterialDirty();
                }
                return changed;
            }
            catch
            {
                return false;
            }
        }

        public static bool SyncTextComponent(TMP_Text text, bool forceCanvasDirty)
        {
            if (text == null || s_FontDefs == null)
            {
                return false;
            }

            try
            {
                TMP_FontAsset fa = s_FldTextFontAsset != null ? (s_FldTextFontAsset.GetValue(text) as TMP_FontAsset) : text.font;
                if (fa == null)
                {
                    return false;
                }

                PatchRelatedFontAssets(fa);
                FontDef def = ResolveDefForFont(fa);

                bool changed = false;
                if (def != null)
                {
                    if (s_FldTextSharedMaterial != null && PatchMaterial(s_FldTextSharedMaterial.GetValue(text) as Material, def))
                    {
                        changed = true;
                    }
                    if (s_FldTextFontMaterial != null && PatchMaterial(s_FldTextFontMaterial.GetValue(text) as Material, def))
                    {
                        changed = true;
                    }
                    if (s_FldTextCurrentMaterial != null && PatchMaterial(s_FldTextCurrentMaterial.GetValue(text) as Material, def))
                    {
                        changed = true;
                    }

                    TextMeshProUGUI ugui = text as TextMeshProUGUI;
                    if (ugui != null)
                    {
                        if (s_FldUguiBaseMaterial != null && PatchMaterial(s_FldUguiBaseMaterial.GetValue(ugui) as Material, def))
                        {
                            changed = true;
                        }
                        if (s_FldUguiMaskMaterial != null && PatchMaterial(s_FldUguiMaskMaterial.GetValue(ugui) as Material, def))
                        {
                            changed = true;
                        }
                    }

                    TextMeshPro tmp3d = text as TextMeshPro;
                    if (tmp3d != null && s_FldTmp3dRenderer != null)
                    {
                        Renderer rend = s_FldTmp3dRenderer.GetValue(tmp3d) as Renderer;
                        if (rend != null && rend.sharedMaterial != null && PatchMaterial(rend.sharedMaterial, def))
                        {
                            changed = true;
                        }
                    }
                }

                if (s_FldTextSharedMaterials != null)
                {
                    Material[] sms = s_FldTextSharedMaterials.GetValue(text) as Material[];
                    if (sms != null)
                    {
                        for (int i = 0; i < sms.Length; i++)
                        {
                            Material m = sms[i];
                            FontDef subDef = (i == 0 && def != null) ? def : ResolveDefForMaterial(m);
                            if (subDef != null && PatchMaterial(m, subDef))
                            {
                                changed = true;
                            }
                        }
                    }
                }

                if (s_FldTextFontMaterials != null)
                {
                    Material[] fms = s_FldTextFontMaterials.GetValue(text) as Material[];
                    if (fms != null)
                    {
                        for (int i = 0; i < fms.Length; i++)
                        {
                            Material m = fms[i];
                            FontDef subDef = (i == 0 && def != null) ? def : ResolveDefForMaterial(m);
                            if (subDef != null && PatchMaterial(m, subDef))
                            {
                                changed = true;
                            }
                        }
                    }
                }

                if (IsActiveSceneObject(text))
                {
                    TMP_SubMeshUI[] subs = text.GetComponentsInChildren<TMP_SubMeshUI>(true);
                    if (subs != null)
                    {
                        for (int i = 0; i < subs.Length; i++)
                        {
                            if (SyncSubMeshUI(subs[i], forceCanvasDirty))
                            {
                                changed = true;
                            }
                        }
                    }

                    TMP_SubMesh[] subs3d = text.GetComponentsInChildren<TMP_SubMesh>(true);
                    if (subs3d != null)
                    {
                        for (int i = 0; i < subs3d.Length; i++)
                        {
                            if (SyncSubMesh3D(subs3d[i], forceCanvasDirty))
                            {
                                changed = true;
                            }
                        }
                    }

                    if (changed || forceCanvasDirty)
                    {
                        text.SetMaterialDirty();
                        text.SetVerticesDirty();
                    }
                }

                return changed;
            }
            catch
            {
                return false;
            }
        }

        public static int PatchAllLoadedFontsAndMaterials(bool refreshTexts)
        {
            if (s_FontDefs == null)
            {
                return 0;
            }

            int newlyPatchedFonts = 0;
            int newlyPatchedMaterials = 0;

            try
            {
                TMP_FontAsset[] fonts = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
                if (fonts != null)
                {
                    for (int i = 0; i < fonts.Length; i++)
                    {
                        try
                        {
                            if (PatchFontAsset(fonts[i]))
                            {
                                newlyPatchedFonts++;
                            }
                        }
                        catch
                        {
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Main.LogWarning("PatchAllLoadedFonts scan warning: " + ex.Message);
            }

            try
            {
                Material[] mats = Resources.FindObjectsOfTypeAll<Material>();
                if (mats != null)
                {
                    for (int i = 0; i < mats.Length; i++)
                    {
                        try
                        {
                            Material m = mats[i];
                            FontDef def = ResolveDefForMaterial(m);
                            if (def != null && PatchMaterial(m, def))
                            {
                                newlyPatchedMaterials++;
                            }
                        }
                        catch
                        {
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Main.LogWarning("PatchAllLoadedMaterials scan warning: " + ex.Message);
            }

            if (refreshTexts || newlyPatchedFonts > 0 || newlyPatchedMaterials > 0)
            {
                try
                {
                    TMP_Text[] texts = Resources.FindObjectsOfTypeAll<TMP_Text>();
                    if (texts != null)
                    {
                        for (int i = 0; i < texts.Length; i++)
                        {
                            try
                            {
                                TMP_Text t = texts[i];
                                if (t == null)
                                {
                                    continue;
                                }
                                bool matChanged = SyncTextComponent(t, refreshTexts);
                                if ((refreshTexts || matChanged) && IsActiveSceneObject(t))
                                {
                                    t.SetAllDirty();
                                    if (t.canvas != null || t is TextMeshPro)
                                    {
                                        t.ForceMeshUpdate();
                                    }
                                }
                            }
                            catch
                            {
                            }
                        }
                    }

                    TMP_SubMeshUI[] subMeshes = Resources.FindObjectsOfTypeAll<TMP_SubMeshUI>();
                    if (subMeshes != null)
                    {
                        for (int i = 0; i < subMeshes.Length; i++)
                        {
                            SyncSubMeshUI(subMeshes[i], refreshTexts);
                        }
                    }

                    TMP_SubMesh[] subMeshes3d = Resources.FindObjectsOfTypeAll<TMP_SubMesh>();
                    if (subMeshes3d != null)
                    {
                        for (int i = 0; i < subMeshes3d.Length; i++)
                        {
                            SyncSubMesh3D(subMeshes3d[i], refreshTexts);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Main.LogWarning("PatchAllLoadedTexts refresh warning: " + ex.Message);
                }
            }

            return newlyPatchedFonts;
        }
    }
}
