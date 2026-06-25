using System;
using Cpp2IlInjected;

namespace System.Configuration
{
	/// <summary>Represents a configuration element within a configuration file.</summary>
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public abstract class ConfigurationElement
	{
		/// <summary>Gets the collection of properties.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationPropertyCollection" /> of properties for the element.</returns>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000001")]
		protected internal virtual ConfigurationPropertyCollection Properties
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x1072120", Offset = "0x1071520", VA = "0x11072120", Slot = "4")]
			get
			{
				return null;
			}
		}

		/// <summary>Indicates whether this configuration element has been modified since it was last saved or loaded, when implemented in a derived class.</summary>
		/// <returns>
		///   <see langword="true" /> if the element has been modified; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000006 RID: 6 RVA: 0x00002070 File Offset: 0x00000270
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x1072090", Offset = "0x1071490", VA = "0x11072090", Slot = "5")]
		protected internal virtual bool IsModified()
		{
			return default(bool);
		}

		/// <summary>Resets the internal state of the <see cref="T:System.Configuration.ConfigurationElement" /> object, including the locks and the properties collections.</summary>
		/// <param name="parentElement">The parent node of the configuration element.</param>
		// Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x10720F0", Offset = "0x10714F0", VA = "0x110720F0", Slot = "6")]
		protected internal virtual void Reset(ConfigurationElement parentElement)
		{
		}

		/// <summary>Resets the value of the <see cref="M:System.Configuration.ConfigurationElement.IsModified" /> method to <see langword="false" /> when implemented in a derived class.</summary>
		// Token: 0x06000008 RID: 8 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x10720C0", Offset = "0x10714C0", VA = "0x110720C0", Slot = "7")]
		protected internal virtual void ResetModified()
		{
		}
	}
}
