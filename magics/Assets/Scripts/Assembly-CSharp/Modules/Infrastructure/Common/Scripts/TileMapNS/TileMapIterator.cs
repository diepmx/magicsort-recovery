using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts.TileMapNS
{
	// Token: 0x020001C5 RID: 453
	public class TileMapIterator<T> : IEnumerator<T>, IEnumerator, IDisposable
	{
		// Token: 0x06000B08 RID: 2824 RVA: 0x0000470C File Offset: 0x0000290C
		public TileMapIterator(TileMap<T> tileMap)
		{
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x0002812C File Offset: 0x0002632C
		public T Current
		{
			get
			{
				return default(T);
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x00004714 File Offset: 0x00002914
		object IEnumerator.Current
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x00004717 File Offset: 0x00002917
		public void Dispose()
		{
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x00004719 File Offset: 0x00002919
		public bool MoveNext()
		{
			return false;
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0000471C File Offset: 0x0000291C
		public void Reset()
		{
		}

		// Token: 0x040005B8 RID: 1464
		private TileMap<T> _tileMap;

		// Token: 0x040005B9 RID: 1465
		private int _currentLayerIndex;

		// Token: 0x040005BA RID: 1466
		private IEnumerator<KeyValuePair<Vector2, T>> _currentLayerEnumerator;
	}
}
