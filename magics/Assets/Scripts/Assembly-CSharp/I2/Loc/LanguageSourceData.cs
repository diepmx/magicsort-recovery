using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace I2.Loc
{
	// Token: 0x02000C48 RID: 3144
	[ExecuteInEditMode]
	[Serializable]
	public class LanguageSourceData
	{
		// Token: 0x17001499 RID: 5273
		// (get) Token: 0x06006E68 RID: 28264 RVA: 0x0002367E File Offset: 0x0002187E
		public UnityEngine.Object ownerObject
		{
			get
			{
				return null;
			}
		}

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x06006E69 RID: 28265 RVA: 0x00023681 File Offset: 0x00021881
		// (remove) Token: 0x06006E6A RID: 28266 RVA: 0x00023683 File Offset: 0x00021883
		public event LanguageSource.fnOnSourceUpdated Event_OnSourceUpdateFromGoogle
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

		// Token: 0x06006E6B RID: 28267 RVA: 0x00023685 File Offset: 0x00021885
		public void Awake()
		{
		}

		// Token: 0x06006E6C RID: 28268 RVA: 0x00023687 File Offset: 0x00021887
		public void OnDestroy()
		{
		}

		// Token: 0x06006E6D RID: 28269 RVA: 0x00023689 File Offset: 0x00021889
		public bool IsEqualTo(LanguageSourceData Source)
		{
			return false;
		}

		// Token: 0x06006E6E RID: 28270 RVA: 0x0002368C File Offset: 0x0002188C
		internal bool ManagerHasASimilarSource()
		{
			return false;
		}

		// Token: 0x06006E6F RID: 28271 RVA: 0x0002368F File Offset: 0x0002188F
		public void ClearAllData()
		{
		}

		// Token: 0x06006E70 RID: 28272 RVA: 0x00023691 File Offset: 0x00021891
		public bool IsGlobalSource()
		{
			return false;
		}

		// Token: 0x06006E71 RID: 28273 RVA: 0x00023694 File Offset: 0x00021894
		public void Editor_SetDirty()
		{
		}

		// Token: 0x06006E72 RID: 28274 RVA: 0x00023696 File Offset: 0x00021896
		public void UpdateAssetDictionary()
		{
		}

		// Token: 0x06006E73 RID: 28275 RVA: 0x00023698 File Offset: 0x00021898
		public UnityEngine.Object FindAsset(string Name)
		{
			return null;
		}

		// Token: 0x06006E74 RID: 28276 RVA: 0x0002369B File Offset: 0x0002189B
		public bool HasAsset(UnityEngine.Object Obj)
		{
			return false;
		}

		// Token: 0x06006E75 RID: 28277 RVA: 0x0002369E File Offset: 0x0002189E
		public void AddAsset(UnityEngine.Object Obj)
		{
		}

		// Token: 0x06006E76 RID: 28278 RVA: 0x000236A0 File Offset: 0x000218A0
		private string Export_Language_to_Cache(int langIndex, bool fillTermWithFallback)
		{
			return null;
		}

		// Token: 0x06006E77 RID: 28279 RVA: 0x000236A3 File Offset: 0x000218A3
		public string Export_I2CSV(string Category, char Separator = ',', bool specializationsAsRows = true, bool sortRows = true)
		{
			return null;
		}

		// Token: 0x06006E78 RID: 28280 RVA: 0x000236A6 File Offset: 0x000218A6
		private static void AppendI2Term(StringBuilder Builder, int nLanguages, string Term, TermData termData, char Separator, string forceSpecialization)
		{
		}

		// Token: 0x06006E79 RID: 28281 RVA: 0x000236A8 File Offset: 0x000218A8
		private static void AppendI2Text(StringBuilder Builder, string text)
		{
		}

		// Token: 0x06006E7A RID: 28282 RVA: 0x000236AA File Offset: 0x000218AA
		public string Export_CSV(string Category, char Separator = ',', bool specializationsAsRows = true, bool sortRows = true)
		{
			return null;
		}

		// Token: 0x06006E7B RID: 28283 RVA: 0x000236AD File Offset: 0x000218AD
		private static void AppendTerm(StringBuilder Builder, int nLanguages, string Term, TermData termData, string specialization, char Separator)
		{
		}

		// Token: 0x06006E7C RID: 28284 RVA: 0x000236AF File Offset: 0x000218AF
		private static void AppendString(StringBuilder Builder, string Text, char Separator)
		{
		}

		// Token: 0x06006E7D RID: 28285 RVA: 0x000236B1 File Offset: 0x000218B1
		private static void AppendTranslation(StringBuilder Builder, string Text, char Separator, string tags)
		{
		}

		// Token: 0x06006E7E RID: 28286 RVA: 0x000236B3 File Offset: 0x000218B3
		public UnityWebRequest Export_Google_CreateWWWcall(eSpreadsheetUpdateMode UpdateMode = eSpreadsheetUpdateMode.Replace)
		{
			return null;
		}

		// Token: 0x06006E7F RID: 28287 RVA: 0x000236B6 File Offset: 0x000218B6
		private string Export_Google_CreateData()
		{
			return null;
		}

		// Token: 0x06006E80 RID: 28288 RVA: 0x000236B9 File Offset: 0x000218B9
		public string Import_CSV(string Category, string CSVstring, eSpreadsheetUpdateMode UpdateMode = eSpreadsheetUpdateMode.Replace, char Separator = ',')
		{
			return null;
		}

		// Token: 0x06006E81 RID: 28289 RVA: 0x000236BC File Offset: 0x000218BC
		public string Import_I2CSV(string Category, string I2CSVstring, eSpreadsheetUpdateMode UpdateMode = eSpreadsheetUpdateMode.Replace)
		{
			return null;
		}

		// Token: 0x06006E82 RID: 28290 RVA: 0x000236BF File Offset: 0x000218BF
		public string Import_CSV(string Category, List<string[]> CSV, eSpreadsheetUpdateMode UpdateMode = eSpreadsheetUpdateMode.Replace)
		{
			return null;
		}

		// Token: 0x06006E83 RID: 28291 RVA: 0x000236C2 File Offset: 0x000218C2
		private bool ArrayContains(string MainText, params string[] texts)
		{
			return false;
		}

		// Token: 0x06006E84 RID: 28292 RVA: 0x0002AE34 File Offset: 0x00029034
		public static eTermType GetTermType(string type)
		{
			return eTermType.Text;
		}

		// Token: 0x06006E85 RID: 28293 RVA: 0x000236C5 File Offset: 0x000218C5
		private void Import_Language_from_Cache(int langIndex, string langData, bool useFallback, bool onlyCurrentSpecialization)
		{
		}

		// Token: 0x06006E86 RID: 28294 RVA: 0x000236C7 File Offset: 0x000218C7
		public static void FreeUnusedLanguages()
		{
		}

		// Token: 0x06006E87 RID: 28295 RVA: 0x000236C9 File Offset: 0x000218C9
		public void Import_Google_FromCache()
		{
		}

		// Token: 0x06006E88 RID: 28296 RVA: 0x000236CB File Offset: 0x000218CB
		private bool IsNewerVersion(string currentVersion, string newVersion)
		{
			return false;
		}

		// Token: 0x06006E89 RID: 28297 RVA: 0x000236CE File Offset: 0x000218CE
		public void Import_Google(bool ForceUpdate, bool justCheck)
		{
		}

		// Token: 0x06006E8A RID: 28298 RVA: 0x000236D0 File Offset: 0x000218D0
		private string GetSourcePlayerPrefName()
		{
			return null;
		}

		// Token: 0x06006E8B RID: 28299 RVA: 0x000236D3 File Offset: 0x000218D3
		private IEnumerator Import_Google_Coroutine(bool forceUpdate, bool JustCheck)
		{
			return null;
		}

		// Token: 0x06006E8C RID: 28300 RVA: 0x000236D6 File Offset: 0x000218D6
		private void ApplyDownloadedDataOnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
		}

		// Token: 0x06006E8D RID: 28301 RVA: 0x000236D8 File Offset: 0x000218D8
		public void ApplyDownloadedDataFromGoogle()
		{
		}

		// Token: 0x06006E8E RID: 28302 RVA: 0x000236DA File Offset: 0x000218DA
		public UnityWebRequest Import_Google_CreateWWWcall(bool ForceUpdate, bool justCheck)
		{
			return null;
		}

		// Token: 0x06006E8F RID: 28303 RVA: 0x000236DD File Offset: 0x000218DD
		public bool HasGoogleSpreadsheet()
		{
			return false;
		}

		// Token: 0x06006E90 RID: 28304 RVA: 0x000236E0 File Offset: 0x000218E0
		public string Import_Google_Result(string JsonString, eSpreadsheetUpdateMode UpdateMode, bool saveInPlayerPrefs = false)
		{
			return null;
		}

		// Token: 0x06006E91 RID: 28305 RVA: 0x000236E3 File Offset: 0x000218E3
		public int GetLanguageIndex(string language, bool AllowDiscartingRegion = true, bool SkipDisabled = true)
		{
			return 0;
		}

		// Token: 0x06006E92 RID: 28306 RVA: 0x000236E6 File Offset: 0x000218E6
		public LanguageData GetLanguageData(string language, bool AllowDiscartingRegion = true)
		{
			return null;
		}

		// Token: 0x06006E93 RID: 28307 RVA: 0x000236E9 File Offset: 0x000218E9
		public bool IsCurrentLanguage(int languageIndex)
		{
			return false;
		}

		// Token: 0x06006E94 RID: 28308 RVA: 0x000236EC File Offset: 0x000218EC
		public int GetLanguageIndexFromCode(string Code, bool exactMatch = true, bool ignoreDisabled = false)
		{
			return 0;
		}

		// Token: 0x06006E95 RID: 28309 RVA: 0x000236EF File Offset: 0x000218EF
		public static int GetCommonWordInLanguageNames(string Language1, string Language2)
		{
			return 0;
		}

		// Token: 0x06006E96 RID: 28310 RVA: 0x000236F2 File Offset: 0x000218F2
		public static bool AreTheSameLanguage(string Language1, string Language2)
		{
			return false;
		}

		// Token: 0x06006E97 RID: 28311 RVA: 0x000236F5 File Offset: 0x000218F5
		public static string GetLanguageWithoutRegion(string Language)
		{
			return null;
		}

		// Token: 0x06006E98 RID: 28312 RVA: 0x000236F8 File Offset: 0x000218F8
		public void AddLanguage(string LanguageName)
		{
		}

		// Token: 0x06006E99 RID: 28313 RVA: 0x000236FA File Offset: 0x000218FA
		public void AddLanguage(string LanguageName, string LanguageCode)
		{
		}

		// Token: 0x06006E9A RID: 28314 RVA: 0x000236FC File Offset: 0x000218FC
		public void RemoveLanguage(string LanguageName)
		{
		}

		// Token: 0x06006E9B RID: 28315 RVA: 0x000236FE File Offset: 0x000218FE
		public List<string> GetLanguages(bool skipDisabled = true)
		{
			return null;
		}

		// Token: 0x06006E9C RID: 28316 RVA: 0x00023701 File Offset: 0x00021901
		public List<string> GetLanguagesCode(bool allowRegions = true, bool skipDisabled = true)
		{
			return null;
		}

		// Token: 0x06006E9D RID: 28317 RVA: 0x00023704 File Offset: 0x00021904
		public bool IsLanguageEnabled(string Language)
		{
			return false;
		}

		// Token: 0x06006E9E RID: 28318 RVA: 0x00023707 File Offset: 0x00021907
		public void EnableLanguage(string Language, bool bEnabled)
		{
		}

		// Token: 0x06006E9F RID: 28319 RVA: 0x00023709 File Offset: 0x00021909
		public bool AllowUnloadingLanguages()
		{
			return false;
		}

		// Token: 0x06006EA0 RID: 28320 RVA: 0x0002370C File Offset: 0x0002190C
		private string GetSavedLanguageFileName(int languageIndex)
		{
			return null;
		}

		// Token: 0x06006EA1 RID: 28321 RVA: 0x0002370F File Offset: 0x0002190F
		public void LoadLanguage(int languageIndex, bool UnloadOtherLanguages, bool useFallback, bool onlyCurrentSpecialization, bool forceLoad)
		{
		}

		// Token: 0x06006EA2 RID: 28322 RVA: 0x00023711 File Offset: 0x00021911
		public void LoadAllLanguages(bool forceLoad = false)
		{
		}

		// Token: 0x06006EA3 RID: 28323 RVA: 0x00023713 File Offset: 0x00021913
		public void UnloadLanguage(int languageIndex)
		{
		}

		// Token: 0x06006EA4 RID: 28324 RVA: 0x00023715 File Offset: 0x00021915
		public void SaveLanguages(bool unloadAll, PersistentStorage.eFileType fileLocation = PersistentStorage.eFileType.Temporal)
		{
		}

		// Token: 0x06006EA5 RID: 28325 RVA: 0x00023717 File Offset: 0x00021917
		public bool HasUnloadedLanguages()
		{
			return false;
		}

		// Token: 0x06006EA6 RID: 28326 RVA: 0x0002371A File Offset: 0x0002191A
		public List<string> GetCategories(bool OnlyMainCategory = false, List<string> Categories = null)
		{
			return null;
		}

		// Token: 0x06006EA7 RID: 28327 RVA: 0x0002371D File Offset: 0x0002191D
		public static string GetKeyFromFullTerm(string FullTerm, bool OnlyMainCategory = false)
		{
			return null;
		}

		// Token: 0x06006EA8 RID: 28328 RVA: 0x00023720 File Offset: 0x00021920
		public static string GetCategoryFromFullTerm(string FullTerm, bool OnlyMainCategory = false)
		{
			return null;
		}

		// Token: 0x06006EA9 RID: 28329 RVA: 0x00023723 File Offset: 0x00021923
		public static void DeserializeFullTerm(string FullTerm, out string Key, out string Category, bool OnlyMainCategory = false)
		{
			Key = null;
			Category = null;
		}

		// Token: 0x06006EAA RID: 28330 RVA: 0x0002372B File Offset: 0x0002192B
		public void UpdateDictionary(bool force = false)
		{
		}

		// Token: 0x06006EAB RID: 28331 RVA: 0x0002372D File Offset: 0x0002192D
		public string GetTranslation(string term, string overrideLanguage = null, string overrideSpecialization = null, bool skipDisabled = false, bool allowCategoryMistmatch = false)
		{
			return null;
		}

		// Token: 0x06006EAC RID: 28332 RVA: 0x00023730 File Offset: 0x00021930
		public bool TryGetTranslation(string term, out string Translation, string overrideLanguage = null, string overrideSpecialization = null, bool skipDisabled = false, bool allowCategoryMistmatch = false)
		{
			Translation = null;
			return false;
		}

		// Token: 0x06006EAD RID: 28333 RVA: 0x00023736 File Offset: 0x00021936
		private bool TryGetFallbackTranslation(TermData termData, out string Translation, int langIndex, string overrideSpecialization = null, bool skipDisabled = false)
		{
			Translation = null;
			return false;
		}

		// Token: 0x06006EAE RID: 28334 RVA: 0x0002373C File Offset: 0x0002193C
		public TermData AddTerm(string term)
		{
			return null;
		}

		// Token: 0x06006EAF RID: 28335 RVA: 0x0002373F File Offset: 0x0002193F
		public TermData GetTermData(string term, bool allowCategoryMistmatch = false)
		{
			return null;
		}

		// Token: 0x06006EB0 RID: 28336 RVA: 0x00023742 File Offset: 0x00021942
		public bool ContainsTerm(string term)
		{
			return false;
		}

		// Token: 0x06006EB1 RID: 28337 RVA: 0x00023745 File Offset: 0x00021945
		public List<string> GetTermsList(string Category = null)
		{
			return null;
		}

		// Token: 0x06006EB2 RID: 28338 RVA: 0x00023748 File Offset: 0x00021948
		public TermData AddTerm(string NewTerm, eTermType termType, bool SaveSource = true)
		{
			return null;
		}

		// Token: 0x06006EB3 RID: 28339 RVA: 0x0002374B File Offset: 0x0002194B
		public void RemoveTerm(string term)
		{
		}

		// Token: 0x06006EB4 RID: 28340 RVA: 0x0002374D File Offset: 0x0002194D
		public static void ValidateFullTerm(ref string Term)
		{
		}

		// Token: 0x04003F1F RID: 16159
		[NonSerialized]
		public ILanguageSource owner;

		// Token: 0x04003F20 RID: 16160
		public bool UserAgreesToHaveItOnTheScene;

		// Token: 0x04003F21 RID: 16161
		public bool UserAgreesToHaveItInsideThePluginsFolder;

		// Token: 0x04003F22 RID: 16162
		public bool GoogleLiveSyncIsUptoDate;

		// Token: 0x04003F23 RID: 16163
		[NonSerialized]
		public bool mIsGlobalSource;

		// Token: 0x04003F24 RID: 16164
		public List<TermData> mTerms;

		// Token: 0x04003F25 RID: 16165
		public bool CaseInsensitiveTerms;

		// Token: 0x04003F26 RID: 16166
		[NonSerialized]
		public Dictionary<string, TermData> mDictionary;

		// Token: 0x04003F27 RID: 16167
		public LanguageSourceData.MissingTranslationAction OnMissingTranslation;

		// Token: 0x04003F28 RID: 16168
		public string mTerm_AppName;

		// Token: 0x04003F29 RID: 16169
		public List<LanguageData> mLanguages;

		// Token: 0x04003F2A RID: 16170
		public bool IgnoreDeviceLanguage;

		// Token: 0x04003F2B RID: 16171
		public LanguageSourceData.eAllowUnloadLanguages _AllowUnloadingLanguages;

		// Token: 0x04003F2C RID: 16172
		public string Google_WebServiceURL;

		// Token: 0x04003F2D RID: 16173
		public string Google_SpreadsheetKey;

		// Token: 0x04003F2E RID: 16174
		public string Google_SpreadsheetName;

		// Token: 0x04003F2F RID: 16175
		public string Google_LastUpdatedVersion;

		// Token: 0x04003F30 RID: 16176
		public LanguageSourceData.eGoogleUpdateFrequency GoogleUpdateFrequency;

		// Token: 0x04003F31 RID: 16177
		public LanguageSourceData.eGoogleUpdateFrequency GoogleInEditorCheckFrequency;

		// Token: 0x04003F32 RID: 16178
		public LanguageSourceData.eGoogleUpdateSynchronization GoogleUpdateSynchronization;

		// Token: 0x04003F33 RID: 16179
		public float GoogleUpdateDelay;

		// Token: 0x04003F35 RID: 16181
		public List<UnityEngine.Object> Assets;

		// Token: 0x04003F36 RID: 16182
		[NonSerialized]
		public Dictionary<string, UnityEngine.Object> mAssetDictionary;

		// Token: 0x04003F37 RID: 16183
		private string mDelayedGoogleData;

		// Token: 0x04003F38 RID: 16184
		public static string EmptyCategory;

		// Token: 0x04003F39 RID: 16185
		public static char[] CategorySeparators;

		// Token: 0x02001262 RID: 4706
		public enum MissingTranslationAction
		{
			// Token: 0x04005535 RID: 21813
			Empty,
			// Token: 0x04005536 RID: 21814
			Fallback,
			// Token: 0x04005537 RID: 21815
			ShowWarning,
			// Token: 0x04005538 RID: 21816
			ShowTerm
		}

		// Token: 0x02001263 RID: 4707
		public enum eAllowUnloadLanguages
		{
			// Token: 0x0400553A RID: 21818
			Never,
			// Token: 0x0400553B RID: 21819
			OnlyInDevice,
			// Token: 0x0400553C RID: 21820
			EditorAndDevice
		}

		// Token: 0x02001264 RID: 4708
		public enum eGoogleUpdateFrequency
		{
			// Token: 0x0400553E RID: 21822
			Always,
			// Token: 0x0400553F RID: 21823
			Never,
			// Token: 0x04005540 RID: 21824
			Daily,
			// Token: 0x04005541 RID: 21825
			Weekly,
			// Token: 0x04005542 RID: 21826
			Monthly,
			// Token: 0x04005543 RID: 21827
			OnlyOnce,
			// Token: 0x04005544 RID: 21828
			EveryOtherDay
		}

		// Token: 0x02001265 RID: 4709
		public enum eGoogleUpdateSynchronization
		{
			// Token: 0x04005546 RID: 21830
			Manual,
			// Token: 0x04005547 RID: 21831
			OnSceneLoaded,
			// Token: 0x04005548 RID: 21832
			AsSoonAsDownloaded
		}
	}
}
