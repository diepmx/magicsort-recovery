using System;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B10 RID: 2832
	public class BroomstreakLobbyIconCollectibleAnimation : MonoBehaviour
	{
		// Token: 0x0600617C RID: 24956 RVA: 0x0001FD83 File Offset: 0x0001DF83
		private void Awake()
		{
		}

		// Token: 0x0600617D RID: 24957 RVA: 0x0001FD85 File Offset: 0x0001DF85
		[Button]
		private void CachePathPoints()
		{
		}

		// Token: 0x0600617E RID: 24958 RVA: 0x0001FD87 File Offset: 0x0001DF87
		[Button]
		public Sequence PlayAnimation()
		{
			return null;
		}

		// Token: 0x0600617F RID: 24959 RVA: 0x0001FD8A File Offset: 0x0001DF8A
		private Tween LobbyIconAnimation()
		{
			return null;
		}

		// Token: 0x04003846 RID: 14406
		[SerializeField]
		private Transform _lobbyButtonTransform;

		// Token: 0x04003847 RID: 14407
		[SerializeField]
		private LobbyIconCollectibleAnimationConfig _animationConfig;

		// Token: 0x04003848 RID: 14408
		[SerializeField]
		private ParticleSystem _onCurrencyArrivedParticleSystem;

		// Token: 0x04003849 RID: 14409
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x0400384A RID: 14410
		[SerializeField]
		private Transform[] _pathTransforms;

		// Token: 0x0400384B RID: 14411
		[SerializeField]
		private Vector3[] _pathPoints;

		// Token: 0x0400384C RID: 14412
		[SerializeField]
		private Vector3 _lobbyIconInitialScale;
	}
}
