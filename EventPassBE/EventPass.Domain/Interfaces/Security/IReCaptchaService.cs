using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPass.Domain.Interfaces.Security
{
    public interface IReCaptchaService
    {
        Task<bool> VerifyTokenAsync(string token, CancellationToken cancellationToken = default);
    }
}
