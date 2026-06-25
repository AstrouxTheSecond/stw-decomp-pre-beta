using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200044E RID: 1102
	[Token(Token = "0x200044E")]
	internal sealed class ValueFixup
	{
		// Token: 0x06002333 RID: 9011 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002333")]
		[Address(RVA = "0x35D400", Offset = "0x35C800", VA = "0x1035D400")]
		internal ValueFixup(Array arrayObj, int[] indexMap)
		{
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002334")]
		[Address(RVA = "0x35D430", Offset = "0x35C830", VA = "0x1035D430")]
		internal ValueFixup(object memberObject, string memberName, ReadObjectInfo objectInfo)
		{
		}

		// Token: 0x06002335 RID: 9013 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002335")]
		[Address(RVA = "0x35D190", Offset = "0x35C590", VA = "0x1035D190")]
		internal void Fixup(ParseRecord record, ParseRecord parent)
		{
		}

		// Token: 0x040014D2 RID: 5330
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40014D2")]
		internal ValueFixupEnum valueFixupEnum;

		// Token: 0x040014D3 RID: 5331
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40014D3")]
		internal Array arrayObj;

		// Token: 0x040014D4 RID: 5332
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40014D4")]
		internal int[] indexMap;

		// Token: 0x040014D5 RID: 5333
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40014D5")]
		internal object header;

		// Token: 0x040014D6 RID: 5334
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40014D6")]
		internal object memberObject;

		// Token: 0x040014D7 RID: 5335
		[Token(Token = "0x40014D7")]
		internal static MemberInfo valueInfo;

		// Token: 0x040014D8 RID: 5336
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40014D8")]
		internal ReadObjectInfo objectInfo;

		// Token: 0x040014D9 RID: 5337
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40014D9")]
		internal string memberName;
	}
}
