using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A87 RID: 2695
	public class CollectionBonusChestPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06005B94 RID: 23444 RVA: 0x0001DEC2 File Offset: 0x0001C0C2
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005B95 RID: 23445 RVA: 0x0001DEC4 File Offset: 0x0001C0C4
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005B96 RID: 23446 RVA: 0x0001DEC7 File Offset: 0x0001C0C7
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005B97 RID: 23447 RVA: 0x0001DECA File Offset: 0x0001C0CA
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x040034C1 RID: 13505
		[SerializeField]
		private TextMeshPro _starCountText;

		// Token: 0x040034C2 RID: 13506
		[SerializeField]
		private List<CollectionBonusChestBuyButton> _chestButtons;

		// Token: 0x040034C3 RID: 13507
		[SerializeField]
		private List<ToolbarButton> _toolbarButtons;

		// Token: 0x040034C4 RID: 13508
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
