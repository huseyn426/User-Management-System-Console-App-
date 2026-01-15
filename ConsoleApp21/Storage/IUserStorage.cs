using ConsoleApp21.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp21.Services
{
    internal interface IUserStorage
    {
        Dictionary<int, User> Load();
        void Save(Dictionary<int, User> users);
    }
}
