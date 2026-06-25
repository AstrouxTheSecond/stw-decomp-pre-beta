using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200042F RID: 1071
	[Token(Token = "0x200042F")]
	[Serializable]
	internal enum BinaryHeaderEnum
	{
		// Token: 0x0400138C RID: 5004
		[Token(Token = "0x400138C")]
		SerializedStreamHeader,
		// Token: 0x0400138D RID: 5005
		[Token(Token = "0x400138D")]
		Object,
		// Token: 0x0400138E RID: 5006
		[Token(Token = "0x400138E")]
		ObjectWithMap,
		// Token: 0x0400138F RID: 5007
		[Token(Token = "0x400138F")]
		ObjectWithMapAssemId,
		// Token: 0x04001390 RID: 5008
		[Token(Token = "0x4001390")]
		ObjectWithMapTyped,
		// Token: 0x04001391 RID: 5009
		[Token(Token = "0x4001391")]
		ObjectWithMapTypedAssemId,
		// Token: 0x04001392 RID: 5010
		[Token(Token = "0x4001392")]
		ObjectString,
		// Token: 0x04001393 RID: 5011
		[Token(Token = "0x4001393")]
		Array,
		// Token: 0x04001394 RID: 5012
		[Token(Token = "0x4001394")]
		MemberPrimitiveTyped,
		// Token: 0x04001395 RID: 5013
		[Token(Token = "0x4001395")]
		MemberReference,
		// Token: 0x04001396 RID: 5014
		[Token(Token = "0x4001396")]
		ObjectNull,
		// Token: 0x04001397 RID: 5015
		[Token(Token = "0x4001397")]
		MessageEnd,
		// Token: 0x04001398 RID: 5016
		[Token(Token = "0x4001398")]
		Assembly,
		// Token: 0x04001399 RID: 5017
		[Token(Token = "0x4001399")]
		ObjectNullMultiple256,
		// Token: 0x0400139A RID: 5018
		[Token(Token = "0x400139A")]
		ObjectNullMultiple,
		// Token: 0x0400139B RID: 5019
		[Token(Token = "0x400139B")]
		ArraySinglePrimitive,
		// Token: 0x0400139C RID: 5020
		[Token(Token = "0x400139C")]
		ArraySingleObject,
		// Token: 0x0400139D RID: 5021
		[Token(Token = "0x400139D")]
		ArraySingleString,
		// Token: 0x0400139E RID: 5022
		[Token(Token = "0x400139E")]
		CrossAppDomainMap,
		// Token: 0x0400139F RID: 5023
		[Token(Token = "0x400139F")]
		CrossAppDomainString,
		// Token: 0x040013A0 RID: 5024
		[Token(Token = "0x40013A0")]
		CrossAppDomainAssembly,
		// Token: 0x040013A1 RID: 5025
		[Token(Token = "0x40013A1")]
		MethodCall,
		// Token: 0x040013A2 RID: 5026
		[Token(Token = "0x40013A2")]
		MethodReturn
	}
}
