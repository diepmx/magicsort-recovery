using System;
using UnityEngine;
using UnityEngine.UI;

namespace I2.Loc
{
	// Token: 0x02000C60 RID: 3168
	public class LocalizeTarget_UnityUI_Text : LocalizeTarget<Text>
	{
		// Token: 0x06006FB7 RID: 28599 RVA: 0x00023A79 File Offset: 0x00021C79
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
		}

		// Token: 0x06006FB8 RID: 28600 RVA: 0x0002B0EC File Offset: 0x000292EC
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006FB9 RID: 28601 RVA: 0x0002B104 File Offset: 0x00029304
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006FBA RID: 28602 RVA: 0x00023A7B File Offset: 0x00021C7B
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x06006FBB RID: 28603 RVA: 0x00023A7E File Offset: 0x00021C7E
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006FBC RID: 28604 RVA: 0x00023A81 File Offset: 0x00021C81
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006FBD RID: 28605 RVA: 0x00023A84 File Offset: 0x00021C84
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		// Token: 0x06006FBE RID: 28606 RVA: 0x00023A8E File Offset: 0x00021C8E
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
		}

		// Token: 0x06006FBF RID: 28607 RVA: 0x00023A90 File Offset: 0x00021C90
		private void InitAlignment(bool isRTL, TextAnchor alignment, out TextAnchor alignLTR, out TextAnchor alignRTL)
		{
			alignLTR = TextAnchor.UpperLeft;
			alignRTL = TextAnchor.UpperLeft;
		}

		// Token: 0x04003F81 RID: 16257
		private TextAnchor mAlignment_RTL;

		// Token: 0x04003F82 RID: 16258
		private TextAnchor mAlignment_LTR;

		// Token: 0x04003F83 RID: 16259
		private bool mAlignmentWasRTL;

		// Token: 0x04003F84 RID: 16260
		private bool mInitializeAlignment;
	}
}
