using System;
using Modules.Contexts.Application.Sound.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ToggleNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.InLevelSettings.Scripts
{
	// Token: 0x02000305 RID: 773
	public class SoundToggle : MonoBehaviour
	{
		// Token: 0x06000E33 RID: 3635 RVA: 0x00005593 File Offset: 0x00003793
		public void OnEnable()
		{
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x00005595 File Offset: 0x00003795
		private void OnSoundToggleChanged(bool toggle)
		{
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x00005597 File Offset: 0x00003797
		public void OnDisable()
		{
		}

		// Token: 0x04000737 RID: 1847
		[SerializeField]
		private SimpleToggle _soundToggle;

		// Token: 0x04000738 RID: 1848
		private SoundService _soundService;
	}
}
