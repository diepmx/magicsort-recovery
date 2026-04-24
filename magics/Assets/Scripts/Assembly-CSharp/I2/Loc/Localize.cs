using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace I2.Loc
{
	// Token: 0x02000C4B RID: 3147
	[AddComponentMenu("I2/Localization/I2 Localize")]
	public class Localize : MonoBehaviour
	{
		// Token: 0x1700149A RID: 5274
		// (get) Token: 0x06006EC2 RID: 28354 RVA: 0x0002378E File Offset: 0x0002198E
		// (set) Token: 0x06006EC3 RID: 28355 RVA: 0x00023791 File Offset: 0x00021991
		public string Term
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700149B RID: 5275
		// (get) Token: 0x06006EC4 RID: 28356 RVA: 0x00023793 File Offset: 0x00021993
		// (set) Token: 0x06006EC5 RID: 28357 RVA: 0x00023796 File Offset: 0x00021996
		public string SecondaryTerm
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x06006EC6 RID: 28358 RVA: 0x00023798 File Offset: 0x00021998
		private void Awake()
		{
		}

		// Token: 0x06006EC7 RID: 28359 RVA: 0x0002379A File Offset: 0x0002199A
		private void OnEnable()
		{
		}

		// Token: 0x06006EC8 RID: 28360 RVA: 0x0002379C File Offset: 0x0002199C
		public bool HasCallback()
		{
			return false;
		}

		// Token: 0x06006EC9 RID: 28361 RVA: 0x0002379F File Offset: 0x0002199F
		public void OnLocalize(bool Force = false)
		{
		}

		// Token: 0x06006ECA RID: 28362 RVA: 0x000237A1 File Offset: 0x000219A1
		public bool FindTarget()
		{
			return false;
		}

		// Token: 0x06006ECB RID: 28363 RVA: 0x000237A4 File Offset: 0x000219A4
		public void GetFinalTerms(out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		// Token: 0x06006ECC RID: 28364 RVA: 0x000237AC File Offset: 0x000219AC
		public string GetMainTargetsText()
		{
			return null;
		}

		// Token: 0x06006ECD RID: 28365 RVA: 0x000237AF File Offset: 0x000219AF
		public void SetFinalTerms(string Main, string Secondary, out string primaryTerm, out string secondaryTerm, bool RemoveNonASCII)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		// Token: 0x06006ECE RID: 28366 RVA: 0x000237B8 File Offset: 0x000219B8
		public void SetTerm(string primary)
		{
		}

		// Token: 0x06006ECF RID: 28367 RVA: 0x000237BA File Offset: 0x000219BA
		public void SetTerm(string primary, string secondary)
		{
		}

		// Token: 0x06006ED0 RID: 28368 RVA: 0x0002AE4C File Offset: 0x0002904C
		internal T GetSecondaryTranslatedObj<T>(ref string mainTranslation, ref string secondaryTranslation) where T : UnityEngine.Object
		{
			return default(T);
		}

		// Token: 0x06006ED1 RID: 28369 RVA: 0x000237BC File Offset: 0x000219BC
		public void UpdateAssetDictionary()
		{
		}

		// Token: 0x06006ED2 RID: 28370 RVA: 0x0002AE64 File Offset: 0x00029064
		internal T GetObject<T>(string Translation) where T : UnityEngine.Object
		{
			return default(T);
		}

		// Token: 0x06006ED3 RID: 28371 RVA: 0x0002AE7C File Offset: 0x0002907C
		private T GetTranslatedObject<T>(string Translation) where T : UnityEngine.Object
		{
			return default(T);
		}

		// Token: 0x06006ED4 RID: 28372 RVA: 0x000237BE File Offset: 0x000219BE
		private void DeserializeTranslation(string translation, out string value, out string secondary)
		{
			value = null;
			secondary = null;
		}

		// Token: 0x06006ED5 RID: 28373 RVA: 0x0002AE94 File Offset: 0x00029094
		public T FindTranslatedObject<T>(string value) where T : UnityEngine.Object
		{
			return default(T);
		}

		// Token: 0x06006ED6 RID: 28374 RVA: 0x000237C6 File Offset: 0x000219C6
		public bool HasTranslatedObject(UnityEngine.Object Obj)
		{
			return false;
		}

		// Token: 0x06006ED7 RID: 28375 RVA: 0x000237C9 File Offset: 0x000219C9
		public void AddTranslatedObject(UnityEngine.Object Obj)
		{
		}

		// Token: 0x06006ED8 RID: 28376 RVA: 0x000237CB File Offset: 0x000219CB
		public void SetGlobalLanguage(string Language)
		{
		}

		// Token: 0x04003F3F RID: 16191
		public string mTerm;

		// Token: 0x04003F40 RID: 16192
		public string mTermSecondary;

		// Token: 0x04003F41 RID: 16193
		[NonSerialized]
		public string FinalTerm;

		// Token: 0x04003F42 RID: 16194
		[NonSerialized]
		public string FinalSecondaryTerm;

		// Token: 0x04003F43 RID: 16195
		public Localize.TermModification PrimaryTermModifier;

		// Token: 0x04003F44 RID: 16196
		public Localize.TermModification SecondaryTermModifier;

		// Token: 0x04003F45 RID: 16197
		public string TermPrefix;

		// Token: 0x04003F46 RID: 16198
		public string TermSuffix;

		// Token: 0x04003F47 RID: 16199
		public bool LocalizeOnAwake;

		// Token: 0x04003F48 RID: 16200
		private string LastLocalizedLanguage;

		// Token: 0x04003F49 RID: 16201
		public bool IgnoreRTL;

		// Token: 0x04003F4A RID: 16202
		public int MaxCharactersInRTL;

		// Token: 0x04003F4B RID: 16203
		public bool IgnoreNumbersInRTL;

		// Token: 0x04003F4C RID: 16204
		public bool CorrectAlignmentForRTL;

		// Token: 0x04003F4D RID: 16205
		public bool AddSpacesToJoinedLanguages;

		// Token: 0x04003F4E RID: 16206
		public bool AllowLocalizedParameters;

		// Token: 0x04003F4F RID: 16207
		public bool AllowParameters;

		// Token: 0x04003F50 RID: 16208
		public List<UnityEngine.Object> TranslatedObjects;

		// Token: 0x04003F51 RID: 16209
		[NonSerialized]
		public Dictionary<string, UnityEngine.Object> mAssetDictionary;

		// Token: 0x04003F52 RID: 16210
		public UnityEvent LocalizeEvent;

		// Token: 0x04003F53 RID: 16211
		public static string MainTranslation;

		// Token: 0x04003F54 RID: 16212
		public static string SecondaryTranslation;

		// Token: 0x04003F55 RID: 16213
		public static string CallBackTerm;

		// Token: 0x04003F56 RID: 16214
		public static string CallBackSecondaryTerm;

		// Token: 0x04003F57 RID: 16215
		public static Localize CurrentLocalizeComponent;

		// Token: 0x04003F58 RID: 16216
		public bool AlwaysForceLocalize;

		// Token: 0x04003F59 RID: 16217
		[SerializeField]
		public EventCallback LocalizeCallBack;

		// Token: 0x04003F5A RID: 16218
		public bool mGUI_ShowReferences;

		// Token: 0x04003F5B RID: 16219
		public bool mGUI_ShowTems;

		// Token: 0x04003F5C RID: 16220
		public bool mGUI_ShowCallback;

		// Token: 0x04003F5D RID: 16221
		public ILocalizeTarget mLocalizeTarget;

		// Token: 0x04003F5E RID: 16222
		public string mLocalizeTargetName;

		// Token: 0x02001268 RID: 4712
		public enum TermModification
		{
			// Token: 0x04005557 RID: 21847
			DontModify,
			// Token: 0x04005558 RID: 21848
			ToUpper,
			// Token: 0x04005559 RID: 21849
			ToLower,
			// Token: 0x0400555A RID: 21850
			ToUpperFirst,
			// Token: 0x0400555B RID: 21851
			ToTitle
		}
	}
}
