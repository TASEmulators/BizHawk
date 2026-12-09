using System.Diagnostics;
using System.IO;

using BizHawk.Emulation.Common;

namespace BizHawk.Emulation.Cores.Consoles.Sony.PSP
{
	public partial class PPSSPP : IStatable
	{
		private byte[] _stateBuf = [ ];

		public bool AvoidRewind => false;

		public void SaveStateBinary(BinaryWriter writer)
		{
			var stateLen = _libPPSSPP.GetStateSize();
			writer.Write(stateLen);

			if (stateLen != _stateBuf.Length)
			{
				_stateBuf = new byte[stateLen];
			}

			_libPPSSPP.SaveState(_stateBuf);
			writer.Write(_stateBuf, 0, stateLen);

			// other variables
			writer.Write(IsLagFrame);
			writer.Write(LagCount);
			writer.Write(Frame);
		}

		public void LoadStateBinary(BinaryReader reader)
		{
			var stateLen = reader.ReadInt32();

			if (stateLen != _stateBuf.Length)
			{
				_stateBuf = new byte[stateLen];
			}

			var numRead = reader.Read(_stateBuf, 0, stateLen);
			Debug.Assert(numRead == stateLen, "should read exactly as many bytes as requested");
			_libPPSSPP.LoadState(_stateBuf, stateLen);

			// other variables
			IsLagFrame = reader.ReadBoolean();
			LagCount = reader.ReadInt32();
			Frame = reader.ReadInt32();

			// memory domain pointers are no longer valid, reset them
			// WireMemoryDomains();
		}
	}
}
