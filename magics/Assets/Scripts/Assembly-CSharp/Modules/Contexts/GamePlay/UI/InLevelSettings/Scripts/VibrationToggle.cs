using System;
using Modules.Contexts.Application.Vibration.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ToggleNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.InLevelSettings.Scripts
{
	// Token: 0x02000307 RID: 775
	public class VibrationToggle : MonoBehaviour
	{
		// Token: 0x06000E39 RID: 3641 RVA: 0x000055AB File Offset: 0x000037AB
		public void OnEnable()
		{
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x000055AD File Offset: 0x000037AD
		private void OnToggleChanged(bool toggle)
		{
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x000055AF File Offset: 0x000037AF
		public void OnDisable()
		{
		}

		// Token: 0x0400073D RID: 1853
		[SerializeField]
		private SimpleToggle _toggle;

		// Token: 0x0400073E RID: 1854
		private VibrationService _service;
	}
}
