using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C4F RID: 3151
	public abstract class LocalizeTarget<T> : ILocalizeTarget where T : UnityEngine.Object
	{
		// Token: 0x06006F31 RID: 28465 RVA: 0x000238A7 File Offset: 0x00021AA7
		public override bool IsValid(Localize cmp)
		{
			return false;
		}

		// Token: 0x04003F72 RID: 16242
		public T mTarget;
	}
}
