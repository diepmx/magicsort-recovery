using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C5B RID: 3163
	public class LocalizeTarget_UnityStandard_SpriteRenderer : LocalizeTarget<SpriteRenderer>
	{
		// Token: 0x06006F85 RID: 28549 RVA: 0x000239D4 File Offset: 0x00021BD4
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
		}

		// Token: 0x06006F86 RID: 28550 RVA: 0x0002AFFC File Offset: 0x000291FC
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F87 RID: 28551 RVA: 0x0002B014 File Offset: 0x00029214
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F88 RID: 28552 RVA: 0x000239D6 File Offset: 0x00021BD6
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x06006F89 RID: 28553 RVA: 0x000239D9 File Offset: 0x00021BD9
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F8A RID: 28554 RVA: 0x000239DC File Offset: 0x00021BDC
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F8B RID: 28555 RVA: 0x000239DF File Offset: 0x00021BDF
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		// Token: 0x06006F8C RID: 28556 RVA: 0x000239E9 File Offset: 0x00021BE9
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
		}
	}
}
