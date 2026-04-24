using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using TMPro;
using UnityEngine;

namespace Modules.Infrastructure.Utils
{
	// Token: 0x020000BB RID: 187
	public class TextSequenceAnimator : MonoBehaviour
	{
		// Token: 0x060004E6 RID: 1254 RVA: 0x000031FA File Offset: 0x000013FA
		public void ToggleTexts(bool toggle)
		{
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x000031FC File Offset: 0x000013FC
		[Button]
		public void SetText(string text, TextSequenceFontType fontType)
		{
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x000031FE File Offset: 0x000013FE
		public Sequence MoveAndScale()
		{
			return null;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00003201 File Offset: 0x00001401
		private void WarpText(TextMeshPro textMesh, int textLength)
		{
		}

		// Token: 0x04000295 RID: 661
		[SerializeField]
		private TextSequenceAnimationConfig _textSequenceAnimationConfig;

		// Token: 0x04000296 RID: 662
		[SerializeField]
		private AnimationCurve _vertexCurve;

		// Token: 0x04000297 RID: 663
		[SerializeField]
		private float _yCurveScalingMax;

		// Token: 0x04000298 RID: 664
		[SerializeField]
		private float _yCurveScalingMin;

		// Token: 0x04000299 RID: 665
		[SerializeField]
		private List<TextSequenceFonts> _textSequenceFonts;

		// Token: 0x0400029A RID: 666
		private List<TextMeshPro> _activeTextMeshes;
	}
}
