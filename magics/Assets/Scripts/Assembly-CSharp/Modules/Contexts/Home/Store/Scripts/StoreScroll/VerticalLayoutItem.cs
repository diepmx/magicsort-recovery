using System;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.StoreScroll
{
	// Token: 0x0200064C RID: 1612
	[RequireComponent(typeof(BoxCollider2D))]
	public class VerticalLayoutItem : MonoBehaviour
	{
		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x0600304E RID: 12366 RVA: 0x0000FF13 File Offset: 0x0000E113
		public BoxCollider2D BoxCollider
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x0600304F RID: 12367 RVA: 0x0000FF16 File Offset: 0x0000E116
		public bool ShouldOrderHorizontally
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003050 RID: 12368 RVA: 0x0000FF19 File Offset: 0x0000E119
		private void Awake()
		{
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06003051 RID: 12369 RVA: 0x0000FF1B File Offset: 0x0000E11B
		public float BottomSpacing
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06003052 RID: 12370 RVA: 0x0000FF22 File Offset: 0x0000E122
		public float TopSpacing
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x04001B64 RID: 7012
		[SerializeField]
		private float _bottomSpacing;

		// Token: 0x04001B65 RID: 7013
		[SerializeField]
		private float _topSpacing;

		// Token: 0x04001B66 RID: 7014
		private BoxCollider2D _boxCollider2D;

		// Token: 0x04001B67 RID: 7015
		[SerializeField]
		private bool _shouldOrderHorizontally;
	}
}
