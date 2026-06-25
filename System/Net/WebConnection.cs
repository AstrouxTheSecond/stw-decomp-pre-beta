using System;
using System.Collections;
using System.IO;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Mono.Net.Security;

namespace System.Net
{
	// Token: 0x020001DE RID: 478
	[Token(Token = "0x20001DE")]
	internal class WebConnection
	{
		// Token: 0x06000B05 RID: 2821 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B05")]
		[Address(RVA = "0x5546F0", Offset = "0x553AF0", VA = "0x105546F0")]
		public WebConnection(IWebConnectionState wcs, ServicePoint sPoint)
		{
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x00005E38 File Offset: 0x00004038
		[Token(Token = "0x6000B06")]
		[Address(RVA = "0x550170", Offset = "0x54F570", VA = "0x10550170")]
		private bool CanReuse()
		{
			return default(bool);
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B07")]
		[Address(RVA = "0x550530", Offset = "0x54F930", VA = "0x10550530")]
		private void Connect(HttpWebRequest request)
		{
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x00005E50 File Offset: 0x00004050
		[Token(Token = "0x6000B08")]
		[Address(RVA = "0x550CC0", Offset = "0x5500C0", VA = "0x10550CC0")]
		private bool CreateTunnel(HttpWebRequest request, Uri connectUri, Stream stream, out byte[] buffer)
		{
			return default(bool);
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B09")]
		[Address(RVA = "0x5535B0", Offset = "0x5529B0", VA = "0x105535B0")]
		private WebHeaderCollection ReadHeaders(Stream stream, out byte[] retBuffer, out int status)
		{
			return null;
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B0A")]
		[Address(RVA = "0x551E80", Offset = "0x551280", VA = "0x10551E80")]
		private void FlushContents(Stream stream, int contentLength)
		{
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x00005E68 File Offset: 0x00004068
		[Token(Token = "0x6000B0B")]
		[Address(RVA = "0x550A90", Offset = "0x54FE90", VA = "0x10550A90")]
		private bool CreateStream(HttpWebRequest request)
		{
			return default(bool);
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B0C")]
		[Address(RVA = "0x552590", Offset = "0x551990", VA = "0x10552590")]
		private void HandleError(WebExceptionStatus st, Exception e, string where)
		{
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B0D")]
		[Address(RVA = "0x552F50", Offset = "0x552350", VA = "0x10552F50")]
		private void ReadDone(IAsyncResult result)
		{
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x00005E80 File Offset: 0x00004080
		[Token(Token = "0x6000B0E")]
		[Address(RVA = "0x551E20", Offset = "0x551220", VA = "0x10551E20")]
		private static bool ExpectContent(int statusCode, string method)
		{
			return default(bool);
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B0F")]
		[Address(RVA = "0x552AD0", Offset = "0x551ED0", VA = "0x10552AD0")]
		internal void InitRead()
		{
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x00005E98 File Offset: 0x00004098
		[Token(Token = "0x6000B10")]
		[Address(RVA = "0x551F00", Offset = "0x551300", VA = "0x10551F00")]
		private static int GetResponse(WebConnectionData data, ServicePoint sPoint, byte[] buffer, int max)
		{
			return 0;
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B11")]
		[Address(RVA = "0x5527A0", Offset = "0x551BA0", VA = "0x105527A0")]
		private void InitConnection(HttpWebRequest request)
		{
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B12")]
		[Address(RVA = "0x554180", Offset = "0x553580", VA = "0x10554180")]
		internal EventHandler SendRequest(HttpWebRequest request)
		{
			return null;
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B13")]
		[Address(RVA = "0x554020", Offset = "0x553420", VA = "0x10554020")]
		private void SendNext()
		{
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B14")]
		[Address(RVA = "0x552C20", Offset = "0x552020", VA = "0x10552C20")]
		internal void NextRead()
		{
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00005EB0 File Offset: 0x000040B0
		[Token(Token = "0x6000B15")]
		[Address(RVA = "0x553AA0", Offset = "0x552EA0", VA = "0x10553AA0")]
		private static bool ReadLine(byte[] buffer, ref int start, int max, ref string output)
		{
			return default(bool);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B16")]
		[Address(RVA = "0x54FAE0", Offset = "0x54EEE0", VA = "0x1054FAE0")]
		internal IAsyncResult BeginRead(HttpWebRequest request, byte[] buffer, int offset, int size, AsyncCallback cb, object state)
		{
			return null;
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00005EC8 File Offset: 0x000040C8
		[Token(Token = "0x6000B17")]
		[Address(RVA = "0x551510", Offset = "0x550910", VA = "0x10551510")]
		internal int EndRead(HttpWebRequest request, IAsyncResult result)
		{
			return 0;
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x00005EE0 File Offset: 0x000040E0
		[Token(Token = "0x6000B18")]
		[Address(RVA = "0x551D10", Offset = "0x551110", VA = "0x10551D10")]
		private int EnsureRead(byte[] buffer, int offset, int size)
		{
			return 0;
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00005EF8 File Offset: 0x000040F8
		[Token(Token = "0x6000B19")]
		[Address(RVA = "0x5504B0", Offset = "0x54F8B0", VA = "0x105504B0")]
		private bool CompleteChunkedRead()
		{
			return default(bool);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B1A")]
		[Address(RVA = "0x54FDE0", Offset = "0x54F1E0", VA = "0x1054FDE0")]
		internal IAsyncResult BeginWrite(HttpWebRequest request, byte[] buffer, int offset, int size, AsyncCallback cb, object state)
		{
			return null;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00005F10 File Offset: 0x00004110
		[Token(Token = "0x6000B1B")]
		[Address(RVA = "0x551A30", Offset = "0x550E30", VA = "0x10551A30")]
		internal bool EndWrite(HttpWebRequest request, bool throwOnError, IAsyncResult result)
		{
			return default(bool);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00005F28 File Offset: 0x00004128
		[Token(Token = "0x6000B1C")]
		[Address(RVA = "0x553C50", Offset = "0x553050", VA = "0x10553C50")]
		internal int Read(HttpWebRequest request, byte[] buffer, int offset, int size)
		{
			return 0;
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x00005F40 File Offset: 0x00004140
		[Token(Token = "0x6000B1D")]
		[Address(RVA = "0x554480", Offset = "0x553880", VA = "0x10554480")]
		internal bool Write(HttpWebRequest request, byte[] buffer, int offset, int size, ref string err_msg)
		{
			return default(bool);
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B1E")]
		[Address(RVA = "0x5501A0", Offset = "0x54F5A0", VA = "0x105501A0")]
		internal void Close(bool sendNext)
		{
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B1F")]
		[Address(RVA = "0x54F720", Offset = "0x54EB20", VA = "0x1054F720")]
		private void Abort(object sender, EventArgs args)
		{
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B20")]
		[Address(RVA = "0x554000", Offset = "0x553400", VA = "0x10554000")]
		internal void ResetNtlm()
		{
		}

		// Token: 0x17000226 RID: 550
		// (set) Token: 0x06000B21 RID: 2849 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000226")]
		internal HttpWebRequest PriorityRequest
		{
			[Token(Token = "0x6000B21")]
			[Address(RVA = "0x1DBE50", Offset = "0x1DB250", VA = "0x101DBE50")]
			set
			{
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x00005F58 File Offset: 0x00004158
		// (set) Token: 0x06000B23 RID: 2851 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000227")]
		internal bool NtlmAuthenticated
		{
			[Token(Token = "0x6000B22")]
			[Address(RVA = "0x1F1EF0", Offset = "0x1F12F0", VA = "0x101F1EF0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000B23")]
			[Address(RVA = "0x267AD0", Offset = "0x266ED0", VA = "0x10267AD0")]
			set
			{
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000B25 RID: 2853 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000228")]
		internal NetworkCredential NtlmCredential
		{
			[Token(Token = "0x6000B24")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000B25")]
			[Address(RVA = "0x1DD4C0", Offset = "0x1DC8C0", VA = "0x101DD4C0")]
			set
			{
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x00005F70 File Offset: 0x00004170
		// (set) Token: 0x06000B27 RID: 2855 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000229")]
		internal bool UnsafeAuthenticatedConnectionSharing
		{
			[Token(Token = "0x6000B26")]
			[Address(RVA = "0x4A7230", Offset = "0x4A6630", VA = "0x104A7230")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000B27")]
			[Address(RVA = "0x1F23F0", Offset = "0x1F17F0", VA = "0x101F23F0")]
			set
			{
			}
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B28")]
		[Address(RVA = "0x554380", Offset = "0x553780", VA = "0x10554380")]
		[CompilerGenerated]
		private void <SendRequest>b__41_0(object o)
		{
		}

		// Token: 0x04000792 RID: 1938
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000792")]
		private ServicePoint sPoint;

		// Token: 0x04000793 RID: 1939
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000793")]
		private Stream nstream;

		// Token: 0x04000794 RID: 1940
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000794")]
		internal Socket socket;

		// Token: 0x04000795 RID: 1941
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000795")]
		private object socketLock;

		// Token: 0x04000796 RID: 1942
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000796")]
		private IWebConnectionState state;

		// Token: 0x04000797 RID: 1943
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000797")]
		private WebExceptionStatus status;

		// Token: 0x04000798 RID: 1944
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000798")]
		private bool keepAlive;

		// Token: 0x04000799 RID: 1945
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000799")]
		private byte[] buffer;

		// Token: 0x0400079A RID: 1946
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400079A")]
		private EventHandler abortHandler;

		// Token: 0x0400079B RID: 1947
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400079B")]
		private WebConnection.AbortHelper abortHelper;

		// Token: 0x0400079C RID: 1948
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400079C")]
		internal WebConnectionData Data;

		// Token: 0x0400079D RID: 1949
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400079D")]
		private bool chunkedRead;

		// Token: 0x0400079E RID: 1950
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400079E")]
		private MonoChunkStream chunkStream;

		// Token: 0x0400079F RID: 1951
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400079F")]
		private Queue queue;

		// Token: 0x040007A0 RID: 1952
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40007A0")]
		private bool reused;

		// Token: 0x040007A1 RID: 1953
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40007A1")]
		private int position;

		// Token: 0x040007A2 RID: 1954
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40007A2")]
		private HttpWebRequest priority_request;

		// Token: 0x040007A3 RID: 1955
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40007A3")]
		private NetworkCredential ntlm_credentials;

		// Token: 0x040007A4 RID: 1956
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40007A4")]
		private bool ntlm_authenticated;

		// Token: 0x040007A5 RID: 1957
		[FieldOffset(Offset = "0x51")]
		[Token(Token = "0x40007A5")]
		private bool unsafe_sharing;

		// Token: 0x040007A6 RID: 1958
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40007A6")]
		private WebConnection.NtlmAuthState connect_ntlm_auth_state;

		// Token: 0x040007A7 RID: 1959
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40007A7")]
		private HttpWebRequest connect_request;

		// Token: 0x040007A8 RID: 1960
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40007A8")]
		private Exception connect_exception;

		// Token: 0x040007A9 RID: 1961
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40007A9")]
		private MonoTlsStream tlsStream;

		// Token: 0x020001DF RID: 479
		[Token(Token = "0x20001DF")]
		private enum NtlmAuthState
		{
			// Token: 0x040007AB RID: 1963
			[Token(Token = "0x40007AB")]
			None,
			// Token: 0x040007AC RID: 1964
			[Token(Token = "0x40007AC")]
			Challenge,
			// Token: 0x040007AD RID: 1965
			[Token(Token = "0x40007AD")]
			Response
		}

		// Token: 0x020001E0 RID: 480
		[Token(Token = "0x20001E0")]
		private class AbortHelper
		{
			// Token: 0x06000B29 RID: 2857 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B29")]
			[Address(RVA = "0x543F20", Offset = "0x543320", VA = "0x10543F20")]
			public void Abort(object sender, EventArgs args)
			{
			}

			// Token: 0x06000B2A RID: 2858 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B2A")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public AbortHelper()
			{
			}

			// Token: 0x040007AE RID: 1966
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40007AE")]
			public WebConnection Connection;
		}
	}
}
