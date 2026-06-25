using System;
using System.Reflection;
using Cpp2IlInjected;

namespace Mono
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	internal struct RuntimeGenericParamInfoHandle
	{
		// Token: 0x06000018 RID: 24 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x692E20", Offset = "0x692220", VA = "0x10692E20")]
		internal RuntimeGenericParamInfoHandle(IntPtr ptr)
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000003")]
		internal Type[] Constraints
		{
			[Token(Token = "0x6000019")]
			[Address(RVA = "0x8A6390", Offset = "0x8A5790", VA = "0x108A6390")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002118 File Offset: 0x00000318
		[Token(Token = "0x17000004")]
		internal GenericParameterAttributes Attributes
		{
			[Token(Token = "0x600001A")]
			[Address(RVA = "0x8A6370", Offset = "0x8A5770", VA = "0x108A6370")]
			get
			{
				return GenericParameterAttributes.None;
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x8A6270", Offset = "0x8A5670", VA = "0x108A6270")]
		private Type[] GetConstraints()
		{
			return null;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x8A6240", Offset = "0x8A5640", VA = "0x108A6240")]
		private int GetConstraintsCount()
		{
			return 0;
		}

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000004")]
		private unsafe RuntimeStructs.GenericParamInfo* value;
	}
}
