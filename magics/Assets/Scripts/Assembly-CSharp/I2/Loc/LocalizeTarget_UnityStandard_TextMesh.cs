using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C5C RID: 3164
	public class LocalizeTarget_UnityStandard_TextMesh : LocalizeTarget<TextMesh>
	{
		// Token: 0x06006F8F RID: 28559 RVA: 0x000239F5 File Offset: 0x00021BF5
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
		}

		// Token: 0x06006F90 RID: 28560 RVA: 0x0002B02C File Offset: 0x0002922C
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F91 RID: 28561 RVA: 0x0002B044 File Offset: 0x00029244
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F92 RID: 28562 RVA: 0x000239F7 File Offset: 0x00021BF7
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x06006F93 RID: 28563 RVA: 0x000239FA File Offset: 0x00021BFA
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F94 RID: 28564 RVA: 0x000239FD File Offset: 0x00021BFD
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F95 RID: 28565 RVA: 0x00023A00 File Offset: 0x00021C00
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		// Token: 0x06006F96 RID: 28566 RVA: 0x00023A0A File Offset: 0x00021C0A
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
		}

		// Token: 0x04003F7D RID: 16253
		private TextAlignment mAlignment_RTL;

		// Token: 0x04003F7E RID: 16254
		private TextAlignment mAlignment_LTR;

		// Token: 0x04003F7F RID: 16255
		private bool mAlignmentWasRTL;

		// Token: 0x04003F80 RID: 16256
		private bool mInitializeAlignment;
	}
}
