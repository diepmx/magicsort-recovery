using System;
using TMPro;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C53 RID: 3155
	public class LocalizeTarget_TextMeshPro_Label : LocalizeTarget<TextMeshPro>
	{
		// Token: 0x06006F3E RID: 28478 RVA: 0x000238D8 File Offset: 0x00021AD8
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
		}

		// Token: 0x06006F3F RID: 28479 RVA: 0x0002AEDC File Offset: 0x000290DC
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F40 RID: 28480 RVA: 0x0002AEF4 File Offset: 0x000290F4
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F41 RID: 28481 RVA: 0x000238DA File Offset: 0x00021ADA
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x06006F42 RID: 28482 RVA: 0x000238DD File Offset: 0x00021ADD
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F43 RID: 28483 RVA: 0x000238E0 File Offset: 0x00021AE0
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F44 RID: 28484 RVA: 0x000238E3 File Offset: 0x00021AE3
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		// Token: 0x06006F45 RID: 28485 RVA: 0x000238ED File Offset: 0x00021AED
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
		}

		// Token: 0x06006F46 RID: 28486 RVA: 0x000238EF File Offset: 0x00021AEF
		internal static TMP_FontAsset GetTMPFontFromMaterial(Localize cmp, string matName)
		{
			return null;
		}

		// Token: 0x06006F47 RID: 28487 RVA: 0x000238F2 File Offset: 0x00021AF2
		internal static void InitAlignment_TMPro(bool isRTL, TextAlignmentOptions alignment, out TextAlignmentOptions alignLTR, out TextAlignmentOptions alignRTL)
		{
			alignLTR = (TextAlignmentOptions)0;
			alignRTL = (TextAlignmentOptions)0;
		}

		// Token: 0x06006F48 RID: 28488 RVA: 0x00023902 File Offset: 0x00021B02
		internal static void SetFont(TMP_Text label, TMP_FontAsset newFont)
		{
		}

		// Token: 0x06006F49 RID: 28489 RVA: 0x00023904 File Offset: 0x00021B04
		internal static void SetMaterial(TMP_Text label, Material newMat)
		{
		}

		// Token: 0x04003F75 RID: 16245
		private TextAlignmentOptions mAlignment_RTL;

		// Token: 0x04003F76 RID: 16246
		private TextAlignmentOptions mAlignment_LTR;

		// Token: 0x04003F77 RID: 16247
		private bool mAlignmentWasRTL;

		// Token: 0x04003F78 RID: 16248
		private bool mInitializeAlignment;
	}
}
