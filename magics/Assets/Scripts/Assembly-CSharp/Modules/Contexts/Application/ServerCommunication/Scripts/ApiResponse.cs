using System;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B64 RID: 2916
	public class ApiResponse<T>
	{
		// Token: 0x170012D4 RID: 4820
		// (get) Token: 0x06006410 RID: 25616 RVA: 0x000208A3 File Offset: 0x0001EAA3
		public bool Success
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170012D5 RID: 4821
		// (get) Token: 0x06006411 RID: 25617 RVA: 0x000208A6 File Offset: 0x0001EAA6
		// (set) Token: 0x06006412 RID: 25618 RVA: 0x000208AE File Offset: 0x0001EAAE
		public string Message { get; set; }

		// Token: 0x170012D6 RID: 4822
		// (get) Token: 0x06006413 RID: 25619 RVA: 0x000208B7 File Offset: 0x0001EAB7
		// (set) Token: 0x06006414 RID: 25620 RVA: 0x000208BF File Offset: 0x0001EABF
		public T Data { get; set; }

		// Token: 0x170012D7 RID: 4823
		// (get) Token: 0x06006415 RID: 25621 RVA: 0x000208C8 File Offset: 0x0001EAC8
		// (set) Token: 0x06006416 RID: 25622 RVA: 0x000208D0 File Offset: 0x0001EAD0
		public int StatusCode { get; set; }

		// Token: 0x06006417 RID: 25623 RVA: 0x000208D9 File Offset: 0x0001EAD9
		public ApiResponse(bool success, string message, int statusCode, T data)
		{
		}

		// Token: 0x06006418 RID: 25624 RVA: 0x000208E1 File Offset: 0x0001EAE1
		public static ApiResponse<T> Fail(string message, int statusCode = -1)
		{
			return null;
		}

		// Token: 0x06006419 RID: 25625 RVA: 0x000208E4 File Offset: 0x0001EAE4
		public static ApiResponse<T> Ok(T data, string message = "")
		{
			return null;
		}

		// Token: 0x0600641A RID: 25626 RVA: 0x000208E7 File Offset: 0x0001EAE7
		public bool IsNotAvailable()
		{
			return false;
		}

		// Token: 0x04003A4B RID: 14923
		private bool _isSuccess;

		// Token: 0x04003A4F RID: 14927
		private const int NotAvailableStatusCode = 425;
	}
}
