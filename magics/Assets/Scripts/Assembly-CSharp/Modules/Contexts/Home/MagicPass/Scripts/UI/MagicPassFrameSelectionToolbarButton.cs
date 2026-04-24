using System;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x020008FB RID: 2299
	public class MagicPassFrameSelectionToolbarButton : MonoBehaviour
	{
		// Token: 0x06004C36 RID: 19510 RVA: 0x00018E7A File Offset: 0x0001707A
		private void OnEnable()
		{
		}

		// Token: 0x06004C37 RID: 19511 RVA: 0x00018E7C File Offset: 0x0001707C
		private void UpdateToolbarButton()
		{
		}

		// Token: 0x04002BB3 RID: 11187
		[SerializeField]
		private ToolbarButton _toolbarButton;

		// Token: 0x04002BB4 RID: 11188
		private const string localization_activate_term = "MagicPassTooltipActivateFrame";
	}
}
