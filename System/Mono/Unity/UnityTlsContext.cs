using System;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using Cpp2IlInjected;
using Mono.Net.Security;
using Mono.Security.Interface;
using Mono.Util;

namespace Mono.Unity
{
	// Token: 0x0200003A RID: 58
	[Token(Token = "0x200003A")]
	internal class UnityTlsContext : MobileTlsContext
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0x5E00F0", Offset = "0x5DF4F0", VA = "0x105E00F0")]
		public UnityTlsContext(MobileAuthenticatedStream parent, bool serverMode, string targetHost, SslProtocols enabledProtocols, X509Certificate serverCertificate, X509CertificateCollection clientCertificates, bool askForClientCert)
		{
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0x5DEC30", Offset = "0x5DE030", VA = "0x105DEC30")]
		private unsafe static void ExtractNativeKeyAndChainFromManagedCertificate(X509Certificate cert, UnityTls.unitytls_errorstate* errorState, out UnityTls.unitytls_x509list* nativeCertChain, out UnityTls.unitytls_key* nativeKey)
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x17000003")]
		public override bool IsAuthenticated
		{
			[Token(Token = "0x60000A2")]
			[Address(RVA = "0x4A7280", Offset = "0x4A6680", VA = "0x104A7280", Slot = "5")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000004")]
		internal override X509Certificate LocalClientCertificate
		{
			[Token(Token = "0x60000A3")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000020A0 File Offset: 0x000002A0
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0x5DF5B0", Offset = "0x5DE9B0", VA = "0x105DF5B0", Slot = "10")]
		public override ValueTuple<int, bool> Read(byte[] buffer, int offset, int count)
		{
			return default(ValueTuple<int, bool>);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0x5DFF50", Offset = "0x5DF350", VA = "0x105DFF50", Slot = "11")]
		public override ValueTuple<int, bool> Write(byte[] buffer, int offset, int count)
		{
			return default(ValueTuple<int, bool>);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A6")]
		[Address(RVA = "0x5DF730", Offset = "0x5DEB30", VA = "0x105DF730", Slot = "12")]
		public override void Shutdown()
		{
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A7")]
		[Address(RVA = "0x5DEB70", Offset = "0x5DDF70", VA = "0x105DEB70", Slot = "13")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A8")]
		[Address(RVA = "0x5DF840", Offset = "0x5DEC40", VA = "0x105DF840", Slot = "6")]
		public override void StartHandshake()
		{
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0x5DF010", Offset = "0x5DE410", VA = "0x105DF010", Slot = "7")]
		public override bool ProcessHandshake()
		{
			return default(bool);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x5DEF10", Offset = "0x5DE310", VA = "0x105DEF10", Slot = "8")]
		public override void FinishHandshake()
		{
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000020E8 File Offset: 0x000002E8
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x5DFCC0", Offset = "0x5DF0C0", VA = "0x105DFCC0")]
		[MonoPInvokeCallback(typeof(UnityTls.unitytls_tlsctx_write_callback))]
		private unsafe static IntPtr WriteCallback(void* userData, byte* data, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
		{
			return 0;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002100 File Offset: 0x00000300
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x5DFD60", Offset = "0x5DF160", VA = "0x105DFD60")]
		private unsafe IntPtr WriteCallback(byte* data, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
		{
			return 0;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x5DF2B0", Offset = "0x5DE6B0", VA = "0x105DF2B0")]
		[MonoPInvokeCallback(typeof(UnityTls.unitytls_tlsctx_read_callback))]
		private unsafe static IntPtr ReadCallback(void* userData, byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
		{
			return 0;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x5DF350", Offset = "0x5DE750", VA = "0x105DF350")]
		private unsafe IntPtr ReadCallback(byte* buffer, IntPtr bufferLen, UnityTls.unitytls_errorstate* errorState)
		{
			return 0;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x5DFA40", Offset = "0x5DEE40", VA = "0x105DFA40")]
		[MonoPInvokeCallback(typeof(UnityTls.unitytls_tlsctx_x509verify_callback))]
		private unsafe static UnityTls.unitytls_x509verify_result VerifyCallback(void* userData, UnityTls.unitytls_x509list_ref chain, UnityTls.unitytls_errorstate* errorState)
		{
			return UnityTls.unitytls_x509verify_result.UNITYTLS_X509VERIFY_SUCCESS;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x5DFAE0", Offset = "0x5DEEE0", VA = "0x105DFAE0")]
		private unsafe UnityTls.unitytls_x509verify_result VerifyCallback(UnityTls.unitytls_x509list_ref chain, UnityTls.unitytls_errorstate* errorState)
		{
			return UnityTls.unitytls_x509verify_result.UNITYTLS_X509VERIFY_SUCCESS;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x5DE700", Offset = "0x5DDB00", VA = "0x105DE700")]
		[MonoPInvokeCallback(typeof(UnityTls.unitytls_tlsctx_certificate_callback))]
		private unsafe static void CertificateCallback(void* userData, UnityTls.unitytls_tlsctx* ctx, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509name* caList, IntPtr caListLen, UnityTls.unitytls_x509list_ref* chain, UnityTls.unitytls_key_ref* key, UnityTls.unitytls_errorstate* errorState)
		{
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x5DE7B0", Offset = "0x5DDBB0", VA = "0x105DE7B0")]
		private unsafe void CertificateCallback(UnityTls.unitytls_tlsctx* ctx, byte* cn, IntPtr cnLen, UnityTls.unitytls_x509name* caList, IntPtr caListLen, UnityTls.unitytls_x509list_ref* chain, UnityTls.unitytls_key_ref* key, UnityTls.unitytls_errorstate* errorState)
		{
		}

		// Token: 0x04000058 RID: 88
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000058")]
		private unsafe UnityTls.unitytls_tlsctx* tlsContext;

		// Token: 0x04000059 RID: 89
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000059")]
		private unsafe UnityTls.unitytls_x509list* requestedClientCertChain;

		// Token: 0x0400005A RID: 90
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400005A")]
		private unsafe UnityTls.unitytls_key* requestedClientKey;

		// Token: 0x0400005B RID: 91
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400005B")]
		private UnityTls.unitytls_tlsctx_read_callback readCallback;

		// Token: 0x0400005C RID: 92
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400005C")]
		private UnityTls.unitytls_tlsctx_write_callback writeCallback;

		// Token: 0x0400005D RID: 93
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400005D")]
		private UnityTls.unitytls_tlsctx_certificate_callback certificateCallback;

		// Token: 0x0400005E RID: 94
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400005E")]
		private UnityTls.unitytls_tlsctx_x509verify_callback verifyCallback;

		// Token: 0x0400005F RID: 95
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400005F")]
		private X509Certificate localClientCertificate;

		// Token: 0x04000060 RID: 96
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000060")]
		private X509Certificate remoteCertificate;

		// Token: 0x04000061 RID: 97
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000061")]
		private MonoTlsConnectionInfo connectioninfo;

		// Token: 0x04000062 RID: 98
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000062")]
		private bool isAuthenticated;

		// Token: 0x04000063 RID: 99
		[Cpp2IlInjected.FieldOffset(Offset = "0x55")]
		[Token(Token = "0x4000063")]
		private bool hasContext;

		// Token: 0x04000064 RID: 100
		[Cpp2IlInjected.FieldOffset(Offset = "0x56")]
		[Token(Token = "0x4000064")]
		private bool closedGraceful;

		// Token: 0x04000065 RID: 101
		[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000065")]
		private byte[] writeBuffer;

		// Token: 0x04000066 RID: 102
		[Cpp2IlInjected.FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000066")]
		private byte[] readBuffer;

		// Token: 0x04000067 RID: 103
		[Cpp2IlInjected.FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000067")]
		private GCHandle handle;

		// Token: 0x04000068 RID: 104
		[Cpp2IlInjected.FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000068")]
		private Exception lastException;
	}
}
