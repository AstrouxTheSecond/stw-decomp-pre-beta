using System;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Provides storage for multiple credentials.</summary>
	// Token: 0x02000163 RID: 355
	[Token(Token = "0x2000163")]
	public class CredentialCache
	{
		/// <summary>Gets the system credentials of the application.</summary>
		/// <returns>An <see cref="T:System.Net.ICredentials" /> that represents the system credentials of the application.</returns>
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700013F")]
		public static ICredentials DefaultCredentials
		{
			[Token(Token = "0x60007B6")]
			[Address(RVA = "0x603DD0", Offset = "0x6031D0", VA = "0x10603DD0")]
			get
			{
				return null;
			}
		}
	}
}
