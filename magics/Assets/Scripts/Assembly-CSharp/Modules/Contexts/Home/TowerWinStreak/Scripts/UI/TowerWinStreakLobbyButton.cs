using System;
using DG.Tweening;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x02000513 RID: 1299
	public class TowerWinStreakLobbyButton : MonoBehaviour
	{
		// Token: 0x060026C8 RID: 9928 RVA: 0x0000D1D5 File Offset: 0x0000B3D5
		private void Awake()
		{
		}

		// Token: 0x060026C9 RID: 9929 RVA: 0x0000D1D7 File Offset: 0x0000B3D7
		private void OnDestroy()
		{
		}

		// Token: 0x060026CA RID: 9930 RVA: 0x0000D1D9 File Offset: 0x0000B3D9
		public void OnEnable()
		{
		}

		// Token: 0x060026CB RID: 9931 RVA: 0x0000D1DB File Offset: 0x0000B3DB
		private void OnButtonClick()
		{
		}

		// Token: 0x060026CC RID: 9932 RVA: 0x0000D1DD File Offset: 0x0000B3DD
		private void UpdateState()
		{
		}

		// Token: 0x060026CD RID: 9933 RVA: 0x0000D1DF File Offset: 0x0000B3DF
		public Tween PlayCollectableAndProgressAnimation()
		{
			return null;
		}

		// Token: 0x060026CE RID: 9934 RVA: 0x0000D1E2 File Offset: 0x0000B3E2
		[Button]
		private Tween PlayProgressAnimation()
		{
			return null;
		}

		// Token: 0x060026CF RID: 9935 RVA: 0x0000D1E5 File Offset: 0x0000B3E5
		private Tween PlayBroomIncreaseAnimation()
		{
			return null;
		}

		// Token: 0x040014BA RID: 5306
		[SerializeField]
		private Button _button;

		// Token: 0x040014BB RID: 5307
		[SerializeField]
		private TowerWinStreakTimer _towerWinStreakTimer;

		// Token: 0x040014BC RID: 5308
		[SerializeField]
		private CircleProgressBar _circleProgressBar;

		// Token: 0x040014BD RID: 5309
		[SerializeField]
		private LobbyIconCollectibleAnimation _lobbyIconCollectibleAnimation;

		// Token: 0x040014BE RID: 5310
		[SerializeField]
		private TowerWinStreakLobbyButtonAnimationConfig _animationConfig;

		// Token: 0x040014BF RID: 5311
		[SerializeField]
		private Transform _broomTransform;

		// Token: 0x040014C0 RID: 5312
		[SerializeField]
		private GameObject _root;

		// Token: 0x040014C1 RID: 5313
		private TowerWinStreakService _service;
	}
}
