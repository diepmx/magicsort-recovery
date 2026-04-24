using System;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts.Pool
{
	// Token: 0x020002A6 RID: 678
	public class GameObjectPool : Pool<GameObject>
	{
		// Token: 0x06000C1D RID: 3101 RVA: 0x00004E72 File Offset: 0x00003072
		public GameObjectPool(IGenerator<GameObject> generator, int initialSize) : base(null, 0)
		{
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x00004E7C File Offset: 0x0000307C
		public override void Clear()
		{
		}
	}
}
