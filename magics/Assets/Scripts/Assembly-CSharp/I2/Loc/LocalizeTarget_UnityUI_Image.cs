using System;
using UnityEngine;
using UnityEngine.UI;

namespace I2.Loc
{
	// Token: 0x02000C5E RID: 3166
	public class LocalizeTarget_UnityUI_Image : LocalizeTarget<Image>
	{
		// Token: 0x06006FA3 RID: 28579 RVA: 0x00023A37 File Offset: 0x00021C37
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
		}

		// Token: 0x06006FA4 RID: 28580 RVA: 0x00023A39 File Offset: 0x00021C39
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x06006FA5 RID: 28581 RVA: 0x00023A3C File Offset: 0x00021C3C
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006FA6 RID: 28582 RVA: 0x00023A3F File Offset: 0x00021C3F
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006FA7 RID: 28583 RVA: 0x0002B08C File Offset: 0x0002928C
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006FA8 RID: 28584 RVA: 0x0002B0A4 File Offset: 0x000292A4
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006FA9 RID: 28585 RVA: 0x00023A42 File Offset: 0x00021C42
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		// Token: 0x06006FAA RID: 28586 RVA: 0x00023A4C File Offset: 0x00021C4C
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
		}
	}
}
