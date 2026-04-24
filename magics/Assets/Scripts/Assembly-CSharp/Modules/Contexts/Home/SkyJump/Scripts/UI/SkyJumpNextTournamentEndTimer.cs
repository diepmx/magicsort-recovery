using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006CA RID: 1738
	public class SkyJumpNextTournamentEndTimer : MonoBehaviour
	{
		// Token: 0x06003666 RID: 13926 RVA: 0x00012261 File Offset: 0x00010461
		private void Awake()
		{
		}

		// Token: 0x06003667 RID: 13927 RVA: 0x00012263 File Offset: 0x00010463
		public void UpdateTimerView()
		{
		}

		// Token: 0x06003668 RID: 13928 RVA: 0x00012265 File Offset: 0x00010465
		private void OnEnable()
		{
		}

		// Token: 0x06003669 RID: 13929 RVA: 0x00012267 File Offset: 0x00010467
		private void OnDisable()
		{
		}

		// Token: 0x0600366A RID: 13930 RVA: 0x00012269 File Offset: 0x00010469
		public void OnDestroy()
		{
		}

		// Token: 0x04001E83 RID: 7811
		[SerializeField]
		private Timer _timer;

		// Token: 0x04001E84 RID: 7812
		private SkyJumpService _service;
	}
}
