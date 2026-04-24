using System;
using EasyButtons;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001BB RID: 443
	public class SortingOrderChanger : MonoBehaviour
	{
		// Token: 0x06000ADC RID: 2780 RVA: 0x00004645 File Offset: 0x00002845
		[Button]
		public void Change()
		{
		}

		// Token: 0x040005AF RID: 1455
		[SerializeField]
		private int _changeAmount;
	}
}
