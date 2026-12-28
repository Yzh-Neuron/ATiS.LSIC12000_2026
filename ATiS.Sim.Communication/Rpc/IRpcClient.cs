using System.Threading.Tasks;

namespace ATiS.Sim.Communication
{
    public interface IRpcClient
    {
        int SendTimeout { get; set; }

        int ReceiveTimeout { get; set; }

        void Start();

        bool Write(string command);

        string Read(string command);

        Task<bool> WriteAsync(string command);

        Task<string> ReadAsync(string command);

        byte[] ReadBytes(string command);

        Task<byte[]> ReadBytesAsync(string command);
    }
}
