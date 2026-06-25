using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000014 RID: 20
	[Token(Token = "0x2000013")]
	internal interface ITweenValue
	{
		// Token: 0x06000055 RID: 85
		[Token(Token = "0x6000055")]
		[Address(Slot = "0")]
		void TweenValue(float floatPercentage);

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000056 RID: 86
		[Token(Token = "0x1700000B")]
		bool ignoreTimeScale { [Token(Token = "0x6000056")] [Address(Slot = "1")] get; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000057 RID: 87
		[Token(Token = "0x1700000C")]
		float duration { [Token(Token = "0x6000057")] [Address(Slot = "2")] get; }

		// Token: 0x06000058 RID: 88
		[Token(Token = "0x6000058")]
		[Address(Slot = "3")]
		bool ValidTarget();
	}
}
