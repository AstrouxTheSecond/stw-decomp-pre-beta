using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Represents a callback delegate that has been registered with a <see cref="T:System.Threading.CancellationToken" />.</summary>
	// Token: 0x020002F5 RID: 757
	[Token(Token = "0x20002F5")]
	public struct CancellationTokenRegistration : IEquatable<CancellationTokenRegistration>, IDisposable
	{
		// Token: 0x06001B27 RID: 6951 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B27")]
		[Address(RVA = "0x8823E0", Offset = "0x8817E0", VA = "0x108823E0")]
		internal CancellationTokenRegistration(CancellationCallbackInfo callbackInfo, SparselyPopulatedArrayAddInfo<CancellationCallbackInfo> registrationInfo)
		{
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x00012228 File Offset: 0x00010428
		[Token(Token = "0x6001B28")]
		[Address(RVA = "0x882380", Offset = "0x881780", VA = "0x10882380")]
		[FriendAccessAllowed]
		internal bool TryDeregister()
		{
			return default(bool);
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Threading.CancellationTokenRegistration" /> class.</summary>
		// Token: 0x06001B29 RID: 6953 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B29")]
		[Address(RVA = "0x882110", Offset = "0x881510", VA = "0x10882110", Slot = "5")]
		public void Dispose()
		{
		}

		/// <summary>Determines whether the current <see cref="T:System.Threading.CancellationTokenRegistration" /> instance is equal to the specified <see cref="T:System.Threading.CancellationTokenRegistration" />.</summary>
		/// <param name="obj">The other object to which to compare this instance.</param>
		/// <returns>True, if both this and <paramref name="obj" /> are equal. False, otherwise.  
		///  Two <see cref="T:System.Threading.CancellationTokenRegistration" /> instances are equal if they both refer to the output of a single call to the same Register method of a <see cref="T:System.Threading.CancellationToken" />.</returns>
		// Token: 0x06001B2A RID: 6954 RVA: 0x00012240 File Offset: 0x00010440
		[Token(Token = "0x6001B2A")]
		[Address(RVA = "0x882200", Offset = "0x881600", VA = "0x10882200", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Determines whether the current <see cref="T:System.Threading.CancellationTokenRegistration" /> instance is equal to the specified <see cref="T:System.Threading.CancellationTokenRegistration" />.</summary>
		/// <param name="other">The other <see cref="T:System.Threading.CancellationTokenRegistration" /> to which to compare this instance.</param>
		/// <returns>True, if both this and <paramref name="other" /> are equal. False, otherwise.  
		///  Two <see cref="T:System.Threading.CancellationTokenRegistration" /> instances are equal if they both refer to the output of a single call to the same Register method of a <see cref="T:System.Threading.CancellationToken" />.</returns>
		// Token: 0x06001B2B RID: 6955 RVA: 0x00012258 File Offset: 0x00010458
		[Token(Token = "0x6001B2B")]
		[Address(RVA = "0x8822B0", Offset = "0x8816B0", VA = "0x108822B0", Slot = "4")]
		public bool Equals(CancellationTokenRegistration other)
		{
			return default(bool);
		}

		/// <summary>Serves as a hash function for a <see cref="T:System.Threading.CancellationTokenRegistration" />.</summary>
		/// <returns>A hash code for the current <see cref="T:System.Threading.CancellationTokenRegistration" /> instance.</returns>
		// Token: 0x06001B2C RID: 6956 RVA: 0x00012270 File Offset: 0x00010470
		[Token(Token = "0x6001B2C")]
		[Address(RVA = "0x882300", Offset = "0x881700", VA = "0x10882300", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000F36 RID: 3894
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F36")]
		private readonly CancellationCallbackInfo m_callbackInfo;

		// Token: 0x04000F37 RID: 3895
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000F37")]
		private readonly SparselyPopulatedArrayAddInfo<CancellationCallbackInfo> m_registrationInfo;
	}
}
