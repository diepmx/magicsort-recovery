using System;
using System.Runtime.CompilerServices;

namespace Modules.Infrastructure.UI.Common.Scripts.NativeKeyboard
{
	// Token: 0x02000193 RID: 403
	public class EditorKeyboard : INativeKeyboardBridge
	{
		// Token: 0x14000023 RID: 35
		// (add) Token: 0x060009E1 RID: 2529 RVA: 0x000042D2 File Offset: 0x000024D2
		// (remove) Token: 0x060009E2 RID: 2530 RVA: 0x000042D4 File Offset: 0x000024D4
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

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x060009E3 RID: 2531 RVA: 0x000042D6 File Offset: 0x000024D6
		// (remove) Token: 0x060009E4 RID: 2532 RVA: 0x000042D8 File Offset: 0x000024D8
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

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x060009E5 RID: 2533 RVA: 0x000042DA File Offset: 0x000024DA
		// (remove) Token: 0x060009E6 RID: 2534 RVA: 0x000042DC File Offset: 0x000024DC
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

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x060009E7 RID: 2535 RVA: 0x000042DE File Offset: 0x000024DE
		// (remove) Token: 0x060009E8 RID: 2536 RVA: 0x000042E0 File Offset: 0x000024E0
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

		// Token: 0x060009E9 RID: 2537 RVA: 0x000042E2 File Offset: 0x000024E2
		public void Show(string placeholder, string initial)
		{
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x000042E4 File Offset: 0x000024E4
		public void Hide()
		{
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x000042E6 File Offset: 0x000024E6
		public void SetText(string text)
		{
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x000042E8 File Offset: 0x000024E8
		public int GetHeight()
		{
			return 0;
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x000042EB File Offset: 0x000024EB
		public string GetCurrentInput()
		{
			return null;
		}
	}
}
