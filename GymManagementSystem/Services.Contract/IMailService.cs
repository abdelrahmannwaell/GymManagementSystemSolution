using GymManagementSystemOnline.Templates;

namespace GymManagementSystemOnline.Services.Contract
{
    public interface IMailService
    {
        Task SendEmail(Email email);
    }
}
