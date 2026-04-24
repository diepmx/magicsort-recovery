using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Contexts.Home.UI.SwipeMenu.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Common.Scripts
{
	// Token: 0x02000A68 RID: 2664
	public class HomeIdleDetectionManager : MonoBehaviour
	{
		// Token: 0x06005A55 RID: 23125 RVA: 0x0001D8ED File Offset: 0x0001BAED
		private void InitializeInternal()
		{
		}

		// Token: 0x06005A56 RID: 23126 RVA: 0x0002A5C4 File Offset: 0x000287C4
		private PlayerIdleState GetPlayerIdleState()
		{
			return PlayerIdleState.Uninitialized;
		}

		// Token: 0x06005A57 RID: 23127 RVA: 0x0001D8EF File Offset: 0x0001BAEF
		public void SetSwipePageManager(SwipePageManager swipePageManager)
		{
		}

		// Token: 0x06005A58 RID: 23128 RVA: 0x0001D8F1 File Offset: 0x0001BAF1
		public void SetReturnToHomeSequenceService(ReturnToHomeSequenceService returnToHomeSequenceService)
		{
		}

		// Token: 0x06005A59 RID: 23129 RVA: 0x0001D8F3 File Offset: 0x0001BAF3
		private void CheckInitializationComplete()
		{
		}

		// Token: 0x06005A5A RID: 23130 RVA: 0x0001D8F5 File Offset: 0x0001BAF5
		public Task WaitForPlayerToBeIdle()
		{
			return null;
		}

		// Token: 0x040033CF RID: 13263
		private List<IHomeIdleInterrupter> _playerInterrupts;

		// Token: 0x040033D0 RID: 13264
		private SwipePageManager _swipePageManager;

		// Token: 0x040033D1 RID: 13265
		private ReturnToHomeSequenceService _returnToHomeSequenceService;

		// Token: 0x040033D2 RID: 13266
		private bool _isInitialized;
	}
}
