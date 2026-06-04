using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace OPPractise
{
    internal interface IFileReader
    {
        string Read(string source);
    }
    internal interface INetworkReader
    {
        string Read(string source);
    }
    internal class UniversalReader : IFileReader , INetworkReader
    {
        string IFileReader.Read(string source)
        {
            return "...";
        }
        string INetworkReader.Read(string source)
        {
            return "...";
        }
        // UniverssaslReader reader = new UniversalReader();
        // Consol.WriteLine(((IFileReader)reader.Read("plik.txt"))
        // Consol.WriteLine(((INetworkReader)reader.Read("https://wp.pl"))
    }
}
