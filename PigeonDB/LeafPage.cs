using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PigeonDB
{
    internal sealed class LeafPage
    {
        public const int RowsPerPage = Pager.PageSize / Row.Size;
        private readonly byte[] _bytes;
        public int NumRows
        {
            get => BinaryPrimitives.ReadInt32LittleEndian(_bytes.AsSpan(0, 4));
            set => BinaryPrimitives.WriteInt32LittleEndian(_bytes.AsSpan(0, 4), value);
        }

        public LeafPage(byte[] bytes)
        {
            _bytes = bytes;

        }
    }
}
