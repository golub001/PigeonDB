using System;
using System.Buffers.Binary;
using System.Reflection;

namespace PigeonDB
{
    internal sealed class Pager: IDisposable
    {
        public const int PageSize = 4096;
        public const int MaxPages = 100;
        private readonly FileStream _file;

        private readonly byte[]?[] _pages = new byte[MaxPages][];

        public Pager(string fileName)
        {
            this._file = new FileStream(fileName + ".bin", FileMode.OpenOrCreate);
        }
        public int ReadRowCount()
        {
            if (_file.Length > 0)
            {
                byte[] meta= new byte[PageSize];
                _file.Position = 0;
                _file.ReadExactly(meta);
                return BinaryPrimitives.ReadInt32LittleEndian(meta);
            }
            return 0;
        }
        public Span<byte> GetPage(int index)
        {
            if(index < 0 || index >= MaxPages)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            if (_pages[index] == null)
            {
                _pages[index] = new byte[PageSize]; //moram ovo posto ako psotoji u fajlu readexactly puni niz a meni je null i procita 0 bytova
                if (_file.Length > (index + 1) * PageSize)
                {

                    _file.Position = (index + 1) * PageSize;
                    _file.ReadExactly(_pages[index]);
                }
                   
            }
            return _pages[index];
        }
        public void Save()
        {
            for (int i = 0; i < MaxPages; i++)
            {
                if (_pages[i] == null) continue;
                _file.Position = (i + 1) * PageSize;
                _file.Write(_pages[i]);
            }
            _file.Flush(true);
        }
        public void WriteRowCount(int rowCount)
        {
            byte[] bytes = new byte[PageSize];
            BinaryPrimitives.WriteInt32LittleEndian(bytes, rowCount);
            _file.Position = 0;
            _file.Write(bytes);
        }
        public void Dispose()
        {
            _file.Dispose();
        }
    }
}
