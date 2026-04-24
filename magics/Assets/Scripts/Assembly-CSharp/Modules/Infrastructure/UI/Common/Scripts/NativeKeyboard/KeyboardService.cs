using System;
using System.Runtime.CompilerServices;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.NativeKeyboard
{
	// Token: 0x02000196 RID: 406
	public class KeyboardService : MonoBehaviour, IService, IInitializable, IDisposable
	{
		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06000A0D RID: 2573 RVA: 0x00004324 File Offset: 0x00002524
		// (remove) Token: 0x06000A0E RID: 2574 RVA: 0x00004326 File Offset: 0x00002526
		public event Action<string> OnInputChanged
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

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06000A0F RID: 2575 RVA: 0x00004328 File Offset: 0x00002528
		// (remove) Token: 0x06000A10 RID: 2576 RVA: 0x0000432A File Offset: 0x0000252A
		public event Action<string> OnInputSubmited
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

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06000A11 RID: 2577 RVA: 0x0000432C File Offset: 0x0000252C
		// (remove) Token: 0x06000A12 RID: 2578 RVA: 0x0000432E File Offset: 0x0000252E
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

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06000A13 RID: 2579 RVA: 0x00004330 File Offset: 0x00002530
		// (remove) Token: 0x06000A14 RID: 2580 RVA: 0x00004332 File Offset: 0x00002532
		public event Action<string> OnInputCanceled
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

		// Token: 0x06000A15 RID: 2581 RVA: 0x00004334 File Offset: 0x00002534
		public void Show(string placeholder, string initial)
		{
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x00004336 File Offset: 0x00002536
		public void Hide()
		{
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x00004338 File Offset: 0x00002538
		public void SetText(string text)
		{
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0000433A File Offset: 0x0000253A
		public void Initialize()
		{
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0000433C File Offset: 0x0000253C
		public void Dispose()
		{
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0000433E File Offset: 0x0000253E
		private void OnTextSubmitted(string text)
		{
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00004340 File Offset: 0x00002540
		private void OnTextChanged(string text)
		{
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x00004342 File Offset: 0x00002542
		private void KeyboardHeightChanged(int height)
		{
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x00004344 File Offset: 0x00002544
		private void KeyboardDismissed()
		{
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x00004346 File Offset: 0x00002546
		private void Update()
		{
		}

		// Token: 0x04000547 RID: 1351
		[SerializeField]
		private IOSKeyboardBridge _iosKeyboardBridge;

		// Token: 0x04000548 RID: 1352
		[SerializeField]
		private AndroidKeyboardBridge _androidKeyboardBridge;

		// Token: 0x04000549 RID: 1353
		private INativeKeyboardBridge _keyboard;

		// Token: 0x0400054A RID: 1354
		private bool _isVisible;
	}
}
