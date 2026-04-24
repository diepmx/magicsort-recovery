using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x0200092C RID: 2348
	public class MagicLabCauldronView : MonoBehaviour
	{
		// Token: 0x06004E4C RID: 20044 RVA: 0x00019901 File Offset: 0x00017B01
		public void SetCauldronType(int stageId)
		{
		}

		// Token: 0x06004E4D RID: 20045 RVA: 0x00019903 File Offset: 0x00017B03
		public void PlayCauldronChange()
		{
		}

		// Token: 0x06004E4E RID: 20046 RVA: 0x00019905 File Offset: 0x00017B05
		public void PlayClaimFx(int stageId)
		{
		}

		// Token: 0x06004E4F RID: 20047 RVA: 0x00019907 File Offset: 0x00017B07
		public void PlayCauldronPourFx()
		{
		}

		// Token: 0x06004E50 RID: 20048 RVA: 0x00019909 File Offset: 0x00017B09
		public void SetHandlePositions(int cauldronType)
		{
		}

		// Token: 0x04002CFB RID: 11515
		[SerializeField]
		private Animation _animation;

		// Token: 0x04002CFC RID: 11516
		[SerializeField]
		private Animation _trailParticleAnimation;

		// Token: 0x04002CFD RID: 11517
		[SerializeField]
		private ParticleSystem _cauldronPourFx;

		// Token: 0x04002CFE RID: 11518
		[SerializeField]
		private SpriteRenderer _cauldronFrontRenderer;

		// Token: 0x04002CFF RID: 11519
		[SerializeField]
		private SpriteRenderer _cauldronBackRenderer;

		// Token: 0x04002D00 RID: 11520
		[SerializeField]
		private Sprite[] _frontCauldrons;

		// Token: 0x04002D01 RID: 11521
		[SerializeField]
		private Sprite[] _backCauldrons;
	}
}
