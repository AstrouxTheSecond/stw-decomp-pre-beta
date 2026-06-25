using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Represents type declarations for class types, interface types, array types, value types, enumeration types, type parameters, generic type definitions, and open or closed constructed generic types.</summary>
	// Token: 0x0200022E RID: 558
	[Token(Token = "0x200022E")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public abstract class TypeInfo : Type, IReflectableType
	{
		// Token: 0x0600133A RID: 4922 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600133A")]
		[Address(RVA = "0x6A0F50", Offset = "0x6A0350", VA = "0x106A0F50")]
		[FriendAccessAllowed]
		internal TypeInfo()
		{
		}

		/// <summary>Returns a representation of the current type as a <see cref="T:System.Reflection.TypeInfo" /> object.</summary>
		/// <returns>A reference to the current type.</returns>
		// Token: 0x0600133B RID: 4923 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600133B")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "121")]
		TypeInfo IReflectableType.GetTypeInfo()
		{
			return null;
		}

		/// <summary>Gets a collection of the fields defined by the current type.</summary>
		/// <returns>A collection of the fields defined by the current type.</returns>
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001F5")]
		public virtual IEnumerable<FieldInfo> DeclaredFields
		{
			[Token(Token = "0x600133C")]
			[Address(RVA = "0x6A0FA0", Offset = "0x6A03A0", VA = "0x106A0FA0", Slot = "122")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a collection of the interfaces implemented by the current type.</summary>
		/// <returns>A collection of the interfaces implemented by the current type.</returns>
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001F6")]
		public virtual IEnumerable<Type> ImplementedInterfaces
		{
			[Token(Token = "0x600133D")]
			[Address(RVA = "0x6A0FC0", Offset = "0x6A03C0", VA = "0x106A0FC0", Slot = "123")]
			get
			{
				return null;
			}
		}
	}
}
