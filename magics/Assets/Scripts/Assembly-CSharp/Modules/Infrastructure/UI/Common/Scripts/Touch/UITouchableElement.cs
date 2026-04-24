using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Touch
{
	// Token: 0x02000167 RID: 359
	[RequireComponent(typeof(BoxCollider2D))]
	public abstract class UITouchableElement : UIElement, ITouchable, IRaycastable, IComparable<UITouchableElement>
	{
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x00003EE0 File Offset: 0x000020E0
		// (set) Token: 0x06000883 RID: 2179 RVA: 0x00003EE3 File Offset: 0x000020E3
		public int RaycastOrder
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x00003EE5 File Offset: 0x000020E5
		public bool IsRaycastable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x00003EE8 File Offset: 0x000020E8
		protected BoxCollider2D BoxCollider
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x00027EA4 File Offset: 0x000260A4
		public override Vector2 Size
		{
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00003EEB File Offset: 0x000020EB
		public void SetRaycastable(bool isRaycastable)
		{
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00003EED File Offset: 0x000020ED
		public void Awake()
		{
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00003EEF File Offset: 0x000020EF
		public void OnDestroy()
		{
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00003EF1 File Offset: 0x000020F1
		public bool IsIntersectsRay(Ray ray)
		{
			return false;
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00003EF4 File Offset: 0x000020F4
		public int CompareTo(UITouchableElement uiTouchableElement)
		{
			return 0;
		}

		// Token: 0x0600088C RID: 2188
		public abstract void OnTouchDown(Vector2 position);

		// Token: 0x0600088D RID: 2189
		public abstract void OnTouchUp(Vector2 position);

		// Token: 0x0600088E RID: 2190
		public abstract void OnTouchCancel(Vector2 position);

		// Token: 0x04000483 RID: 1155
		[SerializeField]
		private int _raycastOrder;

		// Token: 0x04000484 RID: 1156
		[SerializeField]
		private bool _isRaycastable;

		// Token: 0x04000485 RID: 1157
		[SerializeField]
		private BoxCollider2D _boxCollider2D;
	}
}
