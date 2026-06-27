using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TManager.Api.Interfaces;

public interface ITManagerApiConnection
{
    Task<string> loginAsync(string email, string password);
}