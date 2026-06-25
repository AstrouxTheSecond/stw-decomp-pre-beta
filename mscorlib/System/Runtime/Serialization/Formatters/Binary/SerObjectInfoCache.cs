using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000442 RID: 1090
	[Token(Token = "0x2000442")]
	internal sealed class SerObjectInfoCache
	{
		// Token: 0x060022A0 RID: 8864 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022A0")]
		[Address(RVA = "0x358650", Offset = "0x357A50", VA = "0x10358650")]
		internal SerObjectInfoCache(string typeName, string assemblyName, bool hasTypeForwardedFrom)
		{
		}

		// Token: 0x060022A1 RID: 8865 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022A1")]
		[Address(RVA = "0x3585D0", Offset = "0x3579D0", VA = "0x103585D0")]
		internal SerObjectInfoCache(Type type)
		{
		}

		// Token: 0x0400144E RID: 5198
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400144E")]
		internal string fullTypeName;

		// Token: 0x0400144F RID: 5199
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400144F")]
		internal string assemblyString;

		// Token: 0x04001450 RID: 5200
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001450")]
		internal bool hasTypeForwardedFrom;

		// Token: 0x04001451 RID: 5201
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001451")]
		internal MemberInfo[] memberInfos;

		// Token: 0x04001452 RID: 5202
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001452")]
		internal string[] memberNames;

		// Token: 0x04001453 RID: 5203
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001453")]
		internal Type[] memberTypes;
	}
}
