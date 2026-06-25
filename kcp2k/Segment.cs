using System;
using System.IO;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x02000015 RID: 21
	[Token(Token = "0x2000010")]
	internal class Segment
	{
		// Token: 0x0600006A RID: 106 RVA: 0x00002264 File Offset: 0x00000464
		[Token(Token = "0x600005F")]
		[Address(RVA = "0x1027930", Offset = "0x1026D30", VA = "0x11027930")]
		internal int Encode(byte[] ptr, int offset)
		{
			return 0;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000060")]
		[Address(RVA = "0x1027A40", Offset = "0x1026E40", VA = "0x11027A40")]
		internal void Reset()
		{
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000061")]
		[Address(RVA = "0x1027AC0", Offset = "0x1026EC0", VA = "0x11027AC0")]
		public Segment()
		{
		}

		// Token: 0x04000098 RID: 152
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400008A")]
		internal uint conv;

		// Token: 0x04000099 RID: 153
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400008B")]
		internal uint cmd;

		// Token: 0x0400009A RID: 154
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400008C")]
		internal uint frg;

		// Token: 0x0400009B RID: 155
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400008D")]
		internal uint wnd;

		// Token: 0x0400009C RID: 156
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400008E")]
		internal uint ts;

		// Token: 0x0400009D RID: 157
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400008F")]
		internal uint sn;

		// Token: 0x0400009E RID: 158
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000090")]
		internal uint una;

		// Token: 0x0400009F RID: 159
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000091")]
		internal uint resendts;

		// Token: 0x040000A0 RID: 160
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000092")]
		internal int rto;

		// Token: 0x040000A1 RID: 161
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000093")]
		internal uint fastack;

		// Token: 0x040000A2 RID: 162
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000094")]
		internal uint xmit;

		// Token: 0x040000A3 RID: 163
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000095")]
		internal MemoryStream data;
	}
}
