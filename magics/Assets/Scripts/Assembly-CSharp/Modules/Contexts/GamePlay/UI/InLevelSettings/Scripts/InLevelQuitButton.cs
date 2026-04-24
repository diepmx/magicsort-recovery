using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.InLevelSettings.Scripts
{
	// Token: 0x02000300 RID: 768
	public class InLevelQuitButton : MonoBehaviour
	{
		// Token: 0x06000E1E RID: 3614 RVA: 0x0000554B File Offset: 0x0000374B
		private void Awake()
		{
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0000554D File Offset: 0x0000374D
		private void OnQuitFromLevelButtonDown()
		{
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0000554F File Offset: 0x0000374F
		public void OnDestroy()
		{
		}

		// Token: 0x04000719 RID: 1817
		[SerializeField]
		private Button _button;

		// Token: 0x0400071A RID: 1818
		[SerializeField]
		private InLevelSettingsButton _inLevelSettingsButton;
	}
}
