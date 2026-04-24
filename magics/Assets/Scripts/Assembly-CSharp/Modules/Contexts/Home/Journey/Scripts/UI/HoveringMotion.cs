using System;
using UnityEngine;

namespace Modules.Contexts.Home.Journey.Scripts.UI
{
	// Token: 0x02000964 RID: 2404
	public class HoveringMotion : MonoBehaviour
	{
		// Token: 0x0600501A RID: 20506 RVA: 0x0001A1E1 File Offset: 0x000183E1
		private void Awake()
		{
		}

		// Token: 0x0600501B RID: 20507 RVA: 0x0001A1E3 File Offset: 0x000183E3
		private void Update()
		{
		}

		// Token: 0x04002E00 RID: 11776
		[SerializeField]
		private float _offsetZ;

		// Token: 0x04002E01 RID: 11777
		[SerializeField]
		private float _offsetY;

		// Token: 0x04002E02 RID: 11778
		[SerializeField]
		private float _offsetX;

		// Token: 0x04002E03 RID: 11779
		[SerializeField]
		private float _rateZ;

		// Token: 0x04002E04 RID: 11780
		[SerializeField]
		private float _rateY;

		// Token: 0x04002E05 RID: 11781
		[SerializeField]
		private float _rateX;

		// Token: 0x04002E06 RID: 11782
		[SerializeField]
		private float _radiusZ;

		// Token: 0x04002E07 RID: 11783
		[SerializeField]
		private float _radiusY;

		// Token: 0x04002E08 RID: 11784
		[SerializeField]
		private float _radiusX;

		// Token: 0x04002E09 RID: 11785
		[SerializeField]
		private float _rotationMultiplier;

		// Token: 0x04002E0A RID: 11786
		private Vector3 _basePosition;

		// Token: 0x04002E0B RID: 11787
		private Quaternion _baseRotation;
	}
}
