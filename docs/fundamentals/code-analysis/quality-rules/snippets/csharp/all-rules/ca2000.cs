using System.IO;
using System.Text;

namespace ca2000
{
    public class StreamFactory
    {
        //<snippet1>
        public FileStream CreateAndInitializeStream(string path)
        {
            FileStream? tempStream = null;
            try
            {
                tempStream = new FileStream(path, FileMode.OpenOrCreate);

                // Write a file header. If this throws, tempStream is disposed in the finally block.
                byte[] header = Encoding.UTF8.GetBytes("LOG1");
                tempStream.Write(header, 0, header.Length);

                FileStream result = tempStream;
                tempStream = null; // Ownership transferred to caller; suppress disposal in finally.
                return result;
            }
            finally
            {
                tempStream?.Dispose();
            }
        }
        //</snippet1>
    }
}
