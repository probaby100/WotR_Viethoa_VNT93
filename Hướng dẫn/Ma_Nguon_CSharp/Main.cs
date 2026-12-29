using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityModManagerNet;

#if VIETHOA_50
[assembly: AssemblyTitle("VietHoa_50")]
[assembly: AssemblyProduct("Pathfinder: WotR Vietnamese Localization 50% UMM Mod")]
#else
[assembly: AssemblyTitle("VietHoa_100")]
[assembly: AssemblyProduct("Pathfinder: WotR Vietnamese Localization 100% UMM Mod")]
#endif
[assembly: AssemblyCopyright("Dich boi AI - Hieu chinh boi VNT93 (Free Localization)")]
[assembly: AssemblyVersion("2.0.0.0")]
[assembly: AssemblyFileVersion("2.0.0.0")]

#if VIETHOA_50
namespace PathfinderWotRVietHoa50
#else
namespace PathfinderWotRVietHoa100
#endif
{
    public static class Main
    {
        private const string SharedFontOwnerKey = "VNT93_WotR_FontOwner";
        private const string SharedFontPatchActionKey = "VNT93_WotR_PatchFontsAction";
        private const string SharedFontCountKey = "VNT93_WotR_FontCount";
        private const string SharedSwitchingPeerKey = "VNT93_WotR_SwitchingPeer";

        public static UnityModManager.ModEntry ModEntry;
        public static ModConfig Settings;
        public static bool IsModEnabled;
        public static bool IsFontOwner;
        private static bool s_CoreInitialized;

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            ModEntry = modEntry;
            Settings = ModConfig.Load(modEntry.Path);

            modEntry.OnToggle = OnToggle;
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;

            try
            {
                UnityModManager.ModEntry peer = UnityModManager.FindMod(ModConstants.PeerId);

#if !VIETHOA_50
                if (modEntry.Enabled && peer != null && peer.Enabled && !peer.Active)
                {
                    peer.Enabled = false;
                }
#else
                if (modEntry.Enabled && peer != null && peer.Active && Time.frameCount <= 5)
                {
                    modEntry.Enabled = false;
                    IsModEnabled = false;
                    return true;
                }
#endif

                if (modEntry.Enabled)
                {
                    DeactivatePeerMod();
                    IsModEnabled = true;
                    EnsureCoreInitialized();
                    BootAndMenuHelper.ScanAndApplyBootLogo();
                    if (Time.frameCount > 5)
                    {
                        BootAndMenuHelper.RefreshLiveUI();
                    }
                    else
                    {
                        InvokeSharedFontPatch(false);
                    }
                }
                else
                {
                    IsModEnabled = false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogError("Fatal error initializing " + ModConstants.SelfId + ": " + ex);
                return false;
            }
        }

        internal static void InvokeSharedFontPatch(bool refreshTexts)
        {
            try
            {
                Action<bool> sharedAction = AppDomain.CurrentDomain.GetData(SharedFontPatchActionKey) as Action<bool>;
                if (sharedAction != null)
                {
                    sharedAction(refreshTexts);
                }
                else if (IsFontOwner)
                {
                    FontPatcher.PatchAllLoadedFontsAndMaterials(refreshTexts);
                }
            }
            catch
            {
            }
        }

        private static void EnsureCoreInitialized()
        {
            if (s_CoreInitialized)
            {
                return;
            }

            string dataDir = Path.Combine(ModEntry.Path, "Data");
            string locBin = Path.Combine(dataDir, "vi_strings.bin");
            string fontBin = Path.Combine(dataDir, "fonts_pack.bin");
            string logoPng = Path.Combine(dataDir, "UI_Logo2.png");

            LocalizationDatabase.Load(locBin);

            object existingFontOwner = AppDomain.CurrentDomain.GetData(SharedFontOwnerKey);
            if (existingFontOwner == null)
            {
                IsFontOwner = true;
                AppDomain.CurrentDomain.SetData(SharedFontOwnerKey, ModConstants.SelfId);
                FontPatcher.Load(fontBin);
                AppDomain.CurrentDomain.SetData(SharedFontCountKey, FontPatcher.LoadedFontDefCount);
                AppDomain.CurrentDomain.SetData(SharedFontPatchActionKey, new Action<bool>(delegate(bool refresh)
                {
                    FontPatcher.PatchAllLoadedFontsAndMaterials(refresh);
                }));
            }
            else
            {
                IsFontOwner = false;
                Log("Reusing active 2048x2048 SDF font atlases owned by " + existingFontOwner.ToString() + ".");
            }

            BootAndMenuHelper.Init(logoPng);

            HarmonyPatches.ApplyAll("com.vnt93.pathfinderwotr." + ModConstants.SelfId.ToLowerInvariant(), IsFontOwner);
            SceneManager.sceneLoaded += OnSceneLoaded;

            s_CoreInitialized = true;
            Log("Initialized " + ModConstants.SelfId + " v2.0.0 (AI & VNT93)!");
        }

        private static int GetSharedFontCount()
        {
            if (IsFontOwner)
            {
                return FontPatcher.LoadedFontDefCount;
            }
            try
            {
                object countObj = AppDomain.CurrentDomain.GetData(SharedFontCountKey);
                if (countObj is int)
                {
                    return (int)countObj;
                }
            }
            catch
            {
            }
            return 0;
        }

        private static bool IsSwitchingPeer()
        {
            try
            {
                object val = AppDomain.CurrentDomain.GetData(SharedSwitchingPeerKey);
                return val is bool && (bool)val;
            }
            catch
            {
                return false;
            }
        }

        private static void DeactivatePeerMod()
        {
            AppDomain.CurrentDomain.SetData(SharedSwitchingPeerKey, true);
            try
            {
                UnityModManager.ModEntry peer = UnityModManager.FindMod(ModConstants.PeerId);
                if (peer != null)
                {
                    peer.Enabled = false;
                    if (peer.Active)
                    {
                        peer.Active = false;
                    }
                }
            }
            catch
            {
            }
            finally
            {
                AppDomain.CurrentDomain.SetData(SharedSwitchingPeerKey, null);
            }
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (IsFontOwner)
            {
                FontPatcher.PatchAllLoadedFontsAndMaterials(true);
            }
            if (IsModEnabled)
            {
                BootAndMenuHelper.ScanAndApplyBootLogo();
            }
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            if (value)
            {
                DeactivatePeerMod();
                EnsureCoreInitialized();
            }

            bool changed = IsModEnabled != value;
            IsModEnabled = value;

            // Skip intermediate logo restore & full-scene refresh when being deactivated
            // directly by the sibling VietHoa mod, which will perform a single unified refresh.
            if (!value && IsSwitchingPeer())
            {
                return true;
            }

            BootAndMenuHelper.ScanAndApplyBootLogo();
            if (changed)
            {
                BootAndMenuHelper.RefreshLiveUI();
            }
            return true;
        }

        private static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            if (Settings != null)
            {
                Settings.Save(modEntry.Path);
            }
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            GUILayout.BeginVertical("box");
            GUILayout.Label("<b><size=15>VIỆT HÓA PATHFINDER: WRATH OF THE RIGHTEOUS — " + ModConstants.SelfId.ToUpperInvariant() + "</size></b>");
            GUILayout.Label("<b>Chế độ đang chọn:</b> " + ModConstants.ModeTitle);
            GUILayout.Label("<i>Dịch bởi AI - Hiệu chỉnh bởi VNT93. Bản dịch này là miễn phí, nếu bạn trả tiền cho bản dịch này, bạn đã bị lừa.</i>");
            GUILayout.Space(4f);
            int fontCount = GetSharedFontCount();
            GUILayout.Label(string.Format(
                "Trạng thái dữ liệu: Đã nạp <b>{0:N0}</b> chuỗi dịch | Đã đồng bộ <b>{1}/7</b> bộ phông SDF (2048x2048)",
                LocalizationDatabase.LoadedCount,
                fontCount
            ));
            GUILayout.EndVertical();

            GUILayout.Space(8f);
            GUILayout.Label("<i>Mẹo chuyển đổi nhanh: Để đổi giữa Bản 100% và Bản 50%, chỉ cần tích chọn mod tương ứng ngay trên danh sách Mod của UMM (mod còn lại sẽ tự động tắt). Các cửa sổ giao diện đang mở sẵn sẽ cập nhật đầy đủ khi đóng/mở lại hoặc chuyển cảnh.</i>");

            GUILayout.Space(6f);
            bool newBootLogo = GUILayout.Toggle(Settings.EnableBootLogo, " Hiển thị Logo khởi động phong cách Worldwound (Việt hóa bởi AI - Hiệu chỉnh bởi VNT93)");
            if (newBootLogo != Settings.EnableBootLogo)
            {
                Settings.EnableBootLogo = newBootLogo;
                Settings.Save(modEntry.Path);
                BootAndMenuHelper.ScanAndApplyBootLogo();
            }

            bool newMenuNotice = GUILayout.Toggle(Settings.EnableMainMenuNotice, " Hiển thị thông báo chào mừng Việt hóa trên tờ giấy da ở Menu chính");
            if (newMenuNotice != Settings.EnableMainMenuNotice)
            {
                Settings.EnableMainMenuNotice = newMenuNotice;
                Settings.Save(modEntry.Path);
                BootAndMenuHelper.RefreshLiveUI();
            }

            GUILayout.Space(8f);
            if (GUILayout.Button("Làm mới Giao diện & Phông chữ ngay lập tức", GUILayout.Width(340f)))
            {
                BootAndMenuHelper.RefreshLiveUI();
            }
        }

        public static void Log(string msg)
        {
            if (ModEntry != null && ModEntry.Logger != null)
            {
                ModEntry.Logger.Log(msg);
            }
        }

        public static void LogWarning(string msg)
        {
            if (ModEntry != null && ModEntry.Logger != null)
            {
                ModEntry.Logger.Warning(msg);
            }
        }

        public static void LogError(string msg)
        {
            if (ModEntry != null && ModEntry.Logger != null)
            {
                ModEntry.Logger.Error(msg);
            }
        }
    }
}
