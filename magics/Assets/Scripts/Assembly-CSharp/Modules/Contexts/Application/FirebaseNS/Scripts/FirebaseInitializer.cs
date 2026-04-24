using System;
using Firebase;
using UnityEngine;

namespace Modules.Contexts.Application.FirebaseNS.Scripts
{
	// Token: 0x02000BDD RID: 3037
	public class FirebaseInitializer : MonoBehaviour
	{
		// Token: 0x170013BB RID: 5051
		// (get) Token: 0x060068C7 RID: 26823 RVA: 0x00021EBF File Offset: 0x000200BF
		public FirebaseApp App
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170013BC RID: 5052
		// (get) Token: 0x060068C8 RID: 26824 RVA: 0x00021EC2 File Offset: 0x000200C2
		public bool IsInitializedSucesfully
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170013BD RID: 5053
		// (get) Token: 0x060068C9 RID: 26825 RVA: 0x00021EC5 File Offset: 0x000200C5
		public bool IsInitialized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060068CA RID: 26826 RVA: 0x00021EC8 File Offset: 0x000200C8
		public string GetInitializationState()
		{
			return null;
		}

		// Token: 0x060068CB RID: 26827 RVA: 0x00021ECB File Offset: 0x000200CB
		public void InitializeFirebase()
		{
		}

		// Token: 0x060068CC RID: 26828 RVA: 0x00021ECD File Offset: 0x000200CD
		public void Update()
		{
		}

		// Token: 0x060068CD RID: 26829 RVA: 0x00021ECF File Offset: 0x000200CF
		private void TrySetUserProperties()
		{
		}

		// Token: 0x04003D06 RID: 15622
		private FirebaseApp _app;

		// Token: 0x04003D07 RID: 15623
		private bool _checkedDependencies;

		// Token: 0x04003D08 RID: 15624
		private bool _cancelInitialization;

		// Token: 0x04003D09 RID: 15625
		private bool _setUserProperties;

		// Token: 0x04003D0A RID: 15626
		private const float _cancelInitializationTimeout = 2.5f;

		// Token: 0x04003D0B RID: 15627
		private float _cancelInitializationTimer;

		// Token: 0x04003D0C RID: 15628
		private bool _startedToInitialize;

		// Token: 0x04003D0D RID: 15629
		private bool _isFirebaseInitializedWithFail;

		// Token: 0x04003D0E RID: 15630
		private const int _appCheckMaxRetryCount = 3;

		// Token: 0x04003D0F RID: 15631
		private int _appCheckRetryCount;

		// Token: 0x04003D10 RID: 15632
		private bool _isAppCheckPassed;
	}
}
