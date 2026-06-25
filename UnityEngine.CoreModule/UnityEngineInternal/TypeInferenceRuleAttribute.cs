using System;
using Cpp2IlInjected;

namespace UnityEngineInternal
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	[Serializable]
	public class TypeInferenceRuleAttribute : Attribute
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000003")]
		[Address(RVA = "0xCA9DB0", Offset = "0xCA91B0", VA = "0x10CA9DB0")]
		public TypeInferenceRuleAttribute(TypeInferenceRules rule)
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public TypeInferenceRuleAttribute(string rule)
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000009 RID: 9
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000009")]
		private readonly string _rule;
	}
}
