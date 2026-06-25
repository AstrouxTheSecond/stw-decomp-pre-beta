using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000CD RID: 205
	[Token(Token = "0x20000CD")]
	internal class ReaderPositionInfo : PositionInfo
	{
		// Token: 0x06000A77 RID: 2679 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A77")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public ReaderPositionInfo(IXmlLineInfo lineInfo)
		{
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x00005AC0 File Offset: 0x00003CC0
		[Token(Token = "0x17000304")]
		public override int LineNumber
		{
			[Token(Token = "0x6000A78")]
			[Address(RVA = "0x3D2A10", Offset = "0x3D1E10", VA = "0x103D2A10", Slot = "6")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x00005AD8 File Offset: 0x00003CD8
		[Token(Token = "0x17000305")]
		public override int LinePosition
		{
			[Token(Token = "0x6000A79")]
			[Address(RVA = "0x3D2A60", Offset = "0x3D1E60", VA = "0x103D2A60", Slot = "7")]
			get
			{
				return 0;
			}
		}

		// Token: 0x04000567 RID: 1383
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000567")]
		private IXmlLineInfo lineInfo;
	}
}
