using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Supplies an explicit <see cref="T:System.Guid" /> when an automatic GUID is undesirable.</summary>
	// Token: 0x0200051E RID: 1310
	[Token(Token = "0x200051E")]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Delegate)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x292F0", Offset = "0x286F0")]
	public sealed class GuidAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.GuidAttribute" /> class with the specified GUID.</summary>
		/// <param name="guid">The <see cref="T:System.Guid" /> to be assigned.</param>
		// Token: 0x060026E4 RID: 9956 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026E4")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public GuidAttribute(string guid)
		{
		}

		// Token: 0x040016FE RID: 5886
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40016FE")]
		internal string _val;
	}
}
