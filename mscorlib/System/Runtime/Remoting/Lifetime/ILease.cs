using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Lifetime
{
	/// <summary>Defines a lifetime lease object that is used by the remoting lifetime service.</summary>
	// Token: 0x02000477 RID: 1143
	[Token(Token = "0x2000477")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface ILease
	{
		/// <summary>Gets the amount of time remaining on the lease.</summary>
		/// <returns>The amount of time remaining on the lease.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06002442 RID: 9282
		[Token(Token = "0x170004E9")]
		TimeSpan CurrentLeaseTime { [Token(Token = "0x6002442")] [Address(Slot = "0")] get; }

		/// <summary>Gets the current <see cref="T:System.Runtime.Remoting.Lifetime.LeaseState" /> of the lease.</summary>
		/// <returns>The current <see cref="T:System.Runtime.Remoting.Lifetime.LeaseState" /> of the lease.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06002443 RID: 9283
		[Token(Token = "0x170004EA")]
		LeaseState CurrentState { [Token(Token = "0x6002443")] [Address(Slot = "1")] get; }

		/// <summary>Gets or sets the amount of time by which a call to the remote object renews the <see cref="P:System.Runtime.Remoting.Lifetime.ILease.CurrentLeaseTime" />.</summary>
		/// <returns>The amount of time by which a call to the remote object renews the <see cref="P:System.Runtime.Remoting.Lifetime.ILease.CurrentLeaseTime" />.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06002444 RID: 9284
		[Token(Token = "0x170004EB")]
		TimeSpan RenewOnCallTime { [Token(Token = "0x6002444")] [Address(Slot = "2")] get; }

		/// <summary>Renews a lease for the specified time.</summary>
		/// <param name="renewalTime">The length of time to renew the lease by.</param>
		/// <returns>The new expiration time of the lease.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x06002445 RID: 9285
		[Token(Token = "0x6002445")]
		[Address(Slot = "3")]
		TimeSpan Renew(TimeSpan renewalTime);
	}
}
