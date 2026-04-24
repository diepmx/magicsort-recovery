using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock;
using Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Lock;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.KeyAndLock.Lock
{
	// Token: 0x02000093 RID: 147
	public class EditorLockView : EditorAItemView
	{
		// Token: 0x0600036F RID: 879 RVA: 0x00002D43 File Offset: 0x00000F43
		public override void Initialize()
		{
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00002D45 File Offset: 0x00000F45
		public override void Spawn()
		{
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00002D47 File Offset: 0x00000F47
		public void SetType(KeyLockType keyLockType, bool isDouble, int bottleHeight)
		{
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00002D49 File Offset: 0x00000F49
		public override void Show()
		{
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00002D4B File Offset: 0x00000F4B
		public override void Hide()
		{
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00002D4D File Offset: 0x00000F4D
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00002D4F File Offset: 0x00000F4F
		public void SetSortingLayer(string sortingLayerName)
		{
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00002D51 File Offset: 0x00000F51
		public int GetSortOrder()
		{
			return 0;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00002D54 File Offset: 0x00000F54
		public override void Recycle()
		{
		}

		// Token: 0x04000223 RID: 547
		[SerializeField]
		private LockAnimationView _soloLockAnimationView;

		// Token: 0x04000224 RID: 548
		[SerializeField]
		private LockAnimationView _doubleLockAnimationView;

		// Token: 0x04000225 RID: 549
		[SerializeField]
		private LockViewConfig _lockViewConfig;

		// Token: 0x04000226 RID: 550
		private LockAnimationView _lockAnimationView;
	}
}
