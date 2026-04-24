using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006C9 RID: 1737
	public class SkyJumpLobbyButtonTimer : MonoBehaviour
	{
		// Token: 0x06003662 RID: 13922 RVA: 0x00012253 File Offset: 0x00010453
		private void Awake()
		{
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x00012255 File Offset: 0x00010455
		public void UpdateTimerView()
		{
		}

		// Token: 0x06003664 RID: 13924 RVA: 0x00012257 File Offset: 0x00010457
		private void OnEnable()
		{
		}

		// Token: 0x04001E80 RID: 7808
		[SerializeField]
		private Timer _timer;

		// Token: 0x04001E81 RID: 7809
		[SerializeField]
		private TextMeshPro _joinText;

		// Token: 0x04001E82 RID: 7810
		private SkyJumpService _skyJumpService;
	}
}
