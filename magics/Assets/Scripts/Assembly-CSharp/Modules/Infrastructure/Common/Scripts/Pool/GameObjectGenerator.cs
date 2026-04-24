using System;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts.Pool
{
	// Token: 0x020002A5 RID: 677
	public class GameObjectGenerator : IGenerator<GameObject>
	{
		// Token: 0x06000C1B RID: 3099 RVA: 0x00004E67 File Offset: 0x00003067
		public GameObjectGenerator(GameObject prefab)
		{
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x00004E6F File Offset: 0x0000306F
		public GameObject Generate()
		{
			return null;
		}

		// Token: 0x040005C9 RID: 1481
		private GameObject _prefab;
	}
}
