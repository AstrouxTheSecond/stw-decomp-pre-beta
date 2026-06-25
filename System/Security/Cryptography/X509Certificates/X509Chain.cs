using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Represents a chain-building engine for <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> certificates.</summary>
	// Token: 0x0200014A RID: 330
	[Token(Token = "0x200014A")]
	public class X509Chain : IDisposable
	{
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000126")]
		internal X509ChainImpl Impl
		{
			[Token(Token = "0x600071A")]
			[Address(RVA = "0x94D0F0", Offset = "0x94C4F0", VA = "0x1094D0F0")]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509Chain" /> class.</summary>
		// Token: 0x0600071B RID: 1819 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600071B")]
		[Address(RVA = "0x94CFE0", Offset = "0x94C3E0", VA = "0x1094CFE0")]
		public X509Chain()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.X509Certificates.X509Chain" /> class specifying a value that indicates whether the machine context should be used.</summary>
		/// <param name="useMachineContext">
		///   <see langword="true" /> to use the machine context; <see langword="false" /> to use the current user context.</param>
		// Token: 0x0600071C RID: 1820 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600071C")]
		[Address(RVA = "0x94CEC0", Offset = "0x94C2C0", VA = "0x1094CEC0")]
		public X509Chain(bool useMachineContext)
		{
		}

		/// <summary>Gets or sets the <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainPolicy" /> to use when building an X.509 certificate chain.</summary>
		/// <returns>The <see cref="T:System.Security.Cryptography.X509Certificates.X509ChainPolicy" /> object associated with this X.509 chain.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value being set for this property is <see langword="null" />.</exception>
		// Token: 0x17000127 RID: 295
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000127")]
		public X509ChainPolicy ChainPolicy
		{
			[Token(Token = "0x600071D")]
			[Address(RVA = "0x94D160", Offset = "0x94C560", VA = "0x1094D160")]
			set
			{
			}
		}

		/// <summary>Releases all of the resources used by this <see cref="T:System.Security.Cryptography.X509Certificates.X509Chain" />.</summary>
		// Token: 0x0600071E RID: 1822 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600071E")]
		[Address(RVA = "0x94CE50", Offset = "0x94C250", VA = "0x1094CE50", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Releases the unmanaged resources used by this <see cref="T:System.Security.Cryptography.X509Certificates.X509Chain" />, and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x0600071F RID: 1823 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600071F")]
		[Address(RVA = "0x94CDD0", Offset = "0x94C1D0", VA = "0x1094CDD0", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000720")]
		[Address(RVA = "0x428810", Offset = "0x427C10", VA = "0x10428810", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x040004A6 RID: 1190
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004A6")]
		private X509ChainImpl impl;
	}
}
