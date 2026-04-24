using System;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Bottle;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems
{
	// Token: 0x02000079 RID: 121
	public abstract class EditorABlockerItem : EditorAItem
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000237 RID: 567
		public abstract bool BottleVisibilityBlocker { get; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000238 RID: 568 RVA: 0x000029C2 File Offset: 0x00000BC2
		// (set) Token: 0x06000239 RID: 569 RVA: 0x000029CA File Offset: 0x00000BCA
		public bool IsCompleted { get; protected set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600023A RID: 570
		public abstract bool IsOverlay { get; }

		// Token: 0x0600023B RID: 571 RVA: 0x000029D3 File Offset: 0x00000BD3
		public virtual bool HasHidingWaters()
		{
			return false;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x000029D6 File Offset: 0x00000BD6
		public virtual bool IsIntersect(Vector3 worldPosition)
		{
			return false;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x000029D9 File Offset: 0x00000BD9
		public virtual void UpdateBounds()
		{
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00027844 File Offset: 0x00025A44
		public virtual Vector3 GetBottleReturnOffset()
		{
			return default(Vector3);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x000029DB File Offset: 0x00000BDB
		public virtual bool HasReturnOffset()
		{
			return false;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x000029DE File Offset: 0x00000BDE
		public virtual bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x000029E1 File Offset: 0x00000BE1
		public virtual EditorBottleItem GetBelongingBottle()
		{
			return null;
		}
	}
}
