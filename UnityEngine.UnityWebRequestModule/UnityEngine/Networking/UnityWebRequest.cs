using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine.Networking
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x3C040", Offset = "0x3B440")]
	[StructLayout(0)]
	public class UnityWebRequest : IDisposable
	{
		// Token: 0x0600000E RID: 14 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x104F870", Offset = "0x104EC70", VA = "0x1104F870")]
		[NativeMethod]
		[Attribute(Name = "NativeConditionalAttribute", RVA = "0x3C1B0", Offset = "0x3B5B0")]
		private static string GetWebErrorString(UnityWebRequest.UnityWebRequestError err)
		{
			return null;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x104F7E0", Offset = "0x104EBE0", VA = "0x1104F7E0")]
		[VisibleToOtherModules]
		internal static string GetHTTPStatusString(long responseCode)
		{
			return null;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002088 File Offset: 0x00000288
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000003")]
		public bool disposeCertificateHandlerOnDispose
		{
			[Token(Token = "0x6000010")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000011")]
			[Address(RVA = "0x392370", Offset = "0x391770", VA = "0x10392370")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000020A0 File Offset: 0x000002A0
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000004")]
		public bool disposeDownloadHandlerOnDispose
		{
			[Token(Token = "0x6000012")]
			[Address(RVA = "0x5E51F0", Offset = "0x5E45F0", VA = "0x105E51F0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000013")]
			[Address(RVA = "0x1050640", Offset = "0x104FA40", VA = "0x11050640")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000020B8 File Offset: 0x000002B8
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000005")]
		public bool disposeUploadHandlerOnDispose
		{
			[Token(Token = "0x6000014")]
			[Address(RVA = "0x5E51E0", Offset = "0x5E45E0", VA = "0x105E51E0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000015")]
			[Address(RVA = "0x5E5200", Offset = "0x5E4600", VA = "0x105E5200")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x104F580", Offset = "0x104E980", VA = "0x1104F580")]
		internal static IntPtr Create()
		{
			return 0;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x104FCB0", Offset = "0x104F0B0", VA = "0x1104FCB0")]
		[NativeMethod]
		private void Release()
		{
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x104F930", Offset = "0x104ED30", VA = "0x1104F930")]
		internal void InternalDestroy()
		{
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x104FAA0", Offset = "0x104EEA0", VA = "0x1104FAA0")]
		private void InternalSetDefaults()
		{
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x10501F0", Offset = "0x104F5F0", VA = "0x110501F0")]
		public UnityWebRequest(Uri uri, string method)
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x104FFB0", Offset = "0x104F3B0", VA = "0x1104FFB0")]
		public UnityWebRequest(string url, string method, DownloadHandler downloadHandler, UploadHandler uploadHandler)
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x104F700", Offset = "0x104EB00", VA = "0x1104F700", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x104F690", Offset = "0x104EA90", VA = "0x1104F690", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x104F5A0", Offset = "0x104E9A0", VA = "0x1104F5A0")]
		private void DisposeHandlers()
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x104F550", Offset = "0x104E950", VA = "0x1104F550")]
		[NativeThrows]
		internal UnityWebRequestAsyncOperation BeginWebRequest()
		{
			return null;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x104FCE0", Offset = "0x104F0E0", VA = "0x1104FCE0")]
		public UnityWebRequestAsyncOperation SendWebRequest()
		{
			return null;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x104F520", Offset = "0x104E920", VA = "0x1104F520")]
		[NativeMethod]
		public void Abort()
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x104FDB0", Offset = "0x104F1B0", VA = "0x1104FDB0")]
		private UnityWebRequest.UnityWebRequestError SetMethod(UnityWebRequest.UnityWebRequestMethod methodType)
		{
			return UnityWebRequest.UnityWebRequestError.OK;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x104FAC0", Offset = "0x104EEC0", VA = "0x1104FAC0")]
		internal void InternalSetMethod(UnityWebRequest.UnityWebRequestMethod methodType)
		{
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x104FD50", Offset = "0x104F150", VA = "0x1104FD50")]
		private UnityWebRequest.UnityWebRequestError SetCustomMethod(string customMethodName)
		{
			return UnityWebRequest.UnityWebRequestError.OK;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x104F9C0", Offset = "0x104EDC0", VA = "0x1104F9C0")]
		internal void InternalSetCustomMethod(string customMethodName)
		{
		}

		// Token: 0x17000006 RID: 6
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000006")]
		public string method
		{
			[Token(Token = "0x6000026")]
			[Address(RVA = "0x1050730", Offset = "0x104FB30", VA = "0x11050730")]
			set
			{
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x104F7B0", Offset = "0x104EBB0", VA = "0x1104F7B0")]
		private UnityWebRequest.UnityWebRequestError GetError()
		{
			return UnityWebRequest.UnityWebRequestError.OK;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000007")]
		public string error
		{
			[Token(Token = "0x6000028")]
			[Address(RVA = "0x10502F0", Offset = "0x104F6F0", VA = "0x110502F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000008 RID: 8
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000008")]
		private bool use100Continue
		{
			[Token(Token = "0x6000029")]
			[Address(RVA = "0x1050C50", Offset = "0x1050050", VA = "0x11050C50")]
			set
			{
			}
		}

		// Token: 0x17000009 RID: 9
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000009")]
		public bool useHttpContinue
		{
			[Token(Token = "0x600002A")]
			[Address(RVA = "0x1050C80", Offset = "0x1050080", VA = "0x11050C80")]
			set
			{
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000A")]
		public string url
		{
			[Token(Token = "0x600002B")]
			[Address(RVA = "0x104F840", Offset = "0x104EC40", VA = "0x1104F840")]
			get
			{
				return null;
			}
			[Token(Token = "0x600002C")]
			[Address(RVA = "0x1050BE0", Offset = "0x104FFE0", VA = "0x11050BE0")]
			set
			{
			}
		}

		// Token: 0x1700000B RID: 11
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000B")]
		public Uri uri
		{
			[Token(Token = "0x600002D")]
			[Address(RVA = "0x1050B20", Offset = "0x104FF20", VA = "0x11050B20")]
			set
			{
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x104F840", Offset = "0x104EC40", VA = "0x1104F840")]
		private string GetUrl()
		{
			return null;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x104FF80", Offset = "0x104F380", VA = "0x1104FF80")]
		private UnityWebRequest.UnityWebRequestError SetUrl(string url)
		{
			return UnityWebRequest.UnityWebRequestError.OK;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x104FBD0", Offset = "0x104EFD0", VA = "0x1104FBD0")]
		private void InternalSetUrl(string url)
		{
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x1700000C")]
		public long responseCode
		{
			[Token(Token = "0x6000031")]
			[Address(RVA = "0x1050530", Offset = "0x104F930", VA = "0x11050530")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x1700000D")]
		public bool isModifiable
		{
			[Token(Token = "0x6000032")]
			[Address(RVA = "0x10504D0", Offset = "0x104F8D0", VA = "0x110504D0")]
			[NativeMethod]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x1700000E")]
		public bool isDone
		{
			[Token(Token = "0x6000033")]
			[Address(RVA = "0x1050470", Offset = "0x104F870", VA = "0x11050470")]
			[NativeMethod]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x1700000F")]
		public bool isNetworkError
		{
			[Token(Token = "0x6000034")]
			[Address(RVA = "0x1050500", Offset = "0x104F900", VA = "0x11050500")]
			[NativeMethod]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000021A8 File Offset: 0x000003A8
		[Token(Token = "0x17000010")]
		public bool isHttpError
		{
			[Token(Token = "0x6000035")]
			[Address(RVA = "0x10504A0", Offset = "0x104F8A0", VA = "0x110504A0")]
			[NativeMethod]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000021C0 File Offset: 0x000003C0
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x104FBA0", Offset = "0x104EFA0", VA = "0x1104FBA0")]
		[NativeMethod]
		internal UnityWebRequest.UnityWebRequestError InternalSetRequestHeader(string name, string value)
		{
			return UnityWebRequest.UnityWebRequestError.OK;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x104FDE0", Offset = "0x104F1E0", VA = "0x1104FDE0")]
		public void SetRequestHeader(string name, string value)
		{
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x104F810", Offset = "0x104EC10", VA = "0x1104F810")]
		public string GetResponseHeader(string name)
		{
			return null;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x104FF50", Offset = "0x104F350", VA = "0x1104FF50")]
		private UnityWebRequest.UnityWebRequestError SetUploadHandler(UploadHandler uh)
		{
			return UnityWebRequest.UnityWebRequestError.OK;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000011")]
		public UploadHandler uploadHandler
		{
			[Token(Token = "0x600003A")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600003B")]
			[Address(RVA = "0x1050A40", Offset = "0x104FE40", VA = "0x11050A40")]
			set
			{
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000021F0 File Offset: 0x000003F0
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x104FD80", Offset = "0x104F180", VA = "0x1104FD80")]
		private UnityWebRequest.UnityWebRequestError SetDownloadHandler(DownloadHandler dh)
		{
			return UnityWebRequest.UnityWebRequestError.OK;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000012")]
		public DownloadHandler downloadHandler
		{
			[Token(Token = "0x600003D")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x600003E")]
			[Address(RVA = "0x1050650", Offset = "0x104FA50", VA = "0x11050650")]
			set
			{
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002208 File Offset: 0x00000408
		[Token(Token = "0x600003F")]
		[Address(RVA = "0x104FD20", Offset = "0x104F120", VA = "0x1104FD20")]
		private UnityWebRequest.UnityWebRequestError SetCertificateHandler(CertificateHandler ch)
		{
			return UnityWebRequest.UnityWebRequestError.OK;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000013")]
		public CertificateHandler certificateHandler
		{
			[Token(Token = "0x6000040")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000041")]
			[Address(RVA = "0x1050560", Offset = "0x104F960", VA = "0x11050560")]
			set
			{
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002220 File Offset: 0x00000420
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x104FF20", Offset = "0x104F320", VA = "0x1104FF20")]
		private UnityWebRequest.UnityWebRequestError SetTimeoutMsec(int timeout)
		{
			return UnityWebRequest.UnityWebRequestError.OK;
		}

		// Token: 0x17000014 RID: 20
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000014")]
		public int timeout
		{
			[Token(Token = "0x6000043")]
			[Address(RVA = "0x1050930", Offset = "0x104FD30", VA = "0x11050930")]
			set
			{
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x104F8A0", Offset = "0x104ECA0", VA = "0x1104F8A0")]
		public static UnityWebRequest Get(string uri)
		{
			return null;
		}

		// Token: 0x0400000C RID: 12
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000C")]
		[NonSerialized]
		internal IntPtr m_Ptr;

		// Token: 0x0400000D RID: 13
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000D")]
		[NonSerialized]
		internal DownloadHandler m_DownloadHandler;

		// Token: 0x0400000E RID: 14
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000E")]
		[NonSerialized]
		internal UploadHandler m_UploadHandler;

		// Token: 0x0400000F RID: 15
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400000F")]
		[NonSerialized]
		internal CertificateHandler m_CertificateHandler;

		// Token: 0x04000010 RID: 16
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000010")]
		[NonSerialized]
		internal Uri m_Uri;

		// Token: 0x04000011 RID: 17
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000011")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <disposeCertificateHandlerOnDispose>k__BackingField;

		// Token: 0x04000012 RID: 18
		[Cpp2IlInjected.FieldOffset(Offset = "0x1D")]
		[Token(Token = "0x4000012")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <disposeDownloadHandlerOnDispose>k__BackingField;

		// Token: 0x04000013 RID: 19
		[Cpp2IlInjected.FieldOffset(Offset = "0x1E")]
		[Token(Token = "0x4000013")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <disposeUploadHandlerOnDispose>k__BackingField;

		// Token: 0x02000007 RID: 7
		[Token(Token = "0x2000007")]
		internal enum UnityWebRequestMethod
		{
			// Token: 0x04000015 RID: 21
			[Token(Token = "0x4000015")]
			Get,
			// Token: 0x04000016 RID: 22
			[Token(Token = "0x4000016")]
			Post,
			// Token: 0x04000017 RID: 23
			[Token(Token = "0x4000017")]
			Put,
			// Token: 0x04000018 RID: 24
			[Token(Token = "0x4000018")]
			Head,
			// Token: 0x04000019 RID: 25
			[Token(Token = "0x4000019")]
			Custom
		}

		// Token: 0x02000008 RID: 8
		[Token(Token = "0x2000008")]
		internal enum UnityWebRequestError
		{
			// Token: 0x0400001B RID: 27
			[Token(Token = "0x400001B")]
			OK,
			// Token: 0x0400001C RID: 28
			[Token(Token = "0x400001C")]
			Unknown,
			// Token: 0x0400001D RID: 29
			[Token(Token = "0x400001D")]
			SDKError,
			// Token: 0x0400001E RID: 30
			[Token(Token = "0x400001E")]
			UnsupportedProtocol,
			// Token: 0x0400001F RID: 31
			[Token(Token = "0x400001F")]
			MalformattedUrl,
			// Token: 0x04000020 RID: 32
			[Token(Token = "0x4000020")]
			CannotResolveProxy,
			// Token: 0x04000021 RID: 33
			[Token(Token = "0x4000021")]
			CannotResolveHost,
			// Token: 0x04000022 RID: 34
			[Token(Token = "0x4000022")]
			CannotConnectToHost,
			// Token: 0x04000023 RID: 35
			[Token(Token = "0x4000023")]
			AccessDenied,
			// Token: 0x04000024 RID: 36
			[Token(Token = "0x4000024")]
			GenericHttpError,
			// Token: 0x04000025 RID: 37
			[Token(Token = "0x4000025")]
			WriteError,
			// Token: 0x04000026 RID: 38
			[Token(Token = "0x4000026")]
			ReadError,
			// Token: 0x04000027 RID: 39
			[Token(Token = "0x4000027")]
			OutOfMemory,
			// Token: 0x04000028 RID: 40
			[Token(Token = "0x4000028")]
			Timeout,
			// Token: 0x04000029 RID: 41
			[Token(Token = "0x4000029")]
			HTTPPostError,
			// Token: 0x0400002A RID: 42
			[Token(Token = "0x400002A")]
			SSLCannotConnect,
			// Token: 0x0400002B RID: 43
			[Token(Token = "0x400002B")]
			Aborted,
			// Token: 0x0400002C RID: 44
			[Token(Token = "0x400002C")]
			TooManyRedirects,
			// Token: 0x0400002D RID: 45
			[Token(Token = "0x400002D")]
			ReceivedNoData,
			// Token: 0x0400002E RID: 46
			[Token(Token = "0x400002E")]
			SSLNotSupported,
			// Token: 0x0400002F RID: 47
			[Token(Token = "0x400002F")]
			FailedToSendData,
			// Token: 0x04000030 RID: 48
			[Token(Token = "0x4000030")]
			FailedToReceiveData,
			// Token: 0x04000031 RID: 49
			[Token(Token = "0x4000031")]
			SSLCertificateError,
			// Token: 0x04000032 RID: 50
			[Token(Token = "0x4000032")]
			SSLCipherNotAvailable,
			// Token: 0x04000033 RID: 51
			[Token(Token = "0x4000033")]
			SSLCACertError,
			// Token: 0x04000034 RID: 52
			[Token(Token = "0x4000034")]
			UnrecognizedContentEncoding,
			// Token: 0x04000035 RID: 53
			[Token(Token = "0x4000035")]
			LoginFailed,
			// Token: 0x04000036 RID: 54
			[Token(Token = "0x4000036")]
			SSLShutdownFailed,
			// Token: 0x04000037 RID: 55
			[Token(Token = "0x4000037")]
			NoInternetConnection
		}
	}
}
