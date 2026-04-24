using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace TMPro
{
	// Token: 0x02000017 RID: 23
	public class TMP_TextEventHandler : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600004D RID: 77 RVA: 0x0000220E File Offset: 0x0000040E
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00002211 File Offset: 0x00000411
		public TMP_TextEventHandler.CharacterSelectionEvent onCharacterSelection
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002213 File Offset: 0x00000413
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00002216 File Offset: 0x00000416
		public TMP_TextEventHandler.SpriteSelectionEvent onSpriteSelection
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002218 File Offset: 0x00000418
		// (set) Token: 0x06000052 RID: 82 RVA: 0x0000221B File Offset: 0x0000041B
		public TMP_TextEventHandler.WordSelectionEvent onWordSelection
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000053 RID: 83 RVA: 0x0000221D File Offset: 0x0000041D
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002220 File Offset: 0x00000420
		public TMP_TextEventHandler.LineSelectionEvent onLineSelection
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002222 File Offset: 0x00000422
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00002225 File Offset: 0x00000425
		public TMP_TextEventHandler.LinkSelectionEvent onLinkSelection
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002227 File Offset: 0x00000427
		private void Awake()
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002229 File Offset: 0x00000429
		private void LateUpdate()
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000222B File Offset: 0x0000042B
		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000222D File Offset: 0x0000042D
		public void OnPointerExit(PointerEventData eventData)
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000222F File Offset: 0x0000042F
		private void SendOnCharacterSelection(char character, int characterIndex)
		{
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002231 File Offset: 0x00000431
		private void SendOnSpriteSelection(char character, int characterIndex)
		{
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002233 File Offset: 0x00000433
		private void SendOnWordSelection(string word, int charIndex, int length)
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002235 File Offset: 0x00000435
		private void SendOnLineSelection(string line, int charIndex, int length)
		{
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002237 File Offset: 0x00000437
		private void SendOnLinkSelection(string linkID, string linkText, int linkIndex)
		{
		}

		// Token: 0x0400005C RID: 92
		[SerializeField]
		private TMP_TextEventHandler.CharacterSelectionEvent m_OnCharacterSelection;

		// Token: 0x0400005D RID: 93
		[SerializeField]
		private TMP_TextEventHandler.SpriteSelectionEvent m_OnSpriteSelection;

		// Token: 0x0400005E RID: 94
		[SerializeField]
		private TMP_TextEventHandler.WordSelectionEvent m_OnWordSelection;

		// Token: 0x0400005F RID: 95
		[SerializeField]
		private TMP_TextEventHandler.LineSelectionEvent m_OnLineSelection;

		// Token: 0x04000060 RID: 96
		[SerializeField]
		private TMP_TextEventHandler.LinkSelectionEvent m_OnLinkSelection;

		// Token: 0x04000061 RID: 97
		private TMP_Text m_TextComponent;

		// Token: 0x04000062 RID: 98
		private Camera m_Camera;

		// Token: 0x04000063 RID: 99
		private Canvas m_Canvas;

		// Token: 0x04000064 RID: 100
		private int m_selectedLink;

		// Token: 0x04000065 RID: 101
		private int m_lastCharIndex;

		// Token: 0x04000066 RID: 102
		private int m_lastWordIndex;

		// Token: 0x04000067 RID: 103
		private int m_lastLineIndex;

		// Token: 0x02000D20 RID: 3360
		[Serializable]
		public class CharacterSelectionEvent : UnityEvent<char, int>
		{
		}

		// Token: 0x02000D21 RID: 3361
		[Serializable]
		public class SpriteSelectionEvent : UnityEvent<char, int>
		{
		}

		// Token: 0x02000D22 RID: 3362
		[Serializable]
		public class WordSelectionEvent : UnityEvent<string, int, int>
		{
		}

		// Token: 0x02000D23 RID: 3363
		[Serializable]
		public class LineSelectionEvent : UnityEvent<string, int, int>
		{
		}

		// Token: 0x02000D24 RID: 3364
		[Serializable]
		public class LinkSelectionEvent : UnityEvent<string, string, int>
		{
		}
	}
}
