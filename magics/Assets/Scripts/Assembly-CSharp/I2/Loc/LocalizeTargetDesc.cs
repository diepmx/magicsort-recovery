using System;

namespace I2.Loc
{
	// Token: 0x02000C51 RID: 3153
	public abstract class LocalizeTargetDesc<T> : ILocalizeTargetDescriptor where T : ILocalizeTarget
	{
		// Token: 0x06006F37 RID: 28471 RVA: 0x000238BA File Offset: 0x00021ABA
		public override ILocalizeTarget CreateTarget(Localize cmp)
		{
			return null;
		}

		// Token: 0x06006F38 RID: 28472 RVA: 0x000238BD File Offset: 0x00021ABD
		public override Type GetTargetType()
		{
			return null;
		}
	}
}
