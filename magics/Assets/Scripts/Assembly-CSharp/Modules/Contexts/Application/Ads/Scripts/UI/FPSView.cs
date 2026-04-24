using System;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Application.Ads.Scripts.UI
{
	// Token: 0x02000C24 RID: 3108
	public class FPSView : MonoBehaviour
	{
		// Token: 0x06006D54 RID: 27988 RVA: 0x00023124 File Offset: 0x00021324
		public void Update()
		{
		}

		// Token: 0x04003E8C RID: 16012
		private const float _frameRatio1ThatCountsAsSpike = 55f;

		// Token: 0x04003E8D RID: 16013
		public float _deltaTime1;

		// Token: 0x04003E8E RID: 16014
		public int _spikeCount1;

		// Token: 0x04003E8F RID: 16015
		[SerializeField]
		private TextMeshPro _textMeshForSpike1;

		// Token: 0x04003E90 RID: 16016
		private const float _frameRatio2ThatCountsAsSpike = 45f;

		// Token: 0x04003E91 RID: 16017
		public float _deltaTime2;

		// Token: 0x04003E92 RID: 16018
		public int _spikeCount2;

		// Token: 0x04003E93 RID: 16019
		[SerializeField]
		private TextMeshPro _textMeshForSpike2;

		// Token: 0x04003E94 RID: 16020
		[SerializeField]
		private TextMeshPro _textElapsedTime;

		// Token: 0x04003E95 RID: 16021
		private float _timeElapsed;
	}
}
