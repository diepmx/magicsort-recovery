using System;
using Modules.Contexts.Application.ServerCommunication.Scripts;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009F0 RID: 2544
	public static class FriendsResponseUtils
	{
		// Token: 0x06005609 RID: 22025 RVA: 0x0001C332 File Offset: 0x0001A532
		public static bool TryGetData<T>(ApiResponse<T> response, out T data) where T : class
		{
			data = default(T);
			return false;
		}

		// Token: 0x0600560A RID: 22026 RVA: 0x0001C33C File Offset: 0x0001A53C
		public static bool TryGetOkData<T>(ApiResponse<T> response, out T data) where T : FriendsWebResponse
		{
			data = default(T);
			return false;
		}

		// Token: 0x0600560B RID: 22027 RVA: 0x0001C346 File Offset: 0x0001A546
		public static int GetErrorCode<T>(ApiResponse<T> response) where T : FriendsWebResponse
		{
			return 0;
		}

		// Token: 0x0600560C RID: 22028 RVA: 0x0001C349 File Offset: 0x0001A549
		public static bool IsResponseOk<T>(ApiResponse<T> response) where T : FriendsWebResponse
		{
			return false;
		}
	}
}
