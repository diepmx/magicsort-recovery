using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x020007B1 RID: 1969
	public class WheelOfFortuneTitle : MonoBehaviour
	{
		// Token: 0x06003EC7 RID: 16071 RVA: 0x00014AB2 File Offset: 0x00012CB2
		public void Initialize()
		{
		}

		// Token: 0x06003EC8 RID: 16072 RVA: 0x00014AB4 File Offset: 0x00012CB4
		private void SetUpperText(string text)
		{
		}

		// Token: 0x06003EC9 RID: 16073 RVA: 0x00014AB6 File Offset: 0x00012CB6
		private void SetLowerText(string text)
		{
		}

		// Token: 0x06003ECA RID: 16074 RVA: 0x00014AB8 File Offset: 0x00012CB8
		private void SetHeaderText()
		{
		}

		// Token: 0x040023E7 RID: 9191
		[SerializeField]
		private List<TextMeshPro> _upperTexts;

		// Token: 0x040023E8 RID: 9192
		[SerializeField]
		private List<TextMeshPro> _lowerTexts;

		// Token: 0x040023E9 RID: 9193
		private string _headerText;
	}
}
