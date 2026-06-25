using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>Holds values for an object type registered on the service end as a server-activated type object (single call or singleton).</summary>
	// Token: 0x02000470 RID: 1136
	[Token(Token = "0x2000470")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class WellKnownServiceTypeEntry : TypeEntry
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.WellKnownServiceTypeEntry" /> class with the given type name, assembly name, object URI, and <see cref="T:System.Runtime.Remoting.WellKnownObjectMode" />.</summary>
		/// <param name="typeName">The full type name of the server-activated service type.</param>
		/// <param name="assemblyName">The assembly name of the server-activated service type.</param>
		/// <param name="objectUri">The URI of the server-activated object.</param>
		/// <param name="mode">The <see cref="T:System.Runtime.Remoting.WellKnownObjectMode" /> of the type, which defines how the object is activated.</param>
		// Token: 0x06002413 RID: 9235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002413")]
		[Address(RVA = "0x6753F0", Offset = "0x6747F0", VA = "0x106753F0")]
		public WellKnownServiceTypeEntry(string typeName, string assemblyName, string objectUri, WellKnownObjectMode mode)
		{
		}

		/// <summary>Gets the <see cref="T:System.Runtime.Remoting.WellKnownObjectMode" /> of the server-activated service type.</summary>
		/// <returns>The <see cref="T:System.Runtime.Remoting.WellKnownObjectMode" /> of the server-activated service type.</returns>
		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06002414 RID: 9236 RVA: 0x00014B98 File Offset: 0x00012D98
		[Token(Token = "0x170004E2")]
		public WellKnownObjectMode Mode
		{
			[Token(Token = "0x6002414")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return (WellKnownObjectMode)0;
			}
		}

		/// <summary>Gets the <see cref="T:System.Type" /> of the server-activated service type.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the server-activated service type.</returns>
		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06002415 RID: 9237 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004E3")]
		public Type ObjectType
		{
			[Token(Token = "0x6002415")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the URI of the well-known service type.</summary>
		/// <returns>The URI of the server-activated service type.</returns>
		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06002416 RID: 9238 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004E4")]
		public string ObjectUri
		{
			[Token(Token = "0x6002416")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the type name, assembly name, object URI and the <see cref="T:System.Runtime.Remoting.WellKnownObjectMode" /> of the server-activated type as a <see cref="T:System.String" />.</summary>
		/// <returns>The type name, assembly name, object URI, and the <see cref="T:System.Runtime.Remoting.WellKnownObjectMode" /> of the server-activated type as a <see cref="T:System.String" />.</returns>
		// Token: 0x06002417 RID: 9239 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002417")]
		[Address(RVA = "0x675230", Offset = "0x674630", VA = "0x10675230", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04001552 RID: 5458
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001552")]
		private Type obj_type;

		// Token: 0x04001553 RID: 5459
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001553")]
		private string obj_uri;

		// Token: 0x04001554 RID: 5460
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001554")]
		private WellKnownObjectMode obj_mode;
	}
}
