using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C57 RID: 3159
	public class LocalizeTarget_UnityStandard_Child : LocalizeTarget<GameObject>
	{
		// Token: 0x06006F62 RID: 28514 RVA: 0x0002395D File Offset: 0x00021B5D
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
		}

		// Token: 0x06006F63 RID: 28515 RVA: 0x0002395F File Offset: 0x00021B5F
		public override bool IsValid(Localize cmp)
		{
			return false;
		}

		// Token: 0x06006F64 RID: 28516 RVA: 0x0002AF6C File Offset: 0x0002916C
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F65 RID: 28517 RVA: 0x0002AF84 File Offset: 0x00029184
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F66 RID: 28518 RVA: 0x00023962 File Offset: 0x00021B62
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x06006F67 RID: 28519 RVA: 0x00023965 File Offset: 0x00021B65
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F68 RID: 28520 RVA: 0x00023968 File Offset: 0x00021B68
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F69 RID: 28521 RVA: 0x0002396B File Offset: 0x00021B6B
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		// Token: 0x06006F6A RID: 28522 RVA: 0x00023975 File Offset: 0x00021B75
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
		}
	}
}
