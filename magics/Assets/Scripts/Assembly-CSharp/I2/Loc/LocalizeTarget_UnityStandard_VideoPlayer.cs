using System;
using UnityEngine;
using UnityEngine.Video;

namespace I2.Loc
{
	// Token: 0x02000C5D RID: 3165
	public class LocalizeTarget_UnityStandard_VideoPlayer : LocalizeTarget<VideoPlayer>
	{
		// Token: 0x06006F99 RID: 28569 RVA: 0x00023A16 File Offset: 0x00021C16
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
		}

		// Token: 0x06006F9A RID: 28570 RVA: 0x0002B05C File Offset: 0x0002925C
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F9B RID: 28571 RVA: 0x0002B074 File Offset: 0x00029274
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F9C RID: 28572 RVA: 0x00023A18 File Offset: 0x00021C18
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x06006F9D RID: 28573 RVA: 0x00023A1B File Offset: 0x00021C1B
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F9E RID: 28574 RVA: 0x00023A1E File Offset: 0x00021C1E
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F9F RID: 28575 RVA: 0x00023A21 File Offset: 0x00021C21
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		// Token: 0x06006FA0 RID: 28576 RVA: 0x00023A2B File Offset: 0x00021C2B
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
		}
	}
}
