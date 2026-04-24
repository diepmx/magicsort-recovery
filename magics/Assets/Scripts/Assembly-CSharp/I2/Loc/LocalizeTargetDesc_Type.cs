using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C52 RID: 3154
	public class LocalizeTargetDesc_Type<T, G> : LocalizeTargetDesc<G> where T : UnityEngine.Object where G : LocalizeTarget<T>
	{
		// Token: 0x06006F3A RID: 28474 RVA: 0x000238C8 File Offset: 0x00021AC8
		public override bool CanLocalize(Localize cmp)
		{
			return false;
		}

		// Token: 0x06006F3B RID: 28475 RVA: 0x000238CB File Offset: 0x00021ACB
		public override ILocalizeTarget CreateTarget(Localize cmp)
		{
			return null;
		}
	}
}
