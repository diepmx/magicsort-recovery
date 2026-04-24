using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B0E RID: 2830
	public class BroomStreakLobbyButton : MonoBehaviour
	{
		// Token: 0x06006162 RID: 24930 RVA: 0x0001FCDB File Offset: 0x0001DEDB
		private void Awake()
		{
		}

		// Token: 0x06006163 RID: 24931 RVA: 0x0001FCDD File Offset: 0x0001DEDD
		private void OnDestroy()
		{
		}

		// Token: 0x06006164 RID: 24932 RVA: 0x0001FCDF File Offset: 0x0001DEDF
		public void OnEnable()
		{
		}

		// Token: 0x06006165 RID: 24933 RVA: 0x0001FCE1 File Offset: 0x0001DEE1
		private void OnButtonClick()
		{
		}

		// Token: 0x06006166 RID: 24934 RVA: 0x0001FCE3 File Offset: 0x0001DEE3
		private void UpdateState()
		{
		}

		// Token: 0x06006167 RID: 24935 RVA: 0x0001FCE5 File Offset: 0x0001DEE5
		public Tween PlayCollectableAndProgressAnimation()
		{
			return null;
		}

		// Token: 0x06006168 RID: 24936 RVA: 0x0001FCE8 File Offset: 0x0001DEE8
		[Button]
		private Tween PlayProgressAnimation()
		{
			return null;
		}

		// Token: 0x04003834 RID: 14388
		[SerializeField]
		private Button _button;

		// Token: 0x04003835 RID: 14389
		[SerializeField]
		private BroomStreakTimer _BroomStreakTimer;

		// Token: 0x04003836 RID: 14390
		[SerializeField]
		private CircleProgressBar _broomStreakCircleProgressBar;

		// Token: 0x04003837 RID: 14391
		[SerializeField]
		private LobbyIconCollectibleAnimation _lobbyIconCollectibleAnimation;

		// Token: 0x04003838 RID: 14392
		[SerializeField]
		private TowerWinStreakLobbyButtonAnimationConfig _animationConfig;

		// Token: 0x04003839 RID: 14393
		[SerializeField]
		private GameObject _root;

		// Token: 0x0400383A RID: 14394
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x0400383B RID: 14395
		private BroomStreakService _service;
	}
}
