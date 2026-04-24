using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Lock;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Key
{
	// Token: 0x020003E8 RID: 1000
	public class KeyItem : AItem
	{
		// Token: 0x06001753 RID: 5971 RVA: 0x000082BE File Offset: 0x000064BE
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x000082C0 File Offset: 0x000064C0
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x000082C2 File Offset: 0x000064C2
		public void Prepare(Vector3 localPosition, Sorting sorting, BottleItem belongingBottleItem, KeyLockType keyLockType)
		{
		}

		// Token: 0x06001756 RID: 5974 RVA: 0x000082C4 File Offset: 0x000064C4
		public override void Show()
		{
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x000082C6 File Offset: 0x000064C6
		public override void Hide()
		{
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x000082C8 File Offset: 0x000064C8
		protected override void OnRecycle()
		{
		}

		// Token: 0x04000C9D RID: 3229
		private KeyLockType _keyLockType;

		// Token: 0x04000C9E RID: 3230
		private KeyView _keyView;

		// Token: 0x04000C9F RID: 3231
		private LockItem _belongingLockItem;

		// Token: 0x04000CA0 RID: 3232
		private BottleItem _belongingBottleItem;
	}
}
