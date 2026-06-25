using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000011 RID: 17
	[Token(Token = "0x2000011")]
	[NativeType]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E750", Offset = "0x2DB50")]
	[Attribute(Name = "NativeTypeAttribute", RVA = "0x2E750", Offset = "0x2DB50")]
	public struct HumanBone
	{
		// Token: 0x0400002E RID: 46
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002E")]
		private string m_BoneName;

		// Token: 0x0400002F RID: 47
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400002F")]
		private string m_HumanName;

		// Token: 0x04000030 RID: 48
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000030")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2E900", Offset = "0x2DD00")]
		public HumanLimit limit;
	}
}
