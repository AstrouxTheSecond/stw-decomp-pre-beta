using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001E4 RID: 484
	[Token(Token = "0x20001E4")]
	internal class WebConnectionStream : Stream
	{
		// Token: 0x06000B45 RID: 2885 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B45")]
		[Address(RVA = "0x54F290", Offset = "0x54E690", VA = "0x1054F290")]
		public WebConnectionStream(WebConnection cnc, WebConnectionData data)
		{
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B46")]
		[Address(RVA = "0x54F180", Offset = "0x54E580", VA = "0x1054F180")]
		public WebConnectionStream(WebConnection cnc, HttpWebRequest request)
		{
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00006000 File Offset: 0x00004200
		[Token(Token = "0x6000B47")]
		[Address(RVA = "0x54D520", Offset = "0x54C920", VA = "0x1054D520")]
		private bool CheckAuthHeader(string headerName)
		{
			return default(bool);
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x00006018 File Offset: 0x00004218
		[Token(Token = "0x6000B48")]
		[Address(RVA = "0x54DF60", Offset = "0x54D360", VA = "0x1054DF60")]
		private bool IsNtlmAuth()
		{
			return default(bool);
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B49")]
		[Address(RVA = "0x54D5D0", Offset = "0x54C9D0", VA = "0x1054D5D0")]
		internal void CheckResponseInBuffer()
		{
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000233")]
		internal WebConnection Connection
		{
			[Token(Token = "0x6000B4A")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x00006030 File Offset: 0x00004230
		[Token(Token = "0x17000234")]
		public override int ReadTimeout
		{
			[Token(Token = "0x6000B4B")]
			[Address(RVA = "0x1AAE60", Offset = "0x1AA260", VA = "0x101AAE60", Slot = "13")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x00006048 File Offset: 0x00004248
		[Token(Token = "0x17000235")]
		public override int WriteTimeout
		{
			[Token(Token = "0x6000B4C")]
			[Address(RVA = "0x1C6F00", Offset = "0x1C6300", VA = "0x101C6F00", Slot = "14")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x00006060 File Offset: 0x00004260
		[Token(Token = "0x17000236")]
		internal bool CompleteRequestWritten
		{
			[Token(Token = "0x6000B4D")]
			[Address(RVA = "0x54F590", Offset = "0x54E990", VA = "0x1054F590")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000237 RID: 567
		// (set) Token: 0x06000B4E RID: 2894 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000237")]
		internal bool SendChunked
		{
			[Token(Token = "0x6000B4E")]
			[Address(RVA = "0x54F710", Offset = "0x54EB10", VA = "0x1054F710")]
			set
			{
			}
		}

		// Token: 0x17000238 RID: 568
		// (set) Token: 0x06000B4F RID: 2895 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000238")]
		internal byte[] ReadBuffer
		{
			[Token(Token = "0x6000B4F")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		// Token: 0x17000239 RID: 569
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000239")]
		internal int ReadBufferOffset
		{
			[Token(Token = "0x6000B50")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		// Token: 0x1700023A RID: 570
		// (set) Token: 0x06000B51 RID: 2897 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700023A")]
		internal int ReadBufferSize
		{
			[Token(Token = "0x6000B51")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			set
			{
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000B52 RID: 2898 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700023B")]
		internal byte[] WriteBuffer
		{
			[Token(Token = "0x6000B52")]
			[Address(RVA = "0x54F690", Offset = "0x54EA90", VA = "0x1054F690")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00006078 File Offset: 0x00004278
		[Token(Token = "0x1700023C")]
		internal int WriteBufferLength
		{
			[Token(Token = "0x6000B53")]
			[Address(RVA = "0x54F660", Offset = "0x54EA60", VA = "0x1054F660")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B54")]
		[Address(RVA = "0x54DF00", Offset = "0x54D300", VA = "0x1054DF00")]
		internal void ForceCompletion()
		{
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B55")]
		[Address(RVA = "0x54D590", Offset = "0x54C990", VA = "0x1054D590")]
		internal void CheckComplete()
		{
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B56")]
		[Address(RVA = "0x54E030", Offset = "0x54D430", VA = "0x1054E030")]
		internal void ReadAll()
		{
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B57")]
		[Address(RVA = "0x54EC40", Offset = "0x54E040", VA = "0x1054EC40")]
		private void WriteCallbackWrapper(IAsyncResult r)
		{
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B58")]
		[Address(RVA = "0x54E3B0", Offset = "0x54D7B0", VA = "0x1054E3B0")]
		private void ReadCallbackWrapper(IAsyncResult r)
		{
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x00006090 File Offset: 0x00004290
		[Token(Token = "0x6000B59")]
		[Address(RVA = "0x54E510", Offset = "0x54D910", VA = "0x1054E510", Slot = "27")]
		public override int Read(byte[] buffer, int offset, int size)
		{
			return 0;
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B5A")]
		[Address(RVA = "0x54CB60", Offset = "0x54BF60", VA = "0x1054CB60", Slot = "19")]
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback cb, object state)
		{
			return null;
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x000060A8 File Offset: 0x000042A8
		[Token(Token = "0x6000B5B")]
		[Address(RVA = "0x54D9C0", Offset = "0x54CDC0", VA = "0x1054D9C0", Slot = "20")]
		public override int EndRead(IAsyncResult r)
		{
			return 0;
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B5C")]
		[Address(RVA = "0x54E9F0", Offset = "0x54DDF0", VA = "0x1054E9F0")]
		private void WriteAsyncCB(IAsyncResult r)
		{
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B5D")]
		[Address(RVA = "0x54CEA0", Offset = "0x54C2A0", VA = "0x1054CEA0", Slot = "22")]
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback cb, object state)
		{
			return null;
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B5E")]
		[Address(RVA = "0x54D620", Offset = "0x54CA20", VA = "0x1054D620")]
		private void CheckWriteOverflow(long contentLength, long totalWritten, long size)
		{
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B5F")]
		[Address(RVA = "0x54DCF0", Offset = "0x54D0F0", VA = "0x1054DCF0", Slot = "23")]
		public override void EndWrite(IAsyncResult r)
		{
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B60")]
		[Address(RVA = "0x54EFD0", Offset = "0x54E3D0", VA = "0x1054EFD0", Slot = "29")]
		public override void Write(byte[] buffer, int offset, int size)
		{
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B61")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "17")]
		public override void Flush()
		{
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B62")]
		[Address(RVA = "0x54E690", Offset = "0x54DA90", VA = "0x1054E690")]
		internal void SetHeadersAsync(bool setInternalLength, SimpleAsyncCallback callback)
		{
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x000060C0 File Offset: 0x000042C0
		[Token(Token = "0x6000B63")]
		[Address(RVA = "0x54E720", Offset = "0x54DB20", VA = "0x1054E720")]
		private bool SetHeadersAsync(SimpleAsyncResult result, bool setInternalLength)
		{
			return default(bool);
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x000060D8 File Offset: 0x000042D8
		[Token(Token = "0x1700023D")]
		internal bool RequestWritten
		{
			[Token(Token = "0x6000B64")]
			[Address(RVA = "0x2FF840", Offset = "0x2FEC40", VA = "0x102FF840")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x000060F0 File Offset: 0x000042F0
		[Token(Token = "0x6000B65")]
		[Address(RVA = "0x54EDC0", Offset = "0x54E1C0", VA = "0x1054EDC0")]
		internal bool WriteRequestAsync(SimpleAsyncResult result)
		{
			return default(bool);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B66")]
		[Address(RVA = "0x54DF50", Offset = "0x54D350", VA = "0x1054DF50")]
		internal void InternalClose()
		{
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000B67 RID: 2919 RVA: 0x00006108 File Offset: 0x00004308
		[Token(Token = "0x1700023E")]
		internal bool GetResponseOnClose
		{
			[Token(Token = "0x6000B67")]
			[Address(RVA = "0x54F5A0", Offset = "0x54E9A0", VA = "0x1054F5A0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B68")]
		[Address(RVA = "0x54D6D0", Offset = "0x54CAD0", VA = "0x1054D6D0", Slot = "15")]
		public override void Close()
		{
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B69")]
		[Address(RVA = "0x54E020", Offset = "0x54D420", VA = "0x1054E020")]
		internal void KillBuffer()
		{
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x00006120 File Offset: 0x00004320
		[Token(Token = "0x6000B6A")]
		[Address(RVA = "0x54E640", Offset = "0x54DA40", VA = "0x1054E640", Slot = "25")]
		public override long Seek(long a, SeekOrigin b)
		{
			return 0L;
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B6B")]
		[Address(RVA = "0x54E9A0", Offset = "0x54DDA0", VA = "0x1054E9A0", Slot = "26")]
		public override void SetLength(long a)
		{
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x00006138 File Offset: 0x00004338
		[Token(Token = "0x1700023F")]
		public override bool CanSeek
		{
			[Token(Token = "0x6000B6C")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "8")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x00006150 File Offset: 0x00004350
		[Token(Token = "0x17000240")]
		public override bool CanRead
		{
			[Token(Token = "0x6000B6D")]
			[Address(RVA = "0x54F550", Offset = "0x54E950", VA = "0x1054F550", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x00006168 File Offset: 0x00004368
		[Token(Token = "0x17000241")]
		public override bool CanWrite
		{
			[Token(Token = "0x6000B6E")]
			[Address(RVA = "0x54F570", Offset = "0x54E970", VA = "0x1054F570", Slot = "9")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x00006180 File Offset: 0x00004380
		[Token(Token = "0x17000242")]
		public override long Length
		{
			[Token(Token = "0x6000B6F")]
			[Address(RVA = "0x54F5B0", Offset = "0x54E9B0", VA = "0x1054F5B0", Slot = "10")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x00006198 File Offset: 0x00004398
		// (set) Token: 0x06000B71 RID: 2929 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000243")]
		public override long Position
		{
			[Token(Token = "0x6000B70")]
			[Address(RVA = "0x54F610", Offset = "0x54EA10", VA = "0x1054F610", Slot = "11")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x6000B71")]
			[Address(RVA = "0x54F6C0", Offset = "0x54EAC0", VA = "0x1054F6C0", Slot = "12")]
			set
			{
			}
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000B72")]
		[Address(RVA = "0x54F100", Offset = "0x54E500", VA = "0x1054F100")]
		static WebConnectionStream()
		{
		}

		// Token: 0x040007C2 RID: 1986
		[Token(Token = "0x40007C2")]
		private static byte[] crlf;

		// Token: 0x040007C3 RID: 1987
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007C3")]
		private bool isRead;

		// Token: 0x040007C4 RID: 1988
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007C4")]
		private WebConnection cnc;

		// Token: 0x040007C5 RID: 1989
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40007C5")]
		private HttpWebRequest request;

		// Token: 0x040007C6 RID: 1990
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40007C6")]
		private byte[] readBuffer;

		// Token: 0x040007C7 RID: 1991
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40007C7")]
		private int readBufferOffset;

		// Token: 0x040007C8 RID: 1992
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40007C8")]
		private int readBufferSize;

		// Token: 0x040007C9 RID: 1993
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40007C9")]
		private int stream_length;

		// Token: 0x040007CA RID: 1994
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40007CA")]
		private long contentLength;

		// Token: 0x040007CB RID: 1995
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40007CB")]
		private long totalRead;

		// Token: 0x040007CC RID: 1996
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40007CC")]
		internal long totalWritten;

		// Token: 0x040007CD RID: 1997
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40007CD")]
		private bool nextReadCalled;

		// Token: 0x040007CE RID: 1998
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40007CE")]
		private int pendingReads;

		// Token: 0x040007CF RID: 1999
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40007CF")]
		private int pendingWrites;

		// Token: 0x040007D0 RID: 2000
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40007D0")]
		private ManualResetEvent pending;

		// Token: 0x040007D1 RID: 2001
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40007D1")]
		private bool allowBuffering;

		// Token: 0x040007D2 RID: 2002
		[FieldOffset(Offset = "0x59")]
		[Token(Token = "0x40007D2")]
		private bool sendChunked;

		// Token: 0x040007D3 RID: 2003
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40007D3")]
		private MemoryStream writeBuffer;

		// Token: 0x040007D4 RID: 2004
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40007D4")]
		private bool requestWritten;

		// Token: 0x040007D5 RID: 2005
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40007D5")]
		private byte[] headers;

		// Token: 0x040007D6 RID: 2006
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40007D6")]
		private bool disposed;

		// Token: 0x040007D7 RID: 2007
		[FieldOffset(Offset = "0x69")]
		[Token(Token = "0x40007D7")]
		private bool headersSent;

		// Token: 0x040007D8 RID: 2008
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40007D8")]
		private object locker;

		// Token: 0x040007D9 RID: 2009
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40007D9")]
		private bool initRead;

		// Token: 0x040007DA RID: 2010
		[FieldOffset(Offset = "0x71")]
		[Token(Token = "0x40007DA")]
		private bool read_eof;

		// Token: 0x040007DB RID: 2011
		[FieldOffset(Offset = "0x72")]
		[Token(Token = "0x40007DB")]
		private bool complete_request_written;

		// Token: 0x040007DC RID: 2012
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40007DC")]
		private int read_timeout;

		// Token: 0x040007DD RID: 2013
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40007DD")]
		private int write_timeout;

		// Token: 0x040007DE RID: 2014
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40007DE")]
		private AsyncCallback cb_wrapper;

		// Token: 0x040007DF RID: 2015
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40007DF")]
		internal bool IgnoreIOErrors;

		// Token: 0x040007E0 RID: 2016
		[FieldOffset(Offset = "0x81")]
		[Token(Token = "0x40007E0")]
		[CompilerGenerated]
		private bool <GetResponseOnClose>k__BackingField;

		// Token: 0x020001E5 RID: 485
		[Token(Token = "0x20001E5")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass75_0
		{
			// Token: 0x06000B73 RID: 2931 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B73")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass75_0()
			{
			}

			// Token: 0x06000B74 RID: 2932 RVA: 0x000061B0 File Offset: 0x000043B0
			[Token(Token = "0x6000B74")]
			[Address(RVA = "0x54A2D0", Offset = "0x5496D0", VA = "0x1054A2D0")]
			internal bool <SetHeadersAsync>b__0(SimpleAsyncResult r)
			{
				return default(bool);
			}

			// Token: 0x040007E1 RID: 2017
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40007E1")]
			public WebConnectionStream <>4__this;

			// Token: 0x040007E2 RID: 2018
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40007E2")]
			public bool setInternalLength;
		}

		// Token: 0x020001E6 RID: 486
		[Token(Token = "0x20001E6")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass76_0
		{
			// Token: 0x06000B75 RID: 2933 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B75")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass76_0()
			{
			}

			// Token: 0x06000B76 RID: 2934 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B76")]
			[Address(RVA = "0x54A300", Offset = "0x549700", VA = "0x1054A300")]
			internal void <SetHeadersAsync>b__0(IAsyncResult r)
			{
			}

			// Token: 0x040007E3 RID: 2019
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40007E3")]
			public WebConnectionStream <>4__this;

			// Token: 0x040007E4 RID: 2020
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40007E4")]
			public SimpleAsyncResult result;
		}

		// Token: 0x020001E7 RID: 487
		[Token(Token = "0x20001E7")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass80_0
		{
			// Token: 0x06000B77 RID: 2935 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B77")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass80_0()
			{
			}

			// Token: 0x06000B78 RID: 2936 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B78")]
			[Address(RVA = "0x54A500", Offset = "0x549900", VA = "0x1054A500")]
			internal void <WriteRequestAsync>b__0(SimpleAsyncResult inner)
			{
			}

			// Token: 0x06000B79 RID: 2937 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B79")]
			[Address(RVA = "0x54A670", Offset = "0x549A70", VA = "0x1054A670")]
			internal void <WriteRequestAsync>b__1(IAsyncResult r)
			{
			}

			// Token: 0x040007E5 RID: 2021
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40007E5")]
			public SimpleAsyncResult result;

			// Token: 0x040007E6 RID: 2022
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40007E6")]
			public WebConnectionStream <>4__this;

			// Token: 0x040007E7 RID: 2023
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40007E7")]
			public int length;

			// Token: 0x040007E8 RID: 2024
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40007E8")]
			public byte[] bytes;

			// Token: 0x040007E9 RID: 2025
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40007E9")]
			public AsyncCallback <>9__1;
		}
	}
}
