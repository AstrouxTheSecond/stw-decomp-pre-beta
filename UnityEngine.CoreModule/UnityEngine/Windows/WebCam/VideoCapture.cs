using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Windows.WebCam
{
	// Token: 0x02000115 RID: 277
	[Token(Token = "0x2000115")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x23B60", Offset = "0x22F60")]
	[Attribute(Name = "MovedFromAttribute", RVA = "0x23B60", Offset = "0x22F60")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x23B60", Offset = "0x22F60")]
	[StructLayout(0)]
	public class VideoCapture : IDisposable
	{
		// Token: 0x0600073B RID: 1851 RVA: 0x00006018 File Offset: 0x00004218
		[Token(Token = "0x600073B")]
		[Address(RVA = "0xCAF650", Offset = "0xCAEA50", VA = "0x10CAF650")]
		private static VideoCapture.VideoCaptureResult MakeCaptureResult(long hResult)
		{
			return default(VideoCapture.VideoCaptureResult);
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600073C")]
		[Address(RVA = "0xCAF3C0", Offset = "0xCAE7C0", VA = "0x10CAF3C0")]
		[RequiredByNativeCode]
		private static void InvokeOnCreatedVideoCaptureResourceDelegate(VideoCapture.OnVideoCaptureResourceCreatedCallback callback, IntPtr nativePtr)
		{
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600073D")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		private VideoCapture(IntPtr nativeCaptureObject)
		{
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600073E")]
		[Address(RVA = "0xCAF550", Offset = "0xCAE950", VA = "0x10CAF550")]
		[RequiredByNativeCode]
		private static void InvokeOnVideoModeStartedDelegate(VideoCapture.OnVideoModeStartedCallback callback, long hResult)
		{
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600073F")]
		[Address(RVA = "0xCAF5D0", Offset = "0xCAE9D0", VA = "0x10CAF5D0")]
		[RequiredByNativeCode]
		private static void InvokeOnVideoModeStoppedDelegate(VideoCapture.OnVideoModeStoppedCallback callback, long hResult)
		{
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000740")]
		[Address(RVA = "0xCAF450", Offset = "0xCAE850", VA = "0x10CAF450")]
		[RequiredByNativeCode]
		private static void InvokeOnStartedRecordingVideoToDiskDelegate(VideoCapture.OnStartedRecordingVideoCallback callback, long hResult)
		{
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000741")]
		[Address(RVA = "0xCAF4D0", Offset = "0xCAE8D0", VA = "0x10CAF4D0")]
		[RequiredByNativeCode]
		private static void InvokeOnStoppedRecordingVideoToDiskDelegate(VideoCapture.OnStoppedRecordingVideoCallback callback, long hResult)
		{
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000742")]
		[Address(RVA = "0xCAF230", Offset = "0xCAE630", VA = "0x10CAF230", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000743")]
		[Address(RVA = "0xCAF200", Offset = "0xCAE600", VA = "0x10CAF200")]
		[NativeMethod]
		[Attribute(Name = "NativeConditionalAttribute", RVA = "0x23D40", Offset = "0x23140")]
		[Attribute(Name = "NativeMethodAttribute", RVA = "0x23D40", Offset = "0x23140")]
		private void Dispose_Internal()
		{
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000744")]
		[Address(RVA = "0xCAF2C0", Offset = "0xCAE6C0", VA = "0x10CAF2C0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000745")]
		[Address(RVA = "0xCAF1D0", Offset = "0xCAE5D0", VA = "0x10CAF1D0")]
		[NativeMethod]
		[ThreadAndSerializationSafe]
		[Attribute(Name = "NativeMethodAttribute", RVA = "0x23E80", Offset = "0x23280")]
		[Attribute(Name = "NativeConditionalAttribute", RVA = "0x23E80", Offset = "0x23280")]
		private void DisposeThreaded_Internal()
		{
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000746")]
		[Address(RVA = "0xCAF6E0", Offset = "0xCAEAE0", VA = "0x10CAF6E0")]
		static VideoCapture()
		{
		}

		// Token: 0x0400042D RID: 1069
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400042D")]
		internal IntPtr m_NativePtr;

		// Token: 0x0400042E RID: 1070
		[Token(Token = "0x400042E")]
		private static readonly long HR_SUCCESS;

		// Token: 0x02000116 RID: 278
		[Token(Token = "0x2000116")]
		public enum CaptureResultType
		{
			// Token: 0x04000430 RID: 1072
			[Token(Token = "0x4000430")]
			Success,
			// Token: 0x04000431 RID: 1073
			[Token(Token = "0x4000431")]
			UnknownError
		}

		// Token: 0x02000117 RID: 279
		[Token(Token = "0x2000117")]
		public struct VideoCaptureResult
		{
			// Token: 0x04000432 RID: 1074
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000432")]
			public VideoCapture.CaptureResultType resultType;

			// Token: 0x04000433 RID: 1075
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000433")]
			public long hResult;
		}

		// Token: 0x02000118 RID: 280
		// (Invoke) Token: 0x06000748 RID: 1864
		[Token(Token = "0x2000118")]
		public delegate void OnVideoCaptureResourceCreatedCallback(VideoCapture captureObject);

		// Token: 0x02000119 RID: 281
		// (Invoke) Token: 0x0600074C RID: 1868
		[Token(Token = "0x2000119")]
		public delegate void OnVideoModeStartedCallback(VideoCapture.VideoCaptureResult result);

		// Token: 0x0200011A RID: 282
		// (Invoke) Token: 0x06000750 RID: 1872
		[Token(Token = "0x200011A")]
		public delegate void OnVideoModeStoppedCallback(VideoCapture.VideoCaptureResult result);

		// Token: 0x0200011B RID: 283
		// (Invoke) Token: 0x06000754 RID: 1876
		[Token(Token = "0x200011B")]
		public delegate void OnStartedRecordingVideoCallback(VideoCapture.VideoCaptureResult result);

		// Token: 0x0200011C RID: 284
		// (Invoke) Token: 0x06000758 RID: 1880
		[Token(Token = "0x200011C")]
		public delegate void OnStoppedRecordingVideoCallback(VideoCapture.VideoCaptureResult result);
	}
}
