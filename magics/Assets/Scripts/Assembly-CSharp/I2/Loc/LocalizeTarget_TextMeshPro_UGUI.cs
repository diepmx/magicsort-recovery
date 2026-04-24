using System;
using TMPro;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C54 RID: 3156
	public class LocalizeTarget_TextMeshPro_UGUI : LocalizeTarget<TextMeshProUGUI>
	{
		// Token: 0x06006F4C RID: 28492 RVA: 0x00023910 File Offset: 0x00021B10
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
		}

		// Token: 0x06006F4D RID: 28493 RVA: 0x0002AF0C File Offset: 0x0002910C
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F4E RID: 28494 RVA: 0x0002AF24 File Offset: 0x00029124
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F4F RID: 28495 RVA: 0x00023912 File Offset: 0x00021B12
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x06006F50 RID: 28496 RVA: 0x00023915 File Offset: 0x00021B15
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F51 RID: 28497 RVA: 0x00023918 File Offset: 0x00021B18
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F52 RID: 28498 RVA: 0x0002391B File Offset: 0x00021B1B
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		// Token: 0x06006F53 RID: 28499 RVA: 0x00023925 File Offset: 0x00021B25
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
		}

		// Token: 0x04003F79 RID: 16249
		public TextAlignmentOptions mAlignment_RTL;

		// Token: 0x04003F7A RID: 16250
		public TextAlignmentOptions mAlignment_LTR;

		// Token: 0x04003F7B RID: 16251
		public bool mAlignmentWasRTL;

		// Token: 0x04003F7C RID: 16252
		public bool mInitializeAlignment;
	}
}
