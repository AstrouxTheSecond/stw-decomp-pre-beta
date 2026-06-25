using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>Holds values for an object type registered on the client as a server-activated type (single call or singleton).</summary>
	// Token: 0x0200046E RID: 1134
	[Token(Token = "0x200046E")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class WellKnownClientTypeEntry : TypeEntry
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.WellKnownClientTypeEntry" /> class with the given type, assembly name, and URL.</summary>
		/// <param name="typeName">The type name of the server-activated type.</param>
		/// <param name="assemblyName">The assembly name of the server-activated type.</param>
		/// <param name="objectUrl">The URL of the server-activated type.</param>
		// Token: 0x0600240E RID: 9230 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600240E")]
		[Address(RVA = "0x675140", Offset = "0x674540", VA = "0x10675140")]
		public WellKnownClientTypeEntry(string typeName, string assemblyName, string objectUrl)
		{
		}

		/// <summary>Gets or sets the URL of the application to activate the type in.</summary>
		/// <returns>The URL of the application to activate the type in.</returns>
		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x0600240F RID: 9231 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004DF")]
		public string ApplicationUrl
		{
			[Token(Token = "0x600240F")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Type" /> of the server-activated client type.</summary>
		/// <returns>Gets the <see cref="T:System.Type" /> of the server-activated client type.</returns>
		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06002410 RID: 9232 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004E0")]
		public Type ObjectType
		{
			[Token(Token = "0x6002410")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the URL of the server-activated client object.</summary>
		/// <returns>The URL of the server-activated client object.</returns>
		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06002411 RID: 9233 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004E1")]
		public string ObjectUrl
		{
			[Token(Token = "0x6002411")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the full type name, assembly name, and object URL of the server-activated client type as a <see cref="T:System.String" />.</summary>
		/// <returns>The full type name, assembly name, and object URL of the server-activated client type as a <see cref="T:System.String" />.</returns>
		// Token: 0x06002412 RID: 9234 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002412")]
		[Address(RVA = "0x675100", Offset = "0x674500", VA = "0x10675100", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400154C RID: 5452
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400154C")]
		private Type obj_type;

		// Token: 0x0400154D RID: 5453
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400154D")]
		private string obj_url;

		// Token: 0x0400154E RID: 5454
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400154E")]
		private string app_url;
	}
}
