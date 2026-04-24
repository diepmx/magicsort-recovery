using System;
using System.Collections.Generic;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using UnityEngine;

namespace Modules.Infrastructure.DI
{
	// Token: 0x02000126 RID: 294
	public class CustomUpdater : MonoBehaviour
	{
		// Token: 0x0600077C RID: 1916 RVA: 0x00003BFB File Offset: 0x00001DFB
		public void AddDelayedAction(Action action, float delay)
		{
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00003BFD File Offset: 0x00001DFD
		public void AddFrameUpdate(IFrameUpdate frameUpdate)
		{
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00003BFF File Offset: 0x00001DFF
		public void AddSecondUpdate(ISecondUpdate secondUpdate)
		{
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00003C01 File Offset: 0x00001E01
		public void RemoveFrameUpdate(IFrameUpdate frameUpdate)
		{
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00003C03 File Offset: 0x00001E03
		public void RemoveSecondUpdate(ISecondUpdate secondUpdate)
		{
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00003C05 File Offset: 0x00001E05
		public void AddLateUpdate(ILateUpdate lateUpdate)
		{
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00003C07 File Offset: 0x00001E07
		public void RemoveLateUpdate(ILateUpdate lateUpdate)
		{
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00003C09 File Offset: 0x00001E09
		public void AddIntervalUpdate(IIntervalUpdate intervalUpdate, float interval)
		{
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00003C0B File Offset: 0x00001E0B
		public void RemoveIntervalUpdate(IIntervalUpdate intervalUpdate)
		{
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00003C0D File Offset: 0x00001E0D
		public void AddCustomIntervalUpdate(CustomIntervalUpdater customIntervalUpdater)
		{
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00003C0F File Offset: 0x00001E0F
		public void RemoveCustomIntervalUpdate(CustomIntervalUpdater customIntervalUpdater)
		{
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00003C11 File Offset: 0x00001E11
		public void SetBackendUpdateInterval(float interval)
		{
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00003C13 File Offset: 0x00001E13
		public void Update()
		{
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00003C15 File Offset: 0x00001E15
		private void LateUpdate()
		{
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00003C17 File Offset: 0x00001E17
		private void SecondUpdate()
		{
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00003C19 File Offset: 0x00001E19
		private void CommunicateWithBackend()
		{
		}

		// Token: 0x0400041F RID: 1055
		private readonly List<IFrameUpdate> _updateEachFrames;

		// Token: 0x04000420 RID: 1056
		private readonly List<ISecondUpdate> _secondUpdates;

		// Token: 0x04000421 RID: 1057
		private readonly List<ILateUpdate> _lateUpdates;

		// Token: 0x04000422 RID: 1058
		private readonly List<IntervalUpdateRequest> _intervalUpdateRequests;

		// Token: 0x04000423 RID: 1059
		private readonly List<CustomIntervalUpdater> _customIntervalUpdater;

		// Token: 0x04000424 RID: 1060
		private float _secondsUpdateTimeSinceLastUpdate;

		// Token: 0x04000425 RID: 1061
		private readonly float _secondsUpdateInterval;

		// Token: 0x04000426 RID: 1062
		private float _backendUpdateTimeSinceLastUpdate;

		// Token: 0x04000427 RID: 1063
		private float _backendUpdateInterval;

		// Token: 0x04000428 RID: 1064
		private readonly List<DelayedAction> _oneTimeUpdates;
	}
}
