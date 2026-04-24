using System;
using EasyButtons;
using TMPro;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Text
{
	// Token: 0x0200016F RID: 367
	[RequireComponent(typeof(TextMeshPro))]
	public class CurvedText : MonoBehaviour
	{
		// Token: 0x060008C6 RID: 2246 RVA: 0x00003F98 File Offset: 0x00002198
		private void Start()
		{
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x00003F9A File Offset: 0x0000219A
		[Button]
		public void CurveText()
		{
		}

		// Token: 0x040004A3 RID: 1187
		public AnimationCurve curve;

		// Token: 0x040004A4 RID: 1188
		public float curveScale;
	}
}
