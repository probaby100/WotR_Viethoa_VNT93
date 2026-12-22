using System;
using System.IO;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#if VIETHOA_50
namespace PathfinderWotRVietHoa50
#else
namespace PathfinderWotRVietHoa100
#endif
{
    public static class BootAndMenuHelper
    {
        private const string SharedOrigBootSpriteKey = "VNT93_WotR_OrigBootSprite";
        private const string SharedCustomBootSpriteKey = "VNT93_WotR_CustomBootSprite";
        private const string SharedBootLogoAppliedKey = "VNT93_WotR_BootLogoApplied";

        public const string NoticeMode100 =
            "<size=21><b>Chào mừng bạn đến với bản Việt hóa Cơn Thịnh Nộ Của Chính Nhân!</b>\n" +
            "Phiên bản <i>Bản Dịch 100% (Mod UMM)</i> dịch trọn vẹn cốt truyện, địa danh, kỹ năng và vật phẩm sang tiếng Việt dễ hiểu.\n" +
            "Dịch bởi AI - Hiệu chỉnh bởi VNT93.\n" +
            "Bản dịch này là miễn phí, nếu bạn trả tiền cho bản dịch này, bạn đã bị lừa.</size>";

        public const string NoticeMode50 =
            "<size=21><b>Chào mừng bạn đến với bản Việt hóa Pathfinder: Wrath of the Righteous!</b>\n" +
            "Phiên bản <i>Bản Dịch 50% (Mod UMM)</i> giữ nguyên tên kỹ năng, lớp nhân vật, vật phẩm & địa danh gốc tiếng Anh để tiện tra cứu.\n" +
            "Dịch bởi AI - Hiệu chỉnh bởi VNT93.\n" +
            "Bản dịch này là miễn phí, nếu bạn trả tiền cho bản dịch này, bạn đã bị lừa.</size>";

        private static Sprite s_CustomBootSprite;

        private static Type s_GameStarterType;
        private static FieldInfo s_LogoImageField;

        private static Type s_LocMgrType;
        private static PropertyInfo s_LocMgrInitializedProp;
        private static FieldInfo s_LocMgrCurrentPackField;
        private static MethodInfo s_OnLocaleChangedMethod;

        private static Type s_MainMenuViewType;
        private static FieldInfo s_MotivationTextField;
        private static PropertyInfo s_MainMenuViewModelProp;
        private static MethodInfo s_GetIntroductoryTextMethod;
        private static MethodInfo s_SetupMotivationTextMethod;

        private static PropertyInfo FindPropertyInHierarchy(Type type, string propName)
        {
            BindingFlags bf = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            Type cur = type;
            while (cur != null && cur != typeof(object))
            {
                PropertyInfo pi = cur.GetProperty(propName, bf);
                if (pi != null)
                {
                    return pi;
                }
                cur = cur.BaseType;
            }
            return null;
        }

        private static bool GetSharedBootLogoApplied()
        {
            try
            {
                object val = AppDomain.CurrentDomain.GetData(SharedBootLogoAppliedKey);
                return val is bool && (bool)val;
            }
            catch
            {
                return false;
            }
        }

        private static void SetSharedBootLogoApplied(bool value)
        {
            try
            {
                AppDomain.CurrentDomain.SetData(SharedBootLogoAppliedKey, value);
            }
            catch
            {
            }
        }

        public static void Init(string logoPngPath)
        {
            if (s_CustomBootSprite != null)
            {
                return;
            }

            try
            {
                Assembly gameAsm = HarmonyPatches.FindGameAssembly();
                if (gameAsm != null)
                {
                    s_GameStarterType = gameAsm.GetType("Kingmaker.GameStarter", false);
                    if (s_GameStarterType != null)
                    {
                        s_LogoImageField = s_GameStarterType.GetField("m_LogoImage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    }

                    s_LocMgrType = gameAsm.GetType("Kingmaker.Localization.LocalizationManager", false);
                    if (s_LocMgrType != null)
                    {
                        BindingFlags sbf = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
                        s_LocMgrInitializedProp = s_LocMgrType.GetProperty("Initialized", sbf);
                        s_LocMgrCurrentPackField = s_LocMgrType.GetField("CurrentPack", sbf);
                        s_OnLocaleChangedMethod = s_LocMgrType.GetMethod("OnLocaleChanged", sbf);
                    }

                    s_MainMenuViewType = gameAsm.GetType("Kingmaker.UI.MVVM._PCView.MainMenu.MainMenuView", false);
                    if (s_MainMenuViewType != null)
                    {
                        BindingFlags ibf = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                        s_MotivationTextField = s_MainMenuViewType.GetField("m_MotivationText", ibf);
                        s_MainMenuViewModelProp = FindPropertyInHierarchy(s_MainMenuViewType, "ViewModel");
                        s_SetupMotivationTextMethod = s_MainMenuViewType.GetMethod("SetupMotivationText", ibf);
                    }

                    Type mmVmType = gameAsm.GetType("Kingmaker.UI.MVVM._VM.MainMenu.MainMenuVM", false);
                    if (mmVmType != null)
                    {
                        s_GetIntroductoryTextMethod = mmVmType.GetMethod("GetIntroductoryText", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
                    }
                }

                Sprite sharedCustom = AppDomain.CurrentDomain.GetData(SharedCustomBootSpriteKey) as Sprite;
                if (sharedCustom != null)
                {
                    s_CustomBootSprite = sharedCustom;
                    return;
                }

                if (File.Exists(logoPngPath))
                {
                    byte[] pngBytes = File.ReadAllBytes(logoPngPath);
                    Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false, false);
                    if (ImageConversion.LoadImage(tex, pngBytes, false))
                    {
                        tex.name = "UI_Logo2_VietHoa_VNT93";
                        tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                        tex.wrapMode = TextureWrapMode.Clamp;
                        tex.filterMode = FilterMode.Bilinear;

                        Sprite sp = Sprite.Create(
                            tex,
                            new Rect(0f, 0f, (float)tex.width, (float)tex.height),
                            new Vector2(0.5f, 0.5f),
                            100f,
                            0u,
                            SpriteMeshType.FullRect
                        );
                        sp.name = "UI_Logo2_VietHoa_Sprite";
                        sp.hideFlags = HideFlags.DontUnloadUnusedAsset;
                        s_CustomBootSprite = sp;
                        AppDomain.CurrentDomain.SetData(SharedCustomBootSpriteKey, sp);
                        Main.Log(string.Format("Loaded custom Worldwound boot logo ({0}x{1}).", tex.width, tex.height));
                    }
                }
            }
            catch (Exception ex)
            {
                Main.LogWarning("BootAndMenuHelper.Init warning: " + ex.Message);
            }
        }

        public static void ApplyBootLogoToInstance(object gameStarter)
        {
            if (gameStarter == null || s_LogoImageField == null || s_CustomBootSprite == null)
            {
                return;
            }

            try
            {
                Image img = s_LogoImageField.GetValue(gameStarter) as Image;
                if (img == null)
                {
                    return;
                }

                Sprite origSprite = AppDomain.CurrentDomain.GetData(SharedOrigBootSpriteKey) as Sprite;
                if (origSprite == null && img.sprite != null && img.sprite.name != "UI_Logo2_VietHoa_Sprite")
                {
                    origSprite = img.sprite;
                    AppDomain.CurrentDomain.SetData(SharedOrigBootSpriteKey, origSprite);
                }

                bool shouldShowCustom = Main.IsModEnabled && Main.Settings != null && Main.Settings.EnableBootLogo;
                if (shouldShowCustom)
                {
                    if (img.sprite != s_CustomBootSprite)
                    {
                        img.sprite = s_CustomBootSprite;
                        img.SetAllDirty();
                    }
                    SetSharedBootLogoApplied(true);
                }
                else if (GetSharedBootLogoApplied() && origSprite != null && img.sprite == s_CustomBootSprite)
                {
                    img.sprite = origSprite;
                    img.SetAllDirty();
                    SetSharedBootLogoApplied(false);
                }
            }
            catch (Exception ex)
            {
                Main.LogWarning("ApplyBootLogoToInstance warning: " + ex.Message);
            }
        }

        public static void ScanAndApplyBootLogo()
        {
            if (s_GameStarterType == null)
            {
                return;
            }
            try
            {
                UnityEngine.Object[] starters = Resources.FindObjectsOfTypeAll(s_GameStarterType);
                if (starters != null)
                {
                    for (int i = 0; i < starters.Length; i++)
                    {
                        ApplyBootLogoToInstance(starters[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                Main.LogWarning("ScanAndApplyBootLogo warning: " + ex.Message);
            }
        }

        internal static bool IsLocalizationManagerReady()
        {
            try
            {
                if (s_LocMgrInitializedProp != null)
                {
                    object initVal = s_LocMgrInitializedProp.GetValue(null, null);
                    if (!(initVal is bool) || !(bool)initVal)
                    {
                        return false;
                    }
                }
                if (s_LocMgrCurrentPackField != null && s_LocMgrCurrentPackField.GetValue(null) == null)
                {
                    return false;
                }
                return s_OnLocaleChangedMethod != null;
            }
            catch
            {
                return false;
            }
        }

        public static void RefreshLiveUI()
        {
            try
            {
                if (IsLocalizationManagerReady())
                {
                    try
                    {
                        s_OnLocaleChangedMethod.Invoke(null, null);
                    }
                    catch
                    {
                    }
                }

                if (s_MainMenuViewType != null)
                {
                    UnityEngine.Object[] views = Resources.FindObjectsOfTypeAll(s_MainMenuViewType);
                    if (views != null)
                    {
                        for (int i = 0; i < views.Length; i++)
                        {
                            MonoBehaviour mb = views[i] as MonoBehaviour;
                            if (mb != null && FontPatcher.IsActiveSceneObject(mb))
                            {
                                try
                                {
                                    bool updatedDirectly = false;
                                    if (s_MotivationTextField != null && s_MainMenuViewModelProp != null && s_GetIntroductoryTextMethod != null)
                                    {
                                        TMP_Text motText = s_MotivationTextField.GetValue(mb) as TMP_Text;
                                        object vm = s_MainMenuViewModelProp.GetValue(mb, null);
                                        if (motText != null && vm != null)
                                        {
                                            string intro = s_GetIntroductoryTextMethod.Invoke(vm, null) as string;
                                            if (intro != null)
                                            {
                                                motText.text = intro;
                                                updatedDirectly = true;
                                            }
                                        }
                                    }

                                    if (!updatedDirectly && s_SetupMotivationTextMethod != null)
                                    {
                                        s_SetupMotivationTextMethod.Invoke(mb, null);
                                    }
                                }
                                catch
                                {
                                }
                            }
                        }
                    }
                }

                Main.InvokeSharedFontPatch(true);
            }
            catch (Exception ex)
            {
                Main.LogWarning("RefreshLiveUI warning: " + ex.Message);
            }
        }
    }
}
