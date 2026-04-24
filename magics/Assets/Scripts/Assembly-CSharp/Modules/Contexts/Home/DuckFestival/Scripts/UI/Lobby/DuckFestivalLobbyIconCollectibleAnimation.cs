using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Lobby
{
	// Token: 0x02000A39 RID: 2617
	public class DuckFestivalLobbyIconCollectibleAnimation : MonoBehaviour
	{
		// Token: 0x060058C6 RID: 22726 RVA: 0x0001D160 File Offset: 0x0001B360
		private void Awake()
		{
		}

		// Token: 0x060058C7 RID: 22727 RVA: 0x0001D162 File Offset: 0x0001B362
		[Button]
		private void CachePathPoints()
		{
		}

		// Token: 0x060058C8 RID: 22728 RVA: 0x0001D164 File Offset: 0x0001B364
		[Button]
		public Sequence PlayAnimation()
		{
			return null;
		}

		// Token: 0x060058C9 RID: 22729 RVA: 0x0001D167 File Offset: 0x0001B367
		private Tween LobbyIconAnimation()
		{
			return null;
		}

		// Token: 0x040032F2 RID: 13042
		[SerializeField]
		private Transform _lobbyButtonTransform;

		// Token: 0x040032F3 RID: 13043
		[SerializeField]
		private LobbyIconCollectibleAnimationConfig _animationConfig;

		// Token: 0x040032F4 RID: 13044
		[SerializeField]
		private ParticleSystem _onCurrencyArrivedParticleSystem;

		// Token: 0x040032F5 RID: 13045
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x040032F6 RID: 13046
		[SerializeField]
		private Transform[] _pathTransforms;

		// Token: 0x040032F7 RID: 13047
		[SerializeField]
		private Vector3[] _pathPoints;

		// Token: 0x040032F8 RID: 13048
		[SerializeField]
		private Vector3 _lobbyIconInitialScale;
	}
}
