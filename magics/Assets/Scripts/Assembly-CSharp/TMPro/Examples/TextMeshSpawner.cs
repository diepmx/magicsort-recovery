using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x02000025 RID: 37
	public class TextMeshSpawner : MonoBehaviour
	{
		// Token: 0x06000091 RID: 145 RVA: 0x000022F9 File Offset: 0x000004F9
		private void Awake()
		{
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000022FB File Offset: 0x000004FB
		private void Start()
		{
		}

		// Token: 0x040000C8 RID: 200
		public int SpawnType;

		// Token: 0x040000C9 RID: 201
		public int NumberOfNPC;

		// Token: 0x040000CA RID: 202
		public Font TheFont;

		// Token: 0x040000CB RID: 203
		private TextMeshProFloatingText floatingText_Script;
	}
}
