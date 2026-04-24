using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.Common.Scripts
{
	// Token: 0x02000325 RID: 805
	public class LevelFailButton : MonoBehaviour
	{
		// Token: 0x06000F33 RID: 3891 RVA: 0x00005890 File Offset: 0x00003A90
		public void Awake()
		{
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00005892 File Offset: 0x00003A92
		private void LevelLose()
		{
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x00005894 File Offset: 0x00003A94
		public void OnDestroy()
		{
		}

		// Token: 0x0400084D RID: 2125
		[SerializeField]
		private Button _button;
	}
}
