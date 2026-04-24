using System;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006C1 RID: 1729
	public class SkyJumpCloudAnimationView : MonoBehaviour
	{
		// Token: 0x06003630 RID: 13872 RVA: 0x0001217E File Offset: 0x0001037E
		private void Awake()
		{
		}

		// Token: 0x06003631 RID: 13873 RVA: 0x00012180 File Offset: 0x00010380
		private void Update()
		{
		}

		// Token: 0x06003632 RID: 13874 RVA: 0x00012182 File Offset: 0x00010382
		private void WaveMove()
		{
		}

		// Token: 0x04001E5D RID: 7773
		[SerializeField]
		private Transform _startPoint;

		// Token: 0x04001E5E RID: 7774
		[SerializeField]
		private Transform _endPoint;

		// Token: 0x04001E5F RID: 7775
		[SerializeField]
		private float _frequency;

		// Token: 0x04001E60 RID: 7776
		[SerializeField]
		private float _phaseOffset;

		// Token: 0x04001E61 RID: 7777
		private Vector3 _startPosition;

		// Token: 0x04001E62 RID: 7778
		private Vector3 _endPosition;
	}
}
