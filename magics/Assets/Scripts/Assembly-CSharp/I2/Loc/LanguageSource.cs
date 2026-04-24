using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C45 RID: 3141
	[AddComponentMenu("I2/Localization/Source")]
	[ExecuteInEditMode]
	public class LanguageSource : MonoBehaviour, ISerializationCallbackReceiver, ILanguageSource
	{
		// Token: 0x17001496 RID: 5270
		// (get) Token: 0x06006E59 RID: 28249 RVA: 0x00023655 File Offset: 0x00021855
		// (set) Token: 0x06006E5A RID: 28250 RVA: 0x00023658 File Offset: 0x00021858
		public LanguageSourceData SourceData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x06006E5B RID: 28251 RVA: 0x0002365A File Offset: 0x0002185A
		// (remove) Token: 0x06006E5C RID: 28252 RVA: 0x0002365C File Offset: 0x0002185C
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

		// Token: 0x06006E5D RID: 28253 RVA: 0x0002365E File Offset: 0x0002185E
		private void Awake()
		{
		}

		// Token: 0x06006E5E RID: 28254 RVA: 0x00023660 File Offset: 0x00021860
		private void OnDestroy()
		{
		}

		// Token: 0x06006E5F RID: 28255 RVA: 0x00023662 File Offset: 0x00021862
		public string GetSourceName()
		{
			return null;
		}

		// Token: 0x06006E60 RID: 28256 RVA: 0x00023665 File Offset: 0x00021865
		public void OnBeforeSerialize()
		{
		}

		// Token: 0x06006E61 RID: 28257 RVA: 0x00023667 File Offset: 0x00021867
		public void OnAfterDeserialize()
		{
		}

		// Token: 0x04003F09 RID: 16137
		public LanguageSourceData mSource;

		// Token: 0x04003F0A RID: 16138
		public int version;

		// Token: 0x04003F0B RID: 16139
		public bool NeverDestroy;

		// Token: 0x04003F0C RID: 16140
		public bool UserAgreesToHaveItOnTheScene;

		// Token: 0x04003F0D RID: 16141
		public bool UserAgreesToHaveItInsideThePluginsFolder;

		// Token: 0x04003F0E RID: 16142
		public bool GoogleLiveSyncIsUptoDate;

		// Token: 0x04003F0F RID: 16143
		public List<UnityEngine.Object> Assets;

		// Token: 0x04003F10 RID: 16144
		public string Google_WebServiceURL;

		// Token: 0x04003F11 RID: 16145
		public string Google_SpreadsheetKey;

		// Token: 0x04003F12 RID: 16146
		public string Google_SpreadsheetName;

		// Token: 0x04003F13 RID: 16147
		public string Google_LastUpdatedVersion;

		// Token: 0x04003F14 RID: 16148
		public LanguageSourceData.eGoogleUpdateFrequency GoogleUpdateFrequency;

		// Token: 0x04003F15 RID: 16149
		public float GoogleUpdateDelay;

		// Token: 0x04003F17 RID: 16151
		public List<LanguageData> mLanguages;

		// Token: 0x04003F18 RID: 16152
		public bool IgnoreDeviceLanguage;

		// Token: 0x04003F19 RID: 16153
		public LanguageSourceData.eAllowUnloadLanguages _AllowUnloadingLanguages;

		// Token: 0x04003F1A RID: 16154
		public List<TermData> mTerms;

		// Token: 0x04003F1B RID: 16155
		public bool CaseInsensitiveTerms;

		// Token: 0x04003F1C RID: 16156
		public LanguageSourceData.MissingTranslationAction OnMissingTranslation;

		// Token: 0x04003F1D RID: 16157
		public string mTerm_AppName;

		// Token: 0x02001261 RID: 4705
		// (Invoke) Token: 0x06008639 RID: 34361
		public delegate void fnOnSourceUpdated(LanguageSourceData source, bool ReceivedNewData, string errorMsg);
	}
}
