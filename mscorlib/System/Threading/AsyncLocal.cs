using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Represents ambient data that is local to a given asynchronous control flow, such as an asynchronous method.</summary>
	/// <typeparam name="T">The type of the ambient data.</typeparam>
	// Token: 0x02000307 RID: 775
	[Token(Token = "0x2000307")]
	public sealed class AsyncLocal<T> : IAsyncLocal
	{
		/// <summary>Instantiates an <see cref="T:System.Threading.AsyncLocal`1" /> local instance that receives change notifications.</summary>
		/// <param name="valueChangedHandler">The delegate that is called whenever the current value changes on any thread.</param>
		// Token: 0x06001B9F RID: 7071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B9F")]
		[Address(RVA = "0x3B9630", Offset = "0x3B8A30", VA = "0x103B9630")]
		public AsyncLocal(Action<AsyncLocalValueChangedArgs<T>> valueChangedHandler)
		{
		}

		/// <summary>Gets or sets the value of the ambient data.</summary>
		/// <returns>The value of the ambient data. If no value has been set, the returned value is default(T).</returns>
		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06001BA0 RID: 7072 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001BA1 RID: 7073 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003C5")]
		public T Value
		{
			[Token(Token = "0x6001BA0")]
			[Address(RVA = "0xB3E3F0", Offset = "0xB3D7F0", VA = "0x10B3E3F0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001BA1")]
			[Address(RVA = "0xB3E480", Offset = "0xB3D880", VA = "0x10B3E480")]
			set
			{
			}
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BA2")]
		[Address(RVA = "0xB3E300", Offset = "0xB3D700", VA = "0x10B3E300", Slot = "4")]
		void IAsyncLocal.OnValueChanged(object previousValueObj, object currentValueObj, bool contextChanged)
		{
		}

		// Token: 0x04000F84 RID: 3972
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F84")]
		private readonly Action<AsyncLocalValueChangedArgs<T>> m_valueChangedHandler;
	}
}
