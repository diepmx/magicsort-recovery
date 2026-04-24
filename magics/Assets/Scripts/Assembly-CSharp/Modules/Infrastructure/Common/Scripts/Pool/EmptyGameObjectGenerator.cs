using System;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts.Pool
{
	// Token: 0x020002A4 RID: 676
	public class EmptyGameObjectGenerator : IGenerator<GameObject>
	{
		// Token: 0x06000C19 RID: 3097 RVA: 0x00004E5C File Offset: 0x0000305C
		public GameObject Generate()
		{
			return null;
		}
	}
}
