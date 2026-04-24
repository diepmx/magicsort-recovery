using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.InLevelSettings.Scripts
{
	// Token: 0x020002FF RID: 767
	public class AutoOpenCloseAccordingToOgPlayStyle : MonoBehaviour
	{
		// Token: 0x06000E1C RID: 3612 RVA: 0x00005541 File Offset: 0x00003741
		private void Awake()
		{
		}

		// Token: 0x04000717 RID: 1815
		[SerializeField]
		private bool _activeOnOgPlayStyle;

		// Token: 0x04000718 RID: 1816
		[SerializeField]
		private bool _activeOnNotOgPlayStyle;
	}
}
