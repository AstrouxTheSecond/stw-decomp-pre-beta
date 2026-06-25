using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000A9 RID: 169
	[Token(Token = "0x20000A9")]
	internal sealed class XmlChildEnumerator : IEnumerator
	{
		// Token: 0x06000832 RID: 2098 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000832")]
		[Address(RVA = "0x385AF0", Offset = "0x384EF0", VA = "0x10385AF0")]
		internal XmlChildEnumerator(XmlNode container)
		{
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x00004F50 File Offset: 0x00003150
		[Token(Token = "0x6000833")]
		[Address(RVA = "0x3859D0", Offset = "0x384DD0", VA = "0x103859D0", Slot = "4")]
		bool IEnumerator.MoveNext()
		{
			return default(bool);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00004F68 File Offset: 0x00003168
		[Token(Token = "0x6000834")]
		[Address(RVA = "0x3859D0", Offset = "0x384DD0", VA = "0x103859D0")]
		internal bool MoveNext()
		{
			return default(bool);
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000835")]
		[Address(RVA = "0x385A40", Offset = "0x384E40", VA = "0x10385A40", Slot = "6")]
		void IEnumerator.Reset()
		{
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000222")]
		object IEnumerator.Current
		{
			[Token(Token = "0x6000836")]
			[Address(RVA = "0x385A80", Offset = "0x384E80", VA = "0x10385A80", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000223")]
		internal XmlNode Current
		{
			[Token(Token = "0x6000837")]
			[Address(RVA = "0x385A80", Offset = "0x384E80", VA = "0x10385A80")]
			get
			{
				return null;
			}
		}

		// Token: 0x040004D7 RID: 1239
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004D7")]
		internal XmlNode container;

		// Token: 0x040004D8 RID: 1240
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004D8")]
		internal XmlNode child;

		// Token: 0x040004D9 RID: 1241
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004D9")]
		internal bool isFirst;
	}
}
