using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Indicates that the use of a value tuple on a member is meant to be treated as a tuple with element names.</summary>
	// Token: 0x020004E4 RID: 1252
	[Token(Token = "0x20004E4")]
	[Attribute(Name = "CLSCompliantAttribute", RVA = "0x271B0", Offset = "0x265B0")]
	public sealed class TupleElementNamesAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.TupleElementNamesAttribute" /> class.</summary>
		/// <param name="transformNames">A string array that specifies, in a pre-order depth-first traversal of a type's construction, which value tuple occurrences are meant to carry element names.</param>
		// Token: 0x06002651 RID: 9809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002651")]
		[Address(RVA = "0x6A0A30", Offset = "0x69FE30", VA = "0x106A0A30")]
		public TupleElementNamesAttribute(string[] transformNames)
		{
		}

		// Token: 0x0400165D RID: 5725
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400165D")]
		private readonly string[] _transformNames;
	}
}
