using Microsoft.Extensions.Caching.Memory;
using RoboHeuer_PRRO.Interfacess;

namespace RoboHeuer_PRRO.Services
{
    public class UserService : IUser
    {
        public string User { get; set; }
        public int Id { get; set; }

        private readonly IMemoryCache _memory;

        public UserService(IMemoryCache memory)
        {
            _memory = memory;
        }


    }
}
