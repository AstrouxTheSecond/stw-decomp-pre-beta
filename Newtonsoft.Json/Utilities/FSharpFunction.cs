using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000053 RID: 83
	[Token(Token = "0x2000053")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x17670", Offset = "0x16A70")]
	[Attribute(Name = "NullableAttribute", RVA = "0x17670", Offset = "0x16A70")]
	internal class FSharpFunction
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A4")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		public FSharpFunction(object instance, [Attribute(Name = "NullableAttribute", RVA = "0x21280", Offset = "0x20680")] MethodCall<object, object> invoker)
		{
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001A5")]
		[Address(RVA = "0x43DD70", Offset = "0x43D170", VA = "0x1043DD70")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public object Invoke(params object[] args)
		{
			return null;
		}

		// Token: 0x04000170 RID: 368
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000170")]
		private readonly object _instance;

		// Token: 0x04000171 RID: 369
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000171")]
		[Attribute(Name = "NullableAttribute", RVA = "0x210A0", Offset = "0x204A0")]
		private readonly MethodCall<object, object> _invoker;
	}
}
