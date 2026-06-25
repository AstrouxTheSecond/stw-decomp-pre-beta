using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using Mono.Util;

namespace System.IO.Compression
{
	// Token: 0x0200015E RID: 350
	[Token(Token = "0x200015E")]
	internal class DeflateStreamNative
	{
		// Token: 0x0600079A RID: 1946 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600079A")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private DeflateStreamNative()
		{
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600079B")]
		[Address(RVA = "0x846CD0", Offset = "0x8460D0", VA = "0x10846CD0")]
		public static DeflateStreamNative Create(Stream compressedStream, CompressionMode mode, bool gzip)
		{
			return null;
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600079C")]
		[Address(RVA = "0x846ED0", Offset = "0x8462D0", VA = "0x10846ED0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600079D")]
		[Address(RVA = "0x846E30", Offset = "0x846230", VA = "0x10846E30")]
		public void Dispose(bool disposing)
		{
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600079E")]
		[Address(RVA = "0x846FB0", Offset = "0x8463B0", VA = "0x10846FB0")]
		public void Flush()
		{
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00004C08 File Offset: 0x00002E08
		[Token(Token = "0x600079F")]
		[Address(RVA = "0x847100", Offset = "0x846500", VA = "0x10847100")]
		public int ReadZStream(IntPtr buffer, int length)
		{
			return 0;
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007A0")]
		[Address(RVA = "0x847660", Offset = "0x846A60", VA = "0x10847660")]
		public void WriteZStream(IntPtr buffer, int length)
		{
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00004C20 File Offset: 0x00002E20
		[Token(Token = "0x60007A1")]
		[Address(RVA = "0x847280", Offset = "0x846680", VA = "0x10847280")]
		[MonoPInvokeCallback(typeof(DeflateStreamNative.UnmanagedReadOrWrite))]
		private static int UnmanagedRead(IntPtr buffer, int length, IntPtr data)
		{
			return 0;
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00004C38 File Offset: 0x00002E38
		[Token(Token = "0x60007A2")]
		[Address(RVA = "0x847190", Offset = "0x846590", VA = "0x10847190")]
		private int UnmanagedRead(IntPtr buffer, int length)
		{
			return 0;
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00004C50 File Offset: 0x00002E50
		[Token(Token = "0x60007A3")]
		[Address(RVA = "0x8474E0", Offset = "0x8468E0", VA = "0x108474E0")]
		[MonoPInvokeCallback(typeof(DeflateStreamNative.UnmanagedReadOrWrite))]
		private static int UnmanagedWrite(IntPtr buffer, int length, IntPtr data)
		{
			return 0;
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00004C68 File Offset: 0x00002E68
		[Token(Token = "0x60007A4")]
		[Address(RVA = "0x8473E0", Offset = "0x8467E0", VA = "0x108473E0")]
		private int UnmanagedWrite(IntPtr buffer, int length)
		{
			return 0;
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007A5")]
		[Address(RVA = "0x846B50", Offset = "0x845F50", VA = "0x10846B50")]
		private static void CheckResult(int result, string where)
		{
		}

		// Token: 0x060007A6 RID: 1958
		[Token(Token = "0x60007A6")]
		[Address(RVA = "0x846C40", Offset = "0x846040", VA = "0x10846C40")]
		private static extern DeflateStreamNative.SafeDeflateStreamHandle CreateZStream(CompressionMode compress, bool gzip, DeflateStreamNative.UnmanagedReadOrWrite feeder, IntPtr data);

		// Token: 0x060007A7 RID: 1959
		[Token(Token = "0x60007A7")]
		[Address(RVA = "0x846C30", Offset = "0x846030", VA = "0x10846C30")]
		private static extern int CloseZStream(IntPtr stream);

		// Token: 0x060007A8 RID: 1960
		[Token(Token = "0x60007A8")]
		[Address(RVA = "0x847040", Offset = "0x846440", VA = "0x10847040")]
		private static extern int Flush(DeflateStreamNative.SafeDeflateStreamHandle stream);

		// Token: 0x060007A9 RID: 1961
		[Token(Token = "0x60007A9")]
		[Address(RVA = "0x8470A0", Offset = "0x8464A0", VA = "0x108470A0")]
		private static extern int ReadZStream(DeflateStreamNative.SafeDeflateStreamHandle stream, IntPtr buffer, int length);

		// Token: 0x060007AA RID: 1962
		[Token(Token = "0x60007AA")]
		[Address(RVA = "0x8476F0", Offset = "0x846AF0", VA = "0x108476F0")]
		private static extern int WriteZStream(DeflateStreamNative.SafeDeflateStreamHandle stream, IntPtr buffer, int length);

		// Token: 0x040004CF RID: 1231
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004CF")]
		private DeflateStreamNative.UnmanagedReadOrWrite feeder;

		// Token: 0x040004D0 RID: 1232
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004D0")]
		private Stream base_stream;

		// Token: 0x040004D1 RID: 1233
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004D1")]
		private DeflateStreamNative.SafeDeflateStreamHandle z_stream;

		// Token: 0x040004D2 RID: 1234
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40004D2")]
		private GCHandle data;

		// Token: 0x040004D3 RID: 1235
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004D3")]
		private bool disposed;

		// Token: 0x040004D4 RID: 1236
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40004D4")]
		private byte[] io_buffer;

		// Token: 0x0200015F RID: 351
		// (Invoke) Token: 0x060007AC RID: 1964
		[Token(Token = "0x200015F")]
		[Attribute(Name = "UnmanagedFunctionPointerAttribute", RVA = "0x50A0", Offset = "0x44A0")]
		private delegate int UnmanagedReadOrWrite(IntPtr buffer, int length, IntPtr data);

		// Token: 0x02000160 RID: 352
		[Token(Token = "0x2000160")]
		private sealed class SafeDeflateStreamHandle : SafeHandle
		{
			// Token: 0x1700013C RID: 316
			// (get) Token: 0x060007AF RID: 1967 RVA: 0x00004C80 File Offset: 0x00002E80
			[Token(Token = "0x1700013C")]
			public override bool IsInvalid
			{
				[Token(Token = "0x60007AF")]
				[Address(RVA = "0x84E3B0", Offset = "0x84D7B0", VA = "0x1084E3B0", Slot = "5")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x060007B0 RID: 1968 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60007B0")]
			[Address(RVA = "0x84E370", Offset = "0x84D770", VA = "0x1084E370")]
			private SafeDeflateStreamHandle()
			{
			}

			// Token: 0x060007B1 RID: 1969 RVA: 0x00004C98 File Offset: 0x00002E98
			[Token(Token = "0x60007B1")]
			[Address(RVA = "0x84E350", Offset = "0x84D750", VA = "0x1084E350", Slot = "7")]
			protected override bool ReleaseHandle()
			{
				return default(bool);
			}
		}
	}
}
