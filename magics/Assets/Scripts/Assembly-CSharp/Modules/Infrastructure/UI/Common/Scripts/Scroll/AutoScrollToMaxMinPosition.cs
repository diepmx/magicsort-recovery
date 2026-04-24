using System;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Scroll
{
	// Token: 0x02000171 RID: 369
	public class AutoScrollToMaxMinPosition : MonoBehaviour
	{
		// Token: 0x060008C9 RID: 2249 RVA: 0x00003FA4 File Offset: 0x000021A4
		private void Awake()
		{
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x00003FA6 File Offset: 0x000021A6
		private void OnDrag()
		{
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00003FA8 File Offset: 0x000021A8
		private void Show()
		{
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00003FAA File Offset: 0x000021AA
		public void Update()
		{
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00003FAC File Offset: 0x000021AC
		private void HideSlowly()
		{
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00003FAE File Offset: 0x000021AE
		private void Hide()
		{
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x00003FB0 File Offset: 0x000021B0
		private void OnDestroy()
		{
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00003FB2 File Offset: 0x000021B2
		public void OnButtonClick()
		{
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x00003FB4 File Offset: 0x000021B4
		private void MoveToTop()
		{
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x00003FB6 File Offset: 0x000021B6
		private void MoveToBottom()
		{
		}

		// Token: 0x040004A8 RID: 1192
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x040004A9 RID: 1193
		[SerializeField]
		private Button _button;

		// Token: 0x040004AA RID: 1194
		[SerializeField]
		private ScrollViewAdapter _scrollViewAdapter;

		// Token: 0x040004AB RID: 1195
		[SerializeField]
		private ButtonDirection _buttonDirection;

		// Token: 0x040004AC RID: 1196
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x040004AD RID: 1197
		[SerializeField]
		private TextMeshPro _textMeshPro;

		// Token: 0x040004AE RID: 1198
		private bool _isShowing;

		// Token: 0x040004AF RID: 1199
		private float _remainingDuration;

		// Token: 0x040004B0 RID: 1200
		private float _showDuration;

		// Token: 0x040004B1 RID: 1201
		private Color _initialSpriteRendererColor;

		// Token: 0x040004B2 RID: 1202
		private Color _initialTextColor;

		// Token: 0x040004B3 RID: 1203
		private Tween _spriteRendererTween;

		// Token: 0x040004B4 RID: 1204
		private Tween _textMeshProTween;
	}
}
