using System.Buffers.Binary;
using System.Text;

namespace PigeonDB
{
    internal sealed record Row(int Id, string Username, string Email)
    {
        public const int IdSize = 4;
        public const int UsernameSize = 32;
        public const int EmailSize = 255;
        public const int Size=IdSize+ UsernameSize + EmailSize;

        public const int IdOffset = 0;
        public const int UserOffset = IdOffset+IdSize;
        public const int EmailOffset = UserOffset+UsernameSize;

        public void Serialize(Span<byte> destination)
        {
            destination.Clear();
            BinaryPrimitives.WriteInt32LittleEndian(destination.Slice(IdOffset,IdSize), Id);
            Encoding.UTF8.GetBytes(Username, destination.Slice(UserOffset, UsernameSize));
            Encoding.UTF8.GetBytes(Email, destination.Slice(EmailOffset, EmailSize));
            return;
        }
        public static Row Deserialize(ReadOnlySpan<byte> source)
        {
            int id=BinaryPrimitives.ReadInt32LittleEndian(source.Slice(IdOffset,IdSize));
            string username=Encoding.UTF8.GetString(source.Slice(UserOffset, UsernameSize)).TrimEnd('\0');
            string email=Encoding.UTF8.GetString(source.Slice(EmailOffset,EmailSize)).TrimEnd('\0');
            return new Row(id, username, email);
        }
        public override String ToString()
        {
            return "id:" + Id + " username:" + Username + " email:" + Email;
        }
    }
}
