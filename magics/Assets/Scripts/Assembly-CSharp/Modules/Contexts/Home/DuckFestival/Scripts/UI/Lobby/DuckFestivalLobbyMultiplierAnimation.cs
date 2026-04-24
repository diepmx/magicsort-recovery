using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Lobby
{
	// Token: 0x02000A3A RID: 2618
	public class DuckFestivalLobbyMultiplierAnimation : MonoBehaviour
	{
		// Token: 0x060058CD RID: 22733 RVA: 0x0001D176 File Offset: 0x0001B376
		[Button]
		public Tween PlayAppear()
		{
			return null;
		}

		// Token: 0x060058CE RID: 22734 RVA: 0x0001D179 File Offset: 0x0001B379
		[Button]
		public Tween PlayDisappear()
		{
			return null;
		}

		// Token: 0x060058CF RID: 22735 RVA: 0x0001D17C File Offset: 0x0001B37C
		private TweenerCore<Color, Color, ColorOptions> PlayFadeAnimation(bool isAppear)
		{
			return null;
		}

		// Token: 0x060058D0 RID: 22736 RVA: 0x0001D17F File Offset: 0x0001B37F
		private void PlayLoops()
		{
		}

		// Token: 0x060058D1 RID: 22737 RVA: 0x0001D181 File Offset: 0x0001B381
		private void CancelLoops()
		{
		}

		// Token: 0x060058D2 RID: 22738 RVA: 0x0001D183 File Offset: 0x0001B383
		public bool GetState()
		{
			return false;
		}

		// Token: 0x060058D3 RID: 22739 RVA: 0x0001D186 File Offset: 0x0001B386
		private void EnsurePositions()
		{
		}

		// Token: 0x040032F9 RID: 13049
		[SerializeField]
		private DuckFestivalLobbyMultiplierAnimationConfig _config;

		// Token: 0x040032FA RID: 13050
		[SerializeField]
		private ParticleSystem _fadeParticle;

		// Token: 0x040032FB RID: 13051
		[SerializeField]
		private Transform _scaleObject;

		// Token: 0x040032FC RID: 13052
		[SerializeField]
		private Transform _movementContainer;

		// Token: 0x040032FD RID: 13053
		private bool _animationState;
	}
}
