using System;
using UnityEngine;

namespace Modules.Contexts.Application.Events.Scripts.Sessions
{
	// Token: 0x02000BF8 RID: 3064
	public class SessionTracker : MonoBehaviour
	{
		// Token: 0x06006B55 RID: 27477 RVA: 0x00022A24 File Offset: 0x00020C24
		private void Awake()
		{
		}

		// Token: 0x06006B56 RID: 27478 RVA: 0x00022A26 File Offset: 0x00020C26
		public void Update()
		{
		}

		// Token: 0x06006B57 RID: 27479 RVA: 0x00022A28 File Offset: 0x00020C28
		private void OnApplicationFocus(bool hasFocus)
		{
		}

		// Token: 0x06006B58 RID: 27480 RVA: 0x00022A2A File Offset: 0x00020C2A
		private void OnApplicationQuit()
		{
		}

		// Token: 0x06006B59 RID: 27481 RVA: 0x00022A2C File Offset: 0x00020C2C
		private void CheckAndStartSession()
		{
		}

		// Token: 0x06006B5A RID: 27482 RVA: 0x00022A2E File Offset: 0x00020C2E
		private void StartNewSession()
		{
		}

		// Token: 0x06006B5B RID: 27483 RVA: 0x00022A30 File Offset: 0x00020C30
		private void SaveLastData()
		{
		}

		// Token: 0x06006B5C RID: 27484 RVA: 0x00022A32 File Offset: 0x00020C32
		private void LoadLastData()
		{
		}

		// Token: 0x06006B5D RID: 27485 RVA: 0x00022A34 File Offset: 0x00020C34
		public int GetSessionDurationInSeconds()
		{
			return 0;
		}

		// Token: 0x06006B5E RID: 27486 RVA: 0x00022A37 File Offset: 0x00020C37
		public int GetSession()
		{
			return 0;
		}

		// Token: 0x04003DBB RID: 15803
		private float _sessionDuration;

		// Token: 0x04003DBC RID: 15804
		private int _session;

		// Token: 0x04003DBD RID: 15805
		private DateTime _lastQuitTime;

		// Token: 0x04003DBE RID: 15806
		private const string LastApplicationQuitTimeKey = "last_application_quit";

		// Token: 0x04003DBF RID: 15807
		private const string LastSessionDurationKey = "last_session_duration";

		// Token: 0x04003DC0 RID: 15808
		private readonly TimeSpan SessionTimeout;

		// Token: 0x04003DC1 RID: 15809
		private const string SessionCounterKey = "grand_session_counter";
	}
}
