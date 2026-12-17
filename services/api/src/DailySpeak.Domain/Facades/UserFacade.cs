using DailySpeak.Domain.Interfaces.Facade;
using DailySpeak.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySpeak.Domain.Facades
{
    public class UserFacade: IUserFacade
    {
        private readonly IUserService _userService;
        public UserFacade(IUserService userService) { 
            _userService = userService;
        }
    }
}
