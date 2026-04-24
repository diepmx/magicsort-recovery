using System;
using UnityEngine;
using UnityEngine.UI;

namespace I2.Loc
{
	// Token: 0x02000C5F RID: 3167
	public class LocalizeTarget_UnityUI_RawImage : LocalizeTarget<RawImage>
	{
		// Token: 0x06006FAD RID: 28589 RVA: 0x00023A58 File Offset: 0x00021C58
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
		}

		// Token: 0x06006FAE RID: 28590 RVA: 0x0002B0BC File Offset: 0x000292BC
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006FAF RID: 28591 RVA: 0x0002B0D4 File Offset: 0x000292D4
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006FB0 RID: 28592 RVA: 0x00023A5A File Offset: 0x00021C5A
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x06006FB1 RID: 28593 RVA: 0x00023A5D File Offset: 0x00021C5D
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006FB2 RID: 28594 RVA: 0x00023A60 File Offset: 0x00021C60
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006FB3 RID: 28595 RVA: 0x00023A63 File Offset: 0x00021C63
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		// Token: 0x06006FB4 RID: 28596 RVA: 0x00023A6D File Offset: 0x00021C6D
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
		}
	}
}
