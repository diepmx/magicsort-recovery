using System;
using System.Runtime.InteropServices;

namespace Firebase.AppCheck
{
	internal class AppCheckUtilPINVOKE
	{
		protected class SWIGExceptionHelper
		{
			public delegate void ExceptionDelegate(string message);

			public delegate void ExceptionArgumentDelegate(string message, string paramName);

			private static ExceptionDelegate applicationDelegate;

			private static ExceptionDelegate arithmeticDelegate;

			private static ExceptionDelegate divideByZeroDelegate;

			private static ExceptionDelegate indexOutOfRangeDelegate;

			private static ExceptionDelegate invalidCastDelegate;

			private static ExceptionDelegate invalidOperationDelegate;

			private static ExceptionDelegate ioDelegate;

			private static ExceptionDelegate nullReferenceDelegate;

			private static ExceptionDelegate outOfMemoryDelegate;

			private static ExceptionDelegate overflowDelegate;

			private static ExceptionDelegate systemDelegate;

			private static ExceptionArgumentDelegate argumentDelegate;

			private static ExceptionArgumentDelegate argumentNullDelegate;

			private static ExceptionArgumentDelegate argumentOutOfRangeDelegate;

			[PreserveSig]
			public static extern void SWIGRegisterExceptionCallbacks_AppCheckUtil(ExceptionDelegate applicationDelegate, ExceptionDelegate arithmeticDelegate, ExceptionDelegate divideByZeroDelegate, ExceptionDelegate indexOutOfRangeDelegate, ExceptionDelegate invalidCastDelegate, ExceptionDelegate invalidOperationDelegate, ExceptionDelegate ioDelegate, ExceptionDelegate nullReferenceDelegate, ExceptionDelegate outOfMemoryDelegate, ExceptionDelegate overflowDelegate, ExceptionDelegate systemExceptionDelegate);

			[PreserveSig]
			public static extern void SWIGRegisterExceptionCallbacksArgument_AppCheckUtil(ExceptionArgumentDelegate argumentDelegate, ExceptionArgumentDelegate argumentNullDelegate, ExceptionArgumentDelegate argumentOutOfRangeDelegate);

			[MonoPInvokeCallback(typeof(ExceptionDelegate))]
			private static void SetPendingApplicationException(string message)
			{
			}

			[MonoPInvokeCallback(typeof(ExceptionDelegate))]
			private static void SetPendingArithmeticException(string message)
			{
			}

			[MonoPInvokeCallback(typeof(ExceptionDelegate))]
			private static void SetPendingDivideByZeroException(string message)
			{
			}

			[MonoPInvokeCallback(typeof(ExceptionDelegate))]
			private static void SetPendingIndexOutOfRangeException(string message)
			{
			}

			[MonoPInvokeCallback(typeof(ExceptionDelegate))]
			private static void SetPendingInvalidCastException(string message)
			{
			}

			[MonoPInvokeCallback(typeof(ExceptionDelegate))]
			private static void SetPendingInvalidOperationException(string message)
			{
			}

			[MonoPInvokeCallback(typeof(ExceptionDelegate))]
			private static void SetPendingIOException(string message)
			{
			}

			[MonoPInvokeCallback(typeof(ExceptionDelegate))]
			private static void SetPendingNullReferenceException(string message)
			{
			}

			[MonoPInvokeCallback(typeof(ExceptionDelegate))]
			private static void SetPendingOutOfMemoryException(string message)
			{
			}

			[MonoPInvokeCallback(typeof(ExceptionDelegate))]
			private static void SetPendingOverflowException(string message)
			{
			}

			[MonoPInvokeCallback(typeof(ExceptionDelegate))]
			private static void SetPendingSystemException(string message)
			{
			}

			[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
			private static void SetPendingArgumentException(string message, string paramName)
			{
			}

			[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
			private static void SetPendingArgumentNullException(string message, string paramName)
			{
			}

			[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
			private static void SetPendingArgumentOutOfRangeException(string message, string paramName)
			{
			}

			static SWIGExceptionHelper()
			{
			}
		}

		public class SWIGPendingException
		{
			[ThreadStatic]
			private static Exception pendingException;

			private static int numExceptionsPending;

			private static object exceptionsLock;

			public static bool Pending => false;

			public static void Set(Exception e)
			{
			}

			public static Exception Retrieve()
			{
				return null;
			}

			static SWIGPendingException()
			{
			}
		}

		protected class SWIGStringHelper
		{
			public delegate string SWIGStringDelegate(string message);

			private static SWIGStringDelegate stringDelegate;

			[PreserveSig]
			public static extern void SWIGRegisterStringCallback_AppCheckUtil(SWIGStringDelegate stringDelegate);

			[MonoPInvokeCallback(typeof(SWIGStringDelegate))]
			private static string CreateString(string cString)
			{
				return null;
			}

			static SWIGStringHelper()
			{
			}
		}

		protected static SWIGExceptionHelper swigExceptionHelper;

		protected static SWIGStringHelper swigStringHelper;

		static AppCheckUtilPINVOKE()
		{
		}

		[PreserveSig]
		public static extern void ExportFix();

		[PreserveSig]
		public static extern IntPtr new_Future_AppCheckToken();

		[PreserveSig]
		public static extern IntPtr Future_AppCheckToken_SWIG_OnCompletion(HandleRef jarg1, Future_AppCheckToken.SWIG_CompletionDelegate jarg2, int jarg3);

		[PreserveSig]
		public static extern void Future_AppCheckToken_SWIG_FreeCompletionData(IntPtr jarg1);

		[PreserveSig]
		public static extern IntPtr Future_AppCheckToken_GetResult(HandleRef jarg1);

		[PreserveSig]
		public static extern void delete_Future_AppCheckToken(HandleRef jarg1);

		[PreserveSig]
		public static extern IntPtr AppAttestProviderFactoryInternal_GetInstance();

		[PreserveSig]
		public static extern IntPtr AppAttestProviderFactoryInternal_CreateProvider(HandleRef jarg1, HandleRef jarg2);

		[PreserveSig]
		public static extern IntPtr DebugAppCheckProviderFactoryInternal_GetInstance();

		[PreserveSig]
		public static extern IntPtr DebugAppCheckProviderFactoryInternal_CreateProvider(HandleRef jarg1, HandleRef jarg2);

		[PreserveSig]
		public static extern void DebugAppCheckProviderFactoryInternal_SetDebugToken(HandleRef jarg1, string jarg2);

		[PreserveSig]
		public static extern IntPtr DeviceCheckProviderFactoryInternal_GetInstance();

		[PreserveSig]
		public static extern IntPtr DeviceCheckProviderFactoryInternal_CreateProvider(HandleRef jarg1, HandleRef jarg2);

		[PreserveSig]
		public static extern IntPtr PlayIntegrityProviderFactoryInternal_GetInstance();

		[PreserveSig]
		public static extern IntPtr PlayIntegrityProviderFactoryInternal_CreateProvider(HandleRef jarg1, HandleRef jarg2);

		[PreserveSig]
		public static extern void AppCheckTokenInternal_token_set(HandleRef jarg1, string jarg2);

		[PreserveSig]
		public static extern string AppCheckTokenInternal_token_get(HandleRef jarg1);

		[PreserveSig]
		public static extern void AppCheckTokenInternal_expire_time_millis_set(HandleRef jarg1, long jarg2);

		[PreserveSig]
		public static extern long AppCheckTokenInternal_expire_time_millis_get(HandleRef jarg1);

		[PreserveSig]
		internal static extern IntPtr new_AppCheckTokenInternal();

		[PreserveSig]
		internal static extern void delete_AppCheckTokenInternal(HandleRef jarg1);

		[PreserveSig]
		internal static extern void delete_AppCheckListenerInternal(HandleRef jarg1);

		[PreserveSig]
		public static extern void AppCheckListenerInternal_OnAppCheckTokenChanged(HandleRef jarg1, HandleRef jarg2);

		[PreserveSig]
		internal static extern void delete_AppCheckProviderInternal(HandleRef jarg1);

		[PreserveSig]
		internal static extern void delete_AppCheckProviderFactoryInternal(HandleRef jarg1);

		[PreserveSig]
		public static extern IntPtr AppCheckProviderFactoryInternal_CreateProvider(HandleRef jarg1, HandleRef jarg2);

		[PreserveSig]
		internal static extern void delete_AppCheckInternal(HandleRef jarg1);

		[PreserveSig]
		public static extern IntPtr AppCheckInternal_GetInstance(HandleRef jarg1);

		[PreserveSig]
		public static extern void AppCheckInternal_SetAppCheckProviderFactory(HandleRef jarg1);

		[PreserveSig]
		public static extern IntPtr AppCheckInternal_app(HandleRef jarg1);

		[PreserveSig]
		public static extern void AppCheckInternal_SetTokenAutoRefreshEnabled(HandleRef jarg1, bool jarg2);

		[PreserveSig]
		public static extern IntPtr AppCheckInternal_GetAppCheckToken(HandleRef jarg1, bool jarg2);

		[PreserveSig]
		public static extern void AppCheckInternal_AddAppCheckListener(HandleRef jarg1, HandleRef jarg2);

		[PreserveSig]
		public static extern void AppCheckInternal_RemoveAppCheckListener(HandleRef jarg1, HandleRef jarg2);

		[PreserveSig]
		public static extern void SetGetTokenCallback(AppCheckUtil.GetTokenFromCSharpDelegate jarg1);

		[PreserveSig]
		public static extern void FinishGetTokenCallback(int jarg1, string jarg2, long jarg3, int jarg4, string jarg5);

		[PreserveSig]
		public static extern void SetTokenChangedCallback(HandleRef jarg1, AppCheckUtil.TokenChangedDelegate jarg2);

		[PreserveSig]
		public static extern void SetCompleteBuiltInGetTokenCallback(AppCheckUtil.CompleteBuiltInGetTokenDelegate jarg1);

		[PreserveSig]
		public static extern void GetTokenFromBuiltInProvider(HandleRef jarg1, int jarg2);

		[PreserveSig]
		public static extern IntPtr Future_AppCheckToken_SWIGUpcast(IntPtr jarg1);
	}
}
