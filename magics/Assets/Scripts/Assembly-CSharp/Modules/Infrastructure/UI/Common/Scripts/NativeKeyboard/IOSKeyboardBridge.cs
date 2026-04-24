using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.NativeKeyboard
{
	// Token: 0x02000195 RID: 405
	public class IOSKeyboardBridge : MonoBehaviour, INativeKeyboardBridge
	{
		// Token: 0x1400002A RID: 42
		// (add) Token: 0x060009FA RID: 2554 RVA: 0x000042F6 File Offset: 0x000024F6
		// (remove) Token: 0x060009FB RID: 2555 RVA: 0x000042F8 File Offset: 0x000024F8
		public event Action<string> OnTextChangedEvent
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x060009FC RID: 2556 RVA: 0x000042FA File Offset: 0x000024FA
		// (remove) Token: 0x060009FD RID: 2557 RVA: 0x000042FC File Offset: 0x000024FC
		public event Action<string> OnTextSubmittedEvent
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060009FE RID: 2558 RVA: 0x000042FE File Offset: 0x000024FE
		// (remove) Token: 0x060009FF RID: 2559 RVA: 0x00004300 File Offset: 0x00002500
		public event Action<int> OnKeyboardHeightChangedEvent
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06000A00 RID: 2560 RVA: 0x00004302 File Offset: 0x00002502
		// (remove) Token: 0x06000A01 RID: 2561 RVA: 0x00004304 File Offset: 0x00002504
		public event Action OnKeyboardDismissedEvent
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00004306 File Offset: 0x00002506
		private void Awake()
		{
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00004308 File Offset: 0x00002508
		public void Show(string placeholder, string initial)
		{
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0000430A File Offset: 0x0000250A
		public void Hide()
		{
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0000430C File Offset: 0x0000250C
		public void SetText(string text)
		{
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x0000430E File Offset: 0x0000250E
		public int GetHeight()
		{
			return 0;
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00004311 File Offset: 0x00002511
		public string GetCurrentInput()
		{
			return null;
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x00004314 File Offset: 0x00002514
		public void OnKeyboardHeightChanged(string heightPxStr)
		{
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00004316 File Offset: 0x00002516
		public void OnNativeTextChanged(string text)
		{
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x00004318 File Offset: 0x00002518
		public void OnNativeSend(string text)
		{
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0000431A File Offset: 0x0000251A
		public void DebugPing()
		{
		}

		// Token: 0x04000541 RID: 1345
		private int _currentHeight;

		// Token: 0x04000542 RID: 1346
		private string _currentInput;
	}
}
