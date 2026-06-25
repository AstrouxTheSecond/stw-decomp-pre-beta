using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>Implements a base class that holds the configuration information used to activate an instance of a remote type.</summary>
	// Token: 0x0200046C RID: 1132
	[Token(Token = "0x200046C")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class TypeEntry
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.TypeEntry" /> class.</summary>
		// Token: 0x06002406 RID: 9222 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002406")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected TypeEntry()
		{
		}

		/// <summary>Gets the assembly name of the object type configured to be a remote-activated type.</summary>
		/// <returns>The assembly name of the object type configured to be a remote-activated type.</returns>
		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06002407 RID: 9223 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002408 RID: 9224 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004DC")]
		public string AssemblyName
		{
			[Token(Token = "0x6002407")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002408")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		/// <summary>Gets the full type name of the object type configured to be a remote-activated type.</summary>
		/// <returns>The full type name of the object type configured to be a remote-activated type.</returns>
		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06002409 RID: 9225 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600240A RID: 9226 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004DD")]
		public string TypeName
		{
			[Token(Token = "0x6002409")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x600240A")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x04001547 RID: 5447
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001547")]
		private string assembly_name;

		// Token: 0x04001548 RID: 5448
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001548")]
		private string type_name;
	}
}
