using System;

namespace I2.Loc
{
	// Token: 0x02000C50 RID: 3152
	public abstract class ILocalizeTargetDescriptor
	{
		// Token: 0x06006F33 RID: 28467
		public abstract bool CanLocalize(Localize cmp);

		// Token: 0x06006F34 RID: 28468
		public abstract ILocalizeTarget CreateTarget(Localize cmp);

		// Token: 0x06006F35 RID: 28469
		public abstract Type GetTargetType();

		// Token: 0x04003F73 RID: 16243
		public string Name;

		// Token: 0x04003F74 RID: 16244
		public int Priority;
	}
}
