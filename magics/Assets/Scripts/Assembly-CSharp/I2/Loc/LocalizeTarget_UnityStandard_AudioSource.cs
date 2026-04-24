using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C55 RID: 3157
	public class LocalizeTarget_UnityStandard_AudioSource : LocalizeTarget<AudioSource>
	{
		// Token: 0x06006F56 RID: 28502 RVA: 0x00023931 File Offset: 0x00021B31
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
		}

		// Token: 0x06006F57 RID: 28503 RVA: 0x0002AF3C File Offset: 0x0002913C
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F58 RID: 28504 RVA: 0x0002AF54 File Offset: 0x00029154
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F59 RID: 28505 RVA: 0x00023933 File Offset: 0x00021B33
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x06006F5A RID: 28506 RVA: 0x00023936 File Offset: 0x00021B36
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F5B RID: 28507 RVA: 0x00023939 File Offset: 0x00021B39
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F5C RID: 28508 RVA: 0x0002393C File Offset: 0x00021B3C
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		// Token: 0x06006F5D RID: 28509 RVA: 0x00023946 File Offset: 0x00021B46
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
		}
	}
}
