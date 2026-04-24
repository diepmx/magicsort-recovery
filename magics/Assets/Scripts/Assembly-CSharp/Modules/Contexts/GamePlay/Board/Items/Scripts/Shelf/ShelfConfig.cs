using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Shelf
{
	// Token: 0x02000447 RID: 1095
	[CreateAssetMenu(fileName = "ShelfConfig", menuName = "Configs/ShelfConfig")]
	public class ShelfConfig : ScriptableObject
	{
		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001C5F RID: 7263 RVA: 0x00009BAA File Offset: 0x00007DAA
		public List<float> ScaleAccordingToBottleCount
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001C60 RID: 7264 RVA: 0x00028D08 File Offset: 0x00026F08
		public Vector3 Offset
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001C61 RID: 7265 RVA: 0x00009BAD File Offset: 0x00007DAD
		public float Scale
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x04000F51 RID: 3921
		[SerializeField]
		private List<float> _scaleAccordingToBottleCount;

		// Token: 0x04000F52 RID: 3922
		[SerializeField]
		private Vector3 _offset;

		// Token: 0x04000F53 RID: 3923
		[SerializeField]
		private float scale;
	}
}
