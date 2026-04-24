using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.Touch;
using UnityEngine;

namespace Modules.Infrastructure.Input
{
	// Token: 0x0200011F RID: 287
	public class InputHistory
	{
		// Token: 0x0600074E RID: 1870 RVA: 0x00003B72 File Offset: 0x00001D72
		public void AddMoreThan2FingerCount()
		{
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00003B74 File Offset: 0x00001D74
		public int GetMoreThan2FingerCount()
		{
			return 0;
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00003B77 File Offset: 0x00001D77
		public void AddTouchDownOnNotActive()
		{
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00003B79 File Offset: 0x00001D79
		public int GetTouchDownOnNotActiveCount()
		{
			return 0;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00003B7C File Offset: 0x00001D7C
		public void HasTouch()
		{
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00003B7E File Offset: 0x00001D7E
		public int HasAnyTouch()
		{
			return 0;
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00003B81 File Offset: 0x00001D81
		public void AddTouchDownOnEmptyArea(Vector3 worldPosition)
		{
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00003B83 File Offset: 0x00001D83
		public void AddTouchDownToTouchableElement(UITouchableElement uiTouchableElement)
		{
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00003B85 File Offset: 0x00001D85
		public void AddTouchCancelToTouchDownUiElement(UITouchableElement touchDownUIElement)
		{
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00003B87 File Offset: 0x00001D87
		public void AddTouchUpToUiElement(UITouchableElement touchDownUIElement)
		{
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00003B89 File Offset: 0x00001D89
		public string GetLastInputs()
		{
			return null;
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00003B8C File Offset: 0x00001D8C
		public string GetTouchesOnEmptyArea()
		{
			return null;
		}

		// Token: 0x04000400 RID: 1024
		private int _touchDownOnNotActiveCount;

		// Token: 0x04000401 RID: 1025
		private int _moreThan2FingerCount;

		// Token: 0x04000402 RID: 1026
		private Queue<string> _lastInputs;

		// Token: 0x04000403 RID: 1027
		private Queue<Vector3> _touchesOnEmptyArea;

		// Token: 0x04000404 RID: 1028
		private bool _hasAnyTouch;
	}
}
