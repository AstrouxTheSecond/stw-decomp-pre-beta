using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>Holds values for an object type registered on the service end as one that can be activated on request from a client.</summary>
	// Token: 0x02000454 RID: 1108
	[Token(Token = "0x2000454")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class ActivatedServiceTypeEntry : TypeEntry
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.ActivatedServiceTypeEntry" /> class with the given type name and assembly name.</summary>
		/// <param name="typeName">The type name of the client-activated service type.</param>
		/// <param name="assemblyName">The assembly name of the client-activated service type.</param>
		// Token: 0x06002347 RID: 9031 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002347")]
		[Address(RVA = "0x68B3E0", Offset = "0x68A7E0", VA = "0x1068B3E0")]
		public ActivatedServiceTypeEntry(string typeName, string assemblyName)
		{
		}

		/// <summary>Gets the <see cref="T:System.Type" /> of the client-activated service type.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the client-activated service type.</returns>
		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06002348 RID: 9032 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004BD")]
		public Type ObjectType
		{
			[Token(Token = "0x6002348")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the type and assembly name of the client-activated service type as a <see cref="T:System.String" />.</summary>
		/// <returns>The type and assembly name of the client-activated service type as a <see cref="T:System.String" />.</returns>
		// Token: 0x06002349 RID: 9033 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002349")]
		[Address(RVA = "0x68B3C0", Offset = "0x68A7C0", VA = "0x1068B3C0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040014FA RID: 5370
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40014FA")]
		private Type obj_type;
	}
}
