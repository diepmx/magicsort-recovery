using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.login
{
	public struct LoginResponse : IFlatbufferObject
	{
		private Table __p;

		public ByteBuffer ByteBuffer => null;

		public string UserId => null;

		public string UserPublicId => null;

		public string UserName => null;

		public string Token => null;

		public long Progress => 0L;

		public bool ForceFetch => false;

		public static void ValidateVersion()
		{
		}

		public static LoginResponse GetRootAsLoginResponse(ByteBuffer _bb)
		{
			return default(LoginResponse);
		}

		public static LoginResponse GetRootAsLoginResponse(ByteBuffer _bb, LoginResponse obj)
		{
			return default(LoginResponse);
		}

		public static bool VerifyLoginResponse(ByteBuffer _bb)
		{
			return false;
		}

		public void __init(int _i, ByteBuffer _bb)
		{
		}

		public LoginResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(LoginResponse);
		}

		public ArraySegment<byte>? GetUserIdBytes()
		{
			return null;
		}

		public byte[] GetUserIdArray()
		{
			return null;
		}

		public ArraySegment<byte>? GetUserPublicIdBytes()
		{
			return null;
		}

		public byte[] GetUserPublicIdArray()
		{
			return null;
		}

		public ArraySegment<byte>? GetUserNameBytes()
		{
			return null;
		}

		public byte[] GetUserNameArray()
		{
			return null;
		}

		public ArraySegment<byte>? GetTokenBytes()
		{
			return null;
		}

		public byte[] GetTokenArray()
		{
			return null;
		}

		public static Offset<LoginResponse> CreateLoginResponse(FlatBufferBuilder builder, StringOffset user_idOffset = default(StringOffset), StringOffset user_public_idOffset = default(StringOffset), StringOffset user_nameOffset = default(StringOffset), StringOffset tokenOffset = default(StringOffset), long progress = 0L, bool force_fetch = false)
		{
			return default(Offset<LoginResponse>);
		}

		public static void StartLoginResponse(FlatBufferBuilder builder)
		{
		}

		public static void AddUserId(FlatBufferBuilder builder, StringOffset userIdOffset)
		{
		}

		public static void AddUserPublicId(FlatBufferBuilder builder, StringOffset userPublicIdOffset)
		{
		}

		public static void AddUserName(FlatBufferBuilder builder, StringOffset userNameOffset)
		{
		}

		public static void AddToken(FlatBufferBuilder builder, StringOffset tokenOffset)
		{
		}

		public static void AddProgress(FlatBufferBuilder builder, long progress)
		{
		}

		public static void AddForceFetch(FlatBufferBuilder builder, bool forceFetch)
		{
		}

		public static Offset<LoginResponse> EndLoginResponse(FlatBufferBuilder builder)
		{
			return default(Offset<LoginResponse>);
		}

		public static void FinishLoginResponseBuffer(FlatBufferBuilder builder, Offset<LoginResponse> offset)
		{
		}

		public static void FinishSizePrefixedLoginResponseBuffer(FlatBufferBuilder builder, Offset<LoginResponse> offset)
		{
		}
	}
}
