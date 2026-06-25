using System;
using System.Diagnostics;
using System.IO;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Cpp2IlInjected;
using Mono.Security.Interface;

namespace Mono.Net.Security
{
	// Token: 0x0200005D RID: 93
	[Token(Token = "0x200005D")]
	internal abstract class MobileAuthenticatedStream : AuthenticatedStream, IMonoSslStream, IDisposable
	{
		// Token: 0x0600015D RID: 349 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600015D")]
		[Address(RVA = "0x5D95D0", Offset = "0x5D89D0", VA = "0x105D95D0")]
		public MobileAuthenticatedStream(Stream innerStream, bool leaveInnerStreamOpen, SslStream owner, MonoTlsSettings settings, MonoTlsProvider provider)
		{
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000025")]
		public MonoTlsSettings Settings
		{
			[Token(Token = "0x600015E")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000026")]
		public MonoTlsProvider Provider
		{
			[Token(Token = "0x600015F")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360", Slot = "51")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000160")]
		[Address(RVA = "0x5D80D0", Offset = "0x5D74D0", VA = "0x105D80D0")]
		internal void CheckThrow(bool authSuccessCheck, bool shutdownCheck = false)
		{
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000161")]
		[Address(RVA = "0x5D84A0", Offset = "0x5D78A0", VA = "0x105D84A0")]
		internal static Exception GetSSPIException(Exception e)
		{
			return null;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000162")]
		[Address(RVA = "0x5D83C0", Offset = "0x5D77C0", VA = "0x105D83C0")]
		internal static Exception GetIOException(Exception e, string message)
		{
			return null;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000163")]
		[Address(RVA = "0x5D9360", Offset = "0x5D8760", VA = "0x105D9360")]
		internal ExceptionDispatchInfo SetException(Exception e)
		{
			return null;
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00002508 File Offset: 0x00000708
		[Token(Token = "0x17000027")]
		private SslProtocols DefaultProtocols
		{
			[Token(Token = "0x6000164")]
			[Address(RVA = "0x5D9760", Offset = "0x5D8B60", VA = "0x105D9760")]
			get
			{
				return SslProtocols.None;
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000165")]
		[Address(RVA = "0x5D7EA0", Offset = "0x5D72A0", VA = "0x105D7EA0", Slot = "32")]
		public void AuthenticateAsClient(string targetHost)
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000166")]
		[Address(RVA = "0x5D7F10", Offset = "0x5D7310", VA = "0x105D7F10", Slot = "33")]
		public void AuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation)
		{
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000167")]
		[Address(RVA = "0x5D7F50", Offset = "0x5D7350", VA = "0x105D7F50", Slot = "34")]
		public void AuthenticateAsServer(X509Certificate serverCertificate, bool clientCertificateRequired, SslProtocols enabledSslProtocols, bool checkCertificateRevocation)
		{
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000028")]
		public AuthenticatedStream AuthenticatedStream
		{
			[Token(Token = "0x6000168")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "47")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000169")]
		[Address(RVA = "0x5D8D00", Offset = "0x5D8100", VA = "0x105D8D00")]
		private Task ProcessAuthentication(bool runSynchronously, bool serverMode, string targetHost, SslProtocols enabledProtocols, X509Certificate serverCertificate, X509CertificateCollection clientCertificates, bool clientCertRequired)
		{
			return null;
		}

		// Token: 0x0600016A RID: 362
		[Token(Token = "0x600016A")]
		[Address(Slot = "52")]
		protected abstract MobileTlsContext CreateContext(bool serverMode, string targetHost, SslProtocols enabledProtocols, X509Certificate serverCertificate, X509CertificateCollection clientCertificates, bool askForClientCert);

		// Token: 0x0600016B RID: 363 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016B")]
		[Address(RVA = "0x5D7FB0", Offset = "0x5D73B0", VA = "0x105D7FB0", Slot = "19")]
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState)
		{
			return null;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00002520 File Offset: 0x00000720
		[Token(Token = "0x600016C")]
		[Address(RVA = "0x5D8360", Offset = "0x5D7760", VA = "0x105D8360", Slot = "20")]
		public override int EndRead(IAsyncResult asyncResult)
		{
			return 0;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016D")]
		[Address(RVA = "0x5D8040", Offset = "0x5D7440", VA = "0x105D8040", Slot = "22")]
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback asyncCallback, object asyncState)
		{
			return null;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600016E")]
		[Address(RVA = "0x5D83A0", Offset = "0x5D77A0", VA = "0x105D83A0", Slot = "23")]
		public override void EndWrite(IAsyncResult asyncResult)
		{
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00002538 File Offset: 0x00000738
		[Token(Token = "0x600016F")]
		[Address(RVA = "0x5D9270", Offset = "0x5D8670", VA = "0x105D9270", Slot = "27")]
		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000170")]
		[Address(RVA = "0x5D9500", Offset = "0x5D8900", VA = "0x105D9500", Slot = "29")]
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000171")]
		[Address(RVA = "0x5D9210", Offset = "0x5D8610", VA = "0x105D9210", Slot = "21")]
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000172")]
		[Address(RVA = "0x5D94A0", Offset = "0x5D88A0", VA = "0x105D94A0", Slot = "24")]
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000173")]
		[Address(RVA = "0x5D9390", Offset = "0x5D8790", VA = "0x105D9390")]
		private Task<int> StartOperation(MobileAuthenticatedStream.OperationType type, AsyncProtocolRequest asyncRequest, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00002550 File Offset: 0x00000750
		[Token(Token = "0x6000174")]
		[Address(RVA = "0x5D8710", Offset = "0x5D7B10", VA = "0x105D8710")]
		internal int InternalRead(byte[] buffer, int offset, int size, out bool outWantMore)
		{
			return 0;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00002568 File Offset: 0x00000768
		[Token(Token = "0x6000175")]
		[Address(RVA = "0x5D8940", Offset = "0x5D7D40", VA = "0x105D8940")]
		private ValueTuple<int, bool> InternalRead(AsyncProtocolRequest asyncRequest, BufferOffsetSize internalBuffer, byte[] buffer, int offset, int size)
		{
			return default(ValueTuple<int, bool>);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00002580 File Offset: 0x00000780
		[Token(Token = "0x6000176")]
		[Address(RVA = "0x5D8BE0", Offset = "0x5D7FE0", VA = "0x105D8BE0")]
		internal bool InternalWrite(byte[] buffer, int offset, int size)
		{
			return default(bool);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00002598 File Offset: 0x00000798
		[Token(Token = "0x6000177")]
		[Address(RVA = "0x5D8A70", Offset = "0x5D7E70", VA = "0x105D8A70")]
		private bool InternalWrite(AsyncProtocolRequest asyncRequest, BufferOffsetSize2 internalBuffer, byte[] buffer, int offset, int size)
		{
			return default(bool);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000178")]
		[Address(RVA = "0x5D8590", Offset = "0x5D7990", VA = "0x105D8590")]
		internal Task<int> InnerRead(bool sync, int requestedSize, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000179")]
		[Address(RVA = "0x5D8650", Offset = "0x5D7A50", VA = "0x105D8650")]
		internal Task InnerWrite(bool sync, CancellationToken cancellationToken)
		{
			return null;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000025B0 File Offset: 0x000007B0
		[Token(Token = "0x600017A")]
		[Address(RVA = "0x5D8DD0", Offset = "0x5D81D0", VA = "0x105D8DD0")]
		internal AsyncOperationStatus ProcessHandshake(AsyncOperationStatus status)
		{
			return AsyncOperationStatus.Initialize;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000025C8 File Offset: 0x000007C8
		[Token(Token = "0x600017B")]
		[Address(RVA = "0x5D8FB0", Offset = "0x5D83B0", VA = "0x105D8FB0")]
		internal ValueTuple<int, bool> ProcessRead(BufferOffsetSize userBuffer)
		{
			return default(ValueTuple<int, bool>);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000025E0 File Offset: 0x000007E0
		[Token(Token = "0x600017C")]
		[Address(RVA = "0x5D90E0", Offset = "0x5D84E0", VA = "0x105D90E0")]
		internal ValueTuple<int, bool> ProcessWrite(BufferOffsetSize userBuffer)
		{
			return default(ValueTuple<int, bool>);
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600017D RID: 381 RVA: 0x000025F8 File Offset: 0x000007F8
		[Token(Token = "0x17000029")]
		public override bool IsAuthenticated
		{
			[Token(Token = "0x600017D")]
			[Address(RVA = "0x5D98A0", Offset = "0x5D8CA0", VA = "0x105D98A0", Slot = "31")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600017E")]
		[Address(RVA = "0x5D8180", Offset = "0x5D7580", VA = "0x105D8180", Slot = "16")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600017F")]
		[Address(RVA = "0x1F4580", Offset = "0x1F3980", VA = "0x101F4580", Slot = "17")]
		public override void Flush()
		{
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002A")]
		public X509Certificate InternalLocalCertificate
		{
			[Token(Token = "0x6000180")]
			[Address(RVA = "0x5D9770", Offset = "0x5D8B70", VA = "0x105D9770", Slot = "50")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00002610 File Offset: 0x00000810
		[Token(Token = "0x6000181")]
		[Address(RVA = "0x5D9310", Offset = "0x5D8710", VA = "0x105D9310", Slot = "25")]
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000182")]
		[Address(RVA = "0x1F4660", Offset = "0x1F3A60", VA = "0x101F4660", Slot = "26")]
		public override void SetLength(long value)
		{
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00002628 File Offset: 0x00000828
		[Token(Token = "0x1700002B")]
		public override bool CanRead
		{
			[Token(Token = "0x6000183")]
			[Address(RVA = "0x5D96B0", Offset = "0x5D8AB0", VA = "0x105D96B0", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00002640 File Offset: 0x00000840
		[Token(Token = "0x1700002C")]
		public override bool CanWrite
		{
			[Token(Token = "0x6000184")]
			[Address(RVA = "0x5D9700", Offset = "0x5D8B00", VA = "0x105D9700", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00002658 File Offset: 0x00000858
		[Token(Token = "0x1700002D")]
		public override bool CanSeek
		{
			[Token(Token = "0x6000185")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00002670 File Offset: 0x00000870
		[Token(Token = "0x1700002E")]
		public override long Length
		{
			[Token(Token = "0x6000186")]
			[Address(RVA = "0x1F4800", Offset = "0x1F3C00", VA = "0x101F4800", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00002688 File Offset: 0x00000888
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700002F")]
		public override long Position
		{
			[Token(Token = "0x6000187")]
			[Address(RVA = "0x1F4830", Offset = "0x1F3C30", VA = "0x101F4830", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x6000188")]
			[Address(RVA = "0x5D99C0", Offset = "0x5D8DC0", VA = "0x105D99C0", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000189 RID: 393 RVA: 0x000026A0 File Offset: 0x000008A0
		[Token(Token = "0x17000030")]
		public override int ReadTimeout
		{
			[Token(Token = "0x6000189")]
			[Address(RVA = "0x3845C0", Offset = "0x3839C0", VA = "0x103845C0", Slot = "13")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600018A RID: 394 RVA: 0x000026B8 File Offset: 0x000008B8
		[Token(Token = "0x17000031")]
		public override int WriteTimeout
		{
			[Token(Token = "0x600018A")]
			[Address(RVA = "0x5D9990", Offset = "0x5D8D90", VA = "0x105D9990", Slot = "14")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600018B")]
		[Address(RVA = "0x5D95A0", Offset = "0x5D89A0", VA = "0x105D95A0")]
		static MobileAuthenticatedStream()
		{
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600018C")]
		[Address(RVA = "0x5D9460", Offset = "0x5D8860", VA = "0x105D9460")]
		[CompilerGenerated]
		private void <InnerWrite>b__67_0()
		{
		}

		// Token: 0x040000D0 RID: 208
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000D0")]
		private MobileTlsContext xobileTlsContext;

		// Token: 0x040000D1 RID: 209
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000D1")]
		private ExceptionDispatchInfo lastException;

		// Token: 0x040000D2 RID: 210
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000D2")]
		private AsyncProtocolRequest asyncHandshakeRequest;

		// Token: 0x040000D3 RID: 211
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000D3")]
		private AsyncProtocolRequest asyncReadRequest;

		// Token: 0x040000D4 RID: 212
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000D4")]
		private AsyncProtocolRequest asyncWriteRequest;

		// Token: 0x040000D5 RID: 213
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000D5")]
		private BufferOffsetSize2 readBuffer;

		// Token: 0x040000D6 RID: 214
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000D6")]
		private BufferOffsetSize2 writeBuffer;

		// Token: 0x040000D7 RID: 215
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000D7")]
		private object ioLock;

		// Token: 0x040000D8 RID: 216
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000D8")]
		private int closeRequested;

		// Token: 0x040000D9 RID: 217
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000D9")]
		private bool shutdown;

		// Token: 0x040000DA RID: 218
		[Token(Token = "0x40000DA")]
		private static int uniqueNameInteger;

		// Token: 0x040000DB RID: 219
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40000DB")]
		[CompilerGenerated]
		private readonly SslStream <SslStream>k__BackingField;

		// Token: 0x040000DC RID: 220
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000DC")]
		[CompilerGenerated]
		private readonly MonoTlsSettings <Settings>k__BackingField;

		// Token: 0x040000DD RID: 221
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40000DD")]
		[CompilerGenerated]
		private readonly MonoTlsProvider <Provider>k__BackingField;

		// Token: 0x040000DE RID: 222
		[Token(Token = "0x40000DE")]
		private static int nextId;

		// Token: 0x040000DF RID: 223
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000DF")]
		internal readonly int ID;

		// Token: 0x0200005E RID: 94
		[Token(Token = "0x200005E")]
		private enum OperationType
		{
			// Token: 0x040000E1 RID: 225
			[Token(Token = "0x40000E1")]
			Read,
			// Token: 0x040000E2 RID: 226
			[Token(Token = "0x40000E2")]
			Write,
			// Token: 0x040000E3 RID: 227
			[Token(Token = "0x40000E3")]
			Shutdown
		}

		// Token: 0x0200005F RID: 95
		[Token(Token = "0x200005F")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <ProcessAuthentication>d__47 : IAsyncStateMachine
		{
			// Token: 0x0600018D RID: 397 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600018D")]
			[Address(RVA = "0x5DCCE0", Offset = "0x5DC0E0", VA = "0x105DCCE0", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x0600018E RID: 398 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600018E")]
			[Address(RVA = "0x5DCC70", Offset = "0x5DC070", VA = "0x105DCC70", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x040000E4 RID: 228
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000E4")]
			public int <>1__state;

			// Token: 0x040000E5 RID: 229
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40000E5")]
			public AsyncTaskMethodBuilder <>t__builder;

			// Token: 0x040000E6 RID: 230
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000E6")]
			public bool serverMode;

			// Token: 0x040000E7 RID: 231
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40000E7")]
			public X509Certificate serverCertificate;

			// Token: 0x040000E8 RID: 232
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40000E8")]
			public string targetHost;

			// Token: 0x040000E9 RID: 233
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40000E9")]
			public MobileAuthenticatedStream <>4__this;

			// Token: 0x040000EA RID: 234
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40000EA")]
			public bool runSynchronously;

			// Token: 0x040000EB RID: 235
			[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
			[Token(Token = "0x40000EB")]
			public SslProtocols enabledProtocols;

			// Token: 0x040000EC RID: 236
			[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
			[Token(Token = "0x40000EC")]
			public X509CertificateCollection clientCertificates;

			// Token: 0x040000ED RID: 237
			[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x40000ED")]
			public bool clientCertRequired;

			// Token: 0x040000EE RID: 238
			[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
			[Token(Token = "0x40000EE")]
			private ConfiguredTaskAwaitable<AsyncProtocolResult>.ConfiguredTaskAwaiter <>u__1;
		}

		// Token: 0x02000060 RID: 96
		[Token(Token = "0x2000060")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <StartOperation>d__58 : IAsyncStateMachine
		{
			// Token: 0x0600018F RID: 399 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600018F")]
			[Address(RVA = "0x5DDCC0", Offset = "0x5DD0C0", VA = "0x105DDCC0", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06000190 RID: 400 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000190")]
			[Address(RVA = "0x5DE260", Offset = "0x5DD660", VA = "0x105DE260", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x040000EF RID: 239
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000EF")]
			public int <>1__state;

			// Token: 0x040000F0 RID: 240
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40000F0")]
			public AsyncTaskMethodBuilder<int> <>t__builder;

			// Token: 0x040000F1 RID: 241
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000F1")]
			public MobileAuthenticatedStream <>4__this;

			// Token: 0x040000F2 RID: 242
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40000F2")]
			public MobileAuthenticatedStream.OperationType type;

			// Token: 0x040000F3 RID: 243
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40000F3")]
			public AsyncProtocolRequest asyncRequest;

			// Token: 0x040000F4 RID: 244
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40000F4")]
			public CancellationToken cancellationToken;

			// Token: 0x040000F5 RID: 245
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40000F5")]
			private ConfiguredTaskAwaitable<AsyncProtocolResult>.ConfiguredTaskAwaiter <>u__1;
		}

		// Token: 0x02000061 RID: 97
		[Token(Token = "0x2000061")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass66_0
		{
			// Token: 0x06000191 RID: 401 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000191")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass66_0()
			{
			}

			// Token: 0x06000192 RID: 402 RVA: 0x000026D0 File Offset: 0x000008D0
			[Token(Token = "0x6000192")]
			[Address(RVA = "0x5DE620", Offset = "0x5DDA20", VA = "0x105DE620")]
			internal int <InnerRead>b__0()
			{
				return 0;
			}

			// Token: 0x040000F6 RID: 246
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40000F6")]
			public MobileAuthenticatedStream <>4__this;

			// Token: 0x040000F7 RID: 247
			[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40000F7")]
			public int len;
		}

		// Token: 0x02000062 RID: 98
		[Token(Token = "0x2000062")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <InnerRead>d__66 : IAsyncStateMachine
		{
			// Token: 0x06000193 RID: 403 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000193")]
			[Address(RVA = "0x5DC650", Offset = "0x5DBA50", VA = "0x105DC650", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06000194 RID: 404 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000194")]
			[Address(RVA = "0x5DC9C0", Offset = "0x5DBDC0", VA = "0x105DC9C0", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x040000F8 RID: 248
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000F8")]
			public int <>1__state;

			// Token: 0x040000F9 RID: 249
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x40000F9")]
			public AsyncTaskMethodBuilder<int> <>t__builder;

			// Token: 0x040000FA RID: 250
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000FA")]
			public MobileAuthenticatedStream <>4__this;

			// Token: 0x040000FB RID: 251
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40000FB")]
			public CancellationToken cancellationToken;

			// Token: 0x040000FC RID: 252
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40000FC")]
			public int requestedSize;

			// Token: 0x040000FD RID: 253
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40000FD")]
			public bool sync;

			// Token: 0x040000FE RID: 254
			[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40000FE")]
			private ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter <>u__1;
		}

		// Token: 0x02000063 RID: 99
		[Token(Token = "0x2000063")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <InnerWrite>d__67 : IAsyncStateMachine
		{
			// Token: 0x06000195 RID: 405 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000195")]
			[Address(RVA = "0x5DCA00", Offset = "0x5DBE00", VA = "0x105DCA00", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x06000196 RID: 406 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000196")]
			[Address(RVA = "0x5DCC70", Offset = "0x5DC070", VA = "0x105DCC70", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x040000FF RID: 255
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000FF")]
			public int <>1__state;

			// Token: 0x04000100 RID: 256
			[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000100")]
			public AsyncTaskMethodBuilder <>t__builder;

			// Token: 0x04000101 RID: 257
			[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000101")]
			public CancellationToken cancellationToken;

			// Token: 0x04000102 RID: 258
			[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000102")]
			public MobileAuthenticatedStream <>4__this;

			// Token: 0x04000103 RID: 259
			[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000103")]
			public bool sync;

			// Token: 0x04000104 RID: 260
			[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000104")]
			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter <>u__1;
		}
	}
}
