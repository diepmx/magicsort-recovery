using System;
using Modules.Contexts.Home.UI.Toolbar.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000901 RID: 2305
	public class MagicPassNameStyleSelectionToolbarButton : MonoBehaviour
	{
		// Token: 0x06004C66 RID: 19558 RVA: 0x00018F83 File Offset: 0x00017183
		private void OnEnable()
		{
		}

		// Token: 0x06004C67 RID: 19559 RVA: 0x00018F85 File Offset: 0x00017185
		private void UpdateToolbarButton()
		{
		}

		// Token: 0x04002BE3 RID: 11235
		[SerializeField]
		private ToolbarButton _toolbarButton;

		// Token: 0x04002BE4 RID: 11236
		private const string localization_activate_term = "MagicPassTooltipActivateName";
	}
}
