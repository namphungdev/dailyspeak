using DailySpeak.Application.DTOs.Response.Users;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySpeak.Application.Queries.Users
{
    public class GetAllUsersQuery : IRequest<List<UserResponseDto>>
    {
    }
}
