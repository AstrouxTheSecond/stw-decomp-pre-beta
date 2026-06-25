using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000CC RID: 204
	[Token(Token = "0x20000CC")]
	internal class PositionInfo : IXmlLineInfo
	{
		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x00005A90 File Offset: 0x00003C90
		[Token(Token = "0x17000302")]
		public virtual int LineNumber
		{
			[Token(Token = "0x6000A73")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x00005AA8 File Offset: 0x00003CA8
		[Token(Token = "0x17000303")]
		public virtual int LinePosition
		{
			[Token(Token = "0x6000A74")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "7")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A75")]
		[Address(RVA = "0x3D1B50", Offset = "0x3D0F50", VA = "0x103D1B50")]
		public static PositionInfo GetPositionInfo(object o)
		{
			return null;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A76")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public PositionInfo()
		{
		}
	}
}
