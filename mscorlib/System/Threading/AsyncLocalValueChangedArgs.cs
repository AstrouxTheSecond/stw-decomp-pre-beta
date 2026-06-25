using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>The class that provides data change information to <see cref="T:System.Threading.AsyncLocal`1" /> instances that register for change notifications.</summary>
	/// <typeparam name="T">The type of the data.</typeparam>
	// Token: 0x02000309 RID: 777
	[Token(Token = "0x2000309")]
	public struct AsyncLocalValueChangedArgs<T>
	{
		/// <summary>Gets the data's previous value.</summary>
		/// <returns>The data's previous value.</returns>
		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06001BA4 RID: 7076 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001BA5 RID: 7077 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003C6")]
		public T PreviousValue
		{
			[Token(Token = "0x6001BA4")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6001BA5")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			[CompilerGenerated]
			private set
			{
			}
		}

		/// <summary>Gets the data's current value.</summary>
		/// <returns>The data's current value.</returns>
		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06001BA6 RID: 7078 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001BA7 RID: 7079 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003C7")]
		public T CurrentValue
		{
			[Token(Token = "0x6001BA6")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6001BA7")]
			[Address(RVA = "0x31E5F0", Offset = "0x31D9F0", VA = "0x1031E5F0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		/// <summary>Returns a value that indicates whether the value changes because of a change of execution context.</summary>
		/// <returns>
		///   <see langword="true" /> if the value changed because of a change of execution context; otherwise, <see langword="false" />.</returns>
		// Token: 0x170003C8 RID: 968
		// (set) Token: 0x06001BA8 RID: 7080 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003C8")]
		private bool ThreadContextChanged
		{
			[Token(Token = "0x6001BA8")]
			[Address(RVA = "0x394360", Offset = "0x393760", VA = "0x10394360")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BA9")]
		[Address(RVA = "0xB3E290", Offset = "0xB3D690", VA = "0x10B3E290")]
		internal AsyncLocalValueChangedArgs(T previousValue, T currentValue, bool contextChanged)
		{
		}

		// Token: 0x04000F85 RID: 3973
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F85")]
		[CompilerGenerated]
		private T <PreviousValue>k__BackingField;

		// Token: 0x04000F86 RID: 3974
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F86")]
		[CompilerGenerated]
		private T <CurrentValue>k__BackingField;

		// Token: 0x04000F87 RID: 3975
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F87")]
		[CompilerGenerated]
		private bool <ThreadContextChanged>k__BackingField;
	}
}
