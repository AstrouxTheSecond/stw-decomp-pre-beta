using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Windows.WebCam
{
	// Token: 0x0200010C RID: 268
	[Token(Token = "0x200010C")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x23390", Offset = "0x22790")]
	[Attribute(Name = "MovedFromAttribute", RVA = "0x23390", Offset = "0x22790")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0x23390", Offset = "0x22790")]
	[StructLayout(0)]
	public class PhotoCapture : IDisposable
	{
		// Token: 0x0600070F RID: 1807 RVA: 0x00005FA0 File Offset: 0x000041A0
		[Token(Token = "0x600070F")]
		[Address(RVA = "0xCA1A60", Offset = "0xCA0E60", VA = "0x10CA1A60")]
		private static PhotoCapture.PhotoCaptureResult MakeCaptureResult(long hResult)
		{
			return default(PhotoCapture.PhotoCaptureResult);
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000710")]
		[Address(RVA = "0xCA18D0", Offset = "0xCA0CD0", VA = "0x10CA18D0")]
		[RequiredByNativeCode]
		private static void InvokeOnCreatedResourceDelegate(PhotoCapture.OnCaptureResourceCreatedCallback callback, IntPtr nativePtr)
		{
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000711")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		private PhotoCapture(IntPtr nativeCaptureObject)
		{
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000712")]
		[Address(RVA = "0xCA1960", Offset = "0xCA0D60", VA = "0x10CA1960")]
		[RequiredByNativeCode]
		private static void InvokeOnPhotoModeStartedDelegate(PhotoCapture.OnPhotoModeStartedCallback callback, long hResult)
		{
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000713")]
		[Address(RVA = "0xCA19E0", Offset = "0xCA0DE0", VA = "0x10CA19E0")]
		[RequiredByNativeCode]
		private static void InvokeOnPhotoModeStoppedDelegate(PhotoCapture.OnPhotoModeStoppedCallback callback, long hResult)
		{
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000714")]
		[Address(RVA = "0xCA16D0", Offset = "0xCA0AD0", VA = "0x10CA16D0")]
		[RequiredByNativeCode]
		private static void InvokeOnCapturedPhotoToDiskDelegate(PhotoCapture.OnCapturedToDiskCallback callback, long hResult)
		{
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000715")]
		[Address(RVA = "0xCA1750", Offset = "0xCA0B50", VA = "0x10CA1750")]
		[RequiredByNativeCode]
		private static void InvokeOnCapturedPhotoToMemoryDelegate(PhotoCapture.OnCapturedToMemoryCallback callback, long hResult, IntPtr photoCaptureFramePtr)
		{
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000716")]
		[Address(RVA = "0xCA1540", Offset = "0xCA0940", VA = "0x10CA1540", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000717")]
		[Address(RVA = "0xCA1510", Offset = "0xCA0910", VA = "0x10CA1510")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x23590", Offset = "0x22990")]
		[Attribute(Name = "NativeConditionalAttribute", RVA = "0x23590", Offset = "0x22990")]
		private void Dispose_Internal()
		{
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000718")]
		[Address(RVA = "0xCA15D0", Offset = "0xCA09D0", VA = "0x10CA15D0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000719")]
		[Address(RVA = "0xCA14E0", Offset = "0xCA08E0", VA = "0x10CA14E0")]
		[ThreadAndSerializationSafe]
		[Attribute(Name = "NativeConditionalAttribute", RVA = "0x23680", Offset = "0x22A80")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x23680", Offset = "0x22A80")]
		private void DisposeThreaded_Internal()
		{
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600071A")]
		[Address(RVA = "0xCA1AF0", Offset = "0xCA0EF0", VA = "0x10CA1AF0")]
		static PhotoCapture()
		{
		}

		// Token: 0x04000422 RID: 1058
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000422")]
		internal IntPtr m_NativePtr;

		// Token: 0x04000423 RID: 1059
		[Token(Token = "0x4000423")]
		private static readonly long HR_SUCCESS;

		// Token: 0x0200010D RID: 269
		[Token(Token = "0x200010D")]
		public enum CaptureResultType
		{
			// Token: 0x04000425 RID: 1061
			[Token(Token = "0x4000425")]
			Success,
			// Token: 0x04000426 RID: 1062
			[Token(Token = "0x4000426")]
			UnknownError
		}

		// Token: 0x0200010E RID: 270
		[Token(Token = "0x200010E")]
		public struct PhotoCaptureResult
		{
			// Token: 0x04000427 RID: 1063
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000427")]
			public PhotoCapture.CaptureResultType resultType;

			// Token: 0x04000428 RID: 1064
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000428")]
			public long hResult;
		}

		// Token: 0x0200010F RID: 271
		// (Invoke) Token: 0x0600071C RID: 1820
		[Token(Token = "0x200010F")]
		public delegate void OnCaptureResourceCreatedCallback(PhotoCapture captureObject);

		// Token: 0x02000110 RID: 272
		// (Invoke) Token: 0x06000720 RID: 1824
		[Token(Token = "0x2000110")]
		public delegate void OnPhotoModeStartedCallback(PhotoCapture.PhotoCaptureResult result);

		// Token: 0x02000111 RID: 273
		// (Invoke) Token: 0x06000724 RID: 1828
		[Token(Token = "0x2000111")]
		public delegate void OnPhotoModeStoppedCallback(PhotoCapture.PhotoCaptureResult result);

		// Token: 0x02000112 RID: 274
		// (Invoke) Token: 0x06000728 RID: 1832
		[Token(Token = "0x2000112")]
		public delegate void OnCapturedToDiskCallback(PhotoCapture.PhotoCaptureResult result);

		// Token: 0x02000113 RID: 275
		// (Invoke) Token: 0x0600072C RID: 1836
		[Token(Token = "0x2000113")]
		public delegate void OnCapturedToMemoryCallback(PhotoCapture.PhotoCaptureResult result, PhotoCaptureFrame photoCaptureFrame);
	}
}
