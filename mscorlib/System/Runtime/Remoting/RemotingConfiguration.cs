using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>Provides various static methods for configuring the remoting infrastructure.</summary>
	// Token: 0x0200045D RID: 1117
	[Token(Token = "0x200045D")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public static class RemotingConfiguration
	{
		/// <summary>Gets or sets the name of a remoting application.</summary>
		/// <returns>The name of a remoting application.</returns>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels. This exception is thrown only when setting the property value.</exception>
		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06002378 RID: 9080 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002379 RID: 9081 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004D1")]
		public static string ApplicationName
		{
			[Token(Token = "0x6002378")]
			[Address(RVA = "0x5FB8A0", Offset = "0x5FACA0", VA = "0x105FB8A0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002379")]
			[Address(RVA = "0x5FB9B0", Offset = "0x5FADB0", VA = "0x105FB9B0")]
			set
			{
			}
		}

		/// <summary>Gets the ID of the currently executing process.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the ID of the currently executing process.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x0600237A RID: 9082 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004D2")]
		public static string ProcessId
		{
			[Token(Token = "0x600237A")]
			[Address(RVA = "0x5FB8F0", Offset = "0x5FACF0", VA = "0x105FB8F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600237B RID: 9083 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600237B")]
		[Address(RVA = "0x5FA080", Offset = "0x5F9480", VA = "0x105FA080")]
		internal static void LoadDefaultDelayedChannels()
		{
		}

		/// <summary>Checks whether the specified object <see cref="T:System.Type" /> is registered as a remotely activated client type.</summary>
		/// <param name="svrType">The object type to check.</param>
		/// <returns>The <see cref="T:System.Runtime.Remoting.ActivatedClientTypeEntry" /> that corresponds to the specified object type.</returns>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels.</exception>
		// Token: 0x0600237C RID: 9084 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600237C")]
		[Address(RVA = "0x5F9D60", Offset = "0x5F9160", VA = "0x105F9D60")]
		public static ActivatedClientTypeEntry IsRemotelyActivatedClientType(Type svrType)
		{
			return null;
		}

		/// <summary>Checks whether the specified object <see cref="T:System.Type" /> is registered as a well-known client type.</summary>
		/// <param name="svrType">The object <see cref="T:System.Type" /> to check.</param>
		/// <returns>The <see cref="T:System.Runtime.Remoting.WellKnownClientTypeEntry" /> that corresponds to the specified object type.</returns>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels.</exception>
		// Token: 0x0600237D RID: 9085 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600237D")]
		[Address(RVA = "0x5F9EF0", Offset = "0x5F92F0", VA = "0x105F9EF0")]
		public static WellKnownClientTypeEntry IsWellKnownClientType(Type svrType)
		{
			return null;
		}

		/// <summary>Registers an object <see cref="T:System.Type" /> recorded in the provided <see cref="T:System.Runtime.Remoting.ActivatedClientTypeEntry" /> on the client end as a type that can be activated on the server.</summary>
		/// <param name="entry">Configuration settings for the client-activated type.</param>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels.</exception>
		// Token: 0x0600237E RID: 9086 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600237E")]
		[Address(RVA = "0x5FA360", Offset = "0x5F9760", VA = "0x105FA360")]
		public static void RegisterActivatedClientType(ActivatedClientTypeEntry entry)
		{
		}

		/// <summary>Registers an object type recorded in the provided <see cref="T:System.Runtime.Remoting.ActivatedServiceTypeEntry" /> on the service end as one that can be activated on request from a client.</summary>
		/// <param name="entry">Configuration settings for the client-activated type.</param>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels.</exception>
		// Token: 0x0600237F RID: 9087 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600237F")]
		[Address(RVA = "0x5FA5C0", Offset = "0x5F99C0", VA = "0x105FA5C0")]
		public static void RegisterActivatedServiceType(ActivatedServiceTypeEntry entry)
		{
		}

		/// <summary>Registers an object <see cref="T:System.Type" /> recorded in the provided <see cref="T:System.Runtime.Remoting.WellKnownClientTypeEntry" /> on the client end as a well-known type that can be activated on the server.</summary>
		/// <param name="entry">Configuration settings for the well-known type.</param>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels.</exception>
		// Token: 0x06002380 RID: 9088 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002380")]
		[Address(RVA = "0x5FB250", Offset = "0x5FA650", VA = "0x105FB250")]
		public static void RegisterWellKnownClientType(WellKnownClientTypeEntry entry)
		{
		}

		/// <summary>Registers an object <see cref="T:System.Type" /> recorded in the provided <see cref="T:System.Runtime.Remoting.WellKnownServiceTypeEntry" /> on the service end as a well-known type.</summary>
		/// <param name="entry">Configuration settings for the well-known type.</param>
		/// <exception cref="T:System.Security.SecurityException">At least one of the callers higher in the callstack does not have permission to configure remoting types and channels.</exception>
		// Token: 0x06002381 RID: 9089 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002381")]
		[Address(RVA = "0x5FB4B0", Offset = "0x5FA8B0", VA = "0x105FB4B0")]
		public static void RegisterWellKnownServiceType(WellKnownServiceTypeEntry entry)
		{
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002382")]
		[Address(RVA = "0x5FA700", Offset = "0x5F9B00", VA = "0x105FA700")]
		internal static void RegisterChannelTemplate(ChannelData channel)
		{
		}

		// Token: 0x06002383 RID: 9091 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002383")]
		[Address(RVA = "0x5FAE00", Offset = "0x5FA200", VA = "0x105FAE00")]
		internal static void RegisterClientProviderTemplate(ProviderData prov)
		{
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002384")]
		[Address(RVA = "0x5FAE80", Offset = "0x5FA280", VA = "0x105FAE80")]
		internal static void RegisterServerProviderTemplate(ProviderData prov)
		{
		}

		// Token: 0x06002385 RID: 9093 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002385")]
		[Address(RVA = "0x5FA780", Offset = "0x5F9B80", VA = "0x105FA780")]
		internal static void RegisterChannels(ArrayList channels, bool onlyDelayed)
		{
		}

		// Token: 0x06002386 RID: 9094 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002386")]
		[Address(RVA = "0x5FAF00", Offset = "0x5FA300", VA = "0x105FAF00")]
		internal static void RegisterTypes(ArrayList types)
		{
		}

		/// <summary>Indicates whether the server channels in this application domain return filtered or complete exception information to local or remote callers.</summary>
		/// <param name="isLocalRequest">
		///   <see langword="true" /> to specify local callers; <see langword="false" /> to specify remote callers.</param>
		/// <returns>
		///   <see langword="true" /> if only filtered exception information is returned to local or remote callers, as specified by the <paramref name="isLocalRequest" /> parameter; <see langword="false" /> if complete exception information is returned.</returns>
		// Token: 0x06002387 RID: 9095 RVA: 0x00014AC0 File Offset: 0x00012CC0
		[Token(Token = "0x6002387")]
		[Address(RVA = "0x5F9CB0", Offset = "0x5F90B0", VA = "0x105F9CB0")]
		public static bool CustomErrorsEnabled(bool isLocalRequest)
		{
			return default(bool);
		}

		// Token: 0x06002388 RID: 9096 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002388")]
		[Address(RVA = "0x5FB640", Offset = "0x5FAA40", VA = "0x105FB640")]
		internal static void SetCustomErrorsMode(string mode)
		{
		}

		// Token: 0x06002389 RID: 9097 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002389")]
		[Address(RVA = "0x5FB740", Offset = "0x5FAB40", VA = "0x105FB740")]
		static RemotingConfiguration()
		{
		}

		// Token: 0x0400150D RID: 5389
		[Token(Token = "0x400150D")]
		private static string applicationID;

		// Token: 0x0400150E RID: 5390
		[Token(Token = "0x400150E")]
		private static string applicationName;

		// Token: 0x0400150F RID: 5391
		[Token(Token = "0x400150F")]
		private static string processGuid;

		// Token: 0x04001510 RID: 5392
		[Token(Token = "0x4001510")]
		private static bool defaultConfigRead;

		// Token: 0x04001511 RID: 5393
		[Token(Token = "0x4001511")]
		private static bool defaultDelayedConfigRead;

		// Token: 0x04001512 RID: 5394
		[Token(Token = "0x4001512")]
		private static string _errorMode;

		// Token: 0x04001513 RID: 5395
		[Token(Token = "0x4001513")]
		private static Hashtable wellKnownClientEntries;

		// Token: 0x04001514 RID: 5396
		[Token(Token = "0x4001514")]
		private static Hashtable activatedClientEntries;

		// Token: 0x04001515 RID: 5397
		[Token(Token = "0x4001515")]
		private static Hashtable wellKnownServiceEntries;

		// Token: 0x04001516 RID: 5398
		[Token(Token = "0x4001516")]
		private static Hashtable activatedServiceEntries;

		// Token: 0x04001517 RID: 5399
		[Token(Token = "0x4001517")]
		private static Hashtable channelTemplates;

		// Token: 0x04001518 RID: 5400
		[Token(Token = "0x4001518")]
		private static Hashtable clientProviderTemplates;

		// Token: 0x04001519 RID: 5401
		[Token(Token = "0x4001519")]
		private static Hashtable serverProviderTemplates;
	}
}
