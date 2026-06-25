using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CMF
{
	// Token: 0x02000138 RID: 312
	[Token(Token = "0x2000138")]
	public class CharacterKeyboardInput : CharacterInput
	{
		// Token: 0x0600364F RID: 13903 RVA: 0x00132028 File Offset: 0x00130228
		[Token(Token = "0x600364F")]
		[Address(RVA = "0xE1B810", Offset = "0xE1AC10", VA = "0x10E1B810", Slot = "8")]
		public virtual bool GKONKHBHGBE()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("Idle");
		}

		// Token: 0x06003650 RID: 13904 RVA: 0x00132054 File Offset: 0x00130254
		[Token(Token = "0x6003650")]
		[Address(RVA = "0xE19D80", Offset = "0xE19180", VA = "0x10E19D80", Slot = "9")]
		public virtual float BOJCCJPHGEA()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003651 RID: 13905 RVA: 0x001320A8 File Offset: 0x001302A8
		[Token(Token = "0x6003651")]
		[Address(RVA = "0xE1D070", Offset = "0xE1C470", VA = "0x10E1D070", Slot = "10")]
		public virtual float LDNABCIHIKO()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003652 RID: 13906 RVA: 0x001320E4 File Offset: 0x001302E4
		[Token(Token = "0x6003652")]
		[Address(RVA = "0xE1E1F0", Offset = "0xE1D5F0", VA = "0x10E1E1F0", Slot = "11")]
		public virtual float OPFEIIJEANE()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003653 RID: 13907 RVA: 0x00132138 File Offset: 0x00130338
		[Token(Token = "0x6003653")]
		[Address(RVA = "0xE1B510", Offset = "0xE1A910", VA = "0x10E1B510", Slot = "12")]
		public virtual float GGBDDLGOHOB()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003654 RID: 13908 RVA: 0x00132174 File Offset: 0x00130374
		[Token(Token = "0x6003654")]
		[Address(RVA = "0xE1BFE0", Offset = "0xE1B3E0", VA = "0x10E1BFE0", Slot = "13")]
		public virtual float HOPEGJDBBDA()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003655 RID: 13909 RVA: 0x001321C8 File Offset: 0x001303C8
		[Token(Token = "0x6003655")]
		[Address(RVA = "0xE19C70", Offset = "0xE19070", VA = "0x10E19C70", Slot = "14")]
		public virtual float BNNBAKFBMKE()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003656 RID: 13910 RVA: 0x00132204 File Offset: 0x00130404
		[Token(Token = "0x6003656")]
		[Address(RVA = "0xE1DCF0", Offset = "0xE1D0F0", VA = "0x10E1DCF0")]
		private void ODPCHDMEINM()
		{
			bool flag = GameObject.FindWithTag("Refreshed server list!");
			this.disableInput = flag;
			Cursor.visible = flag;
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x06003657 RID: 13911 RVA: 0x0013223C File Offset: 0x0013043C
		[Token(Token = "0x6003657")]
		[Address(RVA = "0xE19B90", Offset = "0xE18F90", VA = "0x10E19B90", Slot = "15")]
		public virtual float BNMFDLNJNDB()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003658 RID: 13912 RVA: 0x00132290 File Offset: 0x00130490
		[Token(Token = "0x6003658")]
		[Address(RVA = "0xE1C460", Offset = "0xE1B860", VA = "0x10E1C460", Slot = "16")]
		public virtual bool IPFKKNDILOF()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("USER_LUT");
			}
		}

		// Token: 0x06003659 RID: 13913 RVA: 0x001322BC File Offset: 0x001304BC
		[Token(Token = "0x6003659")]
		[Address(RVA = "0xE1C280", Offset = "0xE1B680", VA = "0x10E1C280", Slot = "17")]
		public virtual float IGOHPAICDAB()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600365A RID: 13914 RVA: 0x00132310 File Offset: 0x00130510
		[Token(Token = "0x600365A")]
		[Address(RVA = "0xE1CBC0", Offset = "0xE1BFC0", VA = "0x10E1CBC0", Slot = "18")]
		public virtual float KBCLGNNFCOC()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600365B RID: 13915 RVA: 0x00132364 File Offset: 0x00130564
		[Token(Token = "0x600365B")]
		[Address(RVA = "0xE1D780", Offset = "0xE1CB80", VA = "0x10E1D780", Slot = "19")]
		public virtual float NBFDNLJGGEA()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600365C RID: 13916 RVA: 0x001323A0 File Offset: 0x001305A0
		[Token(Token = "0x600365C")]
		[Address(RVA = "0xE1D890", Offset = "0xE1CC90", VA = "0x10E1D890", Slot = "20")]
		public virtual bool NCLFIOAHDON()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("_Bloom");
		}

		// Token: 0x0600365D RID: 13917 RVA: 0x001323CC File Offset: 0x001305CC
		[Token(Token = "0x600365D")]
		[Address(RVA = "0xE1C0C0", Offset = "0xE1B4C0", VA = "0x10E1C0C0", Slot = "21")]
		public virtual float IABOOJHNHME()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600365E RID: 13918 RVA: 0x00132420 File Offset: 0x00130620
		[Token(Token = "0x600365E")]
		[Address(RVA = "0xE1E5D0", Offset = "0xE1D9D0", VA = "0x10E1E5D0", Slot = "22")]
		public virtual float PCKMODHCLIL()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600365F RID: 13919 RVA: 0x0013245C File Offset: 0x0013065C
		[Token(Token = "0x600365F")]
		[Address(RVA = "0xE1CD80", Offset = "0xE1C180", VA = "0x10E1CD80", Slot = "23")]
		public virtual bool KBJOPGDLALF()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("HideSpeechBubbles");
			}
		}

		// Token: 0x06003660 RID: 13920 RVA: 0x00132488 File Offset: 0x00130688
		[Token(Token = "0x6003660")]
		[Address(RVA = "0xE1D2B0", Offset = "0xE1C6B0", VA = "0x10E1D2B0", Slot = "24")]
		public virtual bool LMLGJCLNFIL()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("CameraFilterPack/Film_Grain");
			}
		}

		// Token: 0x06003661 RID: 13921 RVA: 0x001324B4 File Offset: 0x001306B4
		[Token(Token = "0x6003661")]
		[Address(RVA = "0xE1E3B0", Offset = "0xE1D7B0", VA = "0x10E1E3B0", Slot = "25")]
		public virtual float PBIGJAFMBDJ()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003662 RID: 13922 RVA: 0x001324F0 File Offset: 0x001306F0
		[Token(Token = "0x6003662")]
		[Address(RVA = "0xE1BCB0", Offset = "0xE1B0B0", VA = "0x10E1BCB0", Slot = "26")]
		public virtual bool HBPECDIHMHP()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("_Sharpen");
			}
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x0013251C File Offset: 0x0013071C
		[Token(Token = "0x6003663")]
		[Address(RVA = "0xE1E2D0", Offset = "0xE1D6D0", VA = "0x10E1E2D0", Slot = "27")]
		public virtual float PADEBGILAKC()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003664 RID: 13924 RVA: 0x00132570 File Offset: 0x00130770
		[Token(Token = "0x6003664")]
		[Address(RVA = "0xE191E0", Offset = "0xE185E0", VA = "0x10E191E0", Slot = "28")]
		public virtual bool ACOLBAJPOIC()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("STARTLOCATION");
		}

		// Token: 0x06003665 RID: 13925 RVA: 0x0013259C File Offset: 0x0013079C
		[Token(Token = "0x6003665")]
		[Address(RVA = "0xE1EA90", Offset = "0xE1DE90", VA = "0x10E1EA90")]
		public CharacterKeyboardInput()
		{
		}

		// Token: 0x06003666 RID: 13926 RVA: 0x001325D0 File Offset: 0x001307D0
		[Token(Token = "0x6003666")]
		[Address(RVA = "0xE1C730", Offset = "0xE1BB30", VA = "0x10E1C730", Slot = "29")]
		public virtual bool JHBBKMCEFCF()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("_GlobalStrength");
		}

		// Token: 0x06003667 RID: 13927 RVA: 0x001325FC File Offset: 0x001307FC
		[Token(Token = "0x6003667")]
		[Address(RVA = "0xE1A230", Offset = "0xE19630", VA = "0x10E1A230", Slot = "30")]
		public virtual float CNNLDEEIBPG()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003668 RID: 13928 RVA: 0x00132650 File Offset: 0x00130850
		[Token(Token = "0x6003668")]
		[Address(RVA = "0xE1C540", Offset = "0xE1B940", VA = "0x10E1C540", Slot = "7")]
		public override bool IsSprintKeyPressed()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("Sprint");
			}
		}

		// Token: 0x06003669 RID: 13929 RVA: 0x0013267C File Offset: 0x0013087C
		[Token(Token = "0x6003669")]
		[Address(RVA = "0xE1AED0", Offset = "0xE1A2D0", VA = "0x10E1AED0")]
		private void FKKAMAJHLNG()
		{
			bool flag = GameObject.FindWithTag("NetworkManager");
			this.disableInput = flag;
			Cursor.visible = flag;
			bool value__ = !flag;
			CursorLockMode cursorLockMode;
			cursorLockMode.value__ = (value__ ? 1 : 0);
			Cursor.lockState = cursorLockMode;
		}

		// Token: 0x0600366A RID: 13930 RVA: 0x001326C0 File Offset: 0x001308C0
		[Token(Token = "0x600366A")]
		[Address(RVA = "0xE1BF00", Offset = "0xE1B300", VA = "0x10E1BF00", Slot = "31")]
		public virtual bool HLDHGHCNOEC()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("");
		}

		// Token: 0x0600366B RID: 13931 RVA: 0x001326EC File Offset: 0x001308EC
		[Token(Token = "0x600366B")]
		[Address(RVA = "0xE1AC80", Offset = "0xE1A080", VA = "0x10E1AC80", Slot = "32")]
		public virtual bool ELMGNDENEMH()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("Hidden/Post FX/Temporal Anti-aliasing");
			}
		}

		// Token: 0x0600366C RID: 13932 RVA: 0x00132718 File Offset: 0x00130918
		[Token(Token = "0x600366C")]
		[Address(RVA = "0xE1D640", Offset = "0xE1CA40", VA = "0x10E1D640", Slot = "33")]
		public virtual float MPKKMIKEHCI()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600366D RID: 13933 RVA: 0x00132754 File Offset: 0x00130954
		[Token(Token = "0x600366D")]
		[Address(RVA = "0xE1DE60", Offset = "0xE1D260", VA = "0x10E1DE60", Slot = "34")]
		public virtual float OFLGIHJINIG()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600366E RID: 13934 RVA: 0x00132790 File Offset: 0x00130990
		[Token(Token = "0x600366E")]
		[Address(RVA = "0xE1CF70", Offset = "0xE1C370", VA = "0x10E1CF70")]
		private void LALHNGLHIFP()
		{
			bool flag = GameObject.FindWithTag("FurColorG");
			this.disableInput = flag;
			Cursor.visible = !flag;
			bool value__ = flag;
			CursorLockMode cursorLockMode;
			cursorLockMode.value__ = (value__ ? 1 : 0);
			Cursor.lockState = cursorLockMode;
		}

		// Token: 0x0600366F RID: 13935 RVA: 0x001327D4 File Offset: 0x001309D4
		[Token(Token = "0x600366F")]
		[Address(RVA = "0xE1BA90", Offset = "0xE1AE90", VA = "0x10E1BA90", Slot = "5")]
		public override float GetVerticalMovementInput()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003670 RID: 13936 RVA: 0x0013282C File Offset: 0x00130A2C
		[Token(Token = "0x6003670")]
		[Address(RVA = "0xE1BF70", Offset = "0xE1B370", VA = "0x10E1BF70", Slot = "35")]
		public virtual bool HNAELAAAGGI()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("_");
			}
		}

		// Token: 0x06003671 RID: 13937 RVA: 0x00132858 File Offset: 0x00130A58
		[Token(Token = "0x6003671")]
		[Address(RVA = "0xE1DC10", Offset = "0xE1D010", VA = "0x10E1DC10", Slot = "36")]
		public virtual float OAONPBBNEJJ()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003672 RID: 13938 RVA: 0x001328AC File Offset: 0x00130AAC
		[Token(Token = "0x6003672")]
		[Address(RVA = "0xE1A9B0", Offset = "0xE19DB0", VA = "0x10E1A9B0")]
		private void EFNHNOJAPDF()
		{
			bool flag = GameObject.FindWithTag("Hidden/Post FX/FXAA");
			this.disableInput = flag;
			Cursor.visible = true;
			bool value__ = !flag;
			CursorLockMode cursorLockMode;
			cursorLockMode.value__ = (value__ ? 1 : 0);
			Cursor.lockState = cursorLockMode;
		}

		// Token: 0x06003673 RID: 13939 RVA: 0x001328E8 File Offset: 0x00130AE8
		[Token(Token = "0x6003673")]
		[Address(RVA = "0xE1AF60", Offset = "0xE1A360", VA = "0x10E1AF60", Slot = "37")]
		public virtual float FLJFIFPFCMG()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003674 RID: 13940 RVA: 0x00132924 File Offset: 0x00130B24
		[Token(Token = "0x6003674")]
		[Address(RVA = "0xE1A940", Offset = "0xE19D40", VA = "0x10E1A940", Slot = "38")]
		public virtual bool EFMDINLNKEC()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("New scene! Do all requests here for syncing...");
		}

		// Token: 0x06003675 RID: 13941 RVA: 0x00132950 File Offset: 0x00130B50
		[Token(Token = "0x6003675")]
		[Address(RVA = "0xE1C1A0", Offset = "0xE1B5A0", VA = "0x10E1C1A0", Slot = "39")]
		public virtual float ICJGCHKMKAB()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003676 RID: 13942 RVA: 0x001329A4 File Offset: 0x00130BA4
		[Token(Token = "0x6003676")]
		[Address(RVA = "0xE1A860", Offset = "0xE19C60", VA = "0x10E1A860", Slot = "40")]
		public virtual bool ECJMHKAHCJO()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("_WaterColor");
			}
		}

		// Token: 0x06003677 RID: 13943 RVA: 0x001329D0 File Offset: 0x00130BD0
		[Token(Token = "0x6003677")]
		[Address(RVA = "0xE19D10", Offset = "0xE19110", VA = "0x10E19D10", Slot = "41")]
		public virtual bool BOAPMLJNANJ()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("_BlendDst");
		}

		// Token: 0x06003678 RID: 13944 RVA: 0x001329FC File Offset: 0x00130BFC
		[Token(Token = "0x6003678")]
		[Address(RVA = "0xE1C9C0", Offset = "0xE1BDC0", VA = "0x10E1C9C0")]
		private void JNPHNGEAPOA()
		{
			bool flag = GameObject.FindWithTag("FurColorB");
			this.disableInput = flag;
			Cursor.visible = false;
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x06003679 RID: 13945 RVA: 0x00132A30 File Offset: 0x00130C30
		[Token(Token = "0x6003679")]
		[Address(RVA = "0xE1E000", Offset = "0xE1D400", VA = "0x10E1E000", Slot = "42")]
		public virtual float OLKMGIHCKEE()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600367A RID: 13946 RVA: 0x00132A84 File Offset: 0x00130C84
		[Token(Token = "0x600367A")]
		[Address(RVA = "0xE1E7A0", Offset = "0xE1DBA0", VA = "0x10E1E7A0", Slot = "43")]
		public virtual bool PJILLEGLKHI()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("RPC SyncAttack called on server.");
		}

		// Token: 0x0600367B RID: 13947 RVA: 0x00132AB0 File Offset: 0x00130CB0
		[Token(Token = "0x600367B")]
		[Address(RVA = "0xE19900", Offset = "0xE18D00", VA = "0x10E19900", Slot = "44")]
		public virtual float BENFNLAPMOG()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600367C RID: 13948 RVA: 0x00132B04 File Offset: 0x00130D04
		[Token(Token = "0x600367C")]
		[Address(RVA = "0xE1CCA0", Offset = "0xE1C0A0", VA = "0x10E1CCA0", Slot = "45")]
		public virtual float KBIDPIMHCEO()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600367D RID: 13949 RVA: 0x00132B58 File Offset: 0x00130D58
		[Token(Token = "0x600367D")]
		[Address(RVA = "0xE1B730", Offset = "0xE1AB30", VA = "0x10E1B730", Slot = "46")]
		public virtual float GKBLHPLNMPM()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600367E RID: 13950 RVA: 0x00132BAC File Offset: 0x00130DAC
		[Token(Token = "0x600367E")]
		[Address(RVA = "0xE1B430", Offset = "0xE1A830", VA = "0x10E1B430", Slot = "47")]
		public virtual float GFCIEEJFPHH()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600367F RID: 13951 RVA: 0x00132C00 File Offset: 0x00130E00
		[Token(Token = "0x600367F")]
		[Address(RVA = "0xE1C5B0", Offset = "0xE1B9B0", VA = "0x10E1C5B0", Slot = "48")]
		public virtual bool JBAFNMJMLFO()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("b");
			}
		}

		// Token: 0x06003680 RID: 13952 RVA: 0x00132C2C File Offset: 0x00130E2C
		[Token(Token = "0x6003680")]
		[Address(RVA = "0xE1A8D0", Offset = "0xE19CD0", VA = "0x10E1A8D0", Slot = "49")]
		public virtual bool EEMMKKKJGMA()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("Chat");
			}
		}

		// Token: 0x06003681 RID: 13953 RVA: 0x00132C58 File Offset: 0x00130E58
		[Token(Token = "0x6003681")]
		[Address(RVA = "0xE19520", Offset = "0xE18920", VA = "0x10E19520", Slot = "50")]
		public virtual bool BAOMALOOEOF()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("OtherPlayerData");
			}
		}

		// Token: 0x06003682 RID: 13954 RVA: 0x00132C84 File Offset: 0x00130E84
		[Token(Token = "0x6003682")]
		[Address(RVA = "0xE19100", Offset = "0xE18500", VA = "0x10E19100", Slot = "51")]
		public virtual float ABAOOBCPLNJ()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003683 RID: 13955 RVA: 0x00132CD8 File Offset: 0x00130ED8
		[Token(Token = "0x6003683")]
		[Address(RVA = "0xE1DF00", Offset = "0xE1D300", VA = "0x10E1DF00")]
		private void OGKKALAKJGA()
		{
			bool flag = GameObject.FindWithTag("_LIGHTING_ON");
			this.disableInput = flag;
			Cursor.visible = true;
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x06003684 RID: 13956 RVA: 0x00132D0C File Offset: 0x00130F0C
		[Token(Token = "0x6003684")]
		[Address(RVA = "0xE1A630", Offset = "0xE19A30", VA = "0x10E1A630", Slot = "52")]
		public virtual bool DKDEDHHLOMH()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("");
			}
		}

		// Token: 0x06003685 RID: 13957 RVA: 0x00132D38 File Offset: 0x00130F38
		[Token(Token = "0x6003685")]
		[Address(RVA = "0xE1C360", Offset = "0xE1B760", VA = "0x10E1C360", Slot = "53")]
		public virtual bool IJADKIDDKHO()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("MECHANICS");
			}
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x00132D64 File Offset: 0x00130F64
		[Token(Token = "0x6003686")]
		[Address(RVA = "0xE1D4D0", Offset = "0xE1C8D0", VA = "0x10E1D4D0", Slot = "54")]
		public virtual bool MDCLNAPBNJM()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("Jump");
		}

		// Token: 0x06003687 RID: 13959 RVA: 0x00132D90 File Offset: 0x00130F90
		[Token(Token = "0x6003687")]
		[Address(RVA = "0xE1A150", Offset = "0xE19550", VA = "0x10E1A150", Slot = "55")]
		public virtual float CLMBPNEMOOM()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003688 RID: 13960 RVA: 0x00132DE4 File Offset: 0x00130FE4
		[Token(Token = "0x6003688")]
		[Address(RVA = "0xE193A0", Offset = "0xE187A0", VA = "0x10E193A0", Slot = "56")]
		public virtual float AIKFBELLKHK()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003689 RID: 13961 RVA: 0x00132E20 File Offset: 0x00131020
		[Token(Token = "0x6003689")]
		[Address(RVA = "0xE1CB30", Offset = "0xE1BF30", VA = "0x10E1CB30")]
		private void KAGCCIFHLCP()
		{
			bool flag = GameObject.FindWithTag("FurColorB");
			this.disableInput = flag;
			Cursor.visible = false;
			bool value__ = !flag;
			CursorLockMode cursorLockMode;
			cursorLockMode.value__ = (value__ ? 1 : 0);
			Cursor.lockState = cursorLockMode;
		}

		// Token: 0x0600368A RID: 13962 RVA: 0x00132E5C File Offset: 0x0013105C
		[Token(Token = "0x600368A")]
		[Address(RVA = "0xE1A4E0", Offset = "0xE198E0", VA = "0x10E1A4E0", Slot = "57")]
		public virtual bool DCNIBEFKAPC()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("Is server, gotta disconnect everyone.");
		}

		// Token: 0x0600368B RID: 13963 RVA: 0x00132E88 File Offset: 0x00131088
		[Token(Token = "0x600368B")]
		[Address(RVA = "0xE1A040", Offset = "0xE19440", VA = "0x10E1A040", Slot = "58")]
		public virtual float CJNJJNIBOFP()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600368C RID: 13964 RVA: 0x00132EC4 File Offset: 0x001310C4
		[Token(Token = "0x600368C")]
		[Address(RVA = "0xE1D000", Offset = "0xE1C400", VA = "0x10E1D000", Slot = "59")]
		public virtual bool LBOBACCKHEJ()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("x");
			}
		}

		// Token: 0x0600368D RID: 13965 RVA: 0x00132EF0 File Offset: 0x001310F0
		[Token(Token = "0x600368D")]
		[Address(RVA = "0xE19ED0", Offset = "0xE192D0", VA = "0x10E19ED0", Slot = "60")]
		public virtual bool BPNICKCCJJE()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("_ColorB");
		}

		// Token: 0x0600368E RID: 13966 RVA: 0x00132F1C File Offset: 0x0013111C
		[Token(Token = "0x600368E")]
		[Address(RVA = "0xE1B650", Offset = "0xE1AA50", VA = "0x10E1B650", Slot = "61")]
		public virtual bool GJDFOOILKOB()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("Player");
		}

		// Token: 0x0600368F RID: 13967 RVA: 0x00132F48 File Offset: 0x00131148
		[Token(Token = "0x600368F")]
		[Address(RVA = "0xE1DBA0", Offset = "0xE1CFA0", VA = "0x10E1DBA0", Slot = "62")]
		public virtual bool NODBDJFBKOH()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("HideSpeechBubbles");
			}
		}

		// Token: 0x06003690 RID: 13968 RVA: 0x00132F74 File Offset: 0x00131174
		[Token(Token = "0x6003690")]
		[Address(RVA = "0xE1C690", Offset = "0xE1BA90", VA = "0x10E1C690", Slot = "63")]
		public virtual float JGJKCJHKBJJ()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003691 RID: 13969 RVA: 0x00132FB0 File Offset: 0x001311B0
		[Token(Token = "0x6003691")]
		[Address(RVA = "0xE1E530", Offset = "0xE1D930", VA = "0x10E1E530", Slot = "64")]
		public virtual float PCKHJNJMMJH()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003692 RID: 13970 RVA: 0x00132FEC File Offset: 0x001311EC
		[Token(Token = "0x6003692")]
		[Address(RVA = "0xE1E960", Offset = "0xE1DD60", VA = "0x10E1E960", Slot = "65")]
		public virtual float POGIGGLJMIA()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003693 RID: 13971 RVA: 0x00133028 File Offset: 0x00131228
		[Token(Token = "0x6003693")]
		[Address(RVA = "0xE1D990", Offset = "0xE1CD90", VA = "0x10E1D990")]
		private void NJBLDKFGIEA()
		{
			bool flag = GameObject.FindWithTag("FOG_EXP2");
			this.disableInput = flag;
			Cursor.visible = flag;
			bool value__ = !flag;
			CursorLockMode cursorLockMode;
			cursorLockMode.value__ = (value__ ? 1 : 0);
			Cursor.lockState = cursorLockMode;
		}

		// Token: 0x06003694 RID: 13972 RVA: 0x0013306C File Offset: 0x0013126C
		[Token(Token = "0x6003694")]
		[Address(RVA = "0xE19790", Offset = "0xE18B90", VA = "0x10E19790", Slot = "66")]
		public virtual float BEEALIKBGGN()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003695 RID: 13973 RVA: 0x001330C0 File Offset: 0x001312C0
		[Token(Token = "0x6003695")]
		[Address(RVA = "0xE1B320", Offset = "0xE1A720", VA = "0x10E1B320", Slot = "67")]
		public virtual bool GCPNPPPCLHC()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("RoomNameText");
			}
		}

		// Token: 0x06003696 RID: 13974 RVA: 0x001330EC File Offset: 0x001312EC
		[Token(Token = "0x6003696")]
		[Address(RVA = "0xE1A780", Offset = "0xE19B80", VA = "0x10E1A780", Slot = "68")]
		public virtual float EAEMINJNGEB()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003697 RID: 13975 RVA: 0x00133140 File Offset: 0x00131340
		[Token(Token = "0x6003697")]
		[Address(RVA = "0xE1B000", Offset = "0xE1A400", VA = "0x10E1B000", Slot = "69")]
		public virtual float FNFCICHOEGE()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003698 RID: 13976 RVA: 0x00133194 File Offset: 0x00131394
		[Token(Token = "0x6003698")]
		[Address(RVA = "0xE1B210", Offset = "0xE1A610", VA = "0x10E1B210", Slot = "70")]
		public virtual float FPOGBJMPFMA()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x06003699 RID: 13977 RVA: 0x001331D0 File Offset: 0x001313D0
		[Token(Token = "0x6003699")]
		[Address(RVA = "0xE1B170", Offset = "0xE1A570", VA = "0x10E1B170", Slot = "71")]
		public virtual float FNPFANOEGKF()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600369A RID: 13978 RVA: 0x0013320C File Offset: 0x0013140C
		[Token(Token = "0x600369A")]
		[Address(RVA = "0xE1C4D0", Offset = "0xE1B8D0", VA = "0x10E1C4D0", Slot = "6")]
		public override bool IsJumpKeyPressed()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("Jump");
			}
		}

		// Token: 0x0600369B RID: 13979 RVA: 0x00133238 File Offset: 0x00131438
		[Token(Token = "0x600369B")]
		[Address(RVA = "0xE1CF00", Offset = "0xE1C300", VA = "0x10E1CF00", Slot = "72")]
		public virtual bool LAHJDDOHKEM()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("3");
			}
		}

		// Token: 0x0600369C RID: 13980 RVA: 0x00133264 File Offset: 0x00131464
		[Token(Token = "0x600369C")]
		[Address(RVA = "0xE1BD20", Offset = "0xE1B120", VA = "0x10E1BD20", Slot = "73")]
		public virtual bool HECGABNPPCA()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("_AO_TemporalAccum_");
		}

		// Token: 0x0600369D RID: 13981 RVA: 0x00133290 File Offset: 0x00131490
		[Token(Token = "0x600369D")]
		[Address(RVA = "0xE1B0E0", Offset = "0xE1A4E0", VA = "0x10E1B0E0")]
		private void FNNCGPNNHKF()
		{
			bool flag = GameObject.FindWithTag("_WaterColor");
			this.disableInput = flag;
			Cursor.visible = false;
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x0600369E RID: 13982 RVA: 0x001332C4 File Offset: 0x001314C4
		[Token(Token = "0x600369E")]
		[Address(RVA = "0xE1ABE0", Offset = "0xE19FE0", VA = "0x10E1ABE0", Slot = "74")]
		public virtual float EGPLKCEGEPH()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x0600369F RID: 13983 RVA: 0x00133300 File Offset: 0x00131500
		[Token(Token = "0x600369F")]
		[Address(RVA = "0xE1B5B0", Offset = "0xE1A9B0", VA = "0x10E1B5B0", Slot = "75")]
		public virtual float GHGFCOIIKCJ()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036A0 RID: 13984 RVA: 0x0013333C File Offset: 0x0013153C
		[Token(Token = "0x60036A0")]
		[Address(RVA = "0xE1A310", Offset = "0xE19710", VA = "0x10E1A310")]
		private void CPLDHIJPJLM()
		{
			bool flag = GameObject.FindWithTag("NetworkManager");
			this.disableInput = flag;
			Cursor.visible = false;
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x060036A1 RID: 13985 RVA: 0x00133370 File Offset: 0x00131570
		[Token(Token = "0x60036A1")]
		[Address(RVA = "0xE1C840", Offset = "0xE1BC40", VA = "0x10E1C840", Slot = "76")]
		public virtual float JMICPMMNNIH()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036A2 RID: 13986 RVA: 0x001333AC File Offset: 0x001315AC
		[Token(Token = "0x60036A2")]
		[Address(RVA = "0xE19870", Offset = "0xE18C70", VA = "0x10E19870")]
		private void BEJKGLHIFJA()
		{
			bool flag = GameObject.FindWithTag("Location");
			this.disableInput = flag;
			Cursor.visible = false;
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x060036A3 RID: 13987 RVA: 0x001333E0 File Offset: 0x001315E0
		[Token(Token = "0x60036A3")]
		[Address(RVA = "0xE1AE40", Offset = "0xE1A240", VA = "0x10E1AE40")]
		private void FFELFMCAMBI()
		{
			bool flag = GameObject.FindWithTag("_Val");
			this.disableInput = flag;
			Cursor.visible = true;
			bool value__ = flag;
			CursorLockMode cursorLockMode;
			cursorLockMode.value__ = (value__ ? 1 : 0);
			Cursor.lockState = cursorLockMode;
		}

		// Token: 0x060036A4 RID: 13988 RVA: 0x00133420 File Offset: 0x00131620
		[Token(Token = "0x60036A4")]
		[Address(RVA = "0xE1DA20", Offset = "0xE1CE20", VA = "0x10E1DA20", Slot = "77")]
		public virtual float NJCOEIICOEA()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036A5 RID: 13989 RVA: 0x0013345C File Offset: 0x0013165C
		[Token(Token = "0x60036A5")]
		[Address(RVA = "0xE1A0E0", Offset = "0xE194E0", VA = "0x10E1A0E0", Slot = "78")]
		public virtual bool CKHAHLCCBLD()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("_USEINTERSECTIONFOAM_ON");
			}
		}

		// Token: 0x060036A6 RID: 13990 RVA: 0x00133488 File Offset: 0x00131688
		[Token(Token = "0x60036A6")]
		[Address(RVA = "0xE1BA00", Offset = "0xE1AE00", VA = "0x10E1BA00", Slot = "4")]
		public override float GetHorizontalMovementInput()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036A7 RID: 13991 RVA: 0x001334C4 File Offset: 0x001316C4
		[Token(Token = "0x60036A7")]
		[Address(RVA = "0xE1C3D0", Offset = "0xE1B7D0", VA = "0x10E1C3D0")]
		private void ILKDMKGCPMN()
		{
			bool flag = GameObject.FindWithTag("_");
			this.disableInput = flag;
			Cursor.visible = true;
			bool value__ = flag;
			CursorLockMode cursorLockMode;
			cursorLockMode.value__ = (value__ ? 1 : 0);
			Cursor.lockState = cursorLockMode;
		}

		// Token: 0x060036A8 RID: 13992 RVA: 0x00133504 File Offset: 0x00131704
		[Token(Token = "0x60036A8")]
		[Address(RVA = "0xE1E670", Offset = "0xE1DA70", VA = "0x10E1E670", Slot = "79")]
		public virtual float PCNAIFGJPAC()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036A9 RID: 13993 RVA: 0x00133540 File Offset: 0x00131740
		[Token(Token = "0x60036A9")]
		[Address(RVA = "0xE1D220", Offset = "0xE1C620", VA = "0x10E1D220")]
		private void LINOGFGMLBF()
		{
			bool flag = GameObject.FindWithTag("_Green_B");
			this.disableInput = flag;
			Cursor.visible = true;
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x060036AA RID: 13994 RVA: 0x00133574 File Offset: 0x00131774
		[Token(Token = "0x60036AA")]
		[Address(RVA = "0xE19FB0", Offset = "0xE193B0", VA = "0x10E19FB0")]
		private void CEPIMFCENJK()
		{
			bool flag = GameObject.FindWithTag("_BeautifyDepthBias");
			this.disableInput = flag;
			Cursor.visible = !flag;
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x060036AB RID: 13995 RVA: 0x001335AC File Offset: 0x001317AC
		[Token(Token = "0x60036AB")]
		[Address(RVA = "0xE1A550", Offset = "0xE19950", VA = "0x10E1A550", Slot = "80")]
		public virtual float DHCKMGLDJMJ()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036AC RID: 13996 RVA: 0x00133600 File Offset: 0x00131800
		[Token(Token = "0x60036AC")]
		[Address(RVA = "0xE19440", Offset = "0xE18840", VA = "0x10E19440", Slot = "81")]
		public virtual float BAFMBLDDKFB()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036AD RID: 13997 RVA: 0x00133654 File Offset: 0x00131854
		[Token(Token = "0x60036AD")]
		[Address(RVA = "0xE1ACF0", Offset = "0xE1A0F0", VA = "0x10E1ACF0", Slot = "82")]
		public virtual bool EMEAOKBFLPG()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("_BokehData3");
		}

		// Token: 0x060036AE RID: 13998 RVA: 0x00133680 File Offset: 0x00131880
		[Token(Token = "0x60036AE")]
		[Address(RVA = "0xE1E710", Offset = "0xE1DB10", VA = "0x10E1E710")]
		private void PEGHDHAMKID()
		{
			bool flag = GameObject.FindWithTag("Stopped Server!");
			this.disableInput = flag;
			Cursor.visible = false;
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x060036AF RID: 13999 RVA: 0x001336B4 File Offset: 0x001318B4
		[Token(Token = "0x60036AF")]
		[Address(RVA = "0xE1A440", Offset = "0xE19840", VA = "0x10E1A440", Slot = "83")]
		public virtual float DBLDJADIFHK()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036B0 RID: 14000 RVA: 0x001336F0 File Offset: 0x001318F0
		[Token(Token = "0x60036B0")]
		[Address(RVA = "0xE1AB50", Offset = "0xE19F50", VA = "0x10E1AB50")]
		private void EGOGOFDIFJA()
		{
			bool flag = GameObject.FindWithTag("_BloomTex3");
			this.disableInput = flag;
			Cursor.visible = false;
			bool value__ = !flag;
			CursorLockMode cursorLockMode;
			cursorLockMode.value__ = (value__ ? 1 : 0);
			Cursor.lockState = cursorLockMode;
		}

		// Token: 0x060036B1 RID: 14001 RVA: 0x0013372C File Offset: 0x0013192C
		[Token(Token = "0x60036B1")]
		[Address(RVA = "0xE19590", Offset = "0xE18990", VA = "0x10E19590")]
		private void BBDMAOBGFDI()
		{
			bool flag = GameObject.FindWithTag("Canvas/TriggerZoneText");
			this.disableInput = flag;
			Cursor.visible = false;
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x060036B2 RID: 14002 RVA: 0x00133760 File Offset: 0x00131960
		[Token(Token = "0x60036B2")]
		[Address(RVA = "0xE1D6E0", Offset = "0xE1CAE0", VA = "0x10E1D6E0", Slot = "84")]
		public virtual float NBEGBDLEGKO()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036B3 RID: 14003 RVA: 0x0013379C File Offset: 0x0013199C
		[Token(Token = "0x60036B3")]
		[Address(RVA = "0xE19620", Offset = "0xE18A20", VA = "0x10E19620")]
		private void BCCLABECKDG()
		{
			bool flag = GameObject.FindWithTag("CameraFilterPack/TV_Old_Movie_2");
			this.disableInput = flag;
			Cursor.visible = flag;
			bool value__ = flag;
			CursorLockMode cursorLockMode;
			cursorLockMode.value__ = (value__ ? 1 : 0);
			Cursor.lockState = cursorLockMode;
		}

		// Token: 0x060036B4 RID: 14004 RVA: 0x001337E4 File Offset: 0x001319E4
		[Token(Token = "0x60036B4")]
		[Address(RVA = "0xE19F40", Offset = "0xE19340", VA = "0x10E19F40", Slot = "85")]
		public virtual bool CDDCLNOLCFE()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("Command RequestMovement called on client.");
			}
		}

		// Token: 0x060036B5 RID: 14005 RVA: 0x00133810 File Offset: 0x00131A10
		[Token(Token = "0x60036B5")]
		[Address(RVA = "0xE1D110", Offset = "0xE1C510", VA = "0x10E1D110", Slot = "86")]
		public virtual bool LFCHMMOABFG()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("[PLAYER]");
		}

		// Token: 0x060036B6 RID: 14006 RVA: 0x0013383C File Offset: 0x00131A3C
		[Token(Token = "0x60036B6")]
		[Address(RVA = "0xE1B880", Offset = "0xE1AC80", VA = "0x10E1B880", Slot = "87")]
		public virtual float GOOIGLABKKD()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036B7 RID: 14007 RVA: 0x00133878 File Offset: 0x00131A78
		[Token(Token = "0x60036B7")]
		[Address(RVA = "0xE196B0", Offset = "0xE18AB0", VA = "0x10E196B0", Slot = "88")]
		public virtual float BEDAPLJHCGO()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036B8 RID: 14008 RVA: 0x001338CC File Offset: 0x00131ACC
		[Token(Token = "0x60036B8")]
		[Address(RVA = "0xE19AF0", Offset = "0xE18EF0", VA = "0x10E19AF0", Slot = "89")]
		public virtual float BKEIAHPLJDJ()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036B9 RID: 14009 RVA: 0x00133908 File Offset: 0x00131B08
		[Token(Token = "0x60036B9")]
		[Address(RVA = "0xE1BB70", Offset = "0xE1AF70", VA = "0x10E1BB70", Slot = "90")]
		public virtual float HBBHNPLNDKK()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036BA RID: 14010 RVA: 0x00133944 File Offset: 0x00131B44
		[Token(Token = "0x60036BA")]
		[Address(RVA = "0xE1C7A0", Offset = "0xE1BBA0", VA = "0x10E1C7A0", Slot = "91")]
		public virtual float JMGLHAEDFNK()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036BB RID: 14011 RVA: 0x00133980 File Offset: 0x00131B80
		[Token(Token = "0x60036BB")]
		[Address(RVA = "0xE1E0E0", Offset = "0xE1D4E0", VA = "0x10E1E0E0", Slot = "92")]
		public virtual bool OMEIGMMLGFI()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("BEAUTIFY_VIGNETTING");
			}
		}

		// Token: 0x060036BC RID: 14012 RVA: 0x001339AC File Offset: 0x00131BAC
		[Token(Token = "0x60036BC")]
		[Address(RVA = "0xE199E0", Offset = "0xE18DE0", VA = "0x10E199E0", Slot = "93")]
		public virtual float BFBLJCDINGM()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036BD RID: 14013 RVA: 0x001339E8 File Offset: 0x00131BE8
		[Token(Token = "0x60036BD")]
		[Address(RVA = "0xE1D180", Offset = "0xE1C580", VA = "0x10E1D180", Slot = "94")]
		public virtual float LGLKELPPFOK()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036BE RID: 14014 RVA: 0x00133A24 File Offset: 0x00131C24
		[Token(Token = "0x60036BE")]
		[Address(RVA = "0xE1D320", Offset = "0xE1C720", VA = "0x10E1D320", Slot = "95")]
		public virtual float LOHJFEOLEIK()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036BF RID: 14015 RVA: 0x00133A60 File Offset: 0x00131C60
		[Token(Token = "0x60036BF")]
		[Address(RVA = "0xE19E60", Offset = "0xE19260", VA = "0x10E19E60", Slot = "96")]
		public virtual bool BONOKLADDFO()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("[Stylized Water] Size of \"{0}\" is not uniform at {1}! Width and Length must be equal!");
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x00133A8C File Offset: 0x00131C8C
		[Token(Token = "0x60036C0")]
		[Address(RVA = "0xE1BC10", Offset = "0xE1B010", VA = "0x10E1BC10", Slot = "97")]
		public virtual float HBLJFMIKBND()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x00133AC8 File Offset: 0x00131CC8
		[Token(Token = "0x60036C1")]
		[Address(RVA = "0xE1D900", Offset = "0xE1CD00", VA = "0x10E1D900")]
		private void NDCKKKFDBOH()
		{
			bool flag = GameObject.FindWithTag("");
			this.disableInput = flag;
			Cursor.visible = true;
			bool value__ = flag;
			CursorLockMode cursorLockMode;
			cursorLockMode.value__ = (value__ ? 1 : 0);
			Cursor.lockState = cursorLockMode;
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x00133B08 File Offset: 0x00131D08
		[Token(Token = "0x60036C2")]
		[Address(RVA = "0xE1BE70", Offset = "0xE1B270", VA = "0x10E1BE70")]
		private void HJAODGHIBCA()
		{
			bool flag = GameObject.FindWithTag("Chat");
			this.disableInput = flag;
			Cursor.visible = false;
			bool value__ = !flag;
			CursorLockMode cursorLockMode;
			cursorLockMode.value__ = (value__ ? 1 : 0);
			Cursor.lockState = cursorLockMode;
		}

		// Token: 0x060036C3 RID: 14019 RVA: 0x00133B44 File Offset: 0x00131D44
		[Token(Token = "0x60036C3")]
		[Address(RVA = "0xE1A3A0", Offset = "0xE197A0", VA = "0x10E1A3A0", Slot = "98")]
		public virtual float DBAFMIIIFEO()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036C4 RID: 14020 RVA: 0x00133B80 File Offset: 0x00131D80
		[Token(Token = "0x60036C4")]
		[Address(RVA = "0xE1D460", Offset = "0xE1C860", VA = "0x10E1D460", Slot = "99")]
		public virtual bool MCBCKHCDCPD()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("_CompareTex");
			}
		}

		// Token: 0x060036C5 RID: 14021 RVA: 0x00133BAC File Offset: 0x00131DAC
		[Token(Token = "0x60036C5")]
		[Address(RVA = "0xE1DF90", Offset = "0xE1D390", VA = "0x10E1DF90", Slot = "100")]
		public virtual bool OIJJIBBKECH()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("UsernameField");
		}

		// Token: 0x060036C6 RID: 14022 RVA: 0x00133BD8 File Offset: 0x00131DD8
		[Token(Token = "0x60036C6")]
		[Address(RVA = "0xE1DD80", Offset = "0xE1D180", VA = "0x10E1DD80", Slot = "101")]
		public virtual float OEONENFPLID()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036C7 RID: 14023 RVA: 0x00133C2C File Offset: 0x00131E2C
		[Token(Token = "0x60036C7")]
		[Address(RVA = "0xE1AAE0", Offset = "0xE19EE0", VA = "0x10E1AAE0", Slot = "102")]
		public virtual bool EGJPNHCBAJF()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("_NormalTiling");
			}
		}

		// Token: 0x060036C8 RID: 14024 RVA: 0x00133C58 File Offset: 0x00131E58
		[Token(Token = "0x60036C8")]
		[Address(RVA = "0xE19250", Offset = "0xE18650", VA = "0x10E19250", Slot = "103")]
		public virtual bool ADJNOCMINBK()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("MALI-T720");
			}
		}

		// Token: 0x060036C9 RID: 14025 RVA: 0x00133C84 File Offset: 0x00131E84
		[Token(Token = "0x60036C9")]
		[Address(RVA = "0xE1DAC0", Offset = "0xE1CEC0", VA = "0x10E1DAC0", Slot = "104")]
		public virtual float NLOEFMDDPIC()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036CA RID: 14026 RVA: 0x00133CD8 File Offset: 0x00131ED8
		[Token(Token = "0x60036CA")]
		[Address(RVA = "0xE1CE90", Offset = "0xE1C290", VA = "0x10E1CE90", Slot = "105")]
		public virtual bool KOMKPLLAFML()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("Create");
		}

		// Token: 0x060036CB RID: 14027 RVA: 0x00133D04 File Offset: 0x00131F04
		[Token(Token = "0x60036CB")]
		[Address(RVA = "0xE1D540", Offset = "0xE1C940", VA = "0x10E1D540")]
		private void MFKCGBDGOON()
		{
			bool flag = GameObject.FindWithTag("FurColorG");
			this.disableInput = flag;
			Cursor.visible = true;
			Cursor.lockState = (CursorLockMode)((ulong)0L);
		}

		// Token: 0x060036CC RID: 14028 RVA: 0x00133D38 File Offset: 0x00131F38
		[Token(Token = "0x60036CC")]
		[Address(RVA = "0xE1AD60", Offset = "0xE1A160", VA = "0x10E1AD60", Slot = "106")]
		public virtual bool FCGBNHGFHKD()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("ALERT");
		}

		// Token: 0x060036CD RID: 14029 RVA: 0x00133D64 File Offset: 0x00131F64
		[Token(Token = "0x60036CD")]
		[Address(RVA = "0xE1ADD0", Offset = "0xE1A1D0", VA = "0x10E1ADD0", Slot = "107")]
		public virtual bool FDHPGDEBMLK()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("GameModeText");
		}

		// Token: 0x060036CE RID: 14030 RVA: 0x00133D90 File Offset: 0x00131F90
		[Token(Token = "0x60036CE")]
		[Address(RVA = "0xE1E880", Offset = "0xE1DC80", VA = "0x10E1E880", Slot = "108")]
		public virtual float PMLBACCIEON()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036CF RID: 14031 RVA: 0x00133DE4 File Offset: 0x00131FE4
		[Token(Token = "0x60036CF")]
		[Address(RVA = "0xE1D820", Offset = "0xE1CC20", VA = "0x10E1D820", Slot = "109")]
		public virtual bool NCKMLEPIGJP()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("_SECONDARY_WAVES_ON");
		}

		// Token: 0x060036D0 RID: 14032 RVA: 0x00133E10 File Offset: 0x00132010
		[Token(Token = "0x60036D0")]
		[Address(RVA = "0xE1B2B0", Offset = "0xE1A6B0", VA = "0x10E1B2B0", Slot = "110")]
		public virtual bool GALNDMELEJN()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("Command RequestMessage called on client.");
			}
		}

		// Token: 0x060036D1 RID: 14033 RVA: 0x00133E3C File Offset: 0x0013203C
		[Token(Token = "0x60036D1")]
		[Address(RVA = "0xE1E150", Offset = "0xE1D550", VA = "0x10E1E150", Slot = "111")]
		public virtual float OOBDFGBKCLK()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036D2 RID: 14034 RVA: 0x00133E78 File Offset: 0x00132078
		[Token(Token = "0x60036D2")]
		[Address(RVA = "0xE1BE00", Offset = "0xE1B200", VA = "0x10E1BE00", Slot = "112")]
		public virtual bool HHKHDFHPKCO()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("9");
			}
		}

		// Token: 0x060036D3 RID: 14035 RVA: 0x00133EA4 File Offset: 0x001320A4
		[Token(Token = "0x60036D3")]
		[Address(RVA = "0xE1CDF0", Offset = "0xE1C1F0", VA = "0x10E1CDF0", Slot = "113")]
		public virtual float KOCOFDEBHIC()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036D4 RID: 14036 RVA: 0x00133EE0 File Offset: 0x001320E0
		[Token(Token = "0x60036D4")]
		[Address(RVA = "0xE1B6C0", Offset = "0xE1AAC0", VA = "0x10E1B6C0", Slot = "114")]
		public virtual bool GJGGFKHINFO()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("_ScreenResolution");
		}

		// Token: 0x060036D5 RID: 14037 RVA: 0x00133F0C File Offset: 0x0013210C
		[Token(Token = "0x60036D5")]
		[Address(RVA = "0xE1E450", Offset = "0xE1D850", VA = "0x10E1E450", Slot = "115")]
		public virtual float PCIEMAFNLAO()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036D6 RID: 14038 RVA: 0x00133F60 File Offset: 0x00132160
		[Token(Token = "0x60036D6")]
		[Address(RVA = "0xE1AA40", Offset = "0xE19E40", VA = "0x10E1AA40", Slot = "116")]
		public virtual float EGHKHEMGGKE()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036D7 RID: 14039 RVA: 0x00133F9C File Offset: 0x0013219C
		[Token(Token = "0x60036D7")]
		[Address(RVA = "0xE1BD90", Offset = "0xE1B190", VA = "0x10E1BD90", Slot = "117")]
		public virtual bool HELFHCHHGGG()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("_ScreenLum");
		}

		// Token: 0x060036D8 RID: 14040 RVA: 0x00133FC8 File Offset: 0x001321C8
		[Token(Token = "0x60036D8")]
		[Address(RVA = "0xE1D5D0", Offset = "0xE1C9D0", VA = "0x10E1D5D0", Slot = "118")]
		public virtual bool MLMIALHOPBL()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("DetectionEvent");
			}
		}

		// Token: 0x060036D9 RID: 14041 RVA: 0x00133FF4 File Offset: 0x001321F4
		[Token(Token = "0x60036D9")]
		[Address(RVA = "0xE1E810", Offset = "0xE1DC10", VA = "0x10E1E810", Slot = "119")]
		public virtual bool PMFBHACEEIJ()
		{
			return this.disableInput || this.forceDisableInput || Input.GetButton("_WaveSize");
		}

		// Token: 0x060036DA RID: 14042 RVA: 0x00134020 File Offset: 0x00132220
		[Token(Token = "0x60036DA")]
		[Address(RVA = "0xE19A80", Offset = "0xE18E80", VA = "0x10E19A80", Slot = "120")]
		public virtual bool BFILBIHNNDH()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("");
			}
		}

		// Token: 0x060036DB RID: 14043 RVA: 0x0013404C File Offset: 0x0013224C
		[Token(Token = "0x60036DB")]
		[Address(RVA = "0xE1C8E0", Offset = "0xE1BCE0", VA = "0x10E1C8E0", Slot = "121")]
		public virtual float JNAGIMHPAMI()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036DC RID: 14044 RVA: 0x001340A0 File Offset: 0x001322A0
		[Token(Token = "0x60036DC")]
		[Address(RVA = "0xE1B390", Offset = "0xE1A790", VA = "0x10E1B390", Slot = "122")]
		public virtual float GEAHMEDMFKP()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036DD RID: 14045 RVA: 0x001340DC File Offset: 0x001322DC
		[Token(Token = "0x60036DD")]
		[Address(RVA = "0xE1EA00", Offset = "0xE1DE00", VA = "0x10E1EA00")]
		private void Update()
		{
			bool flag = GameObject.FindWithTag("Menu");
			this.disableInput = flag;
			Cursor.visible = flag;
			bool value__ = !flag;
			CursorLockMode cursorLockMode;
			cursorLockMode.value__ = (value__ ? 1 : 0);
			Cursor.lockState = cursorLockMode;
		}

		// Token: 0x060036DE RID: 14046 RVA: 0x00134120 File Offset: 0x00132320
		[Token(Token = "0x60036DE")]
		[Address(RVA = "0xE1CA50", Offset = "0xE1BE50", VA = "0x10E1CA50", Slot = "123")]
		public virtual float JPIDOGCHJFC()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036DF RID: 14047 RVA: 0x00134174 File Offset: 0x00132374
		[Token(Token = "0x60036DF")]
		[Address(RVA = "0xE1D3C0", Offset = "0xE1C7C0", VA = "0x10E1D3C0", Slot = "124")]
		public virtual float LPDNNMAOKAJ()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			string axis = this.horizontalInputAxis;
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036E0 RID: 14048 RVA: 0x001341B0 File Offset: 0x001323B0
		[Token(Token = "0x60036E0")]
		[Address(RVA = "0xE1A6A0", Offset = "0xE19AA0", VA = "0x10E1A6A0", Slot = "125")]
		public virtual float DKKLOEJMAJD()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036E1 RID: 14049 RVA: 0x00134204 File Offset: 0x00132404
		[Token(Token = "0x60036E1")]
		[Address(RVA = "0xE1B920", Offset = "0xE1AD20", VA = "0x10E1B920", Slot = "126")]
		public virtual float GPKFANNAKMJ()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x060036E2 RID: 14050 RVA: 0x00134258 File Offset: 0x00132458
		[Token(Token = "0x60036E2")]
		[Address(RVA = "0xE1C620", Offset = "0xE1BA20", VA = "0x10E1C620", Slot = "127")]
		public virtual bool JBPFNNIENIJ()
		{
			if (!this.disableInput && !this.forceDisableInput)
			{
				return Input.GetButton("Mechanics");
			}
		}

		// Token: 0x060036E3 RID: 14051 RVA: 0x00134284 File Offset: 0x00132484
		[Token(Token = "0x60036E3")]
		[Address(RVA = "0xE192C0", Offset = "0xE186C0", VA = "0x10E192C0", Slot = "128")]
		public virtual float AIDJKLBOMEP()
		{
			while (this.disableInput || this.forceDisableInput)
			{
			}
			float axisRaw = Input.GetAxisRaw(this.verticalInputAxis);
			string axis = this.verticalInputAxis;
			this.isBackwards = (typeof(Input).TypeHandle != null);
			if (!this.useRawInput)
			{
				return Input.GetAxis(axis);
			}
			return Input.GetAxisRaw(axis);
		}

		// Token: 0x040008D2 RID: 2258
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008D2")]
		public string horizontalInputAxis = "Horizontal";

		// Token: 0x040008D3 RID: 2259
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008D3")]
		public string verticalInputAxis = "Vertical";

		// Token: 0x040008D4 RID: 2260
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40008D4")]
		public KeyCode jumpKey = (KeyCode)((ulong)32L);

		// Token: 0x040008D5 RID: 2261
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008D5")]
		public bool useRawInput = true;

		// Token: 0x040008D6 RID: 2262
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x40008D6")]
		public bool forceDisableInput;

		// Token: 0x040008D7 RID: 2263
		[FieldOffset(Offset = "0x1A")]
		[Token(Token = "0x40008D7")]
		public bool isBackwards;

		// Token: 0x040008D8 RID: 2264
		[FieldOffset(Offset = "0x1B")]
		[Token(Token = "0x40008D8")]
		[HideInInspector]
		public bool disableInput;
	}
}
