using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.profile
{
	// Token: 0x02000CA0 RID: 3232
	public struct GetUserProfileResponse : IFlatbufferObject
	{
		// Token: 0x17001537 RID: 5431
		// (get) Token: 0x060072A2 RID: 29346 RVA: 0x00024140 File Offset: 0x00022340
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060072A3 RID: 29347 RVA: 0x00024143 File Offset: 0x00022343
		public static void ValidateVersion()
		{
		}

		// Token: 0x060072A4 RID: 29348 RVA: 0x0002C1FC File Offset: 0x0002A3FC
		public static GetUserProfileResponse GetRootAsGetUserProfileResponse(ByteBuffer _bb)
		{
			return default(GetUserProfileResponse);
		}

		// Token: 0x060072A5 RID: 29349 RVA: 0x0002C214 File Offset: 0x0002A414
		public static GetUserProfileResponse GetRootAsGetUserProfileResponse(ByteBuffer _bb, GetUserProfileResponse obj)
		{
			return default(GetUserProfileResponse);
		}

		// Token: 0x060072A6 RID: 29350 RVA: 0x00024145 File Offset: 0x00022345
		public static bool VerifyGetUserProfileResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x060072A7 RID: 29351 RVA: 0x00024148 File Offset: 0x00022348
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060072A8 RID: 29352 RVA: 0x0002C22C File Offset: 0x0002A42C
		public GetUserProfileResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetUserProfileResponse);
		}

		// Token: 0x17001538 RID: 5432
		// (get) Token: 0x060072A9 RID: 29353 RVA: 0x0002C244 File Offset: 0x0002A444
		public Profile? UserProfile
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001539 RID: 5433
		// (get) Token: 0x060072AA RID: 29354 RVA: 0x0002C25C File Offset: 0x0002A45C
		public BaseResponse? BaseResponse
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060072AB RID: 29355 RVA: 0x0002C274 File Offset: 0x0002A474
		public static Offset<GetUserProfileResponse> CreateGetUserProfileResponse(FlatBufferBuilder builder, Offset<Profile> userProfileOffset = default(Offset<Profile>), Offset<BaseResponse> baseResponseOffset = default(Offset<BaseResponse>))
		{
			return default(Offset<GetUserProfileResponse>);
		}

		// Token: 0x060072AC RID: 29356 RVA: 0x0002414A File Offset: 0x0002234A
		public static void StartGetUserProfileResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060072AD RID: 29357 RVA: 0x0002414C File Offset: 0x0002234C
		public static void AddUserProfile(FlatBufferBuilder builder, Offset<Profile> userProfileOffset)
		{
		}

		// Token: 0x060072AE RID: 29358 RVA: 0x0002414E File Offset: 0x0002234E
		public static void AddBaseResponse(FlatBufferBuilder builder, Offset<BaseResponse> baseResponseOffset)
		{
		}

		// Token: 0x060072AF RID: 29359 RVA: 0x0002C28C File Offset: 0x0002A48C
		public static Offset<GetUserProfileResponse> EndGetUserProfileResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetUserProfileResponse>);
		}

		// Token: 0x060072B0 RID: 29360 RVA: 0x00024150 File Offset: 0x00022350
		public static void FinishGetUserProfileResponseBuffer(FlatBufferBuilder builder, Offset<GetUserProfileResponse> offset)
		{
		}

		// Token: 0x060072B1 RID: 29361 RVA: 0x00024152 File Offset: 0x00022352
		public static void FinishSizePrefixedGetUserProfileResponseBuffer(FlatBufferBuilder builder, Offset<GetUserProfileResponse> offset)
		{
		}

		// Token: 0x04004026 RID: 16422
		private Table __p;
	}
}
