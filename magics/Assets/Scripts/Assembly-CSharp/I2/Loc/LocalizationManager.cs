using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C4D RID: 3149
	public static class LocalizationManager
	{
		// Token: 0x06006EE3 RID: 28387 RVA: 0x000237ED File Offset: 0x000219ED
		public static void InitializeIfNeeded()
		{
		}

		// Token: 0x06006EE4 RID: 28388 RVA: 0x000237EF File Offset: 0x000219EF
		public static string GetVersion()
		{
			return null;
		}

		// Token: 0x06006EE5 RID: 28389 RVA: 0x000237F2 File Offset: 0x000219F2
		public static int GetRequiredWebServiceVersion()
		{
			return 0;
		}

		// Token: 0x06006EE6 RID: 28390 RVA: 0x000237F5 File Offset: 0x000219F5
		public static string GetWebServiceURL(LanguageSourceData source = null)
		{
			return null;
		}

		// Token: 0x1700149C RID: 5276
		// (get) Token: 0x06006EE7 RID: 28391 RVA: 0x000237F8 File Offset: 0x000219F8
		// (set) Token: 0x06006EE8 RID: 28392 RVA: 0x000237FB File Offset: 0x000219FB
		public static string CurrentLanguage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700149D RID: 5277
		// (get) Token: 0x06006EE9 RID: 28393 RVA: 0x000237FD File Offset: 0x000219FD
		// (set) Token: 0x06006EEA RID: 28394 RVA: 0x00023800 File Offset: 0x00021A00
		public static string CurrentLanguageCode
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700149E RID: 5278
		// (get) Token: 0x06006EEB RID: 28395 RVA: 0x00023802 File Offset: 0x00021A02
		// (set) Token: 0x06006EEC RID: 28396 RVA: 0x00023805 File Offset: 0x00021A05
		public static string CurrentRegion
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x06006EED RID: 28397 RVA: 0x00023807 File Offset: 0x00021A07
		// (set) Token: 0x06006EEE RID: 28398 RVA: 0x0002380A File Offset: 0x00021A0A
		public static string CurrentRegionCode
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170014A0 RID: 5280
		// (get) Token: 0x06006EEF RID: 28399 RVA: 0x0002380C File Offset: 0x00021A0C
		public static CultureInfo CurrentCulture
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06006EF0 RID: 28400 RVA: 0x0002380F File Offset: 0x00021A0F
		public static void SetLanguageAndCode(string LanguageName, string LanguageCode, bool RememberLanguage = true, bool Force = false)
		{
		}

		// Token: 0x06006EF1 RID: 28401 RVA: 0x00023811 File Offset: 0x00021A11
		private static CultureInfo CreateCultureForCode(string code)
		{
			return null;
		}

		// Token: 0x06006EF2 RID: 28402 RVA: 0x00023814 File Offset: 0x00021A14
		public static void EnableChangingCultureInfo(bool bEnable)
		{
		}

		// Token: 0x06006EF3 RID: 28403 RVA: 0x00023816 File Offset: 0x00021A16
		private static void SetCurrentCultureInfo()
		{
		}

		// Token: 0x06006EF4 RID: 28404 RVA: 0x00023818 File Offset: 0x00021A18
		private static void SelectStartupLanguage()
		{
		}

		// Token: 0x06006EF5 RID: 28405 RVA: 0x0002381A File Offset: 0x00021A1A
		public static bool HasLanguage(string Language, bool AllowDiscartingRegion = true, bool Initialize = true, bool SkipDisabled = true)
		{
			return false;
		}

		// Token: 0x06006EF6 RID: 28406 RVA: 0x0002381D File Offset: 0x00021A1D
		public static string GetSupportedLanguage(string Language, bool ignoreDisabled = false)
		{
			return null;
		}

		// Token: 0x06006EF7 RID: 28407 RVA: 0x00023820 File Offset: 0x00021A20
		public static string GetLanguageCode(string Language)
		{
			return null;
		}

		// Token: 0x06006EF8 RID: 28408 RVA: 0x00023823 File Offset: 0x00021A23
		public static string GetLanguageFromCode(string Code, bool exactMatch = true)
		{
			return null;
		}

		// Token: 0x06006EF9 RID: 28409 RVA: 0x00023826 File Offset: 0x00021A26
		public static List<string> GetAllLanguages(bool SkipDisabled = true)
		{
			return null;
		}

		// Token: 0x06006EFA RID: 28410 RVA: 0x00023829 File Offset: 0x00021A29
		public static List<string> GetAllLanguagesCode(bool allowRegions = true, bool SkipDisabled = true)
		{
			return null;
		}

		// Token: 0x06006EFB RID: 28411 RVA: 0x0002382C File Offset: 0x00021A2C
		public static bool IsLanguageEnabled(string Language)
		{
			return false;
		}

		// Token: 0x06006EFC RID: 28412 RVA: 0x0002382F File Offset: 0x00021A2F
		private static void LoadCurrentLanguage()
		{
		}

		// Token: 0x06006EFD RID: 28413 RVA: 0x00023831 File Offset: 0x00021A31
		public static void PreviewLanguage(string NewLanguage)
		{
		}

		// Token: 0x06006EFE RID: 28414 RVA: 0x00023833 File Offset: 0x00021A33
		public static void AutoLoadGlobalParamManagers()
		{
		}

		// Token: 0x06006EFF RID: 28415 RVA: 0x00023835 File Offset: 0x00021A35
		public static void ApplyLocalizationParams(ref string translation, bool allowLocalizedParameters = true)
		{
		}

		// Token: 0x06006F00 RID: 28416 RVA: 0x00023837 File Offset: 0x00021A37
		public static void ApplyLocalizationParams(ref string translation, GameObject root, bool allowLocalizedParameters = true)
		{
		}

		// Token: 0x06006F01 RID: 28417 RVA: 0x00023839 File Offset: 0x00021A39
		public static void ApplyLocalizationParams(ref string translation, Dictionary<string, object> parameters, bool allowLocalizedParameters = true)
		{
		}

		// Token: 0x06006F02 RID: 28418 RVA: 0x0002383B File Offset: 0x00021A3B
		public static void ApplyLocalizationParams(ref string translation, LocalizationManager._GetParam getParam, bool allowLocalizedParameters = true)
		{
		}

		// Token: 0x06006F03 RID: 28419 RVA: 0x0002383D File Offset: 0x00021A3D
		internal static string GetLocalizationParam(string ParamName, GameObject root)
		{
			return null;
		}

		// Token: 0x06006F04 RID: 28420 RVA: 0x00023840 File Offset: 0x00021A40
		private static string GetPluralType(MatchCollection matches, string langCode, LocalizationManager._GetParam getParam)
		{
			return null;
		}

		// Token: 0x06006F05 RID: 28421 RVA: 0x00023843 File Offset: 0x00021A43
		public static string ApplyRTLfix(string line)
		{
			return null;
		}

		// Token: 0x06006F06 RID: 28422 RVA: 0x00023846 File Offset: 0x00021A46
		public static string ApplyRTLfix(string line, int maxCharacters, bool ignoreNumbers)
		{
			return null;
		}

		// Token: 0x06006F07 RID: 28423 RVA: 0x00023849 File Offset: 0x00021A49
		public static string FixRTL_IfNeeded(string text, int maxCharacters = 0, bool ignoreNumber = false)
		{
			return null;
		}

		// Token: 0x06006F08 RID: 28424 RVA: 0x0002384C File Offset: 0x00021A4C
		public static bool IsRTL(string Code)
		{
			return false;
		}

		// Token: 0x06006F09 RID: 28425 RVA: 0x0002384F File Offset: 0x00021A4F
		public static bool UpdateSources()
		{
			return false;
		}

		// Token: 0x06006F0A RID: 28426 RVA: 0x00023852 File Offset: 0x00021A52
		private static void UnregisterDeletededSources()
		{
		}

		// Token: 0x06006F0B RID: 28427 RVA: 0x00023854 File Offset: 0x00021A54
		private static void RegisterSceneSources()
		{
		}

		// Token: 0x06006F0C RID: 28428 RVA: 0x00023856 File Offset: 0x00021A56
		private static void RegisterSourceInResources()
		{
		}

		// Token: 0x06006F0D RID: 28429 RVA: 0x00023858 File Offset: 0x00021A58
		private static bool AllowSyncFromGoogle(LanguageSourceData Source)
		{
			return false;
		}

		// Token: 0x06006F0E RID: 28430 RVA: 0x0002385B File Offset: 0x00021A5B
		internal static void AddSource(LanguageSourceData Source)
		{
		}

		// Token: 0x06006F0F RID: 28431 RVA: 0x0002385D File Offset: 0x00021A5D
		private static IEnumerator Delayed_Import_Google(LanguageSourceData source, float delay, bool justCheck)
		{
			return null;
		}

		// Token: 0x06006F10 RID: 28432 RVA: 0x00023860 File Offset: 0x00021A60
		internal static void RemoveSource(LanguageSourceData Source)
		{
		}

		// Token: 0x06006F11 RID: 28433 RVA: 0x00023862 File Offset: 0x00021A62
		public static bool IsGlobalSource(string SourceName)
		{
			return false;
		}

		// Token: 0x06006F12 RID: 28434 RVA: 0x00023865 File Offset: 0x00021A65
		public static LanguageSourceData GetSourceContaining(string term, bool fallbackToFirst = true)
		{
			return null;
		}

		// Token: 0x06006F13 RID: 28435 RVA: 0x00023868 File Offset: 0x00021A68
		public static UnityEngine.Object FindAsset(string value)
		{
			return null;
		}

		// Token: 0x06006F14 RID: 28436 RVA: 0x0002386B File Offset: 0x00021A6B
		public static void ApplyDownloadedDataFromGoogle()
		{
		}

		// Token: 0x06006F15 RID: 28437 RVA: 0x0002386D File Offset: 0x00021A6D
		public static string GetCurrentDeviceLanguage(bool force = false)
		{
			return null;
		}

		// Token: 0x06006F16 RID: 28438 RVA: 0x00023870 File Offset: 0x00021A70
		private static void DetectDeviceLanguage()
		{
		}

		// Token: 0x06006F17 RID: 28439 RVA: 0x00023872 File Offset: 0x00021A72
		public static void RegisterTarget(ILocalizeTargetDescriptor desc)
		{
		}

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x06006F18 RID: 28440 RVA: 0x00023874 File Offset: 0x00021A74
		// (remove) Token: 0x06006F19 RID: 28441 RVA: 0x00023876 File Offset: 0x00021A76
		public static event LocalizationManager.OnLocalizeCallback OnLocalizeEvent
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06006F1A RID: 28442 RVA: 0x00023878 File Offset: 0x00021A78
		public static string GetTranslation(string Term, bool FixForRTL = true, int maxLineLengthForRTL = 0, bool ignoreRTLnumbers = true, bool applyParameters = false, GameObject localParametersRoot = null, string overrideLanguage = null, bool allowLocalizedParameters = true)
		{
			return null;
		}

		// Token: 0x06006F1B RID: 28443 RVA: 0x0002387B File Offset: 0x00021A7B
		public static string GetTermTranslation(string Term, bool FixForRTL = true, int maxLineLengthForRTL = 0, bool ignoreRTLnumbers = true, bool applyParameters = false, GameObject localParametersRoot = null, string overrideLanguage = null, bool allowLocalizedParameters = true)
		{
			return null;
		}

		// Token: 0x06006F1C RID: 28444 RVA: 0x0002387E File Offset: 0x00021A7E
		public static bool TryGetTranslation(string Term, out string Translation, bool FixForRTL = true, int maxLineLengthForRTL = 0, bool ignoreRTLnumbers = true, bool applyParameters = false, GameObject localParametersRoot = null, string overrideLanguage = null, bool allowLocalizedParameters = true)
		{
			Translation = null;
			return false;
		}

		// Token: 0x06006F1D RID: 28445 RVA: 0x0002AEAC File Offset: 0x000290AC
		public static T GetTranslatedObject<T>(string AssetName, Localize optionalLocComp = null) where T : UnityEngine.Object
		{
			return default(T);
		}

		// Token: 0x06006F1E RID: 28446 RVA: 0x0002AEC4 File Offset: 0x000290C4
		public static T GetTranslatedObjectByTermName<T>(string Term, Localize optionalLocComp = null) where T : UnityEngine.Object
		{
			return default(T);
		}

		// Token: 0x06006F1F RID: 28447 RVA: 0x00023884 File Offset: 0x00021A84
		public static string GetAppName(string languageCode)
		{
			return null;
		}

		// Token: 0x06006F20 RID: 28448 RVA: 0x00023887 File Offset: 0x00021A87
		public static void LocalizeAll(bool Force = false)
		{
		}

		// Token: 0x06006F21 RID: 28449 RVA: 0x00023889 File Offset: 0x00021A89
		private static IEnumerator Coroutine_LocalizeAll()
		{
			return null;
		}

		// Token: 0x06006F22 RID: 28450 RVA: 0x0002388C File Offset: 0x00021A8C
		private static void DoLocalizeAll(bool Force = false)
		{
		}

		// Token: 0x06006F23 RID: 28451 RVA: 0x0002388E File Offset: 0x00021A8E
		public static List<string> GetCategories()
		{
			return null;
		}

		// Token: 0x06006F24 RID: 28452 RVA: 0x00023891 File Offset: 0x00021A91
		public static List<string> GetTermsList(string Category = null)
		{
			return null;
		}

		// Token: 0x06006F25 RID: 28453 RVA: 0x00023894 File Offset: 0x00021A94
		public static TermData GetTermData(string term)
		{
			return null;
		}

		// Token: 0x06006F26 RID: 28454 RVA: 0x00023897 File Offset: 0x00021A97
		public static TermData GetTermData(string term, out LanguageSourceData source)
		{
			source = null;
			return null;
		}

		// Token: 0x04003F60 RID: 16224
		private static string mCurrentLanguage;

		// Token: 0x04003F61 RID: 16225
		private static string mLanguageCode;

		// Token: 0x04003F62 RID: 16226
		private static CultureInfo mCurrentCulture;

		// Token: 0x04003F63 RID: 16227
		private static bool mChangeCultureInfo;

		// Token: 0x04003F64 RID: 16228
		public static bool IsRight2Left;

		// Token: 0x04003F65 RID: 16229
		public static bool HasJoinedWords;

		// Token: 0x04003F66 RID: 16230
		public static List<ILocalizationParamsManager> ParamManagers;

		// Token: 0x04003F67 RID: 16231
		public static LocalizationManager.FnCustomApplyLocalizationParams CustomApplyLocalizationParams;

		// Token: 0x04003F68 RID: 16232
		private static string[] LanguagesRTL;

		// Token: 0x04003F69 RID: 16233
		public static List<LanguageSourceData> Sources;

		// Token: 0x04003F6A RID: 16234
		public static string[] GlobalSources;

		// Token: 0x04003F6B RID: 16235
		public static Func<LanguageSourceData, bool> Callback_AllowSyncFromGoogle;

		// Token: 0x04003F6C RID: 16236
		private static string mCurrentDeviceLanguage;

		// Token: 0x04003F6D RID: 16237
		public static List<ILocalizeTargetDescriptor> mLocalizeTargets;

		// Token: 0x04003F6F RID: 16239
		private static bool mLocalizeIsScheduled;

		// Token: 0x04003F70 RID: 16240
		private static bool mLocalizeIsScheduledWithForcedValue;

		// Token: 0x04003F71 RID: 16241
		public static bool HighlightLocalizedTargets;

		// Token: 0x0200126A RID: 4714
		// (Invoke) Token: 0x06008651 RID: 34385
		public delegate bool FnCustomApplyLocalizationParams(ref string translation, LocalizationManager._GetParam getParam, bool allowLocalizedParameters);

		// Token: 0x0200126B RID: 4715
		// (Invoke) Token: 0x06008655 RID: 34389
		public delegate object _GetParam(string param);

		// Token: 0x0200126C RID: 4716
		// (Invoke) Token: 0x06008659 RID: 34393
		public delegate void OnLocalizeCallback();
	}
}
