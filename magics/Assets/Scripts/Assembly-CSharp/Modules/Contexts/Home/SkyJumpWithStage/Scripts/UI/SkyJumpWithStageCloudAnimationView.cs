using System;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x0200068A RID: 1674
	public class SkyJumpWithStageCloudAnimationView : MonoBehaviour
	{
		// Token: 0x06003356 RID: 13142 RVA: 0x00011119 File Offset: 0x0000F319
		private void Awake()
		{
		}

		// Token: 0x06003357 RID: 13143 RVA: 0x0001111B File Offset: 0x0000F31B
		private void Update()
		{
		}

		// Token: 0x06003358 RID: 13144 RVA: 0x0001111D File Offset: 0x0000F31D
		private void WaveMove()
		{
		}

		// Token: 0x04001CD4 RID: 7380
		[SerializeField]
		private Transform _startPoint;

		// Token: 0x04001CD5 RID: 7381
		[SerializeField]
		private Transform _endPoint;

		// Token: 0x04001CD6 RID: 7382
		[SerializeField]
		private float _frequency;

		// Token: 0x04001CD7 RID: 7383
		[SerializeField]
		private float _phaseOffset;

		// Token: 0x04001CD8 RID: 7384
		private Vector3 _startPosition;

		// Token: 0x04001CD9 RID: 7385
		private Vector3 _endPosition;
	}
}
