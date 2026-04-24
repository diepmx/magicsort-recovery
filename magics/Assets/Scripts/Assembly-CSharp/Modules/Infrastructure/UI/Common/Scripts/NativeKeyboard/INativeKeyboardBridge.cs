using System;

namespace Modules.Infrastructure.UI.Common.Scripts.NativeKeyboard
{
	// Token: 0x02000194 RID: 404
	public interface INativeKeyboardBridge
	{
		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060009EF RID: 2543
		// (remove) Token: 0x060009F0 RID: 2544
		event Action<string> OnTextChangedEvent;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060009F1 RID: 2545
		// (remove) Token: 0x060009F2 RID: 2546
		event Action<string> OnTextSubmittedEvent;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x060009F3 RID: 2547
		// (remove) Token: 0x060009F4 RID: 2548
		event Action<int> OnKeyboardHeightChangedEvent;

		// Token: 0x060009F5 RID: 2549
		void Show(string placeholder, string initial);

		// Token: 0x060009F6 RID: 2550
		void Hide();

		// Token: 0x060009F7 RID: 2551
		void SetText(string text);

		// Token: 0x060009F8 RID: 2552
		int GetHeight();

		// Token: 0x060009F9 RID: 2553
		string GetCurrentInput();
	}
}
