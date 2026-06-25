using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Lifetime
{
	/// <summary>Controls the.NET remoting lifetime services.</summary>
	// Token: 0x0200047E RID: 1150
	[Token(Token = "0x200047E")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class LifetimeServices
	{
		// Token: 0x0600245F RID: 9311 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600245F")]
		[Address(RVA = "0x5F1C60", Offset = "0x5F1060", VA = "0x105F1C60")]
		static LifetimeServices()
		{
		}

		/// <summary>Gets or sets the time interval between each activation of the lease manager to clean up expired leases.</summary>
		/// <returns>The default amount of time the lease manager sleeps after checking for expired leases.</returns>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels. This exception is thrown only when setting the property value.</exception>
		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06002460 RID: 9312 RVA: 0x00014C58 File Offset: 0x00012E58
		// (set) Token: 0x06002461 RID: 9313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004EF")]
		public static TimeSpan LeaseManagerPollTime
		{
			[Token(Token = "0x6002460")]
			[Address(RVA = "0x5F1DA0", Offset = "0x5F11A0", VA = "0x105F1DA0")]
			get
			{
				return default(TimeSpan);
			}
			[Token(Token = "0x6002461")]
			[Address(RVA = "0x5F1EE0", Offset = "0x5F12E0", VA = "0x105F1EE0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the initial lease time span for an <see cref="T:System.AppDomain" />.</summary>
		/// <returns>The initial lease <see cref="T:System.TimeSpan" /> for objects that can have leases in the <see cref="T:System.AppDomain" />.</returns>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels. This exception is thrown only when setting the property value.</exception>
		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06002462 RID: 9314 RVA: 0x00014C70 File Offset: 0x00012E70
		// (set) Token: 0x06002463 RID: 9315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004F0")]
		public static TimeSpan LeaseTime
		{
			[Token(Token = "0x6002462")]
			[Address(RVA = "0x5F1DF0", Offset = "0x5F11F0", VA = "0x105F1DF0")]
			get
			{
				return default(TimeSpan);
			}
			[Token(Token = "0x6002463")]
			[Address(RVA = "0x5F1F60", Offset = "0x5F1360", VA = "0x105F1F60")]
			set
			{
			}
		}

		/// <summary>Gets or sets the amount of time by which the lease is extended every time a call comes in on the server object.</summary>
		/// <returns>The <see cref="T:System.TimeSpan" /> by which a lifetime lease in the current <see cref="T:System.AppDomain" /> is extended after each call.</returns>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels. This exception is thrown only when setting the property value.</exception>
		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06002464 RID: 9316 RVA: 0x00014C88 File Offset: 0x00012E88
		// (set) Token: 0x06002465 RID: 9317 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004F1")]
		public static TimeSpan RenewOnCallTime
		{
			[Token(Token = "0x6002464")]
			[Address(RVA = "0x5F1E40", Offset = "0x5F1240", VA = "0x105F1E40")]
			get
			{
				return default(TimeSpan);
			}
			[Token(Token = "0x6002465")]
			[Address(RVA = "0x5F2020", Offset = "0x5F1420", VA = "0x105F2020")]
			set
			{
			}
		}

		/// <summary>Gets or sets the amount of time the lease manager waits for a sponsor to return with a lease renewal time.</summary>
		/// <returns>The initial sponsorship time-out.</returns>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels. This exception is thrown only when setting the property value.</exception>
		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06002466 RID: 9318 RVA: 0x00014CA0 File Offset: 0x00012EA0
		// (set) Token: 0x06002467 RID: 9319 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004F2")]
		public static TimeSpan SponsorshipTimeout
		{
			[Token(Token = "0x6002466")]
			[Address(RVA = "0x5F1E90", Offset = "0x5F1290", VA = "0x105F1E90")]
			get
			{
				return default(TimeSpan);
			}
			[Token(Token = "0x6002467")]
			[Address(RVA = "0x5F20E0", Offset = "0x5F14E0", VA = "0x105F20E0")]
			set
			{
			}
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002468")]
		[Address(RVA = "0x5F1BF0", Offset = "0x5F0FF0", VA = "0x105F1BF0")]
		internal static void TrackLifetime(ServerIdentity identity)
		{
		}

		// Token: 0x04001577 RID: 5495
		[Token(Token = "0x4001577")]
		private static TimeSpan _leaseManagerPollTime;

		// Token: 0x04001578 RID: 5496
		[Token(Token = "0x4001578")]
		private static TimeSpan _leaseTime;

		// Token: 0x04001579 RID: 5497
		[Token(Token = "0x4001579")]
		private static TimeSpan _renewOnCallTime;

		// Token: 0x0400157A RID: 5498
		[Token(Token = "0x400157A")]
		private static TimeSpan _sponsorshipTimeout;

		// Token: 0x0400157B RID: 5499
		[Token(Token = "0x400157B")]
		private static LeaseManager _leaseManager;
	}
}
