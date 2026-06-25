using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Specifies flags that describe the attributes of a field.</summary>
	// Token: 0x02000211 RID: 529
	[Token(Token = "0x2000211")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6E50", Offset = "0x6250")]
	[Serializable]
	public enum FieldAttributes
	{
		/// <summary>Specifies the access level of a given field.</summary>
		// Token: 0x04000A25 RID: 2597
		[Token(Token = "0x4000A25")]
		FieldAccessMask = 7,
		/// <summary>Specifies that the field cannot be referenced.</summary>
		// Token: 0x04000A26 RID: 2598
		[Token(Token = "0x4000A26")]
		PrivateScope = 0,
		/// <summary>Specifies that the field is accessible only by the parent type.</summary>
		// Token: 0x04000A27 RID: 2599
		[Token(Token = "0x4000A27")]
		Private = 1,
		/// <summary>Specifies that the field is accessible only by subtypes in this assembly.</summary>
		// Token: 0x04000A28 RID: 2600
		[Token(Token = "0x4000A28")]
		FamANDAssem = 2,
		/// <summary>Specifies that the field is accessible throughout the assembly.</summary>
		// Token: 0x04000A29 RID: 2601
		[Token(Token = "0x4000A29")]
		Assembly = 3,
		/// <summary>Specifies that the field is accessible only by type and subtypes.</summary>
		// Token: 0x04000A2A RID: 2602
		[Token(Token = "0x4000A2A")]
		Family = 4,
		/// <summary>Specifies that the field is accessible by subtypes anywhere, as well as throughout this assembly.</summary>
		// Token: 0x04000A2B RID: 2603
		[Token(Token = "0x4000A2B")]
		FamORAssem = 5,
		/// <summary>Specifies that the field is accessible by any member for whom this scope is visible.</summary>
		// Token: 0x04000A2C RID: 2604
		[Token(Token = "0x4000A2C")]
		Public = 6,
		/// <summary>Specifies that the field represents the defined type, or else it is per-instance.</summary>
		// Token: 0x04000A2D RID: 2605
		[Token(Token = "0x4000A2D")]
		Static = 16,
		/// <summary>Specifies that the field is initialized only, and can be set only in the body of a constructor.</summary>
		// Token: 0x04000A2E RID: 2606
		[Token(Token = "0x4000A2E")]
		InitOnly = 32,
		/// <summary>Specifies that the field's value is a compile-time (static or early bound) constant. Any attempt to set it throws a <see cref="T:System.FieldAccessException" />.</summary>
		// Token: 0x04000A2F RID: 2607
		[Token(Token = "0x4000A2F")]
		Literal = 64,
		/// <summary>Specifies that the field does not have to be serialized when the type is remoted.</summary>
		// Token: 0x04000A30 RID: 2608
		[Token(Token = "0x4000A30")]
		NotSerialized = 128,
		/// <summary>Specifies a special method, with the name describing how the method is special.</summary>
		// Token: 0x04000A31 RID: 2609
		[Token(Token = "0x4000A31")]
		SpecialName = 512,
		/// <summary>Reserved for future use.</summary>
		// Token: 0x04000A32 RID: 2610
		[Token(Token = "0x4000A32")]
		PinvokeImpl = 8192,
		/// <summary>Reserved.</summary>
		// Token: 0x04000A33 RID: 2611
		[Token(Token = "0x4000A33")]
		ReservedMask = 38144,
		/// <summary>Specifies that the common language runtime (metadata internal APIs) should check the name encoding.</summary>
		// Token: 0x04000A34 RID: 2612
		[Token(Token = "0x4000A34")]
		RTSpecialName = 1024,
		/// <summary>Specifies that the field has marshaling information.</summary>
		// Token: 0x04000A35 RID: 2613
		[Token(Token = "0x4000A35")]
		HasFieldMarshal = 4096,
		/// <summary>Specifies that the field has a default value.</summary>
		// Token: 0x04000A36 RID: 2614
		[Token(Token = "0x4000A36")]
		HasDefault = 32768,
		/// <summary>Specifies that the field has a relative virtual address (RVA). The RVA is the location of the method body in the current image, as an address relative to the start of the image file in which it is located.</summary>
		// Token: 0x04000A37 RID: 2615
		[Token(Token = "0x4000A37")]
		HasFieldRVA = 256
	}
}
