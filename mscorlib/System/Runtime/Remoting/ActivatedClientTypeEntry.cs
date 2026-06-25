using System;
using System.Runtime.Remoting.Contexts;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>Holds values for an object type registered on the client end as a type that can be activated on the server.</summary>
	// Token: 0x02000453 RID: 1107
	[Token(Token = "0x2000453")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class ActivatedClientTypeEntry : TypeEntry
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.ActivatedClientTypeEntry" /> class with the given type name, assembly name, and application URL.</summary>
		/// <param name="typeName">The type name of the client activated type.</param>
		/// <param name="assemblyName">The assembly name of the client activated type.</param>
		/// <param name="appUrl">The URL of the application to activate the type in.</param>
		// Token: 0x06002342 RID: 9026 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002342")]
		[Address(RVA = "0x68B2D0", Offset = "0x68A6D0", VA = "0x1068B2D0")]
		public ActivatedClientTypeEntry(string typeName, string assemblyName, string appUrl)
		{
		}

		/// <summary>Gets the URL of the application to activate the type in.</summary>
		/// <returns>The URL of the application to activate the type in.</returns>
		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06002343 RID: 9027 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004BA")]
		public string ApplicationUrl
		{
			[Token(Token = "0x6002343")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the context attributes for the client-activated type.</summary>
		/// <returns>The context attributes for the client activated type.</returns>
		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06002344 RID: 9028 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004BB")]
		public IContextAttribute[] ContextAttributes
		{
			[Token(Token = "0x6002344")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Type" /> of the client-activated type.</summary>
		/// <returns>Gets the <see cref="T:System.Type" /> of the client-activated type.</returns>
		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06002345 RID: 9029 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004BC")]
		public Type ObjectType
		{
			[Token(Token = "0x6002345")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the type name, assembly name, and application URL of the client-activated type as a <see cref="T:System.String" />.</summary>
		/// <returns>The type name, assembly name, and application URL of the client-activated type as a <see cref="T:System.String" />.</returns>
		// Token: 0x06002346 RID: 9030 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002346")]
		[Address(RVA = "0x68B2B0", Offset = "0x68A6B0", VA = "0x1068B2B0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040014F8 RID: 5368
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40014F8")]
		private string applicationUrl;

		// Token: 0x040014F9 RID: 5369
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40014F9")]
		private Type obj_type;
	}
}
