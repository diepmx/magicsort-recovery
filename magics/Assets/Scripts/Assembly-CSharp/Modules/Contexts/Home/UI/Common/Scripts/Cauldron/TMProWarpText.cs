using System;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts.Cauldron
{
	// Token: 0x02000714 RID: 1812
	[ExecuteAlways]
	public class TMProWarpText : MonoBehaviour
	{
		// Token: 0x060038F9 RID: 14585 RVA: 0x00012DD0 File Offset: 0x00010FD0
		private void Reset()
		{
		}

		// Token: 0x060038FA RID: 14586 RVA: 0x00012DD2 File Offset: 0x00010FD2
		private void Awake()
		{
		}

		// Token: 0x060038FB RID: 14587 RVA: 0x00012DD4 File Offset: 0x00010FD4
		private void OnEnable()
		{
		}

		// Token: 0x060038FC RID: 14588 RVA: 0x00012DD6 File Offset: 0x00010FD6
		private void OnDisable()
		{
		}

		// Token: 0x060038FD RID: 14589 RVA: 0x00012DD8 File Offset: 0x00010FD8
		private void ReactToTextChanged(UnityEngine.Object obj)
		{
		}

		// Token: 0x060038FE RID: 14590 RVA: 0x00012DDA File Offset: 0x00010FDA
		private void WarpText()
		{
		}

		// Token: 0x0400206D RID: 8301
		[SerializeField]
		private TMP_Text text;

		// Token: 0x0400206E RID: 8302
		public AnimationCurve vertexCurve;

		// Token: 0x0400206F RID: 8303
		public float yCurveScaling;

		// Token: 0x04002070 RID: 8304
		private bool isForceUpdatingMesh;
	}
}
