using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>When applied to the member of a type, specifies that the member is not part of a data contract and is not serialized.</summary>
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public sealed class IgnoreDataMemberAttribute : Attribute
	{
	}
}
