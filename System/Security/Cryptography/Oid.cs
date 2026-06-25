using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Represents a cryptographic object identifier. This class cannot be inherited.</summary>
	// Token: 0x02000132 RID: 306
	[Token(Token = "0x2000132")]
	public sealed class Oid
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Oid" /> class using a string value of an <see cref="T:System.Security.Cryptography.Oid" /> object.</summary>
		/// <param name="oid">An object identifier.</param>
		// Token: 0x06000698 RID: 1688 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000698")]
		[Address(RVA = "0x5481C0", Offset = "0x5475C0", VA = "0x105481C0")]
		public Oid(string oid)
		{
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000699")]
		[Address(RVA = "0x548200", Offset = "0x547600", VA = "0x10548200")]
		internal Oid(string oid, OidGroup group, bool lookupFriendlyName)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Oid" /> class using the specified value and friendly name.</summary>
		/// <param name="value">The dotted number of the identifier.</param>
		/// <param name="friendlyName">The friendly name of the identifier.</param>
		// Token: 0x0600069A RID: 1690 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600069A")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		public Oid(string value, string friendlyName)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.Oid" /> class using the specified <see cref="T:System.Security.Cryptography.Oid" /> object.</summary>
		/// <param name="oid">The object identifier information to use to create the new object identifier.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="oid" /> is <see langword="null" />.</exception>
		// Token: 0x0600069B RID: 1691 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600069B")]
		[Address(RVA = "0x548250", Offset = "0x547650", VA = "0x10548250")]
		public Oid(Oid oid)
		{
		}

		/// <summary>Gets or sets the dotted number of the identifier.</summary>
		/// <returns>The dotted number of the identifier.</returns>
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600069D RID: 1693 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000FE")]
		public string Value
		{
			[Token(Token = "0x600069C")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600069D")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the friendly name of the identifier.</summary>
		/// <returns>The friendly name of the identifier.</returns>
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000FF")]
		public string FriendlyName
		{
			[Token(Token = "0x600069E")]
			[Address(RVA = "0x5482D0", Offset = "0x5476D0", VA = "0x105482D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000437 RID: 1079
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000437")]
		private string m_value;

		// Token: 0x04000438 RID: 1080
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000438")]
		private string m_friendlyName;

		// Token: 0x04000439 RID: 1081
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000439")]
		private OidGroup m_group;
	}
}
