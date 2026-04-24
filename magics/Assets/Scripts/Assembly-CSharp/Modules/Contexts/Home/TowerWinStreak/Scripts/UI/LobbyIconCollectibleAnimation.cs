using System;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x02000501 RID: 1281
	public class LobbyIconCollectibleAnimation : MonoBehaviour
	{
		// Token: 0x060025B3 RID: 9651 RVA: 0x0000CC17 File Offset: 0x0000AE17
		private void Awake()
		{
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x0000CC19 File Offset: 0x0000AE19
		[Button]
		private void CachePathPoints()
		{
		}

		// Token: 0x060025B5 RID: 9653 RVA: 0x0000CC1B File Offset: 0x0000AE1B
		[Button]
		public Sequence PlayAnimation(bool playHaptic = false)
		{
			return null;
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x0000CC1E File Offset: 0x0000AE1E
		private Tween LobbyIconAnimation()
		{
			return null;
		}

		// Token: 0x04001423 RID: 5155
		[SerializeField]
		private Transform _lobbyButtonTransform;

		// Token: 0x04001424 RID: 5156
		[SerializeField]
		private LobbyIconCollectibleAnimationConfig _animationConfig;

		// Token: 0x04001425 RID: 5157
		[SerializeField]
		private ParticleSystem _onCurrencyArrivedParticleSystem;

		// Token: 0x04001426 RID: 5158
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04001427 RID: 5159
		[SerializeField]
		private Transform[] _pathTransforms;

		// Token: 0x04001428 RID: 5160
		[SerializeField]
		private Vector3[] _pathPoints;

		// Token: 0x04001429 RID: 5161
		[SerializeField]
		private Vector3 _lobbyIconInitialScale;
	}
}
