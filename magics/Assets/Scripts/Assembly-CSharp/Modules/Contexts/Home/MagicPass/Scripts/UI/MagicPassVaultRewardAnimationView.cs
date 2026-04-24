using System;
using Modules.Contexts.Application.Sound.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x0200090B RID: 2315
	public class MagicPassVaultRewardAnimationView : MonoBehaviour
	{
		// Token: 0x06004CD9 RID: 19673 RVA: 0x000190B1 File Offset: 0x000172B1
		public void Initialize(int vaultCoinAmount)
		{
		}

		// Token: 0x06004CDA RID: 19674 RVA: 0x000190B3 File Offset: 0x000172B3
		public void PlayCoinParticle()
		{
		}

		// Token: 0x06004CDB RID: 19675 RVA: 0x000190B5 File Offset: 0x000172B5
		public void PlayCoinShineParticle()
		{
		}

		// Token: 0x06004CDC RID: 19676 RVA: 0x000190B7 File Offset: 0x000172B7
		public void PlayCoinFontParticle()
		{
		}

		// Token: 0x06004CDD RID: 19677 RVA: 0x000190B9 File Offset: 0x000172B9
		private void PlayParticle(ParticleSystem particleSystem)
		{
		}

		// Token: 0x06004CDE RID: 19678 RVA: 0x000190BB File Offset: 0x000172BB
		public void PlayCoinTextAnimation()
		{
		}

		// Token: 0x06004CDF RID: 19679 RVA: 0x000190BD File Offset: 0x000172BD
		public void PlayAudioClip(SoundType soundType)
		{
		}

		// Token: 0x04002C4E RID: 11342
		[SerializeField]
		private ParticleSystem _coinParticle;

		// Token: 0x04002C4F RID: 11343
		[SerializeField]
		private ParticleSystem _coinShineParticle;

		// Token: 0x04002C50 RID: 11344
		[SerializeField]
		private ParticleSystem _coinFontParticle;

		// Token: 0x04002C51 RID: 11345
		[SerializeField]
		private TextMeshPro _coinText;

		// Token: 0x04002C52 RID: 11346
		[SerializeField]
		private float _coinAnimationDuration;

		// Token: 0x04002C53 RID: 11347
		private int _vaultCoinAmount;
	}
}
