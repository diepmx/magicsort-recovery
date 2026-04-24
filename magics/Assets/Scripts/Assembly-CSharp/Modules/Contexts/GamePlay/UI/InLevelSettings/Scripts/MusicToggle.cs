using System;
using Modules.Contexts.Application.Sound.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ToggleNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.InLevelSettings.Scripts
{
	// Token: 0x02000304 RID: 772
	public class MusicToggle : MonoBehaviour
	{
		// Token: 0x06000E2F RID: 3631 RVA: 0x00005585 File Offset: 0x00003785
		public void OnEnable()
		{
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x00005587 File Offset: 0x00003787
		private void OnToggleChanged(bool toggle)
		{
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x00005589 File Offset: 0x00003789
		public void OnDisable()
		{
		}

		// Token: 0x04000735 RID: 1845
		[SerializeField]
		private SimpleToggle _toggle;

		// Token: 0x04000736 RID: 1846
		private SoundService _service;
	}
}
