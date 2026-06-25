using System;
using Cpp2IlInjected;

namespace UnityEngine.PostProcessing
{
	// Token: 0x02000103 RID: 259
	[Token(Token = "0x2000103")]
	[Serializable]
	public sealed class ColorGradingCurve
	{
		// Token: 0x06002BB8 RID: 11192 RVA: 0x000EDEBC File Offset: 0x000EC0BC
		[Token(Token = "0x6002BB8")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float ODJDBMDDDHD(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x000EDF04 File Offset: 0x000EC104
		[Token(Token = "0x6002BB9")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float EEBIJPILKFP(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BBA RID: 11194 RVA: 0x000EDF4C File Offset: 0x000EC14C
		[Token(Token = "0x6002BBA")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float LENJGAIMELD(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BBB RID: 11195 RVA: 0x000EDF94 File Offset: 0x000EC194
		[Token(Token = "0x6002BBB")]
		[Address(RVA = "0xF16E50", Offset = "0xF16250", VA = "0x10F16E50")]
		public void GPOIDEIOMJC()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BBC RID: 11196 RVA: 0x000EE02C File Offset: 0x000EC22C
		[Token(Token = "0x6002BBC")]
		[Address(RVA = "0xF15DA0", Offset = "0xF151A0", VA = "0x10F15DA0")]
		public float KLPKMIACHEN(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 0)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BBD RID: 11197 RVA: 0x000EE074 File Offset: 0x000EC274
		[Token(Token = "0x6002BBD")]
		[Address(RVA = "0xF15DA0", Offset = "0xF151A0", VA = "0x10F15DA0")]
		public float IKEPCKLAKDD(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 0)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BBE RID: 11198 RVA: 0x000EE0BC File Offset: 0x000EC2BC
		[Token(Token = "0x6002BBE")]
		[Address(RVA = "0xF15DA0", Offset = "0xF151A0", VA = "0x10F15DA0")]
		public float ALGJFDOIOLL(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 0)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BBF RID: 11199 RVA: 0x000EE104 File Offset: 0x000EC304
		[Token(Token = "0x6002BBF")]
		[Address(RVA = "0xF18950", Offset = "0xF17D50", VA = "0x10F18950")]
		public void PGGMHIFECKC()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BC0 RID: 11200 RVA: 0x000EE19C File Offset: 0x000EC39C
		[Token(Token = "0x6002BC0")]
		[Address(RVA = "0xF18B20", Offset = "0xF17F20", VA = "0x10F18B20")]
		public void PPKMMPFHHNP()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BC1 RID: 11201 RVA: 0x000EE234 File Offset: 0x000EC434
		[Token(Token = "0x6002BC1")]
		[Address(RVA = "0xF16550", Offset = "0xF15950", VA = "0x10F16550")]
		public void EPPFAOOGAHK()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				Keyframe keyframe3;
				keyframe3.m_OutTangent = outWeight2;
				keyframe3.m_WeightedMode = (int)outWeight2;
				int num = internalLoopingCurve3.AddKey(keyframe3);
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BC2 RID: 11202 RVA: 0x000EE2E8 File Offset: 0x000EC4E8
		[Token(Token = "0x6002BC2")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float NLIPEEPEDAH(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BC3 RID: 11203 RVA: 0x000EE330 File Offset: 0x000EC530
		[Token(Token = "0x6002BC3")]
		[Address(RVA = "0xF17750", Offset = "0xF16B50", VA = "0x10F17750")]
		public void IJPOLJBNGGJ()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				Keyframe keyframe3;
				keyframe3.m_OutTangent = outWeight2;
				keyframe3.m_WeightedMode = (int)outWeight2;
				int num = internalLoopingCurve3.AddKey(keyframe3);
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BC4 RID: 11204 RVA: 0x000EE3E4 File Offset: 0x000EC5E4
		[Token(Token = "0x6002BC4")]
		[Address(RVA = "0xF15DA0", Offset = "0xF151A0", VA = "0x10F15DA0")]
		public float EGBKEGHCNBC(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 0)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BC5 RID: 11205 RVA: 0x000EE42C File Offset: 0x000EC62C
		[Token(Token = "0x6002BC5")]
		[Address(RVA = "0xF15E10", Offset = "0xF15210", VA = "0x10F15E10")]
		public void BCNPIJNPOHJ()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				Keyframe keyframe3;
				keyframe3.m_OutTangent = outWeight2;
				keyframe3.m_WeightedMode = (int)outWeight2;
				int num = internalLoopingCurve3.AddKey(keyframe3);
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BC6 RID: 11206 RVA: 0x000EE4E0 File Offset: 0x000EC6E0
		[Token(Token = "0x6002BC6")]
		[Address(RVA = "0xF16AB0", Offset = "0xF15EB0", VA = "0x10F16AB0")]
		public void FOLBFGFMOLI()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				Keyframe keyframe3;
				keyframe3.m_OutTangent = outWeight2;
				keyframe3.m_WeightedMode = (int)outWeight2;
				int num = internalLoopingCurve3.AddKey(keyframe3);
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BC7 RID: 11207 RVA: 0x000EE594 File Offset: 0x000EC794
		[Token(Token = "0x6002BC7")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float ANPLCNOEKNG(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BC8 RID: 11208 RVA: 0x000EE5DC File Offset: 0x000EC7DC
		[Token(Token = "0x6002BC8")]
		[Address(RVA = "0xF15DA0", Offset = "0xF151A0", VA = "0x10F15DA0")]
		public float FDJOMIPBPND(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 0)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BC9 RID: 11209 RVA: 0x000EE624 File Offset: 0x000EC824
		[Token(Token = "0x6002BC9")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float LCEKFFNNHNK(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BCA RID: 11210 RVA: 0x000EE66C File Offset: 0x000EC86C
		[Token(Token = "0x6002BCA")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float NFBJCLLBKIJ(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BCB RID: 11211 RVA: 0x000EE6B4 File Offset: 0x000EC8B4
		[Token(Token = "0x6002BCB")]
		[Address(RVA = "0xF15DA0", Offset = "0xF151A0", VA = "0x10F15DA0")]
		public float FGIOIEHHDOO(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 0)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BCC RID: 11212 RVA: 0x000EE6FC File Offset: 0x000EC8FC
		[Token(Token = "0x6002BCC")]
		[Address(RVA = "0xF171F0", Offset = "0xF165F0", VA = "0x10F171F0")]
		public void HMJDHCDHHLI()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				Keyframe keyframe3;
				keyframe3.m_OutTangent = outWeight2;
				keyframe3.m_WeightedMode = (int)outWeight2;
				int num = internalLoopingCurve3.AddKey(keyframe3);
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BCD RID: 11213 RVA: 0x000EE7B0 File Offset: 0x000EC9B0
		[Token(Token = "0x6002BCD")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float MGNAJIABPMO(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BCE RID: 11214 RVA: 0x000EE7F8 File Offset: 0x000EC9F8
		[Token(Token = "0x6002BCE")]
		[Address(RVA = "0xF17CC0", Offset = "0xF170C0", VA = "0x10F17CC0")]
		public void JHEAJGBAHBK()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				Keyframe keyframe3;
				keyframe3.m_OutTangent = outWeight2;
				keyframe3.m_WeightedMode = (int)outWeight2;
				int num = internalLoopingCurve3.AddKey(keyframe3);
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x000EE8AC File Offset: 0x000ECAAC
		[Token(Token = "0x6002BCF")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float AKFLNCBNCCB(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x000EE8F4 File Offset: 0x000ECAF4
		[Token(Token = "0x6002BD0")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float EEILGLHDIEO(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x000EE93C File Offset: 0x000ECB3C
		[Token(Token = "0x6002BD1")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float FCCCPLEKPPJ(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BD2 RID: 11218 RVA: 0x000EE984 File Offset: 0x000ECB84
		[Token(Token = "0x6002BD2")]
		[Address(RVA = "0xF15DA0", Offset = "0xF151A0", VA = "0x10F15DA0")]
		public float LKPLFHFKIIM(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 0)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BD3 RID: 11219 RVA: 0x000EE9CC File Offset: 0x000ECBCC
		[Token(Token = "0x6002BD3")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float ONNPBEPJAHN(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x000EEA14 File Offset: 0x000ECC14
		[Token(Token = "0x6002BD4")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float BDKPLOGNOIB(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x000EEA5C File Offset: 0x000ECC5C
		[Token(Token = "0x6002BD5")]
		[Address(RVA = "0xF17E80", Offset = "0xF17280", VA = "0x10F17E80")]
		public void JKMJOAEOJAI()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				Keyframe keyframe3;
				keyframe3.m_OutTangent = outWeight2;
				keyframe3.m_WeightedMode = (int)outWeight2;
				int num = internalLoopingCurve3.AddKey(keyframe3);
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BD6 RID: 11222 RVA: 0x000EEB10 File Offset: 0x000ECD10
		[Token(Token = "0x6002BD6")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float MONFOKCNBCP(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x000EEB58 File Offset: 0x000ECD58
		[Token(Token = "0x6002BD7")]
		[Address(RVA = "0xF15FE0", Offset = "0xF153E0", VA = "0x10F15FE0")]
		public void BKPEGHACGNG()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BD8 RID: 11224 RVA: 0x000EEBF0 File Offset: 0x000ECDF0
		[Token(Token = "0x6002BD8")]
		[Address(RVA = "0xF161B0", Offset = "0xF155B0", VA = "0x10F161B0")]
		public void DCJNJLCDHGF()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x000EEC88 File Offset: 0x000ECE88
		[Token(Token = "0x6002BD9")]
		[Address(RVA = "0xF185B0", Offset = "0xF179B0", VA = "0x10F185B0")]
		public void NOJELIIFLMM()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				Keyframe keyframe3;
				keyframe3.m_OutTangent = outWeight2;
				keyframe3.m_WeightedMode = (int)outWeight2;
				int num = internalLoopingCurve3.AddKey(keyframe3);
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BDA RID: 11226 RVA: 0x000EED3C File Offset: 0x000ECF3C
		[Token(Token = "0x6002BDA")]
		[Address(RVA = "0xF15DA0", Offset = "0xF151A0", VA = "0x10F15DA0")]
		public float CEFFLBKIPBL(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 0)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x000EED84 File Offset: 0x000ECF84
		[Token(Token = "0x6002BDB")]
		[Address(RVA = "0xF16710", Offset = "0xF15B10", VA = "0x10F16710")]
		public void FINFGKJFNMO()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x000EEE1C File Offset: 0x000ED01C
		[Token(Token = "0x6002BDC")]
		[Address(RVA = "0xF15DA0", Offset = "0xF151A0", VA = "0x10F15DA0")]
		public float OLBLIFANBBB(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 0)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x000EEE64 File Offset: 0x000ED064
		[Token(Token = "0x6002BDD")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float DBAMEHJEEDO(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x000EEEAC File Offset: 0x000ED0AC
		[Token(Token = "0x6002BDE")]
		[Address(RVA = "0xF17AF0", Offset = "0xF16EF0", VA = "0x10F17AF0")]
		public void JDMLOOGNIGM()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				Keyframe keyframe3;
				keyframe3.m_OutTangent = outWeight2;
				keyframe3.m_WeightedMode = (int)outWeight2;
				int num = internalLoopingCurve3.AddKey(keyframe3);
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BDF RID: 11231 RVA: 0x000EEF60 File Offset: 0x000ED160
		[Token(Token = "0x6002BDF")]
		[Address(RVA = "0xF16380", Offset = "0xF15780", VA = "0x10F16380")]
		public void DLLGBILOOGE()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x000EEFF8 File Offset: 0x000ED1F8
		[Token(Token = "0x6002BE0")]
		[Address(RVA = "0xF173B0", Offset = "0xF167B0", VA = "0x10F173B0")]
		public void IBAPEPFLEGD()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x000EF090 File Offset: 0x000ED290
		[Token(Token = "0x6002BE1")]
		[Address(RVA = "0xF168E0", Offset = "0xF15CE0", VA = "0x10F168E0")]
		public void FMFHNOAODBI()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				Keyframe keyframe3;
				keyframe3.m_OutTangent = outWeight2;
				keyframe3.m_WeightedMode = (int)outWeight2;
				int num = internalLoopingCurve3.AddKey(keyframe3);
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x000EF144 File Offset: 0x000ED344
		[Token(Token = "0x6002BE2")]
		[Address(RVA = "0xF18CF0", Offset = "0xF180F0", VA = "0x10F18CF0")]
		public ColorGradingCurve(AnimationCurve FFKHLNDIKNF, float IFLDOIPEDGH, bool PEKHMEIJEGG, Vector2 AGAGNBLENBH)
		{
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x000EF168 File Offset: 0x000ED368
		[Token(Token = "0x6002BE3")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float ELANDKBGDCO(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x000EF1B0 File Offset: 0x000ED3B0
		[Token(Token = "0x6002BE4")]
		[Address(RVA = "0xF183E0", Offset = "0xF177E0", VA = "0x10F183E0")]
		public void MDHFBDCHDDE()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x000EF248 File Offset: 0x000ED448
		[Token(Token = "0x6002BE5")]
		[Address(RVA = "0xF17020", Offset = "0xF16420", VA = "0x10F17020")]
		public void HHFMOHGLIKB()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x000EF2E0 File Offset: 0x000ED4E0
		[Token(Token = "0x6002BE6")]
		[Address(RVA = "0xF16C80", Offset = "0xF16080", VA = "0x10F16C80")]
		public void GNJOIJMGPOF()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x000EF378 File Offset: 0x000ED578
		[Token(Token = "0x6002BE7")]
		[Address(RVA = "0xF15DA0", Offset = "0xF151A0", VA = "0x10F15DA0")]
		public float FILEIGDCLOL(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 0)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x000EF3C0 File Offset: 0x000ED5C0
		[Token(Token = "0x6002BE8")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float KDLOCGECHKB(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BE9 RID: 11241 RVA: 0x000EF408 File Offset: 0x000ED608
		[Token(Token = "0x6002BE9")]
		[Address(RVA = "0xF15DA0", Offset = "0xF151A0", VA = "0x10F15DA0")]
		public float LJLIENCMAFE(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 0)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x000EF450 File Offset: 0x000ED650
		[Token(Token = "0x6002BEA")]
		[Address(RVA = "0xF17580", Offset = "0xF16980", VA = "0x10F17580")]
		public void IGEHMFNDPOL()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x000EF4E8 File Offset: 0x000ED6E8
		[Token(Token = "0x6002BEB")]
		[Address(RVA = "0xF15D30", Offset = "0xF15130", VA = "0x10F15D30")]
		public float FKNDLKCJJNA(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 1)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x000EF530 File Offset: 0x000ED730
		[Token(Token = "0x6002BEC")]
		[Address(RVA = "0xF18780", Offset = "0xF17B80", VA = "0x10F18780")]
		public void PFDADNCHPNC()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x000EF5C8 File Offset: 0x000ED7C8
		[Token(Token = "0x6002BED")]
		[Address(RVA = "0xF18210", Offset = "0xF17610", VA = "0x10F18210")]
		public void MAPFIDKLLFM()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				Keyframe keyframe3;
				keyframe3.m_OutTangent = outWeight2;
				keyframe3.m_WeightedMode = (int)outWeight2;
				int num = internalLoopingCurve3.AddKey(keyframe3);
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x000EF67C File Offset: 0x000ED87C
		[Token(Token = "0x6002BEE")]
		[Address(RVA = "0xF15DA0", Offset = "0xF151A0", VA = "0x10F15DA0")]
		public float DCJFMLLOFIF(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 0)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x000EF6C4 File Offset: 0x000ED8C4
		[Token(Token = "0x6002BEF")]
		[Address(RVA = "0xF17920", Offset = "0xF16D20", VA = "0x10F17920")]
		public void IPOBOCGHDBA()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x000EF75C File Offset: 0x000ED95C
		[Token(Token = "0x6002BF0")]
		[Address(RVA = "0xF18050", Offset = "0xF17450", VA = "0x10F18050")]
		public void LNEKPGBFIBF()
		{
			if (this.m_Loop)
			{
				int length = this.curve.length;
				if (this.m_InternalLoopingCurve == (ulong)0L)
				{
					AnimationCurve internalLoopingCurve = new AnimationCurve();
					this.m_InternalLoopingCurve = internalLoopingCurve;
				}
				AnimationCurve animationCurve = this.curve;
				Keyframe keyframe;
				float outWeight = keyframe.m_OutWeight;
				AnimationCurve animationCurve2 = this.curve;
				Keyframe keyframe2;
				float outWeight2 = keyframe2.m_OutWeight;
				AnimationCurve animationCurve3 = this.curve;
				AnimationCurve internalLoopingCurve2 = this.m_InternalLoopingCurve;
				Keyframe[] keys = animationCurve3.keys;
				internalLoopingCurve2.keys = keys;
				AnimationCurve internalLoopingCurve3 = this.m_InternalLoopingCurve;
				Keyframe keyframe3;
				keyframe3.m_OutTangent = outWeight2;
				keyframe3.m_WeightedMode = (int)outWeight2;
				int num = internalLoopingCurve3.AddKey(keyframe3);
				AnimationCurve internalLoopingCurve4 = this.m_InternalLoopingCurve;
			}
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x000EF810 File Offset: 0x000EDA10
		[Token(Token = "0x6002BF1")]
		[Address(RVA = "0xF15DA0", Offset = "0xF151A0", VA = "0x10F15DA0")]
		public float DLGIJBKKIGK(float EEOJHFHOOON)
		{
			if (this.curve.length != 0)
			{
				if (!this.m_Loop || this.curve.length != 0)
				{
				}
				return this.curve.Evaluate(0f);
			}
			throw new NullReferenceException();
		}

		// Token: 0x0400060F RID: 1551
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400060F")]
		public AnimationCurve curve = FFKHLNDIKNF;

		// Token: 0x04000610 RID: 1552
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000610")]
		[SerializeField]
		private bool m_Loop = PEKHMEIJEGG;

		// Token: 0x04000611 RID: 1553
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000611")]
		[SerializeField]
		private float m_ZeroValue = IFLDOIPEDGH;

		// Token: 0x04000612 RID: 1554
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000612")]
		[SerializeField]
		private float m_Range;

		// Token: 0x04000613 RID: 1555
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000613")]
		private AnimationCurve m_InternalLoopingCurve;
	}
}
