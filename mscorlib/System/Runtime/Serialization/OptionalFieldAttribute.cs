using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Specifies that a field can be missing from a serialization stream so that the <see cref="T:System.Runtime.Serialization.Formatters.Binary.BinaryFormatter" /> and the <see cref="T:System.Runtime.Serialization.Formatters.Soap.SoapFormatter" /> does not throw an exception.</summary>
	// Token: 0x02000404 RID: 1028
	[Token(Token = "0x2000404")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x24AB0", Offset = "0x23EB0")]
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class OptionalFieldAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Serialization.OptionalFieldAttribute" /> class.</summary>
		// Token: 0x06002160 RID: 8544 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002160")]
		[Address(RVA = "0x34E390", Offset = "0x34D790", VA = "0x1034E390")]
		public OptionalFieldAttribute()
		{
		}

		/// <summary>Gets or sets a version number to indicate when the optional field was added.</summary>
		/// <returns>The version of the <see cref="T:System.Runtime.Serialization.OptionalFieldAttribute" />.</returns>
		// Token: 0x1700048C RID: 1164
		// (set) Token: 0x06002161 RID: 8545 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700048C")]
		public int VersionAdded
		{
			[Token(Token = "0x6002161")]
			[Address(RVA = "0x34E3B0", Offset = "0x34D7B0", VA = "0x1034E3B0")]
			set
			{
			}
		}

		// Token: 0x040012BF RID: 4799
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012BF")]
		private int versionAdded;
	}
}
