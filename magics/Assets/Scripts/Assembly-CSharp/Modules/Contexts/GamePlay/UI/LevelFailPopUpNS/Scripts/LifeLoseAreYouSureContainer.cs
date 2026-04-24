using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Inventory.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts
{
	// Token: 0x020002FD RID: 765
	public class LifeLoseAreYouSureContainer : AreYouSureContainer
	{
		// Token: 0x06000E11 RID: 3601 RVA: 0x0000551D File Offset: 0x0000371D
		public override void Initialize()
		{
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x0000551F File Offset: 0x0000371F
		public override bool ShouldShow()
		{
			return false;
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x00005522 File Offset: 0x00003722
		public override Task<bool> Show()
		{
			return null;
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x00005525 File Offset: 0x00003725
		public override void Hide()
		{
		}

		// Token: 0x04000713 RID: 1811
		private InventoryService _inventoryService;

		// Token: 0x04000714 RID: 1812
		[SerializeField]
		private HeartBeatAnimationView _heartBeatAnimationView;
	}
}
