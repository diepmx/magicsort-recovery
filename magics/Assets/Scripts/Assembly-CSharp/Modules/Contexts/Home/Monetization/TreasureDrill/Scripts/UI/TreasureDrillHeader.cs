using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x0200079D RID: 1949
	public class TreasureDrillHeader : MonoBehaviour
	{
		// Token: 0x06003E0D RID: 15885 RVA: 0x00014729 File Offset: 0x00012929
		public void Initialize()
		{
		}

		// Token: 0x06003E0E RID: 15886 RVA: 0x0001472B File Offset: 0x0001292B
		private void SetUpperText(string text)
		{
		}

		// Token: 0x06003E0F RID: 15887 RVA: 0x0001472D File Offset: 0x0001292D
		private void SetLowerText(string text)
		{
		}

		// Token: 0x06003E10 RID: 15888 RVA: 0x0001472F File Offset: 0x0001292F
		private void SetHeaderText()
		{
		}

		// Token: 0x0400235E RID: 9054
		[SerializeField]
		private List<TextMeshPro> _upperTexts;

		// Token: 0x0400235F RID: 9055
		[SerializeField]
		private List<TextMeshPro> _lowerTexts;

		// Token: 0x04002360 RID: 9056
		private string _headerText;
	}
}
