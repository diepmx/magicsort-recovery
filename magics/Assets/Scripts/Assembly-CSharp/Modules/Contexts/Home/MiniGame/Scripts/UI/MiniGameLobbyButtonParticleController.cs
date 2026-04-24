using System;
using Modules.Contexts.Home.UI.SwipeMenu.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI
{
	// Token: 0x02000849 RID: 2121
	public class MiniGameLobbyButtonParticleController : MonoBehaviour
	{
		// Token: 0x06004470 RID: 17520 RVA: 0x00016866 File Offset: 0x00014A66
		private void OnEnable()
		{
		}

		// Token: 0x06004471 RID: 17521 RVA: 0x00016868 File Offset: 0x00014A68
		private void OnDisable()
		{
		}

		// Token: 0x06004472 RID: 17522 RVA: 0x0001686A File Offset: 0x00014A6A
		private void OnPeekToPage(PageType pageType)
		{
		}

		// Token: 0x06004473 RID: 17523 RVA: 0x0001686C File Offset: 0x00014A6C
		private void OnNavigationPageButtonClicked(PageType pageType)
		{
		}

		// Token: 0x06004474 RID: 17524 RVA: 0x0001686E File Offset: 0x00014A6E
		private void OnSwipeToPageSignal(PageType pageType)
		{
		}

		// Token: 0x06004475 RID: 17525 RVA: 0x00016870 File Offset: 0x00014A70
		private void OnSwipeScreenToIndex(PageType pageType)
		{
		}

		// Token: 0x06004476 RID: 17526 RVA: 0x00016872 File Offset: 0x00014A72
		public void PlayWaterParticle1()
		{
		}

		// Token: 0x06004477 RID: 17527 RVA: 0x00016874 File Offset: 0x00014A74
		public void PlayWaterParticle2()
		{
		}

		// Token: 0x06004478 RID: 17528 RVA: 0x00016876 File Offset: 0x00014A76
		public void PlayWaterParticle3()
		{
		}

		// Token: 0x06004479 RID: 17529 RVA: 0x00016878 File Offset: 0x00014A78
		private void PlayWaterParticle(ParticleSystem particle)
		{
		}

		// Token: 0x0600447A RID: 17530 RVA: 0x0001687A File Offset: 0x00014A7A
		private void StopWaterParticles()
		{
		}

		// Token: 0x0400270F RID: 9999
		[SerializeField]
		private ParticleSystem _waterParticle1;

		// Token: 0x04002710 RID: 10000
		[SerializeField]
		private ParticleSystem _waterParticle2;

		// Token: 0x04002711 RID: 10001
		[SerializeField]
		private ParticleSystem _waterParticle3;

		// Token: 0x04002712 RID: 10002
		private bool _canPlayParticle;
	}
}
