using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C4E RID: 3150
	public abstract class ILocalizeTarget : ScriptableObject
	{
		// Token: 0x06006F28 RID: 28456
		public abstract bool IsValid(Localize cmp);

		// Token: 0x06006F29 RID: 28457
		public abstract void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm);

		// Token: 0x06006F2A RID: 28458
		public abstract void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation);

		// Token: 0x06006F2B RID: 28459
		public abstract bool CanUseSecondaryTerm();

		// Token: 0x06006F2C RID: 28460
		public abstract bool AllowMainTermToBeRTL();

		// Token: 0x06006F2D RID: 28461
		public abstract bool AllowSecondTermToBeRTL();

		// Token: 0x06006F2E RID: 28462
		public abstract eTermType GetPrimaryTermType(Localize cmp);

		// Token: 0x06006F2F RID: 28463
		public abstract eTermType GetSecondaryTermType(Localize cmp);
	}
}
