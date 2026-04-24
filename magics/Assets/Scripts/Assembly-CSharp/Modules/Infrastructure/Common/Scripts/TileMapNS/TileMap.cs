using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts.TileMapNS
{
	// Token: 0x020001C4 RID: 452
	public abstract class TileMap<T> : IEnumerable<T>, IEnumerable
	{
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x000046D8 File Offset: 0x000028D8
		// (set) Token: 0x06000AFE RID: 2814 RVA: 0x000046E0 File Offset: 0x000028E0
		public int MaxLayer { get; set; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x000046E9 File Offset: 0x000028E9
		// (set) Token: 0x06000B00 RID: 2816 RVA: 0x000046F1 File Offset: 0x000028F1
		public Dictionary<int, Dictionary<Vector2, T>> Tiles { get; protected set; }

		// Token: 0x06000B01 RID: 2817
		public abstract IEnumerator<T> GetEnumerator();

		// Token: 0x06000B02 RID: 2818 RVA: 0x000046FA File Offset: 0x000028FA
		public void Add(T tile, int layer, Vector2 vector2)
		{
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x000046FC File Offset: 0x000028FC
		public void ClearCell(int layer, Vector2 position)
		{
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x00028114 File Offset: 0x00026314
		public T GetAtPosition(int layer, Vector2 position)
		{
			return default(T);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x000046FE File Offset: 0x000028FE
		public bool Contains(int layer, Vector2 vector2)
		{
			return false;
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x00004701 File Offset: 0x00002901
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
