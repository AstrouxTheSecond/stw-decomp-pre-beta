using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	// Token: 0x020003FF RID: 1023
	[Token(Token = "0x20003FF")]
	internal class ObjectHolderListEnumerator
	{
		// Token: 0x06002150 RID: 8528 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002150")]
		[Address(RVA = "0x34A1C0", Offset = "0x3495C0", VA = "0x1034A1C0")]
		internal ObjectHolderListEnumerator(ObjectHolderList list, bool isFixupEnumerator)
		{
		}

		// Token: 0x06002151 RID: 8529 RVA: 0x00014448 File Offset: 0x00012648
		[Token(Token = "0x6002151")]
		[Address(RVA = "0x34A100", Offset = "0x349500", VA = "0x1034A100")]
		internal bool MoveNext()
		{
			return default(bool);
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06002152 RID: 8530 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000488")]
		internal ObjectHolder Current
		{
			[Token(Token = "0x6002152")]
			[Address(RVA = "0x34A200", Offset = "0x349600", VA = "0x1034A200")]
			get
			{
				return null;
			}
		}

		// Token: 0x040012B2 RID: 4786
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012B2")]
		private bool m_isFixupEnumerator;

		// Token: 0x040012B3 RID: 4787
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40012B3")]
		private ObjectHolderList m_list;

		// Token: 0x040012B4 RID: 4788
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40012B4")]
		private int m_startingVersion;

		// Token: 0x040012B5 RID: 4789
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40012B5")]
		private int m_currPos;
	}
}
