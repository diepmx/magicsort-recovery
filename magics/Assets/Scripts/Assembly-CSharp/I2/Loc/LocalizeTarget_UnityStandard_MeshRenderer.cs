using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C58 RID: 3160
	public class LocalizeTarget_UnityStandard_MeshRenderer : LocalizeTarget<MeshRenderer>
	{
		// Token: 0x06006F6D RID: 28525 RVA: 0x00023981 File Offset: 0x00021B81
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
		}

		// Token: 0x06006F6E RID: 28526 RVA: 0x0002AF9C File Offset: 0x0002919C
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F6F RID: 28527 RVA: 0x0002AFB4 File Offset: 0x000291B4
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F70 RID: 28528 RVA: 0x00023983 File Offset: 0x00021B83
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x06006F71 RID: 28529 RVA: 0x00023986 File Offset: 0x00021B86
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F72 RID: 28530 RVA: 0x00023989 File Offset: 0x00021B89
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F73 RID: 28531 RVA: 0x0002398C File Offset: 0x00021B8C
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		// Token: 0x06006F74 RID: 28532 RVA: 0x00023996 File Offset: 0x00021B96
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
		}
	}
}
