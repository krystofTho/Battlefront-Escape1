using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Audio;

public class bl_AllOptionsPro : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject[] Panels;
    [SerializeField] private Button[] PanelButtons;
    [SerializeField] private Animator PanelAnimator;

    [Header("Settings")]
    public bool ApplyOnStart = false;
    public bool AutoApplyResolution = true;
    public bool SaveOnDisable = true;
    public bool AnimateHidePanel = true;
    public int StartWindow;
    [SerializeField, Range(0, 8)] private int DefaultQuality = 3;
    [SerializeField, Range(0, 15)] private int DefaultResolution = 7;
    [SerializeField, Range(0, 3)] private int DefaultAntiAliasing = 1;
    [SerializeField, Range(0, 2)] private int DefaultAnisoTropic = 1;
    [SerializeField, Range(0, 2)] private int DefaultVSync = 1;
    [SerializeField, Range(0, 2)] private int DefaultBlendWeight = 1;
    [SerializeField, Range(0, 100)] private int DefaultShadowDistance = 40;
    [SerializeField, Range(0, 1)] private int DefaultBrightness = 1;
    [SerializeField, Range(0.01f, 3)] private int DefaultLoadBias = 1;

    [Header("Options Name")]
    [SerializeField] private string[] AntiAliasingNames = new string[] { "X0", "X2", "X4", "X8" };
    [SerializeField] private string[] VSyncNames = new string[] { "Don't Sync", "Every V Blank", "Every Second V Blank" };
    [SerializeField] private string[] TextureQualityNames = new string[] { "HIGH", "MEDIUM", "LOW", "VERY LOW" };
    [SerializeField] private string[] ShadowCascadeNames = new string[] { "NO CASCADES", "TWO CASCADES", "FOUR CASCADES" };

    [Header("References")]
    [SerializeField] private GameObject SettingsPanel;
    [SerializeField] private Animator ContentAnim;
    public Text QualityText = null;
    private int CurrentQuality = 0;

    public Text AnisotropicText = null;
    private int CurrentAS = 0;

    public Text AntiAliasingText = null;
    private int CurrentAA = 0;

    public Text vSyncText = null;
    private int CurrentVSC = 0;

    public Text blendWeightsText = null;
    private int CurrentBW = 0;

    public Text ResolutionText;
    private int CurrentRS = 0;

    [SerializeField] private Text FullScreenOnText;
    private bool useFullScreen = false;

    [SerializeField] private Text TextureLimitText;
    private int CurrentTL = 0;

    [SerializeField] private Text RealtimeReflectionText;
    private bool _realtimeReflection;

    [SerializeField] private Text LoadBiasText;
    private float _lodBias;

    [SerializeField] private Text ShadowCascadeText;
    private int CurrentSC = 2;
    private int[] ShadowCascadeOptions = new int[] { 0, 2, 4 };

    [SerializeField] private Text ShowFPSText;
    private bool _showFPS = false;

    [SerializeField] private Text ShadowDistanceText = null;
    [SerializeField] private Slider ShadowDistanceSlider;
    private float cacheShadowDistance;

    [SerializeField] private Slider BrightnessSlider;
    [SerializeField] private Slider LoadBiasSlider;
    [SerializeField] private Slider HUDScaleFactor;

    [SerializeField] private Text HudScaleText;
    [SerializeField] private Text BrightnessText;

    private float _brightness;

    [SerializeField] private Text ShadowProjectionText;
    private bool shadowProjection = false;

    [SerializeField] private Text ShadowEnebleText;
    private bool _shadowEnable;

    [SerializeField] private Text PauseText;
    private bool _isPauseSound;

    [SerializeField] private Text VolumenText;
    [SerializeField] private Slider VolumenSlider;
    [SerializeField] private Text TitlePanelText;
    [SerializeField] private CanvasScaler HUDCanvas;
    [SerializeField] private GameObject[] FPSObject;

    [Header("SFX and Music Volume")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string sfxVolumeParameter = "SFXVolume";
    [SerializeField] private string musicVolumeParameter = "MusicVolume";
    private float _sfxVolume = 1f;
    private float _musicVolume = 1f;

    [SerializeField] private Slider SFXSlider;
    [SerializeField] private Slider MusicSlider;
    [SerializeField] private Text SFXVolumeText;
    [SerializeField] private Text MusicVolumeText;

    private bl_BrightnessImage BrightnessImage;
    private float _hudScale;
    private bool Show = false;
    private float _volumen;

    void Awake()
    {
        if (FindFirstObjectByType<bl_BrightnessImage>() != null)
        {
            BrightnessImage = FindFirstObjectByType<bl_BrightnessImage>();
        }

        if (HUDCanvas)
        {
            _hudScale = 1f - HUDCanvas.matchWidthOrHeight;
        }
    }

    void Start()
    {
        if (ApplyOnStart)
        {
            LoadAndApply();
        }
        else
        {
            LoadOptionsToUI();
        }

        ChangeWindow(StartWindow, false);
        ChangeSelectionButton(PanelButtons[StartWindow]);
        SettingsPanel.SetActive(false);
    }

   
    private void RefreshUI()
    {
        if (ApplyOnStart) LoadAndApply();
        else LoadOptionsToUI();
    }

    private IEnumerator RefreshUINextFrame()
    {
        yield return null;
        RefreshUI();
    }

    void OnEnable()
    {
        StartCoroutine(RefreshUINextFrame());
        SFXSlider.onValueChanged.AddListener(SetSFXVolume);
        MusicSlider.onValueChanged.AddListener(SetMusicVolume);

        SFXSlider.value = _sfxVolume;
        MusicSlider.value = _musicVolume;
    }

    void OnDisable()
    {
        if (SaveOnDisable)
        {
            SaveOptions();
        }
    }

    void OnApplicationQuit()
    {
        if (SaveOnDisable)
        {
            SaveOptions();
        }
    }

    public void ChangeWindow(int _id)
    {
        PanelAnimator.Play("Change", 0, 0);
        StartCoroutine(WaitForSwichet(_id));
    }

    public void ChangeWindow(int _id, bool anim)
    {
        if (anim)
        {
            PanelAnimator.Play("Change", 0, 0);
        }

        StartCoroutine(WaitForSwichet(_id));
    }

    public void ChangeSelectionButton(Button b)
    {
        for (int i = 0; i < PanelButtons.Length; i++)
        {
            PanelButtons[i].interactable = true;
        }

        b.interactable = false;
    }

    public void ShowMenu()
    {
        Show = !Show;

        if (Show)
        {
            StopCoroutine("HideAnimate");
            SettingsPanel.SetActive(true);
            ContentAnim.SetBool("Show", true);
            StartCoroutine(RefreshUINextFrame());
        }
        else
        {
            if (AnimateHidePanel)
            {
                StartCoroutine("HideAnimate");
            }
            else
            {
                SettingsPanel.SetActive(false);
            }
        }
    }

    public void GameQuality(bool mas)
    {
        if (mas)
        {
            CurrentQuality = (CurrentQuality + 1) % QualitySettings.names.Length;
        }
        else
        {
            if (CurrentQuality != 0)
            {
                CurrentQuality = (CurrentQuality - 1) % QualitySettings.names.Length;
            }
            else
            {
                CurrentQuality = QualitySettings.names.Length - 1;
            }
        }

        QualityText.text = QualitySettings.names[CurrentQuality].ToUpper();
        QualitySettings.SetQualityLevel(CurrentQuality);
    }

    public void AntiStropic(bool b)
    {
        if (b)
        {
            CurrentAS = (CurrentAS + 1) % 3;
        }
        else
        {
            if (CurrentAS != 0)
            {
                CurrentAS = (CurrentAS - 1) % 3;
            }
            else
            {
                CurrentAS = 2;
            }
        }

        switch (CurrentAS)
        {
            case 0:
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
                AnisotropicText.text = AnisotropicFiltering.Disable.ToString().ToUpper();
                break;
            case 1:
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
                AnisotropicText.text = AnisotropicFiltering.Enable.ToString().ToUpper();
                break;
            case 2:
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
                AnisotropicText.text = AnisotropicFiltering.ForceEnable.ToString().ToUpper();
                break;
        }
    }

    public void FullScreenMode(bool use)
    {
        useFullScreen = use;
        FullScreenOnText.text = useFullScreen ? "ON" : "OFF";

#if UNITY_EDITOR
        Debug.Log("Full Screen Settings just work on build.");
#endif
    }

    public void AntiAliasing(bool b)
    {
        CurrentAA = b ? (CurrentAA + 1) % 4 : (CurrentAA != 0 ? (CurrentAA - 1) % 4 : 3);
        AntiAliasingText.text = AntiAliasingNames[CurrentAA].ToUpper();

        switch (CurrentAA)
        {
            case 0:
                QualitySettings.antiAliasing = 0;
                break;
            case 1:
                QualitySettings.antiAliasing = 2;
                break;
            case 2:
                QualitySettings.antiAliasing = 4;
                break;
            case 3:
                QualitySettings.antiAliasing = 8;
                break;
        }
    }

    public void ShowFPS()
    {
        _showFPS = !_showFPS; // Přepínáme stav FPS (ON/OFF)
        ShowFPSText.text = _showFPS ? "ON" : "OFF";

        // Používáme statickou metodu SetFPSVisibility pro změnu viditelnosti
        bl_FramesPerSecondsPro.SetFPSVisibility(_showFPS); // Zajišťuje, že FPS bude viditelný nebo skrytý ve všech scénách
    }

    public void PauseSound(bool b)
    {
        _isPauseSound = b;
        PauseText.text = _isPauseSound ? "ON" : "OFF";
    }

    public void VSyncCount(bool b)
    {
        CurrentVSC = b ? (CurrentVSC + 1) % 3 : (CurrentVSC != 0 ? (CurrentVSC - 1) % 3 : 2);
        vSyncText.text = VSyncNames[CurrentVSC].ToUpper();

        switch (CurrentVSC)
        {
            case 0:
                QualitySettings.vSyncCount = 0;
                break;
            case 1:
                QualitySettings.vSyncCount = 1;
                break;
            case 2:
                QualitySettings.vSyncCount = 2;
                break;
        }
    }

    public void TextureQuality(bool b)
    {
        CurrentTL = b ? (CurrentTL + 1) % 4 : (CurrentTL != 0 ? (CurrentTL - 1) % 4 : 3);
        QualitySettings.globalTextureMipmapLimit = CurrentTL;
        TextureLimitText.text = TextureQualityNames[CurrentTL];
    }

    public void ShadowCascades(bool b)
    {
        CurrentSC = b ? (CurrentSC + 1) % 3 : (CurrentSC != 0 ? (CurrentSC - 1) % 3 : 2);
        QualitySettings.shadowCascades = ShadowCascadeOptions[CurrentSC];
        ShadowCascadeText.text = ShadowCascadeNames[CurrentSC];
    }

    public void blendWeights(bool b)
    {
        CurrentBW = b ? (CurrentBW + 1) % 3 : (CurrentBW != 0 ? (CurrentBW - 1) % 3 : 2);

        switch (CurrentBW)
        {
            case 0:
                QualitySettings.skinWeights = SkinWeights.OneBone;
                blendWeightsText.text = SkinWeights.OneBone.ToString().ToUpper();
                break;
            case 1:
                QualitySettings.skinWeights = SkinWeights.TwoBones;
                blendWeightsText.text = SkinWeights.TwoBones.ToString().ToUpper();
                break;
            case 2:
                QualitySettings.skinWeights = SkinWeights.FourBones;
                blendWeightsText.text = SkinWeights.FourBones.ToString().ToUpper();
                break;
        }
    }

    public void SetBrightness(float v)
    {
        if (BrightnessImage == null)
            return;

        _brightness = v;
        BrightnessImage.SetValue(v);
        BrightnessSlider.value = v;
        BrightnessText.text = string.Format("{0}%", (v * 100).ToString("F0"));
    }

    public void SetLodBias(float value)
    {
        QualitySettings.lodBias = value;
        _lodBias = value;
        LoadBiasText.text = value.ToString("F2");
    }

    public void ShadowDistance(float value)
    {
        if (_shadowEnable)
        {
            QualitySettings.shadowDistance = value;
        }

        ShadowDistanceText.text = string.Format("{0}m", value.ToString("F0"));
        cacheShadowDistance = value;
    }

    public void SetShadowEnable(bool enable)
    {
        QualitySettings.shadowDistance = enable ? cacheShadowDistance : 0;
        _shadowEnable = enable;
        ShadowEnebleText.text = enable ? "ENABLE" : "DISABLE";
    }

    public void SetRealTimeReflection(bool b)
    {
        QualitySettings.realtimeReflectionProbes = b;
        _realtimeReflection = b;
        RealtimeReflectionText.text = _realtimeReflection ? "ENABLE" : "DISABLE";
    }

    public void SetHUDScale(float value)
    {
        if (HUDCanvas == null)
            return;

        HUDCanvas.matchWidthOrHeight = 1f - value;
        _hudScale = value;
        HudScaleText.text = value.ToString("F2");
    }

    public void Resolution(bool b)
    {
        if (Screen.resolutions == null || Screen.resolutions.Length == 0)
            return;

        CurrentRS = b
            ? (CurrentRS + 1) % Screen.resolutions.Length
            : (CurrentRS != 0 ? (CurrentRS - 1) % Screen.resolutions.Length : Screen.resolutions.Length - 1);

        UpdateResolutionText();
#if UNITY_EDITOR
        Debug.Log("Resolution Settings just work on build.");
#endif
    }

    public void Volumen(float v)
    {
        _volumen = Mathf.Clamp01(v);
        AudioListener.volume = _volumen;
        if (VolumenText != null) VolumenText.text = Mathf.RoundToInt(_volumen * 100f) + "%";
    }

    public void SetSFXVolume(float volume)
    {
        _sfxVolume = Mathf.Clamp01(volume);
        if (audioMixer != null) audioMixer.SetFloat("SFXVolume", LinearToDb(_sfxVolume));
        if (SFXVolumeText != null) SFXVolumeText.text = Mathf.RoundToInt(_sfxVolume * 100f) + "%";
    }

    public void SetMusicVolume(float volume)
    {
        _musicVolume = Mathf.Clamp01(volume);
        if (audioMixer != null) audioMixer.SetFloat("MusicVolume", LinearToDb(_musicVolume));
        if (MusicVolumeText != null) MusicVolumeText.text = Mathf.RoundToInt(_musicVolume * 100f) + "%";
    }

    public void ShadowProjectionType(bool b)
    {
        shadowProjection = b;

        if (b)
        {
            QualitySettings.shadowProjection = ShadowProjection.StableFit;
            ShadowProjectionText.text = ShadowProjection.StableFit.ToString().ToUpper();
        }
        else
        {
            QualitySettings.shadowProjection = ShadowProjection.CloseFit;
            ShadowProjectionText.text = ShadowProjection.CloseFit.ToString().ToUpper();
        }
    }

    public void ApplyResolution()
    {
#if UNITY_EDITOR
        Debug.Log("Resolution Settings just work on build.");
        return;
#else
        if (Screen.resolutions == null || Screen.resolutions.Length == 0)
            return;

        int safeIndex = Mathf.Clamp(CurrentRS, 0, Screen.resolutions.Length - 1);
        bool apply = AutoApplyResolution ? useFullScreen : false;
        Screen.SetResolution(Screen.resolutions[safeIndex].width, Screen.resolutions[safeIndex].height, apply);
#endif
    }

    void LoadAndApply()
    {
        if (bl_Input.Instance != null)
        {
            bl_Input.Instance.InitInput();
        }

        LoadOptionsToUI();

        SetBrightness(_brightness);
        ShadowDistance(cacheShadowDistance);
        Volumen(_volumen);
        ShadowProjectionType(shadowProjection);
        SetShadowEnable(_shadowEnable);
        SetRealTimeReflection(_realtimeReflection);
        SetLodBias(_lodBias);
        SetHUDScale(_hudScale);
        ApplyResolution();

        QualitySettings.SetQualityLevel(CurrentQuality);
        QualitySettings.shadowCascades = ShadowCascadeOptions[CurrentSC];
        QualitySettings.globalTextureMipmapLimit = CurrentTL;

        switch (CurrentAS)
        {
            case 0:
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
                break;
            case 1:
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
                break;
            case 2:
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
                break;
        }

        switch (CurrentAA)
        {
            case 0:
                QualitySettings.antiAliasing = 0;
                break;
            case 1:
                QualitySettings.antiAliasing = 2;
                break;
            case 2:
                QualitySettings.antiAliasing = 4;
                break;
            case 3:
                QualitySettings.antiAliasing = 8;
                break;
        }

        switch (CurrentVSC)
        {
            case 0:
                QualitySettings.vSyncCount = 0;
                break;
            case 1:
                QualitySettings.vSyncCount = 1;
                break;
            case 2:
                QualitySettings.vSyncCount = 2;
                break;
        }

        switch (CurrentBW)
        {
            case 0:
                QualitySettings.skinWeights = SkinWeights.OneBone;
                break;
            case 1:
                QualitySettings.skinWeights = SkinWeights.TwoBones;
                break;
            case 2:
                QualitySettings.skinWeights = SkinWeights.FourBones;
                break;
        }

#if !UNITY_EDITOR
        int safeIndex = Mathf.Clamp(CurrentRS, 0, Screen.resolutions.Length - 1);
        bool apply = AutoApplyResolution ? useFullScreen : false;
        Screen.SetResolution(Screen.resolutions[safeIndex].width, Screen.resolutions[safeIndex].height, apply);
#endif
    }

    private void LoadOptionsToUI()
    {
        CurrentAA = PlayerPrefs.GetInt(AllOptionsKeyPro.AntiAliasing, DefaultAntiAliasing);
        CurrentAS = PlayerPrefs.GetInt(AllOptionsKeyPro.AnisoTropic, DefaultAnisoTropic);
        CurrentBW = PlayerPrefs.GetInt(AllOptionsKeyPro.BlendWeight, DefaultBlendWeight);
        CurrentQuality = PlayerPrefs.GetInt(AllOptionsKeyPro.Quality, DefaultQuality);
        CurrentRS = PlayerPrefs.GetInt(AllOptionsKeyPro.Resolution, DefaultResolution);
        CurrentVSC = PlayerPrefs.GetInt(AllOptionsKeyPro.VsyncCount, DefaultVSync);
        CurrentTL = PlayerPrefs.GetInt(AllOptionsKeyPro.TextureLimit, 0);
        CurrentSC = PlayerPrefs.GetInt(AllOptionsKeyPro.ShadowCascade, 0);
        _showFPS = PlayerPrefs.GetInt(AllOptionsKeyPro.ShowFPS, 0) == 1;
        _sfxVolume = PlayerPrefs.GetFloat(AllOptionsKeyPro.SFXVolume, 1f);
        _musicVolume = PlayerPrefs.GetFloat(AllOptionsKeyPro.MusicVolume, 1f);
        _volumen = PlayerPrefs.GetFloat(AllOptionsKeyPro.Volumen, 1f);
        cacheShadowDistance = PlayerPrefs.GetFloat(AllOptionsKeyPro.ShadowDistance, DefaultShadowDistance);
        shadowProjection = PlayerPrefs.GetInt(AllOptionsKeyPro.ShadownProjection, 0) == 1;
        _isPauseSound = PlayerPrefs.GetInt(AllOptionsKeyPro.PauseAudio, 0) == 1;
        useFullScreen = PlayerPrefs.GetInt(AllOptionsKeyPro.ResolutionMode, 0) == 1;
        _shadowEnable = AllOptionsKeyPro.IntToBool(PlayerPrefs.GetInt(AllOptionsKeyPro.ShadowEnable));
        _brightness = PlayerPrefs.GetFloat(AllOptionsKeyPro.Brightness, DefaultBrightness);
        _realtimeReflection = AllOptionsKeyPro.IntToBool(PlayerPrefs.GetInt(AllOptionsKeyPro.RealtimeReflection, 1));
        _lodBias = PlayerPrefs.GetFloat(AllOptionsKeyPro.LodBias, DefaultLoadBias);
        _hudScale = PlayerPrefs.GetFloat(AllOptionsKeyPro.HUDScale, _hudScale);

        CurrentQuality = Mathf.Clamp(CurrentQuality, 0, QualitySettings.names.Length - 1);
        CurrentAA = Mathf.Clamp(CurrentAA, 0, AntiAliasingNames.Length - 1);
        CurrentAS = Mathf.Clamp(CurrentAS, 0, 2);
        CurrentVSC = Mathf.Clamp(CurrentVSC, 0, VSyncNames.Length - 1);
        CurrentBW = Mathf.Clamp(CurrentBW, 0, 2);
        CurrentTL = Mathf.Clamp(CurrentTL, 0, TextureQualityNames.Length - 1);
        CurrentSC = Mathf.Clamp(CurrentSC, 0, ShadowCascadeNames.Length - 1);

        if (QualityText != null) QualityText.text = QualitySettings.names[CurrentQuality].ToUpper();
        if (AnisotropicText != null) AnisotropicText.text = ((AnisotropicFiltering)CurrentAS).ToString().ToUpper();
        if (AntiAliasingText != null) AntiAliasingText.text = AntiAliasingNames[CurrentAA].ToUpper();
        if (vSyncText != null) vSyncText.text = VSyncNames[CurrentVSC].ToUpper();
        if (FullScreenOnText != null) FullScreenOnText.text = useFullScreen ? "ON" : "OFF";
        if (TextureLimitText != null) TextureLimitText.text = TextureQualityNames[CurrentTL];
        if (ShadowCascadeText != null) ShadowCascadeText.text = ShadowCascadeNames[CurrentSC].ToUpper();
        if (ShowFPSText != null) ShowFPSText.text = _showFPS ? "ON" : "OFF";
        if (ShadowDistanceText != null) ShadowDistanceText.text = string.Format("{0}m", cacheShadowDistance.ToString("F0"));
        if (BrightnessText != null) BrightnessText.text = string.Format("{0}%", (_brightness * 100).ToString("F0"));
        if (ShadowProjectionText != null) ShadowProjectionText.text = shadowProjection ? "STABLEFIT" : "CLOSEFIT";
        if (ShadowEnebleText != null) ShadowEnebleText.text = _shadowEnable ? "ENABLE" : "DISABLE";
        if (PauseText != null) PauseText.text = _isPauseSound ? "ON" : "OFF";
        if (VolumenText != null) VolumenText.text = (_volumen * 100).ToString("00") + "%";
        if (RealtimeReflectionText != null) RealtimeReflectionText.text = _realtimeReflection ? "ENABLE" : "DISABLE";
        if (LoadBiasText != null) LoadBiasText.text = _lodBias.ToString("F2");
        if (HudScaleText != null) HudScaleText.text = _hudScale.ToString("F2");

        if (VolumenSlider != null) VolumenSlider.value = _volumen;
        if (SFXSlider != null) SFXSlider.value = _sfxVolume;
        if (MusicSlider != null) MusicSlider.value = _musicVolume;




        switch (CurrentBW)
        {
            case 0:
                blendWeightsText.text = SkinWeights.OneBone.ToString().ToUpper();
                break;
            case 1:
                blendWeightsText.text = SkinWeights.TwoBones.ToString().ToUpper();
                break;
            case 2:
                blendWeightsText.text = SkinWeights.FourBones.ToString().ToUpper();
                break;
        }

        UpdateResolutionText();

        if (BrightnessSlider != null) BrightnessSlider.value = _brightness;
        if (ShadowDistanceSlider != null) ShadowDistanceSlider.value = cacheShadowDistance;
        if (VolumenSlider != null) VolumenSlider.value = _volumen;
        if (LoadBiasSlider != null) LoadBiasSlider.value = _lodBias;
        if (HUDScaleFactor != null) HUDScaleFactor.value = _hudScale;

        if (FPSObject != null)
        {
            foreach (GameObject g in FPSObject)
            {
                g.SetActive(_showFPS);
            }
        }
    }

    private void UpdateResolutionText()
    {
        if (ResolutionText == null)
            return;

        if (Screen.resolutions == null || Screen.resolutions.Length == 0)
        {
            ResolutionText.text = "NO RESOLUTION";
            return;
        }

        int safeIndex = Mathf.Clamp(CurrentRS, 0, Screen.resolutions.Length - 1);
        ResolutionText.text = Screen.resolutions[safeIndex].width + " X " + Screen.resolutions[safeIndex].height;
    }

    private float LinearToDb(float v)
    {
        if (v <= 0.0001f) return -80f;
        return Mathf.Log10(v) * 20f;
    }

    IEnumerator WaitForSwichet(int _id)
    {
        yield return StartCoroutine(WaitForRealSeconds(0.25f));

        for (int i = 0; i < Panels.Length; i++)
        {
            Panels[i].SetActive(false);
        }

        Panels[_id].SetActive(true);

        if (TitlePanelText != null)
        {
            TitlePanelText.text = Panels[_id].name.ToUpper();
        }
    }

    public static IEnumerator WaitForRealSeconds(float time)
    {
        float start = Time.realtimeSinceStartup;

        while (Time.realtimeSinceStartup < start + time)
        {
            yield return null;
        }
    }

    

    public void SaveOptions()
    {
        PlayerPrefs.SetInt(AllOptionsKeyPro.AnisoTropic, CurrentAS);
        PlayerPrefs.SetInt(AllOptionsKeyPro.AntiAliasing, CurrentAA);
        PlayerPrefs.SetInt(AllOptionsKeyPro.BlendWeight, CurrentBW);
        PlayerPrefs.SetInt(AllOptionsKeyPro.Quality, CurrentQuality);
        PlayerPrefs.SetInt(AllOptionsKeyPro.Resolution, CurrentRS);
        PlayerPrefs.SetInt(AllOptionsKeyPro.VsyncCount, CurrentVSC);
        PlayerPrefs.SetInt(AllOptionsKeyPro.TextureLimit, CurrentTL);
        PlayerPrefs.SetInt(AllOptionsKeyPro.ShadowCascade, CurrentSC);
        PlayerPrefs.SetFloat(AllOptionsKeyPro.Volumen, _volumen);
        PlayerPrefs.SetFloat(AllOptionsKeyPro.SFXVolume, _sfxVolume);
        PlayerPrefs.SetFloat(AllOptionsKeyPro.MusicVolume, _musicVolume);
        PlayerPrefs.SetFloat(AllOptionsKeyPro.ShadowDistance, cacheShadowDistance);
        PlayerPrefs.SetInt(AllOptionsKeyPro.ShadownProjection, shadowProjection ? 1 : 0);
        PlayerPrefs.SetInt(AllOptionsKeyPro.ShowFPS, _showFPS ? 1 : 0);
        PlayerPrefs.SetInt(AllOptionsKeyPro.PauseAudio, _isPauseSound ? 1 : 0);
        PlayerPrefs.SetInt(AllOptionsKeyPro.ResolutionMode, useFullScreen ? 1 : 0);
        PlayerPrefs.SetInt(AllOptionsKeyPro.ShadowEnable, AllOptionsKeyPro.BoolToInt(_shadowEnable));
        PlayerPrefs.SetFloat(AllOptionsKeyPro.Brightness, _brightness);
        PlayerPrefs.SetInt(AllOptionsKeyPro.RealtimeReflection, AllOptionsKeyPro.BoolToInt(_realtimeReflection));
        PlayerPrefs.SetFloat(AllOptionsKeyPro.LodBias, _lodBias);
        PlayerPrefs.SetFloat(AllOptionsKeyPro.HUDScale, _hudScale);
        PlayerPrefs.Save();

        ApplyResolution();
    }
}