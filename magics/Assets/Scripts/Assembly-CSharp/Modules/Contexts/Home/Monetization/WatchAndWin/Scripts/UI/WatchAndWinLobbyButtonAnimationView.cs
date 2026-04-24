using System;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.UI
{
	// Token: 0x02000781 RID: 1921
	public class WatchAndWinLobbyButtonAnimationView : MonoBehaviour
	{
		// Token: 0x06003CBC RID: 15548 RVA: 0x00013FE9 File Offset: 0x000121E9
		private void Awake()
		{
		}

		// Token: 0x06003CBD RID: 15549 RVA: 0x00013FEB File Offset: 0x000121EB
		private void OnEnable()
		{
		}

		// Token: 0x06003CBE RID: 15550 RVA: 0x00013FED File Offset: 0x000121ED
		private void Update()
		{
		}

		// Token: 0x06003CBF RID: 15551 RVA: 0x00013FEF File Offset: 0x000121EF
		private void PlayAnimation()
		{
		}

		// Token: 0x040022D0 RID: 8912
		[SerializeField]
		private Transform _body;

		// Token: 0x040022D1 RID: 8913
		[SerializeField]
		private Animation _animation;

		// Token: 0x040022D2 RID: 8914
		[SerializeField]
		private float _animInterval;

		// Token: 0x040022D3 RID: 8915
		private float _timeSinceLastAnimation;

		// Token: 0x040022D4 RID: 8916
		private Vector3 _initialPosition;
	}
}
