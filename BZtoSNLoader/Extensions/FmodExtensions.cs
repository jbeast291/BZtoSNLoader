using System;
using FMOD;

namespace BZtoSNLoader.Extensions;

public static class FmodExtensions
{
    extension(FMOD.System system)
    {
        /// <summary>
        /// Creates a <see cref="Sound"/> from managed read only memory.
        /// </summary>
        /// <param name="data">Readonly pointer to a preloaded sound memory block.
        /// <see cref="ReadOnlyMemory{T}">ReadOnlySpan&lt;byte&gt;</see></param>
        /// <param name="mode">Behavior modifier for opening the sound. <see cref="MODE"/></param>
        /// <param name="exinfo">Extended information for creating the sound. <see cref="CREATESOUNDEXINFO"/></param>
        /// <param name="sound">Newly created Sound object. <see cref="Sound"/></param>
        /// <remarks>Use of <see cref="MODE.OPENMEMORY_POINT"/> with this method is not allowed as managed
        /// memory can move once unpinned. Use <see cref="MODE.OPENMEMORY"/> so FMOD copies the data
        /// into its unmanaged region</remarks>
        /// <returns>The result of the operation. <see cref="RESULT.OK"/> signifies successful creation.</returns>
        public RESULT createSound(ReadOnlyMemory<byte> data, MODE mode, ref CREATESOUNDEXINFO exinfo, out Sound sound)
        {
            if (mode.HasFlag(MODE.OPENMEMORY_POINT)) {
                sound = default;
                return RESULT.ERR_MEMORY_CANTPOINT;
            }

            //`SAFETY`: the data is never modified by fmod when creating the sound.
            // The data is pinned while the sound is being created.
            unsafe {
                fixed (byte* ptr = data.Span) {
                    return system.createSound(new IntPtr(ptr), mode, ref exinfo, out sound);
                }
            }
        }
    }
}