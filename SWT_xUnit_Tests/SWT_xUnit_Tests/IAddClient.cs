using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRG_281_Project
{
    interface IAddClient
    {
        void AddClient(IList<Client> clientlist, string Name, string ID, string Status);
    }
}
