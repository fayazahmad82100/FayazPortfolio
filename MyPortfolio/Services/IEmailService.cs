using MyPortfolio.Models;
using System.Threading.Tasks;

namespace MyPortfolio.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(ContactMessage message);
    }
}
