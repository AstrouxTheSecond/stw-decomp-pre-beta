using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000093 RID: 147
	[Token(Token = "0x2000093")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xCDC0", Offset = "0xC1C0")]
	internal class PlayerConnectionInternal : IPlayerEditorConnectionNative
	{
		// Token: 0x06000497 RID: 1175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000497")]
		[Address(RVA = "0xA27250", Offset = "0xA26650", VA = "0x10A27250", Slot = "6")]
		void IPlayerEditorConnectionNative.SendMessage(Guid messageId, byte[] data, int playerId)
		{
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00004E90 File Offset: 0x00003090
		[Token(Token = "0x6000498")]
		[Address(RVA = "0xA27340", Offset = "0xA26740", VA = "0x10A27340", Slot = "7")]
		bool IPlayerEditorConnectionNative.TrySendMessage(Guid messageId, byte[] data, int playerId)
		{
			return default(bool);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000499")]
		[Address(RVA = "0xA27140", Offset = "0xA26540", VA = "0x10A27140", Slot = "8")]
		void IPlayerEditorConnectionNative.Poll()
		{
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600049A")]
		[Address(RVA = "0xA271F0", Offset = "0xA265F0", VA = "0x10A271F0", Slot = "9")]
		void IPlayerEditorConnectionNative.RegisterInternal(Guid messageId)
		{
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600049B")]
		[Address(RVA = "0xA27430", Offset = "0xA26830", VA = "0x10A27430", Slot = "10")]
		void IPlayerEditorConnectionNative.UnregisterInternal(Guid messageId)
		{
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600049C")]
		[Address(RVA = "0xA27100", Offset = "0xA26500", VA = "0x10A27100", Slot = "4")]
		void IPlayerEditorConnectionNative.Initialize()
		{
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00004EA8 File Offset: 0x000030A8
		[Token(Token = "0x600049D")]
		[Address(RVA = "0xA27120", Offset = "0xA26520", VA = "0x10A27120", Slot = "11")]
		bool IPlayerEditorConnectionNative.IsConnected()
		{
			return default(bool);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600049E")]
		[Address(RVA = "0xA270E0", Offset = "0xA264E0", VA = "0x10A270E0", Slot = "5")]
		void IPlayerEditorConnectionNative.DisconnectAll()
		{
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00004EC0 File Offset: 0x000030C0
		[Token(Token = "0x600049F")]
		[Address(RVA = "0xA27120", Offset = "0xA26520", VA = "0x10A27120")]
		[FreeFunction]
		private static bool IsConnected()
		{
			return default(bool);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A0")]
		[Address(RVA = "0xA27100", Offset = "0xA26500", VA = "0x10A27100")]
		[FreeFunction]
		private static void Initialize()
		{
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A1")]
		[Address(RVA = "0xA27160", Offset = "0xA26560", VA = "0x10A27160")]
		[FreeFunction]
		private static void RegisterInternal(string messageId)
		{
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A2")]
		[Address(RVA = "0xA27490", Offset = "0xA26890", VA = "0x10A27490")]
		[FreeFunction]
		private static void UnregisterInternal(string messageId)
		{
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A3")]
		[Address(RVA = "0xA27190", Offset = "0xA26590", VA = "0x10A27190")]
		[FreeFunction]
		private static void SendMessage(string messageId, byte[] data, int playerId)
		{
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00004ED8 File Offset: 0x000030D8
		[Token(Token = "0x60004A4")]
		[Address(RVA = "0xA271C0", Offset = "0xA265C0", VA = "0x10A271C0")]
		[FreeFunction]
		private static bool TrySendMessage(string messageId, byte[] data, int playerId)
		{
			return default(bool);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A5")]
		[Address(RVA = "0xA27140", Offset = "0xA26540", VA = "0x10A27140")]
		[FreeFunction]
		private static void PollInternal()
		{
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A6")]
		[Address(RVA = "0xA270E0", Offset = "0xA264E0", VA = "0x10A270E0")]
		[FreeFunction]
		private static void DisconnectAll()
		{
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A7")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public PlayerConnectionInternal()
		{
		}
	}
}
