using System;
using UnityEngine;

namespace Modules.Contexts.Home.Journey.Scripts.UI
{
	// Token: 0x02000975 RID: 2421
	public class ShakeableTransform : MonoBehaviour
	{
		// Token: 0x0600508D RID: 20621 RVA: 0x0001A33F File Offset: 0x0001853F
		private void Awake()
		{
		}

		// Token: 0x0600508E RID: 20622 RVA: 0x0001A341 File Offset: 0x00018541
		private void Update()
		{
		}

		// Token: 0x04002E71 RID: 11889
		[SerializeField]
		private Vector3 maximumTranslationShake;

		// Token: 0x04002E72 RID: 11890
		[SerializeField]
		private Vector3 maximumAngularShake;

		// Token: 0x04002E73 RID: 11891
		[SerializeField]
		private float frequency;

		// Token: 0x04002E74 RID: 11892
		[SerializeField]
		private float traumaExponent;

		// Token: 0x04002E75 RID: 11893
		public float Trauma;

		// Token: 0x04002E76 RID: 11894
		private float seed;
	}
}
