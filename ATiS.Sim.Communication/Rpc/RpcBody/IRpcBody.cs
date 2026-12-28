using System.IO;

namespace ATiS.Sim.Communication
{
    internal interface ICallBody
    {
        CommonCallBody CommonCall { get; }

        byte[] ToBytes();
    }

    internal interface IReplyBody
    {
        CommonReplyBody CommonReply { get; }

        void FillFromStream(Stream stream);
    }
}
