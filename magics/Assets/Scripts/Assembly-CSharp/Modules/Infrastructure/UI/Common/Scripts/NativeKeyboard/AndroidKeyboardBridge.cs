using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.NativeKeyboard
{
	// Token: 0x02000192 RID: 402
	public class AndroidKeyboardBridge : MonoBehaviour, INativeKeyboardBridge
	{
		// Token: 0x060009CD RID: 2509 RVA: 0x000042A2 File Offset: 0x000024A2
		private void Awake()
		{
		}

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x060009CE RID: 2510 RVA: 0x000042A4 File Offset: 0x000024A4
		// (remove) Token: 0x060009CF RID: 2511 RVA: 0x000042A6 File Offset: 0x000024A6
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

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x060009D0 RID: 2512 RVA: 0x000042A8 File Offset: 0x000024A8
		// (remove) Token: 0x060009D1 RID: 2513 RVA: 0x000042AA File Offset: 0x000024AA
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

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x060009D2 RID: 2514 RVA: 0x000042AC File Offset: 0x000024AC
		// (remove) Token: 0x060009D3 RID: 2515 RVA: 0x000042AE File Offset: 0x000024AE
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

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x060009D4 RID: 2516 RVA: 0x000042B0 File Offset: 0x000024B0
		// (remove) Token: 0x060009D5 RID: 2517 RVA: 0x000042B2 File Offset: 0x000024B2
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

		// Token: 0x060009D6 RID: 2518 RVA: 0x000042B4 File Offset: 0x000024B4
		public void Show(string placeholder = "", string initial = "")
		{
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x000042B6 File Offset: 0x000024B6
		public void Hide()
		{
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x000042B8 File Offset: 0x000024B8
		public void SetText(string text)
		{
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x000042BA File Offset: 0x000024BA
		public int GetHeight()
		{
			return 0;
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x000042BD File Offset: 0x000024BD
		public string GetCurrentInput()
		{
			return null;
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x000042C0 File Offset: 0x000024C0
		public void SetSendIconRotation(float deg)
		{
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x000042C2 File Offset: 0x000024C2
		public void OnKeyboardHeightChanged(string pxStr)
		{
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x000042C4 File Offset: 0x000024C4
		public void OnNativeTextChanged(string text)
		{
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x000042C6 File Offset: 0x000024C6
		public void OnNativeSend(string text)
		{
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x000042C8 File Offset: 0x000024C8
		public void OnNativeKeyboardDismissed()
		{
		}

		// Token: 0x04000536 RID: 1334
		private static AndroidJavaClass _cls;

		// Token: 0x04000537 RID: 1335
		private int _currentHeight;

		// Token: 0x04000538 RID: 1336
		private string _currentInput;
	}
}
