using System;
using Modules.Contexts.Application.Inventory.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Boosters.Scripts
{
	// Token: 0x020003BF RID: 959
	public class FourthInGameBoosterView : MonoBehaviour
	{
		// Token: 0x06001566 RID: 5478 RVA: 0x000077EA File Offset: 0x000059EA
		private void OnEnable()
		{
		}

		// Token: 0x04000B85 RID: 2949
		[SerializeField]
		private GameObject _revealParent;

		// Token: 0x04000B86 RID: 2950
		[SerializeField]
		private GameObject _megaShuffleParent;

		// Token: 0x04000B87 RID: 2951
		[SerializeField]
		private GameObject _3boosterParent;

		// Token: 0x04000B88 RID: 2952
		[SerializeField]
		private GameObject _4boosterParent;

		// Token: 0x04000B89 RID: 2953
		[SerializeField]
		private CurrencyType _currencyType;
	}
}
